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

namespace Odyssey.Classes.Systems.Editor.Creatures
{
    /// <summary>Preservation-aware UTC operations for GffDocument.Apply. Unedited records, translations and unknown fields are retained.</summary>
    public static class CreatureEditing
    {
        /// <summary>UTC event field names, in CreatureScriptEvent order.</summary>
        public static string[] ScriptFields { get { return new[] { "ScriptAttacked", "ScriptOnBlocked", "ScriptDamaged", "ScriptDeath", "ScriptDialogue", "ScriptDisturbed", "ScriptEndDialogu", "ScriptEndRound", "ScriptHeartbeat", "ScriptOnNotice", "ScriptRested", "ScriptSpawn", "ScriptSpellAt", "ScriptUserDefine" }; } }
        /// <summary>Equipment slot bit values supported by KOTOR. Unknown existing slots remain editable through the GFF view.</summary>
        public static int[] EquipmentSlots { get { return new[] { 1, 2, 8, 16, 32, 128, 256, 512, 1024, 16384, 32768, 65536, 131072, 262144, 524288 }; } }
        /// <summary>Creates a new UTC with the SDK shell, usable base statistics, one class and eight skills. No game files are written.</summary>
        public static GffDocument Create(string name, int game)
        {
            if (game < -1 || game > 1) throw new ArgumentOutOfRangeException("game");
            if (String.IsNullOrEmpty(name) || Path.GetFileName(name) != name || !Path.GetExtension(name).Equals(".utc",StringComparison.OrdinalIgnoreCase)) throw new ArgumentException("Specify a flat .utc resource filename.","name");
            var model = new clsUTC(Math.Max(0, game)); model.CreateEmptyShell();
            foreach (string field in new[] { "Str", "Dex", "Con", "Int", "Wis", "Cha" }) Set(model, 0, field, GFFField.GFF_byte, "10");
            foreach (string field in new[] { "HitPoints", "MaxHitPoints", "CurrentHitPoints" }) Set(model, 0, field, GFFField.GFF_short, "10");
            Set(model, 0, "GoodEvil", GFFField.GFF_byte, "50"); Set(model, 0, "SoundSetFile", GFFField.GFF_word, "65535"); Set(model, 0, "Interruptable", GFFField.GFF_byte, "1");
            Set(model, 0, "Tag", GFFField.GFF_CExoString, Path.GetFileNameWithoutExtension(name));
            Set(model, 0, "TemplateResRef", GFFField.GFF_CResRef, Path.GetFileNameWithoutExtension(name));
            if (Entries(model, 0, "ClassList").Length == 0) AddClass(model, 0, 1);
            for (int i = 0; i < 8; i++) SetSkill(model, i, 0);
            return GffDocument.Load(model.ToByteArray("UTC", false), name, game, false);
        }
        /// <summary>Checks that a GFF is a creature template, without changing it.</summary>
        public static void RequireCreature(clsGFF model)
        {
            if (model == null || model.FileType.Trim() != "UTC") throw new InvalidDataException("This resource is not a UTC creature template.");
            foreach (string field in new[] { "FirstName","LastName","Description" }) { var value = DialogueGraph.Field(model,0,field); if (value != null && value.Type != GFFField.GFF_CExoLocString) throw new InvalidDataException(field + " must contain a localized string. Inspect this malformed creature with the GFF Editor."); }
            foreach (string list in new[] { "ClassList","SkillList","FeatList","ItemList","Equip_ItemList" }) foreach (int address in Entries(model,0,list)) model.GetStructureAt(address);
            foreach (int address in Entries(model,0,"ClassList")) Entries(model,address,"KnownList0");
        }
        /// <summary>Returns the structure addresses in a list, without creating absent fields.</summary>
        public static int[] Entries(clsGFF model, int owner, string name)
        { return DialogueGraph.List(model, owner, name).structIndices.Cast<object>().Select(Convert.ToInt32).ToArray(); }
        /// <summary>Reads an integer field or the specified default.</summary>
        public static int Number(clsGFF model, int owner, string name, int fallback = 0)
        { int result; return Int32.TryParse(DialogueGraph.Get(model, owner, name, ""), NumberStyles.Integer, CultureInfo.InvariantCulture, out result) ? result : fallback; }
        /// <summary>Sets one field, preserving its existing binary type; rejects non-finite numbers and invalid ResRefs.</summary>
        public static void Set(clsGFF model, int owner, string name, GFFField type, string value)
        {
            var existing = DialogueGraph.Field(model, owner, name); var actual = existing == null ? type : existing.Type;
            if (actual == GFFField.GFF_float || actual == GFFField.GFF_double) { double number = Double.Parse(value, CultureInfo.InvariantCulture); if (Double.IsNaN(number) || Double.IsInfinity(number)) throw new ArgumentException(name + " must be a finite number."); }
            if (name == "GoodEvil" && (Int32.Parse(value, CultureInfo.InvariantCulture) < 0 || Int32.Parse(value, CultureInfo.InvariantCulture) > 100)) throw new ArgumentOutOfRangeException("value", "Alignment must be between 0 and 100.");
            if (name == "Class" && (Int32.Parse(value,CultureInfo.InvariantCulture) < 0 || Int32.Parse(value,CultureInfo.InvariantCulture) > 255)) throw new ArgumentOutOfRangeException("value","Class ID must be between 0 and 255.");
            if (name == "ClassLevel" && (Int32.Parse(value,CultureInfo.InvariantCulture) < 1 || Int32.Parse(value,CultureInfo.InvariantCulture) > Int16.MaxValue)) throw new ArgumentOutOfRangeException("value","Class level must be 1–32767.");
            DialogueGraph.Set(model, owner, name, type, value);
        }
        private static int Append(clsGFF model, int owner, string list, int type)
        { var entries = DialogueGraph.List(model, owner, list, true); if (entries.structIndices.Count >= 65536) throw new InvalidOperationException(list + " exceeds the editor's 65536-record limit."); int address = model.AddStructure(new GFF_Struct(0, type)); entries.structIndices.Add(address); model.RebuildListRegistry(); return address; }
        /// <summary>Adds a class with its own power list; duplicate class IDs are rejected.</summary>
        public static int AddClass(clsGFF model, int classId, int level)
        {
            if (classId < 0 || classId > 255 || level < 1 || level > Int16.MaxValue) throw new ArgumentOutOfRangeException("classId", "Class ID must fit a byte and level must be 1–32767.");
            if (Entries(model, 0, "ClassList").Any(s => Number(model, s, "Class") == classId)) throw new InvalidOperationException("That class is already assigned.");
            int result = Append(model, 0, "ClassList", 2); Set(model, result, "Class", GFFField.GFF_int, classId.ToString()); Set(model, result, "ClassLevel", GFFField.GFF_short, level.ToString()); DialogueGraph.List(model, result, "KnownList0", true); model.RebuildListRegistry(); return result;
        }
        /// <summary>Removes one list entry. Other entries and their nested fields retain their identity.</summary>
        public static void Remove(clsGFF model, int owner, string name, int index)
        { var list = DialogueGraph.List(model, owner, name); if (index < 0 || index >= list.structIndices.Count) throw new ArgumentOutOfRangeException("index"); list.structIndices.RemoveAt(index); model.RebuildListRegistry(); }
        /// <summary>Moves an entry without reconstructing its nested data, including class-owned powers.</summary>
        public static void Move(clsGFF model, int owner, string name, int from, int to)
        { var list = DialogueGraph.List(model, owner, name); if (from < 0 || to < 0 || from >= list.structIndices.Count || to >= list.structIndices.Count) throw new ArgumentOutOfRangeException("to"); object value = list.structIndices[from]; list.structIndices.RemoveAt(from); list.structIndices.Insert(to, value); model.RebuildListRegistry(); }
        /// <summary>Clears membership of a list; other lists and shared structures are not modified.</summary>
        public static void Clear(clsGFF model, int owner, string name)
        { DialogueGraph.List(model, owner, name).structIndices.Clear(); model.RebuildListRegistry(); }
        /// <summary>Sets one skill's rank, creating missing preceding rank records without discarding extras.</summary>
        public static void SetSkill(clsGFF model, int skill, int rank)
        { if (skill < 0 || skill > 7 || rank < 0 || rank > 255) throw new ArgumentOutOfRangeException("rank", "Skill IDs are 0–7; ranks are 0–255."); while (Entries(model, 0, "SkillList").Length <= skill) { int s = Append(model, 0, "SkillList", 0); Set(model, s, "Rank", GFFField.GFF_byte, "0"); } Set(model, Entries(model, 0, "SkillList")[skill], "Rank", GFFField.GFF_byte, rank.ToString()); }
        /// <summary>Adds a feat once, retaining every existing feat record verbatim at field level.</summary>
        public static void AddFeat(clsGFF model, ushort feat)
        { if (Entries(model, 0, "FeatList").Any(s => Number(model, s, "Feat") == feat)) return; int snew = Append(model, 0, "FeatList", 1); Set(model, snew, "Feat", GFFField.GFF_word, feat.ToString()); }
        /// <summary>Adds a power to one class, preserving all other powers and metadata.</summary>
        public static void AddPower(clsGFF model, int classIndex, ushort spell, byte metaMagic = 0, byte flags = 1)
        { int owner = Class(model, classIndex); if (Entries(model, owner, "KnownList0").Any(s => Number(model, s, "Spell") == spell)) return; int result = Append(model, owner, "KnownList0", 3); Set(model, result, "Spell", GFFField.GFF_word, spell.ToString()); Set(model, result, "SpellMetaMagic", GFFField.GFF_byte, metaMagic.ToString()); Set(model, result, "SpellFlags", GFFField.GFF_byte, flags.ToString()); }
        /// <summary>Returns a class structure by its current list position.</summary>
        public static int Class(clsGFF model, int index)
        { var classes = Entries(model, 0, "ClassList"); if (index < 0 || index >= classes.Length) throw new ArgumentOutOfRangeException("index", "Select a class first."); return classes[index]; }
        /// <summary>Adds a separate inventory reference; repeated entries represent multiple copies, not a synthetic quantity field.</summary>
        public static int AddItem(clsGFF model, string resref, bool dropable = true)
        {
            clsDialogTlkEditor.ValidateSoundResRef(resref); if (String.IsNullOrEmpty(resref)) throw new ArgumentException("Enter an item ResRef."); int count = Entries(model, 0, "ItemList").Length;
            int position = InventoryPosition(model); int item = Append(model, 0, "ItemList", count); Set(model, item, "InventoryRes", GFFField.GFF_CResRef, resref); Set(model, item, "Dropable", GFFField.GFF_byte, dropable ? "1" : "0"); Set(model, item, "Repos_PosX", GFFField.GFF_word, position.ToString()); Set(model, item, "Repos_PosY", GFFField.GFF_word, "0"); return item;
        }
        private static int InventoryPosition(clsGFF model)
        { var used = new HashSet<int>(Entries(model,0,"ItemList").Where(s => Number(model,s,"Repos_PosY") == 0).Select(s => Number(model,s,"Repos_PosX"))); for (int x = 0; x <= UInt16.MaxValue; x++) if (!used.Contains(x)) return x; throw new InvalidOperationException("No free inventory position remains in row zero."); }
        /// <summary>Duplicates an inventory record and all nested data independently; leaves existing positions untouched.</summary>
        public static int DuplicateItem(clsGFF model, int index)
        {
            var items = Entries(model, 0, "ItemList"); if (index < 0 || index >= items.Length || items.Length >= 65536) throw new ArgumentOutOfRangeException("index");
            int position = InventoryPosition(model); int copy = Convert.ToInt32(GffValues.CloneField(model, model, new GFF_Field(GFFField.GFF_Struct, "Item", items[index])).value); DialogueGraph.List(model, 0, "ItemList", true).structIndices.Add(copy); model.GetStructureAt(copy).type = items.Length;
            Set(model, copy, "Repos_PosX", GFFField.GFF_word, position.ToString()); Set(model,copy,"Repos_PosY",GFFField.GFF_word,"0"); model.RebuildListRegistry(); return copy;
        }
        /// <summary>Assigns an item to one equipment slot, preserving existing custom fields for that slot.</summary>
        public static int Equip(clsGFF model, int slot, string resref, bool dropable = true)
        {
            if (!EquipmentSlots.Contains(slot)) throw new ArgumentOutOfRangeException("slot", "Choose a supported equipment slot bit value."); clsDialogTlkEditor.ValidateSoundResRef(resref); if (String.IsNullOrEmpty(resref)) throw new ArgumentException("Enter an item ResRef.");
            var matching = Entries(model, 0, "Equip_ItemList").Where(s => model.GetStructureAt(s).type == slot).ToArray(); if (matching.Length > 1) throw new InvalidDataException("Duplicate equipment slots must be resolved before replacing this slot.");
            int result = matching.Length == 0 ? Append(model, 0, "Equip_ItemList", slot) : matching[0]; Set(model, result, "EquippedRes", GFFField.GFF_CResRef, resref); Set(model, result, "Dropable", GFFField.GFF_byte, dropable ? "1" : "0"); return result;
        }
        /// <summary>Changes one inline language/gender text while preserving other translations; explicitly switches from TLK to inline text.</summary>
        public static void SetInlineText(clsGFF model, string field, int stringId, string text)
        { if (stringId < 0) throw new ArgumentOutOfRangeException("stringId"); var value = ModuleSystemValue(model, field); var entries = (value.subStringArr ?? new object[0]).Cast<GFFExoLocSubString>().ToList(); var entry = entries.FirstOrDefault(e => e.StringID == stringId); if (entry == null) { entry = new GFFExoLocSubString { StringID = stringId }; entries.Add(entry); } entry.value = text ?? ""; value.StringRef = -1; value.subStringArr = entries.Cast<object>().ToArray(); value.StringCount = entries.Count; model.SetOrAddStructureField(model.RootStructure, field, GFFField.GFF_CExoLocString, value); }
        private static GFFExoLocString ModuleSystemValue(clsGFF model, string field)
        { var existing = DialogueGraph.Field(model, 0, field); return existing == null ? new GFFExoLocString("", 0) : (GFFExoLocString)existing.value; }
        /// <summary>Reports structural and consistency concerns. Does not simulate combat or prove runtime safety.</summary>
        public static IList<string> Validate(clsGFF model)
        {
            RequireCreature(model); var issues = new List<string>(); var classes = Entries(model, 0, "ClassList");
            if (classes.Length == 0) issues.Add("No class is assigned. Add a class and level before using this creature in game.");
            if (classes.Length > 3) issues.Add("More than three classes are assigned; verify that the target game supports this creature.");
            if (classes.GroupBy(s => Number(model, s, "Class")).Any(g => g.Count() > 1)) issues.Add("Duplicate class IDs are assigned.");
            foreach (int s in classes) if (Number(model, s, "ClassLevel") < 1) issues.Add("A class has a level below one.");
            if (Entries(model, 0, "SkillList").Length != 8) issues.Add("SkillList should contain eight records; existing extra or missing records were retained.");
            if (Entries(model, 0, "Equip_ItemList").GroupBy(s => model.GetStructureAt(s).type).Any(g => g.Count() > 1)) issues.Add("An equipment slot occurs more than once.");
            foreach (int s in Entries(model, 0, "Equip_ItemList")) if (!EquipmentSlots.Contains(model.GetStructureAt(s).type)) issues.Add("Unknown equipment slot " + model.GetStructureAt(s).type + " was preserved.");
            if (model.GameVersionIndex == 0 && Entries(model,0,"Equip_ItemList").Any(s => model.GetStructureAt(s).type >= 262144)) issues.Add("Alternate weapon slots require KOTOR II; they were preserved in this K1 document.");
            if (Entries(model,0,"FeatList").GroupBy(s => Number(model,s,"Feat")).Any(g => g.Count() > 1)) issues.Add("A feat is assigned more than once. Remove the unwanted duplicate record.");
            foreach (int s in classes) if (Entries(model,s,"KnownList0").GroupBy(p => Number(model,p,"Spell")).Any(g => g.Count() > 1)) issues.Add("A class has duplicate power records. Review its assigned powers.");
            if (Number(model, 0, "CurrentHitPoints") > Number(model, 0, "MaxHitPoints")) issues.Add("Current hit points exceed maximum hit points.");
            if (Number(model, 0, "CurrentForce") > Number(model, 0, "ForcePoints")) issues.Add("Current Force points exceed maximum Force points.");
            foreach (string name in new[] { "Str", "Dex", "Con", "Int", "Wis", "Cha" }) if (Number(model, 0, name) < 1) issues.Add(name + " is zero or absent.");
            if (String.IsNullOrWhiteSpace(DialogueGraph.Get(model, 0, "TemplateResRef", ""))) issues.Add("TemplateResRef is empty; assign the creature's intended resource name.");
            foreach (string field in ScriptFields.Concat(new[] { "Conversation", "TemplateResRef" })) try { clsDialogTlkEditor.ValidateSoundResRef(DialogueGraph.Get(model, 0, field, "")); } catch (Exception) { issues.Add(field + " is not a valid resource reference (up to 16 characters, without a path or extension)."); }
            return issues.AsReadOnly();
        }
    }
}
