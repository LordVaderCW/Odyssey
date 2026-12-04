// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under GNU GPL version 3 only; see LICENSE. No warranty.
// Parses source comments only. No Odyssey code is compiled or executed.
#r "System.Xml"
#r "System.Xml.Linq"
using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Xml;
using System.Xml.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

// Enumerates callable/indexer/record parameters whose XML tags must match source.
IEnumerable<ParameterSyntax> Parameters(MemberDeclarationSyntax member)
{
    var method = member as BaseMethodDeclarationSyntax;
    if (method != null) return method.ParameterList.Parameters;
    var callback = member as DelegateDeclarationSyntax;
    if (callback != null) return callback.ParameterList.Parameters;
    var indexer = member as IndexerDeclarationSyntax;
    if (indexer != null) return indexer.ParameterList.Parameters;
    var record = member as RecordDeclarationSyntax;
    if (record != null && record.ParameterList != null) return record.ParameterList.Parameters;
    return Enumerable.Empty<ParameterSyntax>();
}

var repo = Args[0];
var files = new[] { "Odyssey", "OdysseyDeveloperTerminal", @"Unreal\Managed", @"Unreal\OdysseySDK\Source" }
    .SelectMany(d => Directory.GetFiles(Path.Combine(repo, d), "*.cs", SearchOption.AllDirectories))
    .Where(p => !Regex.IsMatch(p, @"\\(bin|obj|Intermediate|Binaries)\\", RegexOptions.IgnoreCase))
    .OrderBy(p => p).ToArray();
var issues = new List<string>();
var gaps = new List<string>();
int total = 0, documented = 0, methods = 0;
foreach (var path in files)
{
    var source = File.ReadAllText(path);
    var relative = path.Substring(repo.Length + 1);
    if (!source.Contains("Copyright (C) 2026 LordVaderCW") ||
        (!source.Contains("SPDX-License-Identifier: GPL-3.0-only") && !source.Contains("LICENCE INFORMATION MISSING")))
        issues.Add(relative + ": missing ownership/licence header");
    var tree = CSharpSyntaxTree.ParseText(source, new CSharpParseOptions(documentationMode: DocumentationMode.Diagnose));
    foreach (var member in tree.GetRoot().DescendantNodes().OfType<MemberDeclarationSyntax>()
        .Where(m => !(m is BaseNamespaceDeclarationSyntax) && !(m is GlobalStatementSyntax)))
    {
        total++;
        if (member is BaseMethodDeclarationSyntax) methods++;
        var location = relative + ":" + (tree.GetLineSpan(member.Span).StartLinePosition.Line + 1);
        var comments = member.GetLeadingTrivia().Where(t => t.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia) ||
            t.IsKind(SyntaxKind.MultiLineDocumentationCommentTrivia)).ToArray();
        if (comments.Length == 0) { issues.Add(location + ": missing XML summary"); continue; }
        try
        {
            string xml = string.Join("\n", comments.Select(c => c.ToFullString()));
            xml = Regex.Replace(xml, @"(?m)^\s*/// ?", "");
            xml = xml.Replace("/**", "").Replace("*/", "");
            using (var input = new StringReader("<member>" + xml + "</member>"))
            using (var reader = XmlReader.Create(input, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null }))
            {
                var doc = XDocument.Load(reader).Root;
                if (doc.Element("summary") == null || string.IsNullOrWhiteSpace(doc.Element("summary").Value))
                    issues.Add(location + ": empty/missing XML summary");
                else documented++;
                var names = Parameters(member).Select(p => p.Identifier.ValueText).ToArray();
                var tags = doc.Elements("param").Select(p => (string)p.Attribute("name") ?? "").ToArray();
                foreach (var name in names.Except(tags)) issues.Add(location + ": missing parameter " + name);
                foreach (var name in tags.Except(names)) issues.Add(location + ": unknown parameter " + name);
                foreach (var group in tags.GroupBy(t => t).Where(g => g.Count() > 1)) issues.Add(location + ": duplicate parameter " + group.Key);
                var method = member as MethodDeclarationSyntax;
                if (method != null && method.ReturnType.ToString() != "void" && doc.Element("returns") == null)
                    issues.Add(location + ": missing return documentation");
                if (xml.Contains("not yet documented")) gaps.Add(location + "\t" + member.Kind());
            }
        }
        catch (XmlException error) { issues.Add(location + ": invalid XML: " + error.Message); }
    }
}
var reportDirectory = Path.Combine(repo, "Documentation", "_reports");
Directory.CreateDirectory(reportDirectory);
var summary = "C# files: " + files.Length + "; declarations: " + total + "; summaries: " + documented +
    "; methods/constructors/operators: " + methods + "; explicitly marked contract gaps: " + gaps.Count + "; errors: " + issues.Count;
File.WriteAllLines(Path.Combine(reportDirectory, "coverage.txt"), new[] { summary }.Concat(issues), new UTF8Encoding(false));
File.WriteAllLines(Path.Combine(reportDirectory, "contract-gaps.tsv"), new[] { "Source\tDeclaration kind" }.Concat(gaps), new UTF8Encoding(false));
Console.WriteLine(summary);
foreach (var issue in issues.Take(25)) Console.WriteLine(issue);
Environment.Exit(issues.Count == 0 ? 0 : 1);
