// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Security.Cryptography;
using System.Threading;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace Odyssey.Classes.Systems.Resources
{
    /// <summary>Explicit format conversion settings. Game indices describe context; they do not request automatic resource-table remapping.</summary>
    public sealed class ResourceConversionOptions
    {
        /// <summary>Auto, Texture, Model, Walkmesh, GFF, Table, TLK, Audio, Layout or Archive.</summary>
        public string Category { get; set; }
        /// <summary>Auto or an expected source filename extension, without a dot.</summary>
        public string SourceFormat { get; set; }
        /// <summary>One of ResourceConversionService.Targets; includes its resource family.</summary>
        public string Target { get; set; }
        /// <summary>Destination directory.</summary>
        public string Directory { get; set; }
        /// <summary>K1=0, K2=1, unspecified=-1.</summary>
        public int SourceGame { get; set; }
        /// <summary>K1=0, K2=1, unspecified=-1. Cross-game semantic conversion is rejected.</summary>
        public int TargetGame { get; set; }
        /// <summary>Retain input directory-relative paths.</summary>
        public bool PreserveDirectories { get; set; }
        /// <summary>Permit replacement after review. Every replaced output receives a backup.</summary>
        public bool Overwrite { get; set; }
        /// <summary>Run supported output checks and report missing coverage.</summary>
        public bool Validate { get; set; }
        /// <summary>Prepare successful resources when another source fails. Publication remains one rollback-protected batch.</summary>
        public bool ContinueOnError { get; set; }
        /// <summary>Refuse outputs overlapping any source or companion. False permits same-resource in-place output with backup, never deletion of differently named sources.</summary>
        public bool PreserveSources { get; set; }
        /// <summary>Include a unique XML conversion report in the output transaction.</summary>
        public bool GenerateReport { get; set; }
        /// <summary>Whether folder discovery should recurse; used by hosts when adding a folder.</summary>
        public bool Recursive { get; set; }
        /// <summary>Host preference to reveal the output directory after a successful batch.</summary>
        public bool OpenDirectory { get; set; }
        /// <summary>Explicit MDLOps executable for Model:ASCII/Binary.</summary>
        public string ModelExecutable { get; set; }
        /// <summary>MDLOps timeout from 1 to 3600 seconds.</summary>
        public int ModelTimeoutSeconds { get; set; }
        /// <summary>Isolated model process evidence root, required for MDLOps conversions.</summary>
        public string ModelBuildDirectory { get; set; }
        /// <summary>Optional explicit folder of MDL/MDX supermodel dependencies.</summary>
        public string ModelDependencyDirectory { get; set; }
        /// <summary>Optional host protection callback, invoked for every output and model evidence root.</summary>
        [XmlIgnore] public Action<string> EnsureWritableOutput { get; set; }
        /// <summary>Creates source-preserving defaults.</summary>
        public ResourceConversionOptions() { Category = SourceFormat = "Auto"; Target = "Texture:PNG"; Directory = ModelExecutable = ModelBuildDirectory = ModelDependencyDirectory = ""; SourceGame = TargetGame = -1; PreserveDirectories = Validate = ContinueOnError = PreserveSources = GenerateReport = Recursive = true; ModelTimeoutSeconds = 120; }
    }
    /// <summary>One source's prepared conversion, including companions and explicit coverage.</summary>
    public sealed class ResourceConversionItem
    {
        /// <summary>Original absolute path.</summary>
        public string Source { get; internal set; }
        /// <summary>Primary output path, empty when preparation failed.</summary>
        public string Destination { get; internal set; }
        /// <summary>Detected resource family.</summary>
        public string Category { get; internal set; }
        /// <summary>Prepared, Converted or Failed.</summary>
        public string Status { get; internal set; }
        /// <summary>Conversion error or coverage messages.</summary>
        public string Details { get; internal set; }
        /// <summary>Preparation duration, excluding user review and publication.</summary>
        public long Milliseconds { get; internal set; }
    }
    /// <summary>Frozen output bytes and source checks, ready for review before publication.</summary>
    public sealed class ResourceConversionPlan
    {
        internal readonly ResourceImportPlan transaction = new ResourceImportPlan();
        internal readonly List<ResourceConversionItem> items = new List<ResourceConversionItem>();
        /// <summary>Successful and failed input records in queue order.</summary>
        public ReadOnlyCollection<ResourceConversionItem> Items { get { return items.AsReadOnly(); } }
        /// <summary>Concrete existing outputs that need replacement.</summary>
        public string[] ReplacedFiles { get { return transaction.ReplacedFiles; } }
        /// <summary>Backups produced when publishing replacements.</summary>
        public string[] Backups { get { return transaction.Backups; } }
        /// <summary>XML report path, or null. The report describes published outputs; its presence means the entire output batch was published.</summary>
        public string ReportPath { get; internal set; }
        /// <summary>Applies once; source/destination changes reject the plan. Cancellation rolls back published files unless an external edit intervenes.</summary>
        public void Apply(CancellationToken cancellation,Action<int> progress = null) { transaction.Apply(cancellation,progress); foreach (var item in items.Where(i => i.Status == "Prepared")) item.Status = "Converted"; }
    }
    /// <summary>Bounded conversion, XML presets and atomic per-file publication with batch rollback.</summary>
    public static partial class ResourceConversionService
    {
        /// <summary>Available target identifiers. ASCII walkmesh and preview glTF are one-way exports.</summary>
        public static string[] Targets { get { return new[] { "Texture:PNG","Texture:TGA","Texture:TPC","Texture:DDS","Texture:BMP","Texture:JPEG","Table:Binary","Table:Text","Table:Csv","Table:Tsv","Table:Xml","Table:Json","GFF:Binary","GFF:Xml","GFF:Json","TLK:Binary","TLK:Xml","TLK:Csv","Archive:MOD","Archive:ERF","Archive:RIM","Archive:SAV","Archive:HAK","Walkmesh:ASCII","Model:GLTF","Model:ASCII","Model:Binary","Audio:Unwrap","Layout:XML","Layout:LYT" }; } }
        /// <summary>Reads bounded XML settings with external entities and DTDs disabled; never starts an external converter.</summary>
        public static ResourceConversionOptions LoadPreset(string path)
        { using (var reader = XmlReader.Create(path,new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit,XmlResolver = null,MaxCharactersInDocument = 1048576 })) { var options = (ResourceConversionOptions)new XmlSerializer(typeof(ResourceConversionOptions)).Deserialize(reader); CheckOptions(options,false); return options; } }
        /// <summary>Saves a source-independent preset atomically with backup and optional host protection.</summary>
        public static string SavePreset(string path,ResourceConversionOptions options)
        { CheckOptions(options,false); ResourceImportService.NoLinks(path); if (options.EnsureWritableOutput != null) options.EnsureWritableOutput(path); using (var stream = new MemoryStream()) { new XmlSerializer(typeof(ResourceConversionOptions)).Serialize(stream,options); return ResourceFileWriter.Write(path,stream.ToArray(),true,true); } }
        private static string LimitDetails(string text) { return text.Length <= 16384 ? text : text.Substring(0,16384) + "\n[Further details truncated; model process evidence retains the full log.]"; }
        private static string Hash(byte[] bytes) { using (var hash = SHA256.Create()) return BitConverter.ToString(hash.ComputeHash(bytes)).Replace("-",""); }
        private static void CheckOptions(ResourceConversionOptions options,bool destination)
        {
            if (options == null) throw new ArgumentNullException("options");
            if (!Targets.Contains(options.Target)) throw new ArgumentException("Choose a supported conversion target.");
            if (!new[] { "Auto","Texture","Model","Walkmesh","GFF","Table","TLK","Audio","Layout","Archive" }.Contains(options.Category)) throw new ArgumentException("Unknown conversion category.");
            if (options.SourceGame < -1 || options.SourceGame > 1 || options.TargetGame < -1 || options.TargetGame > 1) throw new ArgumentException("Game context must be unspecified, K1 or K2.");
            if (options.SourceGame >= 0 && options.TargetGame >= 0 && options.SourceGame != options.TargetGame) throw new NotSupportedException("Changing game context cannot safely remap resource references, scripts or models. Convert within the source game and review game-specific changes separately.");
            if (String.IsNullOrWhiteSpace(options.SourceFormat) || options.SourceFormat.IndexOfAny(new[] { '/', '\\', ':', '.' }) >= 0) throw new ArgumentException("Source format must be Auto or a filename extension without a dot.");
            if (options.ModelTimeoutSeconds < 1 || options.ModelTimeoutSeconds > 3600) throw new ArgumentOutOfRangeException("ModelTimeoutSeconds");
            if (destination && String.IsNullOrWhiteSpace(options.Directory)) throw new ArgumentException("Choose an output directory.");
        }
        /// <summary>Prepares at most 1000 conversions and 256 MiB each of source, output and rollback bytes; individual inputs are limited to 64 MiB. Model tools may write retained diagnostics, but destination assets are only written by Apply.</summary>
        public static ResourceConversionPlan Prepare(IEnumerable<ResourceImportInput> inputs,ResourceConversionOptions options,CancellationToken cancellation,Action<int> progress = null)
        {
            CheckOptions(options,true); if (inputs == null) throw new ArgumentNullException("inputs"); var selected = inputs.Take(1001).ToArray(); if (selected.Length == 0 || selected.Length > 1000) throw new ArgumentException("Queue between 1 and 1000 files.");
            string root = Path.GetFullPath(options.Directory); ResourceImportService.NoLinks(root); var result = new ResourceConversionPlan(); var plan = result.transaction; plan.guard = options.EnsureWritableOutput; plan.backup = true;
            var sources = new Dictionary<string,byte[]>(StringComparer.OrdinalIgnoreCase); var sourceOwners = new Dictionary<string,HashSet<string>>(StringComparer.OrdinalIgnoreCase); var writeOwners = new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase); var inputPaths = new HashSet<string>(selected.Select(i => Path.GetFullPath(i.Path)),StringComparer.OrdinalIgnoreCase);
            if (inputPaths.Count != selected.Length) throw new IOException("A source file is queued more than once."); long sourceSize = 0,outputSize = 0,rollbackSize = 0;
            Func<string,byte[]> read = path => { path = Path.GetFullPath(path); byte[] bytes; if (!sources.TryGetValue(path,out bytes)) { bytes = ResourceImportService.Read(path,64*1024*1024); sourceSize += bytes.Length; if (sourceSize > 256L*1024*1024) throw new InvalidDataException("Conversion sources exceed 256 MiB."); sources.Add(path,bytes); } return bytes; };
            var destinations = new HashSet<string>(StringComparer.OrdinalIgnoreCase); int count = 0;
            foreach (var input in selected) {
                cancellation.ThrowIfCancellationRequested(); var item = new ResourceConversionItem { Source = Path.GetFullPath(input.Path),Destination = "",Status = "Prepared",Details = "" }; result.items.Add(item); var watch = Stopwatch.StartNew();
                try {
                    string relative = ResourceImportService.Relative(input.RelativePath); if (!options.PreserveDirectories) relative = Path.GetFileName(relative);
                    HashSet<string> mainOwners; if (!sourceOwners.TryGetValue(item.Source,out mainOwners)) { mainOwners = new HashSet<string>(StringComparer.OrdinalIgnoreCase); sourceOwners.Add(item.Source,mainOwners); } mainOwners.Add(item.Source); byte[] bytes = read(item.Source); if (options.SourceFormat != "Auto" && !Path.GetExtension(input.Path).TrimStart('.').Equals(options.SourceFormat,StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException("Source extension does not match the selected source format.");
                    var messages = new List<string>(); var ownedSources = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { item.Source };
                    Func<string,byte[]> companion = path => { string full = Path.GetFullPath(path); ownedSources.Add(full); HashSet<string> owners; if (!sourceOwners.TryGetValue(full,out owners)) { owners = new HashSet<string>(StringComparer.OrdinalIgnoreCase); sourceOwners.Add(full,owners); } owners.Add(item.Source); return read(full); };
                    string stringCategory; var output = ConvertResource(item.Source,bytes,options,companion,messages,cancellation,out stringCategory); item.Category = stringCategory;
                    var writes = new List<ResourceImportPlan.Write>(); long bytesWritten = 0,bytesRetained = 0;
                    foreach (var pair in output) {
                        if (pair.Value.Length > 64*1024*1024) throw new InvalidDataException("Converted resource exceeds 64 MiB."); bytesWritten += pair.Value.Length; if (outputSize+bytesWritten > 256L*1024*1024) throw new InvalidDataException("Conversion outputs exceed 256 MiB.");
                        string directory = Path.GetDirectoryName(relative); string name = Path.GetFileNameWithoutExtension(relative) + Path.GetExtension(pair.Key); string path = ResourceImportService.Under(root,Path.Combine(directory ?? "",name));
                        if (destinations.Contains(path) || writes.Any(w => w.Path.Equals(path,StringComparison.OrdinalIgnoreCase))) throw new IOException("Multiple conversions target the same path: " + path);
                        if (inputPaths.Contains(path) && !path.Equals(item.Source,StringComparison.OrdinalIgnoreCase)) throw new IOException("Conversion would overwrite another queued source: " + path);
                        if (options.PreserveSources && (inputPaths.Contains(path) || sources.ContainsKey(path))) throw new IOException("Preserve source files is enabled; choose a different destination: " + path);
                        ResourceImportService.NoLinks(path); if (plan.guard != null) plan.guard(path); if (System.IO.Directory.Exists(path)) throw new IOException("A directory occupies an output filename: " + path);
                        if (File.Exists(path) && !options.Overwrite) throw new IOException("Output exists; enable replacement and review its path first: " + path);
                        byte[] old = File.Exists(path) ? ResourceImportService.Read(path,(int)(256L*1024*1024-rollbackSize-bytesRetained)) : null; bytesRetained += old == null ? 0 : old.Length;
                        writes.Add(new ResourceImportPlan.Write { Path = path,Bytes = pair.Value,Original = old });
                    }
                    // Reserve paths only after every companion has passed preflight.
                    foreach (var write in writes) { destinations.Add(write.Path); plan.writes.Add(write); writeOwners.Add(write.Path,item.Source); }
                    item.Destination = writes[0].Path; outputSize += bytesWritten; rollbackSize += bytesRetained; item.Details = LimitDetails(String.Join(Environment.NewLine,messages.ToArray()));
                } catch (OperationCanceledException) { throw; } catch (Exception error) { item.Status = "Failed"; item.Details = LimitDetails(error.Message); if (!options.ContinueOnError) throw new InvalidDataException("Conversion failed for " + item.Source + ": " + error.Message,error); }
                finally { item.Milliseconds = watch.ElapsedMilliseconds; }
                if (progress != null) progress(++count);
            }
            // Future inputs/companions must not be overwritten by an earlier row either.
            foreach (var write in plan.writes) if (sources.ContainsKey(write.Path)) { HashSet<string> owners; if (options.PreserveSources || !sourceOwners.TryGetValue(write.Path,out owners) || owners.Count != 1 || !owners.Contains(writeOwners[write.Path])) throw new IOException("Output overlaps a shared/protected source resource; use a separate destination."); }
            foreach (var source in sources) plan.sources.Add(new ResourceImportPlan.Source { Path = source.Key,Bytes = source.Value });
            if (options.GenerateReport) { result.ReportPath = ResourceImportService.Under(root,"conversion-" + Guid.NewGuid().ToString("N") + ".xml"); var report = new XElement("OdysseyConversion",new XAttribute("schemaVersion",1),new XAttribute("target",options.Target),new XAttribute("coverage","Format conversion only; no game runtime test or cross-game reference remapping."),result.items.Select(i => new XElement("Resource",new XAttribute("source",i.Source),new XAttribute("output",i.Destination),new XAttribute("status",i.Status == "Prepared" ? "Converted" : i.Status),new XAttribute("preparationMilliseconds",i.Milliseconds),new XElement("Details",i.Details)))); report.Add(new XElement("Outputs",plan.writes.Select(w => new XElement("File",new XAttribute("path",w.Path),new XAttribute("bytes",w.Bytes.Length),new XAttribute("sha256",Hash(w.Bytes)))))); byte[] reportBytes = Encoding.UTF8.GetBytes(report.ToString()); if (reportBytes.Length > 8*1024*1024 || outputSize+reportBytes.Length > 256L*1024*1024) throw new InvalidDataException("Conversion report/output byte limit exceeded; use a smaller batch."); if (plan.guard != null) plan.guard(result.ReportPath); plan.writes.Add(new ResourceImportPlan.Write { Path = result.ReportPath,Bytes = reportBytes }); }
            cancellation.ThrowIfCancellationRequested(); return result;
        }
    }
}
