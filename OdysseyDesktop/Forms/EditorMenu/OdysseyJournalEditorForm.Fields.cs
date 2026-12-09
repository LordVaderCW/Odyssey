// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Odyssey.Classes.Systems.Editor.Dialogue;
using Odyssey.Classes.Systems.Editor.Journal;
using Odyssey.Classes.Systems.FileFormats;

namespace OdysseyDesktop.Forms.EditorMenu
{
    public partial class OdysseyJournalEditorForm
    {
        private sealed class Choice { public long Id; public string Name; public override string ToString() => Id + " — " + Name; }
        private sealed class Binding { public Control Control; public string Name,Baseline,Fallback; public bool Entry; public GFFField Type; }
        private readonly List<Binding> fields = new List<Binding>();
        private readonly HashSet<Control> pending = new HashSet<Control>();
        private string questNameBaseline,entryTextBaseline;
        private bool committing;
        private int entryLanguage,entryGender;
        private int EntryStringId => checked(entryLanguage*2+entryGender);
        private void InitializeFields()
        {
            Bind(txtQuestTag,"Tag",GFFField.GFF_CExoString,false,""); Bind(numQuestNameStringRef,"Name",GFFField.GFF_CExoLocString,false,"-1"); Bind(numQuestPriority,"Priority",GFFField.GFF_dword,false,"4"); Bind(cmbQuestPlanet,"PlanetID",GFFField.GFF_int,false,"-1"); Bind(numQuestPlotIndex,"PlotIndex",GFFField.GFF_int,false,"-1");
            Bind(numEntryID,"ID",GFFField.GFF_dword,true,"0"); Bind(numEntryExperience,"XP_Percentage",GFFField.GFF_float,true,"0"); Bind(chkEntryEnd,"End",GFFField.GFF_word,true,"0"); Bind(numEntryStringRef,"Text",GFFField.GFF_CExoLocString,true,"-1");
            numQuestPriority.Maximum = numEntryID.Maximum = UInt32.MaxValue; numQuestPlotIndex.Minimum = Int32.MinValue; numQuestPlotIndex.Maximum = Int32.MaxValue; numQuestNameStringRef.Minimum = numEntryStringRef.Minimum = -1; numQuestNameStringRef.Maximum = numEntryStringRef.Maximum = Int32.MaxValue;
            numEntryExperience.Minimum = -1000000000; numEntryExperience.Maximum = 1000000000; numEntryExperience.DecimalPlaces = 6; numEntryExperience.Increment = .01M; lblEntryExperience.Text = "XP fraction:"; clmEntryExperience.Text = clmProgressionExperience.Text = "XP fraction";
            ttpMain.SetToolTip(numEntryExperience,"Stored XP_Percentage fraction: 0.05 means 5% of the plot XP base. Exact stored values are retained unless edited; use the Entry inspector for values beyond this control's range/precision.");
            cmbQuestPlanet.DropDownStyle = ComboBoxStyle.DropDown; txtQuestName.TextChanged += MarkPending; rtbEntryText.TextChanged += delegate(object sender,EventArgs e) { MarkPending(sender,e); lblEntryCharacterCount.Text = "Characters: " + rtbEntryText.TextLength; };
            btnApplyEntry.Click += delegate { Run(() => { CommitPending(); RefreshDocument(); }); }; btnRevertEntry.Click += delegate { if (EntryAddress >= 0) { foreach (var field in fields.Where(f => f.Entry)) pending.Remove(field.Control); pending.Remove(rtbEntryText); bool old = rendering; rendering = true; try { LoadEntryFields(); } finally { rendering = old; } UpdateState(); } };
            btnResolveQuestName.Click += delegate { Run(() => { CommitPending(); RefreshDocument(); }); }; btnResolveEntryString.Click += delegate { Run(() => { CommitPending(); RefreshDocument(); }); };
            btnEditQuestName.Click += delegate { Run(() => { RequireWritable(); CommitPending(); if (QuestAddress < 0) return; var copy = new clsGFF(Document.GetBytes(),Game,false); var value = RequestLocalizations(JournalEditing.Localized(copy,QuestAddress,"Name")); if (value != null) Edit("Edit quest name translations",m => m.SetOrAddStructureField(m.GetStructureAt(QuestAddress),"Name",GFFField.GFF_CExoLocString,value)); }); };
            var languages = new[] { new Choice { Id = 0,Name = "English" },new Choice { Id = 1,Name = "French" },new Choice { Id = 2,Name = "German" },new Choice { Id = 3,Name = "Italian" },new Choice { Id = 4,Name = "Spanish" },new Choice { Id = 5,Name = "Polish" },new Choice { Id = 128,Name = "Korean" },new Choice { Id = 129,Name = "Chinese (Traditional)" },new Choice { Id = 130,Name = "Chinese (Simplified)" },new Choice { Id = 131,Name = "Japanese" } };
            cmbEntryLanguage.Items.Clear(); cmbPreviewLanguage.Items.Clear(); cmbEntryLanguage.Items.AddRange(languages); foreach (var language in languages) for (int gender = 0; gender < 2; gender++) cmbPreviewLanguage.Items.Add(new Choice { Id = language.Id*2+gender,Name = language.Name + (gender == 0 ? " / male" : " / female") }); lblPreviewLanguage.Text = "Translation:"; cmbEntryLanguage.SelectedIndex = cmbPreviewLanguage.SelectedIndex = 0; cmbEntryGender.SelectedIndex = 0;
            cmbEntryLanguage.SelectedIndexChanged += delegate { if (!rendering) Run(() => ChangeEntryLanguage()); }; cmbEntryGender.SelectedIndexChanged += delegate { if (!rendering) Run(() => ChangeEntryLanguage()); };
        }
        private void Bind(Control control,string name,GFFField type,bool entry,string fallback)
        { fields.Add(new Binding { Control = control,Name = name,Type = type,Entry = entry,Fallback = fallback }); if (control is NumericUpDown) ((NumericUpDown)control).ValueChanged += MarkPending; else if (control is CheckBox) ((CheckBox)control).CheckedChanged += MarkPending; else control.TextChanged += MarkPending; }
        private void MarkPending(object sender,EventArgs e) { if (!rendering && Writable) { pending.Add((Control)sender); UpdateState(); } }
        private static long ChoiceId(ComboBox combo) { long value; if (!Int64.TryParse(combo.Text.Split('—')[0].Trim(),NumberStyles.Integer,CultureInfo.InvariantCulture,out value)) throw new FormatException("Choose a definition or enter its numeric ID."); return value; }
        private static string ControlValue(Control control) { if (control is NumericUpDown) return ((NumericUpDown)control).Value.ToString(CultureInfo.InvariantCulture); if (control is CheckBox) return ((CheckBox)control).Checked ? "1" : "0"; if (control is ComboBox) return ChoiceId((ComboBox)control).ToString(CultureInfo.InvariantCulture); return control.Text; }
        private static void SetChoice(ComboBox combo,long id) { var choice = combo.Items.Cast<Choice>().FirstOrDefault(c => c.Id == id); if (choice == null) { choice = new Choice { Id = id,Name = "Stored ID" }; combo.Items.Add(choice); } combo.SelectedItem = choice; }
        private void LoadBinding(Binding field)
        {
            int s = field.Entry ? EntryAddress : QuestAddress; string value = s < 0 ? field.Fallback : field.Type == GFFField.GFF_CExoLocString ? JournalEditing.Localized(Document.Model,s,field.Name).StringRef.ToString(CultureInfo.InvariantCulture) : DialogueGraph.Get(Document.Model,s,field.Name,field.Fallback);
            if (field.Control is NumericUpDown) { var control = (NumericUpDown)field.Control; decimal number; if (!Decimal.TryParse(value,NumberStyles.Float,CultureInfo.InvariantCulture,out number)) number = value.StartsWith("-") ? control.Minimum : control.Maximum; control.Value = Math.Max(control.Minimum,Math.Min(control.Maximum,number)); if (field.Control == numEntryExperience) ttpMain.SetToolTip(control,"Stored XP fraction: " + value + ". This control displays six decimal places; the original float remains unchanged until edited. Exact values can be edited in the Entry inspector."); }
            else if (field.Control is CheckBox) ((CheckBox)field.Control).Checked = value != "0";
            else if (field.Control is ComboBox) SetChoice((ComboBox)field.Control,Int64.Parse(value,CultureInfo.InvariantCulture)); else field.Control.Text = value; field.Baseline = ControlValue(field.Control);
        }
        private void LoadFields()
        {
            pending.Clear(); foreach (var field in fields.Where(f => !f.Entry)) LoadBinding(field); txtQuestName.Text = questNameBaseline = QuestAddress < 0 ? "" : ResolveLocalized(JournalEditing.Localized(Document.Model,QuestAddress,"Name"),0); txtQuestEntryCount.Text = questIndex < 0 ? "0" : JournalEditing.Entries(Document.Model,questIndex).Length.ToString(); LoadEntryFields();
            rtbQuestSummary.Text = questIndex < 0 ? "Select or add a quest definition." : "Quest tag: " + QuestTag(questIndex) + "\r\nPriority: " + DialogueGraph.Get(Document.Model,QuestAddress,"Priority","4") + " (0 highest, 4 lowest)\r\nPlot index: " + DialogueGraph.Get(Document.Model,QuestAddress,"PlotIndex","-1") + "\r\n" + PlotDescription() + "\r\nEntry order is stored list order. IDs identify states used by scripts/dialogues; sorting does not renumber them. Rename and delete operations do not rewrite external references.";
        }
        private void LoadEntryFields()
        { foreach (var field in fields.Where(f => f.Entry)) LoadBinding(field); if (EntryAddress >= 0) foreach (var sub in (JournalEditing.Localized(Document.Model,EntryAddress,"Text").subStringArr ?? new object[0]).Cast<GFFExoLocSubString>()) { if (!cmbEntryLanguage.Items.Cast<Choice>().Any(c => c.Id == sub.StringID/2)) cmbEntryLanguage.Items.Add(new Choice { Id = sub.StringID/2,Name = "Stored language" }); if (!cmbPreviewLanguage.Items.Cast<Choice>().Any(c => c.Id == sub.StringID)) cmbPreviewLanguage.Items.Add(new Choice { Id = sub.StringID,Name = "Stored translation " + sub.StringID }); } SetChoice(cmbEntryLanguage,entryLanguage); cmbEntryGender.SelectedIndex = entryGender; rtbEntryText.Text = entryTextBaseline = EntryAddress < 0 ? "" : ResolveLocalized(JournalEditing.Localized(Document.Model,EntryAddress,"Text"),EntryStringId); }
        private void ChangeEntryLanguage()
        {
            int language = cmbEntryLanguage.SelectedItem is Choice ? (int)((Choice)cmbEntryLanguage.SelectedItem).Id : 0,gender = Math.Max(0,cmbEntryGender.SelectedIndex); try { CommitPending(); entryLanguage = language; entryGender = gender; bool old = rendering; rendering = true; try { LoadEntryFields(); } finally { rendering = old; } } catch { bool old = rendering; rendering = true; try { SetChoice(cmbEntryLanguage,entryLanguage); cmbEntryGender.SelectedIndex = entryGender; } finally { rendering = old; } throw; }
        }
        private void CommitPending()
        {
            if (Document == null || committing || pending.Count == 0 && !localizedDirty) return; committing = true;
            try { RequireWritable(); var changes = fields.Where(f => pending.Contains(f.Control) && ControlValue(f.Control) != f.Baseline).Select(f => Tuple.Create(f,ControlValue(f.Control))).ToArray(); bool questText = pending.Contains(txtQuestName) && txtQuestName.Text != questNameBaseline,entryText = pending.Contains(rtbEntryText) && rtbEntryText.Text != entryTextBaseline;
                bool localeRef = pending.Contains(numLocalisedStringReference),localeText = localizedDirty; int localStructure = LocalizedAddress; string localField = LocalizedField; int localId = localizedStringId; string localText = rtbLocalisedString.Text; int localReference = (int)numLocalisedStringReference.Value;
                if (changes.Length > 0 || questText || entryText || localeText || localeRef) { Document.Apply(m => {
                    if (questText) JournalEditing.SetTranslation(m,QuestAddress,"Name",0,txtQuestName.Text,true); if (entryText) JournalEditing.SetTranslation(m,EntryAddress,"Text",EntryStringId,rtbEntryText.Text,true);
                    foreach (var pair in changes) { var field = pair.Item1; int s = field.Entry ? EntryAddress : QuestAddress; if (s < 0) continue; if (field.Type == GFFField.GFF_CExoLocString) JournalEditing.SetStringReference(m,s,field.Name,Int32.Parse(pair.Item2,CultureInfo.InvariantCulture)); else if (!field.Entry && field.Name == "Tag") JournalEditing.SetQuestTag(m,questIndex,pair.Item2); else if (field.Entry && field.Name == "ID") JournalEditing.SetEntryId(m,questIndex,entryIndex,UInt32.Parse(pair.Item2,CultureInfo.InvariantCulture)); else DialogueGraph.Set(m,s,field.Name,field.Type,pair.Item2); }
                    if (localeText && localStructure >= 0 && localId >= 0) JournalEditing.SetTranslation(m,localStructure,localField,localId,localText,true); if (localeRef && localStructure >= 0) JournalEditing.SetStringReference(m,localStructure,localField,localReference);
                }); lvwChangeHistory.Items.Add(new ListViewItem(new[] { DateTime.Now.ToString("HH:mm:ss"),questIndex.ToString(),entryIndex.ToString(),"Journal fields / translations","Previous state in Undo","Committed" })); }
                pending.Clear(); localizedDirty = false; foreach (var field in fields) field.Baseline = ControlValue(field.Control); questNameBaseline = txtQuestName.Text; entryTextBaseline = rtbEntryText.Text;
            } finally { committing = false; }
        }
    }
}
