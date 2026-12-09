// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Linq;
using System.Windows.Forms;
using Odyssey.Classes.Systems.Editor.Creatures;
using Odyssey.Classes.Systems.Editor.Dialogue;
using Odyssey.Classes.Systems.Editor.Merchants;
using Odyssey.Classes.Systems.FileFormats;

namespace OdysseyDesktop.Forms.EditorMenu
{
    public partial class OdysseyMerchantEditorForm
    {
        private int inventoryIndex = -1;
        private bool inventoryDirty,loadingInventory;
        private void InitializeInventoryAndScripts()
        {
            lvwInventory.MultiSelect = false; lvwInventory.HideSelection = false; colInventoryValue.Text = "Stored UTI Cost"; ttpEditor.SetToolTip(lvwInventory,"Cost is the item template's stored UTI value, not a calculated in-game price.");
            txtItemResRef.TextChanged += InventoryChanged; chkInfiniteStock.CheckedChanged += InventoryChanged;
            lvwInventory.SelectedIndexChanged += delegate { if (rendering || loadingInventory || lvwInventory.SelectedItems.Count != 1) return; int next = (int)lvwInventory.SelectedItems[0].Tag; if (next == inventoryIndex) return; try { CommitPending(); LoadInventoryDraft(next); } catch (Exception error) { SelectInventory(inventoryIndex); Report(error); } UpdateState(); };
            Wire(AddInventory,tsbAddItem,mnuAddItem); Wire(() => { if (inventoryIndex >= 0 && ConfirmAction("Remove the selected stock record?")) Edit("Remove stock",m => MerchantEditing.RemoveItem(m,inventoryIndex)); },tsbRemoveItem,mnuRemoveItem);
            Wire(() => { if (inventoryIndex < 0) return; Edit("Duplicate stock",m => MerchantEditing.DuplicateItem(m,inventoryIndex)); SelectInventory(MerchantEditing.Inventory(Document.Model).Length-1); },tsbDuplicateItem,mnuDuplicateItem);
            Wire(() => MoveInventory(-1),tsbMoveUp); Wire(() => MoveInventory(1),tsbMoveDown); Wire(() => { if (ConfirmAction("Remove all stock records? This keeps merchant identity, prices and scripts.")) Edit("Clear stock",MerchantEditing.ClearInventory); },tsbClearInventory);
            Wire(OpenInventoryItem,tsbOpenItem,mnuOpenItem); Wire(EditInventoryEntry,mnuEditItem); lvwInventory.DoubleClick += delegate { Run(EditInventoryEntry); }; Wire(ValidateResource,tsbValidateInventory);
            btnApplyItem.Click += delegate { Run(() => { CommitPending(); RefreshDocument(); }); }; btnRevertItem.Click += delegate { Run(() => LoadInventoryDraft(inventoryIndex)); }; btnBrowseItem.Click += delegate { Run(() => { string name = RequestText("Item ResRef, without .uti",txtItemResRef.Text); if (name != null) txtItemResRef.Text = name; }); }; btnEditItem.Click += delegate { Run(OpenInventoryItem); };
            dgvScripts.AllowUserToAddRows = dgvScripts.AllowUserToDeleteRows = false; colScriptEvent.ReadOnly = colScriptField.ReadOnly = colScriptStatus.ReadOnly = true; dgvScripts.CellValueChanged += delegate { if (!rendering) MarkPending(dgvScripts,EventArgs.Empty); };
            Wire(() => { RequireWritable(); CommitPending(); string value = RequestText("OnOpenStore script ResRef, without extension",DialogueGraph.Get(Document.Model,0,"OnOpenStore","")); if (value != null) Edit("Assign store script",m => MerchantEditing.Set(m,"OnOpenStore",GFFField.GFF_CResRef,value)); },tsbAssignScript);
            Wire(() => Edit("Clear store script",m => MerchantEditing.Set(m,"OnOpenStore",GFFField.GFF_CResRef,"")),tsbClearScript);
            Wire(() => { CommitPending(); string name = DialogueGraph.Get(Document.Model,0,"OnOpenStore",""); if (name.Length == 0) throw new InvalidOperationException("Assign a store-open script first."); OpenRelated(name + (Resolve(name + ".nss") == null ? ".ncs" : ".nss")); },tsbEditScript);
        }
        private void InventoryChanged(object sender,EventArgs e) { if (!rendering && !loadingInventory && Writable && inventoryIndex >= 0) { inventoryDirty = true; UpdateState(); } }
        private void LoadInventoryAndScripts()
        {
            int selected = inventoryIndex; lvwInventory.Items.Clear(); int[] entries = MerchantEditing.Inventory(Document.Model);
            for (int i = 0; i < entries.Length; i++) { string resref = DialogueGraph.Get(Document.Model,entries[i],"InventoryRes",""); var info = InspectItem(resref); lvwInventory.Items.Add(new ListViewItem(new[] { i.ToString(),resref,info.Name,CreatureEditing.Number(Document.Model,entries[i],"Infinite") == 0 ? "No" : "Yes",info.Cost,info.Status }) { Tag = i }); }
            inventoryIndex = selected >= entries.Length ? entries.Length-1 : selected; if (inventoryIndex >= 0) lvwInventory.Items[inventoryIndex].Selected = true; LoadInventoryDraft(inventoryIndex);
            string script = DialogueGraph.Get(Document.Model,0,"OnOpenStore",""); string status = "Unassigned"; if (script.Length > 0) try { status = Resolve(script + ".ncs") == null ? "NCS not found in current context" : "Compiled resource found"; } catch (Exception error) { status = error.Message; } dgvScripts.Rows.Clear(); dgvScripts.Rows.Add("Store opened","OnOpenStore",script,status);
        }
        private void ClearItemPreview() { var image = picItem.Image; picItem.Image = null; image?.Dispose(); ttpEditor.SetToolTip(picItem,""); }
        private void LoadInventoryDraft(int index)
        {
            inventoryIndex = index; inventoryDirty = false; loadingInventory = true; ClearItemPreview();
            try { int[] items = MerchantEditing.Inventory(Document.Model); if (index < 0 || index >= items.Length) { inventoryIndex = -1; txtItemResRef.Text = txtItemName.Text = ""; chkInfiniteStock.Checked = false; prgItem.SelectedObject = null; return; } int s = items[index]; txtItemResRef.Text = DialogueGraph.Get(Document.Model,s,"InventoryRes",""); chkInfiniteStock.Checked = CreatureEditing.Number(Document.Model,s,"Infinite") != 0; txtItemName.Text = InspectItem(txtItemResRef.Text).Name; prgItem.SelectedObject = PropertyView(s); LoadItemIcon(txtItemResRef.Text); }
            finally { loadingInventory = false; UpdateState(); }
        }
        private void SelectInventory(int index) { loadingInventory = true; try { foreach (ListViewItem item in lvwInventory.Items) item.Selected = (int)item.Tag == index; } finally { loadingInventory = false; } if (inventoryIndex != index) LoadInventoryDraft(index); UpdateState(); }
        private void AddInventory() { string name = RequestText("Item ResRef, without .uti",""); if (name == null) return; Edit("Add stock",m => MerchantEditing.AddItem(m,name)); SelectInventory(MerchantEditing.Inventory(Document.Model).Length-1); }
        private void MoveInventory(int delta) { int target = inventoryIndex+delta; if (inventoryIndex < 0 || target < 0 || target >= lvwInventory.Items.Count) return; int source = inventoryIndex; Edit("Move stock",m => MerchantEditing.MoveItem(m,source,target)); SelectInventory(target); }
        private void EditInventoryEntry() { if (inventoryIndex < 0) return; tabEditor.SelectedTab = tpgItemProperties; txtItemResRef.Focus(); }
        private void OpenInventoryItem() { CommitPending(); if (inventoryIndex >= 0) OpenRelated(DialogueGraph.Get(Document.Model,MerchantEditing.Inventory(Document.Model)[inventoryIndex],"InventoryRes","") + ".uti"); }
    }
}
