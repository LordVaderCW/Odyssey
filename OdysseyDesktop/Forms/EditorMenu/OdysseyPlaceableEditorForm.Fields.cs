// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Odyssey.Classes.Systems.Editor.Creatures;
using Odyssey.Classes.Systems.Editor.Dialogue;
using Odyssey.Classes.Systems.Editor.Placeables;
using Odyssey.Classes.Systems.FileFormats;
using OdysseyDesktop.Services;

namespace OdysseyDesktop.Forms.EditorMenu
{
    public partial class OdysseyPlaceableEditorForm
    {
        private sealed class Binding { internal Control Control; internal string Name, Default, Baseline; internal GFFField Type; }
        private sealed class Choice { internal long Id; internal string Name; public override string ToString() => Id + " — " + Name; }
        private readonly List<Binding> fields = new List<Binding>();
        private readonly HashSet<Control> pending = new HashSet<Control>();
        private readonly Dictionary<Control,string> localizedBaselines = new Dictionary<Control,string>();
        private bool committing;
        private void InitializeFields()
        {
            Bind(txtTag,"Tag",GFFField.GFF_CExoString); Bind(txtResRef,"TemplateResRef",GFFField.GFF_CResRef); Bind(txtConversation,"Conversation",GFFField.GFF_CResRef); Bind(txtKeyName,"KeyName",GFFField.GFF_CExoString); Bind(rtbComments,"Comment",GFFField.GFF_CExoString);
            Bind(cboAppearance,"Appearance",GFFField.GFF_dword); Bind(cboFaction,"Faction",GFFField.GFF_dword); Bind(cboAnimationState,"AnimationState",GFFField.GFF_byte); Bind(cboTrapType,"TrapType",GFFField.GFF_byte);
            foreach (var combo in new[] { cboAppearance,cboFaction,cboAnimationState,cboTrapType }) combo.DropDownStyle = ComboBoxStyle.DropDown;
            foreach (var pair in new[] { Tuple.Create(nudPaletteID,"PaletteID"),Tuple.Create(nudOpenLockDC,"OpenLockDC"),Tuple.Create(nudCloseLockDC,"CloseLockDC"),Tuple.Create(nudTrapDetectDC,"TrapDetectDC"),Tuple.Create(nudTrapDisarmDC,"DisarmDC"),Tuple.Create(nudHardness,"Hardness"),Tuple.Create(nudFortitude,"Fort"),Tuple.Create(nudReflex,"Ref"),Tuple.Create(nudWill,"Will") }) { Bind(pair.Item1,pair.Item2,GFFField.GFF_byte); pair.Item1.Minimum = 0; pair.Item1.Maximum = 255; }
            foreach (var pair in new[] { Tuple.Create(nudHitPoints,"HP"),Tuple.Create(nudCurrentHitPoints,"CurrentHP") }) { Bind(pair.Item1,pair.Item2,GFFField.GFF_short); pair.Item1.Minimum = Int16.MinValue; pair.Item1.Maximum = Int16.MaxValue; }
            foreach (var pair in new[] { Tuple.Create(chkStatic,"Static"),Tuple.Create(chkUseable,"Useable"),Tuple.Create(chkPlot,"Plot"),Tuple.Create(chkHasInventory,"HasInventory"),Tuple.Create(chkPartyInteract,"PartyInteract"),Tuple.Create(chkInterruptable,"Interruptable"),Tuple.Create(chkLockable,"Lockable"),Tuple.Create(chkLocked,"Locked"),Tuple.Create(chkKeyRequired,"KeyRequired"),Tuple.Create(chkAutoRemoveKey,"AutoRemoveKey"),Tuple.Create(chkTrapFlag,"TrapFlag"),Tuple.Create(chkTrapDetectable,"TrapDetectable"),Tuple.Create(chkTrapDisarmable,"TrapDisarmable"),Tuple.Create(chkTrapOneShot,"TrapOneShot") }) Bind(pair.Item1,pair.Item2,GFFField.GFF_byte);
            foreach (Control control in new Control[] { txtName,rtbDescription,txtDescriptionStringRef }) { control.TextChanged += MarkPending; control.Leave += delegate { if (!rendering && pending.Contains(control)) Run(() => { CommitPending(); RefreshDocument(); }); }; }
            btnLocalisedName.Click += delegate { Run(() => EditLocalized("LocName")); }; btnLocalisedDescription.Click += delegate { Run(() => EditLocalized("Description")); }; btnResolveDescription.Click += delegate { Run(() => { CommitPending(); RefreshDocument(); }); };
            btnBrowseAppearance.Text = "…"; btnBrowseAppearance.Click += delegate { Run(() => OpenRelated("placeables.2da")); }; ttpEditor.SetToolTip(btnBrowseAppearance,"Inspect placeables.2da in the table editor");
            btnBrowseConversation.Text = "Assign"; btnBrowseConversation.Click += delegate { Run(() => AssignRootReference("Conversation","Dialogue resource name, without extension")); }; btnOpenConversation.Click += delegate { Run(() => OpenRelated(txtConversation.Text + ".dlg")); };
            btnBrowseKey.Text = "Tag…"; btnBrowseKey.Click += delegate { Run(() => AssignRootReference("KeyName","Required key item's Tag (not its filename)")); }; ttpEditor.SetToolTip(txtKeyName,"KeyName matches the key item's Tag, not its UTI resource name.");
            cboSoundAppearance.Enabled = false; ttpEditor.SetToolTip(cboSoundAppearance,"Derived from placeables.2da soundapptype. Edit a working copy of that table to change the appearance definition.");
            txtAppearanceID.ReadOnly = txtModelResource.ReadOnly = true;
            rtbLockInformation.Text = "KeyName is the required item tag. Locked and Lockable are separate flags. K2 lock difficulty fields are available in Interaction. These values do not run lock scripts or calculate character skill checks.";
            rtbTrapInformation.Text = "TrapType refers to traps.2da. Detection/disarm difficulty and the trap event scripts are stored independently. This editor checks references; it does not trigger or simulate the trap.";
            lblConversationInformation.Text = "Dialogue resource reference; inspect it with Open.";
        }
        private void Bind(Control control,string name,GFFField type,string fallback = "0")
        { fields.Add(new Binding { Control = control,Name = name,Type = type,Default = type == GFFField.GFF_CExoString || type == GFFField.GFF_CResRef ? "" : fallback }); if (control is NumericUpDown) ((NumericUpDown)control).ValueChanged += MarkPending; else if (control is CheckBox) ((CheckBox)control).CheckedChanged += MarkPending; else control.TextChanged += MarkPending; control.Leave += delegate { if (!rendering && pending.Contains(control)) Run(() => { CommitPending(); RefreshDocument(); }); }; }
        private void MarkPending(object sender,EventArgs e) { if (!rendering && Writable) { pending.Add((Control)sender); UpdateState(); } }
        private static long ChoiceId(ComboBox combo) { long id; if (!Int64.TryParse(combo.Text.Split('—')[0].Trim(),NumberStyles.Integer,CultureInfo.InvariantCulture,out id)) throw new FormatException("Choose a definition or enter its numeric ID."); return id; }
        private static string ControlValue(Control control) { if (control is NumericUpDown) return ((NumericUpDown)control).Value.ToString(CultureInfo.InvariantCulture); if (control is CheckBox) return ((CheckBox)control).Checked ? "1" : "0"; if (control is ComboBox) return ChoiceId((ComboBox)control).ToString(CultureInfo.InvariantCulture); return control.Text; }
        private static void SetChoice(ComboBox combo,long id) { var value = combo.Items.Cast<Choice>().FirstOrDefault(c => c.Id == id); if (value == null) { value = new Choice { Id = id,Name = "Stored ID" }; combo.Items.Add(value); } combo.SelectedItem = value; }
        private void FillChoice(ComboBox combo,string table,string column,bool localized) { combo.Items.Clear(); foreach (var value in references.Choices(table,column,localized)) combo.Items.Add(new Choice { Id = value.ID,Name = value.Name }); }
        private int DefinitionId(string field) { int value; return Int32.TryParse(DialogueGraph.Get(Document.Model,0,field,"0"),out value) ? value : -1; }
        private GFFExoLocString Localized(string name) { var field = DialogueGraph.Field(Document.Model,0,name); return field == null ? new GFFExoLocString("",0) : (GFFExoLocString)field.value; }
        private void LoadFields()
        {
            pending.Clear(); foreach (var binding in fields) { string value = DialogueGraph.Get(Document.Model,0,binding.Name,binding.Default); if (binding.Control is NumericUpDown) { var number = (NumericUpDown)binding.Control; decimal parsed; if (!Decimal.TryParse(value,NumberStyles.Float,CultureInfo.InvariantCulture,out parsed)) parsed = 0; number.Value = Math.Max(number.Minimum,Math.Min(number.Maximum,parsed)); } else if (binding.Control is CheckBox) ((CheckBox)binding.Control).Checked = value != "0"; else if (binding.Control is ComboBox) { long id; if (!Int64.TryParse(value,out id)) id = -1; SetChoice((ComboBox)binding.Control,id); } else binding.Control.Text = value; binding.Baseline = ControlValue(binding.Control); }
            foreach (Control control in new Control[] { txtName,rtbDescription }) { control.Text = references.Localized(Localized(control == txtName ? "LocName" : "Description")); localizedBaselines[control] = control.Text; } txtDescriptionStringRef.Text = Localized("Description").StringRef.ToString(CultureInfo.InvariantCulture);
            prgAdvanced.SelectedObject = PropertyView(0); prgCombat.SelectedObject = Specs(new[] { new GffPropertySpec("Min1HP",GFFField.GFF_byte,"0"),new GffPropertySpec("NotBlastable",GFFField.GFF_byte,"0"),new GffPropertySpec("BodyBag",GFFField.GFF_byte,"0") });
            prgInteraction.SelectedObject = Specs(new[] { new GffPropertySpec("Type",GFFField.GFF_byte,"0"),new GffPropertySpec("PortraitId",GFFField.GFF_word,"0"),new GffPropertySpec("OpenLockDiff",GFFField.GFF_byte,"0"),new GffPropertySpec("OpenLockDiffMod",GFFField.GFF_char,"0") });
            txtAppearanceID.Text = DialogueGraph.Get(Document.Model,0,"Appearance","0"); int appearanceId = DefinitionId("Appearance"); txtModelResource.Text = references.Cell("placeables",appearanceId,"modelname"); string sound = references.Cell("placeables",appearanceId,"soundapptype"); cboSoundAppearance.Items.Clear(); int soundId; cboSoundAppearance.Items.Add(Int32.TryParse(sound,out soundId) ? sound + " — " + references.Name("placeableobjsnds",soundId,"label",false) : "No sound appearance defined"); cboSoundAppearance.SelectedIndex = 0;
            var details = new Dictionary<string,string>(); foreach (string column in new[] { "label","strref","modelname","soundapptype","bodybag","preciseuse","hitcheck","usesearch","canseeheight","hostile","noncull","lightcolor","lightoffsetx","lightoffsety","lightoffsetz" }) details[column] = references.Cell("placeables",appearanceId,column); prgAppearance.SelectedObject = new ReadOnlyValues(details);
            rtbTemplateInformation.Text = "Placeable template: " + Document.ResourceName + "\r\nAppearance: " + references.Name("placeables",appearanceId,"strref",true) + "\r\nEdit a working copy; the scene instance's position/orientation is managed by the Area Editor. AnimationState is retained as its numeric game value; the miniature shows the static model.";
        }
        private Action<string,GFFField,string> Setter(int structure) => !Writable ? null : (Action<string,GFFField,string>)((name,type,value) => Edit("Set " + name,model => DialogueGraph.Set(model,structure,name,type,value)));
        private GffPropertyView PropertyView(int structure) => GffPropertyView.Scalars(() => Document.Model,structure,Setter(structure));
        private GffPropertyView Specs(IEnumerable<GffPropertySpec> values) => new GffPropertyView(() => Document.Model,0,values.Where(v => Game == 1 || !new[] { "NotBlastable","OpenLockDiff","OpenLockDiffMod" }.Contains(v.Name) || DialogueGraphFieldExists(v.Name)),Setter(0));
        private void CommitPending()
        {
            if (Document == null || committing) return; committing = true;
            try {
                dgvScripts.EndEdit(); if (pending.Count == 0 && !inventoryDirty) return; RequireWritable(); var changes = fields.Where(f => pending.Contains(f.Control) && ControlValue(f.Control) != f.Baseline).Select(f => Tuple.Create(f,ControlValue(f.Control))).ToArray(); var localized = localizedBaselines.Where(p => pending.Contains(p.Key) && p.Key.Text != p.Value).ToArray(); int? reference = null;
                if (pending.Contains(txtDescriptionStringRef)) { int value = Int32.Parse(txtDescriptionStringRef.Text,CultureInfo.InvariantCulture); if (value < -1) throw new ArgumentOutOfRangeException("StringRef","Use -1 for inline text or a nonnegative TLK index."); reference = value; }
                var scripts = new Dictionary<string,string>(); if (pending.Contains(dgvScripts)) foreach (DataGridViewRow row in dgvScripts.Rows) { string field = (string)row.Tag,value = Convert.ToString(row.Cells[colScriptResRef.Index].Value); if (value != DialogueGraph.Get(Document.Model,0,field,"")) { clsDialogTlkEditor.ValidateSoundResRef(value); scripts[field] = value; } }
                string resref = txtItemResRef.Text; bool droppable = chkItemDroppable.Checked;
                if (changes.Length > 0 || localized.Length > 0 || reference.HasValue || scripts.Count > 0 || inventoryDirty) { Document.Apply(model => { foreach (var pair in changes) PlaceableEditing.Set(model,pair.Item1.Name,pair.Item1.Type,pair.Item2); foreach (var pair in localized) { string name = pair.Key == txtName ? "LocName" : "Description"; var entries = (Localized(name).subStringArr ?? new object[0]).Cast<GFFExoLocSubString>().ToArray(); int id = entries.Any(e => e.StringID == 0) ? 0 : entries.Length == 0 ? 0 : entries[0].StringID; CreatureEditing.SetInlineText(model,name,id,pair.Key.Text); } if (reference.HasValue) { var field = DialogueGraph.Field(model,0,"Description"); var value = field == null ? new GFFExoLocString("",0) : (GFFExoLocString)field.value; value.StringRef = reference.Value; model.SetOrAddStructureField(model.RootStructure,"Description",GFFField.GFF_CExoLocString,value); } foreach (var pair in scripts) PlaceableEditing.Set(model,pair.Key,GFFField.GFF_CResRef,pair.Value); if (inventoryDirty) PlaceableEditing.UpdateItem(model,inventoryIndex,resref,droppable); }); lvwHistory.Items.Add(new ListViewItem(new[] { DateTime.Now.ToString("HH:mm:ss"),"Placeable fields / inventory / scripts","Previous values in Undo","Committed" })); }
                pending.Clear(); inventoryDirty = false; foreach (var field in fields) field.Baseline = ControlValue(field.Control); foreach (var control in localizedBaselines.Keys.ToArray()) localizedBaselines[control] = control.Text;
            } finally { committing = false; }
        }
        private void EditLocalized(string name) { RequireWritable(); CommitPending(); var copy = new clsGFF(Document.GetBytes(),Game,false); var field = DialogueGraph.Field(copy,0,name); var value = RequestLocalizations(field == null ? new GFFExoLocString("",0) : (GFFExoLocString)field.value); if (value != null) Edit("Edit " + name + " translations",model => model.SetOrAddStructureField(model.RootStructure,name,GFFField.GFF_CExoLocString,value)); }
        private void AssignRootReference(string field,string prompt) { RequireWritable(); CommitPending(); string value = RequestText(prompt,DialogueGraph.Get(Document.Model,0,field,"")); if (value != null) Edit("Assign " + field,model => PlaceableEditing.Set(model,field,field == "KeyName" ? GFFField.GFF_CExoString : GFFField.GFF_CResRef,value)); }
    }
}
