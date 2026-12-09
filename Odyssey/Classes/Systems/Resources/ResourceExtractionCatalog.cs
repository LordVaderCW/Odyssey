// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using Odyssey.Classes.Global.Application;
using Odyssey.Classes.Global.Settings;
using Odyssey.Classes.Systems.Resources.Search;

namespace Odyssey.Classes.Systems.Resources
{
    /// <summary>Indexes explicit extraction sources without reading resource payloads.</summary>
    public static class ResourceExtractionCatalog
    {
        /// <summary>Captures metadata for one loose file, rejecting links. Game context is optional for external sources.</summary>
        public static DiscoveredResource CaptureFile(string path,OdysseyGameContext game = null)
        { path = Path.GetFullPath(path); ResourceDiscovery.CheckLinks(path); var info = new FileInfo(path); if (!info.Exists) throw new FileNotFoundException("Resource source is missing.",path); return Capture(info,null,game,"Loose file"); }
        private static DiscoveredResource Capture(FileInfo info,clsResourceCatalog.Entry entry,OdysseyGameContext game,string source)
        { return new DiscoveredResource { Name = entry == null ? info.Name : entry.FileName,Path = info.FullName,Entry = entry,Game = game,GameIndex = game == null ? -1 : game.Version,Source = source,Length = entry == null ? info.Length : entry.Length,SourceLength = info.Length,SourceWriteTicks = info.LastWriteTimeUtc.Ticks,SourceCreationTicks = info.CreationTimeUtc.Ticks }; }
        /// <summary>Indexes a directory, KEY, named BIF, or ERF-family/RIM archive. A BIF needs the owning game's KEY or a discoverable adjacent chitin.key because BIF does not contain ResRefs.</summary>
        public static ResourceDiscoveryReport Read(string path,OdysseyGameContext game,CancellationToken cancellation)
        {
            path = Path.GetFullPath(path); ResourceDiscovery.CheckLinks(path);
            if (Directory.Exists(path)) { var directory = ResourceDiscovery.Search(new ResourceDiscoveryQuery { ProjectDirectories = new[] { path },ProjectGameIndex = game == null ? -1 : game.Version,Sources = ResourceDiscoverySources.Project },cancellation); foreach (var resource in directory.found) { resource.Game = game; resource.Source = "Directory"; } return directory; }
            var report = new ResourceDiscoveryReport(); var catalog = new clsResourceCatalog(); string extension = Path.GetExtension(path).ToLowerInvariant();
            IEnumerable<clsResourceCatalog.Entry> entries;
            if (extension == ".key" || extension == ".bif") {
                string keyPath = extension == ".key" ? path : game == null ? FindKey(path) : game.KeyPath;
                if (String.IsNullOrEmpty(keyPath)) throw new InvalidOperationException("A BIF has numeric IDs but no resource names. Select its owning game installation or KEY index first.");
                var configuration = game == null || !Path.GetFullPath(keyPath).Equals(Path.GetFullPath(game.KeyPath),StringComparison.OrdinalIgnoreCase) ? GameInstallationService.Create(game == null ? 0 : game.Version,Path.GetDirectoryName(keyPath)) : game.Configuration ?? GameInstallationService.Create(game.Version,game.DirectoryPath);
                configuration.KeyFile = keyPath; var indexedGame = new OdysseyGameContext(configuration.GameVersion,configuration.DirectoryPath,configuration);
                if (game != null) game = indexedGame;
                entries = catalog.ReadKey(indexedGame); if (extension == ".bif") entries = entries.Where(e => Path.GetFullPath(e.ArchivePath).Equals(path,StringComparison.OrdinalIgnoreCase));
            } else entries = catalog.ReadArchive(path);
            var files = new Dictionary<string,FileInfo>(StringComparer.OrdinalIgnoreCase); var missing = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            try {
                foreach (var entry in entries) {
                    cancellation.ThrowIfCancellationRequested(); if (report.Examined >= 100000) { report.Truncated = true; report.problems.Add("Extraction index stopped at 100000 entries."); break; } report.Examined++;
                    if (missing.Contains(entry.ArchivePath)) continue;
                    FileInfo file; if (!files.TryGetValue(entry.ArchivePath,out file)) { ResourceDiscovery.CheckLinks(entry.ArchivePath); file = new FileInfo(entry.ArchivePath); if (!file.Exists) { missing.Add(entry.ArchivePath); if (report.problems.Count < 1000) report.problems.Add("Missing archive: " + entry.ArchivePath); continue; } files.Add(entry.ArchivePath,file); }
                    report.found.Add(Capture(file,entry,game,extension == ".key" || extension == ".bif" ? "KEY / BIF" : "Archive"));
                }
            } catch (OperationCanceledException) { report.Cancelled = true; }
            if (extension == ".bif" && report.found.Count == 0 && !report.Cancelled) report.problems.Add("The selected KEY contains no names for this BIF. Choose its owning installation.");
            return report;
        }
        private static string FindKey(string bif)
        { var parent = Directory.GetParent(bif); for (int depth = 0; parent != null && depth < 3; depth++,parent = parent.Parent) { string key = Path.Combine(parent.FullName,"chitin.key"); if (File.Exists(key)) return key; } return null; }
    }
    /// <summary>Resolves known extraction dependencies in the owner's container/directory, then its Override and KEY/BIF resources. Other modules are not searched as globals.</summary>
    public sealed class ResourceExtractionResolver
    {
        private readonly Dictionary<string,ResourceDiscoveryReport> catalogs = new Dictionary<string,ResourceDiscoveryReport>(StringComparer.OrdinalIgnoreCase);
        private readonly CancellationToken cancellation;
        /// <summary>Creates a resolver for one bounded extraction operation.</summary>
        public ResourceExtractionResolver(CancellationToken cancellation) { this.cancellation = cancellation; }
        private ResourceDiscoveryReport Read(string path,OdysseyGameContext game) { ResourceDiscoveryReport report; string key = (game == null ? -1 : game.Version) + "|" + path; if (!catalogs.TryGetValue(key,out report)) { report = ResourceExtractionCatalog.Read(path,game,cancellation); catalogs.Add(key,report); } return report; }
        /// <summary>Finds one matching physical resource with provenance, or null if unresolved.</summary>
        public DiscoveredResource Resolve(DiscoveredResource owner,string filename)
        {
            cancellation.ThrowIfCancellationRequested(); if (String.IsNullOrEmpty(filename) || Path.GetFileName(filename) != filename || filename.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0) throw new ArgumentException("Use a flat dependency filename.");
            if (owner.Entry != null) { var local = Read(owner.Path,owner.Game).Resources.Where(r => r.Name.Equals(filename,StringComparison.OrdinalIgnoreCase)).ToArray(); if (local.Length > 1) throw new InvalidDataException("Ambiguous dependency in source container: " + filename); if (local.Length == 1) return local[0]; }
            else { string sibling = Path.Combine(Path.GetDirectoryName(owner.Path),filename); if (File.Exists(sibling)) return ResourceExtractionCatalog.CaptureFile(sibling,owner.Game); }
            if (owner.Game == null || !owner.Game.IsAvailable) return null;
            string over = Path.Combine(owner.Game.OverridePath,filename); if (File.Exists(over)) return ResourceExtractionCatalog.CaptureFile(over,owner.Game);
            var global = Read(owner.Game.KeyPath,owner.Game).Resources.Where(r => r.Name.Equals(filename,StringComparison.OrdinalIgnoreCase)).ToArray();
            if (global.Length > 1) throw new InvalidDataException("Ambiguous dependency in KEY index: " + filename); return global.FirstOrDefault();
        }
    }
}
