// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Odyssey.Classes.Systems.Editor.Creatures;
using Odyssey.Classes.Systems.Editor.Dialogue;
using Odyssey.Classes.Systems.FileFormats;
using OdysseyDesktop.Services;

namespace OdysseyDesktop.Forms.EditorMenu
{
    public partial class OdysseyCreatureEditorForm
    {
        private sealed class Binding { internal Control Control; internal string Name, Default, Baseline; internal GFFField Type; }
        private sealed class Choice { internal int Id; internal string Name; public override string ToString() => Id + " — " + Name; }
        private readonly List<Binding> fields = new List<Binding>();
        private readonly HashSet<Control> pending = new HashSet<Control>();
        private readonly Dictionary<Control, string> localizedBaselines = new Dictionary<Control, string>();
        private readonly Dictionary<ComboBox, string[]> tables = new Dictionary<ComboBox, string[]>();
        private bool committing;
        private void InitializeFields()
        {
            grpAttributeSummary.Text = "Attribute fields";
            Bind(txtTag, "Tag", GFFField.GFF_CExoString); Bind(txtResRef, "TemplateResRef", GFFField.GFF_CResRef); Bind(txtConversation, "Conversation", GFFField.GFF_CResRef); Bind(rtbComments, "Comment", GFFField.GFF_CExoString);
            Bind(nudChallengeRating, "ChallengeRating", GFFField.GFF_float); nudChallengeRating.Maximum = 1000000; nudChallengeRating.DecimalPlaces = 3;
            Bind(nudAlignment, "GoodEvil", GFFField.GFF_byte, "50"); nudAlignment.Maximum = 100;
            foreach (var pair in new[] { Tuple.Create(chkPlot,"Plot"), Tuple.Create(chkImmortal,"Min1HP"), Tuple.Create(chkDisarmable,"Disarmable"), Tuple.Create(chkNoPermanentDeath,"NoPermDeath"), Tuple.Create(chkInterruptable,"Interruptable"), Tuple.Create(chkIsPC,"IsPC"), Tuple.Create(chkNotReorienting,"NotReorienting") }) Bind(pair.Item1, pair.Item2, GFFField.GFF_byte);
            chkImmortal.Text = "Minimum 1 HP"; ttpEditor.SetToolTip(chkImmortal, "Min1HP prevents hit points falling below one. Plot and NoPermDeath are separate flags.");
            var abilities = new[] { nudStrength, nudDexterity, nudConstitution, nudIntelligence, nudWisdom, nudCharisma }; var names = new[] { "Str", "Dex", "Con", "Int", "Wis", "Cha" };
            for (int i = 0; i < abilities.Length; i++) { Bind(abilities[i], names[i], GFFField.GFF_byte, "10"); abilities[i].Maximum = 255; abilities[i].Minimum = 0; }
            foreach (var pair in new[] { Tuple.Create(nudBaseHitPoints,"HitPoints"), Tuple.Create(nudCurrentHitPoints,"CurrentHitPoints"), Tuple.Create(nudMaximumHitPoints,"MaxHitPoints"), Tuple.Create(nudCurrentForcePoints,"CurrentForce"), Tuple.Create(nudMaximumForcePoints,"ForcePoints"), Tuple.Create(nudFortitude,"fortbonus"), Tuple.Create(nudReflex,"refbonus"), Tuple.Create(nudWill,"willbonus") }) { Bind(pair.Item1, pair.Item2, GFFField.GFF_short); pair.Item1.Minimum = Int16.MinValue; pair.Item1.Maximum = Int16.MaxValue; }
            BindChoice(cboFaction,"FactionID",GFFField.GFF_word,"repute","label",false); BindChoice(cboAppearance,"Appearance_Type",GFFField.GFF_word,"appearance","label",false); BindChoice(cboPortrait,"PortraitId",GFFField.GFF_word,"portraits","baseresref",false); BindChoice(cboGender,"Gender",GFFField.GFF_byte,"gender","name",true); BindChoice(cboRace,"Race",GFFField.GFF_byte,"racialtypes","name",true); BindChoice(cboSoundset,"SoundSetFile",GFFField.GFF_word,"soundset","label",false); BindChoice(cboBodyBag,"BodyBag",GFFField.GFF_byte,"bodybag","label",false); BindChoice(cboWalkRate,"WalkRate",GFFField.GFF_int,"creaturespeed","label",false); BindChoice(cboPhenotype,"Phenotype",GFFField.GFF_int,"phenotype","label",false);
            foreach (Control control in new Control[] { txtFirstName, txtLastName, rtbDescription }) { control.TextChanged += MarkPending; control.Leave += delegate { if (!rendering && pending.Contains(control)) Run(() => { CommitPending(); RefreshDocument(); }); }; ttpEditor.SetToolTip(control, "Typing changes the first inline translation and switches its StringRef to -1. Right-click for all translations and the TLK reference."); var menu = new ContextMenuStrip(components); string field = control == txtFirstName ? "FirstName" : control == txtLastName ? "LastName" : "Description"; menu.Items.Add("Edit translations and StringRef…", null, delegate { Run(() => EditLocalized(field)); }); control.ContextMenuStrip = menu; }
            btnFirstName.Click += delegate { Run(() => EditLocalized("FirstName")); }; btnLastName.Click += delegate { Run(() => EditLocalized("LastName")); };
            btnConversation.Click += delegate { Run(() => AssignReference("Conversation", "dlg")); };
            var conversationMenu = new ContextMenuStrip(components); conversationMenu.Items.Add("Open assigned dialogue…", null, delegate { Run(() => OpenRelated(txtConversation.Text + ".dlg")); }); txtConversation.ContextMenuStrip = conversationMenu;
            btnResetAttributes.Click += delegate { Run(() => { if (ConfirmAction("Reset all six base abilities to 10?")) Edit("Reset abilities", model => { foreach (string name in names) CreatureEditing.Set(model, 0, name, GFFField.GFF_byte, "10"); }); }); };
        }
        private void Bind(Control control, string name, GFFField type, string fallback = "0")
        { fields.Add(new Binding { Control = control, Name = name, Type = type, Default = type == GFFField.GFF_CExoString || type == GFFField.GFF_CResRef ? "" : fallback }); if (control is NumericUpDown) ((NumericUpDown)control).ValueChanged += MarkPending; else if (control is CheckBox) ((CheckBox)control).CheckedChanged += MarkPending; else control.TextChanged += MarkPending; control.Leave += delegate { if (!rendering && pending.Contains(control)) Run(() => { CommitPending(); RefreshDocument(); }); }; }
        private void BindChoice(ComboBox control, string field, GFFField type, string table, string column, bool localized)
        { Bind(control, field, type); tables.Add(control, new[] { table, column, localized ? "1" : "0" }); control.DropDownStyle = ComboBoxStyle.DropDown; control.AutoCompleteMode = AutoCompleteMode.SuggestAppend; control.AutoCompleteSource = AutoCompleteSource.ListItems; control.SelectionChangeCommitted += delegate { if (!rendering) { MarkPending(control, EventArgs.Empty); Run(() => { CommitPending(); RefreshDocument(); }); } }; }
        private void MarkPending(object sender, EventArgs e) { if (!rendering && Writable) { pending.Add((Control)sender); UpdateState(); } }
        private static string ControlValue(Control control)
        { if (control is NumericUpDown) return ((NumericUpDown)control).Value.ToString(CultureInfo.InvariantCulture); if (control is CheckBox) return ((CheckBox)control).Checked ? "1" : "0"; var combo = control as ComboBox; if (combo != null) { if (combo.SelectedItem is Choice && combo.Text == combo.SelectedItem.ToString()) return ((Choice)combo.SelectedItem).Id.ToString(CultureInfo.InvariantCulture); int id; if (!Int32.TryParse(combo.Text.Split('—')[0].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out id)) throw new FormatException("Choose a table entry or enter a numeric ID."); return id.ToString(CultureInfo.InvariantCulture); } return control.Text; }
        private GFFExoLocString Localized(string name) { var field = DialogueGraph.Field(Document.Model, 0, name); return field == null ? new GFFExoLocString("", 0) : (GFFExoLocString)field.value; }
        private void LoadFields()
        {
            pending.Clear();
            fields.Single(f => f.Control == cboWalkRate).Name = DialogueGraph.Field(Document.Model,0,"WalkRate") == null && DialogueGraph.Field(Document.Model,0,"MovementRate") != null ? "MovementRate" : "WalkRate";
            foreach (var binding in fields) { string text = DialogueGraph.Get(Document.Model, 0, binding.Name, binding.Default); if (binding.Control is NumericUpDown) { var number = (NumericUpDown)binding.Control; decimal value; if (!Decimal.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value)) value = 0; number.Value = Math.Max(number.Minimum, Math.Min(number.Maximum, value)); }
                else if (binding.Control is CheckBox) ((CheckBox)binding.Control).Checked = text != "0";
                else if (binding.Control is ComboBox) { var combo = (ComboBox)binding.Control; int id; if (!Int32.TryParse(text, out id)) id = 0; var choice = combo.Items.Cast<Choice>().FirstOrDefault(c => c.Id == id); if (choice == null) { choice = new Choice { Id = id, Name = id == 65535 && binding.Name == "SoundSetFile" ? "No sound set" : "Unresolved ID" }; combo.Items.Add(choice); } combo.SelectedItem = choice; }
                else binding.Control.Text = text; binding.Baseline = ControlValue(binding.Control); }
            foreach (var pair in new[] { Tuple.Create((Control)txtFirstName,"FirstName"), Tuple.Create((Control)txtLastName,"LastName"), Tuple.Create((Control)rtbDescription,"Description") }) { pair.Item1.Text = references.Localized(Localized(pair.Item2)); localizedBaselines[pair.Item1] = pair.Item1.Text; }
            prgAdvanced.SelectedObject = PropertyView(0);
            prgAttributeSummary.SelectedObject = Specs(0, new[] { "Str", "Dex", "Con", "Int", "Wis", "Cha" }, GFFField.GFF_byte);
            prgCombatProperties.SelectedObject = Specs(0, new[] { "NaturalAC", "PerceptionRange" }, GFFField.GFF_byte);
            var appearanceFields = new[] { new GffPropertySpec("BodyVariation",GFFField.GFF_byte,"0"),new GffPropertySpec("TextureVar",GFFField.GFF_byte,"0"),new GffPropertySpec("SubraceIndex",GFFField.GFF_byte,"0"),new GffPropertySpec("Subrace",GFFField.GFF_CExoString,""),new GffPropertySpec("BlindSpot",GFFField.GFF_float,"0"),new GffPropertySpec("MultiplierSet",GFFField.GFF_byte,"0"),new GffPropertySpec("Hologram",GFFField.GFF_byte,"0"),new GffPropertySpec("IgnoreCrePath",GFFField.GFF_byte,"0") };
            prgAppearanceProperties.SelectedObject = new GffPropertyView(() => Document.Model,0,appearanceFields.Where(f => Game == 1 || new[] { "BodyVariation","TextureVar","SubraceIndex","Subrace" }.Contains(f.Name) || DialogueGraphFieldExists(f.Name)),PropertySetter(0));
            var labels = new[] { lblStrengthModifier, lblDexterityModifier, lblConstitutionModifier, lblIntelligenceModifier, lblWisdomModifier, lblCharismaModifier }; var names = new[] { "Str", "Dex", "Con", "Int", "Wis", "Cha" }; for (int i = 0; i < labels.Length; i++) labels[i].Text = Modifier(CreatureEditing.Number(Document.Model,0,names[i])).ToString("+0;-0;0");
        }
        private static int Modifier(int score) => (int)Math.Floor((score - 10) / 2.0);
        private Action<string,GFFField,string> PropertySetter(int structure) => !Writable ? null : (Action<string,GFFField,string>)((name,type,value) => Edit("Set " + name, model => { if (name == "Class" && CreatureEditing.Entries(model,0,"ClassList").Any(s => s != structure && CreatureEditing.Number(model,s,"Class") == Int32.Parse(value))) throw new InvalidOperationException("That class is already assigned."); if (name == "ClassLevel" && Int32.Parse(value) < 1) throw new ArgumentOutOfRangeException("value", "Class level must be at least one."); CreatureEditing.Set(model,structure,name,type,value); }));
        private GffPropertyView PropertyView(int structure) => GffPropertyView.Scalars(() => Document.Model, structure, PropertySetter(structure));
        private GffPropertyView Specs(int structure, string[] names, GFFField type) => new GffPropertyView(() => Document.Model, structure, names.Select(n => new GffPropertySpec(n,type,"0")), PropertySetter(structure));
        private void CommitPending()
        {
            if (Document == null || committing) return; committing = true;
            try {
            dgvSkills.EndEdit(); dgvScripts.EndEdit(); if (pending.Count == 0) return; RequireWritable();
            var changes = fields.Where(f => pending.Contains(f.Control) && ControlValue(f.Control) != f.Baseline).Select(f => Tuple.Create(f, ControlValue(f.Control))).ToArray();
            var localized = localizedBaselines.Where(p => pending.Contains(p.Key) && p.Key.Text != p.Value).ToArray();
            var skills = new Dictionary<int,int>(); if (pending.Contains(dgvSkills)) for (int i = 0; i < dgvSkills.Rows.Count; i++) { int rank = Int32.Parse(Convert.ToString(dgvSkills.Rows[i].Cells[colSkillRank.Index].Value),CultureInfo.InvariantCulture); if (rank < 0 || rank > 255) throw new ArgumentOutOfRangeException("rank","Skill ranks must be from 0 to 255."); var current = CreatureEditing.Entries(Document.Model,0,"SkillList"); if ((i < current.Length ? CreatureEditing.Number(Document.Model,current[i],"Rank") : 0) != rank) skills.Add(i,rank); }
            var scripts = new Dictionary<string,string>(); if (pending.Contains(dgvScripts)) foreach (DataGridViewRow row in dgvScripts.Rows) { string name = row.Tag as string, value = Convert.ToString(row.Cells[colScriptResRef.Index].Value); if (name != null && value != DialogueGraph.Get(Document.Model,0,name,"")) { clsDialogTlkEditor.ValidateSoundResRef(value); scripts.Add(name,value); } }
            if (changes.Length > 0 || localized.Length > 0 || skills.Count > 0 || scripts.Count > 0) { Document.Apply(model => { foreach (var pair in changes) CreatureEditing.Set(model,0,pair.Item1.Name,pair.Item1.Type,pair.Item2); foreach (var pair in skills) CreatureEditing.SetSkill(model,pair.Key,pair.Value); foreach (var pair in scripts) CreatureEditing.Set(model,0,pair.Key,GFFField.GFF_CResRef,pair.Value); foreach (var pair in localized) { string name = pair.Key == txtFirstName ? "FirstName" : pair.Key == txtLastName ? "LastName" : "Description"; var value = Localized(name); var entries = (value.subStringArr ?? new object[0]).Cast<GFFExoLocSubString>().ToArray(); int id = entries.Any(e => e.StringID == 0) ? 0 : entries.Length == 0 ? 0 : entries[0].StringID; CreatureEditing.SetInlineText(model,name,id,pair.Key.Text); } }); lvwHistory.Items.Add(new ListViewItem(new[] { DateTime.Now.ToString("HH:mm:ss"), String.Join(", ", changes.Select(c => c.Item1.Name).Concat(localized.Select(c => c.Key.Name)).Concat(skills.Count > 0 ? new[] { "Skill ranks" } : new string[0]).Concat(scripts.Keys)), "Previous values in Undo", "Committed" })); }
            pending.Clear(); foreach (var field in fields) field.Baseline = ControlValue(field.Control); foreach (var control in localizedBaselines.Keys.ToArray()) localizedBaselines[control] = control.Text;
            } finally { committing = false; }
        }
        private void EditLocalized(string name) { RequireWritable(); CommitPending(); var clone = new clsGFF(Document.GetBytes(),Game,false); var field = DialogueGraph.Field(clone,0,name); var value = RequestLocalizations(field == null ? new GFFExoLocString("",0) : (GFFExoLocString)field.value); if (value != null) Edit("Edit " + name + " translations", model => model.SetOrAddStructureField(model.RootStructure,name,GFFField.GFF_CExoLocString,value)); }
    }
}
