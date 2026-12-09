// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Odyssey.Classes.Systems.Editor.Creatures;
using Odyssey.Classes.Systems.Editor.Dialogue;
using Odyssey.Classes.Systems.Editor.Items;
using Odyssey.Classes.Systems.FileFormats;
using OdysseyDesktop.Services;

namespace OdysseyDesktop.Forms.EditorMenu
{
    public partial class OdysseyItemEditorForm
    {
        private sealed class Binding { internal Control Control; internal string Name, Default, Baseline; internal GFFField Type; }
        private sealed class Choice { internal int Id; internal string Name; public override string ToString() => Id + " — " + Name; }
        private readonly List<Binding> fields = new List<Binding>();
        private readonly HashSet<Control> pending = new HashSet<Control>();
        private readonly Dictionary<Control,string> localizedBaselines = new Dictionary<Control,string>();
        private bool committing;
        private void InitializeFields()
        {
            Bind(txtTag,"Tag",GFFField.GFF_CExoString); Bind(txtResRef,"TemplateResRef",GFFField.GFF_CResRef); Bind(rtbComments,"Comment",GFFField.GFF_CExoString);
            Bind(cboBaseItem,"BaseItem",GFFField.GFF_int); cboBaseItem.DropDownStyle = ComboBoxStyle.DropDown;
            Bind(nudStackSize,"StackSize",GFFField.GFF_word,"1"); nudStackSize.Minimum = 0; nudStackSize.Maximum = UInt16.MaxValue;
            foreach (var pair in new[] { Tuple.Create(nudCost,"Cost"),Tuple.Create(nudAdditionalCost,"AddCost") }) { Bind(pair.Item1,pair.Item2,GFFField.GFF_dword); pair.Item1.Maximum = UInt32.MaxValue; }
            foreach (var pair in new[] { Tuple.Create(nudCharges,"Charges"),Tuple.Create(nudModelVariation,"ModelVariation"),Tuple.Create(nudTextureVariation,"TextureVar"),Tuple.Create(nudBodyVariation,"BodyVariation"),Tuple.Create(nudPaletteID,"PaletteID"),Tuple.Create(nudUpgradeLevel,"UpgradeLevel") }) { Bind(pair.Item1,pair.Item2,GFFField.GFF_byte); pair.Item1.Maximum = 255; pair.Item1.Minimum = 0; }
            Bind(chkPlot,"Plot",GFFField.GFF_byte); Bind(chkIdentified,"Identified",GFFField.GFF_byte); Bind(chkStolen,"Stolen",GFFField.GFF_byte);
            foreach (Control control in new Control[] { txtName,rtbIdentifiedDescription,rtbUnidentifiedDescription,txtIdentifiedStringRef,txtUnidentifiedStringRef }) { control.TextChanged += MarkPending; control.Leave += delegate { if (!rendering && pending.Contains(control)) Run(() => { CommitPending(); RefreshDocument(); }); }; }
            foreach (Control control in new Control[] { txtName,rtbIdentifiedDescription,rtbUnidentifiedDescription }) ttpEditor.SetToolTip(control,"Typing edits one inline translation and uses StringRef -1. Edit Strings preserves and exposes every language and the TLK reference.");
            btnEditName.Click += delegate { Run(() => EditLocalized("LocalizedName")); }; btnEditIdentifiedStrings.Click += delegate { Run(() => EditLocalized("DescIdentified")); }; btnEditUnidentifiedStrings.Click += delegate { Run(() => EditLocalized("Description")); };
            btnResolveIdentifiedString.Click += delegate { Run(() => { CommitPending(); RefreshDocument(); }); }; btnResolveUnidentifiedString.Click += delegate { Run(() => { CommitPending(); RefreshDocument(); }); };
            btnBrowseBaseItem.Text = "…"; ttpEditor.SetToolTip(btnBrowseBaseItem,"Open baseitems.2da in the table editor"); btnBrowseBaseItem.Click += delegate { Run(() => OpenRelated("baseitems.2da")); };
            lblEffectiveStatistics.Text = "Stored item fields (read-only)";
            Wire(() => { CommitPending(); RefreshDocument(); },tsbRefreshStatistics);
            Wire(() => OpenRelated("baseitems.2da"),tsbOpenBaseItems);
            Wire(() => { CommitPending(); Clipboard.SetText(String.Join(Environment.NewLine,references.BaseStatistics(BaseItem).Select(p => p.Key + " = " + p.Value))); },tsbCopyStatistics);
            lblUpgradeType.Text = "Show upgrade"; txtUpgradeCompatibility.ReadOnly = true; lblUpgradeCompatibility.Text = "Property groups";
            cboUpgradeType.DropDownStyle = ComboBoxStyle.DropDownList; cboUpgradeType.SelectedIndexChanged += delegate { if (!rendering) LoadUpgradeProperties(); };
            Wire(() => { CommitPending(); RefreshDocument(); },tsbRefreshUpgrades); Wire(ValidateResource,tsbValidateUpgrades);
            Wire(() => { if (lvwUpgradeProperties.SelectedItems.Count != 1) return; int index = (int)lvwUpgradeProperties.SelectedItems[0].Tag; CommitPending(); tabItem.SelectedTab = tpgProperties; SelectProperty(index); },tsbEditUpgradeProperty);
            rtbUpgradeInformation.Text = "UpgradeType belongs to each property, not to the item root. It refers to a row in upgrade.2da. These records are potential upgrade effects; this editor does not treat every upgrade as installed. UpgradeLevel is a KOTOR II item field. Inspect the game's upgrade tables for compatibility.";
        }
        private int BaseItem => Int32.Parse(DialogueGraph.Get(Document.Model,0,"BaseItem","0"),CultureInfo.InvariantCulture);
        private void Bind(Control control,string name,GFFField type,string fallback = "0")
        { fields.Add(new Binding { Control = control,Name = name,Type = type,Default = type == GFFField.GFF_CExoString || type == GFFField.GFF_CResRef ? "" : fallback }); if (control is NumericUpDown) ((NumericUpDown)control).ValueChanged += MarkPending; else if (control is CheckBox) ((CheckBox)control).CheckedChanged += MarkPending; else control.TextChanged += MarkPending; control.Leave += delegate { if (!rendering && pending.Contains(control)) Run(() => { CommitPending(); RefreshDocument(); }); }; }
        private void MarkPending(object sender,EventArgs e) { if (!rendering && Writable) { pending.Add((Control)sender); UpdateState(); } }
        private static int ChoiceId(ComboBox combo) { int id; if (!Int32.TryParse(combo.Text.Split('—')[0].Trim(),NumberStyles.Integer,CultureInfo.InvariantCulture,out id)) throw new FormatException("Choose a definition or enter its numeric ID."); return id; }
        private static string ControlValue(Control control) { if (control is NumericUpDown) return ((NumericUpDown)control).Value.ToString(CultureInfo.InvariantCulture); if (control is CheckBox) return ((CheckBox)control).Checked ? "1" : "0"; if (control is ComboBox) return ChoiceId((ComboBox)control).ToString(CultureInfo.InvariantCulture); return control.Text; }
        private static void SetChoice(ComboBox combo,int id) { var value = combo.Items.Cast<Choice>().FirstOrDefault(c => c.Id == id); if (value == null) { value = new Choice { Id = id,Name = "Unresolved ID" }; combo.Items.Add(value); } combo.SelectedItem = value; }
        private void FillChoice(ComboBox combo,string table,string column = "name",bool localized = true) { combo.Items.Clear(); if (!String.IsNullOrEmpty(table)) foreach (var value in references.Choices(table,column,localized)) combo.Items.Add(new Choice { Id = value.ID,Name = value.Name }); }
        private GFFExoLocString Localized(string name) { var field = DialogueGraph.Field(Document.Model,0,name); return field == null ? new GFFExoLocString("",0) : (GFFExoLocString)field.value; }
        private string LocalizedField(Control control) => control == txtName ? "LocalizedName" : control == rtbIdentifiedDescription ? "DescIdentified" : "Description";
        private void LoadFields()
        {
            pending.Clear();
            foreach (var binding in fields) { string value = DialogueGraph.Get(Document.Model,0,binding.Name,binding.Default); if (binding.Control is NumericUpDown) { var number = (NumericUpDown)binding.Control; decimal parsed; if (!Decimal.TryParse(value,NumberStyles.Float,CultureInfo.InvariantCulture,out parsed)) parsed = 0; number.Value = Math.Max(number.Minimum,Math.Min(number.Maximum,parsed)); } else if (binding.Control is CheckBox) ((CheckBox)binding.Control).Checked = value != "0"; else if (binding.Control is ComboBox) SetChoice((ComboBox)binding.Control,Int32.Parse(value,CultureInfo.InvariantCulture)); else binding.Control.Text = value; binding.Baseline = ControlValue(binding.Control); }
            foreach (Control control in new Control[] { txtName,rtbIdentifiedDescription,rtbUnidentifiedDescription }) { control.Text = references.Localized(Localized(LocalizedField(control))); localizedBaselines[control] = control.Text; }
            txtIdentifiedStringRef.Text = Localized("DescIdentified").StringRef.ToString(CultureInfo.InvariantCulture); txtUnidentifiedStringRef.Text = Localized("Description").StringRef.ToString(CultureInfo.InvariantCulture);
            prgAdvanced.SelectedObject = GffPropertyView.Scalars(() => Document.Model,0,!Writable ? null : (Action<string,GFFField,string>)((name,type,value) => Edit("Set " + name,m => ItemEditing.Set(m,name,type,value))));
            prgEffectiveStatistics.SelectedObject = GffPropertyView.Scalars(() => Document.Model,0,null);
            try { prgBaseStatistics.SelectedObject = new ReadOnlyValues(references.BaseStatistics(BaseItem)); } catch (Exception error) { prgBaseStatistics.SelectedObject = null; Report(error); }
            rtbBaseItemInformation.Text = references.Name("baseitems",BaseItem) + "\r\n" + references.Text(references.Cell("baseitems",BaseItem,"description")) + "\r\n\r\nBase statistics come from baseitems.2da. Combat bonuses, upgrade activation and shop prices depend on game state and are not calculated here.";
        }
        private void CommitPending()
        {
            if (Document == null || committing || pending.Count == 0 && !propertyDirty) return; committing = true;
            try {
                RequireWritable(); var changes = fields.Where(f => pending.Contains(f.Control) && ControlValue(f.Control) != f.Baseline).Select(f => Tuple.Create(f,ControlValue(f.Control))).ToArray(); var localized = localizedBaselines.Where(p => pending.Contains(p.Key) && p.Key.Text != p.Value).ToArray();
                var refs = new Dictionary<string,int>(); foreach (var control in new[] { txtIdentifiedStringRef,txtUnidentifiedStringRef }) if (pending.Contains(control)) { int value = Int32.Parse(control.Text,CultureInfo.InvariantCulture); if (value < -1) throw new ArgumentOutOfRangeException("StringRef","Use -1 for inline translations or a nonnegative TLK index."); refs[control == txtIdentifiedStringRef ? "DescIdentified" : "Description"] = value; }
                var property = propertyDirty ? ReadPropertyDraft() : null;
                if (changes.Length > 0 || localized.Length > 0 || refs.Count > 0 || property != null) { Document.Apply(model => { foreach (var pair in changes) ItemEditing.Set(model,pair.Item1.Name,pair.Item1.Type,pair.Item2); foreach (var pair in localized) { string name = LocalizedField(pair.Key); var value = Localized(name); var entries = (value.subStringArr ?? new object[0]).Cast<GFFExoLocSubString>().ToArray(); int id = entries.Any(e => e.StringID == 0) ? 0 : entries.Length == 0 ? 0 : entries[0].StringID; CreatureEditing.SetInlineText(model,name,id,pair.Key.Text); } foreach (var pair in refs) { var field = DialogueGraph.Field(model,0,pair.Key); var value = field == null ? new GFFExoLocString("",0) : (GFFExoLocString)field.value; value.StringRef = pair.Value; model.SetOrAddStructureField(model.RootStructure,pair.Key,GFFField.GFF_CExoLocString,value); } if (property != null) ItemEditing.UpdateProperty(model,propertyIndex,property); }); lvwHistory.Items.Add(new ListViewItem(new[] { DateTime.Now.ToString("HH:mm:ss"),"Item fields / property draft","Previous values in Undo","Committed" })); }
                pending.Clear(); propertyDirty = false; foreach (var field in fields) field.Baseline = ControlValue(field.Control); foreach (var control in localizedBaselines.Keys.ToArray()) localizedBaselines[control] = control.Text;
            } finally { committing = false; }
        }
        private void EditLocalized(string name) { RequireWritable(); CommitPending(); var copy = new clsGFF(Document.GetBytes(),Game,false); var field = DialogueGraph.Field(copy,0,name); var value = RequestLocalizations(field == null ? new GFFExoLocString("",0) : (GFFExoLocString)field.value); if (value != null) Edit("Edit " + name + " translations",model => model.SetOrAddStructureField(model.RootStructure,name,GFFField.GFF_CExoLocString,value)); }
    }
}
