// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Xml;
using Odyssey.Classes.Systems.Editor.Archives;
using Odyssey.Classes.Systems.FileFormats;
using Odyssey.Classes.Systems.ScriptSystem;
using Odyssey.Classes.Systems.Resources;

namespace Odyssey.Classes.Systems.Editor.Modules
{
    /// <summary>Explicit packaging choices for a module snapshot.</summary>
    public sealed class ModuleBuildOptions
    {
        /// <summary>MOD, RIM, or Directory.</summary>
        public string Format { get; set; }
        /// <summary>Destination archive filename or new extracted directory.</summary>
        public string OutputPath { get; set; }
        /// <summary>Checks IFO/area/entry structure before publication.</summary>
        public bool Validate { get; set; }
        /// <summary>Compiles NSS resources with main/StartingConditional using the explicit compiler profile.</summary>
        public bool CompileScripts { get; set; }
        /// <summary>Copies explicitly referenced scripts, dialogues and item/placement templates resolved by the caller.</summary>
        public bool IncludeKnownDependencies { get; set; }
        /// <summary>Retains NSS source files in the published module.</summary>
        public bool IncludeSourceScripts { get; set; }
        /// <summary>Allows existing output files to be replaced. Existing extracted directories are always refused.</summary>
        public bool Overwrite { get; set; }
        /// <summary>Creates unique backups of replaced output files.</summary>
        public bool Backup { get; set; }
        /// <summary>Writes a versioned XML inventory of packaged resource hashes.</summary>
        public bool WriteManifest { get; set; }
        /// <summary>Writes a human-readable build report.</summary>
        public bool WriteReport { get; set; }
        /// <summary>Creates a validated MOD build retaining sources, with backups and reports enabled.</summary>
        public ModuleBuildOptions() { Format = "MOD"; Validate = IncludeSourceScripts = Backup = WriteManifest = WriteReport = true; }
    }
    /// <summary>An explicitly recognized GFF dependency, not an inferred runtime script path.</summary>
    public sealed class ModuleDependency
    {
        /// <summary>Referencing archive resource.</summary>
        public string Owner { get; internal set; }
        /// <summary>Referenced flat resource filename.</summary>
        public string Name { get; internal set; }
        /// <summary>Whether the resource exists in the module.</summary>
        public bool InModule { get; internal set; }
        /// <summary>Whether the caller's fallback resolver found the resource.</summary>
        public bool Resolved { get; internal set; }
    }
    /// <summary>One published output, with the hash of bytes written by this build.</summary>
    public sealed class ModuleBuildArtifact
    {
        /// <summary>Absolute output filename.</summary>
        public string Path { get; internal set; }
        /// <summary>SHA-256 of this build's content.</summary>
        public string SHA256 { get; internal set; }
        /// <summary>Backup of a previous output, or empty when none was replaced.</summary>
        public string BackupPath { get; internal set; }
    }
    /// <summary>Packaging result with exact outputs for a guarded Clean command.</summary>
    public sealed class ModuleBuildResult
    {
        /// <summary>Target game of this build: K1=0, K2=1, unspecified=-1.</summary>
        public int GameIndex { get; internal set; }
        internal readonly List<ModuleBuildArtifact> Written = new List<ModuleBuildArtifact>();
        /// <summary>Whether publication and requested reports all completed.</summary>
        public bool Success { get; internal set; }
        /// <summary>Whether cancellation stopped preparation before publication.</summary>
        public bool Cancelled { get; internal set; }
        /// <summary>Output archive or extracted directory.</summary>
        public string OutputPath { get; internal set; }
        /// <summary>Parent under which all published files reside.</summary>
        public string OutputDirectory { get; internal set; }
        /// <summary>Number of packaged resources.</summary>
        public int ResourceCount { get; internal set; }
        /// <summary>Elapsed preparation/publication time.</summary>
        public TimeSpan Duration { get; internal set; }
        /// <summary>Published artifacts, also retained when report writing fails after archive publication.</summary>
        public ReadOnlyCollection<ModuleBuildArtifact> Artifacts { get { return Written.AsReadOnly(); } }
        /// <summary>Human-readable progress, limitations and failures.</summary>
        public List<string> Messages { get; private set; }
        /// <summary>Creates an empty build result.</summary>
        public ModuleBuildResult() { Messages = new List<string>(); OutputPath = OutputDirectory = ""; GameIndex = -1; }
    }
    /// <summary>Builds independent module snapshots and inventories without writing source modules or installed games implicitly.</summary>
    public static class ModuleBuildService
    {
        /// <summary>Finds explicit GFF script/dialogue/item/placement references. Dynamic script choices, model/texture chains and external module links are not inferred.</summary>
        public static ReadOnlyCollection<ModuleDependency> InspectDependencies(ModuleDocument module, Func<string, ArchiveResource> resolve, CancellationToken cancel)
        {
            var result = new List<ModuleDependency>(); var local = module.Archive.Resources.ToDictionary(r => r.Name, r => r, StringComparer.OrdinalIgnoreCase);
            foreach (var resource in module.Archive.Resources)
            {
                cancel.ThrowIfCancellationRequested(); foreach (string name in ReferenceNames(resource, module.GameIndex).Distinct(StringComparer.OrdinalIgnoreCase))
                { bool inside = local.ContainsKey(name); result.Add(new ModuleDependency { Owner = resource.Name, Name = name, InModule = inside, Resolved = inside || resolve != null && resolve(name) != null }); }
            }
            return result.AsReadOnly();
        }
        internal static IEnumerable<string> ReferenceNames(ArchiveResource resource, int game)
        {
            if (!new[] { "ifo", "are", "git", "dlg", "utc", "uti", "utp", "utd", "utm", "uts", "utt", "utw", "ute" }.Contains(resource.Extension)) yield break;
            var model = new clsGFF(resource.Data, game, false);
            foreach (var structure in model.GetStructures()) foreach (var field in structure.fields)
            {
                string value = field.value as string; if (field.Type != GFFField.GFF_CResRef || String.IsNullOrWhiteSpace(value)) continue;
                string ext = field.label.StartsWith("Mod_On", StringComparison.Ordinal) || field.label.StartsWith("On", StringComparison.Ordinal) || field.label.StartsWith("Script", StringComparison.Ordinal) || field.label == "Active" || field.label == "Active2" ? "ncs" : field.label == "Conversation" ? "dlg" : field.label == "InventoryRes" || field.label == "EquippedRes" ? "uti" : null;
                if (ext != null) { ArchiveResource.ValidateName(value); yield return value + "." + ext; }
            }
            if (resource.Extension == "git")
            {
                var types = new Dictionary<string, string> { { "Creature List", "utc" }, { "Door List", "utd" }, { "Placeable List", "utp" }, { "StoreList", "utm" }, { "SoundList", "uts" }, { "TriggerList", "utt" }, { "WaypointList", "utw" }, { "Encounter List", "ute" } };
                foreach (var pair in types) { var list = model.FindStructureField(model.RootStructure, pair.Key); if (list == null || list.Type != GFFField.GFF_List) continue; foreach (int index in ((GFFList)list.value).structIndices) { var reference = model.FindStructureField(model.GetStructureAt(index), pair.Key == "StoreList" ? "ResRef" : "TemplateResRef"); string value = reference == null ? "" : reference.value as string; if (!String.IsNullOrWhiteSpace(value)) { ArchiveResource.ValidateName(value); yield return value + "." + pair.Value; } } }
            }
        }
        /// <summary>Builds a frozen source copy. Resolve supplies matching-game resources; compiler is required only when CompileScripts is true.</summary>
        /// <remarks>Cancellation is honoured through preparation. Once publication begins it finishes the selected output set; a partial I/O failure lists already-written artifacts explicitly.</remarks>
        public static ModuleBuildResult Build(ModuleDocument source, ModuleBuildOptions options, Func<string, ArchiveResource> resolve, ScriptCompilerProfile compiler, CancellationToken cancel)
        {
            if (source == null || options == null) throw new ArgumentNullException(); var result = new ModuleBuildResult { GameIndex = source.GameIndex }; var timer = System.Diagnostics.Stopwatch.StartNew();
            try
            {
                cancel.ThrowIfCancellationRequested(); if (source.GameIndex < 0) throw new InvalidOperationException("Select K1 or K2 before building a module.");
                if (!new[] { "MOD", "RIM", "Directory" }.Contains(options.Format)) throw new ArgumentException("Choose MOD, RIM or Directory output.");
                string output = System.IO.Path.GetFullPath(options.OutputPath); bool directory = options.Format == "Directory"; result.OutputPath = output; result.OutputDirectory = directory ? output : System.IO.Path.GetDirectoryName(output);
                if (!directory) ArchiveResource.ValidateName(System.IO.Path.GetFileNameWithoutExtension(output)); CheckNoLinks(output);
                if (directory && (System.IO.Directory.Exists(output) || File.Exists(output))) throw new IOException("Choose a new directory for extracted output; existing directories are not overwritten.");
                if (!directory && !System.IO.Path.GetExtension(output).Equals("." + options.Format, StringComparison.OrdinalIgnoreCase)) throw new ArgumentException("The output extension must match " + options.Format + ".");
                var module = ModuleDocument.Load(source.Archive.GetBytes(), source.Archive.Name, source.GameIndex, false);
                if (options.Validate) { var errors = module.Validate(); if (errors.Count > 0) throw new InvalidDataException(String.Join(Environment.NewLine, errors.ToArray())); }
                result.Messages.Add("Packaging a snapshot of " + source.Archive.Name + " for K" + (source.GameIndex + 1) + ". Source module is unchanged.");
                result.Messages.Add("Structural/dependency checks do not establish runtime safety. Dynamic script resources and model/texture dependencies require separate review.");
                foreach (var area in module.Archive.Resources.Where(r => r.Extension == "are"))
                {
                    var model = new clsGFF(area.GetBytes(), module.GameIndex, false); var rooms = model.FindStructureField(model.RootStructure, "Rooms");
                    if (rooms == null || rooms.Type != GFFField.GFF_List || ((GFFList)rooms.value).structIndices.Count == 0) result.Messages.Add("Area " + area.Name + " has no room geometry references. Metadata-only areas are not ready for gameplay.");
                }
                if (options.IncludeKnownDependencies)
                {
                    var queue = new Queue<ArchiveResource>(module.Archive.Resources); var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    while (queue.Count > 0)
                    {
                        cancel.ThrowIfCancellationRequested(); var owner = queue.Dequeue(); foreach (string name in ReferenceNames(owner, module.GameIndex))
                        {
                            if (!seen.Add(name) || module.Archive.Find(name) != null) continue; if (seen.Count > 10000) throw new InvalidDataException("Dependency closure exceeds 10,000 references.");
                            var resource = resolve == null ? null : resolve(name); if (resource == null) { result.Messages.Add("Review missing dependency: " + owner.Name + " -> " + name); continue; }
                            if (!resource.Name.Equals(name, StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException("Dependency resolver returned a different resource for " + name);
                            module.Archive.Apply(edit => edit.Put(resource, false)); queue.Enqueue(resource); result.Messages.Add("Included dependency: " + name);
                        }
                    }
                }
                if (options.CompileScripts)
                {
                    if (compiler == null) throw new InvalidOperationException("Configure the Script Editor compiler before building scripts.");
                    string compileDirectory = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(output), ".module-build", Guid.NewGuid().ToString("N"));
                    foreach (var resource in module.Archive.Resources.Where(r => r.Extension == "nss").ToArray())
                    {
                        cancel.ThrowIfCancellationRequested(); var nss = new ScriptSource(resource.Name, resource.Data, "Module / " + resource.Name); var analysis = ScriptAnalysis.Inspect(nss.ReadText(), nss.Name);
                        if (!analysis.Symbols.Any(s => s.Kind == "Function" && (s.Name == "main" || s.Name == "StartingConditional"))) continue;
                        var dependencies = ScriptDependencySet.Resolve(nss, name => {
                            var r = module.Archive.Find(name); if (r != null) return new ScriptSource(r.Name, r.Data, "Module / " + r.Name);
                            foreach (string folder in (compiler.IncludeDirectories ?? "").Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries)) { string path = System.IO.Path.Combine(System.IO.Path.GetFullPath(folder.Trim()), name); if (File.Exists(path)) { if (new FileInfo(path).Length > 8388608) throw new InvalidDataException("Script include exceeds 8 MiB: " + path); return new ScriptSource(name, File.ReadAllBytes(path), path); } }
                            r = resolve == null ? null : resolve(name); return r == null ? null : new ScriptSource(r.Name, r.Data, "Game / " + r.Name);
                        }, true, cancel);
                        var built = ScriptBuildService.Compile(compiler, dependencies, resource.Name, source.GameIndex, compileDirectory, false, false, false, cancel);
                        if (built.Cancelled) throw new OperationCanceledException(cancel); if (!built.Success) throw new InvalidDataException("Script compilation failed for " + resource.Name + ": " + String.Join(Environment.NewLine, built.Diagnostics.Select(d => d.ToString()).ToArray()) + Environment.NewLine + built.Output);
                        module.Archive.Apply(edit => edit.Put(ArchiveResource.FromFileName(resource.ResRef + ".ncs", File.ReadAllBytes(built.OutputPath)), true)); result.Messages.Add("Compiled " + resource.Name + ".");
                    }
                }
                if (!options.IncludeSourceScripts) module.Archive.Apply(edit => { foreach (var r in edit.Resources.Where(r => r.Extension == "nss").ToArray()) edit.Remove(r.Name); });
                result.ResourceCount = module.Archive.Resources.Count;
                if (directory && module.Archive.Format != "RIM") result.Messages.Add("Extracted resources do not carry archive header/localized-description metadata; the original archive retains it.");
                var files = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);
                if (directory) foreach (var resource in module.Archive.Resources) files.Add(System.IO.Path.Combine(output, resource.Name), resource.Data);
                else files.Add(output, module.Archive.Serialize(options.Format));
                if (options.WriteManifest) files.Add(directory ? System.IO.Path.Combine(output, "module.manifest.xml") : output + ".manifest.xml", Manifest(module, options.Format));
                if (options.WriteReport) files.Add(directory ? System.IO.Path.Combine(output, "module.build.txt") : output + ".build.txt", new UTF8Encoding(false).GetBytes(String.Join(Environment.NewLine, result.Messages.ToArray()) + Environment.NewLine + "Packaged resources: " + result.ResourceCount));
                foreach (string path in files.Keys) { CheckNoLinks(path); if (!options.Overwrite && File.Exists(path)) throw new IOException("Output already exists: " + path); }
                cancel.ThrowIfCancellationRequested(); // Publication boundary: do not cancel between the archive and its requested reports.
                foreach (var file in files) { string backup = ResourceFileWriter.Write(file.Key, file.Value, options.Overwrite, options.Backup); result.Written.Add(new ModuleBuildArtifact { Path = file.Key, SHA256 = Hash(file.Value), BackupPath = backup ?? "" }); }
                result.Success = true; result.Messages.Add("Build published: " + output);
            }
            catch (OperationCanceledException) { result.Cancelled = true; result.Messages.Add("Build cancelled before publication. Previous outputs were retained."); }
            catch (Exception error) { result.Messages.Add("Build failed: " + error.Message); if (result.Written.Count > 0) result.Messages.Add("Partial publication: " + result.Written.Count + " files were already written. See the artifact list; source modules remain unchanged."); }
            finally { result.Duration = timer.Elapsed; }
            return result;
        }
        private static byte[] Manifest(ModuleDocument module, string format)
        {
            using (var stream = new MemoryStream())
            {
                using (var writer = XmlWriter.Create(stream, new XmlWriterSettings { Encoding = new UTF8Encoding(false), Indent = true, CloseOutput = false }))
                { writer.WriteStartElement("ModuleBuildManifest"); writer.WriteAttributeString("Version", "1"); writer.WriteAttributeString("Game", "K" + (module.GameIndex + 1)); writer.WriteAttributeString("Format", format); foreach (var resource in module.Archive.Resources) { writer.WriteStartElement("Resource"); writer.WriteAttributeString("Name", resource.Name); writer.WriteAttributeString("Type", resource.Type.ToString()); writer.WriteAttributeString("Bytes", resource.Length.ToString()); writer.WriteAttributeString("SHA256", Hash(resource.Data)); writer.WriteEndElement(); } writer.WriteEndElement(); }
                return stream.ToArray();
            }
        }
        private static string Hash(byte[] bytes) { using (var hash = SHA256.Create()) return BitConverter.ToString(hash.ComputeHash(bytes)).Replace("-", ""); }
        private static void CheckNoLinks(string path)
        { for (var item = new FileInfo(System.IO.Path.GetFullPath(path)); item != null; item = item.Directory == null ? null : new FileInfo(item.Directory.FullName)) if ((File.Exists(item.FullName) || System.IO.Directory.Exists(item.FullName)) && (File.GetAttributes(item.FullName) & FileAttributes.ReparsePoint) != 0) throw new IOException("Choose a build location without file/directory links: " + item.FullName); }
        /// <summary>Deletes only this result's published files after verifying all paths and hashes. Edited artifacts are never deleted; backups and build workspaces remain.</summary>
        public static void Clean(ModuleBuildResult result)
        {
            if (result == null || String.IsNullOrWhiteSpace(result.OutputDirectory)) throw new ArgumentException("Choose a recorded build result.");
            string root = System.IO.Path.GetFullPath(result.OutputDirectory).TrimEnd(System.IO.Path.DirectorySeparatorChar) + System.IO.Path.DirectorySeparatorChar;
            foreach (var artifact in result.Written)
            {
                string path = System.IO.Path.GetFullPath(artifact.Path); if (!path.StartsWith(root, StringComparison.OrdinalIgnoreCase)) throw new IOException("A build artifact is outside the recorded output directory."); CheckNoLinks(path);
                if (File.Exists(path) && Hash(File.ReadAllBytes(path)) != artifact.SHA256) throw new IOException("This artifact was edited after the build and will not be deleted: " + path);
            }
            foreach (var artifact in result.Written) if (File.Exists(artifact.Path)) File.Delete(artifact.Path);
        }
    }
}
