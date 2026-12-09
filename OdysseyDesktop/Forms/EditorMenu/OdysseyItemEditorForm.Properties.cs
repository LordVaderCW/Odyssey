// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Odyssey.Classes.Systems.Editor.Items;

namespace OdysseyDesktop.Forms.EditorMenu
{
    public partial class OdysseyItemEditorForm
    {
        private int propertyIndex = -1;
        private bool propertyDirty;
        private bool loadingProperty;
        private void InitializeProperties()
        {
            foreach (var combo in new[] { cboPropertyType,cboPropertySubtype,cboCostTable,cboCostValue,cboParameterTable,cboParameterValue,cboPropertyUpgrade }) { combo.DropDownStyle = ComboBoxStyle.DropDown; combo.TextChanged += delegate { if (!rendering && !loadingProperty && Writable && propertyIndex >= 0) { propertyDirty = true; UpdateState(); } }; }
            nudPropertyChance.Maximum = 255; // Retain malformed stored values for review; Apply validates 0..100.
            nudPropertyChance.ValueChanged += delegate { if (!rendering && !loadingProperty && Writable && propertyIndex >= 0) { propertyDirty = true; UpdateState(); } };
            cboPropertyType.SelectionChangeCommitted += delegate { Run(() => ResetDependentChoices(true)); }; cboPropertySubtype.SelectionChangeCommitted += delegate { Run(() => ResetDependentChoices(false)); };
            cboCostTable.SelectionChangeCommitted += delegate { Run(() => ResetValueChoices(true)); }; cboParameterTable.SelectionChangeCommitted += delegate { Run(() => ResetValueChoices(false)); };
            lvwProperties.SelectedIndexChanged += delegate { if (rendering || loadingProperty || lvwProperties.SelectedItems.Count != 1) return; int next = (int)lvwProperties.SelectedItems[0].Tag; if (next == propertyIndex) return; try { CommitPending(); LoadPropertyDraft(next); } catch (Exception error) { SelectProperty(propertyIndex); Report(error); } UpdateState(); };
            lvwProperties.DoubleClick += delegate { cboPropertyType.Focus(); };
            Wire(AddProperty,tsbAddProperty,mnuPropertyAdd); Wire(RemoveProperty,tsbRemoveProperty,mnuPropertyRemove); Wire(DuplicateProperty,tsbDuplicateProperty,mnuPropertyDuplicate);
            Wire(() => MoveProperty(-1),tsbMovePropertyUp,mnuPropertyMoveUp); Wire(() => MoveProperty(1),tsbMovePropertyDown,mnuPropertyMoveDown);
            Wire(() => { if (ConfirmAction("Remove all item properties? This can be undone.")) { Edit("Clear properties",ItemEditing.ClearProperties); SelectProperty(-1); } },tsbClearProperties);
            Wire(ValidateResource,tsbValidateProperties); Wire(() => cboPropertyType.Focus(),mnuPropertyEdit);
            Wire(() => { CommitPending(); if (propertyIndex >= 0) Clipboard.SetText(ItemEditing.CopyPropertyXml(Document.Model,propertyIndex)); },mnuPropertyCopy);
            Wire(() => { int index = -1; string xml = Clipboard.GetText(); Edit("Paste property",model => index = ItemEditing.PastePropertyXml(model,xml)); SelectProperty(index); },mnuPropertyPaste);
            btnApplyProperty.Click += delegate { Run(() => { CommitPending(); RefreshDocument(); }); }; btnRevertProperty.Click += delegate { Run(() => LoadPropertyDraft(propertyIndex)); };
            var extra = new Button { Name = "btnExtraProperty",Text = "Second parameter…",Location = new Point(10,292),Size = new Size(180,28) }; pnlPropertyEditor.Controls.Add(extra);
            extra.Click += delegate { Run(() => { CommitPending(); if (propertyIndex < 0) return; var property = ItemEditing.ReadProperty(Document.Model,propertyIndex); string text = RequestText("Second parameter table ID, value ID (-1, -1 removes it)",property.Param2ID + ", " + property.Param2ValueID); if (text == null) return; var parts = text.Split(','); if (parts.Length != 2) throw new FormatException("Enter two numeric IDs separated by a comma."); property.Param2ID = Int32.Parse(parts[0],CultureInfo.InvariantCulture); property.Param2ValueID = Int32.Parse(parts[1],CultureInfo.InvariantCulture); Edit("Second property parameter",model => ItemEditing.UpdateProperty(model,propertyIndex,property)); }); };
            rtbPropertyDescription.Top = 326; pnlPropertyEditor.AutoScrollMinSize = new Size(390,432);
        }
        private void LoadProperties()
        {
            int selected = propertyIndex; lvwProperties.BeginUpdate(); lvwProperties.Items.Clear();
            for (int i = 0; i < ItemEditing.Properties(Document.Model).Length; i++) { var p = ItemEditing.ReadProperty(Document.Model,i); string table = references.SubtypeTable(p.PropertyID),cost = references.CostTable(p.CostTableID); lvwProperties.Items.Add(new ListViewItem(new[] { i.ToString(),p.PropertyID + " — " + references.Name("itempropdef",p.PropertyID),p.SubtypeID + (table.Length == 0 ? "" : " — " + references.Name(table,p.SubtypeID)),p.CostValueID + (cost.Length == 0 ? "" : " — " + references.Name(cost,p.CostValueID)),p.UpgradeID < 0 ? "Always assigned" : p.UpgradeID + " — " + references.Name("upgrade",p.UpgradeID,"label",false) }) { Tag = i }); }
            lvwProperties.EndUpdate(); propertyIndex = selected >= lvwProperties.Items.Count ? lvwProperties.Items.Count-1 : selected; if (propertyIndex >= 0) lvwProperties.Items[propertyIndex].Selected = true; LoadPropertyDraft(propertyIndex);
            int filter = cboUpgradeType.SelectedItem is Choice ? ((Choice)cboUpgradeType.SelectedItem).Id : -2; cboUpgradeType.Items.Clear(); cboUpgradeType.Items.Add(new Choice { Id = -2,Name = "All properties" }); cboUpgradeType.Items.Add(new Choice { Id = -1,Name = "No upgrade condition" }); foreach (int id in Enumerable.Range(0,ItemEditing.Properties(Document.Model).Length).Select(i => ItemEditing.ReadProperty(Document.Model,i).UpgradeID).Where(i => i >= 0).Distinct().OrderBy(i => i)) cboUpgradeType.Items.Add(new Choice { Id = id,Name = references.Name("upgrade",id,"label",false) }); SetChoice(cboUpgradeType,filter); LoadUpgradeProperties();
        }
        private void LoadUpgradeProperties()
        {
            if (Document == null) return; int filter = cboUpgradeType.SelectedItem is Choice ? ((Choice)cboUpgradeType.SelectedItem).Id : -2; lvwUpgradeProperties.Items.Clear();
            for (int i = 0; i < ItemEditing.Properties(Document.Model).Length; i++) { var p = ItemEditing.ReadProperty(Document.Model,i); if (filter != -2 && filter != p.UpgradeID) continue; lvwUpgradeProperties.Items.Add(new ListViewItem(new[] { p.UpgradeID.ToString(),p.UpgradeID < 0 ? "No upgrade condition" : references.Name("upgrade",p.UpgradeID,"label",false),i + " — " + references.Name("itempropdef",p.PropertyID),p.UpgradeID < 0 ? "Assigned; game rules still apply" : "Requires this upgrade; not simulated" }) { Tag = i }); }
            txtUpgradeCompatibility.Text = "Per-property upgrade.2da references; inspect upgrade tables for compatibility";
        }
        private void SelectProperty(int index)
        { bool previous = loadingProperty; loadingProperty = true; try { foreach (ListViewItem item in lvwProperties.Items) item.Selected = (int)item.Tag == index; } finally { loadingProperty = previous; } if (index != propertyIndex) LoadPropertyDraft(index); UpdateState(); }
        private void LoadPropertyDraft(int index)
        {
            propertyIndex = index; propertyDirty = false; loadingProperty = true;
            try {
                if (index < 0 || index >= ItemEditing.Properties(Document.Model).Length) { propertyIndex = -1; pnlPropertyEditor.Enabled = false; return; }
                var p = ItemEditing.ReadProperty(Document.Model,index); FillChoice(cboPropertyType,"itempropdef"); SetChoice(cboPropertyType,p.PropertyID); FillChoice(cboPropertySubtype,references.SubtypeTable(p.PropertyID)); SetChoice(cboPropertySubtype,p.SubtypeID);
                FillChoice(cboCostTable,"iprp_costtable","name",false); SetChoice(cboCostTable,p.CostTableID); FillChoice(cboCostValue,references.CostTable(p.CostTableID)); SetChoice(cboCostValue,p.CostValueID);
                if (p.CostTableID == 0 && p.CostValueID == 0) ((Choice)cboCostValue.SelectedItem).Name = "No cost value";
                FillChoice(cboParameterTable,"iprp_paramtable"); cboParameterTable.Items.Add(new Choice { Id = 255,Name = "No parameter" }); SetChoice(cboParameterTable,p.Param1ID < 0 ? 255 : p.Param1ID); FillChoice(cboParameterValue,references.ParameterTable(p.Param1ID)); SetChoice(cboParameterValue,p.Param1ValueID < 0 ? 0 : p.Param1ValueID);
                FillChoice(cboPropertyUpgrade,"upgrade","label",false); cboPropertyUpgrade.Items.Insert(0,new Choice { Id = -1,Name = "No upgrade condition" }); SetChoice(cboPropertyUpgrade,p.UpgradeID); nudPropertyChance.Value = Math.Max(0,Math.Min(255,p.ChanceAppear));
                rtbPropertyDescription.Text = references.Text(references.Cell("itempropdef",p.PropertyID,"description")) + "\r\nSecond parameter: " + p.Param2ID + ", " + p.Param2ValueID + ". Unknown property fields are retained. Save or selecting another property applies valid edits; Revert discards this property draft.";
            } finally { loadingProperty = false; } pnlPropertyEditor.Enabled = Writable; UpdateState();
        }
        private UTIItemProperty ReadPropertyDraft()
        { if (propertyIndex < 0) throw new InvalidOperationException("Select an item property first."); var p = ItemEditing.ReadProperty(Document.Model,propertyIndex); p.PropertyID = ChoiceId(cboPropertyType); p.SubtypeID = ChoiceId(cboPropertySubtype); p.CostTableID = ChoiceId(cboCostTable); p.CostValueID = ChoiceId(cboCostValue); p.Param1ID = ChoiceId(cboParameterTable); p.Param1ValueID = ChoiceId(cboParameterValue); p.UpgradeID = ChoiceId(cboPropertyUpgrade); p.ChanceAppear = Decimal.ToInt32(nudPropertyChance.Value); p.Validate(); return p; }
        private void ResetDependentChoices(bool typeChanged)
        {
            int id = ChoiceId(cboPropertyType),subtype = typeChanged ? 0 : ChoiceId(cboPropertySubtype); var p = references.NewProperty(id,subtype); loadingProperty = true;
            try { if (typeChanged) { FillChoice(cboPropertySubtype,references.SubtypeTable(id)); SetChoice(cboPropertySubtype,subtype); SetChoice(cboCostTable,p.CostTableID); FillChoice(cboCostValue,references.CostTable(p.CostTableID)); SetChoice(cboCostValue,0); } SetChoice(cboParameterTable,p.Param1ID); FillChoice(cboParameterValue,references.ParameterTable(p.Param1ID)); SetChoice(cboParameterValue,0); } finally { loadingProperty = false; } propertyDirty = true; UpdateState();
        }
        private void ResetValueChoices(bool cost)
        { loadingProperty = true; try { var combo = cost ? cboCostValue : cboParameterValue; FillChoice(combo,cost ? references.CostTable(ChoiceId(cboCostTable)) : references.ParameterTable(ChoiceId(cboParameterTable))); SetChoice(combo,0); } finally { loadingProperty = false; } propertyDirty = true; UpdateState(); }
        private void AddProperty()
        { string text = RequestText("Item property ID from itempropdef.2da","0"); if (text == null) return; int id = Int32.Parse(text,CultureInfo.InvariantCulture),index = -1; Edit("Add property",m => index = ItemEditing.AddProperty(m,references.NewProperty(id))); SelectProperty(index); }
        private void RemoveProperty() { if (propertyIndex < 0) return; if (ConfirmAction("Remove the selected property?")) Edit("Remove property",m => ItemEditing.RemoveProperty(m,propertyIndex)); }
        private void DuplicateProperty() { if (propertyIndex < 0) return; int index = -1; Edit("Duplicate property",m => index = ItemEditing.DuplicateProperty(m,propertyIndex)); SelectProperty(index); }
        private void MoveProperty(int delta) { int target = propertyIndex + delta; if (propertyIndex < 0 || target < 0 || target >= lvwProperties.Items.Count) return; int from = propertyIndex; Edit("Move property",m => ItemEditing.MoveProperty(m,from,target)); SelectProperty(target); }
    }
}
