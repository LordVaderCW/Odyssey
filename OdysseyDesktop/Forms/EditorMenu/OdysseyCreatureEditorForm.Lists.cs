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
        private readonly string[] skillNames = { "Computer Use", "Demolitions", "Stealth", "Awareness", "Persuade", "Repair", "Security", "Treat Injury" };
        private readonly string[] skillAbilities = { "Int", "Int", "Dex", "Wis", "Cha", "Int", "Int", "Wis" };
        private readonly Dictionary<string,string> itemNames = new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
        private void InitializeLists()
        {
            lblAvailablePowers.Text = "Available powers / abilities"; cboPowerClass.Width = 300; btnAddPower.Left = cboPowerClass.Right + 10; btnRemovePower.Left = btnAddPower.Right + 10;
            tsbBrowseScript.Text = "Assign Script"; colScriptBrowse.HeaderText = "Assign"; colScriptBrowse.Text = "Assign…";
            foreach (var list in new[] { lvwClasses,lvwAvailableFeats,lvwAssignedFeats,lvwAvailablePowers,lvwAssignedPowers,lvwInventory,lvwEquipment,lvwDependencies,lvwValidation,lvwHistory }) { list.FullRowSelect = true; list.HideSelection = false; list.MultiSelect = false; }
            Wire(() => { string value = RequestText("Class ID, level (for example 3, 1). IDs come from classes.2da.", "3, 1"); if (value != null) { var parts = value.Split(','); if (parts.Length != 2) throw new FormatException("Enter class ID, level."); Edit("Add class", m => CreatureEditing.AddClass(m,Int32.Parse(parts[0]),Int32.Parse(parts[1]))); } }, tsbAddClass);
            Wire(() => { int index = Selected(lvwClasses); if (index >= 0 && ConfirmAction("Remove this class and its assigned powers?")) Edit("Remove class",m => CreatureEditing.Remove(m,0,"ClassList",index)); }, tsbRemoveClass);
            Wire(() => MoveClass(-1),tsbMoveClassUp); Wire(() => MoveClass(1),tsbMoveClassDown);
            lvwClasses.SelectedIndexChanged += delegate { if (!rendering) RefreshClassProperties(); };
            dgvSkills.AllowUserToAddRows = dgvSkills.AllowUserToDeleteRows = false; dgvScripts.AllowUserToAddRows = dgvScripts.AllowUserToDeleteRows = false;
            foreach (DataGridViewColumn column in dgvSkills.Columns) column.ReadOnly = column != colSkillRank;
            colSkillTotal.HeaderText = "Rank + ability"; foreach (DataGridViewColumn column in dgvScripts.Columns) column.ReadOnly = column != colScriptResRef;
            dgvSkills.CellValueChanged += delegate { MarkPending(dgvSkills,EventArgs.Empty); }; dgvScripts.CellValueChanged += delegate { MarkPending(dgvScripts,EventArgs.Empty); };
            dgvSkills.DataError += delegate(object sender,DataGridViewDataErrorEventArgs e) { e.ThrowException = false; stlStatus.Text = "Enter a whole-number skill rank from 0 to 255."; };
            foreach (var grid in new[] { dgvSkills,dgvScripts }) { grid.Leave += delegate { if (!rendering && pending.Contains(grid)) Run(() => { CommitPending(); RefreshDocument(); }); }; }
            Wire(() => { if (ConfirmAction("Reset all eight skill ranks to zero?")) Edit("Reset skill ranks",m => { for (int i = 0; i < 8; i++) CreatureEditing.SetSkill(m,i,0); }); },tsbResetSkills);
            Wire(() => { CommitPending(); LoadReferences(); RefreshDocument(); },tsbRefreshSkills);
            txtFeatSearch.TextChanged += delegate { if (!rendering) LoadAvailableFeats(); }; txtPowerSearch.TextChanged += delegate { if (!rendering) LoadAvailablePowers(); };
            btnAddFeat.Click += delegate { Run(AddFeat); }; btnRemoveFeat.Click += delegate { Run(() => { int index = Selected(lvwAssignedFeats); if (index >= 0) Edit("Remove feat",m => CreatureEditing.Remove(m,0,"FeatList",index)); }); };
            lvwAvailableFeats.DoubleClick += delegate { Run(AddFeat); };
            lvwAvailableFeats.SelectedIndexChanged += delegate { DescribeSelection(lvwAvailableFeats,"feat",rtbFeatDescription); };
            lvwAssignedFeats.SelectedIndexChanged += delegate { if (Selected(lvwAssignedFeats) >= 0) Describe("feat",CreatureEditing.Number(Document.Model,CreatureEditing.Entries(Document.Model,0,"FeatList")[Selected(lvwAssignedFeats)],"Feat"),rtbFeatDescription); };
            btnAddPower.Click += delegate { Run(AddPower); }; btnRemovePower.Click += delegate { Run(() => { if (lvwAssignedPowers.SelectedItems.Count == 0) return; var tag = (Tuple<int,int>)lvwAssignedPowers.SelectedItems[0].Tag; Edit("Remove power",m => CreatureEditing.Remove(m,CreatureEditing.Class(m,tag.Item1),"KnownList0",tag.Item2)); }); };
            lvwAvailablePowers.DoubleClick += delegate { Run(AddPower); }; lvwAvailablePowers.SelectedIndexChanged += delegate { DescribeSelection(lvwAvailablePowers,"spells",rtbPowerDescription); };
            lvwAssignedPowers.SelectedIndexChanged += delegate { if (!rendering && lvwAssignedPowers.SelectedItems.Count > 0) { var tag = (Tuple<int,int>)lvwAssignedPowers.SelectedItems[0].Tag; int s = CreatureEditing.Entries(Document.Model,CreatureEditing.Class(Document.Model,tag.Item1),"KnownList0")[tag.Item2]; Describe("spells",CreatureEditing.Number(Document.Model,s,"Spell"),rtbPowerDescription); rtbPowerDescription.AppendText("\r\n\r\nSpellMetaMagic: " + CreatureEditing.Number(Document.Model,s,"SpellMetaMagic") + "; SpellFlags: " + CreatureEditing.Number(Document.Model,s,"SpellFlags") + ". Double-click the assigned power to edit these bytes."); } };
            lvwAssignedPowers.DoubleClick += delegate { Run(() => { if (lvwAssignedPowers.SelectedItems.Count == 0) return; var tag = (Tuple<int,int>)lvwAssignedPowers.SelectedItems[0].Tag; int s = CreatureEditing.Entries(Document.Model,CreatureEditing.Class(Document.Model,tag.Item1),"KnownList0")[tag.Item2]; string value = RequestText("Power metadata: SpellMetaMagic, SpellFlags (bytes 0–255)",CreatureEditing.Number(Document.Model,s,"SpellMetaMagic") + ", " + CreatureEditing.Number(Document.Model,s,"SpellFlags")); if (value != null) { var parts = value.Split(','); if (parts.Length != 2) throw new FormatException("Enter two byte values."); byte meta = Byte.Parse(parts[0]), flags = Byte.Parse(parts[1]); Edit("Power metadata",m => { CreatureEditing.Set(m,s,"SpellMetaMagic",GFFField.GFF_byte,meta.ToString()); CreatureEditing.Set(m,s,"SpellFlags",GFFField.GFF_byte,flags.ToString()); }); } }); };
            Wire(AddItem,tsbAddInventoryItem,mnuInventoryAdd); Wire(() => RemoveItem(false),tsbRemoveInventoryItem,mnuInventoryRemove);
            Wire(() => { int index = Selected(lvwInventory); if (index >= 0) Edit("Duplicate inventory record",m => CreatureEditing.DuplicateItem(m,index)); },tsbDuplicateInventoryItem,mnuInventoryDuplicate);
            Wire(() => { if (ConfirmAction("Clear all inventory references? Equipment remains separate.")) Edit("Clear inventory",m => CreatureEditing.Clear(m,0,"ItemList")); },tsbClearInventory);
            Wire(ValidateResource,tsbValidateInventory,tsbValidateEquipment,tsbValidateScripts);
            Wire(() => OpenItem(false),mnuInventoryOpenResource); Wire(() => prgInventoryItem.Focus(),mnuInventoryProperties);
            Wire(EquipItem,tsbEquipItem,mnuEquipmentAssign); Wire(() => RemoveItem(true),tsbUnequipItem,mnuEquipmentRemove);
            Wire(() => { if (ConfirmAction("Clear all equipped item references?")) Edit("Clear equipment",m => CreatureEditing.Clear(m,0,"Equip_ItemList")); },tsbClearEquipment);
            Wire(() => OpenItem(true),mnuEquipmentOpenResource); lvwInventory.DoubleClick += delegate { Run(() => OpenItem(false)); }; lvwEquipment.DoubleClick += delegate { Run(EquipItem); };
            lvwInventory.SelectedIndexChanged += delegate { if (!rendering) RefreshItemProperties(false); }; lvwEquipment.SelectedIndexChanged += delegate { if (!rendering) RefreshItemProperties(true); };
            Wire(() => AssignSelectedScript(),tsbBrowseScript); Wire(() => { CommitPending(); string field = SelectedScript(); if (field != null) OpenRelated(DialogueGraph.Get(Document.Model,0,field,"") + (Resolve(DialogueGraph.Get(Document.Model,0,field,"") + ".nss") != null ? ".nss" : ".ncs")); },tsbOpenScript);
            Wire(() => { string field = SelectedScript(); if (field != null) Edit("Clear " + field,m => CreatureEditing.Set(m,0,field,GFFField.GFF_CResRef,"")); },tsbClearScript);
            dgvScripts.CellContentClick += delegate(object sender,DataGridViewCellEventArgs e) { if (e.RowIndex >= 0 && e.ColumnIndex == colScriptBrowse.Index) Run(AssignSelectedScript); };
        }
        private static int Selected(ListView list) => list.SelectedIndices.Count == 0 ? -1 : list.SelectedIndices[0];
        private void MoveClass(int delta) { int index = Selected(lvwClasses), next = index + delta; if (index >= 0 && next >= 0 && next < lvwClasses.Items.Count) { Edit("Move class with powers",m => CreatureEditing.Move(m,0,"ClassList",index,next)); lvwClasses.Items[next].Selected = true; } }
        private void RefreshClassProperties() { int index = Selected(lvwClasses); prgClassProperties.SelectedObject = index < 0 ? null : PropertyView(CreatureEditing.Class(Document.Model,index)); }
        private void LoadLists()
        {
            var m = Document.Model; int selectedClass = Selected(lvwClasses), selectedItem = Selected(lvwInventory), selectedSlot = lvwEquipment.SelectedItems.Count == 0 ? -1 : (int)lvwEquipment.SelectedItems[0].Tag; int powerClass = cboPowerClass.SelectedIndex;
            lvwClasses.Items.Clear(); cboPowerClass.Items.Clear(); var classes = CreatureEditing.Entries(m,0,"ClassList");
            for (int i = 0; i < classes.Length; i++) { int s = classes[i], id = CreatureEditing.Number(m,s,"Class"), level = CreatureEditing.Number(m,s,"ClassLevel"); string name = references.Name("classes",id); lvwClasses.Items.Add(new ListViewItem(new[] { id.ToString(),name,level.ToString() })); cboPowerClass.Items.Add(new Choice { Id = i,Name = name + " (level " + level + ")" }); }
            if (classes.Length > 0) { cboPowerClass.SelectedIndex = Math.Max(0,Math.Min(powerClass,classes.Length-1)); if (selectedClass >= 0 && selectedClass < classes.Length) lvwClasses.Items[selectedClass].Selected = true; } RefreshClassProperties();
            dgvSkills.Rows.Clear(); var skills = CreatureEditing.Entries(m,0,"SkillList"); for (int i = 0; i < 8; i++) { int rank = i < skills.Length ? CreatureEditing.Number(m,skills[i],"Rank") : 0, modifier = Modifier(CreatureEditing.Number(m,0,skillAbilities[i])); dgvSkills.Rows.Add(i,skillNames[i],rank,skillAbilities[i],modifier,rank + modifier); }
            lvwAssignedFeats.Items.Clear(); foreach (int s in CreatureEditing.Entries(m,0,"FeatList")) { int id = CreatureEditing.Number(m,s,"Feat"); lvwAssignedFeats.Items.Add(new ListViewItem(new[] { id.ToString(),references.Name("feat",id) })); }
            lvwAssignedPowers.Items.Clear(); for (int i = 0; i < classes.Length; i++) { var powers = CreatureEditing.Entries(m,classes[i],"KnownList0"); for (int p = 0; p < powers.Length; p++) { int id = CreatureEditing.Number(m,powers[p],"Spell"); lvwAssignedPowers.Items.Add(new ListViewItem(new[] { id.ToString(),references.Name("spells",id),references.Name("classes",CreatureEditing.Number(m,classes[i],"Class")) }) { Tag = Tuple.Create(i,p) }); } }
            LoadAvailableFeats(); LoadAvailablePowers(); lvwInventory.Items.Clear(); colInventoryQuantity.Text = "Records";
            foreach (int s in CreatureEditing.Entries(m,0,"ItemList")) { string resref = DialogueGraph.Get(m,s,"InventoryRes",""); lvwInventory.Items.Add(new ListViewItem(new[] { resref,ItemName(resref),"1",CreatureEditing.Number(m,s,"Dropable") != 0 ? "Yes" : "No",Resolve(resref + ".uti") == null ? "Template missing" : "Template found" })); }
            if (selectedItem >= 0 && selectedItem < lvwInventory.Items.Count) lvwInventory.Items[selectedItem].Selected = true; RefreshItemProperties(false);
            lvwEquipment.Items.Clear(); var equipment = CreatureEditing.Entries(m,0,"Equip_ItemList"); foreach (int slot in CreatureEditing.EquipmentSlots.Concat(equipment.Select(s => m.GetStructureAt(s).type)).Distinct()) { var records = equipment.Where(s => m.GetStructureAt(s).type == slot).ToArray(); string resref = records.Length == 0 ? "" : DialogueGraph.Get(m,records[0],"EquippedRes",""); var row = new ListViewItem(new[] { SlotName(slot),resref,resref.Length == 0 ? "" : ItemName(resref),records.Length > 1 ? "Duplicate slot records" : resref.Length == 0 ? "Empty" : Resolve(resref + ".uti") == null ? "Template missing" : "Template found" }) { Tag = slot }; lvwEquipment.Items.Add(row); if (slot == selectedSlot) row.Selected = true; } RefreshItemProperties(true);
            string script = SelectedScript(); dgvScripts.Rows.Clear(); for (int i = 0; i < CreatureEditing.ScriptFields.Length; i++) { string field = CreatureEditing.ScriptFields[i]; int row = dgvScripts.Rows.Add(((CreatureScriptEvent)i).ToString(),field,DialogueGraph.Get(m,0,field,""),"Assign…"); dgvScripts.Rows[row].Tag = field; if (field == script) dgvScripts.CurrentCell = dgvScripts.Rows[row].Cells[0]; }
            stlClasses.Text = "Classes: " + classes.Length; stlFeats.Text = "Feats: " + lvwAssignedFeats.Items.Count; stlPowers.Text = "Powers: " + lvwAssignedPowers.Items.Count; stlInventory.Text = "Inventory: " + lvwInventory.Items.Count;
        }
        private void LoadAvailableFeats() { lvwAvailableFeats.Items.Clear(); foreach (var choice in references.Choices("feat","name",true).Where(c => (c.ID + " " + c.Name).IndexOf(txtFeatSearch.Text,StringComparison.OrdinalIgnoreCase) >= 0)) lvwAvailableFeats.Items.Add(new ListViewItem(new[] { choice.ID.ToString(),choice.Name }) { Tag = choice.ID }); }
        private void LoadAvailablePowers() { lvwAvailablePowers.Items.Clear(); foreach (var choice in references.Choices("spells","name",true).Where(c => (c.ID + " " + c.Name).IndexOf(txtPowerSearch.Text,StringComparison.OrdinalIgnoreCase) >= 0)) { int type; if (Int32.TryParse(references.Cell("spells",choice.ID,"usertype"),out type) && (clsUTCEditor.IsForcePowerUserType(type) || clsUTCEditor.IsSpecialAbilityUserType(type))) lvwAvailablePowers.Items.Add(new ListViewItem(new[] { choice.ID.ToString(),choice.Name }) { Tag = choice.ID }); } }
        private void AddFeat() { string value = lvwAvailableFeats.SelectedItems.Count > 0 ? lvwAvailableFeats.SelectedItems[0].Tag.ToString() : RequestText("Feat numeric ID from feat.2da",""); if (value != null) { ushort id = UInt16.Parse(value); Edit("Add feat " + id,m => CreatureEditing.AddFeat(m,id)); } }
        private void AddPower() { int index = cboPowerClass.SelectedIndex; if (index < 0) throw new InvalidOperationException("Add and select a class before assigning powers."); string value = lvwAvailablePowers.SelectedItems.Count > 0 ? lvwAvailablePowers.SelectedItems[0].Tag.ToString() : RequestText("Power numeric ID from spells.2da",""); if (value != null) { ushort id = UInt16.Parse(value); Edit("Add power " + id,m => CreatureEditing.AddPower(m,index,id)); } }
        private void DescribeSelection(ListView list, string table, RichTextBox output) { if (!rendering && list.SelectedItems.Count > 0) Describe(table,(int)list.SelectedItems[0].Tag,output); }
        private void Describe(string table,int id,RichTextBox output) { string description = references.Cell(table,id,"description"); output.Text = references.Name(table,id) + "\r\n\r\n" + (description.Length == 0 ? "No description is available from the selected game's table." : references.Text(description)); }
        private string ItemName(string resref) { string value; if (!itemNames.TryGetValue(resref,out value)) { try { value = references.ItemName(resref); } catch (Exception ex) { value = "Cannot read item: " + ex.Message; } itemNames[resref] = value; } return value; }
        private static string SlotName(int slot) { if (slot == 262144) return "Right weapon 2 (K2)"; if (slot == 524288) return "Left weapon 2 (K2)"; return ((Odyssey.Classes.Systems.Editor.Inventory.InventorySlot)slot).ToString() + " [" + slot + "]"; }
        private int EquipmentAddress() { if (lvwEquipment.SelectedItems.Count == 0) return -1; int slot = (int)lvwEquipment.SelectedItems[0].Tag; return CreatureEditing.Entries(Document.Model,0,"Equip_ItemList").Where(s => Document.Model.GetStructureAt(s).type == slot).DefaultIfEmpty(-1).First(); }
        private void RefreshItemProperties(bool equipped) { int s = equipped ? EquipmentAddress() : Selected(lvwInventory) < 0 ? -1 : CreatureEditing.Entries(Document.Model,0,"ItemList")[Selected(lvwInventory)]; (equipped ? prgEquipmentItem : prgInventoryItem).SelectedObject = s < 0 ? null : PropertyView(s); }
        private void AddItem() { string value = RequestText("Inventory item ResRef (existing .uti, without extension)",""); if (value != null) Edit("Add inventory item",m => CreatureEditing.AddItem(m,value.Trim())); }
        private void EquipItem() { if (lvwEquipment.SelectedItems.Count == 0) throw new InvalidOperationException("Select an equipment slot first."); int slot = (int)lvwEquipment.SelectedItems[0].Tag; if (Game == 0 && slot >= 262144) throw new InvalidOperationException("Alternate weapon slots are supported in KOTOR II only."); string value = RequestText("Item ResRef for " + SlotName(slot),lvwEquipment.SelectedItems[0].SubItems[1].Text); if (value != null) Edit("Equip item",m => CreatureEditing.Equip(m,slot,value.Trim())); }
        private void RemoveItem(bool equipped) { int index = Selected(lvwInventory); string list = "ItemList"; if (equipped) { int address = EquipmentAddress(); list = "Equip_ItemList"; index = Array.IndexOf(CreatureEditing.Entries(Document.Model,0,list),address); } if (index >= 0) Edit(equipped ? "Unequip item" : "Remove inventory item",m => CreatureEditing.Remove(m,0,list,index)); }
        private void OpenItem(bool equipped) { int address = equipped ? EquipmentAddress() : Selected(lvwInventory) < 0 ? -1 : CreatureEditing.Entries(Document.Model,0,"ItemList")[Selected(lvwInventory)]; if (address >= 0) OpenRelated(DialogueGraph.Get(Document.Model,address,equipped ? "EquippedRes" : "InventoryRes","") + ".uti"); }
        private string SelectedScript() => dgvScripts.CurrentRow?.Tag as string;
        private void AssignSelectedScript() { string field = SelectedScript(); if (field != null) AssignReference(field,"ncs"); }
        private void AssignReference(string field,string extension) { CommitPending(); string value = RequestText("Assign " + field + ": " + extension + " ResRef (without extension)",DialogueGraph.Get(Document.Model,0,field,"")); if (value != null) Edit("Assign " + field,m => CreatureEditing.Set(m,0,field,GFFField.GFF_CResRef,value.Trim())); }
    }
}
