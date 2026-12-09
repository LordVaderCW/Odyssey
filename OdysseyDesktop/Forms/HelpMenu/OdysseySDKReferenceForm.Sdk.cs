// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Odyssey.Classes.Global.Application;
using Odyssey.Classes.Systems.Documentation;
using Odyssey.Classes.Systems.Resources;
using OdysseyDesktop.Services;
namespace OdysseyDesktop.Forms.HelpMenu
{
    public partial class OdysseySDKReferenceForm : IDesktopSessionForm
    {
        private DesktopSession session;
        private CancellationTokenSource cancellation;
        private readonly List<string> assemblyPaths = new List<string>();
        private readonly Dictionary<string,string> xmlPaths = new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
        private readonly List<SdkReferenceEntry> history = new List<SdkReferenceEntry>();
        private int position = -1;
        private bool rendering;
        private string memberFilter = "",selectedType;
        private FunctionExample[] sourceExamples = new FunctionExample[0];
        public SdkReferenceSnapshot Snapshot { get; private set; }
        public string XmlCommentsPath { get; private set; }
        public SdkReferenceEntry SelectedEntry { get; private set; }
        public bool IsBusy => cancellation != null;
        public Task CurrentOperation { get; private set; }
        public string ExampleSourcePath { get; set; } = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Examples","FunctionLibrary.cs");
        public Action OpenDocumentation { get; set; }
        public Action<string> Launch { get; set; } = url => Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
        public Func<string> RequestAssemblyPath { get; set; }
        public Func<string> RequestReferencePath { get; set; }
        public Func<string> RequestExamplePath { get; set; }
        private void InitializeSdkForm()
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            RequestAssemblyPath = () => ofdAssembly.ShowDialog(this) == DialogResult.OK ? ofdAssembly.FileName : null; RequestReferencePath = () => sfdReference.ShowDialog(this) == DialogResult.OK ? sfdReference.FileName : null; RequestExamplePath = () => sfdExample.ShowDialog(this) == DialogResult.OK ? sfdExample.FileName : null;
            lblDescription.Text = "Inspect real metadata and XML comments without executing assembly code. Examples are captured source, never run here.";
            foreach (var view in new[] { rtbOverview,rtbSignature,rtbReturns,rtbExamples }) { view.Clear(); view.ReadOnly = true; }
            chkShowNonPublicTypes.Text = "Show non-public types / members"; cboSearchType.Items.Clear(); cboSearchType.Items.AddRange(new object[] { "All","Types","Members","Namespaces" }); cboSearchType.SelectedIndex = 0;
            ttpReference.SetToolTip(cboExample,"Actual XML examples or up to 20 related FunctionLibrary source matches. Copied methods need their original imports and containing class when compiled.");
            cboLanguage.Items.Clear(); cboLanguage.Items.Add("C# source / XML example text"); cboLanguage.SelectedIndex = 0; cboLanguage.Enabled = false; cboExample.Items.Clear();
            var loadXml = new ToolStripButton("Load XML comments"); tlsReference.Items.Add(loadXml); loadXml.Click += async delegate { if (!IsBusy && Snapshot != null && ofdXMLDocumentation.ShowDialog(this) == DialogResult.OK) await LoadReferenceAsync(Snapshot.AssemblyPath,ofdXMLDocumentation.FileName); };
            tsbLoadAssembly.Click += async delegate { string path = RequestAssemblyPath(); if (path != null) await LoadReferenceAsync(path); }; tsbRefresh.Click += async delegate { await ReloadAsync(); };
            cboAssembly.SelectedIndexChanged += async delegate { if (!rendering && cboAssembly.SelectedIndex >= 0) await LoadReferenceAsync(assemblyPaths[cboAssembly.SelectedIndex]); };
            foreach (var check in new[] { chkShowNonPublicTypes,chkShowInheritedMembers,chkShowObsoleteMembers }) check.CheckedChanged += async delegate { if (!rendering && Snapshot != null) await ReloadAsync(); };
            btnSearch.Click += delegate { RenderTree(); }; txtSearch.KeyDown += (sender,e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; RenderTree(); } }; cboSearchType.SelectedIndexChanged += delegate { RenderTree(); };
            tvwObjectBrowser.AfterSelect += (sender,e) => { if (!rendering && e.Node.Tag is SdkReferenceEntry) Navigate((SdkReferenceEntry)e.Node.Tag); }; lvwMembers.SelectedIndexChanged += delegate { if (!rendering && lvwMembers.SelectedItems.Count == 1) Navigate((SdkReferenceEntry)lvwMembers.SelectedItems[0].Tag); };
            lvwMembers.DoubleClick += delegate { if (SelectedEntry?.Kind == "NestedType") Navigate(Snapshot.Entries.FirstOrDefault(e => e.Kind == "Type" && e.Id == SelectedEntry.Id)); };
            Wire(() => NavigateHistory(-1),tsbBack); Wire(() => NavigateHistory(1),tsbForward); Wire(() => Navigate(Snapshot?.Entries.FirstOrDefault(e => e.Kind == "Type")),tsbHome);
            Wire(() => tvwObjectBrowser.ExpandAll(),tsbExpandAll); Wire(() => tvwObjectBrowser.CollapseAll(),tsbCollapseAll); Wire(SynchronizeTree,tsbSynchronise);
            var kinds = new[] { "","Constructor","Method","Property","Field","Event","NestedType" }; var buttons = new[] { tsbAllMembers,tsbConstructors,tsbMethods,tsbProperties,tsbFields,tsbEvents,tsbNestedTypes };
            for (int i = 0; i < buttons.Length; i++) { string kind = kinds[i]; var selected = buttons[i]; selected.Click += delegate { memberFilter = kind; foreach (var b in buttons) b.Checked = b == selected; RenderMembers(); }; }
            Wire(() => Copy(SelectedEntry?.Signature),tsbCopySignature,mnuMemberCopySignature); Wire(() => Copy(SelectedEntry?.Name),mnuMemberCopyName); Wire(() => Copy(SelectedEntry?.Id),mnuMemberCopyReference);
            Wire(() => { tabReference.SelectedTab = tpgOverview; },mnuMemberViewReference); Wire(() => { tabReference.SelectedTab = tpgExamples; },mnuMemberViewExamples); Wire(() => { tabReference.SelectedTab = tpgMetadata; },mnuMemberProperties,mnuBrowserProperties);
            Wire(() => Navigate(tvwObjectBrowser.SelectedNode?.Tag as SdkReferenceEntry),mnuBrowserOpen); Wire(() => tvwObjectBrowser.SelectedNode?.Expand(),mnuBrowserExpand); Wire(() => tvwObjectBrowser.SelectedNode?.Collapse(),mnuBrowserCollapse); Wire(() => Copy((tvwObjectBrowser.SelectedNode?.Tag as SdkReferenceEntry)?.Name ?? tvwObjectBrowser.SelectedNode?.Text),mnuBrowserCopyName); Wire(() => Copy((tvwObjectBrowser.SelectedNode?.Tag as SdkReferenceEntry)?.TypeName ?? tvwObjectBrowser.SelectedNode?.Text),mnuBrowserCopyFullName);
            foreach (var item in new ToolStripItem[] { tsbOpenSource,mnuMemberOpenSource,mnuBrowserOpenSource }) { item.Text = "Find source online"; item.ToolTipText = "Search the SDK repository. The current published revision may differ from this local assembly."; } Wire(FindSource,tsbOpenSource,mnuMemberOpenSource,mnuBrowserOpenSource);
            Wire(() => Copy(rtbExamples.Text),tsbCopyExample); btnCopyExample.Click += delegate { Run(() => Copy(rtbExamples.Text)); }; btnSaveExample.Click += delegate { Run(SaveExampleDialog); }; cboExample.SelectedIndexChanged += delegate { rtbExamples.Text = (cboExample.SelectedItem as ExampleRow)?.Code ?? ""; UpdateState(); };
            Wire(ExportDialog,tsbExportReference); btnExportReference.Click += delegate { Run(ExportDialog); }; btnGenerateReference.Text = "Generate HTML"; btnGenerateReference.Click += delegate { Run(() => { if (fbdReferenceDirectory.ShowDialog(this) == DialogResult.OK) { string path = Path.Combine(fbdReferenceDirectory.SelectedPath,"index.html"); if (File.Exists(path) && MessageBox.Show(this,"Replace the existing index.html? A backup will be kept.","Generate reference",MessageBoxButtons.OKCancel) != DialogResult.OK) return; SaveReference(path); } }); };
            Wire(() => { var box = CodeBox(); if (box != null) Copy(box.SelectionLength == 0 ? box.Text : box.SelectedText); },mnuCodeCopy); Wire(() => CodeBox()?.SelectAll(),mnuCodeSelectAll); Wire(() => { if (CodeBox() == rtbExamples) SaveExampleDialog(); else { string path = RequestExamplePath(); if (path != null) SaveText(path,CodeBox()?.Text ?? ""); } },mnuCodeSaveAs);
            btnSDKDocumentation.Click += delegate { if (OpenDocumentation != null) OpenDocumentation(); else if (session != null) { var form = new OdysseyDocumentationForm(); form.BindSession(session); form.Show(this); } }; btnCancelOperation.Click += delegate { cancellation?.Cancel(); }; btnClose.Click += delegate { Close(); };
            Shown += async delegate { if (Snapshot == null && !IsBusy) await LoadReferenceAsync(typeof(clsMain).Assembly.Location); }; FormClosing += delegate { cancellation?.Cancel(); }; Disposed += delegate { cancellation?.Cancel(); }; UpdateState();
        }
        public void BindSession(DesktopSession value) { session = value ?? throw new ArgumentNullException(nameof(value)); UpdateState(); }
        private void Wire(Action action,params ToolStripItem[] items) { foreach (var item in items) item.Click += delegate { Run(action); }; }
        public Task LoadReferenceAsync(string path,string xmlPath = null) { if (IsBusy) return CurrentOperation ?? Task.FromResult(0); string full = Path.GetFullPath(path),savedXml; if (xmlPath == null && xmlPaths.TryGetValue(full,out savedXml)) xmlPath = savedXml; CurrentOperation = LoadCore(full,xmlPath ?? Path.ChangeExtension(full,".xml")); return CurrentOperation; }
        private Task ReloadAsync() => LoadReferenceAsync(Snapshot?.AssemblyPath ?? typeof(clsMain).Assembly.Location);
        private async Task LoadCore(string path,string xmlPath)
        {
            var operation = new CancellationTokenSource(); cancellation = operation; UpdateState();
            try { bool nonPublic = chkShowNonPublicTypes.Checked,inherited = chkShowInheritedMembers.Checked,obsolete = chkShowObsoleteMembers.Checked; string sourcePath = ExampleSourcePath; var snapshot = await Task.Run(() => SdkReferenceCatalog.Load(path,xmlPath,nonPublic,inherited,obsolete,operation.Token)); var examples = new FunctionExample[0]; string exampleIssue = null; try { if (File.Exists(sourcePath)) examples = await Task.Run(() => FunctionExampleCatalog.Load(sourcePath,operation.Token).ToArray()); else exampleIssue = "Packaged FunctionLibrary source is unavailable."; } catch (Exception e) { if (!(e is IOException || e is DecoderFallbackException || e is UnauthorizedAccessException)) throw; exampleIssue = "Source examples unavailable: "+e.Message; } operation.Token.ThrowIfCancellationRequested(); if (IsDisposed) return;
                string previousId = Snapshot != null && Snapshot.AssemblyPath.Equals(snapshot.AssemblyPath,StringComparison.OrdinalIgnoreCase) ? SelectedEntry?.Id : null; string previousOwner = SelectedEntry?.TypeName;
                Snapshot = snapshot; XmlCommentsPath = Path.GetFullPath(xmlPath); xmlPaths[snapshot.AssemblyPath] = XmlCommentsPath; sourceExamples = examples; history.Clear(); position = -1; SelectedEntry = null; selectedType = null; if (!assemblyPaths.Any(p => p.Equals(snapshot.AssemblyPath,StringComparison.OrdinalIgnoreCase))) assemblyPaths.Add(snapshot.AssemblyPath); rendering = true; cboAssembly.Items.Clear(); cboAssembly.Items.AddRange(assemblyPaths.Select(p => (object)(Path.GetFileName(p)+" — "+p)).ToArray()); cboAssembly.SelectedIndex = assemblyPaths.FindIndex(p => p.Equals(snapshot.AssemblyPath,StringComparison.OrdinalIgnoreCase)); rendering = false; RenderTree(); Navigate(snapshot.Entries.FirstOrDefault(e => e.Id == previousId && e.TypeName == previousOwner) ?? snapshot.Entries.FirstOrDefault(e => e.Kind == "Type")); stlAssemblyCount.Text = "Inspected sources: "+assemblyPaths.Count; stlNamespaceCount.Text = "Namespaces: "+snapshot.Entries.Where(e => e.Kind == "Type").Select(e => e.Namespace).Distinct().Count(); stlTypeCount.Text = "Types: "+snapshot.Entries.Count(e => e.Kind == "Type"); stlMemberCount.Text = "Members: "+snapshot.Entries.Count(e => e.Kind != "Type"); Status((snapshot.Problems.Length == 0 ? "Metadata/XML loaded; inspection domain unloaded. No code was executed." : String.Join(" | ",snapshot.Problems.Take(4)))+(exampleIssue == null ? "" : " | "+exampleIssue)); }
            catch (OperationCanceledException) { Status("Cancelled; previous reference retained."); } catch (Exception e) { Status(e.Message); }
            finally { if (cancellation == operation) cancellation = null; operation.Dispose(); if (!IsDisposed) UpdateState(); }
        }
        private bool Matches(SdkReferenceEntry entry) { string query = txtSearch.Text; return query.Length == 0 || (entry.Name+" "+entry.TypeName+" "+entry.Id).IndexOf(query,StringComparison.OrdinalIgnoreCase) >= 0; }
        private void RenderTree()
        {
            if (Snapshot == null) return; rendering = true; tvwObjectBrowser.BeginUpdate(); tvwObjectBrowser.Nodes.Clear(); string query = txtSearch.Text; int mode = cboSearchType.SelectedIndex;
            var owners = new HashSet<string>(Snapshot.Entries.Where(e => (mode != 2 || e.Kind != "Type") && Matches(e)).Select(e => e.TypeName),StringComparer.Ordinal);
            foreach (var group in Snapshot.Entries.Where(e => e.Kind == "Type").GroupBy(e => e.Namespace)) { var types = group.Where(t => query.Length == 0 || (mode == 3 ? t.Namespace.IndexOf(query,StringComparison.OrdinalIgnoreCase) >= 0 : mode == 1 ? Matches(t) : owners.Contains(t.TypeName))).ToArray(); if (types.Length == 0) continue; var root = tvwObjectBrowser.Nodes.Add(group.Key.Length == 0 ? "(global namespace)" : group.Key); foreach (var type in types) root.Nodes.Add(new TreeNode(type.Name) { Tag = type,ToolTipText = type.TypeName }); }
            tvwObjectBrowser.EndUpdate(); rendering = false; RenderMembers(); Status("Browser filter applied to captured metadata.");
        }
        private void RenderMembers()
        {
            rendering = true; lvwMembers.BeginUpdate(); lvwMembers.Items.Clear(); if (Snapshot != null && selectedType != null) foreach (var entry in Snapshot.Entries.Where(e => e.TypeName == selectedType && e.Kind != "Type" && (memberFilter.Length == 0 || e.Kind == memberFilter) && (cboSearchType.SelectedIndex == 1 || cboSearchType.SelectedIndex == 3 || Matches(e)))) lvwMembers.Items.Add(new ListViewItem(new[] { entry.Name,entry.Kind,entry.ReturnType,entry.Access,entry.DeclaredIn }) { Tag = entry,ToolTipText = entry.Signature }); lvwMembers.EndUpdate(); rendering = false;
        }
        public void Navigate(SdkReferenceEntry entry)
        {
            if (entry == null || Snapshot == null) return; if (!Snapshot.Entries.Contains(entry)) throw new ArgumentException("Select an entry from the current snapshot."); if (position >= 0 && ReferenceEquals(history[position],entry)) { ShowEntry(entry); return; } if (position+1 < history.Count) history.RemoveRange(position+1,history.Count-position-1); history.Add(entry); if (history.Count > 100) history.RemoveAt(0); position = history.Count-1; ShowEntry(entry);
        }
        private void NavigateHistory(int offset) { int next = position+offset; if (next < 0 || next >= history.Count) return; position = next; ShowEntry(history[position]); }
        private void ShowEntry(SdkReferenceEntry entry)
        {
            SelectedEntry = entry; if (selectedType != entry.TypeName) { selectedType = entry.TypeName; RenderMembers(); } rtbOverview.Text = entry.TypeName+"\r\n"+entry.Summary+"\r\n\r\n"+entry.Remarks+(entry.Obsolete ? "\r\nMarked obsolete in metadata." : "")+(entry.Inherited ? "\r\nInherited from "+entry.DeclaredIn : ""); rtbSignature.Text = entry.Signature; rtbReturns.Text = entry.ReturnType+"\r\n"+(String.IsNullOrWhiteSpace(entry.Returns) ? "No return/value XML description is available." : entry.Returns);
            lvwParameters.Items.Clear(); foreach (var parameter in entry.Parameters) lvwParameters.Items.Add(new ListViewItem(new[] { parameter.Name,parameter.TypeName,parameter.Modifier,parameter.DefaultValue,parameter.Description })); lvwExceptions.Items.Clear(); foreach (var exception in entry.Exceptions) lvwExceptions.Items.Add(new ListViewItem(exception)); tvwInheritance.Nodes.Clear(); TreeNode parent = tvwInheritance.Nodes.Add(entry.TypeName); foreach (string type in entry.BaseTypes) parent = parent.Nodes.Add(type); tvwInheritance.ExpandAll(); lvwInterfaces.Items.Clear(); foreach (string iface in entry.Interfaces) { int dot = iface.LastIndexOf('.'); lvwInterfaces.Items.Add(new ListViewItem(new[] { dot < 0 ? iface : iface.Substring(dot+1),dot < 0 ? "" : iface.Substring(0,dot) })); }
            prgMetadata.SelectedObject = new { Snapshot.AssemblyName,Snapshot.ModuleVersionId,entry.Id,entry.TypeName,entry.DeclaredIn,entry.Kind,entry.Access,entry.Obsolete,entry.Inherited,Coverage = "Metadata and supplied XML only. No members, attributes or examples were executed." }; RenderExamples(); SynchronizeTree(); UpdateState();
        }
        private void RenderExamples()
        {
            cboExample.Items.Clear(); if (SelectedEntry == null) return; foreach (string text in SelectedEntry.Examples) cboExample.Items.Add(new ExampleRow { Name = "XML example",Code = text }); string type = SelectedEntry.TypeName.Split('.','+').Last().Split('`')[0];
            if (Snapshot.AssemblyName.StartsWith("Odyssey,",StringComparison.Ordinal)) foreach (var example in sourceExamples.Where(e => SelectedEntry.TypeName == "Odyssey.Examples.FunctionLibrary" && SelectedEntry.Kind == "Method" ? e.Name == SelectedEntry.Name : e.Code.Contains(type) && (SelectedEntry.Kind == "Type" || e.Code.Contains(SelectedEntry.Name+"(") || e.Code.Contains(SelectedEntry.Name+"<"))).Take(20)) cboExample.Items.Add(new ExampleRow { Name = example.ToString()+" / related source",Code = example.Code });
            if (cboExample.Items.Count > 0) cboExample.SelectedIndex = 0; else rtbExamples.Text = "No XML example or matching packaged source example is available for this selection.";
        }
        private sealed class ExampleRow { internal string Name,Code; public override string ToString() => Name; }
        private void SynchronizeTree() { if (SelectedEntry == null) return; rendering = true; foreach (TreeNode root in tvwObjectBrowser.Nodes) foreach (TreeNode node in root.Nodes) if ((node.Tag as SdkReferenceEntry)?.TypeName == SelectedEntry.TypeName) { tvwObjectBrowser.SelectedNode = node; node.EnsureVisible(); } rendering = false; }
        private void FindSource() { if (SelectedEntry == null || !Snapshot.AssemblyName.StartsWith("Odyssey,",StringComparison.Ordinal)) { Status("This assembly does not provide a verified source repository mapping."); return; } Launch(SdkProjectInfo.RepositoryUrl+"/search?q="+Uri.EscapeDataString(SelectedEntry.TypeName)+"&type=code"); Status("Opened repository source search; the online revision may differ from this assembly."); }
        private RichTextBox CodeBox() => cmsCode.SourceControl as RichTextBox ?? (tabReference.SelectedTab == tpgExamples ? rtbExamples : tabReference.SelectedTab == tpgSignature ? rtbSignature : rtbOverview);
        private static void Copy(string text) { if (!String.IsNullOrEmpty(text)) Clipboard.SetText(text); }
        private void ExportDialog() { string path = RequestReferencePath(); if (path != null) SaveReference(path); }
        public void SaveReference(string path) { if (Snapshot == null) throw new InvalidOperationException("Load a reference first."); SaveText(path,SdkReferenceCatalog.Export(Snapshot,Path.GetExtension(path)),true); }
        private void SaveExampleDialog() { if (cboExample.SelectedItem == null) return; string path = RequestExamplePath(); if (path != null) SaveText(path,rtbExamples.Text); }
        private void SaveText(string path,string text,bool reference = false)
        {
            if (session == null) throw new InvalidOperationException("Bind an SDK session first."); string full = Path.GetFullPath(path),extension = Path.GetExtension(full).ToLowerInvariant(); if (!(reference ? new[] { ".xml",".json",".html",".htm",".md",".txt" } : new[] { ".cs",".txt" }).Contains(extension)) throw new ArgumentException(reference ? "Export XML, JSON, HTML, Markdown or text." : "Save a C# or text copy."); if (assemblyPaths.Any(p => full.Equals(p,StringComparison.OrdinalIgnoreCase) || full.Equals(Path.ChangeExtension(p,".xml"),StringComparison.OrdinalIgnoreCase)) || xmlPaths.Values.Any(p => full.Equals(p,StringComparison.OrdinalIgnoreCase)) || full.Equals(Path.GetFullPath(ExampleSourcePath),StringComparison.OrdinalIgnoreCase) || full.Equals(session.SettingsPath,StringComparison.OrdinalIgnoreCase) || full.Equals(session.PreferencesPath,StringComparison.OrdinalIgnoreCase)) throw new IOException("Choose an output outside the source assemblies, XML comments, examples and settings."); byte[] bytes = new UTF8Encoding(false).GetBytes(text); if (bytes.Length > 64*1024*1024) throw new InvalidDataException("Reference output exceeds 64 MiB. Inspect a smaller assembly."); session.EnsureWritableOutput(full); ResourceFileWriter.Write(full,bytes,true,true); Status("Saved captured reference/source copy: "+full);
        }
        private void UpdateState() { if (IsDisposed) return; bool idle = !IsBusy,selected = SelectedEntry != null,example = cboExample.SelectedItem != null; foreach (Control control in new Control[] { cboAssembly,chkShowNonPublicTypes,chkShowInheritedMembers,chkShowObsoleteMembers,btnSearch,txtSearch,cboSearchType }) control.Enabled = idle; tsbLoadAssembly.Enabled = tsbRefresh.Enabled = idle; btnCancelOperation.Enabled = IsBusy; stpReferenceProgress.Visible = IsBusy; stpReferenceProgress.Style = ProgressBarStyle.Marquee; tsbBack.Enabled = idle && position > 0; tsbForward.Enabled = idle && position+1 < history.Count; tsbCopySignature.Enabled = idle && selected; tsbCopyExample.Enabled = btnCopyExample.Enabled = btnSaveExample.Enabled = idle && example; tsbExportReference.Enabled = btnExportReference.Enabled = btnGenerateReference.Enabled = idle && Snapshot != null; tsbOpenSource.Enabled = idle && selected && Snapshot.AssemblyName.StartsWith("Odyssey,",StringComparison.Ordinal); }
        private void Status(string text) { if (!IsDisposed) { stlStatus.Text = text; stlStatus.ToolTipText = text; } }
        private void Run(Action action) { try { action(); } catch (Exception e) { Status(e.Message); } }
    }
}
