// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Odyssey.Classes.Systems.Editor.Archives;

namespace Odyssey.Classes.Systems.Editor.Modules
{
    /// <summary>Read-only companion archives for one explicitly selected module, followed by a caller-supplied game fallback.</summary>
    /// <remarks>The editing document resolves its own buffer first. This resolver snapshots sibling base RIM, _s.rim and _dlg.erf resources; it never searches unrelated modules or writes source files.</remarks>
    public sealed class ModuleResourceResolver
    {
        private readonly List<ArchiveDocument> companions = new List<ArchiveDocument>();
        private readonly Func<string, ArchiveResource> gameFallback;
        /// <summary>Loads available companion archive snapshots from the selected module's directory.</summary>
        public ModuleResourceResolver(string selectedArchive, Func<string, ArchiveResource> fallback)
        {
            gameFallback = fallback; if (String.IsNullOrEmpty(selectedArchive) || !File.Exists(selectedArchive)) return;
            string selected = Path.GetFullPath(selectedArchive), extension = Path.GetExtension(selected).ToLowerInvariant();
            if (extension != ".mod" && extension != ".rim" && extension != ".erf") return;
            string stem = Path.GetFileNameWithoutExtension(selected); if (extension == ".rim" && stem.EndsWith("_s", StringComparison.OrdinalIgnoreCase)) stem = stem.Substring(0, stem.Length - 2); else if (extension == ".erf" && stem.EndsWith("_dlg", StringComparison.OrdinalIgnoreCase)) stem = stem.Substring(0, stem.Length - 4);
            foreach (string suffix in new[] { ".rim", "_s.rim", "_dlg.erf" }) { string path = Path.Combine(Path.GetDirectoryName(selected), stem + suffix); if (!path.Equals(selected, StringComparison.OrdinalIgnoreCase) && File.Exists(path)) companions.Add(ArchiveDocument.LoadFile(path, true)); }
        }
        /// <summary>Returns an independent immutable resource from a companion, then the matching game's fallback, or null.</summary>
        public ArchiveResource Resolve(string name)
        { foreach (var archive in companions) { var resource = archive.Find(name); if (resource != null) return resource; } return gameFallback == null ? null : gameFallback(name); }
    }
}
