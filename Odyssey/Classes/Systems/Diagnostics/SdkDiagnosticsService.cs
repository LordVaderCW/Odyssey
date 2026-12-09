// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Xml.Linq;
using Odyssey.Classes.Global.Application;
using Odyssey.Classes.Systems.Editor.Archives;
using Odyssey.Classes.Systems.Editor.Dialogue;
using Odyssey.Classes.Systems.Editor.GFF;
using Odyssey.Classes.Systems.Editor.Models;
using Odyssey.Classes.Systems.Editor.Modules;
using Odyssey.Classes.Systems.Editor.TwoDA;
using Odyssey.Classes.Systems.Editor.Walkmesh;
using Odyssey.Classes.Systems.Resources;

namespace Odyssey.Classes.Systems.Diagnostics
{
    /// <summary>One SDK assembly/namespace/capability observation; presence does not establish operational health.</summary>
    public sealed class SdkInspectionRow
    {
        /// <summary>Observed name.</summary>
        public string Name { get; internal set; }
        /// <summary>Metadata group.</summary>
        public string Category { get; internal set; }
        /// <summary>Version, where available.</summary>
        public string Version { get; internal set; }
        /// <summary>Observation status.</summary>
        public string Status { get; internal set; }
        /// <summary>Observation explanation.</summary>
        public string Description { get; internal set; }
        /// <summary>Loaded assembly location, where available.</summary>
        public string Location { get; internal set; }
        /// <summary>Assembly runtime metadata.</summary>
        public string Runtime { get; internal set; }
        /// <summary>Declared assembly processor architecture, not necessarily the host process architecture.</summary>
        public string Architecture { get; internal set; }
    }
    /// <summary>Actual host process counters; sampling does not invoke collection or benchmarks.</summary>
    public sealed class SdkPerformanceSample
    {
        /// <summary>UTC capture time.</summary>
        public DateTime CapturedUtc { get; internal set; }
        /// <summary>Process ID.</summary>
        public int ProcessId { get; internal set; }
        /// <summary>Working set bytes.</summary>
        public long WorkingSet { get; internal set; }
        /// <summary>Lifetime peak working set bytes.</summary>
        public long PeakWorkingSet { get; internal set; }
        /// <summary>Private memory bytes.</summary>
        public long PrivateBytes { get; internal set; }
        /// <summary>Managed allocation estimate without forcing collection.</summary>
        public long ManagedBytes { get; internal set; }
        /// <summary>Lifetime process CPU time.</summary>
        public double CpuSeconds { get; internal set; }
        /// <summary>Current thread count.</summary>
        public int Threads { get; internal set; }
        /// <summary>Generation 0 collections.</summary>
        public int Gen0 { get; internal set; }
        /// <summary>Generation 1 collections.</summary>
        public int Gen1 { get; internal set; }
        /// <summary>Generation 2 collections.</summary>
        public int Gen2 { get; internal set; }
    }
    /// <summary>Read-only SDK and loaded-host inventory; no plug-ins or assemblies are loaded to populate it.</summary>
    public sealed class SdkInspectionSnapshot
    {
        internal readonly List<SdkInspectionRow> namespaces = new List<SdkInspectionRow>(),assemblies = new List<SdkInspectionRow>(),capabilities = new List<SdkInspectionRow>();
        internal readonly List<string> problems = new List<string>();
        /// <summary>UTC observation time.</summary>
        public DateTime CapturedUtc { get; internal set; }
        /// <summary>Loaded SDK version.</summary>
        public string Version { get; internal set; }
        /// <summary>Loaded SDK location.</summary>
        public string SdkPath { get; internal set; }
        /// <summary>CLR version.</summary>
        public string Runtime { get; internal set; }
        /// <summary>Host process bits.</summary>
        public int ProcessBits { get; internal set; }
        /// <summary>Observed public API count.</summary>
        public int PublicTypes { get; internal set; }
        /// <summary>SDK namespace groups, not a service registration registry.</summary>
        public ReadOnlyCollection<SdkInspectionRow> Namespaces { get { return namespaces.AsReadOnly(); } }
        /// <summary>Assemblies already loaded in the current AppDomain.</summary>
        public ReadOnlyCollection<SdkInspectionRow> Assemblies { get { return assemblies.AsReadOnly(); } }
        /// <summary>API presence observations; diagnostics are separate.</summary>
        public ReadOnlyCollection<SdkInspectionRow> Capabilities { get { return capabilities.AsReadOnly(); } }
        /// <summary>Incomplete inventory observations.</summary>
        public ReadOnlyCollection<string> Problems { get { return problems.AsReadOnly(); } }
    }
    /// <summary>One independently rerunnable diagnostic check.</summary>
    public sealed class SdkDiagnosticCheck
    {
        internal Func<DiagnosticReport> Run;
        /// <summary>Stable check identity.</summary>
        public string Id { get; internal set; }
        /// <summary>Navigation category.</summary>
        public string Category { get; internal set; }
        /// <summary>What this bounded check actually tests.</summary>
        public string Description { get; internal set; }
    }
    /// <summary>Outcome and retained exception evidence for one SDK check.</summary>
    public sealed class SdkDiagnosticResult
    {
        /// <summary>Check descriptor.</summary>
        public SdkDiagnosticCheck Check { get; internal set; }
        /// <summary>Passed, Error, Warning, Information or Not run.</summary>
        public string Status { get; internal set; }
        /// <summary>Detailed coverage.</summary>
        public DiagnosticReport Findings { get; internal set; }
        /// <summary>Elapsed time.</summary>
        public TimeSpan Duration { get; internal set; }
        /// <summary>Exception type and message/stack, or empty.</summary>
        public string ExceptionDetails { get; internal set; }
        /// <summary>UTC completion time.</summary>
        public DateTime CompletedUtc { get; internal set; }
    }
    /// <summary>Inventory and bounded in-memory smoke checks for SDK hosts. No installed assets or persistent settings are changed.</summary>
    public static class SdkDiagnosticsService
    {
        /// <summary>Captures exported SDK types and already-loaded assembly metadata without activating plug-ins.</summary>
        public static SdkInspectionSnapshot Inspect()
        {
            Assembly sdk = typeof(clsMain).Assembly; var result = new SdkInspectionSnapshot { CapturedUtc = DateTime.UtcNow,Version = sdk.GetName().Version.ToString(),SdkPath = sdk.Location,Runtime = Environment.Version.ToString(),ProcessBits = IntPtr.Size*8 }; Type[] types;
            try { types = sdk.GetExportedTypes(); } catch (ReflectionTypeLoadException e) { types = e.Types.Where(t => t != null && t.IsPublic).ToArray(); result.problems.AddRange(e.LoaderExceptions.Where(x => x != null).Take(100).Select(x => x.Message)); }
            result.PublicTypes = types.Length;
            foreach (var group in types.GroupBy(t => t.Namespace ?? "(global)").OrderBy(g => g.Key)) result.namespaces.Add(new SdkInspectionRow { Name = group.Key,Category = "SDK namespace",Version = result.Version,Status = "API present",Description = group.Count()+" exported types; this is inventory, not a health check.",Location = sdk.Location });
            foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies().OrderBy(a => a.FullName).Take(1000)) { try { var name = assembly.GetName(); result.assemblies.Add(new SdkInspectionRow { Name = name.Name,Category = "Loaded assembly",Version = name.Version.ToString(),Status = "Loaded",Description = assembly.IsDynamic ? "Dynamic assembly; no file location." : "Already loaded in this AppDomain.",Location = assembly.IsDynamic ? "" : assembly.Location,Runtime = assembly.ImageRuntimeVersion,Architecture = name.ProcessorArchitecture.ToString() }); } catch (Exception e) { result.problems.Add("Assembly metadata unavailable: "+e.Message); } }
            foreach (var capability in new[] { typeof(ResourceValidationService),typeof(ResourceConversionService),typeof(ArchiveDocument),typeof(GffDocument),typeof(TwoDaDocument),typeof(TalkTableDocument),typeof(ModuleDocument),typeof(WalkmeshDocument),typeof(ModelSourceDocument),typeof(Odyssey.Classes.Systems.ScriptSystem.ScriptBatchBuildService),typeof(TerminalCommandClient),typeof(TerminalPalette) }) result.capabilities.Add(new SdkInspectionRow { Name = capability.Name,Category = capability.Namespace,Version = result.Version,Status = "API present",Description = "Public SDK API present. Run diagnostics for tested coverage; external tools and game behaviour are separate.",Location = sdk.Location });
            return result;
        }
        /// <summary>Samples current process counters without GC.Collect or a performance workload.</summary>
        public static SdkPerformanceSample SamplePerformance()
        { using (var process = Process.GetCurrentProcess()) { process.Refresh(); return new SdkPerformanceSample { CapturedUtc = DateTime.UtcNow,ProcessId = process.Id,WorkingSet = process.WorkingSet64,PeakWorkingSet = process.PeakWorkingSet64,PrivateBytes = process.PrivateMemorySize64,ManagedBytes = GC.GetTotalMemory(false),CpuSeconds = process.TotalProcessorTime.TotalSeconds,Threads = process.Threads.Count,Gen0 = GC.CollectionCount(0),Gen1 = GC.CollectionCount(1),Gen2 = GC.CollectionCount(2) }; } }
        /// <summary>Creates independent check descriptors against a captured SDK context and application directory.</summary>
        public static ReadOnlyCollection<SdkDiagnosticCheck> Checks(OdysseyContext context,string applicationDirectory)
        {
            if (context == null) throw new ArgumentNullException("context"); string root = Path.GetFullPath(applicationDirectory); var checks = new List<SdkDiagnosticCheck>();
            Action<string,string,string,Func<DiagnosticReport>> add = (id,category,description,run) => checks.Add(new SdkDiagnosticCheck { Id = id,Category = category,Description = description,Run = run });
            add("sdk.surface","Assembly Information","Enumerate exported SDK types and namespaces.",() => { var snapshot = Inspect(); var r = new DiagnosticReport(); r.Checks.Add(snapshot.PublicTypes+" exported SDK types in "+snapshot.Namespaces.Count+" namespaces."); r.Errors.AddRange(snapshot.Problems); r.Notes.Add("API presence does not prove every method works."); return r; });
            add("runtime.process","Runtime Environment","Read process/runtime metadata and counters.",() => { var sample = SamplePerformance(); return Passed("CLR "+Environment.Version+"; "+(IntPtr.Size*8)+"-bit process "+sample.ProcessId+"; "+sample.Threads+" threads."); });
            add("core.gff","Resource Systems","Round-trip a small GFF resource in memory.",() => { using (var document = GffDocument.Create("UTC","diagnostic.utc",0)) using (var copy = GffDocument.Load(document.GetBytes(),"diagnostic.utc",0,true)) { copy.Model.ValidateStructures(); return Passed("GFF binary writer, parser and structure validation completed."); } });
            add("core.archive","Archive Systems","Round-trip an unknown resource type through an ERF-family archive.",() => { var archive = ArchiveDocument.Create("diagnostic.erf","ERF"); archive.Apply(e => e.Put(new ArchiveResource("diagnostic",65530,new byte[] { 0,1,255 }),false)); var copy = ArchiveDocument.Load(archive.GetBytes(),"diagnostic.erf",true); if (!copy.Resources.Single().GetBytes().SequenceEqual(new byte[] { 0,1,255 })) throw new InvalidDataException("Archive payload changed during round trip."); return Passed("Archive round trip preserved unknown-type payload bytes."); });
            add("editor.table","Editor Systems","Exercise a table edit, undo and redo in memory.",() => { using (var table = TwoDaDocument.Create("diagnostic.2da",0,"label")) { table.Apply(e => e.AddRow("0","diagnostic")); if (!table.CanUndo) throw new InvalidOperationException("Table edit was not undoable."); table.Undo(); if (!table.CanRedo) throw new InvalidOperationException("Table undo was not redoable."); table.Redo(); using (var copy = TwoDaDocument.Load(table.Serialize(TwoDaFormat.Binary),"diagnostic.2da",0,true)) { if (copy.Editor.GetCellValue(0,1) != "diagnostic") throw new InvalidDataException("Table value changed."); } return Passed("Table edit, undo/redo and binary round trip completed."); } });
            add("editor.tlk","Editor Systems","Round-trip one TLK entry in memory.",() => { using (var tlk = TalkTableDocument.Create("diagnostic.tlk",0,0)) { tlk.Apply(e => e.AddEntry("Diagnostic text")); using (var copy = TalkTableDocument.Load(tlk.GetBytes(),"diagnostic.tlk",0,true)) { if (copy.Editor.GetEntry(0).Text != "Diagnostic text") throw new InvalidDataException("TLK text changed."); } return Passed("TLK entry round trip completed."); } });
            add("script.bytecode","Scripting Systems","Inspect a minimal NCS instruction stream; does not compile or execute NSS.",() => CompiledScriptInspector.Inspect(new byte[] { 78,67,83,32,86,49,46,48,0x42,0,0,0,15,0x20,0 }).Report);
            add("geometry.layout","Mathematics and Geometry","Round-trip a room position through LYT parsing.",() => { var layout = AreaLayout.Create(); layout.AddRoom("diagnostic",1,2,3); if (AreaLayout.Parse(layout.GetBytes()).Rooms.Count != 1) throw new InvalidDataException("Layout room count changed."); return Passed("Room coordinate/layout round trip completed; no rendering or game traversal tested."); });
            for (int index = 0;index < 2;index++) { var game = context.GetGame(index); add("game.k"+(index+1),"Game Installations","Read configured K"+(index+1)+" paths; do not launch or modify the game.",() => { if (String.IsNullOrWhiteSpace(game.DirectoryPath)) { var r = new DiagnosticReport(); r.Notes.Add(game.GameName+" is not configured. Game installation is optional for authoring."); r.SkippedChecks.Add("Game installation paths were not tested."); return r; } return GameInstallationService.Validate(game.Configuration == null ? GameInstallationService.Create(game.Version,game.DirectoryPath) : game.Configuration.Clone(),false); }); }
            add("host.terminal","Developer Terminal","Inspect terminal file availability and discover current-user command endpoints.",() => { var r = new DiagnosticReport(); string exe = Path.Combine(root,"OdysseyDeveloperTerminal.exe"); if (File.Exists(exe)) r.Checks.Add("Terminal executable exists: "+exe); else r.Warnings.Add("Build OdysseyDeveloperTerminal in this output configuration to use the terminal."); r.Notes.Add(TerminalCommandClient.ListConnections().Length+" current-user terminal endpoint(s) advertised."); r.SkippedChecks.Add("No process was launched and no command was submitted."); return r; });
            add("host.mcp","MCP Interface","Inspect MCP host executable availability without launching it.",() => { var r = new DiagnosticReport(); if (File.Exists(Path.Combine(root,"OdysseyDeveloperTerminal.exe"))) r.Notes.Add("The terminal executable provides the --mcp entry point."); else r.Warnings.Add("The terminal executable providing --mcp is absent from this output directory."); r.SkippedChecks.Add("MCP handshake, client configuration and tool execution were not tested."); return r; });
            add("sdk.dependencies","Dependencies","Compare SDK assembly references with loaded or adjacent assembly metadata.",() => { var r = new DiagnosticReport(); var loaded = AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetName().Name).ToArray(); foreach (var reference in typeof(clsMain).Assembly.GetReferencedAssemblies()) { if (loaded.Contains(reference.Name,StringComparer.OrdinalIgnoreCase)) r.Checks.Add(reference.Name+" is loaded."); else { string path = Path.Combine(root,reference.Name+".dll"); if (File.Exists(path)) { var identity = AssemblyName.GetAssemblyName(path); r.Checks.Add(identity.FullName+" manifest read; assembly was not loaded by this check."); } else r.SkippedChecks.Add(reference.Name+" is not loaded or adjacent; framework/GAC binding was not attempted."); } } return r; });
            add("runtime.performance","Performance","Sample the host process without forcing garbage collection or running a benchmark.",() => { var sample = SamplePerformance(); return Passed("Working set "+sample.WorkingSet+" bytes; private memory "+sample.PrivateBytes+" bytes; lifetime CPU "+sample.CpuSeconds+" seconds. These are measurements, not health thresholds."); });
            return checks.AsReadOnly();
        }
        private static DiagnosticReport Passed(string check) { var report = new DiagnosticReport(); report.Checks.Add(check); return report; }
        /// <summary>Runs at most 100 selected checks, preserving unrun entries after cancellation and per-check exception evidence.</summary>
        public static ReadOnlyCollection<SdkDiagnosticResult> Run(IEnumerable<SdkDiagnosticCheck> selected,CancellationToken token,Action<int,int> progress = null)
        {
            if (selected == null) throw new ArgumentNullException("selected"); var checks = selected.Take(101).ToArray(); if (checks.Length == 0 || checks.Length > 100 || checks.Any(c => c == null || c.Run == null)) throw new ArgumentException("Select between 1 and 100 SDK checks."); var results = new List<SdkDiagnosticResult>();
            foreach (var check in checks) { var result = new SdkDiagnosticResult { Check = check,Status = "Not run",Findings = new DiagnosticReport(),ExceptionDetails = "" }; results.Add(result); var watch = Stopwatch.StartNew();
                if (!token.IsCancellationRequested) try { result.Findings = check.Run(); result.Status = result.Findings.Errors.Count > 0 ? "Error" : result.Findings.Warnings.Count > 0 ? "Warning" : result.Findings.Checks.Count == 0 ? "Information" : "Passed"; } catch (Exception e) { result.Status = "Error"; result.Findings.Errors.Add(check.Description+" "+e.Message); result.ExceptionDetails = e.ToString(); }
                else result.Findings.SkippedChecks.Add("Not run because diagnostics were cancelled."); result.Duration = watch.Elapsed; result.CompletedUtc = DateTime.UtcNow; if (progress != null) progress(results.Count,checks.Length);
            } return results.AsReadOnly();
        }
        /// <summary>Exports actual check findings and explicit skipped coverage without writing files.</summary>
        public static string ExportReport(IEnumerable<SdkDiagnosticResult> results)
        { if (results == null) throw new ArgumentNullException("results"); var selected = results.Take(101).ToArray(); if (selected.Length > 100) throw new ArgumentException("Report at most 100 checks."); return new XElement("OdysseySdkDiagnostics",new XAttribute("schemaVersion",1),new XAttribute("sdkVersion",typeof(clsMain).Assembly.GetName().Version.ToString()),new XAttribute("processBits",IntPtr.Size*8),new XAttribute("runtime",Environment.Version.ToString()),new XElement("Coverage","Bounded in-memory smoke checks and read-only host observations. This does not prove every SDK feature or game/mod runtime behaviour."),selected.Select(r => new XElement("Check",new XAttribute("id",r.Check.Id),new XAttribute("category",r.Check.Category),new XAttribute("status",r.Status),new XAttribute("utc",r.CompletedUtc.ToString("o")),new XAttribute("milliseconds",r.Duration.TotalMilliseconds),new XElement("Description",r.Check.Description),r.Findings.Checks.Select(s => new XElement("Passed",s)),r.Findings.Errors.Select(s => new XElement("Error",s)),r.Findings.Warnings.Select(s => new XElement("Warning",s)),r.Findings.Notes.Select(s => new XElement("Information",s)),r.Findings.SkippedChecks.Select(s => new XElement("NotChecked",s)),String.IsNullOrEmpty(r.ExceptionDetails) ? null : new XElement("Exception",r.ExceptionDetails)))).ToString(); }
        /// <summary>Exports TXT, XML, JSON, HTML or CSV. CSV protects spreadsheet formula prefixes; no files are written.</summary>
        public static string ExportReport(IEnumerable<SdkDiagnosticResult> results,string format)
        {
            if (results == null) throw new ArgumentNullException("results"); var selected = results.Take(101).ToArray(); string xml = ExportReport(selected); string kind = (format ?? "xml").TrimStart('.').ToLowerInvariant(); if (kind == "xml") return xml;
            string coverage = XElement.Parse(xml).Element("Coverage").Value;
            Func<SdkDiagnosticResult,string> detail = r => String.Join(Environment.NewLine,r.Findings.Checks.Select(s => "Checked: "+s).Concat(r.Findings.Errors.Select(s => "Error: "+s)).Concat(r.Findings.Warnings.Select(s => "Warning: "+s)).Concat(r.Findings.Notes.Select(s => "Information: "+s)).Concat(r.Findings.SkippedChecks.Select(s => "Not checked: "+s)).Concat(String.IsNullOrEmpty(r.ExceptionDetails) ? new string[0] : new[] { r.ExceptionDetails }).ToArray());
            string text = "Odyssey SDK "+typeof(clsMain).Assembly.GetName().Version+" / CLR "+Environment.Version+" / "+(IntPtr.Size*8)+"-bit"+Environment.NewLine+coverage+Environment.NewLine+String.Join(Environment.NewLine+Environment.NewLine,selected.Select(r => r.Check.Id+" / "+r.Status+" / "+r.CompletedUtc.ToString("o")+Environment.NewLine+r.Check.Description+Environment.NewLine+detail(r)).ToArray());
            if (kind == "txt" || kind == "log") return text;
            if (kind == "html") return "<!doctype html><html><head><meta charset=\"utf-8\"><title>Odyssey SDK diagnostics</title></head><body><h1>Odyssey SDK diagnostics</h1><pre>"+System.Security.SecurityElement.Escape(text)+"</pre></body></html>";
            if (kind == "json") return new System.Web.Script.Serialization.JavaScriptSerializer { MaxJsonLength = 8*1024*1024 }.Serialize(new { schemaVersion = 1,sdkVersion = typeof(clsMain).Assembly.GetName().Version.ToString(),processBits = IntPtr.Size*8,runtime = Environment.Version.ToString(),coverage = coverage,checks = selected.Select(r => new { id = r.Check.Id,category = r.Check.Category,status = r.Status,utc = r.CompletedUtc.ToString("o"),milliseconds = r.Duration.TotalMilliseconds,description = r.Check.Description,details = detail(r) }).ToArray() });
            if (kind == "csv") {
                Func<string,string> quote = value => { value = value ?? ""; if (value.Length > 0 && "=+-@\t\r".IndexOf(value[0]) >= 0) value = "'"+value; return "\""+value.Replace("\"","\"\"")+"\""; };
                return "Id,Category,Status,UTC,Milliseconds,Description,Details,Coverage\r\n"+String.Join("\r\n",selected.Select(r => String.Join(",",new[] { r.Check.Id,r.Check.Category,r.Status,r.CompletedUtc.ToString("o"),r.Duration.TotalMilliseconds.ToString(System.Globalization.CultureInfo.InvariantCulture),r.Check.Description,detail(r),coverage }.Select(quote).ToArray())).ToArray())+"\r\n";
            }
            throw new ArgumentException("Choose TXT, XML, JSON, HTML or CSV report format.","format");
        }
    }
}
