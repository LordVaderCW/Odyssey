// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Odyssey.Classes.Systems.Dialogue;
using Odyssey.Classes.Systems.Editor.Creatures;
using Odyssey.Classes.Systems.Editor.Dialogue;
using Odyssey.Classes.Systems.Editor.TwoDA;
using Odyssey.Classes.Systems.FileFormats;

namespace Odyssey.Classes.Systems.Editor.Items
{
    /// <summary>Resolved standalone item resources. Equipped armor appearance requires a creature context.</summary>
    public sealed class ItemAppearance
    {
        /// <summary>Model resource without extension, or empty if no standalone model was found.</summary>
        public string Model { get; internal set; }
        /// <summary>Actual icon filename including TPC/TGA extension, or empty when absent.</summary>
        public string Icon { get; internal set; }
        /// <summary>Resource lookup and appearance limitations.</summary>
        public IList<string> Warnings { get; internal set; }
    }
    /// <summary>Item definition tables, localized names and explicit resource references. Borrows the resolver/TLK and owns cached tables.</summary>
    public sealed class ItemReferences : IDisposable
    {
        private readonly CreatureReferences definitions;
        private readonly Func<string,byte[]> resolver;
        private readonly int game;
        /// <summary>Creates a context using flat resource filenames, such as baseitems.2da. Return null for missing resources.</summary>
        public ItemReferences(int gameIndex,Func<string,byte[]> resolve,clsDialogTlk talkTable = null)
        { game = gameIndex; resolver = resolve ?? delegate { return null; }; definitions = new CreatureReferences(gameIndex,resolver,talkTable); }
        /// <summary>Reads a cell by numeric row label, preserving sparse and custom IDs.</summary>
        public string Cell(string table,int id,string column) { return definitions.Cell(table,id,column); }
        /// <summary>Lists numeric row labels and readable names without changing IDs.</summary>
        public IList<CreatureTableOption> Choices(string table,string column = "name",bool localized = true) { return definitions.Choices(table,column,localized); }
        /// <summary>Resolves a definition name, retaining an explicit unresolved ID when absent.</summary>
        public string Name(string table,int id,string column = "name",bool localized = true) { return definitions.Name(table,id,column,localized); }
        /// <summary>Resolves inline or TLK text without modifying its translations.</summary>
        public string Localized(GFFExoLocString value) { return definitions.Localized(value); }
        /// <summary>Resolves a TLK index or returns literal text.</summary>
        public string Text(string value) { return definitions.Text(value); }
        /// <summary>Returns stored baseitems cells for inspection, not calculated combat or merchant statistics.</summary>
        public IDictionary<string,string> BaseStatistics(int id)
        {
            var result = new Dictionary<string,string>(); byte[] bytes = resolver("baseitems.2da"); if (bytes == null) return result;
            using (var doc = TwoDaDocument.Load(bytes,"baseitems.2da",game,true)) foreach (System.Data.DataColumn column in doc.Editor.Table.Columns.Cast<System.Data.DataColumn>().Skip(1)) result[column.ColumnName] = Cell("baseitems",id,column.ColumnName);
            return result;
        }
        /// <summary>Subtype table named by itempropdef, if any.</summary>
        public string SubtypeTable(int property) { return Cell("itempropdef",property,"subtyperesref"); }
        /// <summary>Value table named by an iprp_costtable row.</summary>
        public string CostTable(int id) { return id <= 0 ? "" : Cell("iprp_costtable",id,"name"); }
        /// <summary>Value table named by an iprp_paramtable row.</summary>
        public string ParameterTable(int id) { return id == 255 || id < 0 ? "" : Cell("iprp_paramtable",id,"tableresref"); }
        /// <summary>Creates the default selection for a property using its definition and optional subtype overrides.</summary>
        public UTIItemProperty NewProperty(int property,int subtype = 0)
        {
            int cost,param; string value = Cell("itempropdef",property,"costtableresref"); if (!Int32.TryParse(value,out cost)) cost = 0;
            value = Cell("itempropdef",property,"param1resref"); if (String.IsNullOrEmpty(value)) value = Cell(SubtypeTable(property),subtype,"param1resref"); if (!Int32.TryParse(value,out param)) param = 255;
            int param2; value = Cell("itempropdef",property,"param2resref"); if (String.IsNullOrEmpty(value)) value = Cell(SubtypeTable(property),subtype,"param2resref"); if (!Int32.TryParse(value,out param2)) param2 = -1;
            return new UTIItemProperty { PropertyID = property,SubtypeID = subtype,CostTableID = cost,CostValueID = 0,Param1ID = param,Param1ValueID = 0,Param2ID = param2,Param2ValueID = param2 < 0 ? -1 : 0,ChanceAppear = 100 };
        }
        /// <summary>Resolves the item icon and standalone model using baseitems and existing resources. Does not invent an equipped armor model or texture.</summary>
        public ItemAppearance Appearance(clsGFF item)
        {
            ItemEditing.RequireItem(item); int id = Number(item,"BaseItem",0), model = Number(item,"ModelVariation",0), texture = Number(item,"TextureVar",0);
            string itemClass = Cell("baseitems",id,"itemclass"); var warnings = new List<string>(); var result = new ItemAppearance { Model = "",Icon = "",Warnings = warnings.AsReadOnly() };
            if (itemClass.Length == 0) { warnings.Add("Base item " + id + " could not be resolved. Supply baseitems.2da or configure the selected game."); return result; }
            int variation = model == 0 ? texture : model; if (variation == 0) variation = 1;
            string requestedIcon = "i" + itemClass + "_" + variation.ToString("D3",CultureInfo.InvariantCulture); result.Icon = Texture(requestedIcon);
            if (result.Icon.Length == 0) { result.Icon = Texture(Cell("baseitems",id,"defaulticon")); warnings.Add("Icon " + requestedIcon + " was not found." + (result.Icon.Length == 0 ? " The default icon is also unavailable." : " Showing the base item's default icon.")); }
            string requestedModel = itemClass + "_" + model.ToString("D3",CultureInfo.InvariantCulture);
            if (model > 0 && resolver(requestedModel + ".mdl") != null) result.Model = requestedModel;
            else { string fallback = Cell("baseitems",id,"defaultmodel"); if (fallback.Length > 0 && resolver(fallback + ".mdl") != null) { result.Model = fallback; if (model > 0) warnings.Add("Model " + requestedModel + " was not found. Showing the base item's default model " + fallback + "."); } else warnings.Add("No standalone model was found for this item. Equipped armor/body appearance must be inspected on a creature."); }
            return result;
        }
        private string Texture(string name) { if (String.IsNullOrEmpty(name)) return ""; foreach (string extension in new[] { ".tpc",".tga" }) if (resolver(name + extension) != null) return name + extension; return ""; }
        private static int Number(clsGFF item,string name,int fallback) { int value; return Int32.TryParse(DialogueGraph.Get(item,0,name,""),out value) ? value : fallback; }
        /// <summary>Checks explicit definition IDs, dependent property tables and upgrade rows. Does not simulate conditional effects or combat.</summary>
        public IList<string> Validate(clsGFF item)
        {
            var result = new List<string>(ItemEditing.Validate(item)); Check(result,"Base item","baseitems",Number(item,"BaseItem",-1));
            for (int i = 0; i < ItemEditing.Properties(item).Length; i++) {
                var p = ItemEditing.ReadProperty(item,i); string prefix = "Property " + i;
                Check(result,prefix,"itempropdef",p.PropertyID); string subtype = SubtypeTable(p.PropertyID); if (subtype.Length > 0) Check(result,prefix + " subtype",subtype,p.SubtypeID);
                Check(result,prefix + " cost table","iprp_costtable",p.CostTableID); string cost = CostTable(p.CostTableID); if (cost.Length > 0) Check(result,prefix + " cost value",cost,p.CostValueID);
                if (p.Param1ID >= 0 && p.Param1ID != 255) { Check(result,prefix + " parameter table","iprp_paramtable",p.Param1ID); string table = ParameterTable(p.Param1ID); if (table.Length > 0) Check(result,prefix + " parameter value",table,p.Param1ValueID); }
                if (p.Param2ID >= 0 && p.Param2ID != 255) { Check(result,prefix + " second parameter table","iprp_paramtable",p.Param2ID); string table = ParameterTable(p.Param2ID); if (table.Length > 0) Check(result,prefix + " second parameter value",table,p.Param2ValueID); }
                if (p.UpgradeID >= 0) Check(result,prefix + " upgrade","upgrade",p.UpgradeID);
            }
            result.AddRange(definitions.Problems); return result.AsReadOnly();
        }
        private void Check(List<string> result,string field,string table,int id) { if (!Choices(table).Any(c => c.ID == id)) result.Add(field + ": row " + id + " could not be found in " + table + ".2da. Supply the matching game/mod table or correct this ID."); }
        /// <summary>Releases definition table caches.</summary>
        public void Dispose() { definitions.Dispose(); }
    }
}
