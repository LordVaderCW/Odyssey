// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Xml;
using Odyssey.Classes.Global.Application;

namespace Odyssey.Classes.Systems.Resources.Search
{
    /// <summary>Independent source categories for resource-name discovery.</summary>
    [Flags] public enum ResourceDiscoverySources
    {
        /// <summary>No sources.</summary>
        None = 0,
        /// <summary>KEY index, BIF containers and indexed members.</summary>
        KeyBif = 1,
        /// <summary>ERF/HAK archives in the game root and modules directory.</summary>
        Erf = 2,
        /// <summary>RIM archives in the game root, modules and rims directories.</summary>
        Rim = 4,
        /// <summary>MOD archives in the game root and modules directory.</summary>
        Module = 8,
        /// <summary>Configured override directory, including contained archives.</summary>
        Override = 16,
        /// <summary>Configured texture directory, including contained archives.</summary>
        Textures = 32,
        /// <summary>Caller-supplied project roots, including contained archives.</summary>
        Project = 64,
        /// <summary>Loose files directly in the game root and its movies directory.</summary>
        Loose = 128,
        /// <summary>Configured save directory, including save archives.</summary>
        Saves = 256,
        /// <summary>Local Steam Workshop files in supplied Steam libraries.</summary>
        Workshop = 512,
        /// <summary>Configured music, voice and sounds directories.</summary>
        Audio = 1024,
        /// <summary>Configured lips directory, including contained archives.</summary>
        Lips = 2048,
        /// <summary>Every supported source category.</summary>
        All = 4095
    }
    /// <summary>Captured inputs for one metadata-only discovery operation.</summary>
    public sealed class ResourceDiscoveryQuery
    {
        /// <summary>Filename or ResRef pattern; empty means every name.</summary>
        public string Name { get; set; }
        /// <summary>Optional resource extension, without a dot.</summary>
        public string Extension { get; set; }
        /// <summary>Case-sensitive name matching.</summary>
        public bool MatchCase { get; set; }
        /// <summary>Match the complete filename or ResRef for literal/regex searches.</summary>
        public bool ExactName { get; set; }
        /// <summary>Whole-name glob matching with * and ?; mutually exclusive with RegularExpression.</summary>
        public bool Wildcards { get; set; }
        /// <summary>Use a regex with a 100 ms per-match timeout.</summary>
        public bool RegularExpression { get; set; }
        /// <summary>Keep same-named resources from different sources; physical duplicates are always removed.</summary>
        public bool IncludeDuplicates { get; set; }
        /// <summary>Search child directories within selected source roots.</summary>
        public bool Recursive { get; set; }
        /// <summary>Enabled source categories.</summary>
        public ResourceDiscoverySources Sources { get; set; }
        /// <summary>Captured game contexts. Discovery does not change installations.</summary>
        public OdysseyGameContext[] Games { get; set; }
        /// <summary>Project source directories.</summary>
        public string[] ProjectDirectories { get; set; }
        /// <summary>Project target game, or -1 if unknown.</summary>
        public int ProjectGameIndex { get; set; }
        /// <summary>Local Steam library roots; the owning game's library is also inferred from steamapps/common.</summary>
        public string[] SteamLibraries { get; set; }
        /// <summary>Maximum returned resources, between 1 and 10000.</summary>
        public int MaximumResults { get; set; }
        /// <summary>Initializes independent, bounded search defaults.</summary>
        public ResourceDiscoveryQuery() { Name = ""; IncludeDuplicates = Recursive = true; Sources = ResourceDiscoverySources.All; ProjectGameIndex = -1; MaximumResults = 10000; }
    }
    /// <summary>A physical resource or archive member discovered without loading its payload.</summary>
    public sealed class DiscoveredResource
    {
        internal long SourceLength,SourceWriteTicks,SourceCreationTicks;
        /// <summary>Filename including extension.</summary>
        public string Name { get; internal set; }
        /// <summary>Source category description.</summary>
        public string Source { get; internal set; }
        /// <summary>Absolute loose-file or archive path.</summary>
        public string Path { get; internal set; }
        /// <summary>SDK game index, or -1.</summary>
        public int GameIndex { get; internal set; }
        /// <summary>Owning installation snapshot, or null for project resources.</summary>
        public OdysseyGameContext Game { get; internal set; }
        /// <summary>Known byte length, or -1 for a KEY-indexed BIF member.</summary>
        public long Length { get; internal set; }
        /// <summary>Archive identity; null for a loose file or archive container itself.</summary>
        public clsResourceCatalog.Entry Entry { get; internal set; }
        /// <summary>Reads at most maximumBytes, checking size before allocation. The manager must use the owning game's configuration.</summary>
        public byte[] Read(clsResourceManager manager,int maximumBytes)
        {
            if (maximumBytes < 1) throw new ArgumentOutOfRangeException("maximumBytes");
            ResourceDiscovery.CheckLinks(Path); EnsureUnchanged();
            if (Entry != null) { if (manager == null) throw new ArgumentNullException("manager"); byte[] resource = manager.Read(Entry,maximumBytes); EnsureUnchanged(); return resource; }
            using (var stream = File.OpenRead(Path)) {
                if (stream.Length > maximumBytes) throw new InvalidDataException("Resource exceeds the requested byte limit: " + Name);
                using (var reader = new BinaryReader(stream)) { byte[] bytes = reader.ReadBytes((int)stream.Length); if (bytes.Length != stream.Length) throw new EndOfStreamException(); EnsureUnchanged(); return bytes; }
            }
        }
        /// <summary>Rejects a changed/missing source before using captured offsets or metadata. Rerun discovery after editing a source.</summary>
        public void EnsureUnchanged()
        { var file = new FileInfo(Path); if (!file.Exists || file.Length != SourceLength || file.LastWriteTimeUtc.Ticks != SourceWriteTicks || file.CreationTimeUtc.Ticks != SourceCreationTicks) throw new IOException("The resource source changed after the search. Search again: " + Path); }
    }
    /// <summary>Search results and explicit coverage limits. Same-name suppression is discovery order, not game load precedence.</summary>
    public sealed class ResourceDiscoveryReport
    {
        internal readonly List<DiscoveredResource> found = new List<DiscoveredResource>();
        internal readonly List<string> problems = new List<string>();
        /// <summary>Matched resources.</summary>
        public ReadOnlyCollection<DiscoveredResource> Resources { get { return found.AsReadOnly(); } }
        /// <summary>Unreadable/skipped source descriptions.</summary>
        public ReadOnlyCollection<string> Problems { get { return problems.AsReadOnly(); } }
        /// <summary>Unique physical candidates examined.</summary>
        public int Examined { get; internal set; }
        /// <summary>Same-name matches hidden by the duplicate option.</summary>
        public int DuplicatesSuppressed { get; internal set; }
        /// <summary>Search stopped at a resource/directory limit.</summary>
        public bool Truncated { get; internal set; }
        /// <summary>Search was cancelled; earlier results remain available.</summary>
        public bool Cancelled { get; internal set; }
    }
    /// <summary>Bounded, cancellable resource-name discovery across game and project sources. No payload is decoded during discovery.</summary>
    public static class ResourceDiscovery
    {
        /// <summary>Validates options and compiles the name expression without enumerating sources.</summary>
        public static void Validate(ResourceDiscoveryQuery query) { Pattern(query); }
        private static Regex Pattern(ResourceDiscoveryQuery q)
        {
            if (q == null) throw new ArgumentNullException("query");
            if (q.MaximumResults < 1 || q.MaximumResults > 10000) throw new ArgumentOutOfRangeException("MaximumResults");
            if ((q.Name ?? "").Length > 4096) throw new ArgumentException("Name pattern exceeds 4096 characters.");
            if (q.Wildcards && q.RegularExpression) throw new ArgumentException("Choose wildcards or regular expressions, not both.");
            if (q.ProjectGameIndex < -1 || q.ProjectGameIndex > 1) throw new ArgumentOutOfRangeException("ProjectGameIndex");
            if ((q.Sources & ~ResourceDiscoverySources.All) != 0 || q.Sources == ResourceDiscoverySources.None) throw new ArgumentException("Select at least one supported source.");
            string pattern = q.Name ?? "";
            if (pattern.Length == 0) pattern = ".*";
            else if (q.Wildcards) pattern = "\\A(?:" + Regex.Escape(pattern).Replace("\\*",".*").Replace("\\?",".") + ")\\z";
            else { if (!q.RegularExpression) pattern = Regex.Escape(pattern); if (q.ExactName) pattern = "\\A(?:" + pattern + ")\\z"; }
            return new Regex(pattern,RegexOptions.CultureInvariant | (q.MatchCase ? RegexOptions.None : RegexOptions.IgnoreCase),TimeSpan.FromMilliseconds(100));
        }
        /// <summary>Searches indexes and directory metadata. Cancellation returns partial results. Limits are 100000 candidates, 10000 directories and MaximumResults matches.</summary>
        public static ResourceDiscoveryReport Search(ResourceDiscoveryQuery query,CancellationToken cancellation,Action<int> progress = null)
        { return new Scan(query,Pattern(query),cancellation,progress).Run(); }
        internal static void CheckLinks(string path)
        { for (var item = new FileInfo(System.IO.Path.GetFullPath(path)); item != null; item = item.Directory == null ? null : new FileInfo(item.Directory.FullName)) if ((File.Exists(item.FullName) || Directory.Exists(item.FullName)) && (File.GetAttributes(item.FullName) & FileAttributes.ReparsePoint) != 0) throw new IOException("Linked source skipped: " + item.FullName); }
        private sealed class Scan
        {
            private readonly ResourceDiscoveryQuery q; private readonly Regex pattern; private readonly CancellationToken cancel; private readonly Action<int> progress;
            private readonly ResourceDiscoveryReport report = new ResourceDiscoveryReport(); private readonly clsResourceCatalog catalog = new clsResourceCatalog();
            private readonly HashSet<string> physical = new HashSet<string>(StringComparer.OrdinalIgnoreCase), names = new HashSet<string>(StringComparer.OrdinalIgnoreCase), roots = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            private readonly Dictionary<string,FileInfo> stamps = new Dictionary<string,FileInfo>(StringComparer.OrdinalIgnoreCase);
            private int directories; private bool stop; private OdysseyGameContext activeGame;
            internal Scan(ResourceDiscoveryQuery query,Regex regex,CancellationToken token,Action<int> callback) { q = query; pattern = regex; cancel = token; progress = callback; }
            private bool Has(ResourceDiscoverySources source) { return (q.Sources & source) != 0; }
            private void Problem(string message) { if (report.problems.Count < 1000) report.problems.Add(message); }
            private void Attempt(Action action,string path) { try { action(); } catch (Exception e) { if (!(e is IOException || e is InvalidDataException || e is UnauthorizedAccessException || e is ArgumentException || e is FormatException || e is OverflowException)) throw; Problem(path + ": " + e.Message); } }
            internal ResourceDiscoveryReport Run()
            {
                try {
                    if (Has(ResourceDiscoverySources.Project)) foreach (string root in q.ProjectDirectories ?? new string[0]) { if (!Directory.Exists(root)) Problem("Project directory does not exist: " + root); else DirectoryRoot(root,"Project",q.ProjectGameIndex,null,q.Recursive); }
                    foreach (var game in q.Games ?? new OdysseyGameContext[0]) { if (stop) break; if (game == null || String.IsNullOrEmpty(game.DirectoryPath) || !Directory.Exists(game.DirectoryPath)) { Problem("A selected game has no existing installation directory."); continue; } activeGame = game; Game(game); }
                } catch (OperationCanceledException) { report.Cancelled = true; }
                catch (RegexMatchTimeoutException) { report.Truncated = true; Problem("The name expression took too long. Simplify it and search again."); }
                return report;
            }
            private void Add(DiscoveredResource item)
            {
                cancel.ThrowIfCancellationRequested(); if (stop) return; item.Game = activeGame;
                string identity = item.GameIndex + "|" + item.Path + "|" + (item.Entry == null ? "file" : item.Entry.ResourceID + "|" + item.Name);
                if (!physical.Add(identity)) return;
                if (report.Examined >= 100000) { stop = report.Truncated = true; Problem("Stopped after 100000 resource candidates."); return; }
                report.Examined++; if (progress != null && report.Examined % 100 == 0) progress(report.Examined);
                if (!String.IsNullOrEmpty(q.Extension) && !System.IO.Path.GetExtension(item.Name).TrimStart('.').Equals(q.Extension.TrimStart('.'),StringComparison.OrdinalIgnoreCase)) return;
                if (!pattern.IsMatch(item.Name) && !pattern.IsMatch(System.IO.Path.GetFileNameWithoutExtension(item.Name))) return;
                if (!q.IncludeDuplicates && !names.Add(item.GameIndex + "|" + item.Name)) { report.DuplicatesSuppressed++; return; }
                if (report.found.Count >= q.MaximumResults) { stop = report.Truncated = true; Problem("Result limit reached; narrow the name or source selection."); return; }
                FileInfo stamp; if (!stamps.TryGetValue(item.Path,out stamp)) { stamp = new FileInfo(item.Path); stamp.Refresh(); stamps.Add(item.Path,stamp); }
                item.SourceLength = stamp.Exists ? stamp.Length : -1; item.SourceWriteTicks = stamp.LastWriteTimeUtc.Ticks; item.SourceCreationTicks = stamp.CreationTimeUtc.Ticks;
                report.found.Add(item);
            }
            private void FileItem(FileInfo file,string source,int game) { Add(new DiscoveredResource { Name = file.Name,Path = file.FullName,Source = source,GameIndex = game,Length = file.Length }); }
            private void Entry(clsResourceCatalog.Entry entry,string source,int game) { Add(new DiscoveredResource { Name = entry.FileName,Path = System.IO.Path.GetFullPath(entry.ArchivePath),Source = source,GameIndex = game,Length = entry.Length,Entry = entry }); }
            private static bool Archive(string path) { return new[] { ".mod",".rim",".erf",".hak",".sav" }.Contains(System.IO.Path.GetExtension(path).ToLowerInvariant()); }
            private void DirectoryRoot(string root,string source,int game,Func<FileInfo,bool> filter,bool recursive)
            {
                if (stop || String.IsNullOrEmpty(root) || !Directory.Exists(root)) return;
                var pending = new Stack<string>(); pending.Push(System.IO.Path.GetFullPath(root));
                while (pending.Count > 0 && !stop) {
                    cancel.ThrowIfCancellationRequested(); string current = pending.Pop();
                    if (!roots.Add(game + "|" + source + "|" + current)) continue;
                    if (++directories > 10000) { stop = report.Truncated = true; Problem("Stopped after 10000 directories."); return; }
                    Attempt(() => {
                        CheckLinks(current);
                        foreach (var file in new DirectoryInfo(current).EnumerateFiles().OrderBy(f => f.Name,StringComparer.OrdinalIgnoreCase)) {
                            cancel.ThrowIfCancellationRequested(); if (stop) break;
                            Attempt(() => { CheckLinks(file.FullName); if (filter != null && !filter(file)) return; FileItem(file,source,game); if (Archive(file.FullName)) foreach (var entry in catalog.ReadArchive(file.FullName)) { if (stop) break; Entry(entry,source,game); } },file.FullName);
                        }
                        if (recursive) foreach (string child in Directory.GetDirectories(current).OrderByDescending(p => p,StringComparer.OrdinalIgnoreCase)) pending.Push(child);
                    },current);
                }
            }
            private void Game(OdysseyGameContext game)
            {
                int g = game.Version; cancel.ThrowIfCancellationRequested();
                if (Has(ResourceDiscoverySources.Override)) DirectoryRoot(game.OverridePath,"Override",g,null,q.Recursive);
                if (Has(ResourceDiscoverySources.KeyBif)) Attempt(() => {
                    CheckLinks(game.KeyPath); FileItem(new FileInfo(game.KeyPath),"KEY / BIF",g); var paths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    foreach (var entry in catalog.ReadKey(game)) { if (stop) break; cancel.ThrowIfCancellationRequested(); if (paths.Add(entry.ArchivePath)) { CheckLinks(entry.ArchivePath); if (File.Exists(entry.ArchivePath)) FileItem(new FileInfo(entry.ArchivePath),"KEY / BIF",g); } Entry(entry,"KEY / BIF",g); }
                },game.KeyPath);
                Func<FileInfo,bool> archives = f => { string ext = f.Extension.ToLowerInvariant(); return ((ext == ".erf" || ext == ".hak") && Has(ResourceDiscoverySources.Erf)) || (ext == ".rim" && Has(ResourceDiscoverySources.Rim)) || (ext == ".mod" && Has(ResourceDiscoverySources.Module)); };
                if (Has(ResourceDiscoverySources.Erf | ResourceDiscoverySources.Rim | ResourceDiscoverySources.Module)) {
                    DirectoryRoot(game.DirectoryPath,"Game archives",g,archives,false); DirectoryRoot(game.ModulesPath,"Game archives",g,archives,q.Recursive); DirectoryRoot(System.IO.Path.Combine(game.DirectoryPath,"rims"),"Game archives",g,archives,q.Recursive);
                }
                if (Has(ResourceDiscoverySources.Textures)) DirectoryRoot(game.TextureDirectory,"Texture packs",g,null,q.Recursive);
                if (Has(ResourceDiscoverySources.Loose)) {
                    DirectoryRoot(game.DirectoryPath,"Loose files",g,f => !Archive(f.FullName) && f.Extension.ToLowerInvariant() != ".key" && f.Extension.ToLowerInvariant() != ".bif",false);
                    DirectoryRoot(game.MoviesDirectory,"Loose files",g,null,q.Recursive);
                }
                if (Has(ResourceDiscoverySources.Saves)) DirectoryRoot(game.SaveGamesDirectory,"Save games",g,null,q.Recursive);
                if (Has(ResourceDiscoverySources.Audio)) foreach (string root in new[] { game.MusicDirectory,game.VoiceDirectory,game.SoundsDirectory }) DirectoryRoot(root,"Audio",g,null,q.Recursive);
                if (Has(ResourceDiscoverySources.Lips)) DirectoryRoot(game.LipsDirectory,"Lip sync",g,null,q.Recursive);
                if (Has(ResourceDiscoverySources.Workshop)) {
                    var libraries = new HashSet<string>(q.SteamLibraries ?? new string[0],StringComparer.OrdinalIgnoreCase);
                    var common = Directory.GetParent(game.DirectoryPath); if (common != null && common.Name.Equals("common",StringComparison.OrdinalIgnoreCase) && common.Parent != null && common.Parent.Name.Equals("steamapps",StringComparison.OrdinalIgnoreCase) && common.Parent.Parent != null) libraries.Add(common.Parent.Parent.FullName);
                    bool exists = false;
                    foreach (string library in libraries.OrderBy(p => p,StringComparer.OrdinalIgnoreCase)) { string root = System.IO.Path.Combine(library,"steamapps","workshop","content",g == 0 ? "32370" : "208580"); if (Directory.Exists(root)) { exists = true; DirectoryRoot(root,"Steam Workshop",g,null,q.Recursive); } }
                    if (!exists) Problem(game.GameName + ": no local Workshop content directory found in the supplied or owning Steam libraries.");
                }
            }
        }
        /// <summary>Exports all results and coverage to XML, CSV or TXT; does not read resource bytes.</summary>
        public static string Export(ResourceDiscoveryReport report,string format)
        {
            if (report == null) throw new ArgumentNullException("report"); format = (format ?? "").TrimStart('.').ToLowerInvariant();
            string coverage = String.Format(CultureInfo.InvariantCulture,"Examined: {0}; matches: {1}; suppressed same-name copies: {2}; cancelled: {3}; limited: {4}. Duplicate suppression follows discovery order, not game load precedence.",report.Examined,report.Resources.Count,report.DuplicatesSuppressed,report.Cancelled,report.Truncated);
            var output = new StringBuilder();
            if (format == "xml") {
                using (var writer = XmlWriter.Create(output,new XmlWriterSettings { Indent = true,CheckCharacters = true,OmitXmlDeclaration = true })) {
                    writer.WriteStartElement("ResourceDiscovery"); writer.WriteElementString("Coverage",coverage);
                    foreach (var item in report.Resources) { writer.WriteStartElement("Resource"); writer.WriteAttributeString("name",item.Name); writer.WriteAttributeString("game",item.GameIndex.ToString(CultureInfo.InvariantCulture)); writer.WriteAttributeString("source",item.Source); writer.WriteAttributeString("path",item.Path); writer.WriteAttributeString("bytes",item.Length.ToString(CultureInfo.InvariantCulture)); writer.WriteAttributeString("archiveMember",(item.Entry != null).ToString()); writer.WriteEndElement(); }
                    foreach (string message in report.Problems) writer.WriteElementString("Problem",message); writer.WriteEndElement();
                }
            } else if (format == "csv") {
                output.AppendLine("Name,Game,Source,Path,Bytes,ArchiveMember"); foreach (var item in report.Resources) output.AppendLine(String.Join(",",new[] { item.Name,item.GameIndex.ToString(CultureInfo.InvariantCulture),item.Source,item.Path,item.Length.ToString(CultureInfo.InvariantCulture),(item.Entry != null).ToString() }.Select(Csv)));
                output.AppendLine("Coverage," + Csv(coverage)); foreach (string message in report.Problems) output.AppendLine("Problem," + Csv(message));
            } else if (format == "txt") { output.AppendLine(coverage); foreach (var item in report.Resources) output.AppendLine(item.Name + "\t" + item.Source + "\t" + item.Path + "\t" + item.Length + " bytes\tgame " + item.GameIndex); foreach (string message in report.Problems) output.AppendLine("Not searched: " + message); }
            else throw new ArgumentException("Choose XML, CSV or TXT for the search report.");
            return output.ToString();
        }
        private static string Csv(string text) { return "\"" + (text ?? "").Replace("\"","\"\"") + "\""; }
    }
}
