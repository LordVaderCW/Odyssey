// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Odyssey.Classes.Systems.Resources;
using Odyssey.Classes.Systems.Resources.Search;
using OdysseyDesktop.Services;

namespace OdysseyDesktop.Forms.EditMenu
{
    public partial class OdysseyFindForm : IDesktopSessionForm
    {
        private DesktopSession session;
        private CancellationTokenSource cancellation;
        private DesktopSearchResult result;
        private string completedQuery;
        private bool closing;
        private int contextVersion;
        public Func<Form> GetCurrentDocument { get; set; }
        public Func<IEnumerable<Form>> GetOpenDocuments { get; set; }
        public Func<BrowserResource> GetSelectedResource { get; set; }
        public Func<ResourceOpenRequest,bool> OpenResource { get; set; }
        public Func<string> RequestExportPath { get; set; }
        public Task CurrentOperation { get; private set; }
        public ResourceContentSearchReport Report => result?.Report;
        public bool IsSearching => cancellation != null;
        private static readonly ResourceSearchField[] SearchFields = {
            ResourceSearchField.Name | ResourceSearchField.Content,ResourceSearchField.Name,ResourceSearchField.Content,
            ResourceSearchField.ResourceReference,ResourceSearchField.FieldName,ResourceSearchField.FieldValue,
            ResourceSearchField.StringReference,ResourceSearchField.LocalizedText,ResourceSearchField.DialogueText,
            ResourceSearchField.ScriptText,ResourceSearchField.ColumnName,ResourceSearchField.RowLabel,
            ResourceSearchField.CellValue,ResourceSearchField.Metadata
        };
        private void InitializeSdkForm()
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            cboLookIn.SelectedIndex = cboResourceType.SelectedIndex = cboSearchWithin.SelectedIndex = 0;
            RequestExportPath = () => sfdExportResults.ShowDialog(this) == DialogResult.OK ? sfdExportResults.FileName : null;
            lblFormDescription.AutoSize = false; lblFormDescription.AutoEllipsis = true; lblFormDescription.Width = pnlHeader.ClientSize.Width-24; lblFormDescription.Height = 30; lblFormDescription.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            ttpFind.SetToolTip(cboLookIn,"Current Selection searches selected text in the active editor. Selected Resource Source searches the browser resource's container or directory.");
            ttpFind.SetToolTip(btnOpenResult,"Open the result's resource. Its exact field, row or line address remains in the match preview.");
            ttpFind.SetToolTip(chkIncludeGameArchives,"Include KEY/BIF resources and members of game module/texture archives. Project archives are searched independently.");
            ttpFind.SetToolTip(chkSearchBackwards,"Reverse Find Next and choose the last result after a new search.");
            btnFindAll.Click += async delegate { await SearchAsync(); }; btnFindNext.Click += async delegate { await SearchAsync(1); }; btnFindPrevious.Click += async delegate { await SearchAsync(-1); };
            btnStopSearch.Click += delegate { cancellation?.Cancel(); Status("Stopping search; completed matches will be retained."); };
            btnClose.Click += delegate { Close(); }; btnClearResults.Click += delegate { ClearResults(); }; mnuResultClear.Click += delegate { ClearResults(); };
            btnOpenResult.Click += delegate { Run(() => OpenSelected(false)); }; mnuResultOpen.Click += delegate { Run(() => OpenSelected(false)); }; mnuResultOpenReadOnly.Click += delegate { Run(() => OpenSelected(true)); }; lvwSearchResults.DoubleClick += delegate { Run(() => OpenSelected(false)); };
            btnExportResults.Click += delegate { Run(Export); }; mnuResultExport.Click += delegate { Run(Export); };
            mnuResultCopyMatch.Click += delegate { Run(() => CopySelected(m => m.Preview)); };
            mnuResultCopyReference.Click += delegate { Run(() => CopySelected(m => Path.GetFileNameWithoutExtension(m.Input.Name))); };
            mnuResultCopySource.Click += delegate { Run(() => CopySelected(m => result.Sources[m.Input].BrowserResource?.Location ?? m.Input.Source)); };
            mnuResultSelectAll.Click += delegate { foreach (ListViewItem item in lvwSearchResults.Items) item.Selected = true; };
            mnuResultRemove.Click += delegate { foreach (ListViewItem item in lvwSearchResults.SelectedItems.Cast<ListViewItem>().ToArray()) lvwSearchResults.Items.Remove(item); UpdateState(); Preview(); };
            lvwSearchResults.SelectedIndexChanged += delegate { UpdateState(); Preview(); }; lvwSearchResults.HideSelection = false; lvwSearchResults.MultiSelect = true;
            cboLookIn.SelectedIndexChanged += delegate { UpdateState(); }; cboFindWhat.KeyDown += async delegate(object sender,KeyEventArgs e) { if (e.KeyCode == Keys.Enter) { e.Handled = e.SuppressKeyPress = true; await SearchAsync(1); } };
            FormClosing += delegate { closing = true; cancellation?.Cancel(); };
            Disposed += delegate { if (session != null) session.Changed -= SessionChanged; };
            UpdateState();
        }
        public void BindSession(DesktopSession value)
        { if (session != null) session.Changed -= SessionChanged; session = value ?? throw new ArgumentNullException(nameof(value)); session.Changed += SessionChanged; }
        private void SessionChanged(object sender,EventArgs args)
        { contextVersion++; cancellation?.Cancel(); completedQuery = null; result = null; lvwSearchResults.Items.Clear(); Preview(); UpdateState(); Status("SDK context changed. Run the search again for the new game/project."); }
        private void Status(string text) { if (IsDisposed) return; lblFormDescription.Text = text; ttpFind.SetToolTip(lblFormDescription,text); }
        private void Run(Action action) { try { action(); } catch (Exception error) { Status(error.Message); } }
        private string Fingerprint() => String.Join("|",new[] { cboFindWhat.Text,cboLookIn.SelectedIndex.ToString(),cboResourceType.SelectedIndex.ToString(),cboSearchWithin.SelectedIndex.ToString(),chkMatchCase.Checked.ToString(),chkMatchWholeWord.Checked.ToString(),chkUseRegularExpressions.Checked.ToString(),chkIncludeSubdirectories.Checked.ToString(),chkIncludeGameArchives.Checked.ToString(),chkIncludeOverride.Checked.ToString() });
        public Task SearchAsync(int direction = 0)
        { if (IsSearching) return CurrentOperation ?? Task.FromResult(0); CurrentOperation = SearchCoreAsync(direction); return CurrentOperation; }
        private async Task SearchCoreAsync(int direction)
        {
            if (closing || IsDisposed) return;
            int version = contextVersion; string fingerprint = Fingerprint();
            if (direction != 0 && fingerprint == completedQuery && lvwSearchResults.Items.Count > 0) { Navigate(direction); return; }
            CancellationTokenSource operation = null;
            try {
                if (session == null) throw new InvalidOperationException("Bind an SDK desktop session before searching.");
                var query = new ResourceSearchQuery { Text = cboFindWhat.Text,MatchCase = chkMatchCase.Checked,WholeWord = chkMatchWholeWord.Checked,RegularExpression = chkUseRegularExpressions.Checked,Fields = cboLookIn.SelectedIndex == 2 ? ResourceSearchField.Text : SearchFields[cboSearchWithin.SelectedIndex] };
                ResourceContentSearch.ValidateQuery(query); erpFindValidation.SetError(cboFindWhat,"");
                var plan = CapturePlan(query); operation = new CancellationTokenSource(); cancellation = operation; UpdateState(); Status("Searching captured documents and selected resource sources…");
                prgSearchProgress.Style = ProgressBarStyle.Marquee;
                var progress = new Progress<int>(count => { if (!IsDisposed && cancellation == operation) Status("Searching… " + count + " resources examined."); });
                DesktopSearchResult searched = await Task.Run(() => plan.Run(query,operation.Token,count => { if (count % 50 == 0) ((IProgress<int>)progress).Report(count); }));
                if (closing || IsDisposed || version != contextVersion) return;
                result = searched; completedQuery = fingerprint;
                lvwSearchResults.BeginUpdate(); try { lvwSearchResults.Items.Clear(); foreach (var match in result.Report.Matches) lvwSearchResults.Items.Add(new ListViewItem(new[] { match.Input.Name,Path.GetExtension(match.Input.Name),match.Location,match.Preview.Replace('\r',' ').Replace('\n',' '),match.Input.Source }) { Tag = match }); } finally { lvwSearchResults.EndUpdate(); }
                if (!cboFindWhat.Items.Contains(query.Text)) { cboFindWhat.Items.Insert(0,query.Text); while (cboFindWhat.Items.Count > 20) cboFindWhat.Items.RemoveAt(cboFindWhat.Items.Count-1); }
                Status(Coverage()); Preview();
                if (lvwSearchResults.Items.Count > 0) SelectResult((direction < 0) ^ chkSearchBackwards.Checked ? lvwSearchResults.Items.Count-1 : 0);
            } catch (Exception error) { if (!closing && !IsDisposed) { erpFindValidation.SetError(cboFindWhat,error.Message); Status(error.Message); } }
            finally { if (operation != null) { if (cancellation == operation) cancellation = null; operation.Dispose(); } if (!closing && !IsDisposed) { prgSearchProgress.Style = ProgressBarStyle.Continuous; prgSearchProgress.Value = 0; UpdateState(); } }
        }
        private DesktopResourceSearch CapturePlan(ResourceSearchQuery query)
        {
            int scope = cboLookIn.SelectedIndex; var snapshots = new List<DesktopSearchResource>(); bool content = (query.Fields & ResourceSearchField.Content) != 0; long bytes = 0;
            if (scope == 0 || scope == 1 || scope == 7) {
                var forms = scope == 0 ? new[] { GetCurrentDocument?.Invoke() } : GetOpenDocuments?.Invoke() ?? Enumerable.Empty<Form>();
                foreach (var form in forms.Where(f => f != null && !f.IsDisposed).Distinct()) {
                    var source = form as IDesktopSearchDocument; if (source == null) throw new InvalidOperationException(form.Text + " does not supply a searchable document.");
                    foreach (var snapshot in source.CaptureSearchResources(scope != 0,content)) { bytes += Math.Max(0,snapshot.Input.Length); if (bytes > 256L*1024*1024 || snapshots.Count >= 4096) throw new InvalidDataException("Open-document snapshots exceed 256 MiB or 4096 resources. Narrow the scope."); snapshots.Add(snapshot); }
                }
                if (scope != 7 && snapshots.Count == 0) throw new InvalidOperationException("Open or activate a resource editor before searching its document.");
            }
            if (scope == 2) {
                Form form = GetCurrentDocument?.Invoke(); Control control = form?.ActiveControl;
                while (control is ContainerControl && ((ContainerControl)control).ActiveControl != null) control = ((ContainerControl)control).ActiveControl;
                var text = control as TextBoxBase;
                if (text == null || text.SelectionLength == 0) throw new InvalidOperationException("Select text in the active editor first. Current Selection searches that text only.");
                string captured = text.SelectedText; snapshots.Add(new DesktopSearchResource { Input = new ResourceSearchInput { Name = "selection.txt",Source = "Selected text / " + form.Text,SelectedText = captured,GameIndex = session.GameIndex },Open = readOnly => { if (form.IsDisposed) throw new InvalidOperationException("The source editor has closed."); if (readOnly) DesktopSearchResource.ShowText(this,"Selected text",captured); else { form.Activate(); text.Focus(); } } });
            }
            var directories = new List<string>(); if (session.Project != null) { directories.Add(session.Project.ProjectDirectory); string manifest = session.Project.Project.ModManifestPath; if (!String.IsNullOrWhiteSpace(manifest)) directories.Add(Path.GetDirectoryName(Path.GetFullPath(Path.Combine(session.Project.ProjectDirectory,manifest)))); }
            return new DesktopResourceSearch {
                Scope = scope,GameIndex = session.GameIndex,ProjectGameIndex = session.Project == null ? -1 : session.Project.ProjectKotorVersionIndex,Settings = session.CaptureSettings(),Workspace = session.App.Context.Mods.RootDirectory,
                ProjectDirectories = directories.Distinct(StringComparer.OrdinalIgnoreCase).ToArray(),Recursive = chkIncludeSubdirectories.Checked,
                IncludeGameArchives = chkIncludeGameArchives.Checked,IncludeOverride = chkIncludeOverride.Checked,
                OpenDocuments = snapshots,SelectedResource = GetSelectedResource?.Invoke(),OpenResource = OpenResource,
                Extensions = scope == 2 || cboResourceType.SelectedIndex == 0 ? null : Regex.Matches(cboResourceType.Text,@"\*\.([A-Za-z0-9]+)").Cast<Match>().Select(m => m.Groups[1].Value).ToArray()
            };
        }
        private void Navigate(int direction)
        { int step = chkSearchBackwards.Checked ? -direction : direction,count = lvwSearchResults.Items.Count; if (count == 0) return; int index = lvwSearchResults.SelectedIndices.Count == 0 ? (step > 0 ? -1 : count) : lvwSearchResults.SelectedIndices[0]; int next = index+step; if (next < 0 || next >= count) { if (!chkWrapAround.Checked) { Status("No further matches in this direction. Enable Wrap around or run a new search."); return; } next = (next+count)%count; } SelectResult(next); }
        private void SelectResult(int index)
        { foreach (ListViewItem item in lvwSearchResults.SelectedItems.Cast<ListViewItem>().ToArray()) item.Selected = false; lvwSearchResults.Items[index].Selected = true; lvwSearchResults.Items[index].Focused = true; lvwSearchResults.Items[index].EnsureVisible(); }
        private string Coverage()
        { if (result == null) return "No search has run."; var report = result.Report; return (report.Cancelled ? "Stopped. " : report.Truncated ? "Limit reached. " : "Search complete. ") + report.ResourcesScanned + " resources examined; " + report.ContentSkipped + " content reads skipped; " + (report.Problems.Count+result.Problems.Count) + " coverage messages. Results are snapshots; rerun after edits."; }
        private void Preview()
        {
            if (result == null) { rtbMatchPreview.Text = "Select a search result to preview its matching content."; return; }
            var messages = result.Problems.Concat(result.Report.Problems).ToArray(); string details = Coverage() + (messages.Length == 0 ? "" : Environment.NewLine + String.Join(Environment.NewLine,messages.Take(30)) + (messages.Length > 30 ? Environment.NewLine + "Export results for all coverage messages." : ""));
            if (lvwSearchResults.SelectedItems.Count != 1) { rtbMatchPreview.Text = details; return; }
            var match = (ResourceContentMatch)lvwSearchResults.SelectedItems[0].Tag; string prefix = match.Input.Name + Environment.NewLine + match.Location + " / character " + match.Offset + Environment.NewLine + match.Input.Source + Environment.NewLine + Environment.NewLine;
            rtbMatchPreview.Text = prefix + match.Preview + Environment.NewLine + Environment.NewLine + details;
            rtbMatchPreview.SelectAll(); rtbMatchPreview.SelectionBackColor = rtbMatchPreview.BackColor;
            rtbMatchPreview.Select(prefix.Length+match.PreviewOffset,Math.Min(match.Length,match.Preview.Length-match.PreviewOffset)); rtbMatchPreview.SelectionBackColor = Color.LightGoldenrodYellow; rtbMatchPreview.ScrollToCaret();
        }
        private void OpenSelected(bool readOnly)
        { if (result == null || lvwSearchResults.SelectedItems.Count != 1) throw new InvalidOperationException("Select one result to open."); var match = (ResourceContentMatch)lvwSearchResults.SelectedItems[0].Tag; result.Sources[match.Input].Open(readOnly); }
        private void CopySelected(Func<ResourceContentMatch,string> select)
        { string text = String.Join(Environment.NewLine,lvwSearchResults.SelectedItems.Cast<ListViewItem>().Select(i => select((ResourceContentMatch)i.Tag))); if (text.Length > 0) Clipboard.SetText(text); }
        private void ClearResults()
        { if (IsSearching) return; result = null; completedQuery = null; lvwSearchResults.Items.Clear(); Preview(); Status("Search results cleared."); UpdateState(); }
        private void Export() { string path = RequestExportPath(); if (path != null) ExportTo(path); }
        public void ExportTo(string path)
        { if (session == null || result == null) throw new InvalidOperationException("Run a search before exporting results."); session.EnsureWritableOutput(path); string text = ResourceContentSearch.Export(result.Report,Path.GetExtension(path).TrimStart('.'),lvwSearchResults.Items.Cast<ListViewItem>().Select(i => (ResourceContentMatch)i.Tag),result.Problems); ResourceFileWriter.Write(path,new UTF8Encoding(false).GetBytes(text),true,true); Status("Exported results and coverage details to " + path); }
        private void UpdateState()
        {
            bool busy = IsSearching,selected = lvwSearchResults.SelectedItems.Count > 0,single = lvwSearchResults.SelectedItems.Count == 1,any = lvwSearchResults.Items.Count > 0;
            cboFindWhat.Enabled = cboLookIn.Enabled = grpFindOptions.Enabled = !busy; cboSearchWithin.Enabled = cboResourceType.Enabled = !busy && cboLookIn.SelectedIndex != 2;
            btnFindAll.Enabled = btnFindNext.Enabled = btnFindPrevious.Enabled = !busy; btnStopSearch.Enabled = busy;
            btnClearResults.Enabled = mnuResultClear.Enabled = !busy && result != null; btnExportResults.Enabled = mnuResultExport.Enabled = !busy && result != null;
            btnOpenResult.Enabled = mnuResultOpen.Enabled = mnuResultOpenReadOnly.Enabled = !busy && single;
            mnuResultCopyMatch.Enabled = mnuResultCopyReference.Enabled = mnuResultCopySource.Enabled = mnuResultRemove.Enabled = !busy && selected; mnuResultSelectAll.Enabled = !busy && any;
            lblMatchCount.Text = "Matches: " + lvwSearchResults.Items.Count;
        }
    }
}
