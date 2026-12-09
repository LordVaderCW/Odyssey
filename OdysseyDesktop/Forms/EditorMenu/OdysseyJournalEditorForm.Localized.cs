// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Odyssey.Classes.Systems.Editor.Journal;
using Odyssey.Classes.Systems.FileFormats;

namespace OdysseyDesktop.Forms.EditorMenu
{
    public partial class OdysseyJournalEditorForm
    {
        private int localizedTarget,localizedStringId = -1;
        private bool localizedDirty,loadingLocalized;
        private int LocalizedAddress => localizedTarget == 0 ? QuestAddress : EntryAddress;
        private string LocalizedField => localizedTarget == 0 ? "Name" : "Text";
        private void InitializeLocalizedStrings()
        {
            cmbLocalisedStringTarget.Items.Clear(); cmbLocalisedStringTarget.Items.AddRange(new object[] { "Quest name","Entry text" }); cmbLocalisedStringTarget.SelectedIndex = 0; numLocalisedStringReference.Minimum = -1; numLocalisedStringReference.Maximum = Int32.MaxValue;
            cmbLocalisedStringTarget.SelectedIndexChanged += delegate { if (!rendering && !loadingLocalized) Run(() => { int next = cmbLocalisedStringTarget.SelectedIndex; try { CommitPending(); localizedTarget = next; localizedStringId = -1; bool old = rendering; rendering = true; try { LoadLocalizedStrings(); } finally { rendering = old; } } catch { loadingLocalized = true; cmbLocalisedStringTarget.SelectedIndex = localizedTarget; loadingLocalized = false; throw; } }); };
            numLocalisedStringReference.ValueChanged += delegate(object sender,EventArgs e) { if (!loadingLocalized) MarkPending(sender,e); }; rtbLocalisedString.TextChanged += delegate { if (!rendering && !loadingLocalized && Writable && localizedStringId >= 0) { localizedDirty = true; UpdateState(); } };
            lvwLocalisedStrings.MultiSelect = false; lvwLocalisedStrings.HideSelection = false; lvwLocalisedStrings.SelectedIndexChanged += delegate { if (rendering || loadingLocalized || lvwLocalisedStrings.SelectedItems.Count != 1) return; int next = (int)lvwLocalisedStrings.SelectedItems[0].Tag; if (next == localizedStringId) return; Run(() => { try { CommitPending(); localizedStringId = next; LoadLocalizedDraft(); } catch { loadingLocalized = true; foreach (ListViewItem item in lvwLocalisedStrings.Items) item.Selected = (int)item.Tag == localizedStringId; loadingLocalized = false; throw; } }); };
            Wire(AddLocalized,tsbAddLocalisedString); Wire(() => { if (localizedStringId >= 0) rtbLocalisedString.Focus(); },tsbEditLocalisedString); Wire(RemoveLocalized,tsbRemoveLocalisedString); Wire(() => { CommitPending(); if (LocalizedAddress < 0) return; var value = JournalEditing.Localized(Document.Model,LocalizedAddress,LocalizedField); if (value.StringRef < 0) throw new InvalidOperationException("This field uses inline translations, not a TLK reference."); rtbOutput.AppendText("StringRef " + value.StringRef + ": " + ResolveLocalized(value,localizedStringId < 0 ? 0 : localizedStringId) + Environment.NewLine); tabDiagnostics.SelectedTab = tpgOutput; },tsbResolveLocalisedString);
            btnApplyLocalisedString.Click += delegate { Run(() => { CommitPending(); RefreshDocument(); }); }; btnRevertLocalisedString.Click += delegate { localizedDirty = false; pending.Remove(numLocalisedStringReference); bool old = rendering; rendering = true; try { LoadLocalizedStrings(); } finally { rendering = old; } UpdateState(); };
        }
        private void LoadLocalizedStrings()
        {
            loadingLocalized = true; try { cmbLocalisedStringTarget.SelectedIndex = localizedTarget; lvwLocalisedStrings.Items.Clear(); if (LocalizedAddress < 0) { localizedStringId = -1; numLocalisedStringReference.Value = -1; rtbLocalisedString.Text = ""; localizedDirty = false; return; }
                var value = JournalEditing.Localized(Document.Model,LocalizedAddress,LocalizedField); numLocalisedStringReference.Value = Math.Max(-1,value.StringRef); foreach (var sub in (value.subStringArr ?? new object[0]).Cast<GFFExoLocSubString>()) { string language = cmbEntryLanguage.Items.Cast<Choice>().Where(c => c.Id == sub.StringID/2).Select(c => c.Name).FirstOrDefault() ?? "Language " + sub.StringID/2; lvwLocalisedStrings.Items.Add(new ListViewItem(new[] { language,sub.StringID%2 == 0 ? "Male" : "Female",sub.StringID.ToString(),OneLine(sub.value) }) { Tag = sub.StringID }); }
                if (!lvwLocalisedStrings.Items.Cast<ListViewItem>().Any(i => (int)i.Tag == localizedStringId)) localizedStringId = lvwLocalisedStrings.Items.Count == 0 ? -1 : (int)lvwLocalisedStrings.Items[0].Tag; foreach (ListViewItem item in lvwLocalisedStrings.Items) item.Selected = (int)item.Tag == localizedStringId; LoadLocalizedDraft();
            } finally { loadingLocalized = false; } UpdateLocalizedState();
        }
        private void LoadLocalizedDraft()
        { bool old = loadingLocalized; loadingLocalized = true; try { rtbLocalisedString.Text = LocalizedAddress < 0 || localizedStringId < 0 ? "" : (JournalEditing.Localized(Document.Model,LocalizedAddress,LocalizedField).subStringArr ?? new object[0]).Cast<GFFExoLocSubString>().Where(s => s.StringID == localizedStringId).Select(s => s.value).FirstOrDefault() ?? ""; localizedDirty = false; } finally { loadingLocalized = old; } UpdateLocalizedState(); }
        private void UpdateLocalizedState()
        { bool target = Document != null && LocalizedAddress >= 0; numLocalisedStringReference.Enabled = tsbAddLocalisedString.Enabled = Writable && target; tsbRemoveLocalisedString.Enabled = tsbEditLocalisedString.Enabled = Writable && target && localizedStringId >= 0; rtbLocalisedString.ReadOnly = !Writable || !target || localizedStringId < 0; btnApplyLocalisedString.Enabled = btnRevertLocalisedString.Enabled = Writable && target; tsbResolveLocalisedString.Enabled = target; }
        private void AddLocalized()
        {
            RequireWritable(); CommitPending(); if (LocalizedAddress < 0) throw new InvalidOperationException("Select the target quest or entry first."); string idText = RequestText("String ID = language × 2 + gender (0 English male, 1 English female)","0"); if (idText == null) return; int id = Int32.Parse(idText,CultureInfo.InvariantCulture); if (id < 0) throw new ArgumentOutOfRangeException("String ID"); if ((JournalEditing.Localized(Document.Model,LocalizedAddress,LocalizedField).subStringArr ?? new object[0]).Cast<GFFExoLocSubString>().Any(s => s.StringID == id)) throw new ArgumentException("That translation already exists. Select it and edit its text."); string text = RequestText("Translation text",""); if (text == null) return; Edit("Add translation " + id,m => JournalEditing.SetTranslation(m,LocalizedAddress,LocalizedField,id,text,true)); localizedStringId = id; RefreshDocument();
        }
        private void RemoveLocalized() { RequireWritable(); CommitPending(); if (LocalizedAddress < 0 || localizedStringId < 0) return; if (ConfirmAction("Remove only translation " + localizedStringId + "? Other translations and StringRef are retained.")) Edit("Remove translation",m => JournalEditing.RemoveTranslation(m,LocalizedAddress,LocalizedField,localizedStringId)); }
    }
}
