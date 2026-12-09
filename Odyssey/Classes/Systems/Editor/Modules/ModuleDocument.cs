// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using Odyssey.Classes.Systems.Editor.Archives;
using Odyssey.Classes.Systems.Editor.GFF;
using Odyssey.Classes.Systems.FileFormats;

namespace Odyssey.Classes.Systems.Editor.Modules
{
    /// <summary>Module metadata and area operations over transactional, complete resource archives.</summary>
    /// <remarks>IFO names/types are checked against stock K2 resources and https://github.com/OpenKotOR/PyKotor/blob/master/Libraries/PyKotor/src/pykotor/resource/generics/ifo.py. Unknown fields/resources are retained.</remarks>
    public sealed class ModuleDocument
    {
        /// <summary>Full module resource archive and its save/history operations.</summary>
        public ArchiveDocument Archive { get; private set; }
        /// <summary>Interpretation context: K1=0, K2=1, unspecified=-1.</summary>
        public int GameIndex { get; private set; }
        /// <summary>Known module event script fields; callers receive a separate array.</summary>
        public static string[] EventFields { get { return new[] { "Mod_OnHeartbeat", "Mod_OnModLoad", "Mod_OnModStart", "Mod_OnClientEntr", "Mod_OnClientLeav", "Mod_OnActvtItem", "Mod_OnAcquirItem", "Mod_OnUnAqreItem", "Mod_OnUsrDefined", "Mod_OnPlrDeath", "Mod_OnPlrDying", "Mod_OnPlrLvlUp", "Mod_OnSpawnBtnDn", "Mod_OnPlrRest" }; } }
        /// <summary>Loads a module archive, including partial RIMs with no IFO. Missing metadata is reported by Validate.</summary>
        public static ModuleDocument Load(byte[] bytes, string name, int gameIndex, bool readOnly)
        { var result = new ModuleDocument { Archive = ArchiveDocument.Load(bytes, name, readOnly) }; result.SelectGame(gameIndex); if (result.Archive.Find("module.ifo") != null) result.ReadInfo(); return result; }
        /// <summary>Loads a module file without writing it.</summary>
        public static ModuleDocument LoadFile(string path, int gameIndex, bool readOnly)
        { var result = new ModuleDocument { Archive = ArchiveDocument.LoadFile(path, readOnly) }; result.SelectGame(gameIndex); if (result.Archive.Find("module.ifo") != null) result.ReadInfo(); return result; }
        /// <summary>Creates module metadata with no areas; import/create an area before building a playable module.</summary>
        public static ModuleDocument Create(string name, int gameIndex)
        {
            var result = new ModuleDocument { Archive = ArchiveDocument.Create(name, "MOD") }; result.SelectGame(gameIndex); var info = new clsGFF(gameIndex);
            SetScalar(info, "Mod_Tag", GFFField.GFF_CExoString, Path.GetFileNameWithoutExtension(name)); SetScalar(info, "Mod_Version", GFFField.GFF_dword, "3"); SetScalar(info, "Mod_Creator_ID", GFFField.GFF_int, "0"); SetScalar(info, "Mod_IsSaveGame", GFFField.GFF_byte, "0");
            info.AddFieldToStructure(info.RootStructure, "Mod_ID", GFFField.GFF_Void, new GFFVoid { bytes = Guid.NewGuid().ToByteArray(), size = 16 }); info.AddFieldToStructure(info.RootStructure, "Mod_Name", GFFField.GFF_CExoLocString, new GFFExoLocString(Path.GetFileNameWithoutExtension(name))); info.AddFieldToStructure(info.RootStructure, "Mod_Description", GFFField.GFF_CExoLocString, new GFFExoLocString(""));
            SetScalar(info, "Mod_Entry_Area", GFFField.GFF_CResRef, ""); foreach (string field in new[] { "Mod_Entry_X", "Mod_Entry_Y", "Mod_Entry_Z", "Mod_Entry_Dir_Y" }) SetScalar(info, field, GFFField.GFF_float, "0"); SetScalar(info, "Mod_Entry_Dir_X", GFFField.GFF_float, "1");
            SetScalar(info, "Mod_DawnHour", GFFField.GFF_byte, "6"); SetScalar(info, "Mod_DuskHour", GFFField.GFF_byte, "18"); SetScalar(info, "Mod_MinPerHour", GFFField.GFF_byte, "2"); SetScalar(info, "Mod_StartHour", GFFField.GFF_byte, "13");
            foreach (string field in EventFields) SetScalar(info, field, GFFField.GFF_CResRef, ""); foreach (string field in new[] { "Mod_Area_list", "Mod_Expan_List", "Mod_CutSceneList", "Mod_GVar_List" }) info.AddFieldToStructure(info.RootStructure, field, GFFField.GFF_List, new GFFList(0));
            result.Archive.Apply(edit => edit.Put(new ArchiveResource("module", 2014, info.ToByteArray("IFO", false)), false)); result.Archive = ArchiveDocument.Load(result.Archive.GetBytes(), name, false); return result;
        }
        /// <summary>Changes interpretation context without changing any resource bytes.</summary>
        public void SelectGame(int gameIndex) { if (gameIndex < -1 || gameIndex > 1) throw new ArgumentOutOfRangeException("gameIndex"); GameIndex = gameIndex; }
        /// <summary>Reads an independent IFO model. Use EditInfo to commit edits.</summary>
        public clsGFF ReadInfo()
        { var resource = Archive.Find("module.ifo"); if (resource == null) throw new InvalidDataException("This archive has no module.ifo. Open/import the module's base RIM or a complete MOD."); return ReadGff(resource, "IFO"); }
        private clsGFF ReadGff(ArchiveResource resource, string type)
        { var model = new clsGFF(resource.GetBytes(), GameIndex, false); if (model.FileType.Trim() != type) throw new InvalidDataException(resource.Name + " has a different GFF type header: " + model.FileType); return model; }
        /// <summary>Commits metadata edits as one archive transaction; all other resources retain their bytes.</summary>
        public void EditInfo(Action<clsGFF> edit)
        { Archive.Apply(working => { var old = working.Find("module.ifo"); if (old == null) throw new InvalidDataException("Import module.ifo before editing module metadata."); var info = ReadGff(old, "IFO"); edit(info); working.Put(new ArchiveResource(old.ResRef, old.Type, info.ToByteArray("IFO", false)), true); }); }
        /// <summary>Reads a root scalar, returning the supplied fallback when absent.</summary>
        public static string GetScalar(clsGFF model, string field, string fallback)
        { var value = model.FindStructureField(model.RootStructure, field); return value == null ? fallback : GffValues.Format(value); }
        /// <summary>Sets a root scalar while retaining an existing field's type.</summary>
        public static void SetScalar(clsGFF model, string name, GFFField defaultType, string text)
        {
            var field = model.FindStructureField(model.RootStructure, name); GFFField type = field == null ? defaultType : field.Type;
            if (type == GFFField.GFF_CResRef && !String.IsNullOrEmpty(text)) ArchiveResource.ValidateName(text);
            if (field != null && GffValues.Format(field) == text) return;
            object value = GffValues.Parse(type, text); model.SetOrAddStructureField(model.RootStructure, name, type, value);
        }
        /// <summary>Returns the independent IFO localized field, or an empty inline value when absent.</summary>
        public static GFFExoLocString GetLocalized(clsGFF model, string name)
        { var field = model.FindStructureField(model.RootStructure, name); if (field == null) return new GFFExoLocString(""); if (field.Type != GFFField.GFF_CExoLocString) throw new InvalidDataException(name + " is not localized text."); return (GFFExoLocString)field.value; }
        /// <summary>Changes one language/gender substring and StringRef, retaining the other translations.</summary>
        public static void SetLocalized(clsGFF model, string name, int stringRef, int stringId, string text)
        {
            if (stringRef < -1 || stringId < 0) throw new ArgumentOutOfRangeException("stringRef"); var value = GetLocalized(model, name); value.StringRef = stringRef;
            var strings = (value.subStringArr ?? new object[0]).Cast<GFFExoLocSubString>().ToList(); var existing = strings.FirstOrDefault(s => s.StringID == stringId);
            if (existing == null) strings.Add(new GFFExoLocSubString { StringID = stringId, value = text ?? "" }); else existing.value = text ?? "";
            value.subStringArr = strings.Cast<object>().ToArray(); value.StringCount = strings.Count; model.SetOrAddStructureField(model.RootStructure, name, GFFField.GFF_CExoLocString, value);
        }
        private static GFFList AreaList(clsGFF model, bool create)
        {
            var field = model.FindStructureField(model.RootStructure, "Mod_Area_list"); if (field != null) { if (field.Type != GFFField.GFF_List) throw new InvalidDataException("Mod_Area_list is not a list."); return (GFFList)field.value; }
            var list = new GFFList(0); if (create) model.AddFieldToStructure(model.RootStructure, "Mod_Area_list", GFFField.GFF_List, list); return list;
        }
        private static string AreaName(clsGFF info, int index) { var field = info.FindStructureField(info.GetStructureAt(index), "Area_Name"); return field == null ? "" : Convert.ToString(field.value); }
        /// <summary>Lists IFO area references in order; missing ARE/GIT files are reported separately by validation.</summary>
        public ReadOnlyCollection<string> GetAreaNames() { var info = ReadInfo(); return AreaList(info, false).structIndices.Cast<int>().Select(i => AreaName(info, i)).ToList().AsReadOnly(); }
        /// <summary>Imports ARE/GIT resources and registers their shared ResRef in the IFO atomically.</summary>
        public void AddArea(string resref, byte[] are, byte[] git)
        {
            ArchiveResource.ValidateName(resref); ArchiveResource area = new ArchiveResource(resref, 2012, are), instances = new ArchiveResource(resref, 2023, git); ReadGff(area, "ARE"); ReadGff(instances, "GIT");
            Archive.Apply(edit => { var entry = edit.Find("module.ifo"); if (entry == null) throw new InvalidDataException("Import module.ifo first."); var info = ReadGff(entry, "IFO"); var list = AreaList(info, true); if (list.structIndices.Cast<int>().Any(i => AreaName(info, i).Equals(resref, StringComparison.OrdinalIgnoreCase))) throw new IOException("The module already registers area " + resref + ".");
                edit.Put(area, false); edit.Put(instances, false); int index = info.AddStructure(new GFF_Struct(0, 6)); info.AddFieldToStructure(info.GetStructureAt(index), "Area_Name", GFFField.GFF_CResRef, resref); list.structIndices.Add(index); if (String.IsNullOrEmpty(GetScalar(info, "Mod_Entry_Area", ""))) SetScalar(info, "Mod_Entry_Area", GFFField.GFF_CResRef, resref); edit.Put(new ArchiveResource("module", 2014, info.ToByteArray("IFO", false)), true); });
        }
        /// <summary>Creates empty area metadata and placement lists. It contains no geometry and requires room/layout assets before gameplay.</summary>
        public void CreateArea(string resref, string name)
        {
            var area = new clsGFF(GameIndex); area.AddFieldToStructure(area.RootStructure, "Name", GFFField.GFF_CExoLocString, new GFFExoLocString(name)); SetScalar(area, "Tag", GFFField.GFF_CExoString, resref); SetScalar(area, "Version", GFFField.GFF_dword, "293"); area.AddFieldToStructure(area.RootStructure, "Rooms", GFFField.GFF_List, new GFFList(0));
            var git = new clsGFF(GameIndex); foreach (string list in new[] { "Creature List", "Door List", "Placeable List", "StoreList", "SoundList", "TriggerList", "WaypointList", "Encounter List", "CameraList" }) git.AddFieldToStructure(git.RootStructure, list, GFFField.GFF_List, new GFFList(0)); AddArea(resref, area.ToByteArray("ARE", false), git.ToByteArray("GIT", false));
        }
        /// <summary>Removes one area's registration and its same-name ARE/GIT/LYT/VIS resources. Shared room models remain untouched.</summary>
        public void RemoveArea(string resref)
        {
            Archive.Apply(edit => { var info = ReadInfo(); var list = AreaList(info, false); var indices = list.structIndices.Cast<int>().Where(i => AreaName(info, i).Equals(resref, StringComparison.OrdinalIgnoreCase)).ToArray(); if (indices.Length == 0) throw new ArgumentException("Area is not registered: " + resref); foreach (int index in indices) list.structIndices.Remove(index);
                if (GetScalar(info, "Mod_Entry_Area", "").Equals(resref, StringComparison.OrdinalIgnoreCase)) SetScalar(info, "Mod_Entry_Area", GFFField.GFF_CResRef, ""); foreach (string ext in new[] { "are", "git", "lyt", "vis" }) edit.Remove(resref + "." + ext); edit.Put(new ArchiveResource("module", 2014, info.ToByteArray("IFO", false)), true); });
        }
        /// <summary>Renames an area and its same-name resources plus IFO references. Script bytecode and external references are not rewritten.</summary>
        public void RenameArea(string oldName, string newName)
        {
            ArchiveResource.ValidateName(newName); Archive.Apply(edit => { var info = ReadInfo(); var list = AreaList(info, false); if (list.structIndices.Cast<int>().Any(i => AreaName(info, i).Equals(newName, StringComparison.OrdinalIgnoreCase))) throw new IOException("Area already registered: " + newName); bool found = false;
                foreach (int index in list.structIndices) if (AreaName(info, index).Equals(oldName, StringComparison.OrdinalIgnoreCase)) { info.SetOrAddStructureField(info.GetStructureAt(index), "Area_Name", GFFField.GFF_CResRef, newName); found = true; }
                if (!found) throw new ArgumentException("Area is not registered: " + oldName); if (GetScalar(info, "Mod_Entry_Area", "").Equals(oldName, StringComparison.OrdinalIgnoreCase)) SetScalar(info, "Mod_Entry_Area", GFFField.GFF_CResRef, newName);
                foreach (string ext in new[] { "are", "git", "lyt", "vis" }) if (edit.Find(oldName + "." + ext) != null) edit.Rename(oldName + "." + ext, newName); edit.Put(new ArchiveResource("module", 2014, info.ToByteArray("IFO", false)), true); });
        }
        /// <summary>Reports structural completeness; successful checks do not establish that a module can be played safely.</summary>
        public List<string> Validate()
        {
            var errors = new List<string>(); clsGFF info;
            try { info = ReadInfo(); } catch (Exception error) { errors.Add(error.Message); return errors; }
            ReadOnlyCollection<string> areas; try { areas = GetAreaNames(); } catch (Exception error) { errors.Add("Invalid area list: " + error.Message); return errors; }
            if (areas.Count == 0) errors.Add("Register at least one area in module.ifo."); foreach (var duplicate in areas.GroupBy(a => a, StringComparer.OrdinalIgnoreCase).Where(g => g.Count() > 1)) errors.Add("Area is registered more than once: " + duplicate.Key);
            foreach (string area in areas) foreach (string ext in new[] { "are", "git" }) { var resource = Archive.Find(area + "." + ext); if (resource == null) errors.Add("Registered area " + area + " is missing " + area + "." + ext + "."); else try { ReadGff(resource, ext.ToUpperInvariant()).ValidateStructures(); } catch (Exception error) { errors.Add(resource.Name + ": " + error.Message); } }
            string entry = GetScalar(info, "Mod_Entry_Area", ""); if (!areas.Contains(entry, StringComparer.OrdinalIgnoreCase)) errors.Add("Select an entry area that is registered in this module.");
            foreach (string coordinate in new[] { "Mod_Entry_X", "Mod_Entry_Y", "Mod_Entry_Z", "Mod_Entry_Dir_X", "Mod_Entry_Dir_Y" }) { float number; if (!Single.TryParse(GetScalar(info, coordinate, "0"), NumberStyles.Float, CultureInfo.InvariantCulture, out number) || Single.IsNaN(number) || Single.IsInfinity(number)) errors.Add(coordinate + " must be a finite coordinate."); }
            return errors;
        }
    }
}


