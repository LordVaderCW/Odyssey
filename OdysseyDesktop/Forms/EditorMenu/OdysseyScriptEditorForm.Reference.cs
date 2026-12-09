// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Odyssey.Classes.Systems.Editor.Text;
using Odyssey.Classes.Systems.ScriptSystem;
using Odyssey.Classes.Systems.Diagnostics;
using Odyssey.Classes.Systems.Resources;
using OdysseyDesktop.Services;

namespace OdysseyDesktop.Forms.EditorMenu
{
    public partial class OdysseyScriptEditorForm
    {
        private readonly clsTextEditor reference = new clsTextEditor();
        private ScriptAnalysis referenceAnalysis, analysis;
        private string engineSource;
        private List<BrowserResource> resources = new List<BrowserResource>();
        private CancellationTokenSource indexCancel;
        private int indexedGame = -2;
        private readonly HashSet<string> hiddenResources = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private readonly List<string> includeDirectories = new List<string>();
        private void InitializeReference()
        {
            cboFunctionCategory.Items.Clear(); cboFunctionCategory.Items.Add("All return types"); cboFunctionCategory.SelectedIndex = 0;
            txtFunctionSearch.TextChanged += delegate { FilterReference(); }; cboFunctionCategory.SelectedIndexChanged += delegate { FilterReference(); }; txtConstantSearch.TextChanged += delegate { FilterReference(); };
            lvwFunctions.SelectedIndexChanged += delegate { if (lvwFunctions.SelectedItems.Count > 0) { var f = (clsTextEditor.func)lvwFunctions.SelectedItems[0].Tag; rtbFunctionInformation.Text = f.Declaration + "\r\n\r\n" + f.Comment; } };
            btnInsertFunction.Click += delegate { Run(() => { if (lvwFunctions.SelectedItems.Count > 0) Insert(((clsTextEditor.func)lvwFunctions.SelectedItems[0].Tag).Name + "()"); }); };
            btnCopySignature.Click += delegate { if (lvwFunctions.SelectedItems.Count > 0) CopyText(((clsTextEditor.func)lvwFunctions.SelectedItems[0].Tag).Declaration); };
            btnInsertConstant.Click += delegate { Run(() => { if (lvwConstants.SelectedItems.Count > 0) Insert(((ScriptSymbol)lvwConstants.SelectedItems[0].Tag).Name); }); };
            btnCopyConstant.Click += delegate { if (lvwConstants.SelectedItems.Count > 0) CopyText(((ScriptSymbol)lvwConstants.SelectedItems[0].Tag).Name); };
            Wire(RefreshAnalysis, tsbRefreshSymbols); Wire(() => { if (tvwSymbols.SelectedNode != null) GoToSymbol(tvwSymbols.SelectedNode.Tag as ScriptSymbol); }, tsbGoToSymbol);
            tvwSymbols.NodeMouseDoubleClick += delegate(object sender, TreeNodeMouseClickEventArgs e) { GoToSymbol(e.Node.Tag as ScriptSymbol); };
            cboScriptSymbol.SelectedIndexChanged += delegate { if (!rendering) GoToSymbol(cboScriptSymbol.SelectedItem as ScriptSymbol); };
            Wire(() => { string name = RequestText("Include resource name (without .nss)", ""); if (name != null) { name = Path.GetFileNameWithoutExtension(ScriptSource.NormalizeName(name)); Insert("#include \"" + name + "\"\r\n"); RefreshAnalysis(); } }, tsbAddInclude);
            Wire(OpenInclude, tsbOpenInclude); lvwIncludes.DoubleClick += delegate { Run(OpenInclude); }; Wire(ResolveIncludes, tsbResolveIncludes);
            tvwDependencies.AfterSelect += delegate(object sender, TreeViewEventArgs e) { prgDependencyProperties.SelectedObject = e.Node.Tag; };
            Wire(GoToDefinition, mnuSourceGoToDefinition); Wire(FindReferences, mnuSourceFindReferences); Wire(FunctionHelp, mnuSourceFunctionHelp);
        }
        private void LoadReference()
        {
            engineSource = null; reference.ClearScriptFunctions(); referenceAnalysis = null;
            if (active != null && active.Game >= 0 && session != null)
            {
                try { var source = ResolveSource("nwscript.nss", active); if (source != null) { engineSource = source.ReadText(); reference.LoadNWScriptSource(engineSource); referenceAnalysis = ScriptAnalysis.Inspect(engineSource, "nwscript.nss"); } }
                catch (Exception error) { Log("Analysis", "Cannot load game function definitions: " + error.Message); }
            }
            rendering = true; cboFunctionCategory.Items.Clear(); cboFunctionCategory.Items.Add("All return types"); foreach (string type in reference.GetFunctions().Select(f => f.Declaration.Split(' ')[0]).Distinct().OrderBy(t => t)) cboFunctionCategory.Items.Add(type); cboFunctionCategory.SelectedIndex = 0; rendering = false;
            FilterReference(); if (engineSource == null) rtbFunctionInformation.Text = "Select a configured K1 or K2 installation, or provide that game's nwscript.nss in an include folder (Settings).";
        }
        private void FilterReference()
        {
            if (rendering) return; string category = cboFunctionCategory.SelectedIndex <= 0 ? "" : Convert.ToString(cboFunctionCategory.SelectedItem);
            lvwFunctions.BeginUpdate(); lvwFunctions.Items.Clear(); foreach (var f in reference.FilterFunctions(txtFunctionSearch.Text).Where(f => category.Length == 0 || f.Declaration.StartsWith(category + " "))) lvwFunctions.Items.Add(new ListViewItem(new[] { f.Name, f.Declaration.Split(' ')[0] }) { Tag = f, ToolTipText = f.Declaration }); lvwFunctions.EndUpdate();
            // nwscript.nss declares engine constants as initialized globals without the const keyword.
            lvwConstants.BeginUpdate(); lvwConstants.Items.Clear(); if (referenceAnalysis != null) foreach (var c in referenceAnalysis.Symbols.Where(s => (s.Kind == "Constant" || s.Kind == "Variable") && s.Name.IndexOf(txtConstantSearch.Text, StringComparison.OrdinalIgnoreCase) >= 0)) lvwConstants.Items.Add(new ListViewItem(new[] { c.Name, c.Type, c.Value }) { Tag = c }); lvwConstants.EndUpdate();
        }
        private void RefreshAnalysis()
        {
            ColourSource(); analysis = Document == null ? null : ScriptAnalysis.Inspect(rtbSourceCode.Text, Document.Name); tvwSymbols.Nodes.Clear(); lvwIncludes.Items.Clear(); rendering = true; cboScriptSymbol.Items.Clear();
            if (analysis != null)
            {
                foreach (string kind in new[] { "Function", "Variable", "Structure", "Constant", "Include" }) { var root = tvwSymbols.Nodes.Add(kind + "s"); foreach (var symbol in analysis.Symbols.Where(s => s.Kind == kind)) { root.Nodes.Add(new TreeNode(symbol.Name + " (line " + symbol.Line + ")") { Tag = symbol }); if (kind == "Function") cboScriptSymbol.Items.Add(symbol); } }
                foreach (var include in analysis.Includes) lvwIncludes.Items.Add(new ListViewItem(new[] { include.Name, "Not resolved yet", "" }) { Tag = include });
            }
            rendering = false;
        }
        private ScriptSource ResolveSource(string name, ScriptTab owner)
        {
            name = ScriptSource.NormalizeName(name);
            var buffers = Documents.Where(d => d.Source != null && (owner == null || d.Game == owner.Game) && String.Equals(d.Name, name, StringComparison.OrdinalIgnoreCase)).ToArray();
            if (buffers.Length > 1) throw new InvalidOperationException("More than one open document is named " + name + ". Close the unrelated copy before resolving includes.");
            if (buffers.Length == 1) return new ScriptSource(name, buffers[0].Source.GetBytes(), String.IsNullOrEmpty(buffers[0].Path) ? "Open document" : buffers[0].Path);
            var folders = new List<string>(); if (owner != null && owner.Source != null && !String.IsNullOrEmpty(owner.Source.SourcePath)) folders.Add(Path.GetDirectoryName(owner.Source.SourcePath)); folders.AddRange(includeDirectories);
            if (session != null && session.Project != null) { folders.Add(session.Project.ProjectDirectory); folders.Add(Path.Combine(session.Project.ProjectDirectory, "Resources")); }
            foreach (string folder in folders.Distinct(StringComparer.OrdinalIgnoreCase)) { string path = Path.Combine(folder, name); if (File.Exists(path)) return new ScriptSource(name, File.ReadAllBytes(path), path); }
            if (session != null && owner != null && owner.Game >= 0 && session.App.GetGame(owner.Game).IsAvailable) { byte[] bytes = session.App.Resources.GetGameResource(owner.Game, Path.GetFileNameWithoutExtension(name), "nss"); if (bytes != null) return new ScriptSource(name, bytes, "K" + (owner.Game + 1) + " game resource"); }
            return null;
        }
        private void ResolveIncludes()
        {
            if (Document == null) return; RefreshAnalysis(); tvwDependencies.Nodes.Clear(); var root = new ScriptSource(Document.Name, Document.GetBytes(), active.Path);
            var set = ScriptDependencySet.Resolve(root, name => ResolveSource(name, active), false, CancellationToken.None);
            foreach (var source in set.Sources) tvwDependencies.Nodes.Add(new TreeNode(source.Name) { Tag = new { source.Name, source.Location, Bytes = source.Bytes.Length } });
            foreach (ListViewItem item in lvwIncludes.Items) { var include = (ScriptSymbol)item.Tag; ScriptSource resolved = null; try { resolved = ResolveSource(include.Name, active); } catch (ArgumentException) { } item.SubItems[1].Text = resolved == null ? "Missing" : "Resolved"; item.SubItems[2].Text = resolved == null ? "" : resolved.Location; }
            diagnostics.RemoveAll(d => d.File == Document.Name); diagnostics.AddRange(set.Diagnostics); RenderDiagnostics(); Log("Analysis", set.Sources.Count + " source files in the include closure; " + set.Diagnostics.Count + " findings. Dependencies are listed once, including shared and cyclic includes.");
        }
        private void OpenInclude()
        {
            if (lvwIncludes.SelectedItems.Count == 0) return; string name = ((ScriptSymbol)lvwIncludes.SelectedItems[0].Tag).Name; var source = ResolveSource(name, active); if (source == null) throw new FileNotFoundException("Include not found: " + name);
            if (File.Exists(source.Location)) LoadFile(source.Location, false); else LoadBytes(source.Bytes, source.Name, source.Location, true, active.Game);
        }
        private void Insert(string text) { if (!Writable) throw new InvalidOperationException("Save an editable copy first."); rtbSourceCode.SelectedText = text; rtbSourceCode.Focus(); RefreshAnalysis(); }
        private void GoToSymbol(ScriptSymbol symbol) { if (symbol == null || Document == null) return; GoToPosition(symbol.Line, symbol.Column, symbol.Name.Length); }
        public void ShowSourceLocation(int line,int column) { if (line < 1 || column < 1) throw new ArgumentOutOfRangeException("line", "Use one-based source coordinates."); GoToPosition(line,column); }
        private void GoToPosition(int line, int column, int length = 0) { int start = rtbSourceCode.GetFirstCharIndexFromLine(Math.Max(0, line - 1)); if (start < 0) return; start = Math.Min(rtbSourceCode.TextLength, start + Math.Max(0, column - 1)); rtbSourceCode.Select(start, Math.Min(length, rtbSourceCode.TextLength - start)); tabScriptViews.SelectedTab = tpgSourceCode; rtbSourceCode.ScrollToCaret(); rtbSourceCode.Focus(); }
        private void GoToLine() { string text = RequestText("Go to line", "1"); if (text == null) return; int line; if (!Int32.TryParse(text, out line) || line < 1 || line > rtbSourceCode.Lines.Length) throw new ArgumentException("Enter an existing line number."); GoToPosition(line, 1); }
        private string SelectedWord() { if (rtbSourceCode.SelectionLength > 0) return rtbSourceCode.SelectedText; string s = rtbSourceCode.Text; int a = rtbSourceCode.SelectionStart, b = a; while (a > 0 && (Char.IsLetterOrDigit(s[a - 1]) || s[a - 1] == '_')) a--; while (b < s.Length && (Char.IsLetterOrDigit(s[b]) || s[b] == '_')) b++; return s.Substring(a, b - a); }
        private void GoToDefinition() { RefreshAnalysis(); if (analysis == null) return; string word = SelectedWord(); var symbol = analysis.Symbols.FirstOrDefault(s => s.Name == word && s.Kind != "Include"); if (symbol != null) GoToSymbol(symbol); else FunctionHelp(); }
        private void FunctionHelp() { string word = SelectedWord(); clsTextEditor.func f; if (!reference.TryGetFunction(word, out f)) throw new InvalidOperationException("No engine function definition found for " + word + "."); txtFunctionSearch.Text = word; tabReference.SelectedTab = tpgFunctions; rtbFunctionInformation.Text = f.Declaration + "\r\n\r\n" + f.Comment; }
        private void FindReferences() { RefreshAnalysis(); if (analysis == null) return; ShowSearch(analysis.References(SelectedWord())); Log("Analysis", "Reference matches are lexical occurrences in the current document, excluding comments and strings."); }
        private void ShowSearch(IEnumerable<ScriptSymbol> matches) { lvwSearchResults.Items.Clear(); foreach (var m in matches) lvwSearchResults.Items.Add(new ListViewItem(new[] { active.Name, m.Line.ToString(), m.Column.ToString(), rtbSourceCode.Lines.ElementAtOrDefault(m.Line - 1) ?? "" }) { Tag = m }); tabDiagnostics.SelectedTab = tpgSearchResults; }
        private void Find()
        {
            if (Document == null) return; string text = RequestText("Find text in this script (case-sensitive)", rtbSourceCode.SelectedText); if (String.IsNullOrEmpty(text)) return;
            var matches = ScriptAnalysis.Inspect(rtbSourceCode.Text, active.Name).FindText(text);
            ShowSearch(matches); if (matches.Length > 0) GoToSymbol(matches[0]); Log("Analysis", matches.Length + " text matches.");
        }
        private void Replace() { if (!Writable) return; string find = RequestText("Replace all — text to find (case-sensitive)", rtbSourceCode.SelectedText); if (String.IsNullOrEmpty(find)) return; string replacement = RequestText("Replacement text", ""); if (replacement == null) return; InsertWhole(rtbSourceCode.Text.Replace(find, replacement)); }
        private void InsertWhole(string text) { if (!Writable) throw new InvalidOperationException("This script is read-only."); int caret = rtbSourceCode.SelectionStart; rtbSourceCode.Text = text; rtbSourceCode.Select(Math.Min(caret, rtbSourceCode.TextLength), 0); RefreshAnalysis(); }
        private void FormatSource() { if (Writable) InsertWhole(ScriptAnalysis.Indent(rtbSourceCode.Text)); }
        private void CommentSelection(bool remove)
        {
            if (!Writable) return; int first = rtbSourceCode.GetLineFromCharIndex(rtbSourceCode.SelectionStart), last = rtbSourceCode.GetLineFromCharIndex(rtbSourceCode.SelectionStart + Math.Max(0, rtbSourceCode.SelectionLength - 1)); var lines = rtbSourceCode.Text.Split('\n');
            for (int i = first; i <= last; i++) { if (remove) { int indent = lines[i].Length - lines[i].TrimStart(' ', '\t').Length; if (lines[i].Substring(indent).StartsWith("//")) lines[i] = lines[i].Remove(indent, 2); } else lines[i] = "//" + lines[i]; }
            InsertWhole(String.Join("\n", lines));
        }
        private void ValidateSource() { if (Document == null) { Disassemble(); return; } ResolveIncludes(); Log("Analysis", "Structural/include checks finished. Types, function signatures and game behaviour require the compiler/game; this is not a runtime safety guarantee."); tabDiagnostics.SelectedTab = tpgErrorList; }
        private void Disassemble()
        {
            if (active == null) return; byte[] bytes = active.Compiled; if (bytes == null && File.Exists(active.CompiledPath)) bytes = File.ReadAllBytes(active.CompiledPath);
            if (bytes == null) throw new InvalidOperationException("Compile this source first or open an NCS file."); bool stale = active.Source != null && (active.CompiledGame != active.Game || active.CompiledSource == null || !active.CompiledSource.SequenceEqual(active.Source.GetBytes()));
            var result = CompiledScriptInspector.Inspect(bytes, active.Source == null || active.CompiledGame == active.Game ? engineSource : null);
            active.Bytecode = (stale ? "Previous successful build: the source or target game has changed. Compile again to update this bytecode." + Environment.NewLine : "") + String.Join(Environment.NewLine, result.Instructions) + Environment.NewLine + String.Join(Environment.NewLine, result.Report.Errors.Concat(result.Report.Warnings).Concat(result.Report.Notes)); rtbBytecode.Text = active.Bytecode; rendering = true; tabScriptViews.SelectedTab = tpgBytecode; rendering = false; Log("Analysis", result.Instructions.Count + " instructions decoded; " + result.Report.Errors.Count + " structural errors. This is disassembly, not recovered source.");
        }
        private void ExportBytecode() { if (active == null || String.IsNullOrEmpty(active.Bytecode)) Disassemble(); sfdBytecode.Filter = "Disassembly text (*.txt)|*.txt"; sfdBytecode.FileName = Path.GetFileNameWithoutExtension(active.Name) + "-bytecode.txt"; if (sfdBytecode.ShowDialog(this) != DialogResult.OK) return; EnsureOutput(sfdBytecode.FileName); ResourceFileWriter.Write(sfdBytecode.FileName, new UTF8Encoding(false).GetBytes(active.Bytecode), true, true); }
        private void ClearDiagnostics() { diagnostics.Clear(); RenderDiagnostics(); }
        private void RenderDiagnostics()
        {
            lvwErrors.Items.Clear(); foreach (var d in diagnostics.Where(d => d.Severity == "Error" ? tsbShowErrors.Checked : d.Severity == "Warning" ? tsbShowWarnings.Checked : tsbShowMessages.Checked)) lvwErrors.Items.Add(new ListViewItem(new[] { d.Severity, d.Code, d.Message, d.File, d.Line.ToString(), d.Column.ToString() }) { Tag = d });
            stlErrors.Text = tsbShowErrors.Text = "Errors: " + diagnostics.Count(d => d.Severity == "Error"); stlWarnings.Text = tsbShowWarnings.Text = "Warnings: " + diagnostics.Count(d => d.Severity == "Warning");
        }
        private void GoToDiagnostic()
        {
            if (lvwErrors.SelectedItems.Count == 0) return; var d = (ScriptDiagnostic)lvwErrors.SelectedItems[0].Tag; string name = Path.GetFileName(d.File); var open = Documents.FirstOrDefault(x => String.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase));
            if (open != null) SelectDocument(open); else { var source = ResolveSource(name, active); if (source == null) throw new FileNotFoundException("The diagnostic source is no longer available: " + name); if (File.Exists(source.Location)) LoadFile(source.Location, false); else LoadBytes(source.Bytes, source.Name, source.Location, true, active.Game); } GoToPosition(d.Line, d.Column);
        }
        private void InitializeExplorer()
        {
            Wire(StartIndex, tsbRefreshScripts); Wire(() => tvwScripts.ExpandAll(), tsbExpandScripts); Wire(() => tvwScripts.CollapseAll(), tsbCollapseScripts); txtScriptFilter.TextChanged += delegate { RefreshExplorer(); }; btnClearScriptFilter.Click += delegate { txtScriptFilter.Clear(); };
            Wire(() => OpenSelectedResource(false), mnuScriptOpen); Wire(() => OpenSelectedResource(true), mnuScriptOpenReadOnly); tvwScripts.NodeMouseDoubleClick += delegate { Run(() => OpenSelectedResource(false)); }; tvwScripts.NodeMouseClick += delegate(object sender, TreeNodeMouseClickEventArgs e) { if (e.Button == MouseButtons.Right) tvwScripts.SelectedNode = e.Node; };
            Wire(() => { OpenSelectedResource(true); Disassemble(); }, mnuScriptDisassemble); Wire(() => { OpenSelectedResource(true); ValidateSource(); }, mnuScriptValidate); Wire(() => { OpenSelectedResource(false); StartBuild(false); }, mnuScriptCompile);
            mnuScriptRename.Text = "Save Renamed Copy..."; Wire(() => { OpenSelectedResource(false); Save(true); }, mnuScriptRename);
            mnuScriptRemove.Text = "Close tab / hide from view"; Wire(() => { var document = tvwScripts.SelectedNode == null ? null : tvwScripts.SelectedNode.Tag as ScriptTab; if (document != null) CloseTabs(new[] { document }); else { var resource = SelectedResource(); if (resource != null) hiddenResources.Add(resource.Location + "|" + resource.Name); RefreshExplorer(); } }, mnuScriptRemove);
            Wire(() => CopyText(SelectedPath()), mnuScriptCopyPath); Wire(() => { var r = SelectedResource(); if (r != null) prgScriptProperties.SelectedObject = r; else OpenSelectedResource(false); tabScriptViews.SelectedTab = tpgScriptProperties; }, mnuScriptProperties);
            Wire(() => { string path = SelectedPath(); if (File.Exists(path)) Process.Start(new ProcessStartInfo("explorer.exe", "/select,\"" + path + "\"") { UseShellExecute = true }); }, mnuScriptOpenLocation);
            cmsScripts.Opening += delegate {
                var tag = tvwScripts.SelectedNode == null ? null : tvwScripts.SelectedNode.Tag; var document = tag as ScriptTab; var resource = tag as BrowserResource; bool selected = document != null || resource != null;
                string name = document != null ? document.Name : resource != null ? resource.Name : ""; bool source = Path.GetExtension(name).Equals(".nss", StringComparison.OrdinalIgnoreCase);
                mnuScriptOpen.Enabled = mnuScriptOpenReadOnly.Enabled = mnuScriptValidate.Enabled = mnuScriptRemove.Enabled = mnuScriptProperties.Enabled = selected;
                mnuScriptCompile.Enabled = selected && source && buildCancel == null; mnuScriptDisassemble.Enabled = selected && (!source || document != null && File.Exists(document.CompiledPath)); mnuScriptRename.Enabled = selected && source;
                mnuScriptCopyPath.Enabled = !String.IsNullOrEmpty(SelectedPath()); mnuScriptOpenLocation.Enabled = File.Exists(SelectedPath());
            };
        }
        private string SelectedPath() { var document = tvwScripts.SelectedNode == null ? null : tvwScripts.SelectedNode.Tag as ScriptTab; var resource = SelectedResource(); return document != null ? document.Path : resource == null ? "" : resource.Location; }
        private BrowserResource SelectedResource() { return tvwScripts.SelectedNode == null ? null : tvwScripts.SelectedNode.Tag as BrowserResource; }
        private void OpenSelectedResource(bool readOnly) { var node = tvwScripts.SelectedNode; if (node == null) return; var document = node.Tag as ScriptTab; if (document != null) { SelectDocument(document); return; } var r = node.Tag as BrowserResource; if (r == null) return; if (r.Entry == null) LoadFile(r.Location, readOnly); else LoadBytes(ResourceBrowser.Read(r, session.App.Resources), r.Name, r.Location, true, active == null ? session.GameIndex : active.Game); }
        private async void StartIndex()
        {
            if (indexCancel != null) indexCancel.Cancel(); indexedGame = active == null ? -1 : active.Game; resources.Clear(); hiddenResources.Clear(); RefreshExplorer(); if (session == null || active == null || active.Game < 0) return;
            var cancellation = new CancellationTokenSource(); indexCancel = cancellation; var game = session.App.GetGame(active.Game); string root = session.App.Context.Mods.RootDirectory;
            try { var index = await Task.Run(() => ResourceBrowser.Load(game, root, cancellation.Token)); if (IsDisposed || cancellation.IsCancellationRequested) return; resources = index.Resources.Where(r => new[] { ".nss", ".ncs" }.Contains(Path.GetExtension(r.Name).ToLowerInvariant())).ToList(); RefreshExplorer(); foreach (string problem in index.Problems) Log("Analysis", problem); }
            catch (OperationCanceledException) { } catch (Exception error) { if (!IsDisposed) Report(error); } finally { if (indexCancel == cancellation) indexCancel = null; cancellation.Dispose(); }
        }
        private void RefreshExplorer()
        {
            string filter = txtScriptFilter.Text; tvwScripts.BeginUpdate(); tvwScripts.Nodes.Clear(); var open = tvwScripts.Nodes.Add("Open documents"); foreach (var d in Documents.Where(d => d.Name.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0)) open.Nodes.Add(new TreeNode(d.Name) { Tag = d }); open.Expand();
            foreach (var group in resources.Where(r => r.Name.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0 && !hiddenResources.Contains(r.Location + "|" + r.Name)).GroupBy(r => r.Source)) { var parent = tvwScripts.Nodes.Add(group.Key + " (" + group.Count() + ")"); foreach (var r in group) parent.Nodes.Add(new TreeNode(r.Name) { Tag = r, ToolTipText = r.Location }); } tvwScripts.ShowNodeToolTips = true; tvwScripts.EndUpdate();
        }
    }
}
