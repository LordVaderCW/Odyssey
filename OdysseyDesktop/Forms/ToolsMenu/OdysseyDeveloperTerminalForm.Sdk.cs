// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Odyssey.Classes.Global.Application;
using Odyssey.Classes.Systems.Resources;
using OdysseyDesktop.Services;

namespace OdysseyDesktop.Forms.ToolsMenu
{
    public partial class OdysseyDeveloperTerminalForm : IDesktopSessionForm
    {
        private DesktopSession session;
        private DesktopTerminal owned;
        private readonly TerminalCommandHistory history = new TerminalCommandHistory();
        private TerminalPalette palette = new TerminalPalette();
        private CancellationTokenSource cancellation;
        private bool atLineStart = true,closing,refreshing;
        private Font preferenceFont;
        private string HistoryPath => Path.Combine(Path.GetDirectoryName(session.SettingsPath),"terminal-history.xml");
        private TerminalColorRole lineRole = TerminalColorRole.Text;
        private readonly object outputGate = new object();
        private readonly Queue<Tuple<string,bool>> pendingOutput = new Queue<Tuple<string,bool>>();
        private int pendingCharacters;
        private bool drainScheduled,outputOmitted;
        public Task CurrentCommand { get; private set; }
        public bool IsBusy => cancellation != null;
        public int OwnedProcessId => owned?.ProcessId ?? 0;
        public TerminalCommandHistory History => history;
        public Func<string> RequestOutputPath { get; set; }
        public string ThemePath { get; set; } = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"TerminalTheme.xml");
        public string TerminalExecutablePath { get; set; } = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"OdysseyDeveloperTerminal.exe");
        private void InitializeSdkForm()
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            RequestOutputPath = () => sfdOutput.ShowDialog(this) == DialogResult.OK ? sfdOutput.FileName : null;
            cboSession.SelectedIndex = 0; cboSession.SelectedIndexChanged += delegate { UpdateState(); }; cboProcess.SelectedIndexChanged += delegate { UpdateState(); }; chkSyncGame.CheckedChanged += delegate { UpdateState(); };
            txtCommand.TextChanged += delegate { UpdateState(); }; txtCommand.KeyDown += CommandKeyDown; btnExecute.Click += async delegate { await ExecuteAsync(); }; btnStopWaiting.Click += delegate { cancellation?.Cancel(); Status("Stopped waiting; a submitted command may continue. Check its outcome before retrying."); };
            tsbRefreshConnections.Click += async delegate { await RefreshConnectionsAsync(); }; tsbResetSession.Click += delegate { if (IsBusy) return; owned?.Dispose(); owned = null; Append("Owned terminal session closed. Its open terminal documents are discarded; the next command starts a new session.\r\n",TerminalColorRole.Muted); UpdateState(); };
            tsbClearOutput.Click += delegate { rtbOutput.Clear(); atLineStart = true; lineRole = TerminalColorRole.Text; }; tsbCopyOutput.Click += delegate { Run(() => { if (rtbOutput.TextLength > 0) Clipboard.SetText(rtbOutput.Text); }); }; tsbSaveOutput.Click += delegate { Run(() => { string path = RequestOutputPath(); if (path != null) SaveOutput(path); }); }; tsbClearHistory.Click += delegate { Run(() => { history.Clear(); if (session != null && session.CurrentPreferences.PersistCommandHistory) TerminalHistoryStore.Append(HistoryPath,null,session.CurrentPreferences.TerminalHistoryLimit,session.EnsureWritableOutput); Status("Command history cleared."); }); }; tsbReloadTheme.Click += delegate { ReloadTheme(); }; tsbHelp.Click += async delegate { if (!IsBusy) { txtCommand.Text = "help"; await ExecuteAsync(); } };
            FormClosing += delegate(object sender,FormClosingEventArgs e) { if (IsBusy) { e.Cancel = true; Status("A command is running. Wait for completion, or use Stop waiting and check its outcome before closing."); } else closing = true; };
            Disposed += delegate { if (session != null) { session.Changed -= SessionChanged; session.PreferencesChanged -= PreferencesChanged; } preferenceFont?.Dispose(); cancellation?.Cancel(); if (!IsBusy) owned?.Dispose(); };
            toolTip.SetToolTip(btnStopWaiting,"Disconnects this command client. It does not cancel a command already submitted to the terminal, and commands are never retried automatically.");
            toolTip.SetToolTip(chkSyncGame,"Only the desktop-owned terminal receives the captured SDK game profile. An attached terminal keeps its own game and open documents.");
            toolTip.SetToolTip(txtCommand,"Enter executes. Up/Down recalls session commands and restores an unfinished draft. Commands run in the Odyssey SDK terminal, not a system shell.");
            Shown += async delegate { await RefreshConnectionsAsync(); }; ReloadTheme(); Append("ODYSSEY / SDK Developer Terminal\r\n",TerminalColorRole.Heading); Append("help lists commands; Up/Down recalls this window's command history.\r\n",TerminalColorRole.Muted); UpdateState();
        }
        public void BindSession(DesktopSession value) { if (session != null) { session.Changed -= SessionChanged; session.PreferencesChanged -= PreferencesChanged; } session = value ?? throw new ArgumentNullException(nameof(value)); session.Changed += SessionChanged; session.PreferencesChanged += PreferencesChanged; PreferencesChanged(this,EventArgs.Empty); if (session.CurrentPreferences.PersistCommandHistory) Run(() => { foreach (string command in TerminalHistoryStore.Load(HistoryPath,session.CurrentPreferences.TerminalHistoryLimit).Entries) history.Add(command); }); UpdateState(); }
        private void PreferencesChanged(object sender,EventArgs e) { var p = session.CurrentPreferences; history.MaximumEntries = p.TerminalHistoryLimit; DesktopPreferences.ConfigureTerminalInput(txtCommand,p); var next = DesktopPreferences.ReadFont(p.TerminalFont,SystemFonts.DefaultFont); if (String.IsNullOrWhiteSpace(p.TerminalFont)) { next.Dispose(); next = new Font("Consolas",10); } rtbOutput.Font = txtCommand.Font = next; preferenceFont?.Dispose(); preferenceFont = next; ReloadTheme(); UpdateState(); }
        private void SessionChanged(object sender,EventArgs args) { UpdateState(); if (IsBusy) Append("Desktop context changed; the submitted command keeps its original captured context.\r\n",TerminalColorRole.Muted); }
        public async Task RefreshConnectionsAsync()
        {
            if (IsBusy || refreshing) return; refreshing = true; int? selected = cboProcess.SelectedItem as int?; UpdateState();
            try { var ids = await Task.Run(() => TerminalCommandClient.ListConnections()); if (IsDisposed || closing) return; cboProcess.Items.Clear(); foreach (int id in ids) cboProcess.Items.Add(id); if (selected.HasValue && cboProcess.Items.Contains(selected.Value)) cboProcess.SelectedItem = selected.Value; else if (cboProcess.Items.Count > 0) cboProcess.SelectedIndex = 0; Status(ids.Length+" live terminal endpoint(s) found."); }
            catch (Exception e) { if (!IsDisposed) Append(e.Message+Environment.NewLine,TerminalColorRole.Error); } finally { refreshing = false; if (!IsDisposed) UpdateState(); }
        }
        public Task ExecuteAsync()
        {
            if (IsBusy) return CurrentCommand ?? Task.FromResult(0); if (refreshing) return Task.FromResult(0); string command = txtCommand.Text.Trim(); if (command.Length == 0) return Task.FromResult(0);
            CurrentCommand = ExecuteCommand(command); return CurrentCommand;
        }
        private async Task ExecuteCommand(string command)
        {
            if (session != null && !session.CurrentPreferences.EnableDeveloperTerminal) { Status("Desktop terminal input is disabled in Options."); return; }
            if (session != null && session.CurrentPreferences.ConfirmDestructiveCommands && MessageBox.Show(this,command,"Run this terminal command?",MessageBoxButtons.OKCancel,MessageBoxIcon.Question) != DialogResult.OK) return;
            if (command.Length > 32768) { Status("Enter a command of at most 32768 characters."); return; }
            bool attached = cboSession.SelectedIndex == 1; int pid = attached && cboProcess.SelectedItem is int ? (int)cboProcess.SelectedItem : 0;
            if (attached && pid <= 0) { Status("Select a live terminal PID, then execute."); return; } if (session == null) { Status("Open this window from Odyssey Desktop to bind the SDK session."); return; }
            var operation = new CancellationTokenSource(); cancellation = operation; if (session.CurrentPreferences.EnableCommandHistory) { history.Add(command); if (session.CurrentPreferences.PersistCommandHistory) Run(() => TerminalHistoryStore.Append(HistoryPath,command,session.CurrentPreferences.TerminalHistoryLimit,session.EnsureWritableOutput)); } txtCommand.Clear(); UpdateState(); Append("odyssey> "+command+Environment.NewLine,TerminalColorRole.Prompt); Status("Running command…");
            try {
                var snapshot = session.CaptureSettings(); var game = !attached && chkSyncGame.Checked && session.GameIndex >= 0 ? session.App.GetGame(session.GameIndex) : null;
                if (!attached && owned == null) owned = new DesktopTerminal(TerminalExecutablePath);
                int code = await Task.Run(() => attached ? TerminalCommandClient.Execute(pid,command,QueueOutput,operation.Token) : owned.Execute(command,game,QueueOutput,snapshot,operation.Token));
                DrainOutput(); if (!IsDisposed) { Append("[Exit code "+code+"]\r\n",code == 0 ? TerminalColorRole.Success : TerminalColorRole.Error); Status(code == 0 ? "Command completed." : "Command failed; see output above."); }
            } catch (TerminalConnectionException e) { DrainOutput(); if (!IsDisposed) { Append(e.Message+Environment.NewLine,TerminalColorRole.Error); Status(e.OutcomeUnknown ? "Outcome unknown — check the terminal before retrying." : "No command was sent."); } }
            catch (OperationCanceledException) { DrainOutput(); if (!IsDisposed) { Append("Connection cancelled before submission.\r\n",TerminalColorRole.Muted); Status("No command was sent."); } }
            catch (Exception e) { DrainOutput(); if (!IsDisposed) { Append(e.Message+Environment.NewLine,TerminalColorRole.Error); Status("Command could not complete."); } }
            finally { if (cancellation == operation) cancellation = null; operation.Dispose(); if (IsDisposed) { owned?.Dispose(); owned = null; } else { UpdateState(); txtCommand.Focus(); } }
        }
        private async void CommandKeyDown(object sender,KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; await ExecuteAsync(); return; }
            if (session != null && !session.CurrentPreferences.EnableCommandHistory) return;
            if (e.KeyCode != Keys.Up && e.KeyCode != Keys.Down) return; e.SuppressKeyPress = true; var line = history.Move(e.KeyCode == Keys.Up ? -1 : 1,txtCommand.Text,txtCommand.SelectionStart); txtCommand.Text = line.Text; txtCommand.SelectionStart = line.Caret;
        }
        private void UpdateState()
        {
            bool idle = !IsBusy && !refreshing,attached = cboSession.SelectedIndex == 1; cboSession.Enabled = idle; cboProcess.Enabled = idle && attached; chkSyncGame.Enabled = idle && !attached; tsbRefreshConnections.Enabled = idle; tsbResetSession.Enabled = idle && !attached && OwnedProcessId > 0; btnExecute.Enabled = idle && session != null && session.CurrentPreferences.EnableDeveloperTerminal && txtCommand.Text.Trim().Length > 0 && (!attached || cboProcess.SelectedItem is int); btnStopWaiting.Enabled = IsBusy; tsbHelp.Enabled = idle && session != null && session.CurrentPreferences.EnableDeveloperTerminal && (!attached || cboProcess.SelectedItem is int); tsbClearHistory.Enabled = idle;
            int pid = attached && cboProcess.SelectedItem is int ? (int)cboProcess.SelectedItem : OwnedProcessId; stlProcess.Text = pid > 0 ? "PID: "+pid : "PID: not started";
            lblContext.Text = attached ? "Attached terminal keeps its own game and open documents. This window only sends commands." : chkSyncGame.Checked && session?.GameIndex >= 0 ? "Owned session uses desktop K"+(session.GameIndex+1)+" profile; terminal documents persist between commands." : "Owned session keeps its terminal game context. Use game commands to inspect or select a game.";
        }
        private void QueueOutput(string text,bool error)
        {
            if (String.IsNullOrEmpty(text) || IsDisposed) return; bool schedule;
            lock (outputGate) { if (pendingCharacters+text.Length > 500000) outputOmitted = true; else { pendingOutput.Enqueue(Tuple.Create(text,error)); pendingCharacters += text.Length; } schedule = !drainScheduled; drainScheduled = true; }
            if (schedule && IsHandleCreated) try { BeginInvoke(new Action(DrainOutput)); } catch (InvalidOperationException) { }
        }
        private void DrainOutput()
        {
            Tuple<string,bool>[] output; bool omitted; lock (outputGate) { output = pendingOutput.ToArray(); pendingOutput.Clear(); pendingCharacters = 0; omitted = outputOmitted; outputOmitted = drainScheduled = false; }
            if (IsDisposed) return; foreach (var chunk in output) {
                int position = 0; while (position < chunk.Item1.Length) { int end = chunk.Item1.IndexOf('\n',position); string part = end < 0 ? chunk.Item1.Substring(position) : chunk.Item1.Substring(position,end-position+1);
                    if (chunk.Item2) lineRole = TerminalColorRole.Error; else if (atLineStart) { string trimmed = part.TrimStart(); lineRole = trimmed.StartsWith("[WARN]",StringComparison.Ordinal) ? TerminalColorRole.Warning : trimmed.StartsWith("[OK]",StringComparison.Ordinal) ? TerminalColorRole.Success : trimmed.StartsWith("[ERROR]",StringComparison.Ordinal) ? TerminalColorRole.Error : TerminalColorRole.Text; }
                    Append(part,lineRole); atLineStart = end >= 0; position += part.Length;
                }
            }
            if (omitted) Append("\r\n[Output omitted: the display queue exceeded 500000 characters.]\r\n",TerminalColorRole.Warning);
        }
        private static Color ColorFor(ConsoleColor color) { int[] values = { 0x000000,0x000080,0x008000,0x008080,0x800000,0x800080,0x808000,0xC0C0C0,0x808080,0x0000FF,0x00FF00,0x00FFFF,0xFF0000,0xFF00FF,0xFFFF00,0xFFFFFF }; return Color.FromArgb(unchecked((int)0xFF000000)|values[(int)color]); }
        private void Append(string text,TerminalColorRole role)
        {
            if (IsDisposed) return; if (session != null && session.CurrentPreferences.ShowTerminalTimeStamps && (rtbOutput.TextLength == 0 || rtbOutput.Text.EndsWith("\n",StringComparison.Ordinal))) text = "["+DateTime.Now.ToString("HH:mm:ss")+"] "+text; rtbOutput.SelectionStart = rtbOutput.TextLength; rtbOutput.SelectionLength = 0; rtbOutput.SelectionColor = ColorFor(palette[role]); rtbOutput.AppendText(text);
            int limit = session == null ? 500000 : session.CurrentPreferences.TerminalOutputLimit;
            if (rtbOutput.TextLength > limit) { rtbOutput.Select(0,rtbOutput.TextLength-limit*4/5); rtbOutput.SelectedText = "[Earlier output removed from this bounded display.]\r\n"; } rtbOutput.SelectionStart = rtbOutput.TextLength; rtbOutput.ScrollToCaret();
        }
        public void ReloadTheme()
        {
            try { var loaded = TerminalPalette.Load(ThemePath); palette = loaded; ApplyTheme(); Status("Loaded XML colours: "+ThemePath); } catch (Exception e) { ApplyTheme(); Append("Cannot load XML colours; keeping the current palette. "+e.Message+Environment.NewLine,TerminalColorRole.Error); Status("Theme unchanged; see output."); }
        }
        private void ApplyTheme() { rtbOutput.BackColor = txtCommand.BackColor = ColorFor(palette[TerminalColorRole.Background]); rtbOutput.ForeColor = ColorFor(palette[TerminalColorRole.Text]); txtCommand.ForeColor = ColorFor(palette[TerminalColorRole.Prompt]); }
        public void SaveOutput(string path) { if (session == null) throw new InvalidOperationException("Bind an SDK session first."); string full = Path.GetFullPath(path); if (full.Equals(Path.GetFullPath(ThemePath),StringComparison.OrdinalIgnoreCase) || full.Equals(Path.GetFullPath(TerminalExecutablePath),StringComparison.OrdinalIgnoreCase)) throw new IOException("Choose a log filename outside the terminal executable and colour configuration."); session.EnsureWritableOutput(full); ResourceFileWriter.Write(full,new UTF8Encoding(false).GetBytes(rtbOutput.Text),true,true); Status("Saved displayed output: "+full); }
        private void Status(string text) { if (IsDisposed) return; stlStatus.Text = text; stlStatus.ToolTipText = text; }
        private void Run(Action action) { try { action(); } catch (Exception e) { Append(e.Message+Environment.NewLine,TerminalColorRole.Error); Status(e.Message); } }
    }
}
