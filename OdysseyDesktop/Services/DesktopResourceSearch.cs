// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using Odyssey.Classes.Global.Application;
using Odyssey.Classes.Global.Settings;
using Odyssey.Classes.Systems.Dialogue;
using Odyssey.Classes.Systems.ModuleSystem;
using Odyssey.Classes.Systems.Resources;
using Odyssey.Classes.Systems.Resources.Search;

namespace OdysseyDesktop.Services
{
    public sealed class DesktopSearchResult
    {
        public ResourceContentSearchReport Report { get; internal set; }
        public IDictionary<ResourceSearchInput,DesktopSearchResource> Sources { get; internal set; }
        public IList<string> Problems { get; internal set; }
    }

    // Captured on the UI thread; Run touches only snapshots, SDK objects and filesystem data.
    public sealed class DesktopResourceSearch
    {
        public int Scope { get; set; }
        public int GameIndex { get; set; }
        public int ProjectGameIndex { get; set; } = -1;
        public bool Recursive { get; set; }
        public bool IncludeGameArchives { get; set; }
        public bool IncludeOverride { get; set; }
        public string[] Extensions { get; set; }
        public Options Settings { get; set; }
        public string Workspace { get; set; }
        public string[] ProjectDirectories { get; set; }
        public BrowserResource SelectedResource { get; set; }
        public IList<DesktopSearchResource> OpenDocuments { get; set; }
        public Func<ResourceOpenRequest,bool> OpenResource { get; set; }
        private readonly List<string> problems = new List<string>();
        private readonly Dictionary<ResourceSearchInput,DesktopSearchResource> sources = new Dictionary<ResourceSearchInput,DesktopSearchResource>();
        private readonly HashSet<string> identities = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<int,clsDialogTlk> tables = new Dictionary<int,clsDialogTlk>();
        private OdysseyContext context;
        private clsResourceManager manager;
        private clsResourceCatalog catalog;
        private CancellationToken cancellation;
        public DesktopSearchResult Run(ResourceSearchQuery query,CancellationToken cancel,Action<int> progress)
        {
            cancellation = cancel; context = new OdysseyContext(Settings,new ModWorkspace(Workspace)); manager = new clsResourceManager(context); catalog = new clsResourceCatalog();
            try { var report = ResourceContentSearch.Scan(Inputs(),query,cancel,progress); return new DesktopSearchResult { Report = report,Sources = sources,Problems = problems.AsReadOnly() }; }
            finally { foreach (var table in tables.Values) table?.Dispose(); }
        }
        private void Problem(string text) { if (problems.Count < 1000) problems.Add(text); }
        private string Resolve(int game,int reference)
        {
            if (game < 0 || reference < 0) return null; clsDialogTlk table;
            if (!tables.TryGetValue(game,out table)) {
                tables[game] = null; string path = context.GetGame(game).DialogTlkPath;
                try { if (File.Exists(path)) { if (new FileInfo(path).Length > 64L*1024*1024) throw new InvalidDataException("Talk table exceeds the 64 MiB lookup limit."); table = new clsDialogTlk(path); tables[game] = table; } }
                catch (Exception error) { if (!Recoverable(error)) throw; Problem(path + ": " + error.Message); }
            }
            return table == null || reference >= table.StringCount ? null : table.GetString(reference);
        }
        private IEnumerable<ResourceSearchInput> Inputs()
        {
            foreach (var source in Enumerate()) {
                cancellation.ThrowIfCancellationRequested(); var input = source.Input;
                if (Extensions != null && Extensions.Length > 0 && !Extensions.Contains((input.ContentExtension ?? Path.GetExtension(input.Name)).TrimStart('.'),StringComparer.OrdinalIgnoreCase)) continue;
                if (source.BrowserResource != null) { var browser = source.BrowserResource; string identity = input.GameIndex + "|" + Path.GetFullPath(browser.Location) + "|" + input.Name + "|" + (browser.Entry == null ? "file" : browser.Entry.ResourceID.ToString()); if (!identities.Add(identity)) continue; }
                if (input.ResolveStringReference == null) { int game = input.GameIndex; input.ResolveStringReference = reference => Resolve(game,reference); }
                sources.Add(input,source); yield return input;
            }
        }
        private IEnumerable<DesktopSearchResource> Enumerate()
        {
            if (Scope <= 2) { foreach (var source in OpenDocuments ?? new DesktopSearchResource[0]) yield return source; yield break; }
            if (Scope == 3 || Scope == 4 || Scope == 7) {
                if (Scope != 7 && (ProjectDirectories == null || ProjectDirectories.Length == 0)) throw new InvalidOperationException("Open a project before searching its resources.");
                foreach (string directory in ProjectDirectories ?? new string[0]) foreach (var source in DirectorySources(directory,"Project",ProjectGameIndex,true)) yield return source;
            }
            if (Scope == 4 || Scope == 5) {
                if (GameIndex < 0) throw new InvalidOperationException("Select a game before searching its installation.");
                foreach (var source in GameSources(context.GetGame(GameIndex))) yield return source;
            }
            if (Scope == 6) {
                if (SelectedResource == null) throw new InvalidOperationException("Select a resource in the main browser first. This scope searches its container or directory.");
                if (SelectedResource.Entry != null && Path.GetExtension(SelectedResource.Location).Equals(".bif",StringComparison.OrdinalIgnoreCase)) {
                    if (GameIndex < 0) throw new InvalidOperationException("Select the game that owns this BIF.");
                    foreach (var entry in catalog.ReadKey(context.GetGame(GameIndex)).Where(e => String.Equals(e.ArchivePath,SelectedResource.Location,StringComparison.OrdinalIgnoreCase))) yield return FromBrowser(BrowserResource.FromArchive("Selected BIF",entry),GameIndex);
                } else if (SelectedResource.Entry != null || IsArchive(SelectedResource.Location)) { foreach (var source in ArchiveSources(SelectedResource.Location,"Selected archive",GameIndex)) yield return source; }
                else foreach (var source in DirectorySources(Path.GetDirectoryName(SelectedResource.Location),"Selected directory",GameIndex,true)) yield return source;
            }
            if (Scope == 7) {
                foreach (var source in OpenDocuments ?? new DesktopSearchResource[0]) yield return source;
                foreach (int game in new[] { 0,1 }) {
                    if (context.GetGame(game).IsAvailable) foreach (var source in GameSources(context.GetGame(game))) yield return source;
                    foreach (var source in DirectorySources(Path.Combine(Workspace,game == 0 ? "K1" : "K2"),"SDK assets",game,true)) yield return source;
                }
            }
        }
        private IEnumerable<DesktopSearchResource> GameSources(OdysseyGameContext game)
        {
            if (!game.IsAvailable) throw new InvalidOperationException("Configure " + game.GameName + " before searching its installation.");
            if (IncludeGameArchives) foreach (var entry in ReadCatalog(() => catalog.ReadKey(game),game.KeyPath)) yield return FromBrowser(BrowserResource.FromArchive("Game / KEY",entry),game.Version);
            if (File.Exists(game.DialogTlkPath)) yield return FromBrowser(BrowserResource.FromFile(game.DialogTlkPath),game.Version);
            if (IncludeOverride) foreach (var source in DirectorySources(game.OverridePath,"Game / Override",game.Version,IncludeGameArchives)) yield return source;
            foreach (var source in DirectorySources(game.ModulesPath,"Game / Modules",game.Version,IncludeGameArchives)) yield return source;
            foreach (var source in DirectorySources(game.TextureDirectory,"Game / Textures",game.Version,IncludeGameArchives)) yield return source;
            foreach (var source in DirectorySources(game.LipsDirectory,"Game / Lips",game.Version,IncludeGameArchives)) yield return source;
            foreach (var source in DirectorySources(game.MusicDirectory,"Game / Music",game.Version,false)) yield return source;
            foreach (var source in DirectorySources(game.VoiceDirectory,"Game / Voice",game.Version,false)) yield return source;
            foreach (var source in DirectorySources(game.SoundsDirectory,"Game / Sounds",game.Version,false)) yield return source;
            foreach (var source in DirectorySources(game.MoviesDirectory,"Game / Movies",game.Version,false)) yield return source;
        }
        private static bool IsArchive(string path) => new[] { ".rim", ".mod", ".erf", ".sav", ".hak" }.Contains(Path.GetExtension(path).ToLowerInvariant());
        private static bool Recoverable(Exception error) => error is IOException || error is InvalidDataException || error is UnauthorizedAccessException || error is ArgumentException || error is FormatException || error is OverflowException;
        private IEnumerable<clsResourceCatalog.Entry> ReadCatalog(Func<clsResourceCatalog.Entry[]> read,string path)
        { try { return read(); } catch (Exception error) { if (!Recoverable(error)) throw; Problem(path + ": " + error.Message); return new clsResourceCatalog.Entry[0]; } }
        private IEnumerable<DesktopSearchResource> ArchiveSources(string path,string label,int game)
        { foreach (var entry in ReadCatalog(() => catalog.ReadArchive(path),path)) { cancellation.ThrowIfCancellationRequested(); yield return FromBrowser(BrowserResource.FromArchive(label,entry),game); } }
        private IEnumerable<DesktopSearchResource> DirectorySources(string root,string label,int game,bool archives)
        {
            if (String.IsNullOrEmpty(root) || !Directory.Exists(root)) yield break; var pending = new Stack<string>(); pending.Push(root); int directories = 0;
            while (pending.Count > 0) {
                cancellation.ThrowIfCancellationRequested(); if (++directories > 10000) { Problem(root + ": stopped after 10000 directories."); yield break; } string directory = pending.Pop(); FileInfo[] files; string[] children;
                try { files = new DirectoryInfo(directory).GetFiles(); children = Recursive ? Directory.GetDirectories(directory) : new string[0]; }
                catch (Exception error) { if (!Recoverable(error)) throw; Problem(directory + ": " + error.Message); continue; }
                foreach (FileInfo file in files.OrderBy(p => p.Name,StringComparer.OrdinalIgnoreCase)) {
                    string path = file.FullName;
                    cancellation.ThrowIfCancellationRequested(); DesktopSearchResource source = null;
                    try { if ((file.Attributes & FileAttributes.ReparsePoint) != 0) { Problem(path + ": linked file skipped."); continue; } source = FromBrowser(new BrowserResource(label,file),game); }
                    catch (Exception error) { if (!Recoverable(error)) throw; Problem(path + ": " + error.Message); }
                    if (source != null) { source.Input.Source = label + " / " + path; yield return source; if (archives && IsArchive(path)) foreach (var entry in ArchiveSources(path,label,game)) yield return entry; }
                }
                foreach (string child in children.Reverse()) { try { if ((File.GetAttributes(child) & FileAttributes.ReparsePoint) == 0) pending.Push(child); else Problem(child + ": linked directory skipped."); } catch (Exception error) { if (!Recoverable(error)) throw; Problem(child + ": " + error.Message); } }
            }
        }
        private DesktopSearchResource FromBrowser(BrowserResource resource,int game)
        {
            var input = new ResourceSearchInput { Name = resource.Name,Source = resource.Location,GameIndex = game,Length = resource.ByteLength,ReadBytes = () => {
                if (resource.Entry != null) return manager.Read(resource.Entry,64*1024*1024);
                using (var stream = File.OpenRead(resource.Location)) { if (stream.Length > 64L*1024*1024) throw new InvalidDataException("Resource exceeds 64 MiB."); using (var reader = new BinaryReader(stream)) { byte[] bytes = reader.ReadBytes((int)stream.Length); if (bytes.Length != stream.Length) throw new EndOfStreamException(); return bytes; } }
            } };
            return new DesktopSearchResource { Input = input,BrowserResource = resource,Open = readOnly => { if (OpenResource == null) throw new InvalidOperationException("Open this Find window from the desktop main window to open resources."); if (!OpenResource(new ResourceOpenRequest(resource,game,readOnly))) throw new InvalidOperationException("Opening the search result was cancelled."); } };
        }
    }
}
