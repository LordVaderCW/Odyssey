// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;

namespace Odyssey.Classes.Systems.Editor.Textures
{
    /// <summary>Converts input snapshots into a new output directory. It never replaces existing output or changes inputs.</summary>
    public static class TextureBatchConverter
    {
        /// <summary>Applies one SDK edit recipe per input. Individual failures are reported, cancellation stops before the next publication. Returns completed paths/errors.</summary>
        public static IList<string> Convert(IEnumerable<string> inputs, string outputDirectory, string format, int game, Action<TextureData> edit, CancellationToken cancel)
        {
            var paths = inputs.Select(Path.GetFullPath).ToArray(); if (paths.Length == 0 || paths.Length > 1000) throw new ArgumentException("Choose 1–1000 input textures.");
            var names = paths.Select(path => Path.GetFileNameWithoutExtension(path) + "." + format.ToLowerInvariant()).ToArray(); if (names.Distinct(StringComparer.OrdinalIgnoreCase).Count() != names.Length) throw new ArgumentException("Input names collide in the output directory.");
            string root = Path.GetFullPath(outputDirectory); if (Directory.Exists(root) || File.Exists(root)) throw new IOException("Choose a new directory for this batch."); cancel.ThrowIfCancellationRequested(); Directory.CreateDirectory(root); var results = new List<string>();
            for (int i = 0; i < paths.Length; i++) { if (cancel.IsCancellationRequested) { results.Add("Cancelled; completed outputs are retained."); break; } try { var document = TextureDocument.LoadFile(paths[i], game, false); document.Apply(edit); byte[] preflight = document.Serialize(format); cancel.ThrowIfCancellationRequested(); string output = Path.Combine(root, names[i]); document.Save(output, format, false, false, false); results.Add("Saved " + output + " (" + preflight.Length + " bytes)"); } catch (OperationCanceledException) { results.Add("Cancelled; completed outputs are retained."); break; } catch (Exception error) { results.Add("Failed " + paths[i] + ": " + error.Message); } }
            return results.AsReadOnly();
        }
    }
}
