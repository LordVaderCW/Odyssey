// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Threading;
using System.Xml.Linq;
using Odyssey.Classes.Systems.Resources;
using Odyssey.Classes.Systems.Resources.Search;

namespace Odyssey.Classes.Systems.Diagnostics
{
    /// <summary>Independent, implemented checks. None of these establishes engine runtime safety.</summary>
    [Flags] public enum ResourceValidationRules
    {
        /// <summary>No checks.</summary>
        None = 0,
        /// <summary>Known file signatures and embedded names.</summary>
        Headers = 1,
        /// <summary>Supported format readers and structural diagnostics.</summary>
        Structure = 2,
        /// <summary>Explicit GFF references, script includes and model companions.</summary>
        Dependencies = 4,
        /// <summary>Filename ResRef conventions.</summary>
        Names = 8,
        /// <summary>Same-name resources within the batch; not engine load order.</summary>
        Duplicates = 16,
        /// <summary>Selected context and NCS action IDs against resolved engine definitions.</summary>
        GameContext = 32,
        /// <summary>All supported rules.</summary>
        All = 63
    }
    /// <summary>Captured options for a read-only validation run.</summary>
    public sealed class ResourceValidationOptions
    {
        /// <summary>Enabled rule groups.</summary>
        public ResourceValidationRules Rules { get; set; }
        /// <summary>Game interpretation context; -1 means unknown.</summary>
        public int GameIndex { get; set; }
        /// <summary>Expand selected loose archives, KEY and BIF indexes once.</summary>
        public bool ArchiveContents { get; set; }
        /// <summary>Continue after a failed resource.</summary>
        public bool ContinueOnError { get; set; }
        /// <summary>Warnings cause failed status while retaining warning severity.</summary>
        public bool WarningsAsErrors { get; set; }
        /// <summary>Creates standard read-only defaults.</summary>
        public ResourceValidationOptions() { Rules = ResourceValidationRules.All; GameIndex = -1; ArchiveContents = ContinueOnError = true; }
    }
    /// <summary>One dependency lookup with explicit provenance and resolution status.</summary>
    public sealed class ResourceValidationDependency
    {
        /// <summary>Requested filename.</summary>
        public string Name { get; internal set; }
        /// <summary>Resolved, Missing or Unchecked.</summary>
        public string Status { get; internal set; }
        /// <summary>Resolved physical file/container path, empty if unresolved.</summary>
        public string Path { get; internal set; }
        /// <summary>Resolved source identity or explanation.</summary>
        public string Source { get; internal set; }
    }
    /// <summary>Findings tied to the bytes and provenance read during validation.</summary>
    public sealed class ResourceValidationItem
    {
        internal readonly List<ResourceValidationDependency> dependencies = new List<ResourceValidationDependency>();
        /// <summary>Source metadata; opening it again must first check it has not changed.</summary>
        public DiscoveredResource Resource { get; internal set; }
        /// <summary>Human-readable checks, warnings, errors and skipped coverage.</summary>
        public DiagnosticReport Findings { get; internal set; }
        /// <summary>Checked, Review, Failed, Not checked, Cancelled or Not attempted.</summary>
        public string Status { get; internal set; }
        /// <summary>SHA-256 of inspected payload, empty for metadata-only inspection.</summary>
        public string Sha256 { get; internal set; }
        /// <summary>Known explicit dependencies only.</summary>
        public ReadOnlyCollection<ResourceValidationDependency> Dependencies { get { return dependencies.AsReadOnly(); } }
    }
    /// <summary>A bounded validation result. Cancellation retains completed findings.</summary>
    public sealed class ResourceValidationReport
    {
        internal readonly List<ResourceValidationItem> items = new List<ResourceValidationItem>();
        internal readonly List<string> coverage = new List<string>();
        /// <summary>Resource findings, including unattempted sources.</summary>
        public ReadOnlyCollection<ResourceValidationItem> Items { get { return items.AsReadOnly(); } }
        /// <summary>Batch limitations and index problems.</summary>
        public ReadOnlyCollection<string> Coverage { get { return coverage.AsReadOnly(); } }
        /// <summary>Captured game context.</summary>
        public int GameIndex { get; internal set; }
        /// <summary>Captured rules.</summary>
        public ResourceValidationRules Rules { get; internal set; }
        /// <summary>Whether warnings were promoted for status calculation.</summary>
        public bool WarningsAsErrors { get; internal set; }
        /// <summary>True when cancelled; earlier results are retained.</summary>
        public bool Cancelled { get; internal set; }
        /// <summary>True when a size, entry or finding limit prevented full coverage.</summary>
        public bool Truncated { get; internal set; }
        /// <summary>Elapsed validation time.</summary>
        public TimeSpan Duration { get; internal set; }
        /// <summary>Exports evidence without writing files. Omitted clean resources are counted explicitly.</summary>
        public string ToXml(bool includeChecked = true)
        {
            var selected = items.Where(i => includeChecked || i.Status != "Checked").ToArray();
            var xml = new XElement("OdysseyValidation",new XAttribute("schemaVersion",1),new XAttribute("game",GameIndex),new XAttribute("rules",Rules),new XAttribute("warningsAsErrors",WarningsAsErrors),new XAttribute("cancelled",Cancelled),new XAttribute("truncated",Truncated),new XAttribute("milliseconds",Duration.TotalMilliseconds),new XAttribute("omittedChecked",items.Count-selected.Length),coverage.Select(c => new XElement("Coverage",c)),selected.Select(i => new XElement("Resource",new XAttribute("name",i.Resource.Name),new XAttribute("source",i.Resource.Path),new XAttribute("status",i.Status),new XAttribute("sha256",i.Sha256 ?? ""),new XElement("Checks",i.Findings.Checks.Select(c => new XElement("Check",c))),new XElement("Errors",i.Findings.Errors.Select(c => new XElement("Error",c))),new XElement("Warnings",i.Findings.Warnings.Select(c => new XElement("Warning",c))),new XElement("Notes",i.Findings.Notes.Select(c => new XElement("Note",c))),new XElement("Skipped",i.Findings.SkippedChecks.Select(c => new XElement("Check",c))),new XElement("Dependencies",i.dependencies.Select(d => new XElement("Dependency",new XAttribute("name",d.Name),new XAttribute("status",d.Status),new XAttribute("path",d.Path ?? ""),d.Source))))));
            string text = xml.ToString(); if (text.Length > 8*1024*1024) throw new InvalidDataException("Report exceeds 8 million characters. Validate a smaller selection."); return text;
        }
    }
    /// <summary>Read-only, bounded batch validation. Parsing does not simulate combat, scripts or game loading.</summary>
    public static partial class ResourceValidationService
    {
        /// <summary>Recaptures a file or uniquely named archive member before an explicit new validation run. The old report remains unchanged.</summary>
        public static DiscoveredResource RefreshSource(DiscoveredResource source,CancellationToken cancellation)
        {
            if (source == null) throw new ArgumentNullException("source"); cancellation.ThrowIfCancellationRequested();
            if (source.Entry == null) return ResourceExtractionCatalog.CaptureFile(source.Path,source.Game);
            var index = ResourceExtractionCatalog.Read(source.Path,source.Game,cancellation); cancellation.ThrowIfCancellationRequested();
            if (index.Truncated || index.Problems.Count > 0) throw new InvalidDataException("Cannot refresh a resource from an incomplete archive index.");
            var matches = index.Resources.Where(r => r.Name.Equals(source.Name,StringComparison.OrdinalIgnoreCase)).Take(2).ToArray();
            if (matches.Length != 1) throw new InvalidDataException("The resource was removed or its archive name is ambiguous: " + source.Name); return matches[0];
        }
        /// <summary>Checks up to 10000 resources, 64 MiB each and 256 MiB total payload. A caller may resolve known dependencies; absent resolution is reported as unchecked.</summary>
        public static ResourceValidationReport Validate(IEnumerable<DiscoveredResource> sources,ResourceValidationOptions options,clsResourceManager manager,Func<DiscoveredResource,string,DiscoveredResource> resolve,CancellationToken cancellation,Action<int,int> progress = null)
        {
            if (sources == null || options == null || manager == null) throw new ArgumentNullException(); if (options.GameIndex < -1 || options.GameIndex > 1 || (options.Rules & ~ResourceValidationRules.All) != 0) throw new ArgumentOutOfRangeException("options");
            var roots = sources.Take(10001).ToArray(); if (roots.Length == 0 || roots.Length > 10000) throw new InvalidDataException("Select between 1 and 10000 resources.");
            var report = new ResourceValidationReport { GameIndex = options.GameIndex,Rules = options.Rules,WarningsAsErrors = options.WarningsAsErrors }; var watch = System.Diagnostics.Stopwatch.StartNew();
            report.coverage.Add("Only listed checks were performed. Game loading, combat, animations, dynamic script references and cross-game semantic compatibility were not tested.");
            var queue = new Queue<DiscoveredResource>(roots); var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase); var names = new Dictionary<string,List<ResourceValidationItem>>(StringComparer.OrdinalIgnoreCase); long total = 0; bool stopped = false;
            try {
                while (queue.Count > 0) {
                    var source = queue.Dequeue(); string identity = source.Path+"|"+source.Name+"|"+(source.Entry == null ? "file" : source.Entry.ResourceID.ToString()); if (!seen.Add(identity)) continue;
                    if (report.items.Count == 10000) { report.Truncated = true; report.coverage.Add("Stopped at 10000 resources; remaining resources were not checked."); break; }
                    var item = new ResourceValidationItem { Resource = source,Findings = new DiagnosticReport(),Status = "Not attempted",Sha256 = "" }; report.items.Add(item);
                    if (cancellation.IsCancellationRequested) { report.Cancelled = true; stopped = true; }
                    if (stopped) continue;
                    try {
                        cancellation.ThrowIfCancellationRequested(); source.EnsureUnchanged(); string ext = Path.GetExtension(source.Name).ToLowerInvariant(); bool archive = new[] { ".erf",".mod",".rim",".sav",".hak",".key",".bif" }.Contains(ext);
                        if (archive && source.Entry == null && options.ArchiveContents) {
                            var catalog = ResourceExtractionCatalog.Read(source.Path,source.Game,cancellation); if (catalog.Cancelled) throw new OperationCanceledException(cancellation);
                            item.Findings.Checks.Add("Archive index read: " + catalog.Resources.Count + " entries."); item.Findings.SkippedChecks.AddRange(catalog.Problems); if (catalog.Truncated) report.Truncated = true;
                            foreach (var entry in catalog.Resources) { if (queue.Count + report.items.Count >= 10000) { report.Truncated = true; item.Findings.SkippedChecks.Add("Archive expansion reached the 10000-resource batch limit."); break; } queue.Enqueue(entry); }
                        } else if (archive) item.Findings.SkippedChecks.Add("Archive contents were not expanded" + (source.Entry == null ? " because that option is disabled." : "; nested archives require a separate extraction and validation."));
                        if (ext == ".key" || ext == ".bif") item.Findings.SkippedChecks.Add("Container payload is inspected through its named resource index; the whole container was not decoded or hashed.");
                        else {
                            Func<DiscoveredResource,byte[]> read = resource => { cancellation.ThrowIfCancellationRequested(); var data = resource.Read(manager,64*1024*1024); total += data.Length; if (total > 256L*1024*1024) { report.Truncated = true; throw new InvalidDataException("Batch payload limit of 256 MiB reached. Validate a smaller selection."); } return data; };
                            var bytes = read(source); using (var sha = SHA256.Create()) item.Sha256 = BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-","");
                            Inspect(item,bytes,options,resolve,read,cancellation);
                        }
                        if ((options.Rules & ResourceValidationRules.Duplicates) != 0) {
                            List<ResourceValidationItem> duplicates; if (!names.TryGetValue(source.Name,out duplicates)) names.Add(source.Name,duplicates = new List<ResourceValidationItem>());
                            if (duplicates.Count > 0) { item.Findings.Warn("Another queued resource has this filename. Compare its source; this is not a determination of game load order."); if (duplicates.Count == 1) { duplicates[0].Findings.Warn("Another queued resource has this filename. Compare its source; this is not a determination of game load order."); Finish(duplicates[0],options); } } duplicates.Add(item);
                        }
                        source.EnsureUnchanged();
                    } catch (OperationCanceledException) { report.Cancelled = true; stopped = true; item.Status = "Cancelled"; item.Findings.SkippedChecks.Add("Cancelled before all selected checks finished."); }
                    catch (Exception error) { item.Findings.Error("Could not finish checking this resource: " + error.Message); }
                    Cap(item,report); if (item.Status != "Cancelled") Finish(item,options); if (report.Truncated || (!options.ContinueOnError && item.Status == "Failed")) stopped = true; if (progress != null) progress(report.items.Count,report.items.Count+queue.Count);
                }
            } finally { report.Duration = watch.Elapsed; }
            if (report.Cancelled) report.coverage.Add("Validation was cancelled; completed findings remain available and unattempted entries are labelled."); return report;
        }
        private static void Finish(ResourceValidationItem item,ResourceValidationOptions options) { item.Status = item.Findings.Errors.Count > 0 || (options.WarningsAsErrors && item.Findings.Warnings.Count > 0) ? "Failed" : item.Findings.Warnings.Count > 0 ? "Review" : item.Findings.Checks.Count == 0 ? "Not checked" : item.Findings.SkippedChecks.Count > 0 ? "Review" : "Checked"; }
        private static void Cap(ResourceValidationItem item,ResourceValidationReport report) { foreach (var list in new[] { item.Findings.Checks,item.Findings.Errors,item.Findings.Warnings,item.Findings.Notes,item.Findings.SkippedChecks }) if (list.Count > 100) { list.RemoveRange(100,list.Count-100); item.Findings.SkippedChecks.Add("Detailed findings capped at 100 per category; validate this resource separately."); report.Truncated = true; } }
        private static void Merge(DiagnosticReport target,DiagnosticReport source) { target.Checks.AddRange(source.Checks); target.Errors.AddRange(source.Errors); target.Warnings.AddRange(source.Warnings); target.Notes.AddRange(source.Notes); target.SkippedChecks.AddRange(source.SkippedChecks); }
    }
}
