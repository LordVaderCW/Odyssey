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
using Odyssey.Classes.Systems.Editor.Modules;
using Odyssey.Classes.Systems.Resources.Search;

namespace Odyssey.Classes.Systems.Resources
{
    /// <summary>Explicit options for extracting resource bytes to an independent directory.</summary>
    public sealed class ResourceExtractionOptions
    {
        /// <summary>Output directory.</summary>
        public string Directory { get; set; }
        /// <summary>Group output by uppercase extension.</summary>
        public bool OrganiseByType { get; set; }
        /// <summary>Add a source-container/directory name below the output root.</summary>
        public bool PreserveContainerNames { get; set; }
        /// <summary>Include known GFF script/dialogue/item/placement dependencies. This does not infer dynamic scripts or model/texture chains.</summary>
        public bool IncludeDependencies { get; set; }
        /// <summary>Create a uniquely named XML inventory with source paths, output hashes and coverage.</summary>
        public bool GenerateManifest { get; set; }
        /// <summary>How to handle existing output files. Replacements always receive backups.</summary>
        public ResourceImportConflict Conflict { get; set; }
        /// <summary>Host output protection, checked before preparation and publication.</summary>
        public Action<string> EnsureWritableOutput { get; set; }
    }
    /// <summary>A prepared extraction batch backed by the import writer's source checks and rollback.</summary>
    public sealed class ResourceExtractionPlan
    {
        internal readonly ResourceImportPlan transaction = new ResourceImportPlan();
        internal readonly List<string> messages = new List<string>();
        /// <summary>Prepared/skipped resource outputs.</summary>
        public ReadOnlyCollection<ResourceImportItem> Items { get { return transaction.Items; } }
        /// <summary>Dependency coverage, unresolved references and other limitations.</summary>
        public ReadOnlyCollection<string> Messages { get { return messages.AsReadOnly(); } }
        /// <summary>Concrete existing files that will be replaced.</summary>
        public string[] ReplacedFiles { get { return transaction.ReplacedFiles; } }
        /// <summary>Created backups.</summary>
        public string[] Backups { get { return transaction.Backups; } }
        /// <summary>Generated XML inventory path, or null.</summary>
        public string ManifestPath { get; internal set; }
        /// <summary>Publishes a reviewed batch once. Cancellation and failure roll back completed writes when no external edit intervenes.</summary>
        public void Apply(CancellationToken cancellation,Action<int> progress = null) { transaction.Apply(cancellation,progress); foreach (var item in transaction.items.Where(i => i.Status == "Imported")) item.Status = "Extracted"; }
    }
    /// <summary>Extracts exact resource bytes with explicit conflicts, bounded dependency closure, provenance and rollback.</summary>
    public static class ResourceExtractionService
    {
        /// <summary>Returns the supported explicit GFF dependency names; dynamic resources and model/texture chains are outside this check.</summary>
        public static string[] KnownReferences(string name,byte[] bytes,int gameIndex)
        {
            if (!new[] { ".ifo",".are",".git",".dlg",".utc",".uti",".utp",".utd",".utm",".uts",".utt",".utw",".ute" }.Contains(Path.GetExtension(name).ToLowerInvariant())) return new string[0];
            return ModuleBuildService.ReferenceNames(ArchiveResource.FromFileName(name,bytes),gameIndex < 0 ? 0 : gameIndex).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
        }
        /// <summary>Prepares at most 10000 resources/256 MiB, reading no individual payload over 64 MiB. Existing bytes retained for rollback are also limited to 256 MiB. Preparation writes nothing.</summary>
        public static ResourceExtractionPlan Prepare(IEnumerable<DiscoveredResource> resources,ResourceExtractionOptions options,clsResourceManager manager,Func<DiscoveredResource,string,DiscoveredResource> resolve,CancellationToken cancellation)
        {
            if (resources == null || options == null || manager == null) throw new ArgumentNullException(); if (!Enum.IsDefined(typeof(ResourceImportConflict),options.Conflict)) throw new ArgumentOutOfRangeException("Conflict");
            var selected = resources.Take(10001).ToArray(); if (selected.Length == 0 || selected.Length > 10000) throw new InvalidDataException("Select between 1 and 10000 resources.");
            string root = Path.GetFullPath(options.Directory); ResourceImportService.NoLinks(root);
            var plan = new ResourceExtractionPlan(); plan.transaction.guard = options.EnsureWritableOutput; plan.transaction.backup = true;
            var queue = new Queue<DiscoveredResource>(selected); var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase); var outputs = new HashSet<string>(StringComparer.OrdinalIgnoreCase); var sourcePaths = new HashSet<string>(selected.Select(r => Path.GetFullPath(r.Path)),StringComparer.OrdinalIgnoreCase);
            long bytesTotal = 0,originalTotal = 0; int references = 0; var provenance = new List<Tuple<DiscoveredResource,string,byte[]>>();
            if (options.IncludeDependencies) plan.messages.Add("Dependency coverage: explicit GFF scripts, conversations, inventory/equipment and GIT placements. Source container/directory is preferred, then matching-game Override and KEY/BIF. Dynamic resources, model/texture chains and other module globals are not inferred.");
            while (queue.Count > 0) {
                cancellation.ThrowIfCancellationRequested(); var resource = queue.Dequeue(); string identity = resource.GameIndex + "|" + resource.Path + "|" + resource.Name + "|" + (resource.Entry == null ? "file" : resource.Entry.ResourceID.ToString());
                if (!seen.Add(identity)) continue; if (seen.Count > 10000) throw new InvalidDataException("Dependency closure exceeds 10000 resources.");
                sourcePaths.Add(Path.GetFullPath(resource.Path)); byte[] bytes = resource.Read(manager,64*1024*1024); bytesTotal += bytes.Length; if (bytesTotal > 256L*1024*1024) throw new InvalidDataException("Extraction payloads exceed 256 MiB.");
                plan.transaction.sourceChecks.Add(resource.EnsureUnchanged);
                if (options.IncludeDependencies) {
                    try { foreach (string name in KnownReferences(resource.Name,bytes,resource.GameIndex)) { if (++references > 100000 || queue.Count >= 10000) throw new InvalidDataException("Dependency reference/queue limit reached; remaining references were not checked."); var dependency = resolve == null ? null : resolve(resource,name); if (dependency == null) { if (plan.messages.Count < 1000) plan.messages.Add("Unresolved: " + resource.Name + " -> " + name); } else { if (!dependency.Name.Equals(name,StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException("Dependency resolver returned a different resource name."); queue.Enqueue(dependency); } } }
                    catch (Exception e) { if (e is OperationCanceledException) throw; if (!(e is IOException || e is InvalidDataException || e is ArgumentException || e is FormatException || e is OverflowException)) throw; if (plan.messages.Count < 1000) plan.messages.Add("Dependencies not fully checked for " + resource.Name + ": " + e.Message); }
                }
                string relative = resource.Name; ResourceImportService.Relative(relative); if (Path.GetFileName(relative) != relative) throw new InvalidDataException("Resource filename contains a directory.");
                if (options.OrganiseByType) relative = Path.Combine(Path.GetExtension(relative).TrimStart('.').ToUpperInvariant(),relative);
                if (options.PreserveContainerNames) relative = Path.Combine(resource.Entry == null ? new DirectoryInfo(Path.GetDirectoryName(resource.Path)).Name : Path.GetFileNameWithoutExtension(resource.Path),relative);
                string output = ResourceImportService.Under(root,relative);
                var row = new ResourceImportItem { Source = resource.Path + (resource.Entry == null ? "" : " :: " + resource.Name),Destination = output,Status = "Prepared",Details = "Exact resource bytes; no format conversion." }; plan.transaction.items.Add(row);
                Func<string,bool> occupied = value => outputs.Contains(value) || File.Exists(value) || Directory.Exists(value);
                if (occupied(output)) {
                    if (options.Conflict == ResourceImportConflict.Abort) throw new IOException("Extraction destination conflict: " + output);
                    if (options.Conflict == ResourceImportConflict.Skip) { row.Status = "Skipped: destination exists"; continue; }
                    if (options.Conflict == ResourceImportConflict.Rename) { output = ResourceImportService.Rename(output,occupied,false); row.Destination = output; row.Details += " Renamed filename only; embedded references are unchanged."; }
                    else { if (outputs.Contains(output)) throw new IOException("Multiple queued resources target " + output + ". Preserve container names, rename, or choose one copy."); row.ReplacesExisting = true; }
                }
                outputs.Add(output); if (Directory.Exists(output)) throw new IOException("A directory occupies the output filename: " + output);
                ResourceImportService.NoLinks(output); if (plan.transaction.guard != null) plan.transaction.guard(output);
                byte[] original = null; if (File.Exists(output)) { original = ResourceImportService.Read(output,(int)(256L*1024*1024-originalTotal)); originalTotal += original.Length; }
                plan.transaction.writes.Add(new ResourceImportPlan.Write { Path = output,Bytes = bytes,Original = original }); provenance.Add(Tuple.Create(resource,output,bytes));
            }
            foreach (var write in plan.transaction.writes) if (sourcePaths.Contains(write.Path)) throw new IOException("Extraction would overwrite a selected source: " + write.Path);
            if (options.GenerateManifest && provenance.Count > 0) {
                string path = Path.Combine(root,"extraction-" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss") + "-" + Guid.NewGuid().ToString("N") + ".xml"); if (plan.transaction.guard != null) plan.transaction.guard(path); ResourceImportService.NoLinks(path);
                byte[] xml; using (var stream = new MemoryStream()) { using (var writer = XmlWriter.Create(stream,new XmlWriterSettings { Indent = true,Encoding = new UTF8Encoding(false) })) {
                    writer.WriteStartElement("OdysseyExtraction"); writer.WriteAttributeString("schemaVersion","1");
                    foreach (var item in provenance) { writer.WriteStartElement("Resource"); writer.WriteAttributeString("name",item.Item1.Name); writer.WriteAttributeString("source",item.Item1.Path); writer.WriteAttributeString("game",item.Item1.GameIndex.ToString(System.Globalization.CultureInfo.InvariantCulture)); writer.WriteAttributeString("output",item.Item2.Substring(root.TrimEnd(Path.DirectorySeparatorChar).Length+1).Replace('\\','/')); writer.WriteAttributeString("bytes",item.Item3.Length.ToString(System.Globalization.CultureInfo.InvariantCulture)); using (var sha = SHA256.Create()) writer.WriteAttributeString("sha256",BitConverter.ToString(sha.ComputeHash(item.Item3)).Replace("-","")); writer.WriteEndElement(); }
                    foreach (var message in plan.messages) writer.WriteElementString("Coverage",message); writer.WriteEndElement();
                } xml = stream.ToArray(); }
                plan.ManifestPath = path; plan.transaction.writes.Add(new ResourceImportPlan.Write { Path = path,Bytes = xml });
            }
            cancellation.ThrowIfCancellationRequested(); return plan;
        }
    }
}
