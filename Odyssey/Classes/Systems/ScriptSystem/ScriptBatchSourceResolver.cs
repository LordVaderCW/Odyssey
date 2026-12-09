// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using Odyssey.Classes.Global.Application;
using Odyssey.Classes.Systems.Resources;
using Odyssey.Classes.Systems.Resources.Search;

namespace Odyssey.Classes.Systems.ScriptSystem
{
    /// <summary>Captures bounded NSS sources from local/include folders, a project, then the selected game's Override and KEY/BIF.</summary>
    public sealed class ScriptBatchSourceResolver
    {
        private readonly string[] includeDirectories;
        private readonly string projectDirectory;
        private readonly OdysseyGameContext game;
        private readonly clsResourceManager manager;
        private readonly CancellationToken cancellation;
        private readonly Dictionary<string,ScriptSource> files = new Dictionary<string,ScriptSource>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string,ScriptSource> gameSources = new Dictionary<string,ScriptSource>(StringComparer.OrdinalIgnoreCase);
        private readonly List<DiscoveredResource> gameReads = new List<DiscoveredResource>();
        private Dictionary<string,string[]> project;
        private Dictionary<string,DiscoveredResource[]> indexed;
        private readonly Dictionary<string,byte[]> originals = new Dictionary<string,byte[]>(StringComparer.OrdinalIgnoreCase);
        private long capturedBytes;
        /// <summary>Creates an operation-local resolver. Null project/game disables that fallback. Include-folder order determines precedence.</summary>
        public ScriptBatchSourceResolver(IEnumerable<string> includeDirectories,string projectDirectory,OdysseyGameContext game,clsResourceManager manager,CancellationToken cancellation)
        { this.includeDirectories = (includeDirectories ?? new string[0]).Select(Path.GetFullPath).Distinct(StringComparer.OrdinalIgnoreCase).ToArray(); this.projectDirectory = String.IsNullOrWhiteSpace(projectDirectory) ? null : Path.GetFullPath(projectDirectory); this.game = game; this.manager = manager; this.cancellation = cancellation; foreach (string path in this.includeDirectories) { ResourceImportService.NoLinks(path); if (!Directory.Exists(path)) throw new DirectoryNotFoundException("Include folder does not exist: " + path); } }
        /// <summary>Captures a loose NSS source, at most 16 MiB per file and 128 MiB across this resolver.</summary>
        public ScriptSource ReadFile(string path)
        {
            cancellation.ThrowIfCancellationRequested(); path = Path.GetFullPath(path); ScriptSource source; if (files.TryGetValue(path,out source)) return source;
            if (!Path.GetExtension(path).Equals(".nss",StringComparison.OrdinalIgnoreCase)) throw new ArgumentException("Compile NSS source files.");
            byte[] bytes = ResourceImportService.Read(path,16*1024*1024); AddSize(bytes.Length); source = new ScriptSource(Path.GetFileName(path),bytes,path); files.Add(path,source); originals.Add(path,bytes); return source;
        }
        private void AddSize(int bytes) { if (files.Count+gameSources.Count >= 10000) throw new InvalidDataException("Captured script sources exceed 10000 files."); capturedBytes += bytes; if (capturedBytes > 128L*1024*1024) throw new InvalidDataException("Captured script sources exceed 128 MiB; use a smaller batch."); }
        /// <summary>Resolves a flat NSS name using the owning root script's folder, explicit include order, project and game. Ambiguous project/game names fail.</summary>
        public ScriptSource Resolve(string ownerPath,string name)
        {
            cancellation.ThrowIfCancellationRequested(); name = ScriptSource.NormalizeName(name);
            foreach (string folder in new[] { Path.GetDirectoryName(Path.GetFullPath(ownerPath)) }.Concat(includeDirectories).Distinct(StringComparer.OrdinalIgnoreCase)) { string path = Path.Combine(folder,name); if (File.Exists(path)) return ReadFile(path); }
            if (projectDirectory != null) {
                if (project == null) project = ResourceImportService.ListDirectory(projectDirectory,true,cancellation).Where(f => Path.GetExtension(f.Path).Equals(".nss",StringComparison.OrdinalIgnoreCase)).GroupBy(f => Path.GetFileName(f.Path),StringComparer.OrdinalIgnoreCase).ToDictionary(g => g.Key,g => g.Select(f => f.Path).ToArray(),StringComparer.OrdinalIgnoreCase);
                string[] matches; if (project.TryGetValue(name,out matches)) { if (matches.Length != 1) throw new InvalidDataException("More than one project source is named " + name + ". Use an explicit include folder to choose one."); return ReadFile(matches[0]); }
            }
            if (game == null || !game.IsAvailable) return null; if (manager == null) throw new InvalidOperationException("A resource manager is required for game includes.");
            ScriptSource cached; if (gameSources.TryGetValue(name,out cached)) return cached;
            string over = Path.Combine(game.OverridePath,name); if (File.Exists(over)) return ReadFile(over);
            if (indexed == null) { var report = ResourceExtractionCatalog.Read(game.KeyPath,game,cancellation); cancellation.ThrowIfCancellationRequested(); if (report.Truncated) throw new InvalidDataException("Game source index is incomplete; select a narrower include source."); indexed = report.Resources.Where(r => Path.GetExtension(r.Name).Equals(".nss",StringComparison.OrdinalIgnoreCase)).GroupBy(r => r.Name,StringComparer.OrdinalIgnoreCase).ToDictionary(g => g.Key,g => g.ToArray(),StringComparer.OrdinalIgnoreCase); }
            DiscoveredResource[] resources; if (!indexed.TryGetValue(name,out resources)) return null; if (resources.Length != 1) throw new InvalidDataException("Ambiguous game source " + name + "."); var resource = resources[0]; byte[] data = resource.Read(manager,16*1024*1024); AddSize(data.Length); var result = new ScriptSource(name,data,resource.Path + " :: " + name); gameReads.Add(resource); gameSources.Add(name,result); return result;
        }
        /// <summary>Rejects physical source or game-container changes since capture. Build buffers themselves are immutable snapshots.</summary>
        public void CheckUnchanged()
        { foreach (var source in originals) if (!ResourceImportService.Matches(source.Key,source.Value)) throw new IOException("Script source changed after capture: " + source.Key); foreach (var resource in gameReads) resource.EnsureUnchanged(); }
        internal void BindChecks(ResourceImportPlan plan) { plan.sourceChecks.Add(CheckUnchanged); }
    }
}
