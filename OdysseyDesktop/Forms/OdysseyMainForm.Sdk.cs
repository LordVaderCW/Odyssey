// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Serialization;
using Odyssey.Classes.Global.Application;
using Odyssey.Classes.Global.Settings;
using Odyssey.Classes.Systems.ModuleSystem;
using OdysseyDesktop.Services;

namespace OdysseyDesktop
{
    public partial class OdysseyMainForm
    {
        private DesktopSession _session;
        internal string StartupProjectPath { get; set; }
        public void OpenProjectFile(string path)
        {
            var project = new clsProjectManager(Path.GetFullPath(path));
            project.ResolveModWorkspace();
            if (!_session.PrepareProjectChange()) return;
            _session.SetProject(project);
            _session.RecentProjects.Record(project.ProjectFilePath);
        }
        private bool _ownsSession, _syncingGame, _terminalBusy, _exportBusy;
        private CancellationTokenSource _resourceCancellation;
        private List<BrowserResource> _resources = new List<BrowserResource>();
        private readonly List<KeyValuePair<string, string>> _output = new List<KeyValuePair<string, string>>();
        private readonly List<string> _terminalHistory = new List<string>();
        private int _historyPosition;
        private int _historyDraftCaret;
        private string _historyDraft = "";
        private DesktopTerminal _terminal;
        private readonly List<string> _recentProjects = new List<string>();
        private string _lastRememberedProjectPath;
        public DesktopSession Session { get { return _session; } }

        private void InitializeSdk(DesktopSession session)
        {
            // The Visual Studio designer must not load user settings or start SDK work.
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            _ownsSession = session == null;
            if (session == null)
            {
                try { session = DesktopSession.LoadDefault(); }
                catch (Exception error)
                {
                    string path = DesktopSession.DefaultSettingsPath;
                    session = new DesktopSession(UserSettings.CreateDefaultSettings(), path);
                    RecordError("Settings", new IOException("Could not load " + path + ". The file has been preserved. " + error.Message));
                }
            }
            _session = session;
            _session.BeforeProjectChange = CloseAllEditorWindows;
            _terminal = new DesktopTerminal(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "OdysseyDeveloperTerminal.exe"));
            _session.Changed += SessionChanged;
            _session.RecentProjects.Changed += RecentHistoryChanged;
            txtResourceSearch.TextChanged += delegate { RenderResources(); };
            tvwResources.BeforeExpand += ResourceBeforeExpand;
            tvwResources.NodeMouseDoubleClick += delegate(object sender, TreeNodeMouseClickEventArgs e) {
                var resource = e.Node.Tag as BrowserResource;
                if (resource != null) try { OpenResource(new ResourceOpenRequest(resource, _session.GameIndex, false)); } catch (Exception error) { RecordError("Open Resource", error); }
            };
            tvwResources.AfterSelect += delegate {
                var selected = tvwResources.SelectedNode == null ? null : tvwResources.SelectedNode.Tag as BrowserResource;
                prgResource.SelectedObject = selected;
                cboSelectedObject.Items.Clear(); cboSelectedObject.Items.Add(selected == null ? "No resource selected" : selected.Name);
                cboSelectedObject.SelectedIndex = 0; UpdateCommandStates();
            };
            cboSelectedObject.DropDownStyle = ComboBoxStyle.DropDownList;
            prgResource.ToolbarVisible = false;
            tscOutputSource.SelectedIndexChanged += delegate { RenderOutput(); };
            btnTerminalExecute.Click += async delegate { await ExecuteTerminalAsync(); };
            txtTerminalCommand.KeyDown += TerminalKeyDown;
            InitializePreferences();
            Shown += async delegate { try { await StartupAsync(); } catch (Exception error) { if (!IsDisposed) RecordError("Startup",error); } };
            Disposed += delegate {
                if (_resourceCancellation != null) _resourceCancellation.Cancel();
                _session.Changed -= SessionChanged;
                _session.RecentProjects.Changed -= RecentHistoryChanged;
                _session.BeforeProjectChange = null;
                if (!_terminalBusy) _terminal.Dispose();
                if (_ownsSession) _session.Dispose();
            };
            LoadRecentProjects();
            lvwRecentProjects.DoubleClick += delegate { OpenRecentProject(); };
            lvwRecentProjects.KeyDown += delegate(object sender, KeyEventArgs e) {
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; OpenRecentProject(); }
            };
            stlSDK.Text = "SDK: Ready";
            SynchronizeSession();
            RenderResources();
            WriteOutput("SDK session initialised. Game paths are stored in " + _session.SettingsPath + ".", "Odyssey SDK");
            UpdateCommandStates();
        }

        private void BindChild(Form child)
        {
            var aware = child as IDesktopSessionForm;
            if (aware != null) aware.BindSession(_session);
            var open = child as Forms.FileMenu.OdysseyOpenResourceForm;
            if (open != null) open.OpenResource = OpenResource;
            var resourceSearch = child as Forms.ResourceMenu.OdysseySearchResourcesForm;
            if (resourceSearch != null) resourceSearch.OpenResource = OpenResource;
            var extraction = child as Forms.ResourceMenu.OdysseyExtractResourceForm;
            if (extraction != null) extraction.OpenResource = OpenResource;
            var converter = child as Forms.ToolsMenu.OdysseyResourceConverterForm;
            if (converter != null) converter.OpenResource = OpenResource;
            var validator = child as Forms.ToolsMenu.OdysseyResourceValidatorForm;
            if (validator != null) validator.OpenResource = OpenResource;
            var compiler = child as Forms.ToolsMenu.OdysseyScriptCompilerForm;
            if (compiler != null) compiler.OpenScript = OpenCompilerSource;
            var talkTable = child as Forms.EditorMenu.OdysseyTalkTableEditorForm;
            if (talkTable != null) talkTable.OpenResource = OpenResource;
            var find = child as Forms.EditMenu.OdysseyFindForm;
            if (find != null) { find.GetCurrentDocument = GetActiveEditor; find.GetOpenDocuments = () => _editorWindows.Values.ToArray(); find.GetSelectedResource = () => tvwResources.SelectedNode == null ? null : tvwResources.SelectedNode.Tag as BrowserResource; find.OpenResource = OpenResource; }
            var options = child as Forms.ToolsMenu.OdysseyToolsOptionsForm;
            if (options != null) options.OpenDiagnostics = () => OpenToolWindow<Forms.ToolsMenu.OdysseySDKDiagnosticsForm>();
            var reference = child as Forms.HelpMenu.OdysseySDKReferenceForm;
            if (reference != null) reference.OpenDocumentation = () => OpenToolWindow<Forms.HelpMenu.OdysseyDocumentationForm>();
            var about = child as Forms.HelpMenu.OdysseyAboutOdysseyDesktopForm;
            if (about != null) about.OpenDocumentation = () => OpenToolWindow<Forms.HelpMenu.OdysseyDocumentationForm>();
            DesktopPreferences.Attach(child,_session);
            var document = child as IDesktopDocument;
            if (document != null) document.CommandsChanged += DocumentCommandsChanged;
        }
        private void OpenCompilerSource(Odyssey.Classes.Systems.ScriptSystem.ScriptSource source,int game,int line,int column)
        {
            string snapshot;
            using (var hash = System.Security.Cryptography.SHA256.Create()) snapshot = source.Location + " (K" + (game+1) + " build snapshot " + BitConverter.ToString(hash.ComputeHash(source.Bytes)).Replace("-","") + ")";
            OpenEditorDocument<Forms.EditorMenu.OdysseyScriptEditorForm>(editor => {
                bool unchanged = File.Exists(source.Location) && new FileInfo(source.Location).Length == source.Bytes.Length && source.Bytes.Length <= 16*1024*1024 && File.ReadAllBytes(source.Location).SequenceEqual(source.Bytes);
                bool opened = unchanged ? editor.LoadFile(source.Location,false,game) : editor.LoadBytes(source.Bytes,source.Name,snapshot,true,game);
                if (opened && unchanged && editor.Document != null && (editor.Document.Editor.KotorVersionIndex != game || !editor.Document.GetBytes().SequenceEqual(source.Bytes))) opened = editor.LoadBytes(source.Bytes,source.Name,snapshot,true,game);
                if (opened) editor.ShowSourceLocation(line,column); return opened;
            });
        }

        public bool OpenResource(ResourceOpenRequest request)
        {
            if (request == null) throw new ArgumentNullException("request");
            var resource = request.Resource;
            if (_session.CurrentPreferences.OpenGameResourcesReadOnly && _session.IsGamePath(resource.Location)) request = new ResourceOpenRequest(resource,request.GameIndex,true);
            switch (ResourceDocuments.KindFor(resource.Name))
            {
                case ResourceDocumentKind.Area:
                    return OpenEditorDocument<Forms.EditorMenu.OdysseyAreaEditorForm>(editor => {
                        if (resource.Entry == null) return editor.LoadFile(resource.Location, request.ReadOnly, request.GameIndex);
                        var entries = new List<Odyssey.Classes.Systems.Editor.Archives.ArchiveResource>();
                        string extension = Path.GetExtension(resource.Location).ToLowerInvariant();
                        if (new[] { ".mod", ".rim", ".erf", ".sav", ".hak" }.Contains(extension)) entries.AddRange(Odyssey.Classes.Systems.Editor.Archives.ArchiveDocument.LoadFile(resource.Location, true).Resources);
                        else {
                            entries.Add(Odyssey.Classes.Systems.Editor.Archives.ArchiveResource.FromFileName(resource.Name, ResourceBrowser.Read(resource, _session.App.Resources)));
                            if (request.GameIndex >= 0) foreach (string type in new[] { "git", "lyt", "vis", "pth" }) { byte[] bytes = _session.App.Resources.GetGameResource(request.GameIndex, Path.GetFileNameWithoutExtension(resource.Name), type); if (bytes != null) entries.Add(Odyssey.Classes.Systems.Editor.Archives.ArchiveResource.FromFileName(Path.GetFileNameWithoutExtension(resource.Name) + "." + type, bytes)); }
                        }
                        return editor.LoadResources(Path.GetFileNameWithoutExtension(resource.Name), entries, request.GameIndex, true, resource.Location);
                    });
                case ResourceDocumentKind.Table:
                    return OpenEditorDocument<Forms.EditorMenu.Odyssey2DAEditorForm>(editor => resource.Entry == null
                        ? editor.LoadFile(resource.Location, request.ReadOnly, request.GameIndex)
                        : editor.LoadResource(ResourceBrowser.Read(resource, _session.App.Resources), resource.Name, request.GameIndex, request.ReadOnly));
                case ResourceDocumentKind.Door:
                    return OpenEditorDocument<Forms.EditorMenu.OdysseyDoorEditorForm>(editor => {
                        if (resource.Entry == null) return editor.LoadFile(resource.Location,request.ReadOnly,request.GameIndex);
                        editor.ResourceResolver = null; editor.ContextResources = null; editor.OpenInstanceArea = null;
                        if (new[] { ".mod", ".rim", ".erf", ".sav", ".hak" }.Contains(Path.GetExtension(resource.Location).ToLowerInvariant())) {
                            var archive = Odyssey.Classes.Systems.Editor.Archives.ArchiveDocument.LoadFile(resource.Location,true);
                            editor.ResourceResolver = name => { var entry = archive.Find(name); return entry == null ? null : entry.GetBytes(); };
                            editor.ContextResources = () => archive.Resources; editor.OpenInstanceArea = instance => { using (var area = new Forms.EditorMenu.OdysseyAreaEditorForm()) { area.BindSession(_session); area.LoadResources(Path.GetFileNameWithoutExtension(instance.ResourceName),archive.Resources,request.GameIndex,true,resource.Location); area.SelectPlacement(Odyssey.Classes.Systems.Editor.Modules.AreaObjectKind.Door,instance.Index); area.ShowDialog(editor); } };
                        }
                        return editor.LoadResource(ResourceBrowser.Read(resource,_session.App.Resources),resource.Name,request.GameIndex,true);
                    });
                case ResourceDocumentKind.Journal:
                    return OpenEditorDocument<Forms.EditorMenu.OdysseyJournalEditorForm>(editor => {
                        if (resource.Entry == null) return editor.LoadFile(resource.Location,request.ReadOnly,request.GameIndex);
                        editor.ResourceResolver = null; editor.ContextResources = null;
                        if (new[] { ".mod", ".rim", ".erf", ".sav", ".hak" }.Contains(Path.GetExtension(resource.Location).ToLowerInvariant())) {
                            var archive = Odyssey.Classes.Systems.Editor.Archives.ArchiveDocument.LoadFile(resource.Location,true);
                            editor.ContextResources = () => archive.Resources;
                            editor.ResourceResolver = name => { var entry = archive.Find(name); return entry == null ? null : entry.GetBytes(); };
                        }
                        return editor.LoadResource(ResourceBrowser.Read(resource,_session.App.Resources),resource.Name,request.GameIndex,true);
                    });
                case ResourceDocumentKind.Merchant:
                    return OpenEditorDocument<Forms.EditorMenu.OdysseyMerchantEditorForm>(editor => {
                        if (resource.Entry == null) return editor.LoadFile(resource.Location,request.ReadOnly,request.GameIndex);
                        editor.ResourceResolver = null;
                        if (new[] { ".mod", ".rim", ".erf", ".sav", ".hak" }.Contains(Path.GetExtension(resource.Location).ToLowerInvariant())) {
                            var archive = Odyssey.Classes.Systems.Editor.Archives.ArchiveDocument.LoadFile(resource.Location,true);
                            editor.ResourceResolver = name => { var entry = archive.Find(name); return entry == null ? null : entry.GetBytes(); };
                        }
                        return editor.LoadResource(ResourceBrowser.Read(resource,_session.App.Resources),resource.Name,request.GameIndex,true);
                    });
                case ResourceDocumentKind.Placeable:
                    return OpenEditorDocument<Forms.EditorMenu.OdysseyPlaceableEditorForm>(editor => {
                        if (resource.Entry == null) return editor.LoadFile(resource.Location,request.ReadOnly,request.GameIndex);
                        editor.ResourceResolver = null;
                        if (new[] { ".mod", ".rim", ".erf", ".sav", ".hak" }.Contains(Path.GetExtension(resource.Location).ToLowerInvariant())) {
                            var archive = Odyssey.Classes.Systems.Editor.Archives.ArchiveDocument.LoadFile(resource.Location,true);
                            editor.ResourceResolver = name => { var entry = archive.Find(name); return entry == null ? null : entry.GetBytes(); };
                        }
                        return editor.LoadResource(ResourceBrowser.Read(resource,_session.App.Resources),resource.Name,request.GameIndex,true);
                    });
                case ResourceDocumentKind.Item:
                    return OpenEditorDocument<Forms.EditorMenu.OdysseyItemEditorForm>(editor => {
                        if (resource.Entry == null) return editor.LoadFile(resource.Location,request.ReadOnly,request.GameIndex);
                        editor.ResourceResolver = null;
                        if (new[] { ".mod", ".rim", ".erf", ".sav", ".hak" }.Contains(Path.GetExtension(resource.Location).ToLowerInvariant())) {
                            var archive = Odyssey.Classes.Systems.Editor.Archives.ArchiveDocument.LoadFile(resource.Location,true);
                            editor.ResourceResolver = name => { var entry = archive.Find(name); return entry == null ? null : entry.GetBytes(); };
                        }
                        return editor.LoadResource(ResourceBrowser.Read(resource,_session.App.Resources),resource.Name,request.GameIndex,true);
                    });
                case ResourceDocumentKind.Creature:
                    return OpenEditorDocument<Forms.EditorMenu.OdysseyCreatureEditorForm>(editor => {
                        if (resource.Entry == null) return editor.LoadFile(resource.Location,request.ReadOnly,request.GameIndex);
                        editor.ResourceResolver = null;
                        if (new[] { ".mod", ".rim", ".erf", ".sav", ".hak" }.Contains(Path.GetExtension(resource.Location).ToLowerInvariant())) {
                            var archive = Odyssey.Classes.Systems.Editor.Archives.ArchiveDocument.LoadFile(resource.Location,true);
                            editor.ResourceResolver = name => { var entry = archive.Find(name); return entry == null ? null : entry.GetBytes(); };
                        }
                        return editor.LoadResource(ResourceBrowser.Read(resource,_session.App.Resources),resource.Name,request.GameIndex,true);
                    });
                case ResourceDocumentKind.Gff:
                    return OpenEditorDocument<Forms.EditorMenu.OdysseyGFFEditorForm>(editor => resource.Entry == null
                        ? editor.LoadFile(resource.Location, request.ReadOnly, request.GameIndex)
                        : editor.LoadResource(ResourceBrowser.Read(resource, _session.App.Resources), resource.Name, request.GameIndex, request.ReadOnly));
                case ResourceDocumentKind.TalkTable:
                    return OpenEditorDocument<Forms.EditorMenu.OdysseyTalkTableEditorForm>(editor => resource.Entry == null
                        ? editor.LoadFile(resource.Location, request.ReadOnly, request.GameIndex)
                        : editor.LoadResource(ResourceBrowser.Read(resource, _session.App.Resources), resource.Name, request.GameIndex, request.ReadOnly));
                case ResourceDocumentKind.Dialogue:
                    return OpenEditorDocument<Forms.EditorMenu.OdysseyDialogueEditorForm>(editor => resource.Entry == null
                        ? editor.LoadFile(resource.Location, request.ReadOnly, request.GameIndex)
                        : editor.LoadResource(ResourceBrowser.Read(resource, _session.App.Resources), resource.Name, request.GameIndex, request.ReadOnly));
                case ResourceDocumentKind.Script:
                    return OpenEditorDocument<Forms.EditorMenu.OdysseyScriptEditorForm>(editor => resource.Entry == null
                        ? editor.LoadFile(resource.Location, request.ReadOnly, request.GameIndex)
                        : editor.LoadBytes(ResourceBrowser.Read(resource, _session.App.Resources), resource.Name, resource.Location, true, request.GameIndex));
                case ResourceDocumentKind.Archive:
                    return OpenEditorDocument<Forms.ToolsMenu.OdysseyArchiveManagerForm>(editor => resource.Entry == null
                        ? editor.LoadFile(resource.Location, request.ReadOnly, request.GameIndex)
                        : editor.LoadResource(ResourceBrowser.Read(resource, _session.App.Resources), resource.Name, request.GameIndex, request.ReadOnly));
                case ResourceDocumentKind.Module:
                    return OpenEditorDocument<Forms.EditorMenu.OdysseyModuleEditorForm>(editor => resource.Entry == null
                        ? editor.LoadFile(resource.Location, request.ReadOnly, request.GameIndex)
                        : editor.LoadBytes(ResourceBrowser.Read(resource, _session.App.Resources), resource.Name, request.GameIndex, request.ReadOnly));
                case ResourceDocumentKind.Walkmesh:
                    return OpenEditorDocument<Forms.EditorMenu.OdysseyWalkmeshEditorForm>(editor => resource.Entry == null
                        ? editor.LoadFile(resource.Location, request.ReadOnly, request.GameIndex)
                        : editor.LoadResource(ResourceBrowser.Read(resource, _session.App.Resources), resource.Name, request.GameIndex, request.ReadOnly));
                case ResourceDocumentKind.Model:
                    return OpenEditorDocument<Forms.EditorMenu.OdysseyModelEditorForm>(editor => {
                        editor.ResourceResolver = null;
                        if (resource.Entry == null) return editor.LoadFile(resource.Location, request.ReadOnly, request.GameIndex);
                        if (new[] { ".mod", ".rim", ".erf", ".sav", ".hak" }.Contains(Path.GetExtension(resource.Location).ToLowerInvariant())) {
                            var archive = Odyssey.Classes.Systems.Editor.Archives.ArchiveDocument.LoadFile(resource.Location, true);
                            editor.ResourceResolver = name => { var entry = archive.Find(name); return entry == null ? null : entry.GetBytes(); };
                        }
                        return editor.LoadResource(ResourceBrowser.Read(resource, _session.App.Resources), resource.Name, request.GameIndex, true);
                    });
                case ResourceDocumentKind.Texture:
                    return OpenEditorDocument<Forms.EditorMenu.OdysseyTextureEditorForm>(editor => {
                        if (resource.Entry == null) return editor.LoadFile(resource.Location, request.ReadOnly, request.GameIndex);
                        byte[] txi = null;
                        if (!Path.GetExtension(resource.Name).Equals(".tpc", StringComparison.OrdinalIgnoreCase)) {
                            if (new[] { ".mod", ".rim", ".erf", ".sav", ".hak" }.Contains(Path.GetExtension(resource.Location).ToLowerInvariant())) { var archive = Odyssey.Classes.Systems.Editor.Archives.ArchiveDocument.LoadFile(resource.Location, true); var entry = archive.Find(Path.ChangeExtension(resource.Name, ".txi")); if (entry != null) txi = entry.GetBytes(); }
                            if (txi == null && request.GameIndex >= 0 && _session.App.GetGame(request.GameIndex).IsAvailable) txi = _session.App.Resources.GetGameResource(request.GameIndex, Path.GetFileNameWithoutExtension(resource.Name), "txi");
                        }
                        return editor.LoadResource(ResourceBrowser.Read(resource, _session.App.Resources), resource.Name, request.GameIndex, true, txi);
                    });
                default: throw new NotSupportedException("An editor is not connected for " + Path.GetExtension(resource.Name) + " yet. Use Open Resource to preview or extract it.");
            }
        }
        private void DocumentCommandsChanged(object sender, EventArgs e) { UpdateCommandStates(); }

        private async void SessionChanged(object sender, EventArgs e)
        {
            SynchronizeSession();
            await RefreshResourcesAsync();
        }

        private void SynchronizeSession()
        {
            _syncingGame = true;
            try { tscGame.SelectedIndex = _session.GameIndex + 1; }
            finally { _syncingGame = false; }
            mnuGameKotor.Checked = _session.GameIndex == 0;
            mnuGameKotor2.Checked = _session.GameIndex == 1;
            var game = SelectedGame;
            stlGame.Text = game == null ? "Game: None selected" : "Game: " + game.GameName + (game.IsAvailable ? "" : " (configure installation)");
            Text = "Odyssey Desktop" + (_session.Project == null ? "" : " — " + _session.Project.ProjectName + (_session.Project.IsReadOnly ? " (read-only)" : ""));
            RememberProject();
            UpdateCommandStates();
        }

        private OdysseyGameContext SelectedGame { get { return _session == null || _session.GameIndex < 0 ? null : _session.App.GetGame(_session.GameIndex); } }

        private async Task ValidateStartupInstallationsAsync()
        {
            var profiles = (_session.App.CurrentSettings.GameInstallations ?? new List<GameInstallationProfile>())
                .Where(p => p != null && p.ValidateOnStartup).Select(p => p.Clone()).ToArray();
            if (profiles.Length == 0) return;
            try
            {
                var results = await Task.Run(() => profiles.Select(p => new { Profile = p, Report = GameInstallationService.Validate(p, true) }).ToArray());
                if (IsDisposed) return;
                foreach (var result in results)
                {
                    foreach (string error in result.Report.Errors) RecordError("Odyssey SDK", new IOException(result.Profile.DisplayName + ": " + error));
                    foreach (string warning in result.Report.Warnings) WriteOutput(result.Profile.DisplayName + ": " + warning, "Odyssey SDK");
                    WriteOutput(result.Profile.DisplayName + ": startup validation completed (" + result.Report.Errors.Count + " errors).", "Odyssey SDK");
                }
            }
            catch (Exception error) { if (!IsDisposed) RecordError("Odyssey SDK", error); }
        }

        public async Task RefreshResourcesAsync()
        {
            if (_session == null || IsDisposed) return;
            if (_resourceCancellation != null) _resourceCancellation.Cancel();
            var current = new CancellationTokenSource(); _resourceCancellation = current;
            _resources.Clear(); RenderResources();
            var game = SelectedGame;
            if (game == null)
            {
                stlStatus.Text = "Select a game to browse resources.";
                stpProgress.Style = ProgressBarStyle.Blocks; stpProgress.Value = 0;
                current.Dispose(); _resourceCancellation = null; return;
            }
            string workspace = _session.App.Context.Mods.RootDirectory;
            stpProgress.Style = ProgressBarStyle.Marquee;
            stlStatus.Text = "Reading " + game.GameName + " resources…";
            try
            {
                var preferenceSnapshot = _session.Preferences;
                var index = await Task.Run(() => ResourceBrowser.Load(game, workspace, current.Token, preferenceSnapshot));
                if (IsDisposed || current.IsCancellationRequested) return;
                _resources = index.Resources; RenderResources();
                foreach (string problem in index.Problems) RecordError("Resource Manager", new IOException(problem));
                stlStatus.Text = "Indexed " + _resources.Count + " resources" + (index.Problems.Count == 0 ? "." : "; " + index.Problems.Count + " issue(s). See Error List.");
                WriteOutput(stlStatus.Text, "Resource Manager");
            }
            catch (OperationCanceledException) { }
            catch (Exception error) { if (!IsDisposed && !current.IsCancellationRequested) RecordError("Resource Manager", error); }
            finally
            {
                if (ReferenceEquals(current, _resourceCancellation))
                { _resourceCancellation = null; if (!IsDisposed) { stpProgress.Style = ProgressBarStyle.Blocks; stpProgress.Value = 0; } }
                current.Dispose();
            }
        }

        private void RenderResources()
        {
            string filter = txtResourceSearch.Text.Trim();
            var matches = _resources.Where(r => filter.Length == 0 || r.Name.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0 || r.Source.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0 || r.Location.IndexOf(filter,StringComparison.OrdinalIgnoreCase) >= 0 || (r.Category ?? "").IndexOf(filter,StringComparison.OrdinalIgnoreCase) >= 0).ToArray();
            var hierarchy = ResourceBrowserTree.Build(matches);
            tvwResources.BeginUpdate();
            try
            {
                tvwResources.Nodes.Clear(); prgResource.SelectedObject = null;
                cboSelectedObject.Items.Clear(); cboSelectedObject.Items.Add("No resource selected"); cboSelectedObject.SelectedIndex = 0;
                var root = new TreeNode("Odyssey Resources") { Name = "Odyssey Resources" };
                tvwResources.Nodes.Add(root);
                // Preserve the designer's categories and defer each branch's UI nodes until it expands.
                foreach (string category in ResourceBrowserTree.Categories) root.Nodes.Add(new ResourceExplorerNode(hierarchy.Children[category]));
                var game = SelectedGame;
                root.Nodes["Game Installation"].ToolTipText = game == null ? "Select a target game, then Refresh." : game.GameName+Environment.NewLine+game.DirectoryPath;
                root.Nodes["Textures"].ToolTipText = "Loose files in the configured texture directory. Texture-pack ERF containers are under ERF Archives; packed textures remain inside their archive/type branches.";
                root.Nodes["Game Installation"].Nodes.Add(new TreeNode(game == null ? "Select a target game to browse resources." : game.GameName+(game.IsAvailable ? " — configured" : " — installation unavailable")) { ToolTipText = game == null ? "" : game.DirectoryPath });
                if (matches.Length == 0 && filter.Length > 0) root.Nodes.Add("No resources match this search.");
                root.Expand();
                if (filter.Length > 0 && matches.Length <= 200) ExpandResourceMatches(root);
                stlResourceCount.Text = "Resources: " + matches.Length + " / " + _resources.Count;
            }
            finally { tvwResources.EndUpdate(); }
            UpdateCommandStates();
        }

        private static void ExpandResourceMatches(TreeNode node)
        { node.Expand(); foreach (TreeNode child in node.Nodes) ExpandResourceMatches(child); }

        private void ResourceBeforeExpand(object sender, TreeViewCancelEventArgs e)
        {
            var node = e.Node as ResourceExplorerNode;
            if (node == null || node.Materialized) return;
            // Remove only the loading marker, preserving the installation information row.
            if (node.Nodes.Count > 0 && node.Nodes[0].Name == "pending") node.Nodes.RemoveAt(0);
            node.Nodes.AddRange(node.Branch.Children.Values.OrderBy(n => n.Resource != null && n.Children.Count == 0 ? 1 : 0).ThenBy(n => n.Name,StringComparer.OrdinalIgnoreCase).Select(n => (TreeNode)new ResourceExplorerNode(n)).ToArray());
            node.Materialized = true;
        }

        private sealed class ResourceExplorerNode : TreeNode
        {
            internal readonly ResourceBrowserNode Branch;
            internal bool Materialized;
            internal ResourceExplorerNode(ResourceBrowserNode branch) : base(branch.Name+(branch.ShowCount ? " ("+branch.Count+")" : ""))
            {
                Branch = branch; Name = branch.Name; Tag = branch.Resource;
                ToolTipText = branch.Location ?? (branch.Count == 0 ? "No indexed resources in this category." : branch.Count+" indexed files and archive entries.");
                if (branch.Children.Count > 0) Nodes.Add(new TreeNode("Expand to view resources") { Name = "pending" });
            }
        }

        private async void ExportSelectedResource()
        {
            var resource = tvwResources.SelectedNode == null ? null : tvwResources.SelectedNode.Tag as BrowserResource;
            if (resource == null || _exportBusy) return;
            using (var dialog = new SaveFileDialog { FileName = resource.Name, Filter = "All files (*.*)|*.*", OverwritePrompt = true })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                var manager = _session.App.Resources;
                _exportBusy = true; UpdateCommandStates();
                try
                {
                    _session.EnsureWritableOutput(dialog.FileName);
                    await Task.Run(() => ResourceBrowser.Export(resource, manager, dialog.FileName, true));
                    if (!IsDisposed) { stlStatus.Text = "Exported " + resource.Name; WriteOutput("Exported " + resource.Name + " to " + dialog.FileName, "Resource Manager"); }
                }
                catch (Exception error) { if (!IsDisposed) RecordError("Resource Manager", error); }
                finally { _exportBusy = false; if (!IsDisposed) UpdateCommandStates(); }
            }
        }

        private void LaunchSelectedGame()
        {
            try
            {
                DesktopGameLauncher.Launch(SelectedGame, this);
                WriteOutput("Started " + SelectedGame.GameName + ".", "Odyssey SDK");
            }
            catch (Exception error) { RecordError("Game launch", error); }
        }

        private bool CanExecuteDocument(DocumentCommand command)
        { var document = GetActiveEditor() as IDesktopDocument; return document != null && document.CanExecute(command); }
        private void ExecuteDocument(DocumentCommand command)
        {
            var document = GetActiveEditor() as IDesktopDocument;
            if (document == null || !document.CanExecute(command)) return;
            try { if (!document.Execute(command)) stlStatus.Text = command + " cancelled."; }
            catch (Exception error) { RecordError("Editor", error); }
            UpdateCommandStates();
        }
        private void SaveAllDocuments()
        {
            try
            {
                foreach (var document in _editorWindows.Values.OfType<IDesktopDocument>().ToArray())
                    if (document.CanExecute(DocumentCommand.Save) && !document.Execute(DocumentCommand.Save))
                    { stlStatus.Text = "Save All cancelled."; return; }
                if (_session.Project != null && !_session.Project.IsReadOnly) { _session.EnsureWritableOutput(_session.Project.ProjectFilePath); _session.Project.SaveProject(); }
                RememberProject();
                WriteOutput("Save All completed.");
            }
            catch (Exception error) { RecordError("Save All", error); }
            UpdateCommandStates();
        }

        private async Task ExecuteTerminalAsync()
        {
            string command = txtTerminalCommand.Text.Trim();
            if (_terminalBusy || command.Length == 0 || !_session.CurrentPreferences.EnableDeveloperTerminal) return;
            if (_session.CurrentPreferences.ConfirmDestructiveCommands && MessageBox.Show(this,command,"Run this terminal command?",MessageBoxButtons.OKCancel,MessageBoxIcon.Question) != DialogResult.OK) return;
            _terminalBusy = true;
            if (_session.CurrentPreferences.EnableCommandHistory && (_terminalHistory.Count == 0 || _terminalHistory[_terminalHistory.Count - 1] != command)) _terminalHistory.Add(command);
            if (_session.CurrentPreferences.EnableCommandHistory && _session.CurrentPreferences.PersistCommandHistory) try { TerminalHistoryStore.Append(HistoryPath,command,_session.CurrentPreferences.TerminalHistoryLimit,_session.EnsureWritableOutput); } catch (Exception e) { RecordError("Terminal history",e); }
            if (_terminalHistory.Count > _session.CurrentPreferences.TerminalHistoryLimit) _terminalHistory.RemoveAt(0);
            _historyPosition = _terminalHistory.Count; _historyDraft = ""; _historyDraftCaret = 0;
            txtTerminalCommand.Clear(); UpdateCommandStates();
            AppendTerminal("odyssey> " + command + Environment.NewLine, false);
            var game = SelectedGame;
            try
            {
                var settingsSnapshot = _session.CaptureSettings();
                int code = await Task.Run(() => _terminal.Execute(command, game, AppendTerminal, settingsSnapshot));
                if (!IsDisposed)
                {
                    AppendTerminal("[Exit code " + code + "]" + Environment.NewLine, code != 0);
                    if (code != 0) RecordError("Developer Terminal", new InvalidOperationException("Command failed (exit " + code + "): " + command + ". See Terminal for details."));
                }
            }
            catch (Exception error) { if (!IsDisposed) { AppendTerminal(error.Message + Environment.NewLine, true); RecordError("Developer Terminal", error); } }
            finally { _terminalBusy = false; if (IsDisposed) _terminal.Dispose(); else { UpdateCommandStates(); txtTerminalCommand.Focus(); } }
        }

        private async void TerminalKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; await ExecuteTerminalAsync(); return; }
            if (!_session.CurrentPreferences.EnableCommandHistory || (e.KeyCode != Keys.Up && e.KeyCode != Keys.Down)) return;
            e.SuppressKeyPress = true;
            if (_historyPosition == _terminalHistory.Count)
            { _historyDraft = txtTerminalCommand.Text; _historyDraftCaret = txtTerminalCommand.SelectionStart; }
            _historyPosition = Math.Max(0, Math.Min(_terminalHistory.Count, _historyPosition + (e.KeyCode == Keys.Up ? -1 : 1)));
            txtTerminalCommand.Text = _historyPosition == _terminalHistory.Count ? _historyDraft : _terminalHistory[_historyPosition];
            txtTerminalCommand.SelectionStart = _historyPosition == _terminalHistory.Count ? _historyDraftCaret : txtTerminalCommand.TextLength;
        }

        private void AppendTerminal(string text, bool error)
        {
            if (IsDisposed || Disposing || !IsHandleCreated) return;
            if (InvokeRequired) { try { BeginInvoke(new Action<string, bool>(AppendTerminal), text, error); } catch (InvalidOperationException) { } return; }
            rtbTerminal.SelectionStart = rtbTerminal.TextLength;
            rtbTerminal.SelectionColor = error ? System.Drawing.Color.OrangeRed : rtbTerminal.ForeColor;
            if (_session.CurrentPreferences.ShowTerminalTimeStamps && (rtbTerminal.TextLength == 0 || rtbTerminal.Text.EndsWith("\n",StringComparison.Ordinal))) text = "["+DateTime.Now.ToString("HH:mm:ss")+"] "+text;
            rtbTerminal.AppendText(text);
            if (rtbTerminal.TextLength > _session.CurrentPreferences.TerminalOutputLimit) { rtbTerminal.Select(0, rtbTerminal.TextLength - _session.CurrentPreferences.TerminalOutputLimit*4/5); rtbTerminal.SelectedText = ""; }
            rtbTerminal.SelectionStart = rtbTerminal.TextLength; rtbTerminal.ScrollToCaret();
        }

        private void WriteOutput(string message, string source)
        {
            if (IsDisposed || Disposing) return;
            if (InvokeRequired) { try { BeginInvoke(new Action<string, string>(WriteOutput), message, source); } catch (InvalidOperationException) { } return; }
            try { _session?.Log("Information",source,null,message); } catch (Exception logError) { System.Diagnostics.Debug.WriteLine(logError.Message); }
            _output.Add(new KeyValuePair<string, string>(source, "[" + DateTime.Now.ToString("HH:mm:ss") + "] [" + source + "] " + message + Environment.NewLine));
            if (_output.Count > 1000) _output.RemoveAt(0);
            RenderOutput();
        }
        private void RenderOutput()
        {
            string source = tscOutputSource.SelectedItem as string;
            rtbOutput.Text = String.Concat(_output.Where(p => source == "All Sources" || p.Key == source).Select(p => p.Value));
            rtbOutput.SelectionStart = rtbOutput.TextLength; rtbOutput.ScrollToCaret();
        }
        private void RecordError(string source, Exception error)
        {
            if (IsDisposed || Disposing) return;
            try { _session?.Log("Error",source,error); } catch (Exception logError) { WriteOutput("Could not save diagnostic log: "+logError.Message,"Logging"); }
            lvwErrors.Items.Add(new ListViewItem(new[] { "Error", error.GetType().Name, error.Message, "", source }));
            stlStatus.Text = source + ": " + error.Message;
            WriteOutput(error.Message, source);
        }

        private void RecentHistoryChanged(object sender, EventArgs e) { LoadRecentProjects(); }
        private void LoadRecentProjects()
        {
            try
            {
                var entries = _session.RecentProjects.Read();
                _recentProjects.Clear(); _recentProjects.AddRange(entries.Select(e => e.Path));
            }
            catch (Exception error) { RecordError("Recent projects", error); }
            RenderRecentProjects();
        }

        private void RememberProject()
        {
            if (_session.Project == null || !_session.Project.ProjectFileExists || !_session.RememberCurrentProject) return;
            string path = _session.Project.ProjectFilePath;
            if (String.Equals(_lastRememberedProjectPath, path, StringComparison.OrdinalIgnoreCase)) return;
            if (_recentProjects.Count > 0 && String.Equals(_recentProjects[0], path, StringComparison.OrdinalIgnoreCase)) { _lastRememberedProjectPath = path; return; }
            try
            {
                _session.RecentProjects.Record(path);
                _lastRememberedProjectPath = path;
            }
            catch (Exception error) { RecordError("Recent projects", error); }
        }

        private void RenderRecentProjects()
        {
            lvwRecentProjects.Items.Clear();
            foreach (string path in _recentProjects)
                lvwRecentProjects.Items.Add(new ListViewItem(new[] { Path.GetFileNameWithoutExtension(path), path }) { Tag = path });
        }

        private void OpenRecentProject()
        {
            if (lvwRecentProjects.SelectedItems.Count != 1) return;
            string path = (string)lvwRecentProjects.SelectedItems[0].Tag;
            try
            {
                var project = new clsProjectManager(path);
                project.ResolveModWorkspace();
                if (!CloseAllEditorWindows()) return;
                _session.SetProject(project);
                if (project.Project.KotorVersionIndex >= 0) _session.SelectGame(project.Project.KotorVersionIndex);
                WriteOutput("Opened project " + path + ".", "Odyssey SDK");
            }
            catch (Exception error) { RecordError("Open project", error); }
        }
    }
}
