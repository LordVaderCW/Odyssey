// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Xml;
using System.Xml.Serialization;
using Odyssey.Classes.Systems.Resources;
namespace Odyssey.Classes.Systems.Documentation
{
    /// <summary>An immutable local documentation snapshot. Markdown is displayed as text and never executed.</summary>
    public sealed class DocumentationTopic
    {
        /// <summary>Root-relative topic identifier with forward slashes.</summary>
        public string Id { get; internal set; }
        /// <summary>First Markdown heading, or filename when none exists.</summary>
        public string Title { get; internal set; }
        /// <summary>Relative parent directory.</summary>
        public string Category { get; internal set; }
        /// <summary>Captured UTF-8 document text.</summary>
        public string Text { get; internal set; }
        /// <summary>Physical source path.</summary>
        public string Path { get; internal set; }
        /// <summary>SHA-256 of the captured source bytes.</summary>
        public string Sha256 { get; internal set; }
    }
    /// <summary>A literal-text search result.</summary>
    public sealed class DocumentationMatch
    {
        /// <summary>Matching captured topic.</summary>
        public DocumentationTopic Topic { get; internal set; }
        /// <summary>First matching character offset, or -1 for title-only matches.</summary>
        public int Offset { get; internal set; }
        /// <summary>Number of matches, capped at 1000 per topic.</summary>
        public int Matches { get; internal set; }
    }
    /// <summary>Bounded local guide discovery and search; never launches links, executes scripts or fetches network content.</summary>
    public sealed class DocumentationCatalog
    {
        private readonly List<DocumentationTopic> topics = new List<DocumentationTopic>();
        private readonly List<string> problems = new List<string>();
        /// <summary>Canonical documentation root.</summary>
        public string Root { get; private set; }
        /// <summary>Snapshot creation time.</summary>
        public DateTime CapturedUtc { get; private set; }
        /// <summary>Successfully read topics ordered by relative path.</summary>
        public ReadOnlyCollection<DocumentationTopic> Topics { get { return topics.AsReadOnly(); } }
        /// <summary>Unreadable/skipped sources and coverage limits.</summary>
        public ReadOnlyCollection<string> Problems { get { return problems.AsReadOnly(); } }
        /// <summary>Reads at most 2000 UTF-8 .md/.txt/.dox files, 4 MiB each and 64 MiB total, without following links.</summary>
        public static DocumentationCatalog Load(string root,CancellationToken cancellation)
        {
            var result = new DocumentationCatalog { Root = System.IO.Path.GetFullPath(root),CapturedUtc = DateTime.UtcNow }; ResourceImportService.NoLinks(result.Root); if (!Directory.Exists(result.Root)) throw new DirectoryNotFoundException("Documentation directory not found: "+result.Root);
            var pending = new Queue<string>(); pending.Enqueue(result.Root); long bytesRead = 0; int visited = 0,directories = 0;
            while (pending.Count > 0) {
                cancellation.ThrowIfCancellationRequested(); string directory = pending.Dequeue(); if (++directories > 1000) { result.problems.Add("Stopped after 1000 directories; coverage is incomplete."); break; }
                try {
                    ResourceImportService.NoLinks(directory);
                    foreach (string child in Directory.EnumerateDirectories(directory).Take(1001).OrderBy(p => p,StringComparer.OrdinalIgnoreCase)) { cancellation.ThrowIfCancellationRequested(); if (pending.Count >= 1000) { result.problems.Add("Directory queue limit reached; coverage is incomplete."); break; } if ((File.GetAttributes(child)&FileAttributes.ReparsePoint) == 0 && child.Substring(result.Root.Length).Count(c => c == System.IO.Path.DirectorySeparatorChar) <= 32) pending.Enqueue(child); else result.problems.Add("Skipped linked or excessively nested directory: "+child); }
                    foreach (string file in Directory.EnumerateFiles(directory).Take(10001).OrderBy(p => p,StringComparer.OrdinalIgnoreCase)) {
                        cancellation.ThrowIfCancellationRequested(); if (++visited > 10000 || result.topics.Count >= 2000 || bytesRead >= 64L*1024*1024) { result.problems.Add("Documentation scan limit reached; coverage is incomplete."); pending.Clear(); break; }
                        if (!new[] { ".md",".txt",".dox" }.Contains(System.IO.Path.GetExtension(file).ToLowerInvariant())) continue;
                        try { ResourceImportService.NoLinks(file); var info = new FileInfo(file); if (info.Length > 4*1024*1024 || info.Length > 64L*1024*1024-bytesRead) { result.problems.Add("Skipped oversized topic: "+file); continue; }
                            byte[] bytes = ResourceImportService.Read(file,4*1024*1024); bytesRead += bytes.Length; string text = new UTF8Encoding(false,true).GetString(bytes).TrimStart('\uFEFF'); string id = file.Substring(result.Root.TrimEnd('\\','/').Length+1).Replace('\\','/');
                            string title = null; using (var lines = new StringReader(text)) { string line; while ((line = lines.ReadLine()) != null) if (line.TrimStart().StartsWith("# ",StringComparison.Ordinal)) { title = line.Trim().Substring(2); break; } } title = title ?? System.IO.Path.GetFileNameWithoutExtension(file); int marker = title.IndexOf(" {#",StringComparison.Ordinal); if (marker >= 0) title = title.Substring(0,marker);
                            string hash; using (var sha = System.Security.Cryptography.SHA256.Create()) hash = BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-",""); result.topics.Add(new DocumentationTopic { Id = id,Title = title,Category = System.IO.Path.GetDirectoryName(id).Replace('\\','/'),Text = text,Path = file,Sha256 = hash });
                        } catch (Exception e) { if (!(e is IOException || e is UnauthorizedAccessException || e is DecoderFallbackException)) throw; result.problems.Add(file+": "+e.Message); }
                    }
                } catch (Exception e) { if (!(e is IOException || e is UnauthorizedAccessException)) throw; result.problems.Add(directory+": "+e.Message); }
            }
            result.topics.Sort((a,b) => StringComparer.OrdinalIgnoreCase.Compare(a.Id,b.Id)); return result;
        }
        /// <summary>Finds a captured relative topic without accessing the filesystem.</summary>
        public DocumentationTopic Find(string id) { return topics.FirstOrDefault(t => String.Equals(t.Id,id,StringComparison.OrdinalIgnoreCase)); }
        /// <summary>Resolves a relative Markdown reference within this catalogue; rooted paths, external URLs and escapes are rejected.</summary>
        public DocumentationTopic Resolve(DocumentationTopic current,string reference)
        {
            if (current == null || !topics.Contains(current)) throw new ArgumentException("Choose a topic from this catalogue."); if (String.IsNullOrWhiteSpace(reference)) return null;
            reference = Uri.UnescapeDataString(reference.Split('#','?')[0]); if (reference.Length == 0) return current; if (System.IO.Path.IsPathRooted(reference) || reference.Contains(":")) throw new ArgumentException("Only relative local topic links can be resolved here.");
            string full = System.IO.Path.GetFullPath(System.IO.Path.Combine(System.IO.Path.GetDirectoryName(current.Path),reference)); string prefix = Root.TrimEnd('\\','/')+System.IO.Path.DirectorySeparatorChar; if (!full.StartsWith(prefix,StringComparison.OrdinalIgnoreCase)) throw new ArgumentException("Topic reference escapes this documentation root."); return Find(full.Substring(prefix.Length).Replace('\\','/'));
        }
        /// <summary>Searches literal text with optional case and whole-word matching; returns at most 200 topics. Search never treats input as a regex.</summary>
        public ReadOnlyCollection<DocumentationMatch> Search(string query,bool matchCase,bool wholeWords,bool titlesOnly,CancellationToken cancellation)
        {
            if (String.IsNullOrWhiteSpace(query) || query.Length > 256) throw new ArgumentException("Enter 1 to 256 characters to search."); var results = new List<DocumentationMatch>(); var comparison = matchCase ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase;
            foreach (var topic in topics) { cancellation.ThrowIfCancellationRequested(); string text = titlesOnly ? topic.Title : topic.Text; int first = -1,count = 0,position = 0;
                while (position <= text.Length-query.Length) { cancellation.ThrowIfCancellationRequested(); int match = text.IndexOf(query,position,comparison); if (match < 0) break; position = match+Math.Max(1,query.Length); if (wholeWords && ((match > 0 && Word(text[match-1])) || (position < text.Length && Word(text[position])))) continue; if (first < 0) first = match; if (++count == 1000) break; }
                if (count > 0) results.Add(new DocumentationMatch { Topic = topic,Offset = titlesOnly ? -1 : first,Matches = count }); if (results.Count == 200) break;
            } return results.AsReadOnly();
        }
        private static bool Word(char c) { return Char.IsLetterOrDigit(c) || c == '_'; }
    }
    /// <summary>A named local documentation bookmark.</summary>
    public sealed class DocumentationBookmark
    {
        /// <summary>Canonical documentation root identifying the collection.</summary>
        public string Root { get; set; }
        /// <summary>Root-relative topic ID.</summary>
        public string TopicId { get; set; }
        /// <summary>User-editable bookmark name.</summary>
        public string Name { get; set; }
    }
    /// <summary>Bounded XML bookmarks with stale-write protection.</summary>
    public static class DocumentationBookmarks
    {
        /// <summary>Loads up to 200 bookmarks; missing files return an empty list. DTDs and external entities are forbidden.</summary>
        public static List<DocumentationBookmark> Load(string path)
        { if (!File.Exists(path)) return new List<DocumentationBookmark>(); using (var stream = new MemoryStream(ResourceImportService.Read(path,1048576),false)) using (var reader = XmlReader.Create(stream,new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit,XmlResolver = null,MaxCharactersInDocument = 1048576 })) { var entries = (List<DocumentationBookmark>)new XmlSerializer(typeof(List<DocumentationBookmark>)).Deserialize(reader); Validate(entries); return entries; } }
        /// <summary>Saves a validated bookmark list only if the file still matches captured original bytes; replacements receive backups.</summary>
        public static void Save(string path,IEnumerable<DocumentationBookmark> entries,byte[] original,Action<string> guard)
        { var list = entries.Take(201).ToList(); Validate(list); string full = System.IO.Path.GetFullPath(path); ResourceImportService.NoLinks(full); if (!ResourceImportService.Matches(full,original)) throw new IOException("Bookmarks changed in another window. Reload before editing."); var transaction = new ResourceImportPlan { guard = guard,backup = true }; using (var bytes = new MemoryStream()) { new XmlSerializer(typeof(List<DocumentationBookmark>)).Serialize(bytes,list); if (bytes.Length > 1048576) throw new InvalidDataException("Bookmarks exceed 1 MiB."); transaction.writes.Add(new ResourceImportPlan.Write { Path = full,Bytes = bytes.ToArray(),Original = original == null ? null : (byte[])original.Clone() }); } transaction.Apply(CancellationToken.None); }
        private static void Validate(List<DocumentationBookmark> list) { if (list == null || list.Count > 200) throw new InvalidDataException("Use at most 200 documentation bookmarks."); foreach (var entry in list) if (entry == null || String.IsNullOrWhiteSpace(entry.Root) || !System.IO.Path.IsPathRooted(entry.Root) || String.IsNullOrWhiteSpace(entry.TopicId) || entry.TopicId.Length > 1024 || String.IsNullOrWhiteSpace(entry.Name) || entry.Name.Length > 256) throw new InvalidDataException("Bookmark root, topic and name are invalid."); }
    }
}
