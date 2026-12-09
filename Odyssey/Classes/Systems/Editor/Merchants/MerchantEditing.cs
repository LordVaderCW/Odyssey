// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Odyssey.Classes.Systems.Editor.Creatures;
using Odyssey.Classes.Systems.Editor.Dialogue;
using Odyssey.Classes.Systems.Editor.GFF;
using Odyssey.Classes.Systems.FileFormats;

namespace Odyssey.Classes.Systems.Editor.Merchants
{
    /// <summary>UTM transactions that retain complete inventory records, localized names and unknown fields.</summary>
    public static class MerchantEditing
    {
        /// <summary>Creates a merchant with both trade directions, zero percentage adjustments and an empty inventory.</summary>
        public static GffDocument Create(string name,int game)
        {
            if (game < -1 || game > 1) throw new ArgumentOutOfRangeException("game"); if (String.IsNullOrEmpty(name) || Path.GetFileName(name) != name || !Path.GetExtension(name).Equals(".utm",StringComparison.OrdinalIgnoreCase)) throw new ArgumentException("Specify a flat .utm filename.","name");
            var model = new clsGFF(game); Set(model,"ResRef",GFFField.GFF_CResRef,Path.GetFileNameWithoutExtension(name)); Set(model,"Tag",GFFField.GFF_CExoString,Path.GetFileNameWithoutExtension(name)); Set(model,"Comment",GFFField.GFF_CExoString,""); Set(model,"OnOpenStore",GFFField.GFF_CResRef,"");
            Set(model,"MarkUp",GFFField.GFF_int,"0"); Set(model,"MarkDown",GFFField.GFF_int,"0"); Set(model,"BuySellFlag",GFFField.GFF_byte,"3"); Set(model,"ID",GFFField.GFF_byte,"5"); model.AddFieldToStructure(model.RootStructure,"LocName",GFFField.GFF_CExoLocString,new GFFExoLocString { StringRef = -1,subStringArr = new object[0],StringCount = 0 }); DialogueGraph.List(model,0,"ItemList",true); model.RebuildListRegistry(); return GffDocument.Load(model.ToByteArray("UTM",false),name,game,false);
        }
        /// <summary>Checks kind, localized name and list structure before replacing an open editor document.</summary>
        public static void RequireMerchant(clsGFF model)
        { if (model == null || model.FileType.Trim() != "UTM") throw new InvalidDataException("This resource is not a UTM merchant template."); var name = DialogueGraph.Field(model,0,"LocName"); if (name != null && name.Type != GFFField.GFF_CExoLocString) throw new InvalidDataException("LocName must be a localized string. Inspect the malformed field in the GFF Editor."); foreach (int s in Inventory(model)) model.GetStructureAt(s); }
        /// <summary>Sets a root scalar while retaining the original field type.</summary>
        public static void Set(clsGFF model,string field,GFFField type,string value) { DialogueGraph.Set(model,0,field,type,value); }
        /// <summary>Changes the two known trade bits, preserving all reserved bits in BuySellFlag.</summary>
        public static void SetTradeMode(clsGFF model,MerchantTradeMode mode)
        { if ((byte)mode > 3) throw new ArgumentOutOfRangeException("mode"); byte stored = Byte.Parse(DialogueGraph.Get(model,0,"BuySellFlag","0"),CultureInfo.InvariantCulture); Set(model,"BuySellFlag",GFFField.GFF_byte,((stored & 252) | (byte)mode).ToString(CultureInfo.InvariantCulture)); }
        /// <summary>Inventory structure addresses in list order. Repeated references are separate stock records.</summary>
        public static int[] Inventory(clsGFF model) { return CreatureEditing.Entries(model,0,"ItemList"); }
        private static string CoordinateField(clsGFF model,int s,string axis)
        { string canonical = "Repos_Pos" + axis; var field = model.GetStructureAt(s).fields.FirstOrDefault(f => f.label.Equals(canonical,StringComparison.OrdinalIgnoreCase)); return field == null ? canonical : field.label; }
        private static int FreePosition(clsGFF model)
        { var used = new HashSet<int>(Inventory(model).Where(s => CreatureEditing.Number(model,s,CoordinateField(model,s,"Y")) == 0).Select(s => CreatureEditing.Number(model,s,CoordinateField(model,s,"X")))); for (int x = 0; x <= UInt16.MaxValue; x++) if (!used.Contains(x)) return x; throw new InvalidOperationException("No free inventory position remains in row zero."); }
        /// <summary>Adds a separate stock record at a free repository coordinate. Does not invent a quantity field.</summary>
        public static int AddItem(clsGFF model,string resref,bool infinite = false)
        {
            ValidateResRef(resref); int position = FreePosition(model),count = Inventory(model).Length; if (count >= 65536) throw new InvalidOperationException("Merchant inventory exceeds 65536 records."); int s = model.AddStructure(new GFF_Struct(0,count)); DialogueGraph.List(model,0,"ItemList",true).structIndices.Add(s);
            DialogueGraph.Set(model,s,"InventoryRes",GFFField.GFF_CResRef,resref); DialogueGraph.Set(model,s,"Infinite",GFFField.GFF_byte,infinite ? "1" : "0"); DialogueGraph.Set(model,s,"Repos_PosX",GFFField.GFF_word,position.ToString(CultureInfo.InvariantCulture)); DialogueGraph.Set(model,s,"Repos_PosY",GFFField.GFF_word,"0"); model.RebuildListRegistry(); return s;
        }
        private static void ValidateResRef(string resref) { clsDialogTlkEditor.ValidateSoundResRef(resref); if (String.IsNullOrEmpty(resref)) throw new ArgumentException("Enter an item ResRef."); }
        /// <summary>Changes only the item reference and Infinite flag. Untouched absent flags remain absent.</summary>
        public static void UpdateItem(clsGFF model,int index,string resref,bool infinite)
        {
            ValidateResRef(resref); int[] entries = Inventory(model); if (index < 0 || index >= entries.Length) throw new ArgumentOutOfRangeException("index"); int s = entries[index]; DialogueGraph.Set(model,s,"InventoryRes",GFFField.GFF_CResRef,resref); if ((CreatureEditing.Number(model,s,"Infinite") != 0) != infinite) DialogueGraph.Set(model,s,"Infinite",GFFField.GFF_byte,infinite ? "1" : "0");
        }
        /// <summary>Deep-copies complete stock data to a free coordinate, retaining existing coordinate-label casing.</summary>
        public static int DuplicateItem(clsGFF model,int index)
        {
            int[] entries = Inventory(model); if (index < 0 || index >= entries.Length || entries.Length >= 65536) throw new ArgumentOutOfRangeException("index"); int position = FreePosition(model); int copy = Convert.ToInt32(GffValues.CloneField(model,model,new GFF_Field(GFFField.GFF_Struct,"Item",entries[index])).value); model.GetStructureAt(copy).type = entries.Length; DialogueGraph.List(model,0,"ItemList",true).structIndices.Add(copy);
            DialogueGraph.Set(model,copy,CoordinateField(model,copy,"X"),GFFField.GFF_word,position.ToString(CultureInfo.InvariantCulture)); DialogueGraph.Set(model,copy,CoordinateField(model,copy,"Y"),GFFField.GFF_word,"0"); model.RebuildListRegistry(); return copy;
        }
        /// <summary>Removes one stock membership without rebuilding other records.</summary>
        public static void RemoveItem(clsGFF model,int index) { CreatureEditing.Remove(model,0,"ItemList",index); }
        /// <summary>Moves a complete stock record without changing its fields.</summary>
        public static void MoveItem(clsGFF model,int from,int to) { CreatureEditing.Move(model,0,"ItemList",from,to); }
        /// <summary>Clears stock memberships while retaining unrelated merchant fields.</summary>
        public static void ClearInventory(clsGFF model) { CreatureEditing.Clear(model,0,"ItemList"); }
        /// <summary>Reports stored-value review points. Does not run scripts or simulate in-game prices.</summary>
        public static IList<string> Validate(clsGFF model)
        {
            RequireMerchant(model); var issues = new List<string>(); int flags = CreatureEditing.Number(model,0,"BuySellFlag"); if ((flags & 3) == 0) issues.Add("Neither trade direction is enabled. The merchant cannot buy from or sell to the player through these flags."); if ((flags & ~3) != 0) issues.Add("BuySellFlag contains reserved bits. They are preserved; review the raw value in Store Configuration.");
            int up = CreatureEditing.Number(model,0,"MarkUp"),down = CreatureEditing.Number(model,0,"MarkDown"); if (up < -100 || down > 100) issues.Add("The percentage-only price estimate reaches zero for at least one direction. Review MarkUp and MarkDown."); if (Inventory(model).Length > 0 && (flags & 2) == 0) issues.Add("Stock records exist but selling to the player is disabled.");
            foreach (string field in new[] { "ResRef","OnOpenStore" }) try { clsDialogTlkEditor.ValidateSoundResRef(DialogueGraph.Get(model,0,field,"")); } catch (ArgumentException) { issues.Add(field + " needs a valid resource reference of at most 16 characters."); }
            int[] entries = Inventory(model); for (int i = 0; i < entries.Length; i++) try { ValidateResRef(DialogueGraph.Get(model,entries[i],"InventoryRes","")); } catch (ArgumentException) { issues.Add("Inventory record " + i + " needs a valid item reference."); } return issues.AsReadOnly();
        }
    }
    /// <summary>Percentage-only authoring estimate. Excludes scripts, character modifiers, item property valuation and engine rounding.</summary>
    public sealed class MerchantPriceEstimate
    {
        /// <summary>Player's estimated purchase amount, or null when the merchant cannot sell.</summary>
        public decimal? PlayerPurchase { get; private set; }
        /// <summary>Player's estimated sale amount, or null when the merchant cannot buy.</summary>
        public decimal? PlayerSale { get; private set; }
        /// <summary>Calculates base*(1+markup/100) and base*(1-markdown/100), clamped at zero and rounded to whole credits away from midpoint zero. Supports the full DWORD base-value range.</summary>
        public static MerchantPriceEstimate Calculate(uint baseValue,int markUp,int markDown,byte tradeFlags)
        {
            return new MerchantPriceEstimate { PlayerPurchase = (tradeFlags & 2) == 0 ? (decimal?)null : Decimal.Round(Math.Max(0M,baseValue*(1M+markUp/100M)),0,MidpointRounding.AwayFromZero),PlayerSale = (tradeFlags & 1) == 0 ? (decimal?)null : Decimal.Round(Math.Max(0M,baseValue*(1M-markDown/100M)),0,MidpointRounding.AwayFromZero) };
        }
    }
}
