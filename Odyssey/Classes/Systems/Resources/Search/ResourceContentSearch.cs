// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using Odyssey.Classes.Systems.Editor.Dialogue;
using Odyssey.Classes.Systems.Editor.GFF;
using Odyssey.Classes.Systems.Editor.Text;
using Odyssey.Classes.Systems.Editor.TwoDA;
using Odyssey.Classes.Systems.FileFormats;

namespace Odyssey.Classes.Systems.Resources.Search
{
    /// <summary>Typed searchable content. A match may belong to several categories.</summary>
    [Flags]
    public enum ResourceSearchField
    {
        /// <summary>No fields.</summary>
        None = 0,
        /// <summary>Resource filename.</summary>
        Name = 1,
        /// <summary>Source and resource metadata.</summary>
        Metadata = 2,
        /// <summary>GFF field labels.</summary>
        FieldName = 4,
        /// <summary>GFF scalar values and inline translations.</summary>
        FieldValue = 8,
        /// <summary>Confirmed GFF CResRef fields and TLK sound references.</summary>
        ResourceReference = 16,
        /// <summary>GFF localized StringRef IDs and TLK entry IDs.</summary>
        StringReference = 32,
        /// <summary>Inline localized strings and TLK-resolved text when a resolver is supplied.</summary>
        LocalizedText = 64,
        /// <summary>Localized Text fields in DLG resources.</summary>
        DialogueText = 128,
        /// <summary>NSS source text; compiled scripts are not decompiled.</summary>
        ScriptText = 256,
        /// <summary>2DA column names.</summary>
        ColumnName = 512,
        /// <summary>2DA row labels.</summary>
        RowLabel = 1024,
        /// <summary>2DA cell values.</summary>
        CellValue = 2048,
        /// <summary>Supported plain text resource lines.</summary>
        Text = 4096,
        /// <summary>All decoded content categories, excluding filenames and source metadata.</summary>
        Content = FieldName | FieldValue | ResourceReference | StringReference | LocalizedText | DialogueText | ScriptText | ColumnName | RowLabel | CellValue | Text
    }

    /// <summary>Caller-owned source descriptor. ReadBytes is invoked only when decoded content is requested.</summary>
    public sealed class ResourceSearchInput
    {
        /// <summary>Filename, including extension.</summary>
        public string Name { get; set; }
        /// <summary>Optional decoded extension (such as .2da) for open buffers whose displayed filename uses another interchange format.</summary>
        public string ContentExtension { get; set; }
        /// <summary>Readable source path or open-document identity.</summary>
        public string Source { get; set; }
        /// <summary>SDK game index: -1 unspecified, 0 K1, 1 K2.</summary>
        public int GameIndex { get; set; }
        /// <summary>Known byte length, or -1 when not indexed.</summary>
        public long Length { get; set; }
        /// <summary>Bounded reader for one resource. The caller must also check size before allocating file/archive data.</summary>
        public Func<byte[]> ReadBytes { get; set; }
        /// <summary>Optional plain text selection; bypasses resource decoding and is searched as text.</summary>
        public string SelectedText { get; set; }
        /// <summary>Optional game-specific TLK resolver. Return null when a reference cannot be resolved.</summary>
        public Func<int,string> ResolveStringReference { get; set; }
        /// <summary>Defaults to an unspecified game and unknown length.</summary>
        public ResourceSearchInput() { GameIndex = -1; Length = -1; }
    }

    /// <summary>Immutable-in-use search settings. Scan snapshots these values before enumeration.</summary>
    public sealed class ResourceSearchQuery
    {
        /// <summary>Literal text or .NET regular expression.</summary>
        public string Text { get; set; }
        /// <summary>Case-sensitive matching when true.</summary>
        public bool MatchCase { get; set; }
        /// <summary>Requires Unicode word boundaries around a match; underscores are word characters.</summary>
        public bool WholeWord { get; set; }
        /// <summary>Interpret Text as a regular expression, with a 100 ms per-match timeout.</summary>
        public bool RegularExpression { get; set; }
        /// <summary>Categories to search.</summary>
        public ResourceSearchField Fields { get; set; }
        /// <summary>Maximum returned matches, 1 to 10000.</summary>
        public int MaximumResults { get; set; }
        /// <summary>Defaults to filenames and decoded content, with a 10000-match bound.</summary>
        public ResourceSearchQuery() { Fields = ResourceSearchField.Name | ResourceSearchField.Content; MaximumResults = 10000; }
    }

    /// <summary>One occurrence in a decoded value. Source resources are never changed.</summary>
    public sealed class ResourceContentMatch
    {
        /// <summary>Original source descriptor, for caller-defined opening/navigation.</summary>
        public ResourceSearchInput Input { get; internal set; }
        /// <summary>Typed category of the matched value.</summary>
        public ResourceSearchField Field { get; internal set; }
        /// <summary>GFF address, table cell, TLK entry, source line or metadata label.</summary>
        public string Location { get; internal set; }
        /// <summary>Character offset within the decoded value.</summary>
        public int Offset { get; internal set; }
        /// <summary>Original match length, including zero-length regex matches.</summary>
        public int Length { get; internal set; }
        /// <summary>At most 2048 characters surrounding the match; large values are explicitly clipped.</summary>
        public string Preview { get; internal set; }
        /// <summary>Match offset within Preview, accounting for any leading clipping marker.</summary>
        public int PreviewOffset { get; internal set; }
    }

    /// <summary>Search results with explicit partial/cancelled coverage.</summary>
    public sealed class ResourceContentSearchReport
    {
        /// <summary>Matched occurrences in supplied resource order.</summary>
        public IList<ResourceContentMatch> Matches { get; internal set; }
        /// <summary>Errors and unsupported content coverage, capped at 1000 messages.</summary>
        public IList<string> Problems { get; internal set; }
        /// <summary>Number of supplied resources visited.</summary>
        public int ResourcesScanned { get; internal set; }
        /// <summary>Resources whose requested content could not be decoded.</summary>
        public int ContentSkipped { get; internal set; }
        /// <summary>Search stopped at a resource, byte or result bound.</summary>
        public bool Truncated { get; internal set; }
        /// <summary>Caller cancelled; matches collected before cancellation remain available.</summary>
        public bool Cancelled { get; internal set; }
    }

    /// <summary>Bounded, cancellable search of actual GFF, 2DA, TLK and source text. Binary model/texture/audio/NCS content is not guessed.</summary>
    public static class ResourceContentSearch
    {
        private sealed class Value { public ResourceSearchField Field; public string Location,Text; }
        private static readonly HashSet<string> gffExtensions = new HashSet<string>(new[] { ".gff", ".utc", ".uti", ".utp", ".utd", ".utm", ".uts", ".utt", ".utw", ".ute", ".are", ".git", ".ifo", ".dlg", ".jrl", ".fac", ".gui", ".bic" },StringComparer.OrdinalIgnoreCase);
        private static readonly HashSet<string> textExtensions = new HashSet<string>(new[] { ".nss", ".txt", ".txi", ".lyt", ".vis", ".ascii", ".md", ".xml", ".json", ".ini", ".odproj" },StringComparer.OrdinalIgnoreCase);
        /// <summary>Whether the named format has a decoded-content search adapter. Does not read or validate its bytes.</summary>
        public static bool CanSearchContent(string name)
        { string extension = Path.GetExtension(name ?? ""); return gffExtensions.Contains(extension) || textExtensions.Contains(extension) || extension.Equals(".2da",StringComparison.OrdinalIgnoreCase) || extension.Equals(".csv",StringComparison.OrdinalIgnoreCase) || extension.Equals(".tsv",StringComparison.OrdinalIgnoreCase) || extension.Equals(".tlk",StringComparison.OrdinalIgnoreCase); }
        private static Regex Pattern(ResourceSearchQuery query)
        { if (query == null) throw new ArgumentNullException("query"); if (String.IsNullOrEmpty(query.Text) || query.Text.Length > 4096) throw new ArgumentException("Enter 1 to 4096 search characters."); if (query.MaximumResults < 1 || query.MaximumResults > 10000) throw new ArgumentOutOfRangeException("MaximumResults"); if (query.Fields == ResourceSearchField.None || (query.Fields & ~(ResourceSearchField.Name | ResourceSearchField.Metadata | ResourceSearchField.Content)) != 0) throw new ArgumentException("Select valid searchable fields."); string pattern = query.RegularExpression ? query.Text : Regex.Escape(query.Text); if (query.WholeWord) pattern = @"(?<!\w)(?:" + pattern + @")(?!\w)"; return new Regex(pattern,RegexOptions.CultureInvariant | (query.MatchCase ? RegexOptions.None : RegexOptions.IgnoreCase),TimeSpan.FromMilliseconds(100)); }
        /// <summary>Checks query syntax and bounds without reading any resource.</summary>
        public static void ValidateQuery(ResourceSearchQuery query) { Pattern(query); }
        /// <summary>Scans at most 100000 resources and 256 MiB decoded input, with 64 MiB per resource, 8 MiB source text and a 10000-match maximum.</summary>
        public static ResourceContentSearchReport Scan(IEnumerable<ResourceSearchInput> resources,ResourceSearchQuery query,CancellationToken cancellation,Action<int> progress = null)
        {
            if (resources == null) throw new ArgumentNullException("resources"); Regex pattern = Pattern(query); ResourceSearchField fields = query.Fields; int limit = query.MaximumResults; var matches = new List<ResourceContentMatch>(); var problems = new List<string>(); var report = new ResourceContentSearchReport { Matches = matches.AsReadOnly(),Problems = problems.AsReadOnly() }; long total = 0;
            Action<string> problem = text => { if (problems.Count < 1000) problems.Add(text); };
            try { foreach (var input in resources) {
                cancellation.ThrowIfCancellationRequested(); if (report.ResourcesScanned == 100000) { report.Truncated = true; problem("Stopped after 100000 resources."); break; } report.ResourcesScanned++;
                try {
                    if (input == null || String.IsNullOrEmpty(input.Name) || input.GameIndex < -1 || input.GameIndex > 1) throw new ArgumentException("Resource descriptor needs a name and a valid game index.");
                    if (AddMatches(Metadata(input),input,fields,pattern,limit,matches,cancellation)) { report.Truncated = true; problem("Stopped at the " + limit + " match limit."); return report; }
                    IEnumerable<Value> values = Enumerable.Empty<Value>(); if ((fields & ResourceSearchField.Content) != 0) {
                        if (input.SelectedText != null) { if (input.SelectedText.Length > 8*1024*1024) throw new InvalidDataException("Selected text exceeds 8 MiB characters."); total += input.SelectedText.Length*2L; values = values.Concat(Lines(input.SelectedText,ResourceSearchField.Text,"Selection line ")); }
                        else if (!CanSearchContent(input.ContentExtension == null ? input.Name : Path.ChangeExtension(input.Name,input.ContentExtension))) values = values.Concat(Content(input,new byte[0],fields,problem));
                        else { if (input.Length > 64L*1024*1024) throw new InvalidDataException("Resource exceeds the 64 MiB content limit."); if (input.ReadBytes == null) throw new InvalidOperationException("No resource reader was supplied."); byte[] bytes = input.ReadBytes(); if (bytes == null) throw new InvalidDataException("Resource reader returned no data."); if (bytes.Length > 64L*1024*1024) throw new InvalidDataException("Resource exceeds the 64 MiB content limit."); total += bytes.Length; values = values.Concat(Content(input,bytes,fields,problem)); }
                        if (total > 256L*1024*1024) { report.Truncated = true; problem("Stopped at the 256 MiB content budget."); break; }
                    }
                    if (AddMatches(values,input,fields,pattern,limit,matches,cancellation)) { report.Truncated = true; problem("Stopped at the " + limit + " match limit."); return report; }
                } catch (RegexMatchTimeoutException) { report.ContentSkipped++; problem((input == null ? "Resource" : input.Name) + ": regular expression timed out; simplify the pattern."); }
                catch (Exception error) { if (!(error is ArgumentException) && !(error is IOException) && !(error is InvalidDataException) && !(error is InvalidOperationException) && !(error is NotSupportedException) && !(error is FormatException) && !(error is OverflowException) && !(error is IndexOutOfRangeException)) throw; report.ContentSkipped++; problem((input == null ? "Resource" : input.Name) + ": " + error.Message); }
                if (progress != null) progress(report.ResourcesScanned);
            } } catch (OperationCanceledException) { report.Cancelled = true; }
            return report;
        }
        /// <summary>Exports matches and coverage as XML, CSV or text. Optional visible matches must come from this report; additional host coverage messages are included.</summary>
        public static string Export(ResourceContentSearchReport report,string format,IEnumerable<ResourceContentMatch> visibleMatches = null,IEnumerable<string> additionalProblems = null)
        {
            if (report == null) throw new ArgumentNullException("report");
            var matches = (visibleMatches ?? report.Matches).Take(10001).ToArray();
            if (matches.Length > 10000 || matches.Any(m => !report.Matches.Contains(m))) throw new ArgumentException("Export only matches from this report, within its 10000-match limit.");
            string summary = "Resources: " + report.ResourcesScanned + "; content skipped: " + report.ContentSkipped + "; cancelled: " + report.Cancelled + "; truncated: " + report.Truncated + "; exported matches: " + matches.Length;
            var problems = report.Problems.Concat(additionalProblems ?? Enumerable.Empty<string>()).Take(2000).ToArray();
            var output = new System.Text.StringBuilder(); format = (format ?? "").ToLowerInvariant();
            if (format == "xml") {
                using (var writer = System.Xml.XmlWriter.Create(output,new System.Xml.XmlWriterSettings { Indent = true,OmitXmlDeclaration = true })) {
                    writer.WriteStartElement("OdysseySearch"); writer.WriteAttributeString("version","1"); writer.WriteElementString("Coverage",summary);
                    foreach (var match in matches) { writer.WriteStartElement("Match"); writer.WriteElementString("Resource",XmlText(match.Input.Name)); writer.WriteElementString("Source",XmlText(match.Input.Source)); writer.WriteElementString("Location",XmlText(match.Location)); writer.WriteElementString("Offset",match.Offset.ToString(CultureInfo.InvariantCulture)); writer.WriteElementString("Length",match.Length.ToString(CultureInfo.InvariantCulture)); writer.WriteElementString("Preview",XmlText(match.Preview)); writer.WriteEndElement(); }
                    foreach (string problem in problems) writer.WriteElementString("Problem",XmlText(problem)); writer.WriteEndElement();
                } return output.ToString();
            }
            if (format == "csv") {
                string quoteMark = ((char)34).ToString(); Func<string,string> quote = value => quoteMark + (value ?? "").Replace(quoteMark,quoteMark+quoteMark) + quoteMark;
                Action<string[]> row = values => output.AppendLine(String.Join(",",values.Select(quote)));
                row(new[] { "Kind","Resource","Type","Location","Offset","Length","Preview / message","Source" });
                foreach (var match in matches) row(new[] { "Match",match.Input.Name,Path.GetExtension(match.Input.Name),match.Location,match.Offset.ToString(CultureInfo.InvariantCulture),match.Length.ToString(CultureInfo.InvariantCulture),match.Preview,match.Input.Source });
                row(new[] { "Coverage","","","","","",summary,"" }); foreach (string problem in problems) row(new[] { "Problem","","","","","",problem,"" }); return output.ToString();
            }
            if (format != "txt") throw new ArgumentException("Choose .xml, .csv or .txt for a search report.");
            output.AppendLine(summary); foreach (var match in matches) { output.AppendLine(match.Input.Name + " | " + match.Location + " | character " + match.Offset + " | " + match.Input.Source); output.AppendLine(match.Preview); }
            foreach (string problem in problems) output.AppendLine("Coverage: " + problem); return output.ToString();
        }
        private static string XmlText(string text)
        { return Regex.Replace(text ?? "",@"[\x00-\x08\x0B\x0C\x0E-\x1F]",match => ((char)92).ToString() + "u" + ((int)match.Value[0]).ToString("X4",CultureInfo.InvariantCulture)); }
        private static bool AddMatches(IEnumerable<Value> values,ResourceSearchInput input,ResourceSearchField fields,Regex pattern,int limit,List<ResourceContentMatch> matches,CancellationToken cancellation)
        {
            foreach (var value in values) { cancellation.ThrowIfCancellationRequested(); if ((fields & value.Field) == 0) continue; string text = value.Text ?? "";
                for (Match match = pattern.Match(text); match.Success; match = match.NextMatch()) { cancellation.ThrowIfCancellationRequested(); if (matches.Count == limit) return true; int start = Math.Max(0,match.Index-120),length = Math.Min(2048,text.Length-start); string prefix = start > 0 ? "…" : ""; matches.Add(new ResourceContentMatch { Input = input,Field = value.Field,Location = value.Location,Offset = match.Index,Length = match.Length,Preview = prefix + text.Substring(start,length) + (start+length < text.Length ? "…" : ""),PreviewOffset = match.Index-start+prefix.Length }); }
            }
            return false;
        }
        private static IEnumerable<Value> Metadata(ResourceSearchInput input)
        { yield return new Value { Field = ResourceSearchField.Name | ResourceSearchField.Metadata,Location = "Resource name",Text = input.Name }; yield return new Value { Field = ResourceSearchField.Metadata,Location = "Source",Text = input.Source }; yield return new Value { Field = ResourceSearchField.Metadata,Location = "Game index",Text = input.GameIndex.ToString(CultureInfo.InvariantCulture) }; if (input.Length >= 0) yield return new Value { Field = ResourceSearchField.Metadata,Location = "Byte length",Text = input.Length.ToString(CultureInfo.InvariantCulture) }; }
        private static IEnumerable<Value> Lines(string text,ResourceSearchField field,string prefix)
        { using (var reader = new StringReader(text)) { string line; int number = 0; while ((line = reader.ReadLine()) != null) yield return new Value { Field = field,Location = prefix + (++number).ToString(CultureInfo.InvariantCulture),Text = line }; } }
        private static IEnumerable<Value> Content(ResourceSearchInput input,byte[] bytes,ResourceSearchField requested,Action<string> problem)
        {
            string extension = (input.ContentExtension ?? Path.GetExtension(input.Name)).ToLowerInvariant();
            if (gffExtensions.Contains(extension)) {
                using (var document = GffDocument.Load(bytes,input.Name,input.GameIndex,true)) { var model = document.Model; bool missingTlkReported = false; for (int s = 0; s < model.StructureCount; s++) { var fields = model.GetStructureAt(s).fields; for (int f = 0; f < fields.Length; f++) { var field = fields[f]; string location = "Structure " + s + "/Field " + f + "/" + field.label; yield return new Value { Field = ResourceSearchField.FieldName,Location = location,Text = field.label };
                    if (field.Type == GFFField.GFF_CExoLocString) { var value = (GFFExoLocString)field.value; ResourceSearchField category = ResourceSearchField.LocalizedText | ResourceSearchField.FieldValue | (extension == ".dlg" && field.label == "Text" ? ResourceSearchField.DialogueText : ResourceSearchField.None); yield return new Value { Field = ResourceSearchField.StringReference,Location = location + "/StringRef",Text = value.StringRef.ToString(CultureInfo.InvariantCulture) }; foreach (var sub in (value.subStringArr ?? new object[0]).Cast<GFFExoLocSubString>()) yield return new Value { Field = category,Location = location + "/StringID " + sub.StringID,Text = sub.value };
                        if (value.StringRef >= 0 && (requested & (ResourceSearchField.LocalizedText | ResourceSearchField.DialogueText)) != 0) { string resolved = input.ResolveStringReference == null ? null : input.ResolveStringReference(value.StringRef); if (resolved != null) yield return new Value { Field = category & ~ResourceSearchField.FieldValue,Location = location + "/TLK " + value.StringRef,Text = resolved }; else if (!missingTlkReported) { missingTlkReported = true; problem(input.Name + ": one or more localized TLK references could not be resolved. Inline translations were still searched."); } }
                    } else if (field.Type != GFFField.GFF_List && field.Type != GFFField.GFF_Struct && field.Type != GFFField.GFF_Void) yield return new Value { Field = ResourceSearchField.FieldValue | (field.Type == GFFField.GFF_CResRef ? ResourceSearchField.ResourceReference : ResourceSearchField.None),Location = location,Text = GffValues.Format(field) };
                } } } yield break;
            }
            if (extension == ".2da" || extension == ".csv" || extension == ".tsv") { using (var document = TwoDaDocument.Load(bytes,Path.ChangeExtension(input.Name,extension),input.GameIndex,true)) { var table = document.Editor.Table; for (int c = 1; c < table.Columns.Count; c++) yield return new Value { Field = ResourceSearchField.ColumnName,Location = "Column " + c,Text = table.Columns[c].ColumnName }; for (int r = 0; r < table.Rows.Count; r++) { yield return new Value { Field = ResourceSearchField.RowLabel,Location = "Row " + r,Text = Convert.ToString(table.Rows[r][0],CultureInfo.InvariantCulture) }; for (int c = 1; c < table.Columns.Count; c++) yield return new Value { Field = ResourceSearchField.CellValue,Location = "Row " + r + "/" + table.Columns[c].ColumnName,Text = Convert.ToString(table.Rows[r][c],CultureInfo.InvariantCulture) }; } } yield break; }
            if (extension == ".tlk") { using (var document = TalkTableDocument.Load(bytes,input.Name,input.GameIndex,true)) { for (int i = 0; i < document.Editor.EntryCount; i++) { yield return new Value { Field = ResourceSearchField.StringReference,Location = "StringRef " + i,Text = i.ToString(CultureInfo.InvariantCulture) }; yield return new Value { Field = ResourceSearchField.LocalizedText | ResourceSearchField.Text,Location = "StringRef " + i,Text = document.Editor.GetText(i) }; yield return new Value { Field = ResourceSearchField.ResourceReference,Location = "StringRef " + i + "/Sound",Text = document.Editor.GetSoundResRef(i) }; } } yield break; }
            if (textExtensions.Contains(extension)) { string source = ScriptDocument.Load(bytes,input.Name,input.GameIndex,true).Editor.Text; foreach (var value in Lines(source,extension == ".nss" ? ResourceSearchField.ScriptText | ResourceSearchField.Text : ResourceSearchField.Text,"Line ")) yield return value; yield break; }
            throw new NotSupportedException("Decoded content search is unavailable for " + extension + ". Resource names and metadata can be searched; binary content is not treated as text.");
        }
    }
}
