// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Odyssey.Classes.Systems.Dialogue;
using Odyssey.Classes.Systems.Editor.Creatures;
using Odyssey.Classes.Systems.Editor.Dialogue;
using Odyssey.Classes.Systems.Editor.Items;
using Odyssey.Classes.Systems.Editor.Merchants;
using Odyssey.Classes.Systems.Editor.Textures;
using Odyssey.Classes.Systems.FileFormats;
using OdysseyDesktop.Services;

namespace OdysseyDesktop.Forms.EditorMenu
{
    public partial class OdysseyMerchantEditorForm
    {
        private sealed class StockInfo { public string Name,Cost,Status; }
        private CreatureReferences references;
        private ItemReferences itemReferences;
        private clsDialogTlk talkTable;
        private readonly Dictionary<string,byte[]> resourceCache = new Dictionary<string,byte[]>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string,StockInfo> stockCache = new Dictionary<string,StockInfo>(StringComparer.OrdinalIgnoreCase);
        public Action<string,byte[],int> OpenReferenceEditor { get; set; }
        private void InitializeReferences()
        { OpenReferenceEditor = (name,bytes,game) => EmbeddedResourceEditor.Open(this,session,name,bytes,game,true,null,Resolve); lvwDependencies.DoubleClick += delegate { if (lvwDependencies.SelectedItems.Count == 1) Run(() => OpenRelated(lvwDependencies.SelectedItems[0].Text)); }; rtbOutput.Clear(); }
        private void LoadReferences()
        {
            references?.Dispose(); itemReferences?.Dispose(); talkTable?.Dispose(); talkTable = null; resourceCache.Clear(); stockCache.Clear(); ClearItemPreview();
            if (session != null && Game >= 0) { string path = session.App.GetGame(Game).DialogTlkPath; if (File.Exists(path)) try { talkTable = new clsDialogTlk(path); } catch (Exception error) { Report(error); } }
            references = new CreatureReferences(Game,Resolve,talkTable); itemReferences = new ItemReferences(Game,Resolve,talkTable);
        }
        private byte[] Resolve(string name)
        {
            if (String.IsNullOrEmpty(name) || Path.GetFileName(name) != name || name.IndexOf(':') >= 0) return null; byte[] bytes; if (resourceCache.TryGetValue(name,out bytes)) return bytes; bytes = ResourceResolver?.Invoke(name);
            if (bytes == null && Document != null && !String.IsNullOrEmpty(Document.SourcePath)) { string path = Path.Combine(Path.GetDirectoryName(Document.SourcePath),name); if (File.Exists(path)) { if (new FileInfo(path).Length > 64L*1024*1024) throw new InvalidDataException(name + " exceeds the 64 MiB resource limit."); bytes = File.ReadAllBytes(path); } }
            if (bytes == null && session != null && Game >= 0 && session.App.GetGame(Game).IsAvailable) bytes = session.App.Resources.GetGameResource(Game,Path.GetFileNameWithoutExtension(name),Path.GetExtension(name).TrimStart('.'));
            if (bytes != null && bytes.Length > 64L*1024*1024) throw new InvalidDataException(name + " exceeds the 64 MiB resource limit."); if (resourceCache.Count < 2048 && resourceCache.Values.Sum(v => v == null ? 0L : v.Length) + (bytes == null ? 0L : bytes.Length) <= 128L*1024*1024) resourceCache[name] = bytes; return bytes;
        }
        private StockInfo InspectItem(string resref)
        {
            StockInfo info; if (stockCache.TryGetValue(resref,out info)) return info; info = new StockInfo { Name = "",Cost = "",Status = "Missing UTI in current context" };
            try { byte[] bytes = Resolve(resref + ".uti"); if (bytes != null) { var item = new clsGFF(bytes,Game,false); ItemEditing.RequireItem(item); var name = DialogueGraph.Field(item,0,"LocalizedName"); info.Name = name == null ? resref : references.Localized((GFFExoLocString)name.value); info.Cost = DialogueGraph.Get(item,0,"Cost","0"); info.Status = "Resolved"; } } catch (Exception error) { info.Status = error.Message; }
            if (stockCache.Count < 2048) stockCache[resref] = info; return info;
        }
        private void LoadItemIcon(string resref)
        {
            try { byte[] bytes = Resolve(resref + ".uti"); if (bytes == null) return; var item = new clsGFF(bytes,Game,false); var appearance = itemReferences.Appearance(item); if (appearance.Icon.Length == 0) { ttpEditor.SetToolTip(picItem,String.Join("\r\n",appearance.Warnings)); return; } picItem.Image = TextureCodec.Decode(Resolve(appearance.Icon),appearance.Icon).Faces[0][0].CreateBitmap(); ttpEditor.SetToolTip(picItem,appearance.Icon); }
            catch (Exception error) { ttpEditor.SetToolTip(picItem,error.Message); Report(error); }
        }
        private void RefreshOverview()
        {
            int[] items = MerchantEditing.Inventory(Document.Model); int infinite = items.Count(s => CreatureEditing.Number(Document.Model,s,"Infinite") != 0); stlItems.Text = "Stock records: " + items.Length; stlInfinite.Text = "Infinite stock: " + infinite;
            prgSummary.SelectedObject = new ReadOnlyValues(new Dictionary<string,string> { { "Resource",Document.ResourceName },{ "Name",txtName.Text },{ "Trade",cboStoreMode.Text },{ "Stock records",items.Length.ToString() },{ "Infinite records",infinite.ToString() },{ "MarkUp",nudMarkup.Value + "%" },{ "MarkDown",nudMarkdown.Value + "%" },{ "Price scope","Percentage estimate only" } });
        }
        private void OpenRelated(string name) { CommitPending(); byte[] bytes = Resolve(name); if (bytes == null) throw new FileNotFoundException("Referenced resource not found in the merchant's module, local folder or selected game: " + name); if (session == null) throw new InvalidOperationException("Bind a desktop SDK session to open related editors."); OpenReferenceEditor(name,bytes,Game); }
        private void ValidateResource()
        {
            CommitPending(); LoadReferences(); RefreshDocument(); lvwValidation.Items.Clear(); lvwDependencies.Items.Clear(); foreach (string issue in MerchantEditing.Validate(Document.Model)) lvwValidation.Items.Add(new ListViewItem(new[] { "Review","UTM","Merchant",issue }));
            var names = MerchantEditing.Inventory(Document.Model).Select(s => DialogueGraph.Get(Document.Model,s,"InventoryRes","") + ".uti").ToList(); string script = DialogueGraph.Get(Document.Model,0,"OnOpenStore",""); if (script.Length > 0) names.Add(script + ".ncs");
            foreach (string name in names.Distinct(StringComparer.OrdinalIgnoreCase)) { bool found = false; string status; try { found = Resolve(name) != null; status = found ? "Found" : "Missing from current resource context"; if (found && name.EndsWith(".uti",StringComparison.OrdinalIgnoreCase)) { status = InspectItem(Path.GetFileNameWithoutExtension(name)).Status; found = status.StartsWith("Resolved",StringComparison.Ordinal); } } catch (Exception error) { status = error.Message; } lvwDependencies.Items.Add(new ListViewItem(new[] { name,Path.GetExtension(name),"Module / local folder / selected game",status })); if (!found) lvwValidation.Items.Add(new ListViewItem(new[] { "Review","DEPENDENCY",name,status + ". Supply the matching template or correct the reference." })); }
            lvwValidation.Items.Add(new ListViewItem(new[] { "Info","SCOPE","Runtime","Stored merchant fields and explicit dependencies checked. Scripts can generate stock and change pricing; in-game behaviour is not simulated." })); stlErrors.Text = "Review: " + (lvwValidation.Items.Count-1); stlStatus.Text = "Validation complete; review fields and missing resources.";
        }
    }
}
