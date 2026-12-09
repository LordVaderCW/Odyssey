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
using System.Xml.Serialization;
using Odyssey.Classes.Systems.Diagnostics;
using Odyssey.Classes.Systems.Editor.Archives;
using Odyssey.Classes.Systems.ModuleSystem;

namespace Odyssey.Classes.Systems.Resources
{
    /// <summary>Explicit action when an incoming resource collides with a destination.</summary>
    public enum ResourceImportConflict
    {
        /// <summary>Fail preparation without writing anything.</summary>
        Abort,
        /// <summary>Leave the destination unchanged and omit the incoming resource.</summary>
        Skip,
        /// <summary>Replace the destination; optional backups are controlled separately.</summary>
        Replace,
        /// <summary>Choose a free suffixed filename; embedded names and references are not rewritten.</summary>
        Rename
    }
    /// <summary>One loose input file and its optional directory-relative path.</summary>
    public sealed class ResourceImportInput
    {
        /// <summary>Absolute source filename.</summary>
        public string Path { get; private set; }
        /// <summary>Relative name used only when preserving directory structure.</summary>
        public string RelativePath { get; private set; }
        /// <summary>Captures an input path without reading or changing the file.</summary>
        public ResourceImportInput(string path,string relativePath = null) { Path = System.IO.Path.GetFullPath(path); RelativePath = relativePath ?? System.IO.Path.GetFileName(path); }
    }
    /// <summary>Options for a prepared directory or archive import.</summary>
    public sealed class ResourceImportOptions
    {
        /// <summary>Output directory, or complete archive filename when Archive is true.</summary>
        public string Destination { get; set; }
        /// <summary>Import entries into one MOD/RIM/ERF/HAK/SAV instead of loose files.</summary>
        public bool Archive { get; set; }
        /// <summary>Group loose output under uppercase extension directories.</summary>
        public bool OrganiseByType { get; set; }
        /// <summary>Retain each input's relative directory structure for loose output.</summary>
        public bool PreserveDirectories { get; set; }
        /// <summary>Perform supported signature/structure checks; skipped checks remain explicit.</summary>
        public bool Validate { get; set; }
        /// <summary>Skip files whose extension is not registered; if false, unknown files may be copied loosely.</summary>
        public bool SkipUnsupported { get; set; }
        /// <summary>Make unique backups when replacing existing output files.</summary>
        public bool BackupExisting { get; set; }
        /// <summary>Conflict resolution; Ask is implemented by the host reviewing a prepared Replace plan.</summary>
        public ResourceImportConflict Conflict { get; set; }
        /// <summary>Optional canonical mod.xml to update within the same rollback-protected operation.</summary>
        public string ManifestPath { get; set; }
        /// <summary>Workspace that owns ManifestPath.</summary>
        public ModWorkspace Workspace { get; set; }
        /// <summary>Host destination protection callback, invoked during preparation and again during application.</summary>
        public Action<string> EnsureWritableOutput { get; set; }
        /// <summary>Creates conservative import defaults.</summary>
        public ResourceImportOptions() { Validate = SkipUnsupported = BackupExisting = true; Conflict = ResourceImportConflict.Abort; }
    }
    /// <summary>Reviewable result for one input; skipped rows are retained.</summary>
    public sealed class ResourceImportItem
    {
        /// <summary>Original source path.</summary>
        public string Source { get; internal set; }
        /// <summary>Output path, or archive path followed by the entry name.</summary>
        public string Destination { get; internal set; }
        /// <summary>Prepared, skipped or successfully imported state.</summary>
        public string Status { get; internal set; }
        /// <summary>Whether this item replaces existing content.</summary>
        public bool ReplacesExisting { get; internal set; }
        /// <summary>Validation coverage and renaming notes.</summary>
        public string Details { get; internal set; }
    }
    /// <summary>A complete in-memory import plan. Preparation changes no files; Apply is single-use.</summary>
    public sealed class ResourceImportPlan
    {
        internal sealed class Write { internal string Path,Backup; internal byte[] Bytes,Original; internal bool Written; }
        internal sealed class Source { internal string Path; internal byte[] Bytes; }
        internal readonly List<Write> writes = new List<Write>();
        internal readonly List<Source> sources = new List<Source>();
        internal readonly List<Action> sourceChecks = new List<Action>();
        internal readonly List<ResourceImportItem> items = new List<ResourceImportItem>();
        internal Action<string> guard; internal bool backup,used;
        /// <summary>Prepared and skipped input rows.</summary>
        public ReadOnlyCollection<ResourceImportItem> Items { get { return items.AsReadOnly(); } }
        /// <summary>Created backup filenames after successful application.</summary>
        public string[] Backups { get { return writes.Where(w => !String.IsNullOrEmpty(w.Backup)).Select(w => w.Backup).ToArray(); } }
        /// <summary>Output files that will be replaced, including an existing archive or manifest.</summary>
        public string[] ReplacedFiles { get { return writes.Where(w => w.Original != null).Select(w => w.Path).ToArray(); } }
        /// <summary>Applies exactly the prepared bytes after rechecking sources and destinations. Cancellation/failure restores already written files when no external edit intervened.</summary>
        /// <remarks>Individual writes are atomic, but the batch is not a filesystem transaction. Empty directories and uniquely named backups may remain after rollback.</remarks>
        public void Apply(CancellationToken cancellation,Action<int> progress = null)
        {
            if (used) throw new InvalidOperationException("An import plan can only be applied once."); used = true;
            foreach (var check in sourceChecks) { cancellation.ThrowIfCancellationRequested(); check(); }
            foreach (var source in sources) { cancellation.ThrowIfCancellationRequested(); if (!ResourceImportService.Matches(source.Path,source.Bytes)) throw new IOException("Source changed after import preparation: " + source.Path); }
            foreach (var write in writes) { cancellation.ThrowIfCancellationRequested(); ResourceImportService.NoLinks(write.Path); if (guard != null) guard(write.Path); if (!ResourceImportService.Matches(write.Path,write.Original)) throw new IOException("Destination changed after import preparation: " + write.Path); }
            try {
                int count = 0;
                foreach (var write in writes) {
                    cancellation.ThrowIfCancellationRequested(); ResourceImportService.NoLinks(write.Path); if (guard != null) guard(write.Path);
                    if (!ResourceImportService.Matches(write.Path,write.Original)) throw new IOException("Destination changed during import: " + write.Path);
                    if (write.Original == null || !write.Original.SequenceEqual(write.Bytes)) { write.Backup = ResourceFileWriter.Write(write.Path,write.Bytes,write.Original != null,backup); write.Written = true; }
                    if (progress != null) progress(++count);
                }
                cancellation.ThrowIfCancellationRequested(); foreach (var item in items.Where(i => i.Status == "Prepared")) item.Status = "Imported";
            } catch (Exception error) {
                var errors = new List<Exception> { error };
                foreach (var write in writes.Where(w => w.Written).Reverse()) {
                    try { ResourceImportService.NoLinks(write.Path); if (!ResourceImportService.Matches(write.Path,write.Bytes)) throw new IOException("External edit retained; rollback could not restore " + write.Path); if (write.Original == null) File.Delete(write.Path); else ResourceFileWriter.Write(write.Path,write.Original,true,false); }
                    catch (Exception restore) { errors.Add(restore); }
                }
                if (errors.Count > 1) throw new AggregateException("Import failed and some outputs could not be restored. Review paths and backups.",errors);
                throw;
            }
        }
    }
    /// <summary>Prepares bounded, byte-preserving resource imports with conflict handling and optional manifest registration.</summary>
    public static class ResourceImportService
    {
        private const int ResourceLimit = 64*1024*1024,PackageLimit = 256*1024*1024;
        internal static void NoLinks(string path) { Search.ResourceDiscovery.CheckLinks(path); }
        internal static bool Matches(string path,byte[] expected)
        {
            NoLinks(path); if (expected == null) return !File.Exists(path) && !Directory.Exists(path);
            if (!File.Exists(path) || new FileInfo(path).Length != expected.Length) return false;
            using (var stream = File.OpenRead(path)) { byte[] chunk = new byte[65536]; int offset = 0,count; while ((count = stream.Read(chunk,0,chunk.Length)) > 0) { if (offset+count > expected.Length) return false; for (int i = 0; i < count; i++) if (chunk[i] != expected[offset+i]) return false; offset += count; } return offset == expected.Length; }
        }
        internal static byte[] Read(string path,int maximum) { NoLinks(path); using (var stream = File.OpenRead(path)) { if (stream.Length > maximum) throw new InvalidDataException("Resource byte limit exceeded: " + path); using (var reader = new BinaryReader(stream)) { byte[] data = reader.ReadBytes((int)stream.Length); if (data.Length != stream.Length) throw new EndOfStreamException(); return data; } } }
        /// <summary>Whether this extension has an SDK resource ID or is a supported archive container.</summary>
        public static bool IsSupported(string name) { string ext = Path.GetExtension(name).TrimStart('.').ToLowerInvariant(); return clsResourceTypeRegistry.GetIDForRsrcType(ext) >= 0 || new[] { "rim","erf","hak","sav" }.Contains(ext); }
        /// <summary>Captures up to 10000 loose files with directory-relative names. Links are rejected; archive files remain single inputs rather than being expanded.</summary>
        public static ResourceImportInput[] ListDirectory(string directory,bool recursive,CancellationToken cancellation)
        {
            string root = Path.GetFullPath(directory).TrimEnd(Path.DirectorySeparatorChar)+Path.DirectorySeparatorChar; NoLinks(root);
            var pending = new Stack<string>(); pending.Push(root); var inputs = new List<ResourceImportInput>(); int directories = 0;
            while (pending.Count > 0) {
                cancellation.ThrowIfCancellationRequested(); string path = pending.Pop(); NoLinks(path); if (++directories > 10000) throw new InvalidDataException("Source exceeds 10000 directories; choose a smaller directory.");
                foreach (string file in Directory.EnumerateFiles(path).OrderBy(f => f,StringComparer.OrdinalIgnoreCase)) { cancellation.ThrowIfCancellationRequested(); NoLinks(file); if (inputs.Count >= 10000) throw new InvalidDataException("Source exceeds 10000 files; choose a smaller directory."); inputs.Add(new ResourceImportInput(file,file.Substring(root.Length))); }
                if (recursive) foreach (string child in Directory.GetDirectories(path).OrderByDescending(d => d,StringComparer.OrdinalIgnoreCase)) pending.Push(child);
            }
            return inputs.ToArray();
        }
        /// <summary>Checks supported headers and GFF structure, retaining unsupported-check messages. Does not prove runtime compatibility or execute scripts.</summary>
        public static DiagnosticReport ValidateFile(string path) { return ResourceHeaderInspector.Inspect(Path.GetFileName(path),Read(path,ResourceLimit)); }
        /// <summary>Prepares up to 10000 files/256 MiB of inputs and 256 MiB of original output data without changing disk. Input payloads are limited to 64 MiB; archive containers to 256 MiB.</summary>
        public static ResourceImportPlan Prepare(IEnumerable<ResourceImportInput> inputs,ResourceImportOptions options,CancellationToken cancellation,Action<int> progress = null)
        {
            if (inputs == null || options == null) throw new ArgumentNullException();
            if (!Enum.IsDefined(typeof(ResourceImportConflict),options.Conflict)) throw new ArgumentOutOfRangeException("Conflict");
            if (options.Archive && (options.OrganiseByType || options.PreserveDirectories)) throw new ArgumentException("Archive entries use flat resource names; disable directory organization.");
            string destination = Path.GetFullPath(options.Destination); NoLinks(destination);
            var plan = new ResourceImportPlan { guard = options.EnsureWritableOutput,backup = options.BackupExisting };
            var inputList = inputs.Take(10001).ToArray(); if (inputList.Length > 10000) throw new InvalidDataException("Import queue exceeds 10000 inputs.");
            var sourcePaths = new HashSet<string>(inputList.Select(i => i.Path),StringComparer.OrdinalIgnoreCase); if (sourcePaths.Count != inputList.Length) throw new ArgumentException("Each source may only appear once in an import.");
            ArchiveDocument archive = null; byte[] originalArchive = null;
            if (options.Archive) { if (sourcePaths.Contains(destination)) throw new IOException("The output archive is also an input."); if (plan.guard != null) plan.guard(destination); if (File.Exists(destination)) { originalArchive = Read(destination,PackageLimit); archive = ArchiveDocument.Load(originalArchive,Path.GetFileName(destination),false); } else archive = ArchiveDocument.Create(Path.GetFileName(destination),Path.GetExtension(destination).TrimStart('.').ToUpperInvariant()); }
            var reserved = new HashSet<string>(StringComparer.OrdinalIgnoreCase); var archiveInputs = new List<KeyValuePair<ArchiveResource,bool>>(); long incoming = 0,originals = originalArchive == null ? 0 : originalArchive.Length;
            int processed = 0;
            foreach (var input in inputList) {
                cancellation.ThrowIfCancellationRequested(); string name = Path.GetFileName(input.Path);
                var row = new ResourceImportItem { Source = input.Path,Status = "Prepared",Details = "" }; plan.items.Add(row);
                if (!IsSupported(name) && options.SkipUnsupported) { row.Status = "Skipped: unsupported extension"; continue; }
                byte[] bytes = Read(input.Path,ResourceLimit); incoming += bytes.Length; if (incoming > PackageLimit) throw new InvalidDataException("Input payloads exceed 256 MiB.");
                plan.sources.Add(new ResourceImportPlan.Source { Path = input.Path,Bytes = bytes });
                if (options.Validate) { var report = ResourceHeaderInspector.Inspect(name,bytes); row.Details = String.Join(Environment.NewLine,report.Warnings.Concat(report.SkippedChecks).Concat(report.Notes)); if (!report.Passed) throw new InvalidDataException(name + ": " + String.Join(" ",report.Errors)); if (row.Details.Length == 0) row.Details = "Listed header/structure checks passed; runtime behaviour was not tested."; }
                string relative = options.PreserveDirectories ? Relative(input.RelativePath) : name; if (options.OrganiseByType) relative = Path.Combine(Path.GetExtension(name).TrimStart('.').ToUpperInvariant(),relative);
                string output = options.Archive ? name : Under(destination,relative);
                Func<string,bool> occupied = options.Archive ? (Func<string,bool>)(value => archive.Find(value) != null || reserved.Contains(value)) : value => File.Exists(value) || Directory.Exists(value) || reserved.Contains(value);
                bool conflict = occupied(output);
                if (conflict) {
                    if (options.Conflict == ResourceImportConflict.Abort) throw new IOException("Destination conflict: " + output);
                    if (options.Conflict == ResourceImportConflict.Skip) { row.Destination = output; row.Status = "Skipped: destination exists"; continue; }
                    if (options.Conflict == ResourceImportConflict.Rename) { output = Rename(output,occupied,options.Archive); row.Details += Environment.NewLine + "Renamed filename only; embedded resource names and references are unchanged."; }
                    else { if (reserved.Contains(output)) throw new IOException("Several incoming files target " + output + ". Select Skip or Rename, or remove duplicate inputs."); row.ReplacesExisting = true; }
                }
                reserved.Add(output); row.Destination = options.Archive ? destination + " :: " + output : output;
                if (options.Archive) { ArchiveResource resource = ArchiveResource.FromFileName(output,bytes); archiveInputs.Add(new KeyValuePair<ArchiveResource,bool>(resource,row.ReplacesExisting)); }
                else {
                    if (sourcePaths.Contains(output)) throw new IOException("An import output would replace an input file: " + output);
                    if (Directory.Exists(output)) throw new IOException("A directory occupies the output filename: " + output);
                    NoLinks(output); if (plan.guard != null) plan.guard(output); byte[] original = File.Exists(output) ? Read(output,PackageLimit) : null; originals += original == null ? 0 : original.Length;
                    if (originals > PackageLimit) throw new InvalidDataException("Original output data exceeds the 256 MiB rollback limit.");
                    plan.writes.Add(new ResourceImportPlan.Write { Path = output,Bytes = bytes,Original = original });
                }
                if (progress != null) progress(++processed);
            }
            if (options.Archive && archiveInputs.Count > 0) { archive.Apply(edit => { foreach (var item in archiveInputs) edit.Put(item.Key,item.Value); }); plan.writes.Add(new ResourceImportPlan.Write { Path = destination,Bytes = archive.GetBytes(),Original = originalArchive }); }
            if (!String.IsNullOrEmpty(options.ManifestPath) && plan.writes.Count > 0) {
                if (options.Workspace == null) throw new ArgumentException("A linked manifest requires its owning workspace.");
                string path = Path.GetFullPath(options.ManifestPath); if (sourcePaths.Contains(path)) throw new IOException("The mod manifest cannot also be an import input.");
                byte[] before = Read(path,16*1024*1024); var manifest = options.Workspace.LoadManifest(path); string root = options.Workspace.GetModDirectory(manifest).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
                foreach (var write in plan.writes) {
                    if (!write.Path.StartsWith(root,StringComparison.OrdinalIgnoreCase)) throw new IOException("Manifest-registered output must be inside the mod directory.");
                    string relative = write.Path.Substring(root.Length).Replace('\\','/'); options.Workspace.GetAssetPath(manifest,relative);
                    manifest.Files.RemoveAll(f => String.Equals(f.Path,relative,StringComparison.OrdinalIgnoreCase)); manifest.Files.Add(new ModFile { Path = relative,Role = "asset",Size = write.Bytes.Length,Sha256 = Hash(write.Bytes) });
                }
                if (!Matches(path,before)) throw new IOException("Manifest changed during import preparation.");
                if (plan.guard != null) plan.guard(path); byte[] updated;
                using (var stream = new MemoryStream()) { using (var writer = XmlWriter.Create(stream,new XmlWriterSettings { Encoding = new UTF8Encoding(false),Indent = true })) { var ns = new XmlSerializerNamespaces(); ns.Add("",""); new XmlSerializer(typeof(ModManifest)).Serialize(writer,manifest,ns); } updated = stream.ToArray(); }
                originals += before.Length; if (originals > PackageLimit) throw new InvalidDataException("Original output data exceeds the 256 MiB rollback limit.");
                plan.writes.Add(new ResourceImportPlan.Write { Path = path,Bytes = updated,Original = before });
            }
            cancellation.ThrowIfCancellationRequested(); return plan;
        }
        internal static string Relative(string path) { if (String.IsNullOrEmpty(path) || Path.IsPathRooted(path) || path.Split('/','\\').Any(p => p.Length == 0 || p == "." || p == ".." || p.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)) throw new ArgumentException("Use a relative resource path without traversal or empty components."); return path.Replace('/',Path.DirectorySeparatorChar); }
        internal static string Under(string root,string relative) { relative = Relative(relative); string path = Path.GetFullPath(Path.Combine(root,relative)); if (!path.StartsWith(root.TrimEnd(Path.DirectorySeparatorChar)+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase)) throw new IOException("Output leaves the import directory."); return path; }
        internal static string Rename(string path,Func<string,bool> occupied,bool archive)
        {
            string name = Path.GetFileNameWithoutExtension(path),extension = Path.GetExtension(path),directory = Path.GetDirectoryName(path);
            for (int i = 1; i <= 10000; i++) { string suffix = "_" + i,stem = archive ? name.Substring(0,Math.Min(name.Length,16-suffix.Length)) : name; string candidate = Path.Combine(directory ?? "",stem+suffix+extension); if (!occupied(candidate)) return candidate; }
            throw new IOException("No free filename found after 10000 suffixes.");
        }
        private static string Hash(byte[] bytes) { using (var algorithm = SHA256.Create()) return BitConverter.ToString(algorithm.ComputeHash(bytes)).Replace("-",""); }
    }
}
