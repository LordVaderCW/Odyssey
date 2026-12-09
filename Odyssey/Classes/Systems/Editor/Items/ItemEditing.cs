// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Odyssey.Classes.Systems.Editor.Dialogue;
using Odyssey.Classes.Systems.Editor.GFF;
using Odyssey.Classes.Systems.FileFormats;

namespace Odyssey.Classes.Systems.Editor.Items
{
    /// <summary>UTI transactions that preserve unknown property fields, original field types and localized text. Use inside GffDocument.Apply.</summary>
    public static class ItemEditing
    {
        /// <summary>Creates a minimal new UTI with one stack entry, identified state and standard scalar fields.</summary>
        public static GffDocument Create(string name,int game)
        {
            if (game < -1 || game > 1) throw new ArgumentOutOfRangeException("game");
            if (String.IsNullOrEmpty(name) || Path.GetFileName(name) != name || !Path.GetExtension(name).Equals(".uti",StringComparison.OrdinalIgnoreCase)) throw new ArgumentException("Specify a flat .uti resource filename.","name");
            var model = new clsGFF(game); Set(model,"TemplateResRef",GFFField.GFF_CResRef,Path.GetFileNameWithoutExtension(name)); Set(model,"Tag",GFFField.GFF_CExoString,Path.GetFileNameWithoutExtension(name)); Set(model,"BaseItem",GFFField.GFF_int,"0");
            foreach (string field in new[] { "Cost","AddCost" }) Set(model,field,GFFField.GFF_dword,"0");
            foreach (string field in new[] { "Charges","Plot","Stolen","PaletteID","BodyVariation" }) Set(model,field,GFFField.GFF_byte,"0");
            foreach (string field in new[] { "Identified","ModelVariation","TextureVar" }) Set(model,field,GFFField.GFF_byte,"1");
            Set(model,"StackSize",GFFField.GFF_word,"1"); Set(model,"Comment",GFFField.GFF_CExoString,"");
            foreach (string field in new[] { "LocalizedName","Description","DescIdentified" }) model.AddFieldToStructure(model.RootStructure,field,GFFField.GFF_CExoLocString,new GFFExoLocString { StringRef = -1,subStringArr = new object[0],StringCount = 0 });
            if (game == 1) Set(model,"UpgradeLevel",GFFField.GFF_byte,"0"); DialogueGraph.List(model,0,"PropertiesList",true); model.RebuildListRegistry();
            return GffDocument.Load(model.ToByteArray("UTI",false),name,game,false);
        }
        /// <summary>Checks the resource type and known structural fields without changing any data.</summary>
        public static void RequireItem(clsGFF model)
        {
            if (model == null || model.FileType.Trim() != "UTI") throw new InvalidDataException("This resource is not a UTI item template.");
            int baseItem; if (DialogueGraph.Field(model,0,"BaseItem") != null && !Int32.TryParse(DialogueGraph.Get(model,0,"BaseItem",""),NumberStyles.Integer,CultureInfo.InvariantCulture,out baseItem)) throw new InvalidDataException("BaseItem must contain an integer definition ID. Inspect the malformed field with the GFF Editor.");
            foreach (string name in new[] { "LocalizedName","Description","DescIdentified" }) { var field = DialogueGraph.Field(model,0,name); if (field != null && field.Type != GFFField.GFF_CExoLocString) throw new InvalidDataException(name + " must contain a localized string. Inspect the malformed field with the GFF Editor."); }
            foreach (int index in Properties(model)) model.GetStructureAt(index);
        }
        /// <summary>Sets a root scalar while retaining its original field type. Missing fields are created only when requested.</summary>
        public static void Set(clsGFF model,string name,GFFField type,string value)
        { if (name == "StackSize" && Int32.Parse(value,CultureInfo.InvariantCulture) < 1) throw new ArgumentOutOfRangeException("value","Stack size must be at least one."); if (name == "BaseItem" && Int32.Parse(value,CultureInfo.InvariantCulture) < 0) throw new ArgumentOutOfRangeException("value","Base item ID cannot be negative."); DialogueGraph.Set(model,0,name,type,value); }
        /// <summary>Returns structure addresses for property list entries.</summary>
        public static int[] Properties(clsGFF model) { return DialogueGraph.List(model,0,"PropertiesList").structIndices.Cast<object>().Select(Convert.ToInt32).ToArray(); }
        private static int Address(clsGFF model,int index) { var entries = Properties(model); if (index < 0 || index >= entries.Length) throw new ArgumentOutOfRangeException("index"); return entries[index]; }
        private static int Read(clsGFF model,int structure,string name,int fallback) { int value; return Int32.TryParse(DialogueGraph.Get(model,structure,name,""),NumberStyles.Integer,CultureInfo.InvariantCulture,out value) ? value : fallback; }
        /// <summary>Reads a property into the existing SDK selection DTO. The original structure remains in the document.</summary>
        public static UTIItemProperty ReadProperty(clsGFF model,int index)
        { int s = Address(model,index); return new UTIItemProperty { PropertyID = Read(model,s,"PropertyName",0),SubtypeID = Read(model,s,"Subtype",0),CostTableID = Read(model,s,"CostTable",0),CostValueID = Read(model,s,"CostValue",0),Param1ID = Read(model,s,"Param1",255),Param1ValueID = Read(model,s,"Param1Value",0),Param2ID = Read(model,s,"Param2",-1),Param2ValueID = Read(model,s,"Param2Value",-1),UpgradeID = Read(model,s,"UpgradeType",-1),ChanceAppear = Read(model,s,"ChanceAppear",100) }; }
        /// <summary>Adds a validated property as one new independent record; existing properties are not reconstructed.</summary>
        public static int AddProperty(clsGFF model,UTIItemProperty property)
        { if (property == null) throw new ArgumentNullException("property"); var structure = property.BuildGFFStructure(); var list = DialogueGraph.List(model,0,"PropertiesList",true); if (list.structIndices.Count >= 65536) throw new InvalidOperationException("The property list exceeds the editor's 65536-record limit."); int index = list.structIndices.Count; list.structIndices.Add(model.AddStructure(structure)); model.RebuildListRegistry(); return index; }
        private static void Write(clsGFF model,int s,string name,GFFField type,int value,int fallback)
        { if (DialogueGraph.Field(model,s,name) == null && value == fallback) return; DialogueGraph.Set(model,s,name,type,value.ToString(CultureInfo.InvariantCulture)); }
        private static void RemoveField(clsGFF model,int s,string name)
        { int index = Array.FindIndex(model.GetStructureAt(s).fields,f => f.label == name); if (index >= 0) GffEditing.RemoveField(model,s,index); }
        /// <summary>Updates known property values in place. Unknown fields and Param2 data supplied by the caller survive; -1 explicitly removes optional upgrade/Param2 fields.</summary>
        public static void UpdateProperty(clsGFF model,int index,UTIItemProperty property)
        {
            if (property == null) throw new ArgumentNullException("property"); property.Validate(); int s = Address(model,index);
            Write(model,s,"PropertyName",GFFField.GFF_word,property.PropertyID,0); Write(model,s,"Subtype",GFFField.GFF_word,property.SubtypeID,0); Write(model,s,"CostTable",GFFField.GFF_byte,property.CostTableID,0); Write(model,s,"CostValue",GFFField.GFF_word,property.CostValueID,0);
            Write(model,s,"Param1",GFFField.GFF_byte,property.Param1ID < 0 ? 255 : property.Param1ID,255); Write(model,s,"Param1Value",GFFField.GFF_byte,property.Param1ValueID < 0 ? 0 : property.Param1ValueID,0); Write(model,s,"ChanceAppear",GFFField.GFF_byte,property.ChanceAppear,100);
            if (property.Param2ID < 0) { RemoveField(model,s,"Param2"); RemoveField(model,s,"Param2Value"); } else { Write(model,s,"Param2",GFFField.GFF_byte,property.Param2ID,-1); Write(model,s,"Param2Value",GFFField.GFF_byte,property.Param2ValueID < 0 ? 0 : property.Param2ValueID,-1); }
            if (property.UpgradeID < 0) RemoveField(model,s,"UpgradeType"); else Write(model,s,"UpgradeType",GFFField.GFF_byte,property.UpgradeID,-1);
        }
        /// <summary>Duplicates a property and its entire nested data graph, preserving custom fields and structure IDs.</summary>
        public static int DuplicateProperty(clsGFF model,int index)
        { int address = Address(model,index); var list = DialogueGraph.List(model,0,"PropertiesList",true); if (list.structIndices.Count >= 65536) throw new InvalidOperationException("Too many item properties."); int copy = Convert.ToInt32(GffValues.CloneField(model,model,new GFF_Field(GFFField.GFF_Struct,"Property",address)).value); list.structIndices.Insert(index + 1,copy); model.RebuildListRegistry(); return index + 1; }
        /// <summary>Removes only the selected property's list membership. Shared referenced structures are retained.</summary>
        public static void RemoveProperty(clsGFF model,int index) { Address(model,index); DialogueGraph.List(model,0,"PropertiesList").structIndices.RemoveAt(index); model.RebuildListRegistry(); }
        /// <summary>Moves a complete property record without changing its data.</summary>
        public static void MoveProperty(clsGFF model,int from,int to) { Address(model,from); Address(model,to); var list = DialogueGraph.List(model,0,"PropertiesList").structIndices; object entry = list[from]; list.RemoveAt(from); list.Insert(to,entry); model.RebuildListRegistry(); }
        /// <summary>Removes all property memberships, retaining other item fields.</summary>
        public static void ClearProperties(clsGFF model) { DialogueGraph.List(model,0,"PropertiesList").structIndices.Clear(); model.RebuildListRegistry(); }
        /// <summary>Exports one complete property to SDK XML suitable for clipboard exchange.</summary>
        public static string CopyPropertyXml(clsGFF model,int index)
        { var copy = new clsGFF(model.GameVersionIndex); copy.AddFieldToStructure(copy.RootStructure,"ClipboardKind",GFFField.GFF_CExoString,"ItemProperty/1"); var field = GffValues.CloneField(model,copy,new GFF_Field(GFFField.GFF_Struct,"Property",Address(model,index))); copy.AddFieldToStructure(copy.RootStructure,field.label,field.Type,field.value); copy.RebuildListRegistry(); return GffInterchange.ToXml(copy,"GFF"); }
        /// <summary>Pastes a complete property from SDK clipboard XML; arbitrary GFF documents are rejected.</summary>
        public static int PastePropertyXml(clsGFF model,string xml)
        { if (xml == null || xml.Length > 16*1024*1024) throw new ArgumentException("Item property clipboard data exceeds 16 MiB."); var copy = GffInterchange.FromXml(xml,model.GameVersionIndex); var field = DialogueGraph.Field(copy,0,"Property"); if (DialogueGraph.Get(copy,0,"ClipboardKind","") != "ItemProperty/1" || field == null || field.Type != GFFField.GFF_Struct) throw new InvalidDataException("The clipboard does not contain an SDK item property."); var list = DialogueGraph.List(model,0,"PropertiesList",true); if (list.structIndices.Count >= 65536) throw new InvalidOperationException("Too many item properties."); int index = list.structIndices.Count; list.structIndices.Add(Convert.ToInt32(GffValues.CloneField(copy,model,field).value)); model.RebuildListRegistry(); return index; }
        /// <summary>Reports stored-value issues without simulating item effects, combat or merchant prices.</summary>
        public static IList<string> Validate(clsGFF model)
        { RequireItem(model); var issues = new List<string>(); if (Read(model,0,"StackSize",0) < 1) issues.Add("StackSize is zero or missing. Set it to at least one."); if (Read(model,0,"BaseItem",-1) < 0) issues.Add("Choose a valid BaseItem ID from baseitems.2da."); for (int i = 0; i < Properties(model).Length; i++) foreach (string error in ReadProperty(model,i).GetValidationErrors()) issues.Add("Property " + i + ": " + error); if (model.GameVersionIndex == 0 && DialogueGraph.Field(model,0,"UpgradeLevel") != null) issues.Add("UpgradeLevel is a KOTOR II field retained in this K1 item."); return issues.AsReadOnly(); }
    }
}
