// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Odyssey.Classes.Systems.Dialogue;
using Odyssey.Classes.Systems.Editor.Creatures;
using Odyssey.Classes.Systems.Editor.Dialogue;
using Odyssey.Classes.Systems.Editor.GFF;
using Odyssey.Classes.Systems.Editor.Journal;
using Odyssey.Classes.Systems.Editor.TwoDA;
using Odyssey.Classes.Systems.FileFormats;

namespace OdysseyDesktop.Forms.EditorMenu
{
    public partial class OdysseyJournalEditorForm
    {
        private CreatureReferences references;
        private clsDialogTlk talkTable;
        private readonly Dictionary<string,byte[]> resourceCache = new Dictionary<string,byte[]>(StringComparer.OrdinalIgnoreCase);
        private readonly List<ListViewItem> validation = new List<ListViewItem>();
        private JournalReferenceReport referenceReport;
        private void InitializeDiagnostics()
        {
            Wire(ValidateJournal,tsbValidate,mnuToolsValidate,cmsQuestValidate,tsbRunValidation,mnuToolsFindDuplicateTags,mnuToolsFindDuplicateEntries); Wire(() => { validation.Clear(); RefreshValidation(); },tsbClearValidation); Wire(() => ExportText(ValidationText(),sfdReport,"journal-validation.txt"),tsbExportValidation);
            foreach (ToolStripButton item in new[] { tsbShowErrors,tsbShowWarnings,tsbShowMessages }) { item.CheckOnClick = true; item.Checked = true; item.CheckedChanged += delegate { RefreshValidation(); }; }
            Wire(FindReferences,mnuToolsFindReferences,cmsQuestFindReferences,cmsEntryFindReferences,tsbInspectReferences); Wire(FindText,tsbFind,mnuEditFind); Wire(() => ExportText(JournalReport(),sfdReport,"journal-report.txt"),mnuToolsExportReport); Wire(() => ExportText(ProgressionText(),sfdReport,"journal-states.txt"),tsbExportProgression);
            lvwValidation.DoubleClick += delegate { if (lvwValidation.SelectedItems.Count == 1 && lvwValidation.SelectedItems[0].Tag is Address) Run(() => { var address = (Address)lvwValidation.SelectedItems[0].Tag; SelectRecord(address.Quest,address.Entry); }); };
            lvwFindResults.DoubleClick += delegate { if (lvwFindResults.SelectedItems.Count != 1) return; Run(() => { var result = (GffSearchResult)lvwFindResults.SelectedItems[0].Tag; var address = FindAddress(result.Structure); if (address != null) SelectRecord(address.Quest,address.Entry); else { prgGFF.SelectedObject = PropertyView(result.Structure); tabInspector.SelectedTab = tpgInspectorGFF; } }); };
            lvwReferences.DoubleClick += delegate { if (lvwReferences.SelectedItems.Count == 1) Run(() => OpenReference(lvwReferences.SelectedItems[0].Text)); };
        }
        private void LoadReferences()
        {
            references?.Dispose(); talkTable?.Dispose(); talkTable = null; resourceCache.Clear(); if (session != null && Game >= 0) { string path = session.App.GetGame(Game).DialogTlkPath; if (File.Exists(path)) try { talkTable = new clsDialogTlk(path); } catch (Exception error) { Report(error); } }
            references = new CreatureReferences(Game,Resolve,talkTable); bool old = rendering; rendering = true; try { cmbQuestPlanet.Items.Clear(); cmbQuestPlanet.Items.Add(new Choice { Id = -1,Name = "No planet" }); foreach (var choice in references.Choices("planetary","name",true)) cmbQuestPlanet.Items.Add(new Choice { Id = choice.ID,Name = choice.Name }); } finally { rendering = old; }
        }
        private byte[] Resolve(string name)
        {
            if (String.IsNullOrEmpty(name) || Path.GetFileName(name) != name || name.IndexOf(':') >= 0) return null; byte[] bytes; if (resourceCache.TryGetValue(name,out bytes)) return bytes; bytes = ResourceResolver?.Invoke(name);
            if (bytes == null && Document != null && !String.IsNullOrEmpty(Document.SourcePath)) { string path = Path.Combine(Path.GetDirectoryName(Document.SourcePath),name); if (File.Exists(path)) { if (new FileInfo(path).Length > 64L*1024*1024) throw new InvalidDataException(name + " exceeds 64 MiB."); bytes = File.ReadAllBytes(path); } }
            if (bytes == null && session != null && Game >= 0 && session.App.GetGame(Game).IsAvailable) bytes = session.App.Resources.GetGameResource(Game,Path.GetFileNameWithoutExtension(name),Path.GetExtension(name).TrimStart('.')); if (bytes != null && bytes.Length > 64L*1024*1024) throw new InvalidDataException(name + " exceeds 64 MiB."); if (resourceCache.Count < 2048 && resourceCache.Values.Sum(v => v == null ? 0L : v.Length) + (bytes == null ? 0L : bytes.Length) <= 128L*1024*1024) resourceCache[name] = bytes; return bytes;
        }
        private string ResolveLocalized(GFFExoLocString value,int stringId)
        {
            if (value.StringRef >= 0) return talkTable == null ? "[TLK " + value.StringRef + " — configure the selected game]" : value.StringRef >= talkTable.StringCount ? "[Missing TLK " + value.StringRef + "]" : references.Text(value.StringRef.ToString(CultureInfo.InvariantCulture));
            var strings = (value.subStringArr ?? new object[0]).Cast<GFFExoLocSubString>().ToArray(); var text = strings.FirstOrDefault(s => s.StringID == stringId); return text == null ? "" : text.value ?? "";
        }
        private string PlotDescription()
        { if (QuestAddress < 0) return ""; int index = CreatureEditing.Number(Document.Model,QuestAddress,"PlotIndex",-1); if (index < 0) return "No plot XP base assigned."; try { byte[] bytes = Resolve("plot.2da"); if (bytes == null) return "Supply plot.2da to inspect the XP base."; using (var table = TwoDaDocument.Load(bytes,"plot.2da",Game,true)) { if (index >= table.Editor.RowCount) return "PlotIndex exceeds the available plot.2da rows."; var row = table.Editor.Table.Rows[index]; return "Plot row " + index + ": " + Convert.ToString(row[0]) + (table.Editor.Table.Columns.Contains("xp") ? "; XP base " + Convert.ToString(row["xp"]) : ""); } } catch (Exception error) { return "Plot lookup: " + error.Message; } }
        private void InvalidateDiagnostics()
        { validation.Clear(); lvwValidation.Items.Clear(); lvwReferences.Items.Clear(); lvwFindResults.Items.Clear(); referenceReport = null; sslErrorCount.Text = "Errors: not checked"; sslWarningCount.Text = "Warnings: not checked"; }
        private Address FindAddress(int structure)
        { int[] quests = JournalEditing.Quests(Document.Model); for (int q = 0; q < quests.Length; q++) { if (quests[q] == structure) return new Address { Quest = q }; int e = Array.IndexOf(JournalEditing.Entries(Document.Model,q),structure); if (e >= 0) return new Address { Quest = q,Entry = e }; } return null; }
        private void ValidateJournal()
        {
            CommitPending(); validation.Clear(); foreach (var issue in JournalEditing.Validate(Document.Model)) validation.Add(new ListViewItem(new[] { issue.Severity,issue.Code,issue.Quest < 0 ? "" : QuestTag(issue.Quest),issue.Entry < 0 ? "" : JournalEditing.EntryId(Document.Model,issue.Quest,issue.Entry).ToString(),issue.Message }) { Tag = issue.Quest < 0 ? null : new Address { Quest = issue.Quest,Entry = issue.Entry } });
            int tlkCount = 0; foreach (int q in Enumerable.Range(0,JournalEditing.Quests(Document.Model).Length)) { var addresses = new[] { JournalEditing.Quest(Document.Model,q) }.Concat(JournalEditing.Entries(Document.Model,q)); foreach (int s in addresses) foreach (var field in Document.Model.GetStructureAt(s).fields.Where(f => f.Type == GFFField.GFF_CExoLocString)) { int id = ((GFFExoLocString)field.value).StringRef; if (id < 0) continue; tlkCount++; if (talkTable != null && id >= talkTable.StringCount) validation.Add(new ListViewItem(new[] { "Error","TLK",QuestTag(q),"","StringRef " + id + " is outside the configured dialog.tlk." }) { Tag = FindAddress(s) }); } }
            if (tlkCount > 0 && talkTable == null) validation.Add(new ListViewItem(new[] { "Warning","CONTEXT","","","Configure the selected game's dialog.tlk to check " + tlkCount + " text references." })); validation.Add(new ListViewItem(new[] { "Info","SCOPE","","","Definition checks do not establish runtime quest progression. External scripts and dialogue updates must be tested in game." })); RefreshValidation(); tabDiagnostics.SelectedTab = tpgValidation; sslStatus.Text = "Journal definition checks complete.";
        }
        private void RefreshValidation()
        { lvwValidation.Items.Clear(); foreach (var item in validation) { string severity = item.Text; if (severity == "Error" ? tsbShowErrors.Checked : severity == "Warning" ? tsbShowWarnings.Checked : tsbShowMessages.Checked) lvwValidation.Items.Add((ListViewItem)item.Clone()); } sslErrorCount.Text = "Errors: " + validation.Count(v => v.Text == "Error"); sslWarningCount.Text = "Warnings: " + validation.Count(v => v.Text == "Warning"); }
        private static string Rows(ListView list) => String.Join(Environment.NewLine,list.Items.Cast<ListViewItem>().Select(i => String.Join("\t",i.SubItems.Cast<ListViewItem.ListViewSubItem>().Select(s => s.Text))));
        private string ValidationText() => String.Join(Environment.NewLine,validation.Select(i => String.Join("\t",i.SubItems.Cast<ListViewItem.ListViewSubItem>().Select(s => s.Text))));
        private string JournalReport() { CommitPending(); return Document.ResourceName + Environment.NewLine + "Quest definitions: " + JournalEditing.Quests(Document.Model).Length + Environment.NewLine + ValidationText() + Environment.NewLine + "Reference scope: " + ReferenceScope() + Environment.NewLine + Rows(lvwReferences); }
        private string ProgressionText() { CommitPending(); RefreshProgression(); return (questIndex < 0 ? "No quest selected" : QuestTag(questIndex)) + Environment.NewLine + "Stored entry order; not an execution graph. IDs are unchanged by sorting." + Environment.NewLine + Rows(lvwProgression); }
        private void FindText()
        { CommitPending(); string text = RequestText("Find journal field names or text",""); if (String.IsNullOrEmpty(text)) return; lvwFindResults.Items.Clear(); foreach (var result in GffSearch.Find(Document.Model,text,false)) { var address = FindAddress(result.Structure); lvwFindResults.Items.Add(new ListViewItem(new[] { address == null ? "Structure " + result.Structure : QuestTag(address.Quest),address == null || address.Entry < 0 ? "" : JournalEditing.EntryId(Document.Model,address.Quest,address.Entry).ToString(),result.Label,result.Value }) { Tag = result }); } tabDiagnostics.SelectedTab = tpgFindResults; sslStatus.Text = lvwFindResults.Items.Count + " matching fields."; }
        private IEnumerable<KeyValuePair<string,byte[]>> ReferenceInputs()
        {
            int count = 0; long total = 0;
            if (ContextResources != null) { foreach (var item in ContextResources().Where(r => new[] { "dlg","nss","ncs" }.Contains(r.Extension.ToLowerInvariant()))) { if (++count > 4096) throw new InvalidDataException("Reference context exceeds 4096 resources."); byte[] bytes = item.Extension.Equals("ncs",StringComparison.OrdinalIgnoreCase) ? new byte[0] : item.GetBytes(); total += bytes.Length; if (total > 64L*1024*1024) throw new InvalidDataException("Reference input exceeds 64 MiB."); yield return new KeyValuePair<string,byte[]>(item.Name,bytes); } }
            else if (!String.IsNullOrEmpty(Document.SourcePath)) foreach (string path in Directory.EnumerateFiles(Path.GetDirectoryName(Document.SourcePath))) { string ext = Path.GetExtension(path).ToLowerInvariant(); if (ext != ".nss" && ext != ".dlg" && ext != ".ncs") continue; if (++count > 4096) throw new InvalidDataException("Reference context exceeds 4096 resources."); total += ext == ".ncs" ? 0 : new FileInfo(path).Length; if (total > 64L*1024*1024) throw new InvalidDataException("Reference input exceeds 64 MiB."); yield return new KeyValuePair<string,byte[]>(Path.GetFileName(path),ext == ".ncs" ? new byte[0] : File.ReadAllBytes(path)); }
        }
        private string ReferenceScope() => referenceReport == null ? "Not scanned" : referenceReport.ResourcesScanned + " DLG/NSS resources scanned; " + referenceReport.CompiledScriptsSkipped + " compiled scripts skipped. Only the current container or journal directory is searched; dynamic expressions and other modules are not resolved.";
        private void FindReferences()
        {
            CommitPending(); referenceReport = JournalReferences.Scan(ReferenceInputs(),Game); RefreshReferenceRows();
            rtbOutput.AppendText(ReferenceScope() + Environment.NewLine); foreach (string issue in referenceReport.Problems) rtbOutput.AppendText(issue + Environment.NewLine); sslStatus.Text = lvwReferences.Items.Count + " explicit references for this selection. " + ReferenceScope(); sslStatus.ToolTipText = sslStatus.Text; tabDiagnostics.SelectedTab = tpgReferences; RefreshProgression();
        }
        private void RefreshReferenceRows()
        {
            lvwReferences.Items.Clear(); if (referenceReport == null) return; foreach (var item in referenceReport.References.Where(r => questIndex < 0 || String.Equals(r.QuestTag,QuestTag(questIndex),StringComparison.OrdinalIgnoreCase))) lvwReferences.Items.Add(new ListViewItem(new[] { item.Resource,Path.GetExtension(item.Resource),item.QuestTag,item.EntryId.HasValue ? item.EntryId.Value.ToString() : "Unknown / whole quest",item.Operation,item.Location }) { Tag = item });

        }
        private void OpenReference(string name)
        { CommitPending(); byte[] bytes = null; if (ContextResources != null) { var resource = ContextResources().FirstOrDefault(r => r.Name.Equals(name,StringComparison.OrdinalIgnoreCase)); if (resource != null) bytes = resource.GetBytes(); } if (bytes == null) bytes = Resolve(name); if (bytes == null) throw new FileNotFoundException("Reference resource is no longer available: " + name); if (session == null) throw new InvalidOperationException("Bind a desktop SDK session first."); OpenReferenceEditor(name,bytes,Game); }
        private void RefreshProgression()
        {
            lvwProgression.Items.Clear(); if (questIndex < 0) return; int[] entries = JournalEditing.Entries(Document.Model,questIndex); for (int e = 0; e < entries.Length; e++) { uint id = JournalEditing.EntryId(Document.Model,questIndex,e); string count = referenceReport == null ? "Not scanned" : referenceReport.References.Count(r => String.Equals(r.QuestTag,QuestTag(questIndex),StringComparison.OrdinalIgnoreCase) && r.EntryId == id) + " explicit (limited scan)"; lvwProgression.Items.Add(new ListViewItem(new[] { e.ToString(),id.ToString(),DialogueGraph.Get(Document.Model,entries[e],"End","0") == "0" ? "Active definition" : "Completion definition",DialogueGraph.Get(Document.Model,entries[e],"XP_Percentage","0"),count,OneLine(EntryText(questIndex,e)) }) { Tag = e }); }
        }
    }
}
