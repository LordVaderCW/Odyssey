// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Odyssey.Classes.Systems.Editor.Text;
using Odyssey.Classes.Systems.ScriptSystem;
using Odyssey.Classes.Systems.Diagnostics;
using Odyssey.Classes.Systems.Resources;
using OdysseyDesktop.Services;

namespace OdysseyDesktop.Forms.EditorMenu
{
    public partial class OdysseyScriptEditorForm : IContainerDocument
    {
        private sealed class ScriptTab
        {
            public ScriptDocument Source; public byte[] Compiled; public string Name, Path = "", Identity; public int Game = -1, Caret; public bool Placeholder;
            public string Bytecode = ""; public string CompiledPath = "";
            public byte[] CompiledSource; public int CompiledGame = -1;
            public bool Dirty { get { return Source != null && Source.HasChanges; } }
        }
        private DesktopSession session;
        private ScriptTab active;
        private bool rendering;
        private int nextName = 1;
        private System.Windows.Forms.Timer analysisTimer;
        private readonly List<ScriptDiagnostic> diagnostics = new List<ScriptDiagnostic>();
        private readonly List<Tuple<string, string>> outputLines = new List<Tuple<string, string>>();
        public ScriptDocument Document { get { return active == null ? null : active.Source; } }
        public Func<string, string, string> RequestText { get; set; }
        public Func<string, DialogResult> ConfirmUnsavedChanges { get; set; }
        public Func<SaveDocumentRequest, bool> RequestSaveAs { get; set; }
        public Func<SaveDocumentRequest, bool> SaveToContainer { get; set; }
        public event EventHandler CommandsChanged;
        private bool Writable { get { return Document != null && !Document.IsReadOnly; } }
        private IEnumerable<ScriptTab> Documents { get { return tabDocuments.TabPages.Cast<TabPage>().Select(p => (ScriptTab)p.Tag); } }
        private void InitializeSdkForm()
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            RequestText = (title, value) => EditorDialogs.Prompt(this, title, value);
            RequestSaveAs = request => EditorDialogs.SaveAs(this, session, request);
            ConfirmUnsavedChanges = name => MessageBox.Show(this, "Save changes to " + name + "?", "Unsaved script", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            rendering = true; tabScriptViews.Parent = null; tabDocuments.TabPages.Clear(); rendering = false;
            cboTargetGame.Items.Clear(); cboTargetGame.Items.AddRange(new object[] { "Select game", "K1", "K2" }); cboTargetGame.SelectedIndex = 0;
            cboConfiguration.Items.Clear(); cboConfiguration.Items.AddRange(new object[] { "Custom", "Debug", "Release" }); cboConfiguration.SelectedIndex = 0;
            chkOptimise.Checked = chkDebugInformation.Checked = false; stpEditorProgress.Visible = false; rtbOutput.Clear();
            ofdScript.Filter = "NWScript source and bytecode (*.nss;*.ncs)|*.nss;*.ncs"; ofdScript.Multiselect = true;
            rtbSourceCode.AcceptsTab = true; rtbSourceCode.DetectUrls = false; rtbSourceCode.ShortcutsEnabled = false; rtbSourceCode.WordWrap = chkWordWrap.Checked;
            analysisTimer = new System.Windows.Forms.Timer(components) { Interval = 500 }; analysisTimer.Tick += delegate { analysisTimer.Stop(); Run(RefreshAnalysis); };
            rtbSourceCode.TextChanged += delegate { if (!rendering && Writable) Run(() => { string edited = ApplyViewEdit(Document.Editor.Text, rtbSourceCode.Text); if (edited == Document.Editor.Text) return; Document.SetText(edited); if (active != null) active.Placeholder = false; RefreshLabels(); analysisTimer.Stop(); analysisTimer.Start(); }); };
            rtbSourceCode.SelectionChanged += delegate { if (!rendering && active != null) { active.Caret = rtbSourceCode.SelectionStart; UpdatePosition(); } };
            rtbSourceCode.KeyDown += SourceKeyDown; rtbSourceCode.VScroll += delegate { pnlLineNumbers.Invalidate(); };
            pnlLineNumbers.Paint += DrawLineNumbers; chkLineNumbers.CheckedChanged += delegate { pnlLineNumbers.Visible = chkLineNumbers.Checked; }; chkWordWrap.CheckedChanged += delegate { rtbSourceCode.WordWrap = chkWordWrap.Checked; pnlLineNumbers.Invalidate(); };
            tabDocuments.SelectedIndexChanged += delegate { if (!rendering) Run(ShowSelected); };
            tabScriptViews.SelectedIndexChanged += delegate { if (!rendering && tabScriptViews.SelectedTab == tpgBytecode && active != null && (active.Compiled != null || File.Exists(active.CompiledPath))) Run(Disassemble); };
            tabDocuments.MouseDown += delegate(object sender, MouseEventArgs e) { if (e.Button == MouseButtons.Right) for (int i = 0; i < tabDocuments.TabCount; i++) if (tabDocuments.GetTabRect(i).Contains(e.Location)) tabDocuments.SelectedIndex = i; };
            cboTargetGame.SelectedIndexChanged += delegate { if (!rendering && active != null) { active.Game = cboTargetGame.SelectedIndex - 1; if (Document != null) Document.Editor.KotorVersionIndex = active.Game; Run(() => { LoadReference(); StartIndex(); RefreshLabels(); }); } };
            cboConfiguration.SelectedIndexChanged += delegate { if (!rendering && cboConfiguration.SelectedIndex > 0) { chkDebugInformation.Checked = cboConfiguration.SelectedIndex == 1; chkOptimise.Checked = cboConfiguration.SelectedIndex == 2; } };
            Wire(NewScript, tsbNew, mnuScriptNew); Wire(OpenDialog, tsbOpen); Wire(() => Save(false), tsbSave, mnuDocumentSave); Wire(() => Save(true), tsbSaveAs, mnuDocumentSaveAs); Wire(() => SaveAll(), tsbSaveAll);
            Wire(() => Execute(DocumentCommand.Undo), tsbUndo, mnuSourceUndo); Wire(() => Execute(DocumentCommand.Redo), tsbRedo, mnuSourceRedo);
            Wire(() => Execute(DocumentCommand.Copy), mnuSourceCopy); Wire(() => Execute(DocumentCommand.Cut), mnuSourceCut); Wire(() => Execute(DocumentCommand.Paste), mnuSourcePaste); Wire(() => rtbSourceCode.SelectAll(), mnuSourceSelectAll);
            Wire(() => CommentSelection(false), mnuSourceComment); Wire(() => CommentSelection(true), mnuSourceUncomment); Wire(FormatSource, tsbFormat, mnuSourceFormat);
            Wire(Find, tsbFind); Wire(Replace, tsbReplace); Wire(GoToLine, tsbGoToLine);
            Wire(() => CloseTabs(Documents.Where(d => d == active).ToArray()), mnuDocumentClose); Wire(() => CloseTabs(Documents.Where(d => d != active).ToArray()), mnuDocumentCloseOthers); Wire(() => CloseTabs(Documents.ToArray()), mnuDocumentCloseAll);
            Wire(() => CopyText(active == null ? "" : active.Path), mnuDocumentCopyPath);
            Wire(Disassemble, tsbDisassemble, tsbRefreshBytecode); Wire(() => CopyText(rtbBytecode.Text), tsbCopyBytecode); Wire(ExportBytecode, tsbExportBytecode);
            Wire(ValidateSource, tsbValidate); InitializeReference(); InitializeBuild(); InitializeExplorer();
            cboOutputSource.Items.Clear(); cboOutputSource.Items.AddRange(new object[] { "All", "Editor", "Analysis", "Compiler" }); cboOutputSource.SelectedIndex = 0; cboOutputSource.SelectedIndexChanged += delegate { RenderOutput(); };
            btnClearOutput.Click += delegate { outputLines.Clear(); RenderOutput(); }; btnSaveOutput.Click += delegate { Run(() => { if (sfdOutput.ShowDialog(this) == DialogResult.OK) { EnsureOutput(sfdOutput.FileName); ResourceFileWriter.Write(sfdOutput.FileName, new UTF8Encoding(false).GetBytes(rtbOutput.Text), true, true); } }); };
            Wire(ClearDiagnostics, tsbClearErrors, mnuErrorClear); foreach (var filter in new[] { tsbShowErrors, tsbShowWarnings, tsbShowMessages }) { filter.Checked = true; filter.CheckedChanged += delegate { RenderDiagnostics(); }; }
            Wire(GoToDiagnostic, mnuErrorGoToSource); lvwErrors.DoubleClick += delegate { Run(GoToDiagnostic); }; Wire(() => CopyText(String.Join(Environment.NewLine, lvwErrors.SelectedItems.Cast<ListViewItem>().Select(i => i.Tag.ToString()))), mnuErrorCopy); Wire(() => CopyText(String.Join(Environment.NewLine, diagnostics.Select(d => d.ToString()))), mnuErrorCopyAll);
            lvwSearchResults.DoubleClick += delegate { if (lvwSearchResults.SelectedItems.Count > 0) GoToSymbol((ScriptSymbol)lvwSearchResults.SelectedItems[0].Tag); };
            FormClosing += delegate(object sender, FormClosingEventArgs e) { if (buildCancel != null) { buildCancel.Cancel(); e.Cancel = true; Log("Editor", "Cancelling compilation; close again after it stops."); return; } try { if (!PrepareClose(Documents.ToArray())) e.Cancel = true; } catch (Exception error) { Report(error); e.Cancel = true; } };
            Disposed += delegate { if (indexCancel != null) indexCancel.Cancel(); if (buildCancel != null) buildCancel.Cancel(); CommandsChanged = null; };
            NewScript(); Log("Editor", "Edit NSS source, inspect NCS bytecode and compile with a configured local compiler. Validation checks structure/includes; compilation performs language checks.");
        }
        public void BindSession(DesktopSession value) { session = value ?? throw new ArgumentNullException("value"); if (active != null && active.Placeholder) { active.Game = session.GameIndex; active.Source.Editor.KotorVersionIndex = active.Game; } LoadCompilerProfile(); ApplyEditorPreferences(); ShowSelected(); StartIndex(); }
        private void Wire(Action action, params ToolStripItem[] items) { foreach (var item in items) item.Click += delegate { Run(action); }; }
        private void Run(Action action) { try { action(); } catch (Exception error) { Report(error); } finally { if (!IsDisposed) RefreshLabels(); } }
        private void Report(Exception error) { Log("Editor", "Error: " + error.Message); stlStatus.Text = error.Message; stlStatus.ToolTipText = error.Message; }
        private void Log(string channel, string text) { outputLines.Add(Tuple.Create(channel, text)); if (outputLines.Count > 3000) outputLines.RemoveAt(0); RenderOutput(); }
        private void RenderOutput() { string filter = Convert.ToString(cboOutputSource.SelectedItem); rtbOutput.Text = String.Join(Environment.NewLine, outputLines.Where(x => filter == "All" || String.IsNullOrEmpty(filter) || x.Item1 == filter).Select(x => "[" + x.Item1 + "] " + x.Item2)); rtbOutput.SelectionStart = rtbOutput.TextLength; rtbOutput.ScrollToCaret(); }
        private void NewScript() { AddDocument(new ScriptTab { Source = ScriptDocument.Create("new_script" + nextName++ + ".nss", session == null ? -1 : session.GameIndex), Placeholder = true }); }
        private void AddDocument(ScriptTab document)
        {
            if (document.Source != null) { document.Name = document.Source.Name; document.Path = document.Source.SourcePath; document.Game = document.Source.Editor.KotorVersionIndex; }
            if (document.Identity != null) { var existing = tabDocuments.TabPages.Cast<TabPage>().FirstOrDefault(p => ((ScriptTab)p.Tag).Identity == document.Identity); if (existing != null) { tabDocuments.SelectedTab = existing; ShowSelected(); return; } }
            var empty = tabDocuments.TabPages.Cast<TabPage>().Where(p => ((ScriptTab)p.Tag).Placeholder && !((ScriptTab)p.Tag).Dirty).ToArray();
            rendering = true; tabScriptViews.Parent = null; foreach (var page in empty) { tabDocuments.TabPages.Remove(page); page.Dispose(); }
            var tab = new TabPage(document.Name) { Tag = document }; tabDocuments.TabPages.Add(tab); tabDocuments.SelectedTab = tab; rendering = false; ShowSelected(); RefreshExplorer();
        }
        public bool LoadFile(string path, bool readOnly, int? gameIndex = null)
        {
            path = System.IO.Path.GetFullPath(path); if (session != null) { try { session.EnsureWritableOutput(path); } catch (IOException) { readOnly = true; } catch (InvalidOperationException) { readOnly = true; } }
            int game = gameIndex ?? (session == null ? -1 : session.GameIndex);
            if (new FileInfo(path).Length > 16 * 1024 * 1024) throw new InvalidDataException("Script files are limited to 16 MiB for NCS and 8 MiB for NSS.");
            if (String.Equals(Path.GetExtension(path), ".ncs", StringComparison.OrdinalIgnoreCase)) return LoadBytes(File.ReadAllBytes(path), Path.GetFileName(path), path, true, game);
            if (!String.Equals(Path.GetExtension(path), ".nss", StringComparison.OrdinalIgnoreCase)) throw new ArgumentException("Open an .nss source or .ncs compiled script.");
            var source = ScriptDocument.LoadFile(path, game, readOnly); AddDocument(new ScriptTab { Source = source, Identity = path.ToUpperInvariant() }); return true;
        }
        public bool LoadBytes(byte[] bytes, string name, string origin, bool readOnly, int gameIndex)
        {
            string identity = origin + "|" + name;
            if (String.Equals(Path.GetExtension(name), ".ncs", StringComparison.OrdinalIgnoreCase)) { if (bytes.Length > 16 * 1024 * 1024) throw new InvalidDataException("NCS bytecode is limited to 16 MiB."); if (bytes.Length < 8 || Encoding.ASCII.GetString(bytes, 0, 8) != "NCS V1.0") throw new InvalidDataException("This is not NCS V1.0 bytecode."); AddDocument(new ScriptTab { Compiled = (byte[])bytes.Clone(), Name = name, Path = origin, Identity = identity, Game = gameIndex }); Disassemble(); }
            else { var source = ScriptDocument.Load(bytes, name, gameIndex, readOnly); AddDocument(new ScriptTab { Source = source, Identity = identity }); if (readOnly) Log("Editor", "Archive source opened read-only: " + origin + ". Save As creates an editable copy."); }
            return true;
        }
        private void OpenDialog() { if (ofdScript.ShowDialog(this) == DialogResult.OK) foreach (string path in ofdScript.FileNames) LoadFile(path, false); }
        private void ShowSelected()
        {
            active = tabDocuments.SelectedTab == null ? null : (ScriptTab)tabDocuments.SelectedTab.Tag;
            rendering = true; tabScriptViews.Parent = tabDocuments.SelectedTab; if (active != null) { tabScriptViews.Dock = DockStyle.Fill; rtbSourceCode.Text = Document == null ? "Compiled NCS has no editable source. Use the Bytecode tab for structural disassembly." : Document.Editor.Text; rtbSourceCode.ReadOnly = !Writable; rtbSourceCode.Select(Math.Min(active.Caret, rtbSourceCode.TextLength), 0); rtbBytecode.Text = active.Bytecode; cboTargetGame.SelectedIndex = active.Game + 1; tabScriptViews.SelectedTab = Document == null ? tpgBytecode : tpgSourceCode; }
            rendering = false; RefreshLabels(); RefreshAnalysis(); LoadReference(); if (active != null && indexedGame != active.Game) StartIndex();
        }
        private void RefreshLabels()
        {
            foreach (TabPage page in tabDocuments.TabPages) { var d = (ScriptTab)page.Tag; if (d.Source != null) { d.Name = d.Source.Name; d.Path = d.Source.SourcePath; } page.Text = d.Name + (d.Dirty ? " *" : "") + (d.Source == null || d.Source.IsReadOnly ? " [read-only]" : ""); }
            tsbSave.Enabled = mnuDocumentSave.Enabled = Document != null; tsbSaveAs.Enabled = mnuDocumentSaveAs.Enabled = Document != null; tsbSaveAll.Enabled = Documents.Any(d => d.Source != null);
            tsbUndo.Enabled = mnuSourceUndo.Enabled = Writable && Document.Editor.CanUndo; tsbRedo.Enabled = mnuSourceRedo.Enabled = Writable && Document.Editor.CanRedo;
            tsbFormat.Enabled = mnuSourceFormat.Enabled = tsbReplace.Enabled = Writable; mnuSourceCut.Enabled = mnuSourcePaste.Enabled = mnuSourceComment.Enabled = mnuSourceUncomment.Enabled = Writable;
            tsbCompile.Enabled = mnuSourceCompile.Enabled = Document != null && buildCancel == null; tsbCompileAll.Enabled = Documents.Any(d => d.Source != null) && buildCancel == null; tsbCancelCompilation.Enabled = buildCancel != null;
            cboTargetGame.Enabled = cboConfiguration.Enabled = chkOptimise.Enabled = chkDebugInformation.Enabled = chkWarningsAsErrors.Enabled = tsbSettings.Enabled = buildCancel == null;
            stlModified.Text = active != null && active.Dirty ? "Modified" : "Unmodified"; stlEncoding.Text = Document == null ? "Binary" : Document.Editor.EncodingName; stlStatus.ToolTipText = stlStatus.Text;
            prgScriptProperties.SelectedObject = active == null ? null : new { active.Name, active.Path, Game = active.Game < 0 ? "Unspecified" : "K" + (active.Game + 1), ReadOnly = !Writable, Modified = active.Dirty, Encoding = Document == null ? "NCS" : Document.Editor.EncodingName, Characters = Document == null ? 0 : Document.Editor.TextLength };
            UpdatePosition(); pnlLineNumbers.Invalidate(); var handler = CommandsChanged; if (handler != null) handler(this, EventArgs.Empty);
        }
        private bool Save(bool saveAs)
        {
            if (Document == null) return false;
            if (!saveAs && SaveToContainer != null && !Document.IsReadOnly && String.IsNullOrEmpty(Document.SourcePath)) return SaveToContainer(SaveDocumentRequest.ForScript(Document, RefreshLabels)); if (saveAs || Document.IsReadOnly || String.IsNullOrEmpty(Document.SourcePath))
            {
                var request = SaveDocumentRequest.ForScript(Document, RefreshLabels); var write = request.Write; var current = active;
                request.Write = (path, format, open, overwrite, backup) => { string destination = Path.GetFullPath(path); if (Documents.Any(d => d != current && d.Source != null && String.Equals(d.Source.SourcePath, destination, StringComparison.OrdinalIgnoreCase))) throw new IOException("That path is open in another tab. Choose a different output or close that document first."); return write(path, format, open, overwrite, backup); };
                bool saved = RequestSaveAs(request); if (saved) { active.Placeholder = false; active.Identity = String.IsNullOrEmpty(Document.SourcePath) ? active.Identity : Document.SourcePath.ToUpperInvariant(); ShowSelected(); RefreshExplorer(); } return saved;
            }
            EnsureOutput(Document.SourcePath); Document.Save(Document.SourcePath, true, true); active.Placeholder = false; RefreshLabels(); RefreshExplorer(); return true;
        }
        private bool SaveAll() { var previous = active; try { foreach (var d in Documents.Where(d => d.Source != null && (d.Dirty || String.IsNullOrEmpty(d.Path))).ToArray()) { SelectDocument(d); if (!Save(false)) return false; } return true; } finally { if (previous != null) SelectDocument(previous); } }
        private void SelectDocument(ScriptTab document) { tabDocuments.SelectedTab = tabDocuments.TabPages.Cast<TabPage>().First(p => p.Tag == document); ShowSelected(); }
        private bool PrepareClose(IEnumerable<ScriptTab> documents) { foreach (var d in documents.Where(d => d.Dirty)) { SelectDocument(d); var answer = ConfirmUnsavedChanges(d.Name); if (answer == DialogResult.Cancel) return false; if (answer == DialogResult.Yes && !Save(false)) return false; } return true; }
        private void CloseTabs(ScriptTab[] documents) { if (!PrepareClose(documents)) return; rendering = true; tabScriptViews.Parent = null; foreach (var d in documents) { var page = tabDocuments.TabPages.Cast<TabPage>().First(p => p.Tag == d); tabDocuments.TabPages.Remove(page); page.Dispose(); } rendering = false; if (tabDocuments.TabCount == 0) NewScript(); else ShowSelected(); RefreshExplorer(); }
        private void EnsureOutput(string path) { if (session == null) throw new InvalidOperationException("Open the editor from a desktop SDK session before writing files."); session.EnsureWritableOutput(path); }
        public bool CanExecute(DocumentCommand command) { if (Document == null) return false; if (command == DocumentCommand.Save || command == DocumentCommand.SaveAs || command == DocumentCommand.Copy) return true; if (!Writable) return false; return command == DocumentCommand.Undo ? Document.Editor.CanUndo : command == DocumentCommand.Redo ? Document.Editor.CanRedo : true; }
        public bool Execute(DocumentCommand command)
        {
            if (!CanExecute(command)) return false;
            if (command == DocumentCommand.Save || command == DocumentCommand.SaveAs) return Save(command == DocumentCommand.SaveAs);
            if (command == DocumentCommand.Copy || command == DocumentCommand.Cut) CopyText(rtbSourceCode.SelectedText);
            if (command == DocumentCommand.Undo || command == DocumentCommand.Redo) { if (command == DocumentCommand.Undo) Document.Undo(); else Document.Redo(); ShowSelected(); }
            else if (command == DocumentCommand.Paste) rtbSourceCode.SelectedText = Clipboard.ContainsText() ? Clipboard.GetText() : "";
            else if (command == DocumentCommand.Cut || command == DocumentCommand.Delete) rtbSourceCode.SelectedText = "";
            RefreshLabels(); return true;
        }
        private static void CopyText(string text) { if (!String.IsNullOrEmpty(text)) Clipboard.SetText(text); }
        private void SourceKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Tab && !e.Control && !e.Alt && !e.Shift && Writable && session != null && session.CurrentPreferences.ConvertTabsToSpaces) { e.SuppressKeyPress = true; int width = session.CurrentPreferences.EditorTabSize; int column = rtbSourceCode.SelectionStart-rtbSourceCode.GetFirstCharIndexFromLine(rtbSourceCode.GetLineFromCharIndex(rtbSourceCode.SelectionStart)); rtbSourceCode.SelectedText = new string(' ',width-column%width); return; }
            if (e.Control) { DocumentCommand? command = e.KeyCode == Keys.Z ? DocumentCommand.Undo : e.KeyCode == Keys.Y ? DocumentCommand.Redo : e.KeyCode == Keys.X ? DocumentCommand.Cut : e.KeyCode == Keys.C ? DocumentCommand.Copy : e.KeyCode == Keys.V ? DocumentCommand.Paste : e.KeyCode == Keys.S ? DocumentCommand.Save : (DocumentCommand?)null; if (command.HasValue) { e.SuppressKeyPress = true; Run(() => Execute(command.Value)); } else if (e.KeyCode == Keys.A) { e.SuppressKeyPress = true; rtbSourceCode.SelectAll(); } else if (e.KeyCode == Keys.F || e.KeyCode == Keys.H || e.KeyCode == Keys.G) { e.SuppressKeyPress = true; Run(e.KeyCode == Keys.F ? (Action)Find : e.KeyCode == Keys.H ? (Action)Replace : GoToLine); } }
            if (e.KeyCode == Keys.Insert && !e.Control && !e.Shift) { e.SuppressKeyPress = true; stlInsertMode.Text = "INS"; }
        }
        private void UpdatePosition() { int line = rtbSourceCode.GetLineFromCharIndex(rtbSourceCode.SelectionStart); stlLine.Text = "Ln: " + (line + 1); stlColumn.Text = "Col: " + (rtbSourceCode.SelectionStart - rtbSourceCode.GetFirstCharIndexFromLine(line) + 1); }
        private void DrawLineNumbers(object sender, PaintEventArgs e) { if (!chkLineNumbers.Checked) return; int first = rtbSourceCode.GetLineFromCharIndex(rtbSourceCode.GetCharIndexFromPosition(Point.Empty)); for (int line = first; line < rtbSourceCode.Lines.Length; line++) { int index = rtbSourceCode.GetFirstCharIndexFromLine(line); var point = rtbSourceCode.GetPositionFromCharIndex(index); if (point.Y > pnlLineNumbers.Height) break; TextRenderer.DrawText(e.Graphics, (line + 1).ToString(), rtbSourceCode.Font, new Point(3, point.Y), SystemColors.GrayText); } }
        // RichEdit normalizes CRLF to LF. Preserve untouched source line endings when applying an edit.
        internal static string ApplyViewEdit(string original, string edited)
        {
            string old = original.Replace("\r\n", "\n").Replace('\r', '\n'), view = edited.Replace("\r\n", "\n").Replace('\r', '\n'); if (old == view) return original;
            int prefix = 0; while (prefix < old.Length && prefix < view.Length && old[prefix] == view[prefix]) prefix++; int suffix = 0; while (suffix < old.Length - prefix && suffix < view.Length - prefix && old[old.Length - 1 - suffix] == view[view.Length - 1 - suffix]) suffix++;
            Func<int, int> map = target => { int p = 0, n = 0; while (p < original.Length && n < target) { if (original[p++] == '\r' && p < original.Length && original[p] == '\n') p++; n++; } return p; };
            string newline = original.Contains("\r\n") ? "\r\n" : original.Contains("\r") && !original.Contains("\n") ? "\r" : "\n";
            return original.Substring(0, map(prefix)) + view.Substring(prefix, view.Length - prefix - suffix).Replace("\n", newline) + original.Substring(map(old.Length - suffix));
        }
    }
}

