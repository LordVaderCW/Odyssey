// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Xml.Linq;
using Odyssey.Classes.Global.Application;
using Odyssey.Classes.Systems.Resources;
namespace Odyssey.Classes.Systems.Diagnostics
{
    /// <summary>One observed host property, not a claimed diagnostic outcome.</summary>
    public sealed class SdkHostInformationRow
    {
        /// <summary>Application, SDK or Runtime.</summary>
        public string Group { get; internal set; }
        /// <summary>Property name.</summary>
        public string Name { get; internal set; }
        /// <summary>Observed metadata or explicitly unavailable value.</summary>
        public string Value { get; internal set; }
    }
    /// <summary>Captured text from a known distribution notice file; missing information remains visible.</summary>
    public sealed class SdkNoticeDocument
    {
        /// <summary>Distribution filename.</summary>
        public string Name { get; internal set; }
        /// <summary>Absolute source path.</summary>
        public string Path { get; internal set; }
        /// <summary>Exact decoded UTF-8 text, with optional BOM removed.</summary>
        public string Text { get; internal set; }
        /// <summary>Loaded or a specific unavailable explanation.</summary>
        public string Status { get; internal set; }
        /// <summary>SHA-256 of original file bytes, or empty if unavailable.</summary>
        public string Sha256 { get; internal set; }
        /// <summary>Shows the actual filename in host selectors.</summary>
        public override string ToString() { return Name+(Status == "Loaded" ? "" : " (unavailable)"); }
    }
    /// <summary>A literal section in the shipped attribution document; no author or licence inference is made.</summary>
    public sealed class SdkAttributionSection
    {
        /// <summary>Original second-level Markdown heading.</summary>
        public string Heading { get; internal set; }
        /// <summary>Original body text.</summary>
        public string Text { get; internal set; }
    }
    /// <summary>Captured assembly/runtime inventory and distribution notices for an About dialog or support report. Reports contain local file paths.</summary>
    public sealed class SdkHostInformation
    {
        private readonly List<SdkHostInformationRow> rows = new List<SdkHostInformationRow>();
        private readonly List<SdkNoticeDocument> notices = new List<SdkNoticeDocument>();
        private readonly List<SdkAttributionSection> sections = new List<SdkAttributionSection>();
        /// <summary>Capture time in UTC.</summary>
        public DateTime CapturedUtc { get; private set; }
        /// <summary>Actual assembly and runtime properties.</summary>
        public ReadOnlyCollection<SdkHostInformationRow> Rows { get { return rows.AsReadOnly(); } }
        /// <summary>Known distribution documents; failures do not remove the rest of the inventory.</summary>
        public ReadOnlyCollection<SdkNoticeDocument> Notices { get { return notices.AsReadOnly(); } }
        /// <summary>Recorded attribution sections, not an exhaustive contributor registry.</summary>
        public ReadOnlyCollection<SdkAttributionSection> Attributions { get { return sections.AsReadOnly(); } }
        /// <summary>SDK API and already-loaded assembly inventory. Presence is not a health check.</summary>
        public SdkInspectionSnapshot Inspection { get; private set; }
        /// <summary>Gets one captured value, or an explicit unavailable value.</summary>
        public string Value(string group,string name) { var row = rows.FirstOrDefault(r => r.Group == group && r.Name == name); return row == null ? "Not declared" : row.Value; }
        /// <summary>Reads metadata from an already-loaded host assembly and LICENSE/THIRD-PARTY-NOTICES.md from an explicit root. No assemblies are loaded, code activated, or network requests made.</summary>
        public static SdkHostInformation Capture(Assembly application,string contentRoot,CancellationToken cancellation)
        {
            if (application == null) throw new ArgumentNullException("application"); cancellation.ThrowIfCancellationRequested(); string root = Path.GetFullPath(contentRoot);
            var result = new SdkHostInformation { CapturedUtc = DateTime.UtcNow,Inspection = SdkDiagnosticsService.Inspect() }; result.AssemblyRows("Application",application); result.AssemblyRows("SDK",typeof(clsMain).Assembly);
            result.Add("Runtime","CLR version",Environment.Version.ToString()); result.Add("Runtime","Process architecture",(IntPtr.Size*8)+" bit"); result.Add("Runtime","Operating system architecture",Environment.Is64BitOperatingSystem ? "64 bit" : "32 bit"); result.Add("Runtime","OS reported by runtime",Environment.OSVersion.ToString()); result.Add("Runtime","Logical processors",Environment.ProcessorCount.ToString(CultureInfo.InvariantCulture)); result.Add("Runtime","Culture",CultureInfo.CurrentCulture.Name); result.Add("Runtime","UI culture",CultureInfo.CurrentUICulture.Name); result.Add("Runtime","Application directory",AppDomain.CurrentDomain.BaseDirectory); result.Add("Runtime","Captured UTC",result.CapturedUtc.ToString("o",CultureInfo.InvariantCulture));
            try { var sample = SdkDiagnosticsService.SamplePerformance(); result.Add("Runtime","Process ID",sample.ProcessId.ToString(CultureInfo.InvariantCulture)); result.Add("Runtime","Working set bytes",sample.WorkingSet.ToString(CultureInfo.InvariantCulture)); result.Add("Runtime","Private bytes",sample.PrivateBytes.ToString(CultureInfo.InvariantCulture)); result.Add("Runtime","Managed bytes (estimate)",sample.ManagedBytes.ToString(CultureInfo.InvariantCulture)); result.Add("Runtime","Thread count",sample.Threads.ToString(CultureInfo.InvariantCulture)); } catch (Exception e) { if (!(e is InvalidOperationException || e is System.ComponentModel.Win32Exception)) throw; result.Add("Runtime","Process counters","Unavailable: "+e.Message); }
            foreach (string name in new[] { "LICENSE","THIRD-PARTY-NOTICES.md" }) { cancellation.ThrowIfCancellationRequested(); result.notices.Add(ReadNotice(Path.Combine(root,name))); }
            string attribution = result.notices[1].Text; SdkAttributionSection section = null; var body = new StringBuilder();
            using (var reader = new StringReader(attribution)) { string line; while ((line = reader.ReadLine()) != null) { cancellation.ThrowIfCancellationRequested(); if (line.StartsWith("## ",StringComparison.Ordinal)) { if (section != null) section.Text = body.ToString().Trim(); if (result.sections.Count == 200) break; section = new SdkAttributionSection { Heading = line.Substring(3).Trim(),Text = "" }; result.sections.Add(section); body.Clear(); } else if (section != null) body.AppendLine(line); } } if (section != null) section.Text = body.ToString().Trim(); cancellation.ThrowIfCancellationRequested(); return result;
        }
        private void Add(string group,string name,string value) { rows.Add(new SdkHostInformationRow { Group = group,Name = name,Value = String.IsNullOrWhiteSpace(value) ? "Not declared" : value }); }
        private void AssemblyRows(string group,Assembly assembly)
        {
            var name = assembly.GetName(); Add(group,"Assembly name",name.Name); Add(group,"Assembly version",Convert.ToString(name.Version,CultureInfo.InvariantCulture)); Add(group,"File version",Attribute(assembly,"System.Reflection.AssemblyFileVersionAttribute")); Add(group,"Informational version",Attribute(assembly,"System.Reflection.AssemblyInformationalVersionAttribute")); Add(group,"Title",Attribute(assembly,"System.Reflection.AssemblyTitleAttribute")); Add(group,"Product",Attribute(assembly,"System.Reflection.AssemblyProductAttribute")); Add(group,"Description",Attribute(assembly,"System.Reflection.AssemblyDescriptionAttribute")); Add(group,"Company",Attribute(assembly,"System.Reflection.AssemblyCompanyAttribute")); Add(group,"Copyright",Attribute(assembly,"System.Reflection.AssemblyCopyrightAttribute")); Add(group,"Build configuration",Attribute(assembly,"System.Reflection.AssemblyConfigurationAttribute")); Add(group,"Target framework",Attribute(assembly,"System.Runtime.Versioning.TargetFrameworkAttribute")); Add(group,"Assembly architecture",name.ProcessorArchitecture.ToString()); Add(group,"Module ID",assembly.ManifestModule.ModuleVersionId.ToString()); Add(group,"Location",assembly.IsDynamic ? "Dynamic assembly" : assembly.Location);
        }
        private static string Attribute(Assembly assembly,string type)
        { var value = CustomAttributeData.GetCustomAttributes(assembly).FirstOrDefault(a => a.AttributeType.FullName == type); return value != null && value.ConstructorArguments.Count > 0 ? Convert.ToString(value.ConstructorArguments[0].Value,CultureInfo.InvariantCulture) : ""; }
        private static SdkNoticeDocument ReadNotice(string path)
        {
            var result = new SdkNoticeDocument { Name = System.IO.Path.GetFileName(path),Path = path,Text = "",Sha256 = "",Status = "Unavailable: not supplied in this distribution." };
            try { ResourceImportService.NoLinks(path); if (!File.Exists(path)) return result; byte[] bytes = ResourceImportService.Read(path,1024*1024); string text = new UTF8Encoding(false,true).GetString(bytes).TrimStart('\uFEFF'); if (String.IsNullOrWhiteSpace(text)) { result.Status = "Unavailable: the supplied file is empty."; return result; } result.Text = text; using (var sha = SHA256.Create()) result.Sha256 = BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-",""); result.Status = "Loaded"; }
            catch (Exception e) { if (!(e is IOException || e is UnauthorizedAccessException || e is InvalidDataException || e is DecoderFallbackException)) throw; result.Status = "Unavailable: "+e.Message; } return result;
        }
        /// <summary>Exports captured TXT or XML information, including notice source/hash/status and original text. No refresh or network call occurs.</summary>
        public string Export(string format)
        {
            if (format == null) throw new ArgumentNullException("format"); format = format.TrimStart('.').ToLowerInvariant();
            if (format == "xml") return new XElement("OdysseyHostInformation",new XAttribute("capturedUtc",CapturedUtc.ToString("o",CultureInfo.InvariantCulture)),new XElement("Properties",rows.Select(r => new XElement("Property",new XAttribute("group",r.Group),new XAttribute("name",r.Name),r.Value))),new XElement("LoadedAssemblies",Inspection.Assemblies.Select(a => new XElement("Assembly",new XAttribute("name",a.Name),new XAttribute("version",a.Version),new XAttribute("status",a.Status),a.Location))),new XElement("InventoryProblems",Inspection.Problems.Select(p => new XElement("Problem",p))),new XElement("Notices",notices.Select(n => new XElement("Notice",new XAttribute("name",n.Name),new XAttribute("path",n.Path),new XAttribute("status",n.Status),new XAttribute("sha256",n.Sha256),n.Text)))).ToString();
            if (format != "txt") throw new ArgumentException("Choose TXT or XML for host information.","format"); var builder = new StringBuilder("Odyssey host information\r\nCaptured UTC: "+CapturedUtc.ToString("o",CultureInfo.InvariantCulture)+"\r\nThis report includes local file paths. API/assembly presence is not a health check.\r\n"); foreach (var group in rows.GroupBy(r => r.Group)) { builder.AppendLine().AppendLine(group.Key); foreach (var row in group) builder.AppendLine(row.Name+": "+row.Value); } builder.AppendLine().AppendLine("Loaded assemblies"); foreach (var a in Inspection.Assemblies) builder.AppendLine(a.Name+" | "+a.Version+" | "+a.Status+" | "+a.Location); foreach (string problem in Inspection.Problems) builder.AppendLine("Inventory incomplete: "+problem); foreach (var notice in notices) builder.AppendLine().AppendLine(notice.Name+" | "+notice.Status).AppendLine(notice.Path).AppendLine("SHA256: "+notice.Sha256).AppendLine(notice.Text); return builder.ToString();
        }
    }
}
