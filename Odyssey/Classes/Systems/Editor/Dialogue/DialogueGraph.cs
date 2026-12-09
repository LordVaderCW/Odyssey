// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using Odyssey.Classes.Systems.Dialogue;
using Odyssey.Classes.Systems.Editor.GFF;
using Odyssey.Classes.Systems.FileFormats;

namespace Odyssey.Classes.Systems.Editor.Dialogue
{
    /// <summary>Logical DLG node identity. Index is within EntryList or ReplyList; Structure is its GFF address.</summary>
    public sealed class DialogueNodeAddress
    {
        /// <summary>True for an NPC entry, false for a player reply.</summary>
        public bool IsEntry { get; internal set; }
        /// <summary>Zero-based index in the appropriate node list.</summary>
        public int Index { get; internal set; }
        /// <summary>Flat GFF structure address.</summary>
        public int Structure { get; internal set; }
        /// <summary>Human-readable node identity.</summary>
        public override string ToString() { return (IsEntry ? "Entry " : "Reply ") + Index; }
    }
    /// <summary>One incoming DLG edge and its target; edge conditions belong here, not on the target node.</summary>
    public sealed class DialogueLinkAddress
    {
        /// <summary>GFF structure containing the outgoing list; zero for StartingList.</summary>
        public int Owner { get; internal set; }
        /// <summary>StartingList, RepliesList or EntriesList.</summary>
        public string ListName { get; internal set; }
        /// <summary>Priority/order within that outgoing list.</summary>
        public int Index { get; internal set; }
        /// <summary>GFF structure containing this edge's conditions and target index.</summary>
        public int Structure { get; internal set; }
        /// <summary>Whether the target is an NPC entry.</summary>
        public bool TargetIsEntry { get; internal set; }
        /// <summary>Logical target index, or -1 if missing/invalid.</summary>
        public int TargetIndex { get; internal set; }
    }
    /// <summary>Lossless graph operations for DLG resources, for use inside GffDocument.Apply.</summary>
    /// <remarks>Preserves unedited GFF fields, unreachable nodes and shared graph structure. Does not run scripts.
    /// K2 field mappings are cross-checked against https://github.com/OpenKotOR/PyKotor/blob/master/Libraries/PyKotor/src/pykotor/resource/generics/dlg/io/gff.py.</remarks>
    public static class DialogueGraph
    {
        /// <summary>Creates a minimal dialogue with both node lists, starting links and conversation defaults.</summary>
        public static GffDocument Create(string name, int gameIndex)
        {
            if (gameIndex < 0 || gameIndex > 1) throw new ArgumentOutOfRangeException("gameIndex");
            using (var dialogue = new clsDLG(gameIndex, false))
            {
                var model = dialogue.GFF;
                Set(model, 0, "DelayEntry", GFFField.GFF_dword, "0"); Set(model, 0, "DelayReply", GFFField.GFF_dword, "0");
                Set(model, 0, "EndConversation", GFFField.GFF_CResRef, ""); Set(model, 0, "EndConverAbort", GFFField.GFF_CResRef, "");
                Set(model, 0, "Skippable", GFFField.GFF_byte, "0"); Set(model, 0, "VO_ID", GFFField.GFF_CExoString, ""); Set(model, 0, "ConversationType", GFFField.GFF_int, "0");
                return GffDocument.Load(model.ToByteArray("DLG", false), name, gameIndex, false);
            }
        }
        /// <summary>Finds a field without changing its containing structure.</summary>
        public static GFF_Field Field(clsGFF model, int structure, string name) { return model.GetStructureAt(structure).fields.FirstOrDefault(f => f.label == name); }
        /// <summary>Gets a field's formatted scalar value, or a caller-supplied default for absent fields.</summary>
        public static string Get(clsGFF model, int structure, string name, string fallback)
        { var field = Field(model, structure, name); return field == null ? fallback : GffValues.Format(field); }
        /// <summary>Sets a scalar, retaining an existing field's type. New fields use the supplied type.</summary>
        public static void Set(clsGFF model, int structure, string name, GFFField type, string text)
        {
            var field = Field(model, structure, name);
            if ((field == null ? type : field.Type) == GFFField.GFF_CResRef) clsDialogTlkEditor.ValidateSoundResRef(text);
            if (field != null) { if (GffValues.Format(field) == text) return; field.value = GffValues.Parse(field.Type, text); }
            else model.AddFieldToStructure(model.GetStructureAt(structure), name, type, GffValues.Parse(type, text));
        }
        /// <summary>Gets a list, optionally creating an absent list. The returned list belongs to model.</summary>
        public static GFFList List(clsGFF model, int structure, string name, bool create = false)
        {
            var field = Field(model, structure, name); if (field != null) { if (field.Type != GFFField.GFF_List) throw new InvalidDataException(name + " is not a GFF list."); return (GFFList)field.value; }
            var result = new GFFList(0); if (create) model.AddFieldToStructure(model.GetStructureAt(structure), name, GFFField.GFF_List, result); return result;
        }
        /// <summary>Enumerates all logical nodes, including nodes unreachable from StartingList.</summary>
        public static ReadOnlyCollection<DialogueNodeAddress> Nodes(clsGFF model)
        {
            var result = new List<DialogueNodeAddress>(); foreach (bool entry in new[] { true, false }) { var list = List(model, 0, entry ? "EntryList" : "ReplyList"); for (int i = 0; i < list.structIndices.Count; i++) result.Add(new DialogueNodeAddress { IsEntry = entry, Index = i, Structure = Convert.ToInt32(list.structIndices[i]) }); } return result.AsReadOnly();
        }
        /// <summary>Gets a logical node by type and index.</summary>
        public static DialogueNodeAddress Node(clsGFF model, bool entry, int index)
        { var list = List(model, 0, entry ? "EntryList" : "ReplyList"); if (index < 0 || index >= list.structIndices.Count) throw new ArgumentOutOfRangeException("index", "The dialogue target is outside its node list."); return new DialogueNodeAddress { IsEntry = entry, Index = index, Structure = Convert.ToInt32(list.structIndices[index]) }; }
        private static void VerifyNode(clsGFF model, DialogueNodeAddress node) { if (node == null || Node(model, node.IsEntry, node.Index).Structure != node.Structure) throw new InvalidOperationException("This node address is stale. Select it again after editing."); }
        /// <summary>Enumerates a node's outgoing edges; null means conversation starting edges.</summary>
        public static ReadOnlyCollection<DialogueLinkAddress> Links(clsGFF model, DialogueNodeAddress parent)
        {
            int owner = parent == null ? 0 : parent.Structure; string name = parent == null ? "StartingList" : parent.IsEntry ? "RepliesList" : "EntriesList"; bool entry = parent == null || !parent.IsEntry;
            var list = List(model, owner, name); var result = new List<DialogueLinkAddress>();
            for (int i = 0; i < list.structIndices.Count; i++) { int structure = Convert.ToInt32(list.structIndices[i]), target; if (!Int32.TryParse(Get(model, structure, "Index", "-1"), out target)) target = -1; result.Add(new DialogueLinkAddress { Owner = owner, ListName = name, Index = i, Structure = structure, TargetIsEntry = entry, TargetIndex = target }); }
            return result.AsReadOnly();
        }
        /// <summary>Appends an independent node; existing logical indices retain their values.</summary>
        public static DialogueNodeAddress AddNode(clsGFF model, bool entry, string text)
        {
            int structure = model.AddStructure(new GFF_Struct(0, 0)); var list = List(model, 0, entry ? "EntryList" : "ReplyList", true); int index = list.structIndices.Count; list.structIndices.Add(structure);
            model.AddFieldToStructure(model.GetStructureAt(structure), "Text", GFFField.GFF_CExoLocString, new GFFExoLocString(text ?? "", 0));
            foreach (string name in new[] { "Comment", "Listener", "Quest" }) Set(model, structure, name, GFFField.GFF_CExoString, "");
            if (entry) Set(model, structure, "Speaker", GFFField.GFF_CExoString, "");
            foreach (string name in new[] { "Script", "Sound", "VO_ResRef" }) Set(model, structure, name, GFFField.GFF_CResRef, "");
            Set(model, structure, "Delay", GFFField.GFF_dword, UInt32.MaxValue.ToString(CultureInfo.InvariantCulture)); Set(model, structure, "QuestEntry", GFFField.GFF_dword, "0"); Set(model, structure, "PlotIndex", GFFField.GFF_int, "-1"); Set(model, structure, "PlotXPPercentage", GFFField.GFF_float, "0"); Set(model, structure, "SoundExists", GFFField.GFF_byte, "0");
            List(model, structure, "AnimList", true); List(model, structure, entry ? "RepliesList" : "EntriesList", true); model.RebuildListRegistry();
            return new DialogueNodeAddress { IsEntry = entry, Index = index, Structure = structure };
        }
        /// <summary>Appends a link, enforcing entry/reply alternation. Starting links target entries.</summary>
        public static DialogueLinkAddress AddLink(clsGFF model, DialogueNodeAddress parent, DialogueNodeAddress target, bool isChild)
        {
            if (target == null || target.IsEntry != (parent == null || !parent.IsEntry)) throw new InvalidOperationException("Dialogue links must alternate NPC entries and player replies; starting links target NPC entries.");
            VerifyNode(model, target); if (parent != null) VerifyNode(model, parent);
            int owner = parent == null ? 0 : parent.Structure; string name = parent == null ? "StartingList" : parent.IsEntry ? "RepliesList" : "EntriesList";
            int structure = model.AddStructure(new GFF_Struct(0, 0)); var list = List(model, owner, name, true); int index = list.structIndices.Count; list.structIndices.Add(structure);
            Set(model, structure, "Index", GFFField.GFF_dword, target.Index.ToString(CultureInfo.InvariantCulture)); Set(model, structure, "Active", GFFField.GFF_CResRef, "");
            if (parent != null) Set(model, structure, "IsChild", GFFField.GFF_byte, isChild ? "1" : "0"); model.RebuildListRegistry();
            return new DialogueLinkAddress { Owner = owner, ListName = name, Index = index, Structure = structure, TargetIsEntry = target.IsEntry, TargetIndex = target.Index };
        }
        /// <summary>Removes one relationship without deleting its target or shared descendants.</summary>
        public static void RemoveLink(clsGFF model, DialogueLinkAddress link) { var list = List(model, link.Owner, link.ListName); VerifyLink(list, link); list.structIndices.RemoveAt(link.Index); model.RebuildListRegistry(); }
        /// <summary>Moves an edge in its priority order.</summary>
        public static void MoveLink(clsGFF model, DialogueLinkAddress link, int destination)
        { var list = List(model, link.Owner, link.ListName); VerifyLink(list, link); Move(list.structIndices, link.Index, destination); model.RebuildListRegistry(); }
        private static void VerifyLink(GFFList list, DialogueLinkAddress link) { if (link.Index < 0 || link.Index >= list.structIndices.Count || Convert.ToInt32(list.structIndices[link.Index]) != link.Structure) throw new InvalidOperationException("This link address is stale. Select it again after editing."); }
        private static void Move(ArrayList list, int from, int to) { if (to < 0 || to >= list.Count) throw new ArgumentOutOfRangeException("destination"); object item = list[from]; list.RemoveAt(from); list.Insert(to, item); }
        private static List<DialogueLinkAddress> AllLinks(clsGFF model) { var links = new List<DialogueLinkAddress>(Links(model, null)); foreach (var node in Nodes(model)) links.AddRange(Links(model, node)); return links; }
        /// <summary>Deletes a logical node and incoming links, remapping later targets. Unreferenced GFF structures are retained.</summary>
        public static void RemoveNode(clsGFF model, DialogueNodeAddress node)
        {
            VerifyNode(model, node);
            var links = AllLinks(model).Where(l => l.TargetIsEntry == node.IsEntry).ToArray();
            foreach (var group in links.Where(l => l.TargetIndex == node.Index).GroupBy(l => l.Owner + "/" + l.ListName)) foreach (var link in group.OrderByDescending(l => l.Index)) RemoveLink(model, link);
            foreach (var link in links.Where(l => l.TargetIndex > node.Index)) Set(model, link.Structure, "Index", GFFField.GFF_dword, (link.TargetIndex - 1).ToString(CultureInfo.InvariantCulture));
            List(model, 0, node.IsEntry ? "EntryList" : "ReplyList").structIndices.RemoveAt(node.Index); model.RebuildListRegistry();
        }
        /// <summary>Reorders a logical node and remaps every incoming edge to preserve its target.</summary>
        public static void MoveNode(clsGFF model, DialogueNodeAddress node, int destination)
        {
            VerifyNode(model, node);
            var list = List(model, 0, node.IsEntry ? "EntryList" : "ReplyList"); var before = list.structIndices.Cast<object>().Select(Convert.ToInt32).ToArray(); Move(list.structIndices, node.Index, destination);
            var map = before.Select((structure, index) => new { index, next = list.structIndices.IndexOf(structure) }).ToDictionary(p => p.index, p => p.next);
            foreach (var link in AllLinks(model).Where(l => l.TargetIsEntry == node.IsEntry)) { int next; if (map.TryGetValue(link.TargetIndex, out next)) Set(model, link.Structure, "Index", GFFField.GFF_dword, next.ToString(CultureInfo.InvariantCulture)); } model.RebuildListRegistry();
        }
        /// <summary>Gets a node's localized payload; missing text returns an empty, independent value.</summary>
        public static GFFExoLocString Text(clsGFF model, DialogueNodeAddress node)
        { var field = Field(model, node.Structure, "Text"); return field == null ? new GFFExoLocString("") : (GFFExoLocString)field.value; }
        /// <summary>Edits exactly one language/gender substring and the StringRef, preserving all other localizations.</summary>
        public static void SetText(clsGFF model, DialogueNodeAddress node, int stringRef, int languageId, int gender, string text)
        {
            VerifyNode(model, node);
            if (stringRef < -1 || languageId < 0 || gender < 0 || gender > 1) throw new ArgumentOutOfRangeException("stringRef", "Use StringRef -1 or a nonnegative reference, a nonnegative language ID, and gender 0 or 1.");
            int id = checked(languageId * 2 + gender); TalkTableEncoding.ForLanguage(languageId).GetByteCount(text ?? ""); var loc = Text(model, node);
            var strings = (loc.subStringArr ?? new object[0]).Cast<GFFExoLocSubString>().Select(s => new GFFExoLocSubString { StringID = s.StringID, value = s.value, StringLength = s.StringLength }).ToList();
            var selected = strings.FirstOrDefault(s => s.StringID == id); if (selected == null) { selected = new GFFExoLocSubString { StringID = id }; strings.Add(selected); } selected.value = text ?? "";
            var updated = new GFFExoLocString { StringRef = stringRef, subStringArr = strings.Cast<object>().ToArray(), StringCount = strings.Count };
            var field = Field(model, node.Structure, "Text"); if (field == null) model.AddFieldToStructure(model.GetStructureAt(node.Structure), "Text", GFFField.GFF_CExoLocString, updated); else field.value = updated;
        }
        /// <summary>Returns localized text, then optional TLK text, without modifying the node.</summary>
        public static string DisplayText(clsGFF model, DialogueNodeAddress node, int languageId, int gender, clsDialogTlk talkTable)
        {
            var loc = Text(model, node); if (loc.StringRef >= 0 && talkTable != null && loc.StringRef < talkTable.StringCount) return talkTable.GetString(loc.StringRef);
            var strings = (loc.subStringArr ?? new object[0]).Cast<GFFExoLocSubString>().ToArray(); var match = strings.FirstOrDefault(s => s.StringID == languageId * 2 + gender);
            return match != null ? match.value : strings.Length > 0 ? strings[0].value : loc.StringRef >= 0 ? "[TLK " + loc.StringRef + "]" : "";
        }
        /// <summary>Copies a reachable branch into another dialogue, preserving cycles/shared targets and remapping all new indices.</summary>
        public static DialogueNodeAddress CopyBranch(clsGFF source, DialogueNodeAddress root, clsGFF destination)
        {
            VerifyNode(source, root);
            var ordered = new List<DialogueNodeAddress>(); var pending = new Queue<DialogueNodeAddress>(); var seen = new HashSet<string>(); pending.Enqueue(root);
            while (pending.Count > 0) { var node = pending.Dequeue(); if (!seen.Add(node.ToString())) continue; ordered.Add(node); foreach (var link in Links(source, node)) pending.Enqueue(Node(source, link.TargetIsEntry, link.TargetIndex)); }
            var selection = new GFFList(0); foreach (var node in ordered) selection.structIndices.Add(node.Structure);
            var cloned = (GFFList)GffValues.CloneField(source, destination, new GFF_Field(GFFField.GFF_List, "Branch", selection)).value;
            var map = new Dictionary<string, DialogueNodeAddress>();
            for (int i = 0; i < ordered.Count; i++) { var old = ordered[i]; var list = List(destination, 0, old.IsEntry ? "EntryList" : "ReplyList", true); int structure = Convert.ToInt32(cloned.structIndices[i]), index = list.structIndices.Count; list.structIndices.Add(structure); map.Add(old.ToString(), new DialogueNodeAddress { IsEntry = old.IsEntry, Index = index, Structure = structure }); }
            var remapped = new HashSet<int>();
            foreach (var old in ordered) foreach (var link in Links(destination, map[old.ToString()])) { if (!remapped.Add(link.Structure)) continue; var target = map[(link.TargetIsEntry ? "Entry " : "Reply ") + link.TargetIndex]; Set(destination, link.Structure, "Index", GFFField.GFF_dword, target.Index.ToString(CultureInfo.InvariantCulture)); }
            destination.RebuildListRegistry(); return map[root.ToString()];
        }
        /// <summary>Checks dialogue list targets and malformed fields. Does not execute scripts or infer runtime availability.</summary>
        public static ReadOnlyCollection<string> Validate(clsGFF model)
        {
            var errors = new List<string>(); if (model.FileType.Trim() != "DLG") errors.Add("The resource header is not DLG.");
            foreach (string list in new[] { "EntryList", "ReplyList", "StartingList" }) if (Field(model, 0, list) == null) errors.Add("Missing conversation list: " + list + ".");
            try
            {
                foreach (var link in AllLinks(model)) { int count = List(model, 0, link.TargetIsEntry ? "EntryList" : "ReplyList").structIndices.Count; if (link.TargetIndex < 0 || link.TargetIndex >= count) errors.Add(link.ListName + " at structure " + link.Owner + ", link " + link.Index + " points outside the " + (link.TargetIsEntry ? "entry" : "reply") + " list: " + link.TargetIndex + "."); }
                foreach (var node in Nodes(model)) { var text = Text(model, node); var ids = new HashSet<int>(); foreach (GFFExoLocSubString value in text.subStringArr ?? new object[0]) if (!ids.Add(value.StringID)) errors.Add(node + " has duplicate localized string ID " + value.StringID + "."); }
            }
            catch (Exception error) { errors.Add(error.Message); } return errors.AsReadOnly();
        }
    }
}
