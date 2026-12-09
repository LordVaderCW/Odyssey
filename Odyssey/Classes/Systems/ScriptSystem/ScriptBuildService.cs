// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Xml;
using System.Xml.Serialization;
using Odyssey.Classes.Systems.Diagnostics;
using Odyssey.Classes.Systems.Editor.Text;
using Odyssey.Classes.Systems.Resources;

namespace Odyssey.Classes.Systems.ScriptSystem
{
    /// <summary>Explicit command contract for a locally installed NSS compiler. No compiler is downloaded or assumed.</summary>
    public sealed class ScriptCompilerProfile
    {
        /// <summary>Creates an unconfigured compiler profile with a 120-second timeout.</summary>
        public ScriptCompilerProfile() { Executable = Arguments = OptimiseArguments = DebugArguments = OutputDirectory = ""; TimeoutSeconds = 120; }
        /// <summary>Absolute path to a locally installed compiler.</summary>
        [Description("Full path to the installed compiler executable; launched directly without a command shell.")]
        public string Executable { get; set; }
        /// <summary>Command-line template with automatically quoted path tokens.</summary>
        [Description("Compiler arguments. {input}, {output}, {directory} are automatically quoted; {game} is 1 or 2. Optional {optimise} and {debug} expand the flags below. Do not add quotes around tokens.")]
        public string Arguments { get; set; }
        /// <summary>Flags expanded when optimisation is requested.</summary>
        [Description("Argument text used for {optimise}; leave empty if unsupported.")]
        public string OptimiseArguments { get; set; }
        /// <summary>Flags expanded when debug information is requested.</summary>
        [Description("Argument text used for {debug}; leave empty if unsupported. A sibling .ndb file is retained in the build workspace.")]
        public string DebugArguments { get; set; }
        /// <summary>Maximum compiler duration, from 1 to 3600 seconds.</summary>
        public int TimeoutSeconds { get; set; }
        /// <summary>Compiler exit code representing successful execution.</summary>
        public int SuccessExitCode { get; set; }
        /// <summary>Optional host output root; empty selects the host default.</summary>
        [Description("Optional directory for compiled NCS files. Empty uses the SDK Build/Scripts directory.")]
        public string OutputDirectory { get; set; }
        /// <summary>Semicolon-separated include folders used by the desktop host.</summary>
        [Description("Additional include directories, separated by semicolons. Open buffers and the current source directory take precedence; the selected game is the final fallback.")]
        public string IncludeDirectories { get; set; }
        /// <summary>Reads a bounded XML profile with external entities and DTDs disabled.</summary>
        public static ScriptCompilerProfile Load(string path)
        { using (var reader = XmlReader.Create(path, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null, MaxCharactersInDocument = 1048576 })) return (ScriptCompilerProfile)new XmlSerializer(typeof(ScriptCompilerProfile)).Deserialize(reader); }
        /// <summary>Atomically writes the profile as XML.</summary>
        public void Save(string path)
        { using (var stream = new MemoryStream()) { new XmlSerializer(typeof(ScriptCompilerProfile)).Serialize(stream, this); ResourceFileWriter.Write(path, stream.ToArray(), true, false); } }
        /// <summary>Returns an independent configuration copy.</summary>
        public ScriptCompilerProfile Clone() { return (ScriptCompilerProfile)MemberwiseClone(); }
        /// <summary>Checks executable availability, required argument tokens and requested option support.</summary>
        public void Validate(bool optimise, bool debug)
        {
            if (String.IsNullOrWhiteSpace(Executable) || !Path.IsPathRooted(Executable) || !File.Exists(Executable)) throw new FileNotFoundException("Choose an installed NSS compiler executable in Script Editor Settings.", Executable);
            if (String.IsNullOrWhiteSpace(Arguments) || !Arguments.Contains("{input}")) throw new InvalidOperationException("Set the compiler arguments in Settings, including {input} and the output syntax supported by your compiler.");
            if (TimeoutSeconds < 1 || TimeoutSeconds > 3600) throw new ArgumentOutOfRangeException("TimeoutSeconds", "Use a timeout between 1 and 3600 seconds.");
            if (optimise && (String.IsNullOrWhiteSpace(OptimiseArguments) || !Arguments.Contains("{optimise}"))) throw new InvalidOperationException("This compiler profile does not define optimisation flags. Configure them or clear Optimise.");
            if (debug && (String.IsNullOrWhiteSpace(DebugArguments) || !Arguments.Contains("{debug}"))) throw new InvalidOperationException("This compiler profile does not define debug flags. Configure them or clear Generate debug information.");
        }
    }
    /// <summary>A named source buffer and its provenance for dependency resolution.</summary>
    public sealed class ScriptSource
    {
        /// <summary>Validated flat NSS filename.</summary>
        public string Name { get; private set; }
        /// <summary>Original location for diagnostics, not a staging path.</summary>
        public string Location { get; private set; }
        /// <summary>Private input copy exposed for serialization; callers must not mutate it during a build.</summary>
        public byte[] Bytes { get; private set; }
        /// <summary>Validates the flat resource name and copies its bytes.</summary>
        public ScriptSource(string name, byte[] bytes, string location)
        { if (bytes == null) throw new ArgumentNullException("bytes"); Name = NormalizeName(name); Bytes = (byte[])bytes.Clone(); Location = location ?? Name; }
        /// <summary>Decodes the source using SDK text-encoding detection.</summary>
        public string ReadText() { return ScriptDocument.Load(Bytes, Name, -1, true).Editor.Text; }
        /// <summary>Validates a flat resource name and adds the NSS extension if absent; rejects paths.</summary>
        public static string NormalizeName(string name)
        {
            if (String.IsNullOrWhiteSpace(name) || !Regex.IsMatch(name, @"^[A-Za-z0-9_]+(?:\.[nN][sS][sS])?$")) throw new ArgumentException("Use an NSS resource name containing letters, numbers and underscores, without a directory: " + name);
            return Path.GetFileNameWithoutExtension(name) + ".nss";
        }
    }
    /// <summary>A bounded source closure and its include/structure findings.</summary>
    public sealed class ScriptDependencySet
    {
        /// <summary>Creates an empty dependency result.</summary>
        public ScriptDependencySet() { Sources = new List<ScriptSource>(); Diagnostics = new List<ScriptDiagnostic>(); }
        /// <summary>Resolved sources in deterministic discovery order, one per case-insensitive name.</summary>
        public List<ScriptSource> Sources { get; private set; }
        /// <summary>Missing include, cycle and structural findings.</summary>
        public List<ScriptDiagnostic> Diagnostics { get; private set; }
        /// <summary>Freezes the complete include closure; resolver should prefer open buffers, local/project files, then matching game sources.</summary>
        public static ScriptDependencySet Resolve(ScriptSource root, Func<string, ScriptSource> resolver, bool requireEngineDefinitions, CancellationToken cancel)
        {
            if (root == null || resolver == null) throw new ArgumentNullException();
            var result = new ScriptDependencySet(); var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase); var active = new HashSet<string>(StringComparer.OrdinalIgnoreCase); long bytes = 0;
            Action<ScriptSource, int> visit = null; visit = (source, depth) => {
                cancel.ThrowIfCancellationRequested(); if (depth > 128 || visited.Count > 2048) throw new InvalidDataException("The script include graph is too large.");
                if (active.Contains(source.Name)) { result.Diagnostics.Add(new ScriptDiagnostic { Severity = "Warning", Code = "NSS-CYCLE", File = source.Name, Message = "Circular include. The compiler must determine whether this is supported." }); return; }
                if (!visited.Add(source.Name)) return;
                bytes += source.Bytes.Length; if (bytes > 64 * 1024 * 1024) throw new InvalidDataException("The script dependency snapshot exceeds 64 MiB.");
                active.Add(source.Name); result.Sources.Add(source); var analysis = ScriptAnalysis.Inspect(source.ReadText(), source.Name); result.Diagnostics.AddRange(analysis.Diagnostics);
                foreach (var include in analysis.Includes)
                {
                    ScriptSource dependency = null; string problem = "Include could not be found in open documents, local/include folders or the selected game.";
                    try { dependency = resolver(ScriptSource.NormalizeName(include.Name)); } catch (ArgumentException error) { problem = error.Message; }
                    if (dependency == null) result.Diagnostics.Add(new ScriptDiagnostic { Severity = "Error", Code = "NSS-INCLUDE", File = source.Name, Line = include.Line, Column = include.Column, Message = include.Name + ": " + problem });
                    else visit(dependency, depth + 1);
                }
                active.Remove(source.Name);
            };
            visit(root, 0);
            if (requireEngineDefinitions && !visited.Contains("nwscript.nss"))
            { var engine = resolver("nwscript.nss"); if (engine == null) result.Diagnostics.Add(new ScriptDiagnostic { Severity = "Error", Code = "NSS-ENGINE", File = root.Name, Message = "The selected game's nwscript.nss was not found. Configure that game installation or add its script definitions to an include folder." }); else visit(engine, 0); }
            return result;
        }
    }
    /// <summary>Compiler outcome; only successful builds replace the published NCS.</summary>
    public sealed class ScriptBuildResult
    {
        /// <summary>Creates an empty unsuccessful build result.</summary>
        public ScriptBuildResult() { Output = OutputPath = Workspace = ""; Diagnostics = new List<ScriptDiagnostic>(); }
        /// <summary>Whether validated compiled bytes were published.</summary>
        public bool Success { get; internal set; }
        /// <summary>Whether cancellation stopped this build.</summary>
        public bool Cancelled { get; internal set; }
        /// <summary>Captured stdout and stderr, bounded to 4 MiB.</summary>
        public string Output { get; internal set; }
        /// <summary>Published NCS path on success, otherwise empty.</summary>
        public string OutputPath { get; internal set; }
        /// <summary>Unique staging directory retained for inspection and optional debug files.</summary>
        public string Workspace { get; internal set; }
        /// <summary>Elapsed build time.</summary>
        public TimeSpan Duration { get; internal set; }
        /// <summary>Structural, dependency, compiler and process findings.</summary>
        public List<ScriptDiagnostic> Diagnostics { get; private set; }
    }
    /// <summary>Compiles an immutable dependency snapshot in a unique workspace. Failed/cancelled builds never replace prior output.</summary>
    public static class ScriptBuildService
    {
        /// <summary>Runs the configured compiler on a staged dependency snapshot; supports timeout, cancellation and warnings-as-errors, and retains previous output on failure.</summary>
        public static ScriptBuildResult Compile(ScriptCompilerProfile profile, ScriptDependencySet dependencies, string sourceName, int gameIndex, string buildDirectory, bool optimise, bool debug, bool warningsAsErrors, CancellationToken cancel)
        {
            if (profile == null || dependencies == null) throw new ArgumentNullException();
            if (gameIndex < 0 || gameIndex > 1) throw new ArgumentOutOfRangeException("gameIndex", "Select K1 or K2 before compiling.");
            profile = profile.Clone(); profile.Validate(optimise, debug); sourceName = ScriptSource.NormalizeName(sourceName);
            if (!dependencies.Sources.Any(s => String.Equals(s.Name, sourceName, StringComparison.OrdinalIgnoreCase))) throw new ArgumentException("The source is not present in the dependency snapshot.");
            var result = new ScriptBuildResult(); var timer = Stopwatch.StartNew(); result.Diagnostics.AddRange(dependencies.Diagnostics);
            if (result.Diagnostics.Any(d => d.Severity == "Error" || warningsAsErrors && d.Severity == "Warning")) { result.Output = "Compilation stopped: fix dependency diagnostics first."; return result; }
            string root = Path.GetFullPath(buildDirectory); string workspace = Path.Combine(root, ".work", Guid.NewGuid().ToString("N")); result.Workspace = workspace;
            string input = Path.Combine(workspace, sourceName), output = Path.ChangeExtension(input, ".ncs");
            var log = new StringBuilder(); object gate = new object(); bool truncated = false;
            Action<string> append = line => { if (line == null) return; lock (gate) { if (log.Length < 4 * 1024 * 1024) log.AppendLine(line); else truncated = true; } };
            try
            {
                cancel.ThrowIfCancellationRequested(); Directory.CreateDirectory(workspace);
                foreach (var source in dependencies.Sources) { cancel.ThrowIfCancellationRequested(); File.WriteAllBytes(Path.Combine(workspace, ScriptSource.NormalizeName(source.Name)), source.Bytes); }
                var tokens = new Dictionary<string, string> { { "input", Quote(input) }, { "output", Quote(output) }, { "directory", Quote(workspace) }, { "game", (gameIndex + 1).ToString() }, { "optimise", optimise ? profile.OptimiseArguments : "" }, { "debug", debug ? profile.DebugArguments : "" } };
                string arguments = Regex.Replace(profile.Arguments, @"\{(\w+)\}", m => { string value; if (!tokens.TryGetValue(m.Groups[1].Value, out value)) throw new ArgumentException("Unknown compiler argument token: " + m.Value); return value; });
                using (var process = new Process { StartInfo = new ProcessStartInfo(profile.Executable, arguments) { WorkingDirectory = workspace, UseShellExecute = false, CreateNoWindow = true, WindowStyle = ProcessWindowStyle.Hidden, RedirectStandardOutput = true, RedirectStandardError = true } })
                {
                    process.OutputDataReceived += (sender, e) => append(e.Data); process.ErrorDataReceived += (sender, e) => append(e.Data);
                    process.Start(); process.BeginOutputReadLine(); process.BeginErrorReadLine();
                    try
                    {
                        while (!process.WaitForExit(50)) { cancel.ThrowIfCancellationRequested(); if (timer.Elapsed.TotalSeconds > profile.TimeoutSeconds) throw new TimeoutException("Compiler exceeded " + profile.TimeoutSeconds + " seconds."); }
                        process.WaitForExit(); cancel.ThrowIfCancellationRequested();
                        if (process.ExitCode != profile.SuccessExitCode) result.Diagnostics.Add(new ScriptDiagnostic { Severity = "Error", Code = "NSS-EXIT", File = sourceName, Message = "Compiler exited with code " + process.ExitCode + ". See Output for its explanation." });
                    }
                    finally { if (!process.HasExited) { process.Kill(); process.WaitForExit(5000); } }
                }
                result.Diagnostics.AddRange(ParseDiagnostics(log.ToString(), sourceName));
                if (truncated) result.Diagnostics.Add(new ScriptDiagnostic { Severity = "Error", Code = "NSS-LOG", File = sourceName, Message = "Compiler output exceeded 4 MiB; the log was truncated." });
                if (!result.Diagnostics.Any(d => d.Severity == "Error" || warningsAsErrors && d.Severity == "Warning"))
                {
                    if (!File.Exists(output)) throw new InvalidDataException("Compiler produced no " + Path.GetFileName(output) + ". Check the configured output arguments.");
                    if (new FileInfo(output).Length > 16 * 1024 * 1024) throw new InvalidDataException("Compiled script exceeds 16 MiB.");
                    byte[] compiled = File.ReadAllBytes(output); var inspection = CompiledScriptInspector.Inspect(compiled);
                    if (inspection.Report.Errors.Count > 0) throw new InvalidDataException("Compiler output is not a valid supported NCS: " + inspection.Report.Errors[0]);
                    cancel.ThrowIfCancellationRequested(); string destination = Path.Combine(root, Path.GetFileName(output)); ResourceFileWriter.Write(destination, compiled, true, true);
                    result.OutputPath = destination; result.Success = true;
                }
            }
            catch (OperationCanceledException) { result.Cancelled = true; append("Compilation cancelled. Previous output was retained."); }
            catch (Exception error) { result.Diagnostics.Add(new ScriptDiagnostic { Severity = "Error", Code = "NSS-BUILD", File = sourceName, Message = error.Message }); }
            finally { result.Output = log.ToString(); result.Duration = timer.Elapsed; }
            return result;
        }
        /// <summary>Parses file(line,column) and file:line:column compiler errors/warnings; other output remains in the complete log.</summary>
        public static List<ScriptDiagnostic> ParseDiagnostics(string output, string defaultFile)
        {
            var result = new List<ScriptDiagnostic>();
            foreach (string line in output.Replace("\r", "").Split('\n'))
            {
                var match = Regex.Match(line, @"^(?:(.+?)\((\d+)(?:,(\d+))?\)\s*:?\s*)?(error|warning|fatal error)\b\s*(.*)$", RegexOptions.IgnoreCase, TimeSpan.FromSeconds(1));
                if (!match.Success) match = Regex.Match(line, @"^(.+?):(\d+)(?::(\d+))?:\s*(error|warning|fatal error)\b\s*(.*)$", RegexOptions.IgnoreCase, TimeSpan.FromSeconds(1));
                if (!match.Success) continue; int row, col; Int32.TryParse(match.Groups[2].Value, out row); Int32.TryParse(match.Groups[3].Value, out col);
                result.Add(new ScriptDiagnostic { File = match.Groups[1].Success ? match.Groups[1].Value.Trim() : defaultFile, Line = row, Column = col, Severity = match.Groups[4].Value.Equals("warning", StringComparison.OrdinalIgnoreCase) ? "Warning" : "Error", Code = "NSS-COMPILER", Message = match.Groups[5].Value.Trim(' ', ':') });
            }
            return result;
        }
        private static string Quote(string value)
        {
            var text = new StringBuilder("\""); int slashes = 0;
            foreach (char c in value) { if (c == '\\') { slashes++; continue; } text.Append('\\', c == '"' ? slashes * 2 + 1 : slashes); text.Append(c); slashes = 0; }
            return text.Append('\\', slashes * 2).Append('"').ToString();
        }
    }
}
