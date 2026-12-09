// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Odyssey.Classes.Global.Application;
using Odyssey.Classes.Global.Settings;
using Odyssey.Classes.Systems.Diagnostics;
using OdysseyDesktop.Services;

namespace OdysseyDesktop.Forms.GameMenu
{
    public partial class OdysseyConfigureGameInstallationForm : IDesktopSessionForm
    {
        private DesktopSession session;
        private readonly List<GameInstallationProfile> profiles = new List<GameInstallationProfile>();
        private readonly Dictionary<string, TextBox> paths = new Dictionary<string, TextBox>();
        private readonly Dictionary<string, CheckBox> flags = new Dictionary<string, CheckBox>();
        private readonly Dictionary<string, DiagnosticReport> reports = new Dictionary<string, DiagnosticReport>();
        private GameInstallationProfile selected;
        private DiagnosticReport shownReport;
        private string loadedRoot;
        private int loadedGame;
        private bool loading, busy;

        private void InitializeSdkForm()
        {
            BindPath("DirectoryPath", txtInstallationPath, btnBrowseInstallation, false);
            BindPath("ExecutablePath", txtGameExecutable, btnBrowseExecutable, true);
            BindPath("KeyFile", txtKeyFile, btnBrowseKeyFile, true);
            BindPath("DataDirectory", txtDataDirectory, btnBrowseDataDirectory, false);
            BindPath("TalkTable", txtTalkTable, btnBrowseTalkTable, true);
            BindPath("ModulesDirectory", txtModulesDirectory, btnBrowseModulesDirectory, false);
            BindPath("OverrideDirectory", txtOverrideDirectory, btnBrowseOverrideDirectory, false);
            BindPath("TextureDirectory", txtTextureDirectory, btnBrowseTextureDirectory, false);
            BindPath("LipsDirectory", txtLipsDirectory, btnBrowseLipsDirectory, false);
            BindPath("MusicDirectory", txtMusicDirectory, btnBrowseMusicDirectory, false);
            BindPath("VoiceDirectory", txtVoiceDirectory, btnBrowseVoiceDirectory, false);
            BindPath("SoundsDirectory", txtSoundsDirectory, btnBrowseSoundsDirectory, false);
            BindPath("MoviesDirectory", txtMoviesDirectory, btnBrowseMoviesDirectory, false);
            BindPath("SaveGamesDirectory", txtSaveGamesDirectory, btnBrowseSaveGamesDirectory, false);
            BindPath("WorkingDirectory", txtWorkingDirectory, btnBrowseWorkingDirectory, false);
            BindPath("ConfigurationFile", txtGameConfigurationFile, btnBrowseGameConfiguration, true);
            BindFlag("ProtectGameResources", chkProtectGameResources);
            BindFlag("ValidateOnStartup", chkValidateOnStartup);
            BindFlag("ValidateBeforeLaunch", chkValidateBeforeLaunch);
            BindFlag("MinimiseOnLaunch", chkMinimiseOnLaunch);
            BindFlag("RestoreOnExit", chkRestoreOnExit);
            BindFlag("MonitorGameProcess", chkMonitorGameProcess);
            BindFlag("BackupConfiguration", chkBackupGameConfiguration);
            txtDisplayName.TextChanged += CaptureSettings;
            txtLaunchArguments.TextChanged += CaptureSettings;
            cboDistribution.SelectedIndexChanged += CaptureSettings;
            cboTargetGame.SelectedIndexChanged += delegate { CaptureSettings(this, EventArgs.Empty); RebaseDefaults(); };
            txtInstallationPath.Leave += delegate { RebaseDefaults(); };
            lvwInstallations.SelectedIndexChanged += delegate {
                if (loading || busy) return;
                CaptureSettings(this, EventArgs.Empty);
                selected = lvwInstallations.SelectedItems.Count == 1 ? lvwInstallations.SelectedItems[0].Tag as GameInstallationProfile : null;
                ShowSelected();
            };
            lvwInstallations.MouseDown += delegate(object sender, MouseEventArgs e) {
                if (e.Button == MouseButtons.Right) { var item = lvwInstallations.GetItemAt(e.X, e.Y); if (item != null) item.Selected = true; }
            };
            btnAddInstallation.Click += delegate { AddInstallation(); };
            mnuInstallationAdd.Click += delegate { AddInstallation(); };
            btnRemoveInstallation.Click += delegate { RemoveInstallation(); };
            mnuInstallationRemove.Click += delegate { RemoveInstallation(); };
            btnSetDefault.Click += delegate { SetDefault(); };
            mnuInstallationSetDefault.Click += delegate { SetDefault(); };
            btnAutoDetect.Click += async delegate { await AutoDetectAsync(); };
            btnRestoreResourcePaths.Click += delegate { Run(delegate { selected.RestoreResourcePaths(); reports.Remove(selected.Id); ShowSelected(); }); };
            btnValidateResourcePaths.Click += async delegate { await ValidateAsync(false, false); };
            btnValidateInstallation.Click += async delegate { await ValidateAsync(false, true); };
            mnuInstallationValidate.Click += async delegate { await ValidateAsync(false, true); };
            btnValidateAll.Click += async delegate { await ValidateAsync(true, true); };
            btnClearValidation.Click += delegate { if (selected != null) reports.Remove(selected.Id); ShowReport(null); UpdateListStatus(); UpdateControls(); };
            btnExportValidation.Click += delegate { ExportReport(); };
            lvwValidationResults.SelectedIndexChanged += delegate {
                if (lvwValidationResults.SelectedItems.Count == 1) rtbValidationDetails.Text = lvwValidationResults.SelectedItems[0].SubItems[2].Text;
            };
            btnApply.Click += delegate { Apply(); };
            btnOK.Click += delegate { if (Apply()) { DialogResult = DialogResult.OK; Close(); } };
            btnTestLaunch.Click += delegate { Launch(); };
            mnuInstallationLaunch.Click += delegate { Launch(); };
            btnOpenGameConfiguration.Click += delegate { OpenConfiguration(); };
            mnuInstallationOpenDirectory.Click += delegate { Run(delegate { Process.Start(new ProcessStartInfo(Path.GetFullPath(selected.DirectoryPath)) { UseShellExecute = true }); }); };
            mnuInstallationCopyPath.Click += delegate { Run(delegate { Clipboard.SetText(selected.DirectoryPath ?? ""); }); };
            mnuInstallationRefresh.Click += delegate { UpdateListStatus(); ShowSelected(); };
            cmsInstallations.Opening += delegate { UpdateControls(); };
            FormClosing += delegate(object sender, FormClosingEventArgs e) {
                if (busy) { e.Cancel = true; DialogResult = DialogResult.None; lblOperationStatus.Text = "Wait for the current operation to finish."; }
            };
            ttpInstallation.SetToolTip(chkRestoreOnExit, "Requires Monitor game process. Restores the desktop window when the launched process exits.");
            ttpInstallation.SetToolTip(btnSetDefault, "Select the installation used by the SDK for this game (K1 or K2).");
            UpdateControls();
        }

        public void BindSession(DesktopSession value)
        {
            if (value == null) throw new ArgumentNullException("value");
            session = value; profiles.Clear(); profiles.AddRange(session.GetInstallations()); reports.Clear();
            selected = profiles.FirstOrDefault(p => p.GameVersion == session.GameIndex && p.IsDefault) ?? profiles.FirstOrDefault();
            RenderList(); ShowSelected();
        }

        private static PropertyInfo Property(string name) { return typeof(GameInstallationProfile).GetProperty(name); }
        private void BindPath(string name, TextBox box, Button browse, bool file)
        {
            paths.Add(name, box); box.TextChanged += CaptureSettings;
            browse.Click += delegate { Run(delegate {
                if (file)
                {
                    OpenFileDialog dialog = name == "ExecutablePath" ? ofdGameExecutable : ofdResourceFile;
                    dialog.FileName = box.Text;
                    dialog.Filter = name == "ExecutablePath" ? "Executables (*.exe)|*.exe" : name == "KeyFile" ? "KEY files (*.key)|*.key" : name == "TalkTable" ? "Talk tables (*.tlk)|*.tlk" : "Configuration files (*.ini)|*.ini|All files (*.*)|*.*";
                    if (dialog.ShowDialog(this) == DialogResult.OK) box.Text = dialog.FileName;
                }
                else
                {
                    fbdGameDirectory.SelectedPath = Directory.Exists(box.Text) ? box.Text : "";
                    if (fbdGameDirectory.ShowDialog(this) == DialogResult.OK) box.Text = fbdGameDirectory.SelectedPath;
                }
                if (name == "DirectoryPath") RebaseDefaults();
            }); };
        }
        private void BindFlag(string name, CheckBox box) { flags.Add(name, box); box.CheckedChanged += CaptureSettings; }

        private void CaptureSettings(object sender, EventArgs e)
        {
            if (loading || selected == null) return;
            bool changed = SetValue("DisplayName", txtDisplayName.Text.Trim());
            changed |= SetValue("GameVersion", cboTargetGame.SelectedIndex);
            changed |= SetValue("Distribution", cboDistribution.SelectedItem as string ?? "Unknown");
            changed |= SetValue("LaunchArguments", txtLaunchArguments.Text);
            foreach (var pair in paths) changed |= SetValue(pair.Key, pair.Value.Text.Trim());
            foreach (var pair in flags) changed |= SetValue(pair.Key, pair.Value.Checked);
            if (!changed) return;
            reports.Remove(selected.Id); txtInstallationStatus.Text = "Changes need validation";
            if (shownReport != null) ShowReport(null);
            UpdateListStatus(); UpdateControls();
        }

        private bool SetValue(string name, object value)
        {
            var property = Property(name);
            if (Equals(property.GetValue(selected, null), value)) return false;
            property.SetValue(selected, value, null); return true;
        }

        private void RebaseDefaults()
        {
            if (loading || selected == null || selected.GameVersion < 0) return;
            Run(delegate {
                var before = GameInstallationService.Create(loadedGame, loadedRoot);
                var after = GameInstallationService.Create(selected.GameVersion, selected.DirectoryPath);
                foreach (string key in paths.Keys.Where(k => k != "DirectoryPath"))
                {
                    string current = (string)Property(key).GetValue(selected, null);
                    string original = (string)Property(key).GetValue(before, null);
                    if (String.IsNullOrWhiteSpace(current) || String.Equals(current, original, StringComparison.OrdinalIgnoreCase))
                        Property(key).SetValue(selected, Property(key).GetValue(after, null), null);
                }
                ShowSelected();
            });
        }

        private void ShowSelected()
        {
            loading = true;
            try
            {
                txtDisplayName.Text = selected == null ? "" : selected.DisplayName;
                cboTargetGame.SelectedIndex = selected == null ? -1 : selected.GameVersion;
                cboDistribution.SelectedItem = selected == null ? "Unknown" : selected.Distribution;
                txtLaunchArguments.Text = selected == null ? "" : selected.LaunchArguments;
                foreach (var pair in paths) pair.Value.Text = selected == null ? "" : (string)Property(pair.Key).GetValue(selected, null) ?? "";
                foreach (var pair in flags) pair.Value.Checked = selected != null && (bool)Property(pair.Key).GetValue(selected, null);
                loadedRoot = selected == null ? "" : selected.DirectoryPath; loadedGame = selected == null ? 0 : selected.GameVersion;
                string version = null;
                if (selected != null && File.Exists(txtGameExecutable.Text))
                    try { version = FileVersionInfo.GetVersionInfo(txtGameExecutable.Text).FileVersion; } catch (Exception) { }
                txtGameVersion.Text = String.IsNullOrEmpty(version) ? "Not reported by executable" : version;
                DiagnosticReport report;
                ShowReport(selected != null && reports.TryGetValue(selected.Id, out report) ? report : null);
            }
            finally { loading = false; UpdateControls(); }
        }

        private void RenderList()
        {
            loading = true; lvwInstallations.BeginUpdate();
            try
            {
                lvwInstallations.Items.Clear();
                foreach (var profile in profiles)
                {
                    var item = new ListViewItem(new[] { profile.DisplayName, "Not validated" }) { Tag = profile };
                    lvwInstallations.Items.Add(item); item.Selected = ReferenceEquals(profile, selected);
                }
                UpdateListStatus();
            }
            finally { lvwInstallations.EndUpdate(); loading = false; }
        }
        private void UpdateListStatus()
        {
            foreach (ListViewItem item in lvwInstallations.Items)
            {
                var profile = (GameInstallationProfile)item.Tag; DiagnosticReport report;
                item.Text = profile.DisplayName + (profile.IsDefault ? " [K" + (profile.GameVersion + 1) + " default]" : "");
                item.SubItems[1].Text = reports.TryGetValue(profile.Id, out report) ? (report.Passed ? (report.Warnings.Count == 0 ? "Ready" : "Ready with warnings") : "Needs attention") : "Not validated";
            }
            lblInstallationCount.Text = "Registered installations: " + profiles.Count;
        }
        private void UpdateControls()
        {
            bool has = session != null && selected != null && !busy;
            tabInstallationConfiguration.Enabled = has;
            btnRemoveInstallation.Enabled = btnSetDefault.Enabled = has;
            btnAddInstallation.Enabled = btnAutoDetect.Enabled = session != null && !busy;
            lvwInstallations.Enabled = !busy;
            btnApply.Enabled = btnOK.Enabled = session != null && !busy;
            btnValidateAll.Enabled = session != null && profiles.Count > 0 && !busy;
            btnCancel.Enabled = !busy;
            btnExportValidation.Enabled = has && shownReport != null;
            chkRestoreOnExit.Enabled = chkMonitorGameProcess.Checked;
            mnuInstallationAdd.Enabled = btnAddInstallation.Enabled;
            mnuInstallationRemove.Enabled = mnuInstallationSetDefault.Enabled = mnuInstallationValidate.Enabled = mnuInstallationLaunch.Enabled =
                mnuInstallationOpenDirectory.Enabled = mnuInstallationCopyPath.Enabled = has;
            mnuInstallationRefresh.Enabled = !busy;
        }
        private void AddInstallation()
        {
            if (session == null || busy) return;
            selected = GameInstallationService.Create(session.GameIndex < 0 ? 0 : session.GameIndex, "");
            selected.IsDefault = !profiles.Any(p => p.GameVersion == selected.GameVersion);
            profiles.Add(selected); RenderList(); ShowSelected(); txtInstallationPath.Focus();
        }
        private void RemoveInstallation()
        {
            if (selected == null || busy) return;
            profiles.Remove(selected); selected = profiles.FirstOrDefault(); RenderList(); ShowSelected();
        }
        private void SetDefault()
        {
            if (selected == null || busy) return;
            foreach (var profile in profiles.Where(p => p.GameVersion == selected.GameVersion)) profile.IsDefault = ReferenceEquals(profile, selected);
            UpdateListStatus();
        }

        private async Task AutoDetectAsync()
        {
            if (busy || session == null) return;
            busy = true; UpdateControls(); prgOperation.Style = ProgressBarStyle.Marquee;
            try
            {
                string[] roots = profiles.Select(p => p.DirectoryPath).ToArray();
                var found = await Task.Run(() => GameInstallationService.Discover(roots));
                if (IsDisposed) return;
                int count = 0;
                foreach (var profile in found)
                {
                    if (profiles.Any(p => p.GameVersion == profile.GameVersion && String.Equals(p.DirectoryPath, profile.DirectoryPath, StringComparison.OrdinalIgnoreCase))) continue;
                    profile.IsDefault = !profiles.Any(p => p.GameVersion == profile.GameVersion); profiles.Add(profile); count++;
                }
                if (selected == null) selected = profiles.FirstOrDefault();
                RenderList(); ShowSelected(); lblOperationStatus.Text = "Found " + count + " additional installation(s). Apply to save registrations.";
            }
            catch (Exception error) { if (!IsDisposed) ShowError(error); }
            finally { busy = false; if (!IsDisposed) { prgOperation.Style = ProgressBarStyle.Blocks; UpdateControls(); } }
        }

        private async Task ValidateAsync(bool all, bool inspectCatalog)
        {
            if (busy || session == null || (!all && selected == null)) return;
            CaptureSettings(this, EventArgs.Empty); RebaseDefaults();
            var inputs = (all ? profiles : new List<GameInstallationProfile> { selected }).Select(p => p.Clone()).ToArray();
            busy = true; UpdateControls(); prgOperation.Style = ProgressBarStyle.Marquee;
            try
            {
                var results = await Task.Run(() => inputs.Select(p => new { Profile = p, Report = GameInstallationService.Validate(p, inspectCatalog) }).ToArray());
                if (IsDisposed) return;
                foreach (var result in results) reports[result.Profile.Id] = result.Report;
                if (all)
                {
                    var combined = new DiagnosticReport();
                    foreach (var result in results)
                    {
                        string prefix = result.Profile.DisplayName + ": ";
                        combined.Checks.AddRange(result.Report.Checks.Select(s => prefix + s)); combined.Errors.AddRange(result.Report.Errors.Select(s => prefix + s));
                        combined.Warnings.AddRange(result.Report.Warnings.Select(s => prefix + s)); combined.Notes.AddRange(result.Report.Notes.Select(s => prefix + s));
                    }
                    ShowReport(combined);
                }
                else ShowReport(results[0].Report);
                UpdateListStatus(); tabInstallationConfiguration.SelectedTab = tpgValidation;
                lblOperationStatus.Text = "Validation completed. Review missing paths before launching.";
            }
            catch (Exception error) { if (!IsDisposed) ShowError(error); }
            finally { busy = false; if (!IsDisposed) { prgOperation.Style = ProgressBarStyle.Blocks; UpdateControls(); } }
        }

        private void ShowReport(DiagnosticReport report)
        {
            shownReport = report; lvwValidationResults.Items.Clear();
            if (report == null)
            {
                txtInstallationStatus.Text = "Not validated"; lblValidationSummary.Text = "Checks: 0 | Passed: 0 | Warnings: 0 | Errors: 0";
                rtbValidationDetails.Text = "No validation checks have been performed for these settings."; return;
            }
            AddFindings("Passed", report.Checks); AddFindings("Warning", report.Warnings); AddFindings("Error", report.Errors); AddFindings("Information", report.Notes);
            txtInstallationStatus.Text = report.Passed ? (report.Warnings.Count == 0 ? "Paths available" : "Available with " + report.Warnings.Count + " warning(s)") : "Needs attention — see Validation";
            lblValidationSummary.Text = "Checks: " + (report.Checks.Count + report.Warnings.Count + report.Errors.Count) + " | Passed: " + report.Checks.Count + " | Warnings: " + report.Warnings.Count + " | Errors: " + report.Errors.Count;
            rtbValidationDetails.Text = ReportText(report);
        }
        private void AddFindings(string severity, IEnumerable<string> messages)
        { foreach (string message in messages) lvwValidationResults.Items.Add(new ListViewItem(new[] { message.Split(':')[0], severity, message })); }
        private static string ReportText(DiagnosticReport report)
        {
            var text = new StringBuilder("Odyssey installation validation\r\n");
            foreach (string item in report.Checks) text.AppendLine("PASS: " + item);
            foreach (string item in report.Warnings) text.AppendLine("WARNING: " + item);
            foreach (string item in report.Errors) text.AppendLine("ERROR: " + item);
            foreach (string item in report.Notes) text.AppendLine("NOTE: " + item);
            return text.ToString();
        }
        private void ExportReport()
        {
            if (shownReport == null) return;
            Run(delegate {
                if (sfdValidationReport.ShowDialog(this) != DialogResult.OK) return;
                session.EnsureWritableOutput(sfdValidationReport.FileName);
                if (selected != null) GameInstallationService.EnsureWritableOutput(selected, sfdValidationReport.FileName);
                GameInstallationService.SaveValidationReport(shownReport, sfdValidationReport.FileName, true);
                lblOperationStatus.Text = "Validation report saved.";
            });
        }
        private bool Apply()
        {
            if (session == null || busy) return false;
            CaptureSettings(this, EventArgs.Empty); RebaseDefaults(); erpInstallation.Clear();
            try
            {
                session.ApplyInstallations(profiles, selected == null ? session.GameIndex : selected.GameVersion);
                string id = selected == null ? null : selected.Id;
                profiles.Clear(); profiles.AddRange(session.GetInstallations()); selected = profiles.FirstOrDefault(p => p.Id == id) ?? profiles.FirstOrDefault();
                RenderList(); ShowSelected(); lblOperationStatus.Text = "Installation settings saved and applied to the SDK.";
                return true;
            }
            catch (Exception error) { ShowError(error); erpInstallation.SetError(txtInstallationPath, error.Message); return false; }
        }
        private void Launch()
        {
            if (selected == null) return;
            CaptureSettings(this, EventArgs.Empty); RebaseDefaults();
            Run(delegate { int pid = DesktopGameLauncher.Launch(new OdysseyGameContext(selected.GameVersion, selected.DirectoryPath, selected), Owner ?? this); lblOperationStatus.Text = "Game launched. PID: " + pid; });
        }
        private void OpenConfiguration()
        {
            if (selected == null) return;
            CaptureSettings(this, EventArgs.Empty); RebaseDefaults();
            Run(delegate {
                string backup = GameInstallationService.BackupConfiguration(selected);
                string path = selected.Resolve(selected.ConfigurationFile, selected.GameVersion == 0 ? "swkotor.ini" : "swkotor2.ini");
                Process.Start(new ProcessStartInfo("notepad.exe", "\"" + path + "\"") { UseShellExecute = true });
                lblOperationStatus.Text = backup == null ? "Configuration opened in Notepad." : "Backup saved: " + backup;
            });
        }
        private void Run(Action action) { try { action(); } catch (Exception error) { ShowError(error); } }
        private void ShowError(Exception error) { lblOperationStatus.Text = error.Message; rtbValidationDetails.Text = error.Message; }
    }
}
