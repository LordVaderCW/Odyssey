// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Odyssey.Classes.Systems.Editor.Dialogue;
using Odyssey.Classes.Systems.Editor.GFF;
using Odyssey.Classes.Systems.Editor.Journal;
using OdysseyDesktop.Services;
using Odyssey.Classes.Systems.FileFormats;

namespace OdysseyDesktop.Forms.EditorMenu
{
    public partial class OdysseyJournalEditorForm
    {
        private sealed class Address { public int Quest,Entry = -1; }
        private void InitializeNavigation()
        {
            tvwQuests.BeforeSelect += delegate(object sender,TreeViewCancelEventArgs e) { if (!rendering) try { CommitPending(); } catch (Exception error) { e.Cancel = true; Report(error); } };
            tvwQuests.AfterSelect += delegate(object sender,TreeViewEventArgs e) { if (!rendering && e.Node.Tag is Address) Run(() => { var address = (Address)e.Node.Tag; questIndex = address.Quest; entryIndex = address.Entry; RefreshDocument(); }); };
            tvwQuests.NodeMouseClick += delegate(object sender,TreeNodeMouseClickEventArgs e) { if (e.Button == MouseButtons.Right) tvwQuests.SelectedNode = e.Node; };
            txtQuestFilter.TextChanged += delegate { if (!rendering) Run(() => { CommitPending(); bool old = rendering; rendering = true; try { RefreshExplorer(); } finally { rendering = old; } }); }; btnClearQuestFilter.Click += delegate { txtQuestFilter.Clear(); };
            lvwEntries.MultiSelect = false; lvwEntries.HideSelection = false; lvwEntries.SelectedIndexChanged += delegate { if (rendering || lvwEntries.SelectedItems.Count != 1) return; int target = (int)lvwEntries.SelectedItems[0].Tag; if (target != entryIndex) Run(() => { try { SelectRecord(questIndex,target); } catch { rendering = true; try { foreach (ListViewItem row in lvwEntries.Items) row.Selected = (int)row.Tag == entryIndex; } finally { rendering = false; } throw; } }); }; lvwEntries.DoubleClick += delegate { if (entryIndex >= 0) tabJournal.SelectedTab = tpgEntry; };
            lvwProgression.DoubleClick += delegate { Run(FocusProgression); }; Wire(FocusProgression,tsbFocusProgression);
            btnRefreshPreview.Click += delegate { Run(() => { CommitPending(); RefreshPreview(); }); }; cmbPreviewEntry.SelectedIndexChanged += delegate { if (!rendering) Run(RefreshPreview); }; cmbPreviewLanguage.SelectedIndexChanged += delegate { if (!rendering) Run(RefreshPreview); };
            tpgInspectorGFF.Text = "Root fields";
        }
        private string QuestTag(int q) => DialogueGraph.Get(Document.Model,JournalEditing.Quest(Document.Model,q),"Tag","");
        private string QuestName(int q) => ResolveLocalized(JournalEditing.Localized(Document.Model,JournalEditing.Quest(Document.Model,q),"Name"),0);
        private string EntryText(int q,int e,int stringId = 0) => ResolveLocalized(JournalEditing.Localized(Document.Model,JournalEditing.Entry(Document.Model,q,e),"Text"),stringId);
        private void RefreshExplorer()
        {
            string filter = txtQuestFilter.Text; var expanded = tvwQuests.Nodes.Cast<TreeNode>().Where(n => n.IsExpanded).Select(n => ((Address)n.Tag).Quest).ToArray(); tvwQuests.BeginUpdate(); try { tvwQuests.Nodes.Clear(); for (int q = 0; q < JournalEditing.Quests(Document.Model).Length; q++) { var quest = new TreeNode(QuestTag(q) + " — " + QuestName(q)) { Tag = new Address { Quest = q } }; bool matches = quest.Text.IndexOf(filter,StringComparison.OrdinalIgnoreCase) >= 0; int count = JournalEditing.Entries(Document.Model,q).Length; for (int e = 0; e < count; e++) { string text = JournalEditing.EntryId(Document.Model,q,e) + " — " + OneLine(EntryText(q,e)); if (matches || text.IndexOf(filter,StringComparison.OrdinalIgnoreCase) >= 0) quest.Nodes.Add(new TreeNode(text) { Tag = new Address { Quest = q,Entry = e } }); } if (matches || quest.Nodes.Count > 0) { tvwQuests.Nodes.Add(quest); if (expanded.Contains(q) || filter.Length > 0) quest.Expand(); if (q == questIndex) { if (entryIndex < 0) tvwQuests.SelectedNode = quest; else { var selected = quest.Nodes.Cast<TreeNode>().FirstOrDefault(n => ((Address)n.Tag).Entry == entryIndex); if (selected != null) tvwQuests.SelectedNode = selected; } } } } } finally { tvwQuests.EndUpdate(); }
        }
        private static string OneLine(string text) { string value = (text ?? "").Replace('\r',' ').Replace('\n',' '); return value.Length > 160 ? value.Substring(0,160) + "…" : value; }
        public void SelectRecord(int quest,int entry = -1)
        { CommitPending(); JournalEditing.Quest(Document.Model,quest); if (entry >= 0) JournalEditing.Entry(Document.Model,quest,entry); questIndex = quest; entryIndex = entry; RefreshDocument(); }
        private void RefreshEntries()
        {
            lvwEntries.Items.Clear(); cmbPreviewEntry.Items.Clear(); if (questIndex < 0) return; int[] entries = JournalEditing.Entries(Document.Model,questIndex);
            for (int i = 0; i < entries.Length; i++) { var row = new ListViewItem(new[] { i.ToString(),JournalEditing.EntryId(Document.Model,questIndex,i).ToString(),OneLine(EntryText(questIndex,i)),JournalEditing.Localized(Document.Model,entries[i],"Text").StringRef.ToString(),DialogueGraph.Get(Document.Model,entries[i],"XP_Percentage","0"),DialogueGraph.Get(Document.Model,entries[i],"End","0") }) { Tag = i }; lvwEntries.Items.Add(row); row.Selected = i == entryIndex; cmbPreviewEntry.Items.Add(new Choice { Id = i,Name = "Entry ID " + JournalEditing.EntryId(Document.Model,questIndex,i) }); }
            cmbPreviewEntry.SelectedIndex = entries.Length == 0 ? -1 : Math.Max(0,entryIndex);
        }
        private void AddQuest() { RequireWritable(); CommitPending(); string tag = RequestText("Unique quest tag (used by scripts/dialogues)","new_quest"); if (tag == null) return; int index = -1; Edit("Add quest",m => index = JournalEditing.AddQuest(m,tag,tag)); SelectRecord(index); }
        private uint? RequestEntryId(string title) { string text = RequestText(title,JournalEditing.NextEntryId(Document.Model,questIndex).ToString(CultureInfo.InvariantCulture)); return text == null ? (uint?)null : UInt32.Parse(text,CultureInfo.InvariantCulture); }
        private void AddEntry() { if (questIndex < 0) throw new InvalidOperationException("Select or create a quest first."); CommitPending(); uint? id = RequestEntryId("New entry ID (does not renumber other states)"); if (!id.HasValue) return; int index = -1; Edit("Add entry",m => index = JournalEditing.AddEntry(m,questIndex,id.Value,"")); SelectRecord(questIndex,index); tabJournal.SelectedTab = tpgEntry; }
        private void DuplicateQuest() { if (questIndex < 0) return; CommitPending(); string tag = RequestText("Unique tag for copied quest",QuestTag(questIndex) + "_copy"); if (tag == null) return; int index = -1; Edit("Duplicate quest",m => index = JournalEditing.DuplicateQuest(m,questIndex,tag)); SelectRecord(index); }
        private void DuplicateEntry() { if (entryIndex < 0) return; CommitPending(); uint? id = RequestEntryId("Unique ID for copied entry"); if (!id.HasValue) return; int index = -1; Edit("Duplicate entry",m => index = JournalEditing.DuplicateEntry(m,questIndex,entryIndex,id.Value)); SelectRecord(questIndex,index); }
        private void DuplicateSelected() { if (entryIndex >= 0) DuplicateEntry(); else DuplicateQuest(); }
        private void RemoveQuest() { if (questIndex >= 0 && ConfirmAction("Remove this quest definition and its entries? External references are not rewritten. Undo restores it.")) { int q = questIndex; Edit("Remove quest",m => JournalEditing.RemoveQuest(m,q)); entryIndex = -1; RefreshDocument(); } }
        private void RemoveEntry() { if (entryIndex >= 0 && ConfirmAction("Remove this entry definition? External references are not rewritten. Undo restores it.")) Edit("Remove entry",m => JournalEditing.RemoveEntry(m,questIndex,entryIndex)); }
        private void RemoveSelected() { if (entryIndex >= 0) RemoveEntry(); else RemoveQuest(); }
        private void MoveQuest(int delta) { int next = questIndex+delta; if (questIndex < 0 || next < 0 || next >= JournalEditing.Quests(Document.Model).Length) return; Edit("Move quest",m => JournalEditing.MoveQuest(m,questIndex,next)); SelectRecord(next); }
        private void MoveEntry(int delta) { int next = entryIndex+delta; if (entryIndex < 0 || next < 0 || next >= JournalEditing.Entries(Document.Model,questIndex).Length) return; Edit("Move entry",m => JournalEditing.MoveEntry(m,questIndex,entryIndex,next)); SelectRecord(questIndex,next); }
        private void SortEntries() { if (questIndex < 0) return; CommitPending(); int address = EntryAddress; Edit("Sort memberships by ID",m => JournalEditing.SortEntries(m,questIndex)); if (address >= 0) SelectRecord(questIndex,Array.IndexOf(JournalEditing.Entries(Document.Model,questIndex),address)); }
        private void RenameQuest() { if (questIndex < 0) return; CommitPending(); string tag = RequestText("Quest tag (external references must be updated separately)",QuestTag(questIndex)); if (tag != null) Edit("Rename quest tag",m => JournalEditing.SetQuestTag(m,questIndex,tag)); }
        private void PasteClipboard()
        {
            RequireWritable(); CommitPending(); if (!Clipboard.ContainsText()) return; string xml = Clipboard.GetText(); if (xml.Length > 16*1024*1024) throw new InvalidOperationException("Journal clipboard exceeds 16 MiB."); var copy = GffInterchange.FromXml(xml,Game); string kind = DialogueGraph.Get(copy,0,"ClipboardKind",""); int index = -1;
            if (kind == "JournalQuest/1") { string tag = RequestText("Unique tag for pasted quest","pasted_quest"); if (tag == null) return; Edit("Paste quest",m => index = JournalEditing.PasteQuest(m,xml,tag)); SelectRecord(index); }
            else if (kind == "JournalEntry/1") { if (questIndex < 0) throw new InvalidOperationException("Select a destination quest first."); uint? id = RequestEntryId("Unique ID for pasted entry"); if (!id.HasValue) return; Edit("Paste entry",m => index = JournalEditing.PasteEntry(m,questIndex,xml,id.Value)); SelectRecord(questIndex,index); }
            else throw new InvalidOperationException("Clipboard does not contain an SDK journal quest or entry.");
        }
        private void RefreshInspectors()
        {
            prgQuest.SelectedObject = QuestAddress < 0 ? null : PropertyView(QuestAddress); prgEntry.SelectedObject = EntryAddress < 0 ? null : PropertyView(EntryAddress); prgGFF.SelectedObject = PropertyView(0); prgResource.SelectedObject = new ReadOnlyValues(new System.Collections.Generic.Dictionary<string,string> { { "Resource",Document.ResourceName },{ "Source",Document.SourcePath ?? "Buffer" },{ "Game",Game.ToString() },{ "Read-only",Document.IsReadOnly.ToString() },{ "Structures",Document.Model.StructureCount.ToString() } });
        }
        private GffPropertyView PropertyView(int s) => GffPropertyView.Scalars(() => Document.Model,s,!Writable ? null : (Action<string,GFFField,string>)((name,type,value) => Edit("Set " + name,m => { if (s == QuestAddress && name == "Tag") JournalEditing.SetQuestTag(m,questIndex,value); else if (s == EntryAddress && name == "ID") JournalEditing.SetEntryId(m,questIndex,entryIndex,UInt32.Parse(value,CultureInfo.InvariantCulture)); else DialogueGraph.Set(m,s,name,type,value); })));
        private void PreviewSelected() { CommitPending(); tabJournal.SelectedTab = tpgPreview; RefreshPreview(); }
        private void RefreshPreview()
        {
            lblPreviewQuestName.Text = questIndex < 0 ? "No quest selected" : QuestName(questIndex); int e = cmbPreviewEntry.SelectedItem is Choice ? (int)((Choice)cmbPreviewEntry.SelectedItem).Id : -1;
            if (questIndex < 0 || e < 0) { lblPreviewQuestState.Text = "Select an entry definition"; rtbJournalPreview.Text = ""; return; } int stringId = cmbPreviewLanguage.SelectedItem is Choice ? (int)((Choice)cmbPreviewLanguage.SelectedItem).Id : 0; rtbJournalPreview.Text = EntryText(questIndex,e,stringId); int s = JournalEditing.Entry(Document.Model,questIndex,e); lblPreviewQuestState.Text = "Entry " + JournalEditing.EntryId(Document.Model,questIndex,e) + (DialogueGraph.Get(Document.Model,s,"End","0") == "0" ? " — active definition" : " — completion definition") + " (text preview; no scripts run)";
        }
        private void FocusProgression() { if (lvwProgression.SelectedItems.Count != 1) return; SelectRecord(questIndex,(int)lvwProgression.SelectedItems[0].Tag); tabJournal.SelectedTab = tpgEntry; }
    }
}
