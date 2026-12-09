// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using Odyssey.Classes.Systems.Dialogue;
using Odyssey.Classes.Systems.Editor.Dialogue;
using Odyssey.Classes.Systems.Editor.TwoDA;
using Odyssey.Classes.Systems.FileFormats;

namespace Odyssey.Classes.Systems.Editor.Creatures
{
    /// <summary>Resolved appearance resources for an editor preview, not a game simulation.</summary>
    public sealed class CreatureAppearance
    {
        /// <summary>Body model resource without extension.</summary>
        public string BodyModel { get; internal set; }
        /// <summary>Separate head model, when the appearance requires one.</summary>
        public string HeadModel { get; internal set; }
        /// <summary>Body texture override from appearance/baseitems, or empty to use model materials.</summary>
        public string BodyTexture { get; internal set; }
        /// <summary>Head texture override for alignment/TSL alternate texture.</summary>
        public string HeadTexture { get; internal set; }
        /// <summary>Missing or unsupported appearance information.</summary>
        public IList<string> Warnings { get; internal set; }
    }
    /// <summary>Cached creature definition tables resolved through a host's module/local/game resource precedence. Owns tables, borrows the TLK.</summary>
    public sealed class CreatureReferences : IDisposable
    {
        private readonly Func<string, byte[]> resolver;
        private readonly clsDialogTlk talk;
        private readonly int game;
        private readonly Dictionary<string, TwoDaDocument> tables = new Dictionary<string, TwoDaDocument>(StringComparer.OrdinalIgnoreCase);
        private readonly List<string> problems = new List<string>();
        /// <summary>Definition-table read failures; unresolved choices remain available as numeric IDs.</summary>
        public IList<string> Problems { get { return problems.AsReadOnly(); } }
        /// <summary>Creates a reference context. Resolve takes a flat filename including extension and returns null when absent.</summary>
        public CreatureReferences(int gameIndex, Func<string, byte[]> resolve, clsDialogTlk talkTable = null)
        { game = gameIndex; resolver = resolve ?? delegate { return null; }; talk = talkTable; }
        private DataTable Table(string name)
        { TwoDaDocument value; if (!tables.TryGetValue(name, out value)) { value = null; tables[name] = null; try { byte[] data = resolver(name + ".2da"); value = data == null ? null : TwoDaDocument.Load(data, name + ".2da", game, true); tables[name] = value; } catch (Exception error) { problems.Add(name + ".2da could not be read: " + error.Message); } } return value == null ? null : value.Editor.Table; }
        /// <summary>Gets a 2DA cell by numeric row label, never by a filtered combo-box position. Missing rows/cells return empty text.</summary>
        public string Cell(string table, int id, string column)
        { var data = Table(table); if (data == null || !data.Columns.Contains(column)) return ""; var row = data.Rows.Cast<DataRow>().FirstOrDefault(r => Convert.ToString(r[0], CultureInfo.InvariantCulture) == id.ToString(CultureInfo.InvariantCulture)); if (row == null) return ""; string text = Convert.ToString(row[column], CultureInfo.InvariantCulture); return text == "****" ? "" : text; }
        /// <summary>Resolves a TLK index; missing entries retain their numeric identity in a readable label.</summary>
        public string Text(string value)
        { int index; if (Int32.TryParse(value, out index) && index >= 0) return talk != null && index < talk.StringCount ? talk.GetString(index) : "TLK " + index; return value ?? ""; }
        /// <summary>Reads localized inline text or a TLK reference without rewriting translations.</summary>
        public string Localized(GFFExoLocString value)
        { if (value.StringRef >= 0) return Text(value.StringRef.ToString()); var entries = (value.subStringArr ?? new object[0]).Cast<GFFExoLocSubString>().ToArray(); var first = entries.FirstOrDefault(e => e.StringID == 0) ?? entries.FirstOrDefault(); return first == null ? "" : first.value; }
        /// <summary>Lists numeric 2DA row labels and readable names. Unknown IDs can still be entered by the host.</summary>
        public IList<CreatureTableOption> Choices(string name, string column, bool localized)
        { var result = new List<CreatureTableOption>(); var data = Table(name); if (data != null) foreach (DataRow row in data.Rows) { int id; if (!Int32.TryParse(Convert.ToString(row[0]), out id) || id < 0) continue; string text = Cell(name, id, column); if (String.IsNullOrWhiteSpace(text)) text = Cell(name, id, "label"); result.Add(new CreatureTableOption(id, localized ? Text(text) : text, text)); } return result.AsReadOnly(); }
        /// <summary>Returns a row name with an explicit unresolved fallback.</summary>
        public string Name(string table, int id, string column = "name", bool localized = true)
        { string value = Cell(table, id, column); if (String.IsNullOrEmpty(value)) value = Cell(table, id, "label"); return String.IsNullOrEmpty(value) ? "Unresolved ID " + id : localized ? Text(value) : value; }
        /// <summary>Resolves an item's display name; does not alter the item template or creature reference.</summary>
        public string ItemName(string resref)
        { byte[] data = resolver(resref + ".uti"); if (data == null) return "Missing item template"; var model = new clsGFF(data, game, false); var field = DialogueGraph.Field(model, 0, "LocalizedName"); return field != null && field.Type == GFFField.GFF_CExoLocString ? Localized((GFFExoLocString)field.value) : resref; }
        /// <summary>Resolves body/head and texture overrides using appearance, heads and equipped armor/baseitems tables. Does not apply disguise item properties or scripts.</summary>
        public CreatureAppearance Appearance(clsGFF creature)
        {
            int id = CreatureEditing.Number(creature, 0, "Appearance_Type"), alignment = CreatureEditing.Number(creature, 0, "GoodEvil", 50);
            var warnings = new List<string>(); var result = new CreatureAppearance { BodyModel = "", BodyTexture = "", HeadModel = "", HeadTexture = "", Warnings = warnings.AsReadOnly() };
            string modelType = Cell("appearance", id, "modeltype"); if (String.IsNullOrEmpty(modelType)) { warnings.Add("Appearance row " + id + " could not be resolved. Configure the game or supply appearance.2da."); return result; }
            if (!modelType.Equals("B", StringComparison.OrdinalIgnoreCase)) result.BodyModel = Cell("appearance", id, "race");
            else {
                string variation = "a"; int texture = 1;
                int armor = CreatureEditing.Entries(creature, 0, "Equip_ItemList").FirstOrDefault(s => creature.GetStructureAt(s).type == 2);
                if (armor != 0) { string name = DialogueGraph.Get(creature, armor, "EquippedRes", ""); byte[] bytes = resolver(name + ".uti"); if (bytes == null) warnings.Add("Armor " + name + ".uti is missing; preview uses the default body."); else { var item = new clsGFF(bytes, game, false); string candidate = Cell("baseitems", CreatureEditing.Number(item, 0, "BaseItem"), "bodyvar").ToLowerInvariant(); if (candidate.Length == 1 && candidate[0] >= 'a' && candidate[0] <= 'z') { variation = candidate; texture = CreatureEditing.Number(item, 0, "TextureVar", 1); } else warnings.Add("The armor's base item has no body variation; preview uses the default body."); } }
                result.BodyModel = Cell("appearance", id, "model" + variation);
                string textureBase = alignment <= 25 ? Cell("appearance", id, "tex" + variation + "evil") : ""; if (textureBase.Length == 0) textureBase = Cell("appearance", id, "tex" + variation);
                if (textureBase.Length > 0) { result.BodyTexture = textureBase + texture.ToString("D2"); if (texture != 1 && resolver(result.BodyTexture + ".tpc") == null && resolver(result.BodyTexture + ".tga") == null) { warnings.Add("Texture " + result.BodyTexture + " is missing; preview falls back to variation 01."); result.BodyTexture = textureBase + "01"; } }
                int head; if (Int32.TryParse(Cell("appearance", id, "normalhead"), out head) && head >= 0) { result.HeadModel = Cell("heads", head, "head"); string column = alignment < 10 ? "headtexvvve" : alignment < 20 ? "headtexvve" : alignment < 30 ? "headtexve" : alignment < 40 ? "headtexe" : game == 1 ? "alttexture" : ""; if (column.Length > 0) result.HeadTexture = Cell("heads", head, column); if (result.HeadModel.Length == 0) warnings.Add("Head row " + head + " could not be resolved."); }
            }
            if (result.BodyModel.Length == 0) result.BodyModel = Cell("appearance", id, "race");
            if (result.BodyModel.Length == 0) warnings.Add("This appearance does not specify a body model.");
            return result;
        }
        /// <summary>Checks referenced table rows and equipped item slot masks. Missing definition tables are reported as unverified, never treated as valid.</summary>
        public IList<string> ValidateReferences(clsGFF creature)
        {
            CreatureEditing.RequireCreature(creature); var issues = new List<string>();
            Action<string,IEnumerable<int>> rows = (table,ids) => { var entries = ids.Distinct().ToArray(); if (entries.Length == 0) return; var data = Table(table); if (data == null) { issues.Add(table + ".2da is unavailable; its referenced IDs could not be checked."); return; } var labels = new HashSet<string>(data.Rows.Cast<DataRow>().Select(r => Convert.ToString(r[0],CultureInfo.InvariantCulture))); foreach (int id in entries) if (!labels.Contains(id.ToString(CultureInfo.InvariantCulture))) issues.Add(table + ".2da has no row " + id + ". Correct the ID or supply the matching modified table."); };
            rows("appearance",new[] { CreatureEditing.Number(creature,0,"Appearance_Type") }); rows("portraits",new[] { CreatureEditing.Number(creature,0,"PortraitId") }); rows("repute",new[] { CreatureEditing.Number(creature,0,"FactionID") });
            rows("classes",CreatureEditing.Entries(creature,0,"ClassList").Select(s => CreatureEditing.Number(creature,s,"Class")));
            rows("feat",CreatureEditing.Entries(creature,0,"FeatList").Select(s => CreatureEditing.Number(creature,s,"Feat")));
            rows("spells",CreatureEditing.Entries(creature,0,"ClassList").SelectMany(s => CreatureEditing.Entries(creature,s,"KnownList0")).Select(s => CreatureEditing.Number(creature,s,"Spell")));
            foreach (int s in CreatureEditing.Entries(creature,0,"Equip_ItemList")) {
                string name = DialogueGraph.Get(creature,s,"EquippedRes","");
                try { byte[] bytes = resolver(name + ".uti"); if (bytes == null) continue; var item = new clsGFF(bytes,game,false); if (item.FileType.Trim() != "UTI") { issues.Add(name + ".uti is not an item template."); continue; } int baseItem = CreatureEditing.Number(item,0,"BaseItem"); rows("baseitems",new[] { baseItem }); uint mask; if (new Odyssey.Classes.Systems.ItemSystem.Definitions.TreeBaseItem { EquipableSlots = Cell("baseitems",baseItem,"equipableslots") }.TryGetEquipableSlotMask(out mask)) { int slot = creature.GetStructureAt(s).type; if (slot == 262144) slot = 16; else if (slot == 524288) slot = 32; if ((mask & (uint)slot) == 0) issues.Add(name + ".uti cannot be equipped in slot " + creature.GetStructureAt(s).type + " according to baseitems.2da."); } }
                catch (Exception error) { issues.Add(name + ".uti could not be checked: " + error.Message); }
            }
            issues.AddRange(problems); return issues.Distinct().ToList().AsReadOnly();
        }
        /// <summary>Releases cached table copies. The supplied resource resolver and talk table remain owned by the host.</summary>
        public void Dispose() { foreach (var table in tables.Values) if (table != null) table.Dispose(); tables.Clear(); }
    }
}
