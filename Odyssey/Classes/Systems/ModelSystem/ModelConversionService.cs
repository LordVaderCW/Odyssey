// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Xml;
using System.Xml.Serialization;
using Odyssey.Classes.Systems.Editor.Models;
using Odyssey.Classes.Systems.Resources;

namespace Odyssey.Classes.Systems.ModelSystem
{
    /// <summary>Explicit local MDLOps configuration. Conversion preserves source inputs in an isolated diagnostic workspace.</summary>
    public sealed class ModelConversionProfile
    {
        /// <summary>Full path to a locally installed MDLOps 1.0.2-compatible executable.</summary>
        public string Executable { get; set; }
        /// <summary>Maximum conversion duration, from 1 to 3600 seconds.</summary>
        public int TimeoutSeconds { get; set; }
        /// <summary>Creates an unconfigured profile.</summary>
        public ModelConversionProfile() { Executable = ""; TimeoutSeconds = 120; }
        /// <summary>Reads bounded XML without DTDs or external entities.</summary>
        public static ModelConversionProfile Load(string path)
        { using (var reader = XmlReader.Create(path, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null, MaxCharactersInDocument = 1048576 })) return (ModelConversionProfile)new XmlSerializer(typeof(ModelConversionProfile)).Deserialize(reader); }
        /// <summary>Atomically saves settings and backs up any previous profile.</summary>
        public void Save(string path)
        { using (var stream = new MemoryStream()) { new XmlSerializer(typeof(ModelConversionProfile)).Serialize(stream, this); ResourceFileWriter.Write(path, stream.ToArray(), true, true); } }
    }
    /// <summary>Retained conversion outputs and process evidence. Publishing to a game/workspace is a separate host operation.</summary>
    public sealed class ModelConversionResult
    {
        /// <summary>Whether exit status and expected output checks succeeded.</summary>
        public bool Success { get; internal set; }
        /// <summary>Whether the caller cancelled the process.</summary>
        public bool Cancelled { get; internal set; }
        /// <summary>Unique directory containing the input snapshot, outputs and log.</summary>
        public string DirectoryPath { get; internal set; }
        /// <summary>Generated binary MDL or ASCII model source path.</summary>
        public string ModelPath { get; internal set; }
        /// <summary>Generated companion MDX path when compiling.</summary>
        public string MdxPath { get; internal set; }
        /// <summary>Bounded captured output, errors and validation findings.</summary>
        public string Log { get; internal set; }
    }
    /// <summary>Runs MDLOps directly, without a shell, against frozen source/companion buffers. Conversion does not imply gameplay correctness.</summary>
    public static class ModelConversionService
    {
        /// <summary>Compiles ASCII or decompiles a binary pair in an isolated directory. The dependency dictionary supplies explicit MDL/MDX supermodels.</summary>
        /// <remarks>Animations and skins are retained; saber conversion and vertex welding are not requested. MDLOps may still regenerate derived data. Original resources are never replaced.</remarks>
        public static ModelConversionResult Convert(ModelConversionProfile profile, byte[] model, byte[] mdx, string resourceName, int gameIndex, string buildDirectory, IDictionary<string, byte[]> dependencies, CancellationToken cancel)
        {
            if (profile == null || model == null) throw new ArgumentNullException();
            if (!Path.IsPathRooted(profile.Executable ?? "") || !File.Exists(profile.Executable)) throw new FileNotFoundException("Configure the full path to MDLOps in Model conversion settings.", profile.Executable);
            if (profile.TimeoutSeconds < 1 || profile.TimeoutSeconds > 3600) throw new ArgumentOutOfRangeException("TimeoutSeconds");
            if (gameIndex != 0 && gameIndex != 1) throw new ArgumentException("Select K1 or K2 before model conversion.");
            if (String.IsNullOrWhiteSpace(resourceName) || Path.GetFileName(resourceName) != resourceName) throw new ArgumentException("Use a flat model resource name without a directory.");
            string name = Path.GetFileNameWithoutExtension(resourceName); if (!Regex.IsMatch(name, @"^[A-Za-z0-9_]{1,64}$")) throw new ArgumentException("Use a flat model resource name containing letters, digits or underscores.");
            bool binary = model.Length >= 4 && BitConverter.ToUInt32(model, 0) == 0;
            byte[] originalSource = (byte[])model.Clone();
            if (binary) CheckPair(model, mdx); else { var source = ModelSourceDocument.Load(model, name + ".ascii", gameIndex, true); source.ReadSource().ValidateForCompilation(); model = new UTF8Encoding(false).GetBytes(source.Text); }
            var inputs = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase) { { name + ".mdl", (byte[])model.Clone() } }; if (binary) inputs.Add(name + ".mdx", (byte[])mdx.Clone());
            if (dependencies != null) foreach (var pair in dependencies) { if (!Regex.IsMatch(pair.Key, @"^[A-Za-z0-9_]{1,64}\.(?:mdl|mdx)$", RegexOptions.IgnoreCase)) throw new ArgumentException("Dependencies must be flat MDL/MDX resource names."); if (pair.Value == null || pair.Value.Length > 67108864) throw new InvalidDataException("Invalid model dependency buffer."); if (inputs.ContainsKey(pair.Key)) { if (!inputs[pair.Key].SequenceEqual(pair.Value)) throw new InvalidDataException("Conflicting model dependency: " + pair.Key); } else inputs.Add(pair.Key, (byte[])pair.Value.Clone()); }
            if (inputs.Sum(pair => (long)pair.Value.Length) > 268435456) throw new InvalidDataException("Model dependency snapshot exceeds 256 MiB.");
            cancel.ThrowIfCancellationRequested(); string directory = Path.Combine(Path.GetFullPath(buildDirectory), "model-" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(directory); foreach (var pair in inputs) File.WriteAllBytes(Path.Combine(directory, pair.Key), pair.Value); if (!binary) File.WriteAllBytes(Path.Combine(directory, "source-original.bytes"), originalSource);
            var result = new ModelConversionResult { DirectoryPath = directory, ModelPath = Path.Combine(directory, name + (binary ? "-ascii.mdl" : "-k" + (gameIndex + 1) + "-bin.mdl")), MdxPath = binary ? null : Path.Combine(directory, name + "-k" + (gameIndex + 1) + "-bin.mdx") };
            var output = new StringBuilder(); object gate = new object(); bool truncated = false;
            Action<string> append = line => { if (line == null) return; lock (gate) { if (output.Length + line.Length < 1048576) output.AppendLine(line); else if (!truncated) { output.AppendLine("[Further converter output truncated.]"); truncated = true; } } };
            try {
                using (var process = new Process()) {
                    process.StartInfo = new ProcessStartInfo { FileName = profile.Executable, Arguments = "-k" + (gameIndex + 1) + " --no-convert-saber --smoothgroups \"" + Path.Combine(directory, name + ".mdl") + "\"", WorkingDirectory = directory, UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardError = true };
                    process.OutputDataReceived += (sender, e) => append(e.Data); process.ErrorDataReceived += (sender, e) => append(e.Data);
                    if (!process.Start()) throw new IOException("MDLOps could not be started."); process.BeginOutputReadLine(); process.BeginErrorReadLine(); var watch = Stopwatch.StartNew();
                    while (!process.WaitForExit(100)) { if (cancel.IsCancellationRequested || watch.Elapsed.TotalSeconds >= profile.TimeoutSeconds) { result.Cancelled = cancel.IsCancellationRequested; try { process.Kill(); } catch (InvalidOperationException) { } process.WaitForExit(5000); append(result.Cancelled ? "Conversion cancelled; partial outputs were not accepted." : "Conversion timed out; partial outputs were not accepted."); return Finish(result, output, gate); } }
                    process.WaitForExit(); if (process.ExitCode != 0) { append("MDLOps exited with code " + process.ExitCode + "."); return Finish(result, output, gate); }
                }
                if (!File.Exists(result.ModelPath)) throw new InvalidDataException("MDLOps did not produce the expected model output; inspect its log.");
                if (new FileInfo(result.ModelPath).Length > 67108864) throw new InvalidDataException("Converted model exceeds 64 MiB.");
                byte[] generated = File.ReadAllBytes(result.ModelPath);
                if (binary) ModelSourceDocument.Load(generated, name + ".ascii", gameIndex, true);
                else { if (!File.Exists(result.MdxPath) || new FileInfo(result.MdxPath).Length > 67108864) throw new InvalidDataException("MDLOps did not produce a bounded MDX companion."); CheckPair(generated, File.ReadAllBytes(result.MdxPath)); }
                result.Success = true; append("Conversion output checks passed. Review and test the model before game deployment.");
            } catch (Exception error) { append("Conversion failed: " + error.Message); }
            return Finish(result, output, gate);
        }
        private static ModelConversionResult Finish(ModelConversionResult result, StringBuilder output, object gate)
        { lock (gate) result.Log = output.ToString(); File.WriteAllText(Path.Combine(result.DirectoryPath, "conversion.log"), result.Log, new UTF8Encoding(false)); return result; }
        private static void CheckPair(byte[] mdl, byte[] mdx)
        { if (mdl == null || mdx == null || mdl.Length < 208 || mdl.Length > 67108864 || mdx.Length > 67108864 || BitConverter.ToUInt32(mdl, 0) != 0 || BitConverter.ToUInt32(mdl, 4) > mdl.Length - 12 || BitConverter.ToUInt32(mdl, 4) < 196 || BitConverter.ToUInt32(mdl, 8) != mdx.Length) throw new InvalidDataException("Expected a complete bounded binary MDL and matching MDX."); }
    }
}
