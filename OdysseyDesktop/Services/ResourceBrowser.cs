// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Threading;
using Odyssey.Classes.Global.Application;
using Odyssey.Classes.Systems.Resources;

namespace OdysseyDesktop.Services
{
    public sealed class BrowserResource
    {
        public string Name { get; private set; }
        public string Source { get; private set; }
        public string Location { get; private set; }
        public string Size { get; private set; }
        [Browsable(false)] public clsResourceCatalog.Entry Entry { get; private set; }
        internal long ByteLength { get; private set; }
        internal BrowserResource(string source, string path) : this(source,new FileInfo(path)) { }
        internal BrowserResource(string source,FileInfo file)
        { Source = source; Location = file.FullName; Name = file.Name; ByteLength = file.Length; Size = ByteLength + " bytes"; }
        internal BrowserResource(string source, clsResourceCatalog.Entry entry)
        { Source = source; Entry = entry; Location = entry.ArchivePath; Name = entry.FileName; ByteLength = entry.Length; Size = entry.Length < 0 ? "Not read (KEY index)" : entry.Length + " bytes"; }
        public static BrowserResource FromFile(string path) { return new BrowserResource("External file", Path.GetFullPath(path)); }
        public static BrowserResource FromArchive(string source, clsResourceCatalog.Entry entry) { return new BrowserResource(source, entry); }
    }

    /// <summary>Read-only browser index. Each refresh has its own SDK catalog, so game changes cannot mix results.</summary>
    public sealed class ResourceBrowser
    {
        public List<BrowserResource> Resources { get; private set; } = new List<BrowserResource>();
        public List<string> Problems { get; private set; } = new List<string>();
        private readonly clsResourceCatalog catalog = new clsResourceCatalog();

        public static ResourceBrowser Load(OdysseyGameContext game, string workspace, CancellationToken cancel)
        { return Load(game,workspace,cancel,null); }

        public static ResourceBrowser Load(OdysseyGameContext game, string workspace, CancellationToken cancel, Odyssey.Classes.Global.Settings.SdkHostPreferences preferences)
        {
            cancel.ThrowIfCancellationRequested();
            var options = preferences ?? new Odyssey.Classes.Global.Settings.SdkHostPreferences(); options.Validate();
            var result = new ResourceBrowser();
            result.catalog.CachingEnabled = options.EnableResourceCache; result.catalog.MaximumCachedCatalogs = options.ResourceCacheCatalogs;
            if (game.IsAvailable)
            {
                result.TryRead(game.KeyPath, delegate { result.Resources.AddRange(result.catalog.ReadKey(game).Select(e => new BrowserResource("Game / KEY / " + Path.GetFileName(e.ArchivePath), e))); });
                if (File.Exists(game.DialogTlkPath)) result.TryRead(game.DialogTlkPath, delegate { result.Resources.Add(new BrowserResource("Game / Talk table", game.DialogTlkPath)); });
                if (options.IndexOverrideResources) result.AddDirectory(game.OverridePath, "Game / Override", false, cancel);
                if (options.IndexModuleResources) result.AddDirectory(game.ModulesPath, "Game / Modules", true, cancel);
                result.AddDirectory(game.TextureDirectory, "Game / Textures", true, cancel);
            }
            else result.Problems.Add("Configure " + game.GameName + " with a directory containing chitin.key to browse installed resources.");
            result.AddDirectory(Path.Combine(workspace, game.Version == 0 ? "K1" : "K2"), "SDK assets", true, cancel);
            cancel.ThrowIfCancellationRequested();
            if (!options.IncludeDuplicateResources) result.Resources = result.Resources.GroupBy(r => r.Name,StringComparer.OrdinalIgnoreCase).Select(g => g.First()).ToList();
            return result;
        }

        private void AddDirectory(string directory, string source, bool archives, CancellationToken cancel)
        {
            cancel.ThrowIfCancellationRequested();
            if (!Directory.Exists(directory)) return;
            TryRead(directory, delegate
            {
                foreach (string path in Directory.GetFiles(directory).OrderBy(p => p, StringComparer.OrdinalIgnoreCase))
                {
                    cancel.ThrowIfCancellationRequested();
                    TryRead(path, delegate
                    {
                        Resources.Add(new BrowserResource(source, path));
                        string extension = Path.GetExtension(path).ToLowerInvariant();
                        if (archives && (extension == ".mod" || extension == ".rim" || extension == ".erf" || extension == ".sav" || extension == ".hak"))
                            Resources.AddRange(catalog.ReadArchive(path).Select(e => new BrowserResource(source + "/" + Path.GetFileName(path), e)));
                    });
                }
                foreach (string child in Directory.GetDirectories(directory))
                {
                    // Do not follow junctions back into the game, another workspace or a directory cycle.
                    if ((File.GetAttributes(child) & FileAttributes.ReparsePoint) == 0)
                        AddDirectory(child, source + "/" + Path.GetFileName(child), archives, cancel);
                }
            });
        }

        private void TryRead(string path, Action action)
        {
            try { action(); }
            catch (IOException error) { Problems.Add(path + ": " + error.Message); }
            catch (InvalidDataException error) { Problems.Add(path + ": " + error.Message); }
            catch (UnauthorizedAccessException error) { Problems.Add(path + ": " + error.Message); }
            catch (ArgumentException error) { Problems.Add(path + ": " + error.Message); }
        }

        /// <summary>Exports the selected bytes, replacing a destination atomically only when explicitly requested.</summary>
        public static byte[] Read(BrowserResource resource, clsResourceManager manager)
        { if (resource == null) throw new ArgumentNullException("resource"); return resource.Entry == null ? File.ReadAllBytes(resource.Location) : manager.Read(resource.Entry); }

        /// <summary>Exports the selected bytes, replacing a destination atomically only when explicitly requested.</summary>
        public static void Export(BrowserResource resource, clsResourceManager manager, string destination, bool overwrite)
        {
            if (resource == null) throw new ArgumentNullException("resource");
            destination = Path.GetFullPath(destination);
            if (String.Equals(destination, Path.GetFullPath(resource.Location), StringComparison.OrdinalIgnoreCase))
                throw new IOException("Choose a different destination; export cannot replace its source file or archive.");
            if (!overwrite && File.Exists(destination)) throw new IOException("The destination already exists.");
            byte[] data = Read(resource, manager);
            string temporary = Path.Combine(Path.GetDirectoryName(destination), ".odyssey-export-" + Guid.NewGuid().ToString("N"));
            try
            {
                clsResourceExtractor.WriteByteArray(temporary, data, false);
                if (overwrite && File.Exists(destination)) File.Replace(temporary, destination, null);
                else File.Move(temporary, destination);
            }
            finally { if (File.Exists(temporary)) File.Delete(temporary); }
        }
    }
}
