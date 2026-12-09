// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Odyssey.Classes.Systems.ScriptSystem;

namespace OdysseyDesktop.Forms.EditorMenu
{
    public partial class OdysseyScriptEditorForm
    {
        private CancellationTokenSource buildCancel;
        public ScriptCompilerProfile CompilerProfile { get; private set; } = new ScriptCompilerProfile();
        public Func<ScriptCompilerProfile, ScriptCompilerProfile> RequestCompilerSettings { get; set; }
        public Task CurrentBuild { get; private set; }
        private string CompilerSettingsPath { get { return Path.Combine(Path.GetDirectoryName(session.SettingsPath), "script-compiler.xml"); } }
        private void InitializeBuild()
        {
            RequestCompilerSettings = EditCompilerSettings;
            Wire(() => StartBuild(false), tsbCompile, mnuSourceCompile); Wire(() => StartBuild(true), tsbCompileAll); Wire(() => { if (buildCancel != null) buildCancel.Cancel(); }, tsbCancelCompilation);
            tsbCompileAll.ToolTipText = "Compile all open NSS documents containing main or StartingConditional. Each uses its own selected game.";
            Wire(() => { var profile = RequestCompilerSettings(CompilerProfile.Clone()); if (profile == null) return; ConfigureCompiler(profile, true); }, tsbSettings);
            lvwBuildHistory.DoubleClick += delegate { Run(() => { if (lvwBuildHistory.SelectedItems.Count == 0) return; var result = lvwBuildHistory.SelectedItems[0].Tag as ScriptBuildResult; if (result != null) { Log("Compiler", result.Output + Environment.NewLine + String.Join(Environment.NewLine, result.Diagnostics)); tabDiagnostics.SelectedTab = tpgOutput; } }); };
        }
        private void LoadCompilerProfile() { try { if (File.Exists(CompilerSettingsPath)) ConfigureCompiler(ScriptCompilerProfile.Load(CompilerSettingsPath), false); } catch (Exception error) { Report(error); } }
        public void ConfigureCompiler(ScriptCompilerProfile profile, bool persist)
        {
            if (profile == null) throw new ArgumentNullException("profile"); var paths = (profile.IncludeDirectories ?? "").Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries).Select(p => Path.GetFullPath(p.Trim())).ToArray();
            if (persist) { if (session == null) throw new InvalidOperationException("Open the editor in a desktop SDK session."); profile.Save(CompilerSettingsPath); }
            CompilerProfile = profile.Clone(); includeDirectories.Clear(); includeDirectories.AddRange(paths); LoadReference(); RefreshAnalysis();
        }
        private ScriptCompilerProfile EditCompilerSettings(ScriptCompilerProfile draft)
        {
            using (var dialog = new Form { Text = "Script compiler and editor settings", Size = new Size(760, 560), StartPosition = FormStartPosition.CenterParent, MinimizeBox = false, MaximizeBox = false })
            {
                var properties = new PropertyGrid { Dock = DockStyle.Fill, SelectedObject = draft, HelpVisible = true, PropertySort = PropertySort.NoSort };
                var help = new Label { Dock = DockStyle.Top, Height = 64, Padding = new Padding(8), Text = "Choose the compiler you have installed and its documented arguments. Tokens: {input}, {output}, {directory}, {game}, {optimise}, {debug}. Path tokens are quoted automatically. Compilation uses a snapshot; your source files are not changed." };
                var footer = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 42, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(5) };
                var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel }; var ok = new Button { Text = "Save", DialogResult = DialogResult.OK }; var executable = new Button { Text = "Compiler...", Width = 100 }; var include = new Button { Text = "Include folder...", Width = 110 }; var output = new Button { Text = "Output folder...", Width = 110 }; var font = new Button { Text = "Editor font...", Width = 100 };
                executable.Click += delegate { using (var pick = new OpenFileDialog { Filter = "Executable (*.exe)|*.exe", CheckFileExists = true }) if (pick.ShowDialog(dialog) == DialogResult.OK) { draft.Executable = pick.FileName; properties.Refresh(); } };
                include.Click += delegate { if (fbdIncludeDirectory.ShowDialog(dialog) == DialogResult.OK) { draft.IncludeDirectories = String.IsNullOrWhiteSpace(draft.IncludeDirectories) ? fbdIncludeDirectory.SelectedPath : draft.IncludeDirectories + ";" + fbdIncludeDirectory.SelectedPath; properties.Refresh(); } };
                output.Click += delegate { using (var folder = new FolderBrowserDialog { Description = "Script build output directory" }) if (folder.ShowDialog(dialog) == DialogResult.OK) { draft.OutputDirectory = folder.SelectedPath; properties.Refresh(); } };
                Font chosenFont = null; font.Click += delegate { fntEditor.Font = chosenFont ?? rtbSourceCode.Font; if (fntEditor.ShowDialog(dialog) == DialogResult.OK) chosenFont = fntEditor.Font; };
                footer.Controls.AddRange(new Control[] { cancel, ok, executable, include, output, font }); dialog.Controls.Add(properties); dialog.Controls.Add(help); dialog.Controls.Add(footer); dialog.AcceptButton = ok; dialog.CancelButton = cancel;
                if (dialog.ShowDialog(this) != DialogResult.OK) return null; if (chosenFont != null) { rtbSourceCode.Font = chosenFont; pnlLineNumbers.Invalidate(); } return draft;
            }
        }
        private string BuildDirectory(ScriptTab document, string configuration)
        {
            string root = CompilerProfile.OutputDirectory;
            if (String.IsNullOrWhiteSpace(root))
            {
                var directory = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory); while (directory != null && !String.Equals(directory.Name, "Build", StringComparison.OrdinalIgnoreCase)) directory = directory.Parent;
                root = Path.Combine(directory == null ? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Build") : directory.FullName, "Scripts");
            }
            return Path.Combine(Path.GetFullPath(root), "K" + (document.Game + 1), configuration);
        }
        private void StartBuild(bool all) { if (buildCancel != null) return; CurrentBuild = CompileDocuments(all); }
        private async Task CompileDocuments(bool all)
        {
            var cancellation = new CancellationTokenSource(); buildCancel = cancellation; stpEditorProgress.Visible = true; stpEditorProgress.Style = ProgressBarStyle.Marquee; RefreshLabels();
            try
            {
                var documents = all ? Documents.Where(d => d.Source != null && ScriptAnalysis.Inspect(d.Source.Editor.Text, d.Name).Symbols.Any(s => s.Kind == "Function" && (s.Name == "main" || s.Name == "StartingConditional"))).ToArray() : active == null || active.Source == null ? new ScriptTab[0] : new[] { active };
                if (documents.Length == 0) throw new InvalidOperationException("Open an NSS script with a main or StartingConditional entry point to compile.");
                var profile = CompilerProfile.Clone(); bool optimise = chkOptimise.Checked, debug = chkDebugInformation.Checked, warnings = chkWarningsAsErrors.Checked; string configuration = Convert.ToString(cboConfiguration.SelectedItem) ?? "Custom"; profile.Validate(optimise, debug);
                if (documents.GroupBy(d => d.Game + ":" + d.Name.ToLowerInvariant()).Any(g => g.Count() > 1)) throw new InvalidOperationException("Two open scripts would write the same output. Close the unrelated copy before Compile All.");
                foreach (var document in documents)
                {
                    cancellation.Token.ThrowIfCancellationRequested(); if (document.Game < 0) throw new InvalidOperationException("Select K1 or K2 for " + document.Name + ".");
                    string directory = BuildDirectory(document, configuration); EnsureOutput(Path.Combine(directory, Path.ChangeExtension(document.Name, ".ncs")));
                    var snapshot = ScriptDependencySet.Resolve(new ScriptSource(document.Name, document.Source.GetBytes(), document.Path), name => ResolveSource(name, document), true, cancellation.Token);
                    Log("Compiler", "Compiling snapshot of " + document.Name + " for K" + (document.Game + 1) + " (" + snapshot.Sources.Count + " source files). Source files are unchanged.");
                    var result = await Task.Run(() => ScriptBuildService.Compile(profile, snapshot, document.Name, document.Game, directory, optimise, debug, warnings, cancellation.Token));
                    if (IsDisposed) return; diagnostics.RemoveAll(d => Path.GetFileName(d.File).Equals(document.Name, StringComparison.OrdinalIgnoreCase)); diagnostics.AddRange(result.Diagnostics); RenderDiagnostics();
                    lvwBuildHistory.Items.Insert(0, new ListViewItem(new[] { DateTime.Now.ToString("HH:mm:ss"), document.Name, "K" + (document.Game + 1), configuration, result.Success ? "Succeeded" : result.Cancelled ? "Cancelled" : "Failed", result.Duration.TotalSeconds.ToString("0.00") + " s", result.OutputPath }) { Tag = result });
                    Log("Compiler", result.Output + (result.Success ? "\r\nCompiled: " + result.OutputPath : "\r\nBuild did not produce a published NCS. Previous output was retained.") + "\r\n" + String.Join(Environment.NewLine, result.Diagnostics));
                    if (result.Success) { document.CompiledPath = result.OutputPath; document.CompiledSource = (byte[])snapshot.Sources[0].Bytes.Clone(); document.CompiledGame = document.Game; document.Bytecode = ""; if (document == active) Disassemble(); }
                    else tabDiagnostics.SelectedTab = tpgErrorList;
                    if (result.Cancelled) break;
                }
            }
            catch (OperationCanceledException) { if (!IsDisposed) Log("Compiler", "Compilation cancelled."); }
            catch (Exception error) { if (!IsDisposed) Report(error); }
            finally { if (buildCancel == cancellation) buildCancel = null; cancellation.Dispose(); if (!IsDisposed) { stpEditorProgress.Visible = false; RefreshLabels(); } }
        }
    }
}
