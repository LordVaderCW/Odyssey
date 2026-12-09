// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Odyssey.Classes.Systems.Editor.Creatures;
using Odyssey.Classes.Systems.Editor.Dialogue;
using Odyssey.Classes.Systems.Editor.Merchants;
using Odyssey.Classes.Systems.FileFormats;
using OdysseyDesktop.Services;

namespace OdysseyDesktop.Forms.EditorMenu
{
    public partial class OdysseyMerchantEditorForm
    {
        private sealed class Binding { public Control Control; public string Name; public GFFField Type; public string Baseline; }
        private readonly List<Binding> fields = new List<Binding>();
        private readonly HashSet<Control> pending = new HashSet<Control>();
        private bool committing;
        private string nameBaseline;
        private int tradeBaseline;
        private void InitializeFields()
        {
            Bind(txtTag,"Tag",GFFField.GFF_CExoString); Bind(txtResRef,"ResRef",GFFField.GFF_CResRef); Bind(rtbComments,"Comment",GFFField.GFF_CExoString); Bind(nudMarkup,"MarkUp",GFFField.GFF_int); Bind(nudMarkdown,"MarkDown",GFFField.GFF_int);
            nudMarkup.Minimum = nudMarkdown.Minimum = Int32.MinValue; nudMarkup.Maximum = nudMarkdown.Maximum = Int32.MaxValue;
            cboStoreMode.Items.Clear(); cboStoreMode.Items.AddRange(new object[] { "No trading","Buys from player only","Sells to player only","Buys from and sells to player" }); cboStoreMode.SelectedIndexChanged += MarkPending; cboStoreMode.Leave += CommitOnLeave; txtName.TextChanged += MarkPending; txtName.Leave += CommitOnLeave;
            btnLocalisedName.Click += delegate { Run(EditLocalized); }; btnCalculatePrice.Click += delegate { Run(() => { CommitPending(); CalculatePrice(); }); }; nudBaseValue.ValueChanged += delegate { if (!rendering) Run(CalculatePrice); };
            grpPricePreview.Text = "Percentage-only estimate"; lblBaseValue.Text = "Assumed base value:"; lblPurchasePrice.Text = "Player pays (estimate):"; lblSalePrice.Text = "Player gets (estimate):";
            var note = new Label { AutoSize = false,Left = 12,Top = 196,Width = 375,Height = 50,Text = "Uses only the entered base value and percentages. Scripts, item properties and character modifiers can change in-game prices." }; grpPricePreview.Height = 255; grpPricePreview.Controls.Add(note);
            ttpEditor.SetToolTip(nudMarkup,"Price estimate: base × (1 + MarkUp / 100). Stored signed 32-bit value."); ttpEditor.SetToolTip(nudMarkdown,"Price estimate: base × (1 − MarkDown / 100). Stored signed 32-bit value."); ttpEditor.SetToolTip(cboStoreMode,"Edits only the two trade bits. Reserved BuySellFlag bits are retained.");
        }
        private void Bind(Control control,string name,GFFField type)
        { fields.Add(new Binding { Control = control,Name = name,Type = type }); if (control is NumericUpDown) ((NumericUpDown)control).ValueChanged += MarkPending; else control.TextChanged += MarkPending; control.Leave += CommitOnLeave; }
        private void MarkPending(object sender,EventArgs e) { if (!rendering && Writable) { pending.Add((Control)sender); UpdateState(); } }
        private void CommitOnLeave(object sender,EventArgs e) { if (!rendering && pending.Contains((Control)sender)) Run(() => { CommitPending(); RefreshDocument(); }); }
        private static string ControlValue(Control control) => control is NumericUpDown ? ((NumericUpDown)control).Value.ToString(CultureInfo.InvariantCulture) : control.Text;
        private GFFExoLocString LocalizedName() { var field = DialogueGraph.Field(Document.Model,0,"LocName"); return field == null ? new GFFExoLocString("",0) : (GFFExoLocString)field.value; }
        private void LoadFields()
        {
            pending.Clear(); foreach (var binding in fields) { string text = DialogueGraph.Get(Document.Model,0,binding.Name,binding.Control is NumericUpDown ? "0" : ""); if (binding.Control is NumericUpDown) { decimal number; if (!Decimal.TryParse(text,NumberStyles.Integer,CultureInfo.InvariantCulture,out number)) number = 0; var control = (NumericUpDown)binding.Control; control.Value = Math.Max(control.Minimum,Math.Min(control.Maximum,number)); } else binding.Control.Text = text; binding.Baseline = ControlValue(binding.Control); }
            txtName.Text = nameBaseline = references.Localized(LocalizedName()); cboStoreMode.SelectedIndex = tradeBaseline = CreatureEditing.Number(Document.Model,0,"BuySellFlag") & 3;
            prgStore.SelectedObject = new GffPropertyView(() => Document.Model,0,new[] { new GffPropertySpec("BuySellFlag",GFFField.GFF_byte,"0"),new GffPropertySpec("ID",GFFField.GFF_byte,"5") },Setter(0)); prgAdvanced.SelectedObject = PropertyView(0); CalculatePrice();
        }
        private Action<string,GFFField,string> Setter(int structure) => !Writable ? null : (Action<string,GFFField,string>)((name,type,text) => Edit("Set " + name,m => DialogueGraph.Set(m,structure,name,type,text)));
        private GffPropertyView PropertyView(int structure) => GffPropertyView.Scalars(() => Document.Model,structure,Setter(structure));
        private void CommitPending()
        {
            if (Document == null || committing) return; committing = true;
            try { dgvScripts.EndEdit(); if (pending.Count == 0 && !inventoryDirty) return; RequireWritable(); var changes = fields.Where(f => pending.Contains(f.Control) && ControlValue(f.Control) != f.Baseline).Select(f => Tuple.Create(f,ControlValue(f.Control))).ToArray(); bool nameChanged = pending.Contains(txtName) && txtName.Text != nameBaseline,tradeChanged = pending.Contains(cboStoreMode) && cboStoreMode.SelectedIndex != tradeBaseline;
                string script = dgvScripts.Rows.Count == 0 ? "" : Convert.ToString(dgvScripts.Rows[0].Cells[colScriptResRef.Index].Value); bool scriptChanged = pending.Contains(dgvScripts) && script != DialogueGraph.Get(Document.Model,0,"OnOpenStore",""); if (scriptChanged) clsDialogTlkEditor.ValidateSoundResRef(script); if (tradeChanged && cboStoreMode.SelectedIndex < 0) throw new ArgumentException("Choose a trade mode.");
                bool itemChanged = inventoryDirty; string item = txtItemResRef.Text; bool infinite = chkInfiniteStock.Checked; if (itemChanged) { clsDialogTlkEditor.ValidateSoundResRef(item); if (item.Length == 0) throw new ArgumentException("Enter an item ResRef."); }
                if (changes.Length > 0 || nameChanged || tradeChanged || scriptChanged || itemChanged) { Document.Apply(m => { foreach (var change in changes) MerchantEditing.Set(m,change.Item1.Name,change.Item1.Type,change.Item2); if (nameChanged) { var entries = (LocalizedName().subStringArr ?? new object[0]).Cast<GFFExoLocSubString>().ToArray(); int id = entries.Any(e => e.StringID == 0) ? 0 : entries.Length == 0 ? 0 : entries[0].StringID; CreatureEditing.SetInlineText(m,"LocName",id,txtName.Text); } if (tradeChanged) MerchantEditing.SetTradeMode(m,(MerchantTradeMode)cboStoreMode.SelectedIndex); if (scriptChanged) MerchantEditing.Set(m,"OnOpenStore",GFFField.GFF_CResRef,script); if (itemChanged) MerchantEditing.UpdateItem(m,inventoryIndex,item,infinite); }); lvwHistory.Items.Add(new ListViewItem(new[] { DateTime.Now.ToString("HH:mm:ss"),"Merchant fields / stock","Previous state in Undo","Committed" })); }
                pending.Clear(); inventoryDirty = false; foreach (var field in fields) field.Baseline = ControlValue(field.Control); nameBaseline = txtName.Text; tradeBaseline = cboStoreMode.SelectedIndex;
            } finally { committing = false; }
        }
        private void EditLocalized()
        { RequireWritable(); CommitPending(); var copy = new clsGFF(Document.GetBytes(),Game,false); var field = DialogueGraph.Field(copy,0,"LocName"); var value = RequestLocalizations(field == null ? new GFFExoLocString("",0) : (GFFExoLocString)field.value); if (value != null) Edit("Edit name translations",m => m.SetOrAddStructureField(m.RootStructure,"LocName",GFFField.GFF_CExoLocString,value)); }
        private void CalculatePrice()
        { if (Document == null) return; var result = MerchantPriceEstimate.Calculate((uint)nudBaseValue.Value,(int)nudMarkup.Value,(int)nudMarkdown.Value,(byte)(cboStoreMode.SelectedIndex < 0 ? 0 : cboStoreMode.SelectedIndex)); txtPurchasePrice.Text = result.PlayerPurchase.HasValue ? result.PlayerPurchase.Value.ToString("0",CultureInfo.InvariantCulture) : "Merchant does not sell"; txtSalePrice.Text = result.PlayerSale.HasValue ? result.PlayerSale.Value.ToString("0",CultureInfo.InvariantCulture) : "Merchant does not buy"; }
    }
}
