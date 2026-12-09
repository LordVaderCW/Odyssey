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

namespace Odyssey.Classes.Systems.Diagnostics
{
    /// <summary>Resolves local container/sibling resources, then queued, optional project and explicit game globals. Ambiguous names are never silently chosen.</summary>
    public sealed class ResourceValidationResolver
    {
        private readonly DiscoveredResource[] queued;
        private readonly string project;
        private readonly OdysseyGameContext game;
        private readonly CancellationToken token;
        private readonly Dictionary<string,DiscoveredResource[]> indexes = new Dictionary<string,DiscoveredResource[]>(StringComparer.OrdinalIgnoreCase);
        /// <summary>Captures dependency lookup scope. Null project/game disable those fallbacks.</summary>
        public ResourceValidationResolver(IEnumerable<DiscoveredResource> resources,string projectDirectory,OdysseyGameContext game,CancellationToken cancellation)
        { if (resources == null) throw new ArgumentNullException("resources"); queued = resources.Take(10001).ToArray(); if (queued.Length > 10000) throw new InvalidDataException("Dependency queue exceeds 10000 resources."); project = String.IsNullOrWhiteSpace(projectDirectory) ? null : Path.GetFullPath(projectDirectory); this.game = game; token = cancellation; }
        private DiscoveredResource[] Index(string path,OdysseyGameContext context)
        { DiscoveredResource[] resources; string key = (context == null ? -1 : context.Version)+"|"+path; if (!indexes.TryGetValue(key,out resources)) { if (indexes.Count >= 64) throw new InvalidDataException("Dependency container limit reached; validate a smaller selection."); var index = ResourceExtractionCatalog.Read(path,context,token); token.ThrowIfCancellationRequested(); if (index.Truncated || index.Problems.Count > 0) throw new InvalidDataException("Dependency index is incomplete: " + String.Join("; ",index.Problems.ToArray())); resources = index.Resources.ToArray(); indexes.Add(key,resources); } return resources; }
        private static DiscoveredResource Find(IEnumerable<DiscoveredResource> resources,string name)
        { var matches = resources.Where(r => r.Name.Equals(name,StringComparison.OrdinalIgnoreCase)).GroupBy(r => r.Path+"|"+r.Name+"|"+(r.Entry == null ? "file" : r.Entry.ResourceID.ToString()),StringComparer.OrdinalIgnoreCase).Select(g => g.First()).Take(2).ToArray(); if (matches.Length > 1) throw new InvalidDataException("More than one dependency matches " + name + ". Narrow the selected source scope."); return matches.FirstOrDefault(); }
        /// <summary>Returns matching provenance or null. Never searches unrelated modules as global resources.</summary>
        public DiscoveredResource Resolve(DiscoveredResource owner,string name)
        {
            token.ThrowIfCancellationRequested(); if (owner == null) throw new ArgumentNullException("owner"); if (String.IsNullOrWhiteSpace(name) || Path.GetFileName(name) != name || name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0) throw new ArgumentException("Use a flat resource filename.");
            DiscoveredResource found;
            if (owner.Entry != null) { found = Find(Index(owner.Path,owner.Game),name); if (found != null) return found; }
            else { string sibling = Path.Combine(Path.GetDirectoryName(owner.Path),name); if (File.Exists(sibling)) return ResourceExtractionCatalog.CaptureFile(sibling,owner.Game); }
            found = Find(queued,name); if (found != null) return found;
            if (project != null) { found = Find(Index(project,null),name); if (found != null) return found; }
            if (game == null || !game.IsAvailable) return null;
            string over = Path.Combine(game.OverridePath,name); if (File.Exists(over)) return ResourceExtractionCatalog.CaptureFile(over,game);
            return Find(Index(game.KeyPath,game),name);
        }
    }
}
