// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Linq;
using System.Text;
using Odyssey.Classes.Systems.Diagnostics;
using Odyssey.Classes.Systems.Editor.GFF;
using Odyssey.Classes.Systems.Editor.Dialogue;
using Odyssey.Classes.Systems.Editor.TwoDA;
using Odyssey.Classes.Systems.ModuleSystem;

namespace OdysseyDesktop.Services
{
    public enum ResourceDocumentKind { Unsupported, Table, Gff, TalkTable, Dialogue, Script, Module, Area, Walkmesh, Model, Texture, Creature, Item, Placeable, Door, Merchant, Journal, Archive }
    public sealed class ResourceOpenRequest
    {
        public BrowserResource Resource { get; private set; }
        public int GameIndex { get; private set; }
        public bool ReadOnly { get; private set; }
        public ResourceOpenRequest(BrowserResource resource, int gameIndex, bool readOnly)
        { Resource = resource ?? throw new ArgumentNullException("resource"); if (gameIndex < -1 || gameIndex > 1) throw new ArgumentOutOfRangeException("gameIndex"); GameIndex = gameIndex; ReadOnly = readOnly; }
    }
    public static class ResourceDocuments
    {
        public static ResourceDocumentKind KindFor(string name)
        {
            string extension = Path.GetExtension(name).ToLowerInvariant();
            if (new[] { ".erf", ".sav", ".hak", ".key", ".bif" }.Contains(extension)) return ResourceDocumentKind.Archive;
            if (extension == ".jrl") return ResourceDocumentKind.Journal;
            if (extension == ".utm") return ResourceDocumentKind.Merchant;
            if (extension == ".utd") return ResourceDocumentKind.Door;
            if (extension == ".utp") return ResourceDocumentKind.Placeable;
            if (extension == ".uti") return ResourceDocumentKind.Item;
            if (extension == ".utc") return ResourceDocumentKind.Creature;
            if (extension == ".are") return ResourceDocumentKind.Area;
            if (new[] { ".wok", ".pwk", ".dwk", ".bwm" }.Contains(extension)) return ResourceDocumentKind.Walkmesh;
            if (extension == ".mdl" || extension == ".ascii") return ResourceDocumentKind.Model;
            if (new[] { ".tpc", ".tga", ".dds", ".png", ".bmp", ".jpg", ".jpeg" }.Contains(extension)) return ResourceDocumentKind.Texture;
            if (extension == ".mod" || extension == ".rim") return ResourceDocumentKind.Module;
            if (extension == ".nss" || extension == ".ncs") return ResourceDocumentKind.Script;
            if (extension == ".tlk") return ResourceDocumentKind.TalkTable;
            if (extension == ".dlg") return ResourceDocumentKind.Dialogue;
            if (new[] { ".2da", ".csv", ".tsv" }.Contains(extension)) return ResourceDocumentKind.Table;
            if (new[] { ".gff", ".utc", ".uti", ".utp", ".utd", ".utm", ".uts", ".utt", ".utw", ".ute", ".are", ".git", ".ifo", ".dlg", ".jrl", ".fac", ".gui", ".bic" }.Contains(extension)) return ResourceDocumentKind.Gff;
            return ResourceDocumentKind.Unsupported;
        }
        public static bool IsGff(string name)
        { var kind = KindFor(name); return new[] { ResourceDocumentKind.Gff,ResourceDocumentKind.Dialogue,ResourceDocumentKind.Area,ResourceDocumentKind.Creature,ResourceDocumentKind.Item,ResourceDocumentKind.Placeable,ResourceDocumentKind.Door,ResourceDocumentKind.Merchant,ResourceDocumentKind.Journal }.Contains(kind); }
        public static string Preview(BrowserResource resource, DesktopSession session, int gameIndex)
        {
            bool prefixOnly = resource.Entry == null && (ResourceDocuments.KindFor(resource.Name) == ResourceDocumentKind.Unsupported || ResourceDocuments.KindFor(resource.Name) == ResourceDocumentKind.Archive) && new FileInfo(resource.Location).Length > 1048576;
            byte[] data;
            if (KindFor(resource.Name) == ResourceDocumentKind.Script && resource.Entry == null && new FileInfo(resource.Location).Length > 16 * 1024 * 1024) throw new InvalidDataException("This script exceeds the 16 MiB preview limit.");
            if (prefixOnly) { using (var stream = File.OpenRead(resource.Location)) using (var reader = new BinaryReader(stream)) data = reader.ReadBytes(1024); }
            else data = ResourceBrowser.Read(resource, session.App.Resources);
            var result = new StringBuilder(resource.Name + "\r\n" + resource.Location + "\r\n" + (prefixOnly ? resource.Size : data.Length + " bytes") + "\r\n\r\n");
            if (KindFor(resource.Name) == ResourceDocumentKind.Table)
            {
                using (var table = TwoDaDocument.Load(data, resource.Name, gameIndex, true))
                {
                    result.AppendLine(table.Editor.RowCount + " rows; " + table.Editor.ColumnCount + " columns.");
                    result.AppendLine(String.Join("\t", table.Editor.Table.Columns.Cast<System.Data.DataColumn>().Select(c => c.ColumnName)));
                    foreach (System.Data.DataRow row in table.Editor.Table.Rows.Cast<System.Data.DataRow>().Take(20)) result.AppendLine(String.Join("\t", row.ItemArray.Select(v => Convert.ToString(v))));
                    if (table.Editor.RowCount > 20) result.AppendLine("Preview limited to the first 20 rows.");
                }
            }
            else if (IsGff(resource.Name))
            {
                using (var document = GffDocument.Load(data, resource.Name, gameIndex, true))
                {
                    result.AppendLine(document.Model.FileType + " " + document.Model.FileVersion + "; " + document.Model.StructureCount + " structures.");
                    foreach (var field in document.Model.RootStructure.fields.Take(100)) result.AppendLine(field.label + " [" + field.Type.ToString().Replace("GFF_", "") + "] " + GffValues.Format(field));
                    if (document.Model.RootStructure.fieldCount > 100) result.AppendLine("Preview limited to the first 100 root fields.");
                }
            }
            else if (KindFor(resource.Name) == ResourceDocumentKind.TalkTable)
            {
                using (var table = TalkTableDocument.Load(data, resource.Name, gameIndex, true))
                {
                    result.AppendLine(table.Editor.EntryCount + " entries; language " + table.Editor.LanguageID + "; " + table.Editor.TextEncoding.WebName + ".");
                    for (int i = 0; i < Math.Min(20, table.Editor.EntryCount); i++) result.AppendLine(i + ": " + table.Editor.GetText(i));
                    if (table.Editor.EntryCount > 20) result.AppendLine("Preview limited to the first 20 entries.");
                }
            }
            else if (KindFor(resource.Name) == ResourceDocumentKind.Script)
            {
                if (Path.GetExtension(resource.Name).Equals(".ncs", StringComparison.OrdinalIgnoreCase))
                { var inspected = CompiledScriptInspector.Inspect(data); foreach (string line in inspected.Instructions.Take(150)) result.AppendLine(line); foreach (string error in inspected.Report.Errors) result.AppendLine("Error: " + error); result.AppendLine("Preview limited to 150 instructions; no script is executed."); }
                else { var document = Odyssey.Classes.Systems.Editor.Text.ScriptDocument.Load(data, resource.Name, gameIndex, true); result.AppendLine(document.Editor.Text.Substring(0, Math.Min(32768, document.Editor.TextLength))); }
            }
            else
            {
                var report = prefixOnly ? new DiagnosticReport() : ResourceHeaderInspector.Inspect(resource.Name, data);
                if (prefixOnly) report.SkippedChecks.Add("Only the first 1024 bytes were read from this large file. Full format validation was not performed.");
                foreach (string text in report.Checks) result.AppendLine(text);
                foreach (string text in report.Errors) result.AppendLine("Error: " + text);
                foreach (string text in report.Warnings) result.AppendLine("Warning: " + text);
                foreach (string text in report.SkippedChecks) result.AppendLine("Not checked: " + text);
                result.AppendLine(); result.AppendLine("First " + Math.Min(data.Length, 1024) + " bytes:");
                for (int i = 0; i < Math.Min(data.Length, 1024); i += 16) result.AppendLine(i.ToString("X8") + "  " + BitConverter.ToString(data, i, Math.Min(16, Math.Min(data.Length, 1024) - i)).Replace('-', ' '));
            }
            if (result.Length > 65536) result.Length = 65536;
            result.AppendLine("\r\nRead-only preview. Game-specific behaviour is not tested here."); return result.ToString();
        }
        /// <summary>Creates a separate working asset under Resources, registering its hash for a manifest-linked project.</summary>
        public static string CopyToProject(BrowserResource resource, DesktopSession session, int gameIndex, byte[] resourceBytes = null)
        {
            var project = session.Project;
            if (project == null || String.IsNullOrEmpty(project.ProjectDirectory)) throw new InvalidOperationException("Open or create a project before copying a resource.");
            if (project.IsReadOnly) throw new InvalidOperationException("This project is open read-only.");
            if (gameIndex >= 0 && project.ProjectKotorVersionIndex >= 0 && gameIndex != project.ProjectKotorVersionIndex) throw new InvalidOperationException("The resource and project target different games. Select the project's game before copying.");
            if (Path.GetFileName(resource.Name) != resource.Name || resource.Name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0) throw new InvalidDataException("The archive resource has an invalid filename.");
            var workspace = project.ResolveModWorkspace(); ModManifest manifest = null;
            string relative = "Resources/" + resource.Name;
            if (workspace != null) manifest = workspace.LoadManifest(Path.GetFullPath(Path.Combine(project.ProjectDirectory, project.Project.ModManifestPath)));
            string destination = workspace == null ? Path.Combine(project.ProjectDirectory, "Resources", resource.Name) : workspace.GetAssetPath(manifest, relative);
            session.EnsureWritableOutput(destination);
            for (var parent = new DirectoryInfo(Path.GetDirectoryName(destination)); parent != null; parent = parent.Parent)
                if (parent.Exists && (parent.Attributes & FileAttributes.ReparsePoint) != 0) throw new IOException("Choose a project location without directory links for copying resources.");
            byte[] data = resourceBytes ?? ResourceBrowser.Read(resource, session.App.Resources);
            if (workspace == null) GffDocument.WriteBytes(destination, data, false);
            else
            {
                string manifestPath = Path.Combine(workspace.GetModDirectory(manifest), ModWorkspace.ManifestFileName); session.EnsureWritableOutput(manifestPath);
                workspace.ImportBytes(manifest, data, relative, "asset");
                try { workspace.SaveManifest(manifest, true); }
                catch (Exception error)
                { try { File.Delete(destination); } catch (Exception cleanup) { throw new AggregateException("The manifest could not be saved; the working copy could not be removed.", error, cleanup); } throw; }
            }
            return destination;
        }
    }
}
