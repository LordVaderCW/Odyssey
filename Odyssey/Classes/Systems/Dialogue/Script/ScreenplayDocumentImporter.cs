// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.IO.Packaging;
using System.Collections.Generic;
using System.Text;
using System.Xml;

namespace Odyssey.Classes.Systems.Dialogue.Script
{
    /// <summary>Imports plain text, Fountain and Word Open XML screenplays without Office automation.</summary>
    public static class ScreenplayDocumentImporter
    {
        private const string WordNamespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main";
        private const string StrictWordNamespace = "http://purl.oclc.org/ooxml/wordprocessingml/main";
        private const int MaximumTextLength = 4000000;

        /// <summary>Reads .txt, .fountain or .docx into editable screenplay text. The source is never modified.</summary>
        /// <param name="path">Local input document path.</param>
        /// <returns>Text suitable for screenplay parsing and identity-tag preservation.</returns>
        /// <exception cref="NotSupportedException">The format is not supported, including legacy .doc.</exception>
        /// <exception cref="FormatException">The Word package is malformed or exceeds import limits.</exception>
        public static string Load(string path)
        {
            if (String.IsNullOrWhiteSpace(path)) throw new ArgumentException("A screenplay path is required.", "path");
            string extension = Path.GetExtension(path).ToLowerInvariant();
            if (extension == ".doc") throw new NotSupportedException("Legacy Word .doc files must first be saved as Word Document (.docx).");
            if (extension != ".docx" && extension != ".txt" && extension != ".fountain")
                throw new NotSupportedException("Import a .docx, .txt or .fountain screenplay.");
            using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
            using (var snapshot = new MemoryStream())
            {
                int limit = extension == ".docx" ? 32000000 : 8000000;
                if (stream.Length > limit)
                    throw new FormatException("Screenplay file exceeds the import size limit (32 MB Word; 8 MB text).");
                // Word may retain write access or replace the file when saving. Read only the
                // saved bytes into a bounded snapshot; package parsing never touches the source.
                byte[] buffer = new byte[65536]; int count;
                while ((count = stream.Read(buffer, 0, buffer.Length)) != 0)
                {
                    if (snapshot.Length + count > limit) throw new FormatException("Screenplay file exceeds the import size limit.");
                    snapshot.Write(buffer, 0, count);
                }
                snapshot.Position = 0;
                if (extension == ".docx") return ReadWord(snapshot);
                using (var reader = new StreamReader(snapshot, Encoding.UTF8, true))
                {
                    string text = reader.ReadToEnd();
                    if (text.Length > MaximumTextLength) throw new FormatException("Screenplay exceeds four million characters.");
                    return text;
                }
            }
        }

        private static string ReadWord(Stream stream)
        {
            try
            {
                using (Package package = Package.Open(stream, FileMode.Open, FileAccess.Read))
                {
                    PackageRelationship main = null;
                    foreach (PackageRelationship relationship in package.GetRelationships())
                    {
                        if (relationship.RelationshipType != "http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument" &&
                            relationship.RelationshipType != "http://purl.oclc.org/ooxml/officeDocument/relationships/officeDocument") continue;
                        if (main != null || relationship.TargetMode != TargetMode.Internal)
                            throw new FormatException("Word must contain one internal main document relationship.");
                        main = relationship;
                    }
                    if (main == null) throw new FormatException("Word main document relationship is missing.");
                    Uri uri = PackUriHelper.ResolvePartUri(new Uri("/", UriKind.Relative), main.TargetUri);
                    if (!package.PartExists(uri)) throw new FormatException("Word main document part is missing.");
                    PackagePart part = package.GetPart(uri);
                    if (part.ContentType != "application/vnd.openxmlformats-officedocument.wordprocessingml.document.main+xml")
                        throw new FormatException("Only non-macro Word .docx documents are supported.");
                    var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null, MaxCharactersInDocument = 16000000 };
                    var document = new XmlDocument { XmlResolver = null };
                    using (Stream xml = part.GetStream(FileMode.Open, FileAccess.Read))
                    using (XmlReader reader = XmlReader.Create(xml, settings)) document.Load(reader);
                    XmlElement root = document.DocumentElement;
                    if (root == null || !IsWord(root, "document")) throw new FormatException("Word document root is invalid.");
                    XmlNode body = null;
                    foreach (XmlNode child in root.ChildNodes) if (IsWord(child, "body")) body = child;
                    if (body == null) throw new FormatException("Word document body is missing.");
                    var result = new StringBuilder();
                    var paragraphs = new List<WordScreenplayParagraph>();
                    AppendParagraphs(body, result, paragraphs, 0);
                    if (result.Length == 0) throw new FormatException("Word document has no importable body paragraphs.");
                    return FormattedScreenplayImporter.Convert(paragraphs) ?? result.ToString();
                }
            }
            catch (XmlException error) { throw new FormatException("Word XML is malformed, unsafe or exceeds the import limit.", error); }
            catch (FileFormatException error) { throw new FormatException("Invalid Word .docx package. Encrypted and legacy Word documents are not supported.", error); }
        }

        private static bool IsWord(XmlNode node, string name)
        {
            return node.LocalName == name && (node.NamespaceURI == WordNamespace || node.NamespaceURI == StrictWordNamespace);
        }

        private static bool Ignore(XmlNode node)
        {
            return IsWord(node, "del") || IsWord(node, "moveFrom") || IsWord(node, "drawing") || IsWord(node, "pict") || IsWord(node, "object");
        }

        private static void AppendParagraphs(XmlNode node, StringBuilder result, List<WordScreenplayParagraph> paragraphs, int depth)
        {
            if (depth > 128) throw new FormatException("Word XML nesting exceeds the import limit.");
            if (Ignore(node)) return;
            if (IsWord(node, "p"))
            {
                var paragraph = new StringBuilder();
                AppendText(node, paragraph, depth);
                string text = paragraph.ToString();
                string style = ParagraphStyle(node).Replace(" ", "").Replace("-", "").ToLowerInvariant();
                bool bold = true, italic = true, hasText = false;
                InspectRuns(node, ref bold, ref italic, ref hasText, 0);
                bool inTable = false;
                for (XmlNode parent = node.ParentNode; parent != null; parent = parent.ParentNode) if (IsWord(parent, "tbl")) inTable = true;
                paragraphs.Add(new WordScreenplayParagraph { Text = text, Bold = hasText && bold, Italic = hasText && italic, InTable = inTable });
                // Familiar screenplay style IDs provide boundaries that visual paragraph spacing cannot express.
                if (style == "action" || style == "sceneheading" || style == "transition") result.Append('\n');
                if (style == "character" && !text.TrimStart().StartsWith("[id=", StringComparison.OrdinalIgnoreCase)) text = text.ToUpperInvariant();
                if (style == "parenthetical" && text.Trim().Length > 0 && !text.TrimStart().StartsWith("(", StringComparison.Ordinal)) text = "(" + text.Trim() + ")";
                if (style == "sceneheading" && !text.TrimStart().StartsWith("#", StringComparison.Ordinal)) text = "## " + text;
                result.Append(text).Append('\n');
                if (style == "action" || style == "transition") result.Append('\n');
                if (result.Length > MaximumTextLength) throw new FormatException("Screenplay exceeds four million characters.");
                return;
            }
            foreach (XmlNode child in node.ChildNodes) AppendParagraphs(child, result, paragraphs, depth + 1);
        }

        private static void InspectRuns(XmlNode node, ref bool bold, ref bool italic, ref bool hasText, int depth)
        {
            if (depth > 128) throw new FormatException("Word XML nesting exceeds the import limit.");
            if (Ignore(node)) return;
            if (IsWord(node, "r"))
            {
                var text = new StringBuilder(); AppendText(node, text, depth);
                if (String.IsNullOrWhiteSpace(text.ToString())) return;
                hasText = true; bool runBold = false, runItalic = false;
                foreach (XmlNode properties in node.ChildNodes) if (IsWord(properties, "rPr"))
                    foreach (XmlNode property in properties.ChildNodes)
                    {
                        bool enabled = true;
                        if (property.Attributes != null) foreach (XmlAttribute attribute in property.Attributes)
                            if (attribute.LocalName == "val" && (attribute.Value == "0" || attribute.Value == "false" || attribute.Value == "off")) enabled = false;
                        if (IsWord(property, "b")) runBold = enabled;
                        if (IsWord(property, "i")) runItalic = enabled;
                    }
                bold &= runBold; italic &= runItalic; return;
            }
            foreach (XmlNode child in node.ChildNodes) InspectRuns(child, ref bold, ref italic, ref hasText, depth + 1);
        }

        private static string ParagraphStyle(XmlNode paragraph)
        {
            foreach (XmlNode properties in paragraph.ChildNodes)
                if (IsWord(properties, "pPr")) foreach (XmlNode property in properties.ChildNodes)
                    if (IsWord(property, "pStyle") && property.Attributes != null)
                        foreach (XmlAttribute attribute in property.Attributes) if (attribute.LocalName == "val") return attribute.Value;
            return String.Empty;
        }

        private static void AppendText(XmlNode node, StringBuilder text, int depth)
        {
            if (depth > 128) throw new FormatException("Word XML nesting exceeds the import limit.");
            if (Ignore(node)) return;
            if (IsWord(node, "t")) { text.Append(node.InnerText); return; }
            if (IsWord(node, "tab")) { text.Append('\t'); return; }
            if (IsWord(node, "br") || IsWord(node, "cr")) { text.Append('\n'); return; }
            if (IsWord(node, "noBreakHyphen")) { text.Append('\u2011'); return; }
            if (IsWord(node, "softHyphen")) { text.Append('\u00ad'); return; }
            foreach (XmlNode child in node.ChildNodes) AppendText(child, text, depth + 1);
        }
    }
}
