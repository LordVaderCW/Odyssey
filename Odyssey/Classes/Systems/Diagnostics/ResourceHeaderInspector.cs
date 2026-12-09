// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Text;
using Odyssey.Classes.Systems.FileFormats;

namespace Odyssey.Classes.Systems.Diagnostics
{
    /// <summary>Compares a resource filename with known signatures and embedded names without changing data.</summary>
    public static class ResourceHeaderInspector
    {
        /// <summary>Prints the first eight header bytes and checks supported signature/name conventions. Unknown formats remain explicitly unverified.</summary>
        public static DiagnosticReport Inspect(string filename, byte[] data)
        {
            if (filename == null || data == null) throw new ArgumentNullException();
            var report = new DiagnosticReport();
            string ext = Path.GetExtension(filename).TrimStart('.').ToLowerInvariant();
            string header = Encoding.ASCII.GetString(data, 0, Math.Min(8, data.Length));
            var printable = new StringBuilder();
            foreach (char c in header) printable.Append(c >= 32 && c <= 126 ? c : '.');
            report.Checks.Add(filename + ": header ASCII [" + printable + "]; hex " + BitConverter.ToString(data, 0, Math.Min(8, data.Length)));
            string expected = null;
            switch (ext)
            {
                case "utc": case "uti": case "utd": case "utp": case "utm": case "uts": case "utt": case "utw": case "ute":
                case "are": case "git": case "ifo": case "dlg": case "jrl": case "fac": case "gff": case "gui":
                    expected = ext.ToUpperInvariant().PadRight(4) + "V3.2"; break;
                case "wok": case "pwk": case "dwk": expected = "BWM V1.0"; break;
                case "ncs": expected = "NCS V1.0"; break;
                case "2da": expected = "2DA V2.b"; break;
                case "rim": expected = "RIM V1.0"; break;
                case "key": expected = "KEY V1  "; break;
                case "bif": expected = "BIFFV1  "; break;
                case "tlk": expected = "TLK V3.0"; break;
                case "erf": case "mod": case "hak": case "sav":
                    // Save archives in KotOR commonly retain MOD rather than SAV as their header type.
                    if (header == "ERF V1.0" || header == "MOD V1.0" || header == "HAK V1.0" || header == "SAV V1.0")
                        report.Checks.Add("Compatible ERF-family archive header (extension does not require an identical type tag).");
                    else report.Error("Expected an ERF-family V1.0 archive header for ." + ext + ".");
                    return report;
                case "mdl":
                    if (data.Length >= 4 && BitConverter.ToUInt32(data, 0) == 0)
                    {
                        if (data.Length < 208) report.Error("Truncated binary MDL header.");
                        else
                        {
                            uint length = BitConverter.ToUInt32(data, 4);
                            if (length < 196 || length > data.Length - 12) report.Error("MDL declared data length exceeds the available model data.");
                            string name = Encoding.ASCII.GetString(data, 20, 32).Split('\0')[0].Trim();
                            report.Checks.Add("Embedded model name: " + name);
                            CompareName(filename, name, "model name", report);
                        }
                    }
                    else report.SkippedChecks.Add("This is not a binary model. Use the model importer to check whether it is a valid text model.");
                    return report;
                default:
                    report.SkippedChecks.Add(SkipReason(ext));
                    return report;
            }
            // Text 2DA is also a valid input representation.
            if (ext == "2da" && header == "2DA V2.0") report.Checks.Add("Text 2DA V2.0 header.");
            else if (header != expected) report.Error("The ." + ext + " extension expects header [" + expected + "], but the file starts with [" + printable + "]. Check the file format before renaming or replacing it.");
            else report.Checks.Add("The file header matches the ." + ext + " format and version.");
            if (report.Passed && expected.EndsWith("V3.2", StringComparison.Ordinal))
            {
                try
                {
                    var gff = new clsGFF(data, 0, false);
                    var name = gff.FindStructureField(gff.RootStructure, "TemplateResRef");
                    if (name != null && name.value is string)
                    {
                        report.Checks.Add("TemplateResRef: " + name.value);
                        CompareName(filename, (string)name.value, "template name (TemplateResRef)", report);
                    }
                }
                catch (Exception error) { report.Error("GFF inspection failed: " + error.Message); }
            }
            return report;
        }

        private static string SkipReason(string ext)
        {
            switch (ext)
            {
                case "tga": return "Texture image: this checker does not validate TGA images. Decode the image to check it.";
                case "txi": return "Text texture settings: there is no fixed file signature to compare. The settings were not validated.";
                case "mdx": return "Companion model data: it must be checked with its matching MDL model, not by a standalone signature.";
                case "nss": return "Script source text: there is no fixed file signature to compare. This command does not compile it.";
                case "lyt": return "Room layout text: there is no fixed file signature to compare. Room positions were not validated.";
                case "vis": return "Room visibility text: there is no fixed file signature to compare. Visibility links were not validated.";
                default: return "This checker does not support " + (ext.Length == 0 ? "files without an extension" : "." + ext + " files") + ". Use a reader for that format to validate it.";
            }
        }

        private static void CompareName(string filename, string embedded, string nameKind, DiagnosticReport report)
        {
            if (!String.Equals(Path.GetFileNameWithoutExtension(filename), embedded, StringComparison.OrdinalIgnoreCase))
                report.Warn("The internal " + nameKind + " is \"" + embedded + "\", but the filename uses \"" + Path.GetFileNameWithoutExtension(filename) + "\". Check which name other resources use before changing either name.");
        }
    }
}
