// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Odyssey.Classes.Systems.Editor.Creatures;
using Odyssey.Classes.Systems.Editor.Dialogue;
using Odyssey.Classes.Systems.Editor.Placeables;
using Odyssey.Classes.Systems.Editor.Text;
using Odyssey.Classes.Systems.FileFormats;
using OdysseyDesktop.Services;

namespace OdysseyDesktop.Forms.EditorMenu
{
    public partial class OdysseyPlaceableEditorForm
    {
        private int inventoryIndex = -1;
        private bool inventoryDirty,loadingInventory;
        public Action<string> OpenWorkingScript { get; set; }
        private void InitializeInventoryAndScripts()
        {
            txtItemName.ReadOnly = true; txtItemResRef.TextChanged += delegate { if (!rendering && !loadingInventory && Writable && inventoryIndex >= 0) { inventoryDirty = true; UpdateState(); } }; chkItemDroppable.CheckedChanged += delegate { if (!rendering && !loadingInventory && Writable && inventoryIndex >= 0) { inventoryDirty = true; UpdateState(); } };
            lvwInventory.SelectedIndexChanged += delegate { if (rendering || loadingInventory || lvwInventory.SelectedItems.Count != 1) return; int next = (int)lvwInventory.SelectedItems[0].Tag; if (next == inventoryIndex) return; try { CommitPending(); LoadInventoryDraft(next); } catch (Exception error) { SelectInventory(inventoryIndex); Report(error); } UpdateState(); };
            Wire(AddInventory,tsbAddItem,mnuInventoryAdd); Wire(() => { if (inventoryIndex >= 0 && ConfirmAction("Remove this inventory record?")) Edit("Remove inventory item",m => PlaceableEditing.RemoveItem(m,inventoryIndex)); },tsbRemoveItem,mnuInventoryRemove);
            Wire(() => { if (inventoryIndex < 0) return; Edit("Duplicate inventory item",m => PlaceableEditing.DuplicateItem(m,inventoryIndex)); SelectInventory(PlaceableEditing.Inventory(Document.Model).Length-1); },tsbDuplicateItem,mnuInventoryDuplicate);
            Wire(() => MoveInventory(-1),tsbMoveItemUp,mnuInventoryMoveUp); Wire(() => MoveInventory(1),tsbMoveItemDown,mnuInventoryMoveDown);
            Wire(() => { if (ConfirmAction("Remove all inventory records? HasInventory remains unchanged.")) Edit("Clear inventory",PlaceableEditing.ClearInventory); },tsbClearInventory);
            Wire(OpenInventoryItem,tsbOpenItem,mnuInventoryOpen); lvwInventory.DoubleClick += delegate { Run(OpenInventoryItem); }; Wire(() => txtItemResRef.Focus(),mnuInventoryEdit); Wire(ValidateResource,tsbValidateInventory);
            btnApplyInventoryItem.Click += delegate { Run(() => { CommitPending(); RefreshDocument(); }); }; btnRevertInventoryItem.Click += delegate { Run(() => LoadInventoryDraft(inventoryIndex)); }; btnBrowseItem.Text = "…"; btnBrowseItem.Click += delegate { Run(() => { string value = RequestText("Item ResRef, without .uti",txtItemResRef.Text); if (value != null) txtItemResRef.Text = value; }); };
            dgvScripts.AllowUserToAddRows = dgvScripts.AllowUserToDeleteRows = false; colScriptEvent.ReadOnly = colScriptField.ReadOnly = colScriptStatus.ReadOnly = true;
            dgvScripts.CellValueChanged += delegate { if (!rendering) MarkPending(dgvScripts,EventArgs.Empty); }; dgvScripts.SelectionChanged += delegate { string field = SelectedScript(); rtbScriptInformation.Text = field == null ? "Select an event." : field + ": assign a compiled NCS resource name. Create saves NSS source; compile and include its NCS before deploying. No script is executed here."; };
            Wire(() => AssignScript(false),tsbAssignScript,mnuScriptAssign); Wire(() => AssignScript(true),tsbCreateScript,mnuScriptCreate); Wire(EditScript,tsbEditScript,mnuScriptEdit);
            Wire(() => { string field = SelectedScript(); if (field != null) Edit("Clear " + field,m => PlaceableEditing.Set(m,field,GFFField.GFF_CResRef,"")); },tsbClearScript,mnuScriptClear); Wire(ValidateResource,tsbValidateScripts); Wire(() => { string field = SelectedScript(); if (field != null) Clipboard.SetText(DialogueGraph.Get(Document.Model,0,field,"")); },mnuScriptCopy);
            OpenWorkingScript = path => { using (var editor = new OdysseyScriptEditorForm()) { editor.BindSession(session); editor.LoadFile(path,false,Game); editor.ShowDialog(this); } };
        }
        private void LoadInventoryAndScripts()
        {
            int selected = inventoryIndex; lvwInventory.Items.Clear(); int[] entries = PlaceableEditing.Inventory(Document.Model);
            for (int i = 0; i < entries.Length; i++) { string resref = DialogueGraph.Get(Document.Model,entries[i],"InventoryRes",""); string name; bool found = false; try { found = Resolve(resref + ".uti") != null; name = found ? references.ItemName(resref) : "Missing template"; } catch (Exception error) { name = error.Message; } lvwInventory.Items.Add(new ListViewItem(new[] { i.ToString(),resref,name,CreatureEditing.Number(Document.Model,entries[i],"Dropable") == 0 ? "No" : "Yes",found ? "Resolved" : "Unresolved" }) { Tag = i }); }
            inventoryIndex = selected >= entries.Length ? entries.Length-1 : selected; if (inventoryIndex >= 0) lvwInventory.Items[inventoryIndex].Selected = true; LoadInventoryDraft(inventoryIndex);
            string active = SelectedScript(); dgvScripts.Rows.Clear(); foreach (string field in PlaceableEditing.ScriptFields.Where(f => f != "OnFailToOpen" || Game == 1 || DialogueGraphFieldExists(f))) { string resref = DialogueGraph.Get(Document.Model,0,field,""); int row = dgvScripts.Rows.Add(EventName(field),field,resref,resref.Length == 0 ? "Unassigned" : "Validate to check compiled resource"); dgvScripts.Rows[row].Tag = field; if (field == active) dgvScripts.CurrentCell = dgvScripts.Rows[row].Cells[colScriptResRef.Index]; }
        }
        private void LoadInventoryDraft(int index)
        {
            inventoryIndex = index; inventoryDirty = false; loadingInventory = true; try { int[] items = PlaceableEditing.Inventory(Document.Model); if (index < 0 || index >= items.Length) { inventoryIndex = -1; txtItemResRef.Text = txtItemName.Text = ""; chkItemDroppable.Checked = false; prgInventoryItem.SelectedObject = null; return; } int s = items[index]; txtItemResRef.Text = DialogueGraph.Get(Document.Model,s,"InventoryRes",""); chkItemDroppable.Checked = CreatureEditing.Number(Document.Model,s,"Dropable") != 0; try { txtItemName.Text = references.ItemName(txtItemResRef.Text); } catch (Exception error) { txtItemName.Text = error.Message; } prgInventoryItem.SelectedObject = PropertyView(s); } finally { loadingInventory = false; } UpdateState();
        }
        private void SelectInventory(int index) { loadingInventory = true; try { foreach (ListViewItem item in lvwInventory.Items) item.Selected = (int)item.Tag == index; } finally { loadingInventory = false; } if (inventoryIndex != index) LoadInventoryDraft(index); UpdateState(); }
        private void AddInventory() { string name = RequestText("Item ResRef, without .uti",""); if (name == null) return; Edit("Add inventory item",m => PlaceableEditing.AddItem(m,name)); SelectInventory(PlaceableEditing.Inventory(Document.Model).Length-1); }
        private void MoveInventory(int delta) { int target = inventoryIndex + delta; if (inventoryIndex < 0 || target < 0 || target >= lvwInventory.Items.Count) return; int source = inventoryIndex; Edit("Move inventory item",m => PlaceableEditing.MoveItem(m,source,target)); SelectInventory(target); }
        private void OpenInventoryItem() { CommitPending(); if (inventoryIndex >= 0) OpenRelated(DialogueGraph.Get(Document.Model,PlaceableEditing.Inventory(Document.Model)[inventoryIndex],"InventoryRes","") + ".uti"); }
        private string SelectedScript() => dgvScripts.CurrentRow?.Tag as string;
        private static string EventName(string field) { switch (field) { case "OnInvDisturbed": return "Inventory changed"; case "OnMeleeAttacked": return "Melee attack"; case "OnSpellCastAt": return "Force power targeted"; case "OnFailToOpen": return "Failed to open (K2)"; default: return System.Text.RegularExpressions.Regex.Replace(field.Substring(2),"([a-z])([A-Z])","$1 $2"); } }
        private void AssignScript(bool create)
        {
            RequireWritable(); CommitPending(); string field = SelectedScript(); if (field == null) return; string name = RequestText(create ? "New event script name, without extension" : "Assigned script ResRef, without extension",DialogueGraph.Get(Document.Model,0,field,"")); if (name == null) return; clsDialogTlkEditor.ValidateSoundResRef(name);
            string path = null; if (create) { if (name.Length == 0) throw new ArgumentException("Enter a script name."); if (Resolve(name + ".nss") != null || Resolve(name + ".ncs") != null) throw new IOException("That script already exists in this resource context. Choose another name or use Edit."); var source = ScriptDocument.Load(Encoding.ASCII.GetBytes("void main()\r\n{\r\n    // " + field + "\r\n}\r\n"),name + ".nss",Game,false); var request = SaveDocumentRequest.ForScript(source,null); var write = request.Write; request.Write = (output,format,open,overwrite,backup) => { Guard(output); clsDialogTlkEditor.ValidateSoundResRef(Path.GetFileNameWithoutExtension(output)); string result = write(output,format,open,overwrite,backup); path = output; return result; }; if (!RequestSaveAs(request) || path == null) return; name = Path.GetFileNameWithoutExtension(path); }
            Edit("Assign " + field,m => PlaceableEditing.Set(m,field,GFFField.GFF_CResRef,name)); if (create) { rtbOutput.AppendText("Saved NSS source: " + path + ". Compile it and include its NCS with the module before deployment.\r\n"); OpenWorkingScript(path); }
        }
        private void EditScript() { CommitPending(); string field = SelectedScript(); if (field == null) return; string name = DialogueGraph.Get(Document.Model,0,field,""); if (name.Length == 0) return; OpenRelated(name + (Resolve(name + ".nss") == null ? ".ncs" : ".nss")); }
    }
}
