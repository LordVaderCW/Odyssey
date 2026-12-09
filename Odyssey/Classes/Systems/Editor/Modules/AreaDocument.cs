// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using Odyssey.Classes.Systems.Editor.Archives;
using Odyssey.Classes.Systems.FileFormats;
using Odyssey.Classes.Systems.Resources;

namespace Odyssey.Classes.Systems.Editor.Modules
{
    /// <summary>An area and its resource buffer, with one history across ARE/GIT/LYT/VIS/PTH and imported assets.</summary>
    public sealed partial class AreaDocument
    {
        private Dictionary<string, ArchiveResource> saved;
        /// <summary>Underlying transactional resource buffer. Its RIM container is internal; SaveFolder exports resources.</summary>
        public ArchiveDocument Resources { get; private set; }
        /// <summary>Shared ARE/GIT/LYT/VIS/PTH resource reference, without extension.</summary>
        public string ResRef { get; private set; }
        /// <summary>Selected game: K1=0, K2=1, unspecified=-1.</summary>
        public int GameIndex { get; private set; }
        /// <summary>Folder of an opened/saved standalone area, or empty for an embedded/unsaved area.</summary>
        public string SourceDirectory { get; private set; }
        /// <summary>Optional read-only fallback for game/module layout, visibility, path or model resources. Supplied resources are copied into this buffer only when edited/imported.</summary>
        public Func<string, ArchiveResource> ResolveResource { get; set; }
        /// <summary>Finds a buffered resource before consulting the host's matching-game fallback.</summary>
        public ArchiveResource FindResource(string name)
        {
            var buffered = Resources.Find(name); if (buffered != null) return buffered;
            if (Path.GetFileName(name) != name) throw new ArgumentException("Resource names cannot contain directories.", "name");
            if (!String.IsNullOrEmpty(SourceDirectory)) { string path = Path.Combine(SourceDirectory, name); if (File.Exists(path)) { if (new FileInfo(path).Length > 67108864) throw new InvalidDataException("Area resource exceeds 64 MiB: " + path); return ArchiveResource.FromFileName(name, File.ReadAllBytes(path)); } }
            return ResolveResource == null ? null : ResolveResource(name);
        }
        /// <summary>Creates empty area metadata and placements. Room/layout assets are required before gameplay.</summary>
        public static AreaDocument Create(string resref, int gameIndex)
        { var module = ModuleDocument.Create("area.mod", gameIndex); module.CreateArea(resref, resref); return Load(resref, module.Archive.Resources.Where(resource => resource.Extension != "ifo"), gameIndex, false); }
        /// <summary>Loads supplied independent resource copies; include related scripts/templates when editing an embedded area.</summary>
        public static AreaDocument Load(string resref, IEnumerable<ArchiveResource> resources, int gameIndex, bool readOnly)
        {
            ArchiveResource.ValidateName(resref); var archive = ArchiveDocument.Create("area.rim", "RIM"); archive.Apply(edit => { foreach (var resource in resources) edit.Put(resource, false); });
            var result = new AreaDocument { Resources = ArchiveDocument.Load(archive.GetBytes(), "area.rim", readOnly), ResRef = resref, SourceDirectory = "" }; result.SelectGame(gameIndex); result.ReadAre(); result.CaptureBaseline(); return result;
        }
        /// <summary>Opens an ARE and matching same-directory GIT/LYT/VIS/PTH companions. It does not write any input.</summary>
        public static AreaDocument LoadFile(string arePath, int gameIndex, bool readOnly)
        {
            string path = Path.GetFullPath(arePath); if (!Path.GetExtension(path).Equals(".are", StringComparison.OrdinalIgnoreCase)) throw new ArgumentException("Open the area's ARE resource."); var entries = new List<ArchiveResource>();
            foreach (string extension in new[] { "are", "git", "lyt", "vis", "pth" }) { string file = Path.ChangeExtension(path, extension); if (File.Exists(file)) { if (new FileInfo(file).Length > 67108864) throw new InvalidDataException("Area resource exceeds 64 MiB: " + file); entries.Add(ArchiveResource.FromFileName(Path.GetFileName(file), File.ReadAllBytes(file))); } }
            var result = Load(Path.GetFileNameWithoutExtension(path), entries, gameIndex, readOnly); result.SourceDirectory = Path.GetDirectoryName(path); return result;
        }
        /// <summary>Changes interpretation context without modifying resource bytes.</summary>
        public void SelectGame(int gameIndex) { if (gameIndex < -1 || gameIndex > 1) throw new ArgumentOutOfRangeException("gameIndex"); GameIndex = gameIndex; }
        /// <summary>Reads an independent ARE model.</summary>
        public clsGFF ReadAre() { return ReadGff("are", false); }
        /// <summary>Reads GIT placements or an independent empty model when no GIT is present.</summary>
        public clsGFF ReadGit() { return ReadGff("git", true); }
        /// <summary>Finds the GIT AreaProperties structure containing audio/environment settings, or -1. Create only inside an EditGit transaction.</summary>
        public static int GetAreaProperties(clsGFF model, bool create)
        { if (model == null) throw new ArgumentNullException("model"); var field = model.FindStructureField(model.RootStructure, "AreaProperties"); if (field != null) { if (field.Type != GFFField.GFF_Struct) throw new InvalidDataException("GIT AreaProperties must be a structure."); return Convert.ToInt32(field.value); } if (!create) return -1; int index = model.AddStructure(new GFF_Struct(0, 100)); model.AddFieldToStructure(model.RootStructure, "AreaProperties", GFFField.GFF_Struct, index); return index; }
        private clsGFF ReadGff(string extension, bool optional)
        { var resource = Resources.Find(ResRef + "." + extension); if (resource == null) { if (optional) return new clsGFF(GameIndex); throw new FileNotFoundException("Area is missing " + ResRef + "." + extension); } var model = new clsGFF(resource.GetBytes(), GameIndex, false); if (model.FileType.Trim() != extension.ToUpperInvariant()) throw new InvalidDataException(resource.Name + " has the wrong resource type header."); return model; }
        /// <summary>Commits an ARE edit as one resource-buffer transaction.</summary>
        public void EditAre(Action<clsGFF> edit) { EditGff("are", edit); }
        /// <summary>Commits a GIT edit, creating the missing placements resource only when edited.</summary>
        public void EditGit(Action<clsGFF> edit) { EditGff("git", edit); }
        private void EditGff(string extension, Action<clsGFF> edit)
        { if (edit == null) throw new ArgumentNullException("edit"); Resources.Apply(working => { var model = ReadGff(extension, extension == "git"); edit(model); byte[] bytes = model.ToByteArray(extension.ToUpperInvariant(), false); new clsGFF(bytes, GameIndex, false).ValidateStructures(); working.Put(ArchiveResource.FromFileName(ResRef + "." + extension, bytes), true); }); }
        /// <summary>Reads the supplied LYT or an independent empty layout when absent.</summary>
        public AreaLayout ReadLayout() { var resource = FindResource(ResRef + ".lyt"); return resource == null ? AreaLayout.Create() : AreaLayout.Parse(resource.GetBytes()); }
        /// <summary>Reads supplied VIS or an independent empty visibility table when absent.</summary>
        public AreaVisibility ReadVisibility() { var resource = FindResource(ResRef + ".vis"); return resource == null ? AreaVisibility.Create() : AreaVisibility.Parse(resource.GetBytes()); }
        /// <summary>Reads supplied PTH or an independent empty graph when absent. Dispose the returned graph.</summary>
        public AreaPathGraph ReadPaths() { var resource = FindResource(ResRef + ".pth"); return resource == null ? AreaPathGraph.Create(GameIndex) : AreaPathGraph.Parse(resource.GetBytes(), GameIndex); }
        /// <summary>Commits one room-layout edit into shared area history.</summary>
        public void EditLayout(Action<AreaLayout> edit) { Resources.Apply(working => { var layout = ReadLayout(); edit(layout); working.Put(ArchiveResource.FromFileName(ResRef + ".lyt", layout.GetBytes()), true); }); }
        /// <summary>Commits one path-graph edit into the shared area undo history.</summary>
        public void EditPaths(Action<AreaPathGraph> edit) { Resources.Apply(working => { using (var graph = ReadPaths()) { edit(graph); working.Put(ArchiveResource.FromFileName(ResRef + ".pth", graph.GetBytes()), true); } }); }
        /// <summary>Commits one visibility edit into shared area history.</summary>
        public void EditVisibility(Action<AreaVisibility> edit) { Resources.Apply(working => { var graph = ReadVisibility(); edit(graph); working.Put(ArchiveResource.FromFileName(ResRef + ".vis", graph.GetBytes()), true); }); }
        /// <summary>Imports/replaces an explicitly selected resource after type-specific area validation.</summary>
        public void PutResource(ArchiveResource resource, bool replace)
        { if (resource == null) throw new ArgumentNullException("resource"); if (resource.Name.Equals(ResRef + ".lyt", StringComparison.OrdinalIgnoreCase)) AreaLayout.Parse(resource.GetBytes()); else if (resource.Name.Equals(ResRef + ".vis", StringComparison.OrdinalIgnoreCase)) AreaVisibility.Parse(resource.GetBytes()); else if (resource.Name.Equals(ResRef + ".pth", StringComparison.OrdinalIgnoreCase)) using (var graph = AreaPathGraph.Parse(resource.GetBytes(), GameIndex)) { } Resources.Apply(edit => edit.Put(resource, replace)); }
        /// <summary>Checks known structural resources. This is not a walkability, script or runtime safety guarantee.</summary>
        public List<string> Validate()
        {
            var errors = new List<string>(); foreach (string extension in new[] { "are", "git", "lyt", "vis", "pth" }) { if (Resources.Find(ResRef + "." + extension) == null) continue; try { if (extension == "are" || extension == "git") ReadGff(extension, false).ValidateStructures(); else if (extension == "lyt") ReadLayout(); else if (extension == "vis") ReadVisibility(); else using (var graph = ReadPaths()) { } } catch (Exception error) { errors.Add(ResRef + "." + extension + ": " + error.Message); } }
            if (Resources.Find(ResRef + ".are") == null) errors.Add("Area definition is missing: " + ResRef + ".are.");
            if (Resources.Find(ResRef + ".git") == null) errors.Add("Area placements are missing: " + ResRef + ".git."); else try { errors.AddRange(AreaInstances.Validate(ReadGit())); } catch (Exception error) { errors.Add(error.Message); } return errors;
        }
        private void CaptureBaseline() { saved = Resources.Resources.ToDictionary(resource => resource.Name, resource => resource, StringComparer.OrdinalIgnoreCase); }
        /// <summary>Applies only changed/new/deleted resources to a containing archive, verifying affected entries against the opened baseline first. Unrelated parent edits are retained.</summary>
        public void SaveToArchive(ArchiveDocument destination)
        {
            if (destination == null) throw new ArgumentNullException("destination"); if (Resources.IsReadOnly) throw new InvalidOperationException("This area is read-only. Save a separate copy before editing.");
            var current = Resources.Resources.ToDictionary(resource => resource.Name, resource => resource, StringComparer.OrdinalIgnoreCase); var names = saved.Keys.Union(current.Keys, StringComparer.OrdinalIgnoreCase).Where(name => !Same(Find(saved, name), Find(current, name))).ToArray();
            destination.Apply(edit => { foreach (string name in names) if (!Same(Find(saved, name), edit.Find(name))) throw new IOException("The containing archive changed " + name + " after this area was opened. Reopen the area before saving."); foreach (string name in names) { ArchiveResource resource; if (current.TryGetValue(name, out resource)) edit.Put(resource, true); else edit.Remove(name); } }); Resources.AcceptContainerSave(); CaptureBaseline();
        }
        private static ArchiveResource Find(Dictionary<string, ArchiveResource> items, string name) { ArchiveResource value; return items.TryGetValue(name, out value) ? value : null; }
        private static bool Same(ArchiveResource first, ArchiveResource second) { return first == null || second == null ? first == second : first.Name.Equals(second.Name, StringComparison.OrdinalIgnoreCase) && first.Type == second.Type && first.GetBytes().SequenceEqual(second.GetBytes()); }
        /// <summary>Writes an explicit flat package with backups/rollback. Existing source files changed externally are refused; Save As to another folder can create an editable copy.</summary>
        /// <remarks>Hosts must guard every proposed output against protected game/project directories before calling. The returned list identifies every output/backup.</remarks>
        public ReadOnlyCollection<ResourcePackageOutput> SaveFolder(string directory, bool overwrite, bool backupExisting)
        {
            string full = Path.GetFullPath(directory).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar); bool sameFolder = !String.IsNullOrEmpty(SourceDirectory) && full.Equals(SourceDirectory.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar), StringComparison.OrdinalIgnoreCase);
            if (Resources.IsReadOnly && sameFolder) throw new InvalidOperationException("Choose a different folder for this read-only area.");
            if (sameFolder && saved.Keys.Any(name => Resources.Find(name) == null)) throw new InvalidOperationException("Resources were removed from this buffer. Save into a new folder to publish that reduced package; folder save does not delete existing assets.");
            if (sameFolder) foreach (var resource in Resources.Resources) { ArchiveResource prior; if (!saved.TryGetValue(resource.Name, out prior)) continue; string path = Path.Combine(full, resource.Name); if (!File.Exists(path) || !File.ReadAllBytes(path).SequenceEqual(prior.GetBytes())) throw new IOException("Area resource changed outside the editor: " + path + ". Reopen it or save into a separate folder."); }
            var outputs = ResourcePackageWriter.Write(full, Resources.Resources.ToDictionary(resource => resource.Name, resource => resource.GetBytes(), StringComparer.OrdinalIgnoreCase), overwrite, backupExisting);
            if (Resources.IsReadOnly) Resources = ArchiveDocument.Load(Resources.GetBytes(), "area.rim", false); else Resources.AcceptContainerSave(); SourceDirectory = full; CaptureBaseline(); return outputs;
        }
    }
}
