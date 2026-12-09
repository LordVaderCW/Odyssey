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
using System.Xml.Linq;
using Odyssey.Classes.Global.Application;
using Odyssey.Classes.Systems.Diagnostics;
using Odyssey.Classes.Systems.Resources;

namespace Odyssey.Classes.Systems.ScriptSystem
{
    /// <summary>Explicit batch compiler, source lookup and publication options.</summary>
    public sealed class ScriptBatchOptions
    {
        /// <summary>Installed compiler contract; the SDK is a process host rather than an in-process NSS compiler.</summary>
        public ScriptCompilerProfile Compiler { get; set; }
        /// <summary>K1=0 or K2=1.</summary>
        public int GameIndex { get; set; }
        /// <summary>Destination for published NCS/NDB and optional XML report.</summary>
        public string OutputDirectory { get; set; }
        /// <summary>Separate diagnostics root. Per-script source snapshots and compiler outputs are retained here.</summary>
        public string WorkspaceDirectory { get; set; }
        /// <summary>Ordered include folders after the source's own directory.</summary>
        public string[] IncludeDirectories { get; set; }
        /// <summary>Optional current project directory; null disables project lookup.</summary>
        public string ProjectDirectory { get; set; }
        /// <summary>Optional matching game context; null disables game lookup.</summary>
        public OdysseyGameContext Game { get; set; }
        /// <summary>Resource reader used only when game includes are enabled.</summary>
        public clsResourceManager Resources { get; set; }
        /// <summary>Expand the profile's configured optimisation flags.</summary>
        public bool Optimise { get; set; }
        /// <summary>Expand debug flags and publish a sibling NDB when produced.</summary>
        public bool Debug { get; set; }
        /// <summary>Reject compiler and validation warnings.</summary>
        public bool WarningsAsErrors { get; set; }
        /// <summary>Continue after a failed script and publish successful ones. False stops the batch and withholds all asset outputs.</summary>
        public bool ContinueOnError { get; set; }
        /// <summary>Check NCS action IDs against the captured nwscript.nss. Basic NCS structure checks are always required.</summary>
        public bool ValidateActions { get; set; }
        /// <summary>Publish a unique XML report with source provenance, diagnostics and output hashes.</summary>
        public bool GenerateReport { get; set; }
        /// <summary>Keep directory-relative source paths when choosing outputs.</summary>
        public bool PreserveDirectories { get; set; }
        /// <summary>Allow reviewed replacement with mandatory backups.</summary>
        public bool Overwrite { get; set; }
        /// <summary>Host path protection for the evidence root and every published output.</summary>
        public Action<string> EnsureWritableOutput { get; set; }
        /// <summary>Creates defaults requiring an explicit target game and configured compiler.</summary>
        public ScriptBatchOptions() { Compiler = new ScriptCompilerProfile(); GameIndex = -1; OutputDirectory = WorkspaceDirectory = ""; IncludeDirectories = new string[0]; ContinueOnError = ValidateActions = GenerateReport = PreserveDirectories = true; }
    }
    /// <summary>One script's compile evidence and intended publication.</summary>
    public sealed class ScriptBatchItem
    {
        /// <summary>Original NSS path.</summary>
        public string Source { get; internal set; }
        /// <summary>Published/intended NCS path; empty for include-only/failed sources.</summary>
        public string Destination { get; internal set; }
        /// <summary>Prepared, Compiled, Failed, Include only, Not attempted or Not published.</summary>
        public string Status { get; internal set; }
        /// <summary>Process evidence, output log, duration and diagnostics, or null when no process was started.</summary>
        public ScriptBuildResult Build { get; internal set; }
        /// <summary>Captured sources used by this root, including resolved includes.</summary>
        public ReadOnlyCollection<ScriptSource> Sources { get; internal set; }
        /// <summary>Dependency, process and bytecode validation findings.</summary>
        public ReadOnlyCollection<ScriptDiagnostic> Diagnostics { get { return diagnostics.AsReadOnly(); } }
        internal readonly List<ScriptDiagnostic> diagnostics = new List<ScriptDiagnostic>();
    }
    /// <summary>Reviewed compiled assets ready for stale-source checks and rollback-protected publication.</summary>
    public sealed class ScriptBatchPlan
    {
        /// <summary>Compilation target K1=0 or K2=1.</summary>
        public int GameIndex { get; internal set; }
        internal readonly ResourceImportPlan transaction = new ResourceImportPlan();
        internal readonly List<ScriptBatchItem> items = new List<ScriptBatchItem>();
        /// <summary>All queue records, including skipped or failed sources.</summary>
        public ReadOnlyCollection<ScriptBatchItem> Items { get { return items.AsReadOnly(); } }
        /// <summary>Concrete existing files requiring replacement review.</summary>
        public string[] ReplacedFiles { get { return transaction.ReplacedFiles; } }
        /// <summary>Backups made during publication.</summary>
        public string[] Backups { get { return transaction.Backups; } }
        /// <summary>Optional output report filename.</summary>
        public string ReportPath { get; internal set; }
        /// <summary>Applies once. Cancellation/failure rolls back published outputs unless a newer external edit intervenes; compiler workspaces remain.</summary>
        public void Apply(CancellationToken cancellation,Action<int> progress = null) { transaction.Apply(cancellation,progress); foreach (var item in items.Where(i => i.Status == "Prepared")) item.Status = "Compiled"; }
    }
    /// <summary>Builds immutable NSS closures through the existing compiler host, then prepares one reviewed NCS/NDB publication batch.</summary>
    public static class ScriptBatchBuildService
    {
        /// <summary>Compiles at most 1000 roots. Inputs/includes are bounded by ScriptBatchSourceResolver; each output is at most 16 MiB and batch output/rollback data at most 128 MiB each.</summary>
        public static ScriptBatchPlan Prepare(IEnumerable<ResourceImportInput> inputs,ScriptBatchOptions options,CancellationToken cancellation,Action<int,int> progress = null)
        {
            if (inputs == null || options == null || options.Compiler == null) throw new ArgumentNullException(); if (options.GameIndex < 0 || options.GameIndex > 1) throw new ArgumentException("Select K1 or K2 before compilation."); if (options.Game != null && options.Game.Version != options.GameIndex) throw new ArgumentException("Include game context does not match the compilation target.");
            if (String.IsNullOrWhiteSpace(options.OutputDirectory) || String.IsNullOrWhiteSpace(options.WorkspaceDirectory)) throw new ArgumentException("Choose separate output and evidence directories.");
            var selected = inputs.Take(1001).ToArray(); if (selected.Length == 0 || selected.Length > 1000) throw new ArgumentException("Queue between 1 and 1000 scripts."); var profile = options.Compiler.Clone(); profile.Validate(options.Optimise,options.Debug);
            string root = Path.GetFullPath(options.OutputDirectory),evidence = Path.GetFullPath(options.WorkspaceDirectory); ResourceImportService.NoLinks(root); ResourceImportService.NoLinks(evidence); if (options.EnsureWritableOutput != null) options.EnsureWritableOutput(evidence);
            var resolver = new ScriptBatchSourceResolver(options.IncludeDirectories,options.ProjectDirectory,options.Game,options.Resources,cancellation); var result = new ScriptBatchPlan { GameIndex = options.GameIndex }; var plan = result.transaction; plan.guard = options.EnsureWritableOutput; plan.backup = true; resolver.BindChecks(plan);
            var outputs = new HashSet<string>(StringComparer.OrdinalIgnoreCase); long outputBytes = 0,rollbackBytes = 0; bool stopped = false;
            foreach (var input in selected) {
                cancellation.ThrowIfCancellationRequested(); var item = new ScriptBatchItem { Source = Path.GetFullPath(input.Path),Destination = "",Status = stopped ? "Not attempted" : "Prepared",Sources = new List<ScriptSource>().AsReadOnly() }; result.items.Add(item);
                if (stopped) { if (progress != null) progress(result.items.Count,selected.Length); continue; }
                try {
                    var source = resolver.ReadFile(item.Source); var analysis = ScriptAnalysis.Inspect(source.ReadText(),source.Name);
                    if (!analysis.Symbols.Any(s => s.Kind == "Function" && (s.Name == "main" || s.Name == "StartingConditional"))) { item.Status = "Include only"; item.Sources = new[] { source }.ToList().AsReadOnly(); item.diagnostics.AddRange(analysis.Diagnostics); item.diagnostics.Add(Diagnostic(source.Name,"Information","NSS-INCLUDE-ONLY","No main or StartingConditional entry point; retained as an include source, not compiled independently.")); if (analysis.Diagnostics.Any(d => d.Severity == "Error")) item.Status = "Failed"; }
                    else {
                        var snapshot = ScriptDependencySet.Resolve(source,name => resolver.Resolve(item.Source,name),true,cancellation); item.Sources = snapshot.Sources.AsReadOnly();
                        string staging = Path.Combine(evidence,"batch-script-" + Guid.NewGuid().ToString("N"));
                        item.Build = ScriptBuildService.Compile(profile,snapshot,source.Name,options.GameIndex,staging,options.Optimise,options.Debug,options.WarningsAsErrors,cancellation); if (!String.IsNullOrEmpty(item.Build.Workspace) && Directory.Exists(item.Build.Workspace)) ResourceFileWriter.Write(Path.Combine(item.Build.Workspace,"odyssey-build.log"),Encoding.UTF8.GetBytes(item.Build.Output + Environment.NewLine + String.Join(Environment.NewLine,item.Build.Diagnostics.Select(d => d.ToString()).ToArray())),true,false); cancellation.ThrowIfCancellationRequested(); if (item.Build.Cancelled) throw new OperationCanceledException(cancellation); item.diagnostics.AddRange(item.Build.Diagnostics);
                        if (!item.Build.Success) item.Status = "Failed";
                        else {
                            var generated = new Dictionary<string,byte[]>(StringComparer.OrdinalIgnoreCase); byte[] ncs = ResourceImportService.Read(item.Build.OutputPath,16*1024*1024); generated.Add(".ncs",ncs);
                            if (options.ValidateActions) { var engine = snapshot.Sources.FirstOrDefault(s => s.Name.Equals("nwscript.nss",StringComparison.OrdinalIgnoreCase)); var inspection = CompiledScriptInspector.Inspect(ncs,engine == null ? null : engine.ReadText()); foreach (string message in inspection.Report.Errors) item.diagnostics.Add(Diagnostic(source.Name,"Error","NCS-VALIDATION",message)); foreach (string message in inspection.Report.Warnings) item.diagnostics.Add(Diagnostic(source.Name,"Warning","NCS-VALIDATION",message)); foreach (string message in inspection.Report.SkippedChecks) item.diagnostics.Add(Diagnostic(source.Name,"Information","NCS-COVERAGE",message)); }
                            else item.diagnostics.Add(Diagnostic(source.Name,"Information","NCS-COVERAGE","Game action ID checks disabled. Basic NCS header/instruction/branch checks still passed in the compiler host."));
                            string debug = Path.Combine(item.Build.Workspace,Path.ChangeExtension(source.Name,".ndb"));
                            if (options.Debug) { if (File.Exists(debug)) generated.Add(".ndb",ResourceImportService.Read(debug,16*1024*1024)); else item.diagnostics.Add(Diagnostic(source.Name,"Warning","NSS-DEBUG","The compiler received debug flags but produced no sibling NDB. Debug information was not independently verified.")); }
                            item.diagnostics.Add(Diagnostic(source.Name,"Information","NCS-RUNTIME","Compilation and structural checks do not execute the script or verify behaviour in the game."));
                            if (item.diagnostics.Any(d => d.Severity == "Error" || options.WarningsAsErrors && d.Severity == "Warning")) item.Status = "Failed";
                            else {
                                string relative = ResourceImportService.Relative(input.RelativePath); if (!options.PreserveDirectories) relative = Path.GetFileName(relative); var writes = new List<ResourceImportPlan.Write>(); long newBytes = 0,oldBytes = 0;
                                foreach (var file in generated) {
                                    string destination = ResourceImportService.Under(root,Path.ChangeExtension(relative,file.Key)); if (outputs.Contains(destination)) throw new IOException("Multiple scripts target the same output: " + destination); ResourceImportService.NoLinks(destination); if (plan.guard != null) plan.guard(destination); if (Directory.Exists(destination)) throw new IOException("A directory occupies the output path: " + destination); if (File.Exists(destination) && !options.Overwrite) throw new IOException("Compiled output already exists. Enable replacement and review its path first: " + destination);
                                    newBytes += file.Value.Length; if (outputBytes+newBytes > 128L*1024*1024) throw new InvalidDataException("Compiled output exceeds 128 MiB."); byte[] previous = File.Exists(destination) ? ResourceImportService.Read(destination,(int)(128L*1024*1024-rollbackBytes-oldBytes)) : null; oldBytes += previous == null ? 0 : previous.Length; writes.Add(new ResourceImportPlan.Write { Path = destination,Bytes = file.Value,Original = previous });
                                }
                                foreach (var write in writes) { plan.writes.Add(write); outputs.Add(write.Path); } outputBytes += newBytes; rollbackBytes += oldBytes; item.Destination = writes[0].Path;
                            }
                        }
                    }
                } catch (OperationCanceledException) { throw; } catch (Exception error) { item.Status = "Failed"; item.diagnostics.Add(Diagnostic(Path.GetFileName(item.Source),"Error","NSS-BATCH",error.Message)); }
                if (item.Status == "Failed" && !options.ContinueOnError) { stopped = true; plan.writes.Clear(); outputs.Clear(); outputBytes = rollbackBytes = 0; foreach (var prepared in result.items.Where(i => i.Status == "Prepared")) prepared.Status = "Not published"; }
                if (progress != null) progress(result.items.Count,selected.Length);
            }
            if (options.GenerateReport) {
                result.ReportPath = ResourceImportService.Under(root,"script-build-" + Guid.NewGuid().ToString("N") + ".xml"); if (plan.guard != null) plan.guard(result.ReportPath);
                string report = RenderReport(result,true);
                byte[] bytes = Encoding.UTF8.GetBytes(report); if (bytes.Length > 8*1024*1024 || outputBytes+bytes.Length > 128L*1024*1024) throw new InvalidDataException("Build report exceeds the batch byte limit. Use a smaller queue."); plan.writes.Add(new ResourceImportPlan.Write { Path = result.ReportPath,Bytes = bytes });
            }
            cancellation.ThrowIfCancellationRequested(); resolver.CheckUnchanged(); return result;
        }
        /// <summary>Serializes current preparation/publication states for an explicit report export; no files are written.</summary>
        public static string ExportReport(ScriptBatchPlan plan) { if (plan == null) throw new ArgumentNullException("plan"); return RenderReport(plan,false); }
        private static string RenderReport(ScriptBatchPlan plan,bool published)
        {
            return new XElement("OdysseyScriptBuild",new XAttribute("schemaVersion",1),new XAttribute("game","K" + (plan.GameIndex+1)),plan.items.Select(item => new XElement("Script",new XAttribute("source",item.Source),new XAttribute("output",item.Destination),new XAttribute("status",published && item.Status == "Prepared" ? "Compiled" : item.Status),new XAttribute("workspace",item.Build == null ? "" : item.Build.Workspace),new XAttribute("milliseconds",item.Build == null ? 0 : item.Build.Duration.TotalMilliseconds),item.diagnostics.Take(1000).Select(d => new XElement("Diagnostic",new XAttribute("severity",d.Severity),new XAttribute("code",d.Code),new XAttribute("file",d.File ?? ""),new XAttribute("line",d.Line),new XAttribute("column",d.Column),d.Message)),new XElement("Sources",item.Sources.Select(s => new XElement("Source",new XAttribute("name",s.Name),new XAttribute("location",s.Location),new XAttribute("sha256",Hash(s.Bytes))))))),new XElement("Outputs",plan.transaction.writes.Where(w => !String.Equals(w.Path,plan.ReportPath,StringComparison.OrdinalIgnoreCase)).Select(w => new XElement("File",new XAttribute("path",w.Path),new XAttribute("bytes",w.Bytes.Length),new XAttribute("sha256",Hash(w.Bytes)))))).ToString();
        }
        private static ScriptDiagnostic Diagnostic(string file,string severity,string code,string message) { return new ScriptDiagnostic { File = file,Severity = severity,Code = code,Message = message }; }
        private static string Hash(byte[] bytes) { using (var hash = SHA256.Create()) return BitConverter.ToString(hash.ComputeHash(bytes)).Replace("-",""); }
    }
}
