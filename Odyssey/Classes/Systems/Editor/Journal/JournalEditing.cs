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

namespace Odyssey.Classes.Systems.Editor.Journal
{
    /// <summary>One journal definition finding, addressed by list positions rather than mutable quest/entry IDs.</summary>
    public sealed class JournalIssue
    {
        /// <summary>Error, Warning or Info.</summary>
        public string Severity { get; internal set; }
        /// <summary>Stable finding category.</summary>
        public string Code { get; internal set; }
        /// <summary>Category list position, or -1.</summary>
        public int Quest { get; internal set; }
        /// <summary>Entry list position, or -1.</summary>
        public int Entry { get; internal set; }
        /// <summary>Actionable explanation.</summary>
        public string Message { get; internal set; }
    }
    /// <summary>Preserving module/global JRL definition edits for GffDocument.Apply. Save-game JNL records use a different schema.</summary>
    public static class JournalEditing
    {
        /// <summary>Creates an empty definition journal.</summary>
        public static GffDocument Create(string name,int game)
        { if (game < -1 || game > 1) throw new ArgumentOutOfRangeException("game"); if (String.IsNullOrEmpty(name) || Path.GetFileName(name) != name || !Path.GetExtension(name).Equals(".jrl",StringComparison.OrdinalIgnoreCase)) throw new ArgumentException("Specify a flat .jrl filename."); var model = new clsGFF(game); DialogueGraph.List(model,0,"Categories",true); model.RebuildListRegistry(); return GffDocument.Load(model.ToByteArray("JRL",false),name,game,false); }
        /// <summary>Checks module-definition schema and localized field types, with a 100000-entry bound. Save-game journals are rejected explicitly.</summary>
        public static void RequireJournal(clsGFF model)
        {
            if (model == null || model.FileType.Trim() != "JRL") throw new InvalidDataException("This resource is not a JRL journal."); if (DialogueGraph.Field(model,0,"JNL_Entries") != null || DialogueGraph.Field(model,0,"JNL_SortOrder") != null) throw new InvalidDataException("This is a save-game journal, not quest definitions. Inspect its JNL fields with the GFF Editor.");
            int count = 0; foreach (int q in Quests(model)) { CheckLocalized(model,q,"Name"); CheckInteger(model,q,"Priority",true); CheckInteger(model,q,"PlanetID",false); CheckInteger(model,q,"PlotIndex",false); foreach (int e in CreatureEditing.Entries(model,q,"EntryList")) { if (++count > 100000) throw new InvalidDataException("Journal exceeds 100000 entries."); CheckLocalized(model,e,"Text"); CheckInteger(model,e,"ID",true); } }
        }
        private static void CheckInteger(clsGFF model,int structure,string field,bool unsigned)
        { var value = DialogueGraph.Field(model,structure,field); if (value == null) return; uint u; int i; string text = DialogueGraph.Get(model,structure,field,"0"); if (!(unsigned ? UInt32.TryParse(text,NumberStyles.Integer,CultureInfo.InvariantCulture,out u) : Int32.TryParse(text,NumberStyles.Integer,CultureInfo.InvariantCulture,out i))) throw new InvalidDataException(field + " at structure " + structure + " is not a valid " + (unsigned ? "unsigned" : "signed") + " 32-bit ID. Inspect it in the GFF Editor."); }
        private static void CheckLocalized(clsGFF model,int s,string field) { var value = DialogueGraph.Field(model,s,field); if (value != null && value.Type != GFFField.GFF_CExoLocString) throw new InvalidDataException(field + " at structure " + s + " must be a localized string."); }
        /// <summary>Quest structure addresses in stored list order.</summary>
        public static int[] Quests(clsGFF model) { return CreatureEditing.Entries(model,0,"Categories"); }
        /// <summary>Checked quest structure address.</summary>
        public static int Quest(clsGFF model,int index) { var entries = Quests(model); if (index < 0 || index >= entries.Length) throw new ArgumentOutOfRangeException("index"); return entries[index]; }
        /// <summary>Entry structure addresses for one quest.</summary>
        public static int[] Entries(clsGFF model,int quest) { return CreatureEditing.Entries(model,Quest(model,quest),"EntryList"); }
        /// <summary>Checked entry structure address.</summary>
        public static int Entry(clsGFF model,int quest,int index) { var entries = Entries(model,quest); if (index < 0 || index >= entries.Length) throw new ArgumentOutOfRangeException("index"); return entries[index]; }
        /// <summary>Reads the full unsigned entry ID, defaulting to zero when absent.</summary>
        public static uint EntryId(clsGFF model,int quest,int index) { return UInt32.Parse(DialogueGraph.Get(model,Entry(model,quest,index),"ID","0"),CultureInfo.InvariantCulture); }
        private static int Append(clsGFF model,int owner,string field)
        { var list = DialogueGraph.List(model,owner,field,true); if (list.structIndices.Count >= 65536) throw new InvalidOperationException("This journal list exceeds 65536 records."); int s = model.AddStructure(new GFF_Struct(0,list.structIndices.Count)); list.structIndices.Add(s); model.RebuildListRegistry(); return s; }
        private static void CheckTag(clsGFF model,string tag,int except)
        { if (String.IsNullOrWhiteSpace(tag)) throw new ArgumentException("Enter a quest tag."); if (Quests(model).Where((s,i) => i != except).Any(s => String.Equals(DialogueGraph.Get(model,s,"Tag",""),tag,StringComparison.OrdinalIgnoreCase))) throw new ArgumentException("A quest already uses this tag. Choose a unique tag."); }
        /// <summary>Creates one uniquely tagged quest and an empty entry list. Returns its list position.</summary>
        public static int AddQuest(clsGFF model,string tag,string name)
        {
            CheckTag(model,tag,-1); int index = Quests(model).Length,s = Append(model,0,"Categories"); DialogueGraph.Set(model,s,"Tag",GFFField.GFF_CExoString,tag); DialogueGraph.Set(model,s,"Priority",GFFField.GFF_dword,"4"); DialogueGraph.Set(model,s,"PlanetID",GFFField.GFF_int,"-1"); DialogueGraph.Set(model,s,"PlotIndex",GFFField.GFF_int,"-1"); DialogueGraph.Set(model,s,"Comment",GFFField.GFF_CExoString,""); SetTranslation(model,s,"Name",0,name,true); DialogueGraph.List(model,s,"EntryList",true); model.RebuildListRegistry(); return index;
        }
        /// <summary>Changes a quest tag locally. External scripts/dialogues must be reviewed separately.</summary>
        public static void SetQuestTag(clsGFF model,int quest,string tag) { CheckTag(model,tag,quest); DialogueGraph.Set(model,Quest(model,quest),"Tag",GFFField.GFF_CExoString,tag); }
        /// <summary>Changes an entry ID without altering other entries. Duplicate IDs are rejected.</summary>
        public static void SetEntryId(clsGFF model,int quest,int entry,uint id)
        { int s = Entry(model,quest,entry); if (Entries(model,quest).Where((value,i) => i != entry).Any(value => UInt32.Parse(DialogueGraph.Get(model,value,"ID","0"),CultureInfo.InvariantCulture) == id)) throw new ArgumentException("This quest already contains entry ID " + id + "."); DialogueGraph.Set(model,s,"ID",GFFField.GFF_dword,id.ToString(CultureInfo.InvariantCulture)); }
        /// <summary>Finds the first unused positive entry ID. Existing IDs are never renumbered.</summary>
        public static uint NextEntryId(clsGFF model,int quest)
        { var used = new HashSet<uint>(Entries(model,quest).Select(s => UInt32.Parse(DialogueGraph.Get(model,s,"ID","0"),CultureInfo.InvariantCulture))); uint id = 1; while (used.Contains(id)) { if (id == UInt32.MaxValue) throw new InvalidOperationException("No unused entry ID remains."); id++; } return id; }
        /// <summary>Adds one entry with an explicit unique ID. XP_Percentage is stored as a fraction, such as 0.05.</summary>
        public static int AddEntry(clsGFF model,int quest,uint id,string text)
        { if (Entries(model,quest).Any(address => UInt32.Parse(DialogueGraph.Get(model,address,"ID","0"),CultureInfo.InvariantCulture) == id)) throw new ArgumentException("This quest already contains that entry ID."); int index = Entries(model,quest).Length,s = Append(model,Quest(model,quest),"EntryList"); DialogueGraph.Set(model,s,"ID",GFFField.GFF_dword,id.ToString(CultureInfo.InvariantCulture)); DialogueGraph.Set(model,s,"End",GFFField.GFF_word,"0"); DialogueGraph.Set(model,s,"XP_Percentage",GFFField.GFF_float,"0"); SetTranslation(model,s,"Text",0,text,true); return index; }
        /// <summary>Reads a localized field. Treat the returned value as read-only outside a document transaction.</summary>
        public static GFFExoLocString Localized(clsGFF model,int structure,string field)
        { CheckLocalized(model,structure,field); var value = DialogueGraph.Field(model,structure,field); return value == null ? new GFFExoLocString { StringRef = -1,StringCount = 0,subStringArr = new object[0] } : (GFFExoLocString)value.value; }
        /// <summary>Sets one inline translation, retaining other IDs. Optionally selects inline text by setting StringRef to -1.</summary>
        public static void SetTranslation(clsGFF model,int structure,string field,int stringId,string text,bool useInline)
        { if (stringId < 0) throw new ArgumentOutOfRangeException("stringId"); var value = Localized(model,structure,field); var entries = (value.subStringArr ?? new object[0]).Cast<GFFExoLocSubString>().ToList(); var existing = entries.FirstOrDefault(s => s.StringID == stringId); if (existing == null) entries.Add(new GFFExoLocSubString { value = text ?? "",StringID = stringId }); else existing.value = text ?? ""; value.subStringArr = entries.Cast<object>().ToArray(); value.StringCount = entries.Count; if (useInline) value.StringRef = -1; model.SetOrAddStructureField(model.GetStructureAt(structure),field,GFFField.GFF_CExoLocString,value); }
        /// <summary>Sets the TLK reference while retaining inline translations.</summary>
        public static void SetStringReference(clsGFF model,int structure,string field,int reference)
        { if (reference < -1) throw new ArgumentOutOfRangeException("reference"); var value = Localized(model,structure,field); value.StringRef = reference; model.SetOrAddStructureField(model.GetStructureAt(structure),field,GFFField.GFF_CExoLocString,value); }
        /// <summary>Removes one translation without changing other entries or StringRef.</summary>
        public static void RemoveTranslation(clsGFF model,int structure,string field,int stringId)
        { var value = Localized(model,structure,field); value.subStringArr = (value.subStringArr ?? new object[0]).Cast<GFFExoLocSubString>().Where(s => s.StringID != stringId).Cast<object>().ToArray(); value.StringCount = value.subStringArr.Length; model.SetOrAddStructureField(model.GetStructureAt(structure),field,GFFField.GFF_CExoLocString,value); }
        /// <summary>Removes only one quest membership.</summary>
        public static void RemoveQuest(clsGFF model,int quest) { CreatureEditing.Remove(model,0,"Categories",quest); }
        /// <summary>Removes only one entry membership.</summary>
        public static void RemoveEntry(clsGFF model,int quest,int entry) { CreatureEditing.Remove(model,Quest(model,quest),"EntryList",entry); }
        /// <summary>Moves one whole quest without changing its identifiers.</summary>
        public static void MoveQuest(clsGFF model,int from,int to) { CreatureEditing.Move(model,0,"Categories",from,to); }
        /// <summary>Moves one whole entry without changing its ID.</summary>
        public static void MoveEntry(clsGFF model,int quest,int from,int to) { CreatureEditing.Move(model,Quest(model,quest),"EntryList",from,to); }
        /// <summary>Stably sorts entry memberships by unsigned ID. Preserves all IDs, fields and structure addresses.</summary>
        public static void SortEntries(clsGFF model,int quest)
        { var list = DialogueGraph.List(model,Quest(model,quest),"EntryList"); if (list == null) return; var ordered = list.structIndices.Cast<int>().OrderBy(s => UInt32.Parse(DialogueGraph.Get(model,s,"ID","0"),CultureInfo.InvariantCulture)).ToArray(); list.structIndices.Clear(); foreach (int s in ordered) list.structIndices.Add(s); model.RebuildListRegistry(); }
        /// <summary>Exports a complete quest or entry record with a typed SDK clipboard marker.</summary>
        public static string CopyXml(clsGFF model,int quest,int? entry)
        { int s = entry.HasValue ? Entry(model,quest,entry.Value) : Quest(model,quest); var copy = new clsGFF(model.GameVersionIndex); DialogueGraph.Set(copy,0,"ClipboardKind",GFFField.GFF_CExoString,entry.HasValue ? "JournalEntry/1" : "JournalQuest/1"); var field = GffValues.CloneField(model,copy,new GFF_Field(GFFField.GFF_Struct,"Record",s)); copy.AddFieldToStructure(copy.RootStructure,field.label,field.Type,field.value); copy.RebuildListRegistry(); return GffInterchange.ToXml(copy,"GFF"); }
        private static int Paste(clsGFF model,string xml,bool entry,int owner,string listName)
        { if (xml == null || xml.Length > 16*1024*1024) throw new ArgumentException("Journal clipboard exceeds 16 MiB."); var copy = GffInterchange.FromXml(xml,model.GameVersionIndex); string kind = entry ? "JournalEntry/1" : "JournalQuest/1"; var field = DialogueGraph.Field(copy,0,"Record"); if (DialogueGraph.Get(copy,0,"ClipboardKind","") != kind || field == null || field.Type != GFFField.GFF_Struct) throw new InvalidDataException("Clipboard does not contain " + kind + "."); var list = DialogueGraph.List(model,owner,listName,true); if (list.structIndices.Count >= 65536) throw new InvalidOperationException("This journal list exceeds 65536 records."); int index = list.structIndices.Count,structure = Convert.ToInt32(GffValues.CloneField(copy,model,field).value); list.structIndices.Add(structure); model.RebuildListRegistry(); return index; }
        /// <summary>Pastes a complete quest under an explicit unique tag, retaining its entry IDs.</summary>
        public static int PasteQuest(clsGFF model,string xml,string newTag)
        { CheckTag(model,newTag,-1); int index = Paste(model,xml,false,0,"Categories"); SetQuestTag(model,index,newTag); RequireJournal(model); return index; }
        /// <summary>Pastes an entry under an explicit unique ID in the selected quest.</summary>
        public static int PasteEntry(clsGFF model,int quest,string xml,uint newId)
        { if (Entries(model,quest).Any(s => UInt32.Parse(DialogueGraph.Get(model,s,"ID","0"),CultureInfo.InvariantCulture) == newId)) throw new ArgumentException("This quest already contains that entry ID."); int index = Paste(model,xml,true,Quest(model,quest),"EntryList"); SetEntryId(model,quest,index,newId); RequireJournal(model); return index; }
        /// <summary>Deep-copies a quest to a unique tag.</summary>
        public static int DuplicateQuest(clsGFF model,int quest,string newTag) { return PasteQuest(model,CopyXml(model,quest,null),newTag); }
        /// <summary>Deep-copies an entry to a unique ID.</summary>
        public static int DuplicateEntry(clsGFF model,int quest,int entry,uint newId) { return PasteEntry(model,quest,CopyXml(model,quest,entry),newId); }
        /// <summary>Reports duplicate identities, invalid references and stored XP values without assuming a linear quest execution path.</summary>
        public static IList<JournalIssue> Validate(clsGFF model)
        {
            RequireJournal(model); var issues = new List<JournalIssue>(); var tags = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            Action<string,string,int,int,string> add = (severity,code,q,e,message) => issues.Add(new JournalIssue { Severity = severity,Code = code,Quest = q,Entry = e,Message = message });
            int[] quests = Quests(model); for (int q = 0; q < quests.Length; q++) { string tag = DialogueGraph.Get(model,quests[q],"Tag",""); if (String.IsNullOrWhiteSpace(tag)) add("Error","TAG",q,-1,"Quest tag is empty. Assign the tag used by scripts and dialogues."); else if (!tags.Add(tag)) add("Error","DUPLICATE_TAG",q,-1,"Another quest has this tag. References cannot distinguish the definitions."); if (UInt32.Parse(DialogueGraph.Get(model,quests[q],"Priority","0"),CultureInfo.InvariantCulture) > 4) add("Warning","PRIORITY",q,-1,"Priority is outside the standard range 0 (highest) to 4 (lowest). The stored value is retained.");
                var ids = new HashSet<uint>(); int[] entries = Entries(model,q); for (int e = 0; e < entries.Length; e++) { uint id = EntryId(model,q,e); if (!ids.Add(id)) add("Error","DUPLICATE_ID",q,e,"This quest has another entry with ID " + id + ". Give each state a unique ID."); float xp; if (!Single.TryParse(DialogueGraph.Get(model,entries[e],"XP_Percentage","0"),NumberStyles.Float,CultureInfo.InvariantCulture,out xp) || Single.IsInfinity(xp) || Single.IsNaN(xp)) add("Error","XP",q,e,"XP_Percentage is not a finite number."); else if (xp < 0 || xp > 1) add("Warning","XP",q,e,"XP_Percentage is outside the usual fraction range 0–1. Review the intended award."); var text = Localized(model,entries[e],"Text"); if (text.StringRef < -1) add("Error","STRINGREF",q,e,"Text StringRef must be -1 or a nonnegative TLK index."); }
                if (Localized(model,quests[q],"Name").StringRef < -1) add("Error","STRINGREF",q,-1,"Name StringRef must be -1 or a nonnegative TLK index.");
            } return issues.AsReadOnly();
        }
    }
}
