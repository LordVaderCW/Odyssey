// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Odyssey.Classes.Global.Application;
using Odyssey.Classes.Systems.Diagnostics;
using Odyssey.Classes.Systems.ModuleSystem;
using OdysseyDesktop.Services;
namespace OdysseyDesktop
{
    public partial class OdysseyMainForm
    {
        private System.Drawing.Font terminalPreferenceFont;
        private string HistoryPath => Path.Combine(Path.GetDirectoryName(_session.SettingsPath),"terminal-history.xml");
        private void InitializePreferences()
        {
            DesktopPreferences.Attach(this,_session); _session.PreferencesChanged += PreferencesChanged; ApplyPreferences();
            if (_session.CurrentPreferences.PersistCommandHistory) try { _terminalHistory.AddRange(TerminalHistoryStore.Load(HistoryPath,_session.CurrentPreferences.TerminalHistoryLimit).Entries); _historyPosition = _terminalHistory.Count; } catch (Exception e) { RecordError("Terminal history",e); }
            if (_session.PreferencesLoadError != null) WriteOutput("Preference XML was preserved; using defaults. "+_session.PreferencesLoadError,"Options");
            Disposed += delegate { _session.PreferencesChanged -= PreferencesChanged; terminalPreferenceFont?.Dispose(); };
        }
        private void PreferencesChanged(object sender,EventArgs e) { ApplyPreferences(); LoadRecentProjects(); }
        private void ApplyPreferences()
        {
            var p = _session.CurrentPreferences; tlsMain.Visible = p.ShowMainToolbar; stsMain.Visible = p.ShowStatusBar; tvwResources.ShowNodeToolTips = p.ShowResourceToolTips;
            DesktopPreferences.ConfigureTerminalInput(txtTerminalCommand,p); System.Drawing.Font next; using (var fallback = new System.Drawing.Font("Consolas",10)) next = DesktopPreferences.ReadFont(p.TerminalFont,fallback); rtbTerminal.Font = txtTerminalCommand.Font = next; terminalPreferenceFont?.Dispose(); terminalPreferenceFont = next;
            txtTerminalCommand.Enabled = p.EnableDeveloperTerminal; if (_terminalHistory.Count > p.TerminalHistoryLimit) _terminalHistory.RemoveRange(0,_terminalHistory.Count-p.TerminalHistoryLimit); _historyPosition = Math.Min(_historyPosition,_terminalHistory.Count);
            try { var palette = TerminalPalette.Load(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"TerminalTheme.xml")); rtbTerminal.BackColor = txtTerminalCommand.BackColor = TerminalColor(palette[TerminalColorRole.Background]); rtbTerminal.ForeColor = TerminalColor(palette[TerminalColorRole.Text]); txtTerminalCommand.ForeColor = TerminalColor(palette[TerminalColorRole.Prompt]); } catch (Exception e) { WriteOutput("Keeping current terminal colours: "+e.Message,"Options"); }
            UpdateCommandStates();
        }
        private static System.Drawing.Color TerminalColor(ConsoleColor color) { int[] rgb = { 0,0x80,0x8000,0x8080,0x800000,0x800080,0x808000,0xC0C0C0,0x808080,0xFF,0xFF00,0xFFFF,0xFF0000,0xFF00FF,0xFFFF00,0xFFFFFF }; return System.Drawing.Color.FromArgb(unchecked((int)0xFF000000)|rgb[(int)color]); }
        private async Task StartupAsync()
        {
            var p = _session.CurrentPreferences;
            if (StartupProjectPath != null)
            {
                try { OpenProjectFile(StartupProjectPath); }
                catch (Exception error) { MessageBox.Show(this, error.Message, "Could not open project", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
            else if (p.StartupAction == 1) { string path = _session.RecentProjects.Read().Select(r => r.Path).FirstOrDefault(File.Exists); if (path != null) try { _session.SetProject(new clsProjectManager(path)); } catch (Exception e) { RecordError("Startup project",e); } }
            else if (p.StartupAction == 2) OpenDialogue<Forms.FileMenu.OdysseyOpenProjectForm>();
            if (p.StartupAction == 3) tabWorkspace.TabPages.Remove(tpgStartPage);
            if (p.IndexResourcesOnStartup) await RefreshResourcesAsync(); if (p.ValidateInstallations) await ValidateStartupInstallationsAsync();
            if (p.RunStartupDiagnostics) { var checks = SdkDiagnosticsService.Checks(_session.App.Context,AppDomain.CurrentDomain.BaseDirectory); var results = await Task.Run(() => SdkDiagnosticsService.Run(checks,CancellationToken.None)); if (!IsDisposed) foreach (var result in results) WriteOutput(result.Check.Id+": "+result.Status,"Startup diagnostics"); }
        }
    }
}
