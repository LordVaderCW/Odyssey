// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Odyssey.Classes.Global.Application;
using Odyssey.Classes.Systems.Diagnostics;
using Odyssey.Classes.Systems.Editor.Archives;
using Odyssey.Classes.Systems.Editor.Modules;
using Odyssey.Classes.Systems.Resources;
using Odyssey.Classes.Systems.ScriptSystem;

namespace OdysseyDesktop.Forms.EditorMenu
{
    public partial class OdysseyModuleEditorForm
    {
        private CancellationTokenSource buildCancel;
        private ModuleBuildResult lastBuild;
        private string lastBuiltSourceHash;
        private int lastBuiltGame;
        private readonly List<string[]> validation = new List<string[]>();
        public Task CurrentOperation { get; private set; }
        public Func<OdysseyGameContext, int> LaunchGame { get; set; }
        private void InitializeBuild()
        {
            LaunchGame = game => OdysseyDesktop.Services.DesktopGameLauncher.Launch(game, this);
            cboBuildConfiguration.Items.Clear(); cboBuildConfiguration.Items.AddRange(new object[] { "Development", "Release", "Custom" }); cboBuildConfiguration.SelectedIndex = 0;
            cboOutputFormat.Items.Clear(); cboOutputFormat.Items.AddRange(new object[] { "MOD", "RIM", "Directory" }); cboOutputFormat.SelectedIndex = 0;
            chkCompileScripts.Checked = chkIncludeDependencies.Checked = chkOverwriteOutput.Checked = false; chkValidateBeforeBuild.Checked = chkIncludeSourceScripts.Checked = chkBackupExistingModule.Checked = chkGenerateManifest.Checked = chkGenerateBuildReport.Checked = true;
            chkIncludeDependencies.Text = "Include known GFF dependencies"; ttpModule.SetToolTip(chkIncludeDependencies, "Copies explicit script, dialogue and item/placement references. Dynamic scripts, model/texture chains and external module links need separate review.");
            ttpModule.SetToolTip(chkCompileScripts, "Uses script-compiler.xml from the desktop settings directory. Configure the executable and arguments in the Script Editor settings.");
            cboBuildConfiguration.SelectedIndexChanged += delegate { if (!rendering && cboBuildConfiguration.SelectedIndex < 2) { chkIncludeSourceScripts.Checked = cboBuildConfiguration.SelectedIndex == 0; SetDefaultBuildDirectory(); } };
            Wire(() => StartOperation(false), tsbBuild); btnBuildModule.Click += delegate { Run(() => StartOperation(false)); };
            Wire(() => StartOperation(true), tsbValidate, tsbValidateAreas, tsbValidateEvents, mnuExplorerValidate, mnuAreaValidate);
            Wire(() => { if (buildCancel != null) buildCancel.Cancel(); }, tsbCancelOperation);
            btnBrowseOutputDirectory.Click += delegate { if (fbdOutputDirectory.ShowDialog(this) == DialogResult.OK) txtOutputDirectory.Text = fbdOutputDirectory.SelectedPath; };
            btnOpenBuildDirectory.Click += delegate { Run(() => { string path = Path.GetFullPath(txtOutputDirectory.Text); if (!Directory.Exists(path)) throw new DirectoryNotFoundException("Build the module or choose an existing output directory first."); Process.Start(new ProcessStartInfo(path) { UseShellExecute = true }); }); };
            btnCleanBuild.Click += delegate { Run(() => { var result = lvwBuildResults.SelectedItems.Count > 0 ? lvwBuildResults.SelectedItems[0].Tag as ModuleBuildResult : lastBuild; if (result == null) return; if (!ConfirmAction("Delete only the unchanged files recorded for this build? Backups, compiler workspaces and unrelated files remain.\r\n" + result.OutputPath)) return; foreach (var artifact in result.Artifacts) session.EnsureWritableOutput(artifact.Path); ModuleBuildService.Clean(result); Log("Cleaned recorded artifacts for " + result.OutputPath); if (result == lastBuild) lastBuild = null; }); };
            Wire(TestModule, tsbTestModule);
            Wire(() => rtbOutput.Clear(), tsbClearOutput); Wire(() => { if (sfdBuildReport.ShowDialog(this) == DialogResult.OK) { session.EnsureWritableOutput(sfdBuildReport.FileName); ResourceFileWriter.Write(sfdBuildReport.FileName, new System.Text.UTF8Encoding(false).GetBytes(rtbOutput.Text), true, true); } }, tsbSaveOutput);
            Wire(() => { validation.Clear(); RefreshValidation(); }, tsbClearValidation);
            foreach (var item in new[] { tsbShowErrors, tsbShowWarnings, tsbShowMessages }) { item.CheckOnClick = true; item.Checked = true; item.CheckedChanged += delegate { RefreshValidation(); }; }
            lvwValidation.DoubleClick += delegate { Run(() => { if (lvwValidation.SelectedItems.Count > 0) EditResource(lvwValidation.SelectedItems[0].SubItems[2].Text, true); }); };
            lvwDependencies.DoubleClick += delegate { Run(() => { if (lvwDependencies.SelectedItems.Count > 0) EditResource(lvwDependencies.SelectedItems[0].SubItems[0].Text, true); }); };
            lvwBuildResults.DoubleClick += delegate { if (lvwBuildResults.SelectedItems.Count > 0) { var result = (ModuleBuildResult)lvwBuildResults.SelectedItems[0].Tag; Log(String.Join(Environment.NewLine, result.Messages) + Environment.NewLine + String.Join(Environment.NewLine, result.Artifacts.Select(a => a.Path + " SHA256 " + a.SHA256 + (String.IsNullOrEmpty(a.BackupPath) ? "" : " Backup: " + a.BackupPath)))); tabDiagnostics.SelectedTab = tpgOutput; } };
        }
        private void SetDefaultBuildDirectory()
        { if (Document == null) return; var directory = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory); while (directory != null && !directory.Name.Equals("Build", StringComparison.OrdinalIgnoreCase)) directory = directory.Parent; txtOutputDirectory.Text = Path.Combine(directory == null ? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Build") : directory.FullName, "Modules", Document.GameIndex < 0 ? "Unspecified" : "K" + (Document.GameIndex + 1), cboBuildConfiguration.Text); txtOutputName.Text = Path.GetFileNameWithoutExtension(Document.Archive.Name); }
        private ArchiveResource ResolveGameResource(string name)
        { if (session == null || Document.GameIndex < 0 || !session.App.GetGame(Document.GameIndex).IsAvailable) return null; byte[] bytes = session.App.Resources.GetGameResource(Document.GameIndex, Path.GetFileNameWithoutExtension(name), Path.GetExtension(name).TrimStart('.')); return bytes == null ? null : ArchiveResource.FromFileName(name, bytes); }
        private static string Hash(byte[] bytes) { using (var algorithm = System.Security.Cryptography.SHA256.Create()) return BitConverter.ToString(algorithm.ComputeHash(bytes)).Replace("-", ""); }
        private void StartOperation(bool validate) { if (buildCancel != null) return; CommitPending(); CurrentOperation = RunOperation(validate); }
        private async Task RunOperation(bool validateOnly)
        {
            var cancellation = new CancellationTokenSource(); buildCancel = cancellation; stpModuleProgress.Visible = true; stpModuleProgress.Style = ProgressBarStyle.Marquee; UpdateState();
            try
            {
                if (session == null) throw new InvalidOperationException("Bind the SDK session first."); byte[] bytes = Document.Archive.GetBytes(); var module = ModuleDocument.Load(bytes, Document.Archive.Name, Document.GameIndex, false); var settings = session.CaptureSettings(); string sourceHash = Hash(bytes); string configuration = cboBuildConfiguration.Text;
                string format = validateOnly ? "MOD" : cboOutputFormat.Text; string outputName = validateOnly ? "validation" : txtOutputName.Text.Trim(); if (outputName != Path.GetFileName(outputName) || String.IsNullOrWhiteSpace(outputName) || outputName == "." || outputName == "..") throw new ArgumentException("Use an output name without directories.");
                var options = new ModuleBuildOptions { Format = format, OutputPath = Path.Combine(Path.GetFullPath(validateOnly ? Path.GetTempPath() : txtOutputDirectory.Text), outputName + (format == "Directory" ? "" : "." + format.ToLowerInvariant())), Validate = chkValidateBeforeBuild.Checked, CompileScripts = chkCompileScripts.Checked, IncludeKnownDependencies = chkIncludeDependencies.Checked, IncludeSourceScripts = chkIncludeSourceScripts.Checked, Backup = chkBackupExistingModule.Checked, Overwrite = chkOverwriteOutput.Checked, WriteManifest = chkGenerateManifest.Checked, WriteReport = chkGenerateBuildReport.Checked };
                ScriptCompilerProfile profile = null; if (!validateOnly) { session.EnsureWritableOutput(options.OutputPath); if (String.Equals(Path.GetFullPath(options.OutputPath), Document.Archive.SourcePath, StringComparison.OrdinalIgnoreCase)) throw new IOException("Build to a separate output. Use Save to update the source module."); string profilePath = Path.Combine(Path.GetDirectoryName(session.SettingsPath), "script-compiler.xml"); if (options.CompileScripts && File.Exists(profilePath)) profile = ScriptCompilerProfile.Load(profilePath); }
                var rows = new List<string[]>(); ModuleDependency[] dependencies = null; ModuleBuildResult result = null;
                await Task.Run(() => { using (var app = new clsMain()) { app.Initialize(settings); Func<string, ArchiveResource> resolver = name => { cancellation.Token.ThrowIfCancellationRequested(); if (module.GameIndex < 0 || !app.GetGame(module.GameIndex).IsAvailable) return null; byte[] payload = app.Resources.GetGameResource(module.GameIndex, Path.GetFileNameWithoutExtension(name), Path.GetExtension(name).TrimStart('.')); return payload == null ? null : ArchiveResource.FromFileName(name, payload); };
                    if (validateOnly) {
                        foreach (string error in module.Validate()) rows.Add(new[] { "Error", "MODULE", "module.ifo", error });
                        int skipped = 0; foreach (var resource in module.Archive.Resources) { cancellation.Token.ThrowIfCancellationRequested(); var report = ResourceHeaderInspector.Inspect(resource.Name, resource.GetBytes()); foreach (string error in report.Errors) rows.Add(new[] { "Error", "RESOURCE", resource.Name, error }); foreach (string warning in report.Warnings) rows.Add(new[] { "Warning", "RESOURCE", resource.Name, warning }); skipped += report.SkippedChecks.Count; }
                        try { dependencies = ModuleBuildService.InspectDependencies(module, resolver, cancellation.Token).ToArray(); } catch (OperationCanceledException) { throw; } catch (Exception error) { dependencies = new ModuleDependency[0]; rows.Add(new[] { "Error", "DEPENDENCIES", "", "Dependency inspection could not complete: " + error.Message + " Fix malformed resources, then validate again." }); }
                        foreach (var dependency in dependencies.Where(d => !d.Resolved)) rows.Add(new[] { "Warning", "REFERENCE", dependency.Owner, "Could not find " + dependency.Name + " in this module or the configured game. Import it or confirm how it is supplied at runtime." });
                        rows.Add(new[] { "Message", "SCOPE", "", "Checked archive/resource structure and explicit GFF references. Combat behaviour, scripts, room geometry and dynamic dependencies require in-game testing. " + skipped + " format checks were unavailable." });
                    } else result = ModuleBuildService.Build(module, options, resolver, profile, cancellation.Token);
                } }, cancellation.Token);
                if (IsDisposed) return;
                if (validateOnly) { validation.Clear(); validation.AddRange(rows); RefreshValidation(); ShowDependencies(dependencies); tabDiagnostics.SelectedTab = tpgValidation; Log("Validation finished: " + rows.Count(r => r[0] == "Error") + " errors, " + rows.Count(r => r[0] == "Warning") + " warnings. See each explanation and the scope message."); }
                else { lastBuild = result; lastBuiltSourceHash = sourceHash; lastBuiltGame = module.GameIndex; lvwBuildResults.Items.Add(new ListViewItem(new[] { DateTime.Now.ToString("HH:mm:ss"), configuration, result.Success ? "Published" : result.Cancelled ? "Cancelled" : "Failed", result.ResourceCount.ToString(), result.Duration.TotalSeconds.ToString("0.0") + " s", result.OutputPath }) { Tag = result }); foreach (string message in result.Messages) Log(message); tabDiagnostics.SelectedTab = result.Success ? tpgBuildResults : tpgOutput; }
            }
            catch (OperationCanceledException) { if (!IsDisposed) Log("Operation cancelled before completion."); }
            catch (Exception error) { if (!IsDisposed) Report(error); }
            finally { buildCancel = null; cancellation.Dispose(); if (!IsDisposed) { stpModuleProgress.Visible = false; UpdateState(); } }
        }
        private void RefreshValidation()
        { lvwValidation.Items.Clear(); foreach (var row in validation) if (row[0] == "Error" ? tsbShowErrors.Checked : row[0] == "Warning" ? tsbShowWarnings.Checked : tsbShowMessages.Checked) lvwValidation.Items.Add(new ListViewItem(row)); stlErrors.Text = validation.Count(r => r[0] == "Error") + " errors"; stlWarnings.Text = validation.Count(r => r[0] == "Warning") + " warnings"; }
        private void ShowDependencies(IEnumerable<ModuleDependency> dependencies)
        { tvwDependencies.Nodes.Clear(); lvwDependencies.Items.Clear(); var groups = new Dictionary<string, TreeNode>(); foreach (var dependency in dependencies ?? Enumerable.Empty<ModuleDependency>()) { TreeNode parent; if (!groups.TryGetValue(dependency.Owner, out parent)) { parent = tvwDependencies.Nodes.Add(dependency.Owner); groups.Add(dependency.Owner, parent); } string status = dependency.InModule ? "In module" : dependency.Resolved ? "In configured game" : "Missing"; parent.Nodes.Add(dependency.Name + " — " + status); lvwDependencies.Items.Add(new ListViewItem(new[] { dependency.Name, Path.GetExtension(dependency.Name), dependency.Owner, status })); } tvwDependencies.ExpandAll(); }
        private void TestModule()
        {
            CommitPending(); if (lastBuild == null || !lastBuild.Success) throw new InvalidOperationException("Build a MOD successfully before testing."); if (Document.GameIndex != lastBuiltGame || Hash(Document.Archive.GetBytes()) != lastBuiltSourceHash) throw new InvalidOperationException("The module has changed since this build. Rebuild before testing.");
            var game = session.App.GetGame(Document.GameIndex); var plan = ModuleDeploymentService.Prepare(lastBuild, game);
            if (!ConfirmAction("Install this built MOD and launch " + game.GameName + "?\r\n" + plan.DestinationPath + "\r\n" + (plan.ReplacesExisting ? "The existing MOD will be backed up." : "This creates a new MOD file.") + "\r\nAfter loading a save, enter: " + plan.WarpCommand + "\r\nThis does not automatically load a save or warp the player.")) return;
            string backup = ModuleDeploymentService.Install(plan, game); Log("Installed test MOD: " + plan.DestinationPath + (String.IsNullOrEmpty(backup) ? "" : "; backup: " + backup)); int pid = LaunchGame(game); Log("Game launched (PID " + pid + "). Load a save and type: " + plan.WarpCommand); tabDiagnostics.SelectedTab = tpgOutput;
        }
    }
}
