// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading;
using Odyssey.Classes.Systems.FileFormats;
using Odyssey.Classes.Systems.Resources;

namespace Odyssey.Classes.Systems.Editor.Archives
{
    /// <summary>One pending change relative to an archive's accepted baseline.</summary>
    public sealed class ArchiveChange
    {
        internal object CurrentState,BaselineState;
        /// <summary>Added, Removed, Replaced, Renamed, Format or Rebuilt.</summary>
        public string Kind { get; internal set; }
        /// <summary>Current resource name, removed name, or an archive-wide description.</summary>
        public string Name { get; internal set; }
        /// <summary>Original immutable entry, or null.</summary>
        public ArchiveResource Original { get; internal set; }
        /// <summary>Current immutable entry, or null.</summary>
        public ArchiveResource Current { get; internal set; }
        /// <summary>Original payload length, or zero.</summary>
        public long OriginalSize { get { return Original == null ? 0 : Original.Length; } }
        /// <summary>Current payload length, or zero.</summary>
        public long NewSize { get { return Current == null ? 0 : Current.Length; } }
    }
    /// <summary>Actual serialized resource offsets and IDs for the current archive buffer.</summary>
    public sealed class ArchiveEntryLayout
    {
        /// <summary>Resource filename, including unknown type_NUMBER names.</summary>
        public string Name { get; internal set; }
        /// <summary>Numeric resource type.</summary>
        public uint Type { get; internal set; }
        /// <summary>Serialized resource ID.</summary>
        public uint ResourceId { get; internal set; }
        /// <summary>Payload offset from the start of the archive.</summary>
        public long Offset { get; internal set; }
        /// <summary>Payload length in bytes.</summary>
        public long Length { get; internal set; }
    }
    public sealed partial class ArchiveDocument
    {
        private byte[] sourceSnapshot;
        /// <summary>Switches in-memory editing access without writing the source. Hosts still enforce destination protection at save time.</summary>
        public void SetReadOnly(bool readOnly) { IsReadOnly = readOnly; }
        /// <summary>Lists pending entry, format and explicit layout changes. Renames are recognized only when identity and payload make the pairing unambiguous.</summary>
        public ReadOnlyCollection<ArchiveChange> GetChanges()
        {
            var changes = new List<ArchiveChange>(); var unmatched = baseline.Resources.ToDictionary(r => r.Key); var added = new List<ArchiveResource>();
            foreach (var entry in current.Resources) {
                ArchiveResource old;
                if (!unmatched.TryGetValue(entry.Key,out old)) { added.Add(entry); continue; } unmatched.Remove(old.Key);
                if (!ReferenceEquals(old,entry) && (old.ResRef != entry.ResRef || old.Type != entry.Type || !old.Data.SequenceEqual(entry.Data) || old.ResourceId != entry.ResourceId || old.Reserved != entry.Reserved)) changes.Add(Change(old.ResRef != entry.ResRef && old.Data.SequenceEqual(entry.Data) ? "Renamed" : "Replaced",entry.Name,old,entry));
            }
            var originalIds = unmatched.Values.GroupBy(r => r.ResourceId + "|" + r.Type).ToDictionary(g => g.Key,g => g.ToArray());
            var addedIds = added.GroupBy(r => r.ResourceId + "|" + r.Type).ToDictionary(g => g.Key,g => g.Count());
            foreach (var entry in added) {
                string id = entry.ResourceId + "|" + entry.Type; ArchiveResource[] possible;
                var candidates = originalIds.TryGetValue(id,out possible) ? possible.Where(r => unmatched.ContainsKey(r.Key) && r.Data.SequenceEqual(entry.Data)).ToArray() : new ArchiveResource[0];
                if (candidates.Length == 1 && addedIds[id] == 1) { var old = candidates[0]; unmatched.Remove(old.Key); changes.Add(Change("Renamed",entry.Name,old,entry)); }
                else changes.Add(Change("Added",entry.Name,null,entry));
            }
            foreach (var old in unmatched.Values) changes.Add(Change("Removed",old.Name,old,null));
            if (current.Format != baseline.Format) changes.Add(Change("Format",baseline.Format + " → " + current.Format,null,null));
            if (changes.Count == 0 && !ReferenceEquals(current,baseline) && current.RawBytes == null) changes.Add(Change("Rebuilt","Archive layout",null,null));
            return changes.AsReadOnly();
        }
        private ArchiveChange Change(string kind,string name,ArchiveResource old,ArchiveResource entry)
        { return new ArchiveChange { Kind = kind,Name = name,Original = old,Current = entry,CurrentState = current,BaselineState = baseline }; }
        /// <summary>Restores selected pending changes as one undoable transaction. Stale change records and conflicting restored IDs are rejected before changing state.</summary>
        public void RevertChanges(IEnumerable<ArchiveChange> selected)
        {
            if (IsReadOnly) throw new InvalidOperationException("This archive is read-only."); if (selected == null) throw new ArgumentNullException("selected");
            var changes = selected.Distinct().ToArray(); if (changes.Length == 0) return;
            if (changes.Any(c => c == null || !ReferenceEquals(c.CurrentState,current) || !ReferenceEquals(c.BaselineState,baseline))) throw new InvalidOperationException("Pending changes are stale. Refresh the change list before reverting.");
            var entries = current.Resources.ToList(); var all = GetChanges(); var rank = new Dictionary<ArchiveResource,int>();
            for (int i = 0; i < baseline.Resources.Length; i++) rank[baseline.Resources[i]] = i;
            foreach (var item in all.Where(c => c.Original != null && c.Current != null)) rank[item.Current] = rank[item.Original];
            var removed = new HashSet<ArchiveResource>(changes.Where(c => c.Current != null).Select(c => c.Current));
            entries = entries.Where(e => !removed.Contains(e)).ToList(); var names = new HashSet<string>(entries.Select(e => e.Key)); var ids = new HashSet<uint>(entries.Select(e => e.ResourceId));
            foreach (var item in changes.Where(c => c.Original != null)) {
                if (!names.Add(item.Original.Key)) throw new IOException("Another resource occupies the restored name: " + item.Original.Name);
                if (current.Format == "RIM" && ids.Contains(item.Original.ResourceId)) throw new IOException("Another resource uses the restored RIM ID. Revert that entry too, or revert all changes.");
                entries.Add(item.Original); ids.Add(item.Original.ResourceId);
            }
            entries = entries.OrderBy(e => rank.ContainsKey(e) ? rank[e] : Int32.MaxValue).ToList();
            string format = changes.Any(c => c.Kind == "Format") ? baseline.Format : current.Format; CheckEntries(entries); CheckConversion(format,entries);
            Push(undo,current); redo.Clear();
            current = format == baseline.Format && entries.SequenceEqual(baseline.Resources) ? baseline : new State { Format = format,Resources = entries.ToArray() };
        }
        /// <summary>Restores the complete accepted baseline, including exact original bytes, as one undoable action.</summary>
        public void RevertAll()
        { if (IsReadOnly) throw new InvalidOperationException("This archive is read-only."); if (ReferenceEquals(current,baseline)) return; Push(undo,current); redo.Clear(); current = baseline; }
        /// <summary>Regenerates archive tables/offsets on the next serialization. Preserves entry bytes and supported header/localized metadata; unreferenced padding/trailing bytes may be omitted. Undo restores the original layout.</summary>
        public void Rebuild()
        { if (IsReadOnly) throw new InvalidOperationException("This archive is read-only."); CheckConversion(current.Format); Push(undo,current); redo.Clear(); current = new State { Format = current.Format,Resources = current.Resources }; }
        /// <summary>Parses the current serialized buffer to report real payload offsets and IDs; does not write a file.</summary>
        public ReadOnlyCollection<ArchiveEntryLayout> GetLayout()
        {
            byte[] bytes = GetBytes(); var result = new List<ArchiveEntryLayout>();
            if (Format == "RIM") { using (var archive = new clsRIM(bytes)) foreach (var entry in archive.GetResourceInfoList()) { var resource = current.Resources[entry.Index]; result.Add(new ArchiveEntryLayout { Name = resource.Name,Type = resource.Type,ResourceId = entry.UnsignedResourceID,Offset = entry.DataOffset,Length = entry.DataLength }); } }
            else { using (var archive = new clsERF(bytes)) foreach (var entry in archive.GetResourceInfoList()) { var resource = current.Resources[entry.Index]; result.Add(new ArchiveEntryLayout { Name = resource.Name,Type = resource.Type,ResourceId = unchecked((uint)entry.ResourceID),Offset = entry.DataOffset,Length = entry.DataLength }); } }
            return result.AsReadOnly();
        }
        /// <summary>Prepares selected current buffer entries for flat extraction without saving the archive. Source-buffer changes invalidate the plan; replacements receive backups.</summary>
        public ResourceExtractionPlan PrepareExtraction(IEnumerable<string> names,string directory,ResourceImportConflict conflict,Action<string> ensureWritableOutput,CancellationToken cancellation = default(CancellationToken))
        {
            if (names == null) throw new ArgumentNullException("names"); if (!Enum.IsDefined(typeof(ResourceImportConflict),conflict)) throw new ArgumentOutOfRangeException("conflict");
            var requested = names.Distinct(StringComparer.OrdinalIgnoreCase).Take(10001).ToArray(); if (requested.Length == 0 || requested.Length > 10000) throw new ArgumentException("Select between 1 and 10000 entries.");
            string root = Path.GetFullPath(directory); var snapshot = current; var result = new ResourceExtractionPlan(); var plan = result.transaction; plan.guard = ensureWritableOutput; plan.backup = true; long originalSize = 0,payloadSize = 0;
            plan.sourceChecks.Add(() => { if (!ReferenceEquals(current,snapshot)) throw new InvalidOperationException("The archive buffer changed after extraction was prepared."); });
            var outputs = new HashSet<string>(StringComparer.OrdinalIgnoreCase); var resources = current.Resources.ToDictionary(r => r.Name,StringComparer.OrdinalIgnoreCase);
            foreach (string name in requested) {
                cancellation.ThrowIfCancellationRequested(); ArchiveResource entry; if (!resources.TryGetValue(name,out entry)) throw new FileNotFoundException("Archive entry not found: " + name);
                payloadSize += entry.Length; if (entry.Length > 64*1024*1024 || payloadSize > 256L*1024*1024) throw new InvalidDataException("Extraction exceeds 64 MiB per entry or 256 MiB total.");
                string path = ResourceImportService.Under(root,entry.Name); Func<string,bool> occupied = p => outputs.Contains(p) || File.Exists(p) || Directory.Exists(p);
                var item = new ResourceImportItem { Source = Name + " :: " + entry.Name,Destination = path,Status = "Prepared",Details = "Current in-memory resource bytes." }; plan.items.Add(item);
                if (occupied(path)) {
                    if (conflict == ResourceImportConflict.Abort) throw new IOException("Extraction destination exists: " + path);
                    if (conflict == ResourceImportConflict.Skip) { item.Status = "Skipped: destination exists"; continue; }
                    if (conflict == ResourceImportConflict.Rename) { path = ResourceImportService.Rename(path,occupied,false); item.Destination = path; item.Details += " Filename changed; embedded references are unchanged."; }
                    else item.ReplacesExisting = true;
                }
                if (String.Equals(path,SourcePath,StringComparison.OrdinalIgnoreCase)) throw new IOException("Extraction cannot overwrite its source archive.");
                if (Directory.Exists(path)) throw new IOException("A directory occupies the output filename."); ResourceImportService.NoLinks(path); if (ensureWritableOutput != null) ensureWritableOutput(path);
                byte[] original = File.Exists(path) ? ResourceImportService.Read(path,(int)(256L*1024*1024-originalSize)) : null; originalSize += original == null ? 0 : original.Length; outputs.Add(path);
                plan.writes.Add(new ResourceImportPlan.Write { Path = path,Bytes = entry.GetBytes(),Original = original });
            }
            return result;
        }
    }
}
