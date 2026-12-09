// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Odyssey.Classes.Systems.Editor.GFF;
using Odyssey.Classes.Systems.Editor.Dialogue;
using Odyssey.Classes.Systems.Editor.TwoDA;
using Odyssey.Classes.Systems.Editor.Text;
using Odyssey.Classes.Systems.Editor.Modules;
using Odyssey.Classes.Systems.ModuleSystem;
using Odyssey.Classes.Systems.Resources;

namespace OdysseyDesktop.Services
{
    public sealed class DocumentSaveFormat
    {
        public string Id { get; private set; }
        public string Name { get; private set; }
        public string Extension { get; private set; }
        public DocumentSaveFormat(string id, string name, string extension) { Id = id; Name = name; Extension = extension; }
        public override string ToString() { return Name + " (*" + Extension + ")"; }
    }
    public sealed class SaveDocumentRequest
    {
        public string Name { get; set; }
        public string SourcePath { get; set; }
        public int GameIndex { get; set; }
        public bool ReadOnly { get; set; }
        public bool Modified { get; set; }
        public string CurrentFormat { get; set; }
        public IList<DocumentSaveFormat> Formats { get; set; }
        public Func<string, byte[]> Serialize { get; set; }
        // Destination filename, format ID -> sibling resources that must be saved in the same transaction.
        public Func<string, string, IDictionary<string, byte[]>> AdditionalFiles { get; set; }
        // Invoke only after the containing archive successfully stores Serialize(CurrentFormat).
        public Action AcceptContainerSave { get; set; }
        // Path, format ID, continue editing, replace existing, create backup; returns backup path.
        public Func<string, string, bool, bool, bool, string> Write { get; set; }
        public static SaveDocumentRequest ForTable(TwoDaDocument document, Action changed)
        {
            return new SaveDocumentRequest {
                Name = document.ResourceName, SourcePath = document.SourcePath, GameIndex = document.Editor.KotorVersionIndex,
                ReadOnly = document.IsReadOnly, Modified = document.HasChanges, CurrentFormat = document.Format.ToString(),
                Formats = Enum.GetValues(typeof(TwoDaFormat)).Cast<TwoDaFormat>().Select(f => new DocumentSaveFormat(f.ToString(), f == TwoDaFormat.Binary ? "Binary 2DA" : f == TwoDaFormat.Text ? "Text 2DA" : f.ToString().ToUpperInvariant(), f == TwoDaFormat.Binary || f == TwoDaFormat.Text ? ".2da" : "." + f.ToString().ToLowerInvariant())).ToArray(),
                Serialize = format => document.Serialize((TwoDaFormat)Enum.Parse(typeof(TwoDaFormat), format)),
                AcceptContainerSave = () => { document.AcceptContainerSave(); if (changed != null) changed(); },
                Write = (path, format, open, overwrite, backup) => {
                    var target = (TwoDaFormat)Enum.Parse(typeof(TwoDaFormat), format);
                    string result = open ? document.SaveWithBackup(path, target, overwrite, backup) : ResourceFileWriter.Write(path, document.Serialize(target), overwrite, backup);
                    if (changed != null) changed(); return result;
                }
            };
        }
        public static SaveDocumentRequest ForGff(GffDocument document, Action changed)
        {
            string extension = "." + document.Model.FileType.Trim().ToLowerInvariant();
            return new SaveDocumentRequest {
                Name = document.ResourceName, SourcePath = document.SourcePath, GameIndex = document.Model.GameVersionIndex,
                ReadOnly = document.IsReadOnly, Modified = document.HasChanges, CurrentFormat = "Binary",
                Formats = new[] { new DocumentSaveFormat("Binary", document.Model.FileType.Trim() + " resource", extension) },
                Serialize = format => document.GetBytes(),
                AcceptContainerSave = () => { document.AcceptContainerSave(); if (changed != null) changed(); },
                Write = (path, format, open, overwrite, backup) => {
                    if (!open && String.Equals(Path.GetFullPath(path), document.SourcePath, StringComparison.OrdinalIgnoreCase)) throw new IOException("A separate GFF copy must use a different path. Use Save to update the open document.");
                    string result = open ? document.SaveWithBackup(path, overwrite, backup) : ResourceFileWriter.Write(path, document.GetBytes(), overwrite, backup);
                    if (changed != null) changed(); return result;
                }
            };
        }
        public static SaveDocumentRequest ForTalkTable(TalkTableDocument document, Action changed)
        {
            return new SaveDocumentRequest {
                Name = document.ResourceName, SourcePath = document.SourcePath, GameIndex = document.GameIndex,
                ReadOnly = document.IsReadOnly, Modified = document.HasChanges, CurrentFormat = "Binary",
                Formats = new[] { new DocumentSaveFormat("Binary", "Talk table", ".tlk") },
                Serialize = format => document.GetBytes(),
                AcceptContainerSave = () => { document.AcceptContainerSave(); if (changed != null) changed(); },
                Write = (path, format, open, overwrite, backup) => {
                    string result = open ? document.Save(path, overwrite, backup) : ResourceFileWriter.Write(path, document.GetBytes(), overwrite, backup);
                    if (changed != null) changed(); return result;
                }
            };
        }
        public static SaveDocumentRequest ForDialogue(GffDocument document, Action changed)
        {
            var request = ForGff(document, changed); var serialize = request.Serialize; var write = request.Write;
            Action validate = () => { var errors = DialogueGraph.Validate(document.Model); if (errors.Count > 0) throw new InvalidDataException("Fix dialogue reference errors before saving: " + errors[0]); };
            request.Serialize = format => { validate(); return serialize(format); };
            request.Write = (path, format, open, overwrite, backup) => { validate(); return write(path, format, open, overwrite, backup); }; return request;
        }
        public static SaveDocumentRequest ForScript(ScriptDocument document, Action changed)
        {
            return new SaveDocumentRequest {
                Name = document.Name, SourcePath = document.SourcePath, GameIndex = document.Editor.KotorVersionIndex,
                ReadOnly = document.IsReadOnly, Modified = document.HasChanges, CurrentFormat = "NSS",
                Formats = new[] { new DocumentSaveFormat("NSS", "NWScript source", ".nss") },
                Serialize = format => document.GetBytes(),
                AcceptContainerSave = () => { document.AcceptContainerSave(); if (changed != null) changed(); },
                Write = (path, format, open, overwrite, backup) => {
                    string result = open ? document.Save(path, overwrite, backup) : ResourceFileWriter.Write(path, document.GetBytes(), overwrite, backup);
                    if (changed != null) changed(); return result;
                }
            };
        }
        public static SaveDocumentRequest ForModule(ModuleDocument document, Action changed)
        {
            var archive = document.Archive;
            return new SaveDocumentRequest {
                Name = archive.Name, SourcePath = archive.SourcePath, GameIndex = document.GameIndex,
                ReadOnly = archive.IsReadOnly, Modified = archive.HasChanges, CurrentFormat = archive.Format,
                Formats = new[] { archive.Format, "MOD", "RIM" }.Distinct().Select(format => new DocumentSaveFormat(format, format + " module archive", "." + format.ToLowerInvariant())).ToArray(),
                Serialize = archive.Serialize,
                Write = (path, format, open, overwrite, backup) => { string result = open ? archive.SaveAs(path, format, overwrite, backup) : ResourceFileWriter.Write(path, archive.Serialize(format), overwrite, backup); if (changed != null) changed(); return result; }
            };
        }
        public static SaveDocumentRequest ForTexture(Odyssey.Classes.Systems.Editor.Textures.TextureDocument document, Action changed, Action<string> guard)
        {
            return new SaveDocumentRequest { Name = document.Name, SourcePath = document.SourcePath, GameIndex = document.GameIndex, ReadOnly = document.IsReadOnly, Modified = document.HasChanges, CurrentFormat = document.Format,
                Formats = new[] { "TPC", "TGA", "DDS", "PNG", "BMP", "JPEG" }.Select(format => new DocumentSaveFormat(format, format + " texture", format == "JPEG" ? ".jpg" : "." + format.ToLowerInvariant())).ToArray(),
                Serialize = document.Serialize, AdditionalFiles = document.Companions,
                AcceptContainerSave = () => { document.AcceptContainerSave(); if (changed != null) changed(); },
                Write = (path, format, open, overwrite, backup) => { if (guard != null) { guard(path); foreach (string name in document.Companions(Path.GetFileName(path), format).Keys) guard(Path.Combine(Path.GetDirectoryName(Path.GetFullPath(path)), name)); } string result = document.Save(path, format, overwrite, backup, open); if (changed != null) changed(); return result; } };
        }
        public static SaveDocumentRequest ForModelSource(Odyssey.Classes.Systems.Editor.Models.ModelSourceDocument document, Action changed)
        {
            return new SaveDocumentRequest { Name = document.Name, SourcePath = document.SourcePath, GameIndex = document.GameIndex, ReadOnly = document.IsReadOnly, Modified = document.HasChanges, CurrentFormat = "ASCII",
                Formats = new[] { new DocumentSaveFormat("ASCII", "ASCII model source", ".ascii") }, Serialize = format => document.GetBytes(),
                AcceptContainerSave = () => { document.AcceptContainerSave(); if (changed != null) changed(); },
                Write = (path, format, open, overwrite, backup) => { string result = open ? document.Save(path, overwrite, backup) : ResourceFileWriter.Write(path, document.GetBytes(), overwrite, backup); if (changed != null) changed(); return result; } };
        }
        public static SaveDocumentRequest ForWalkmesh(Odyssey.Classes.Systems.Editor.Walkmesh.WalkmeshDocument document, Action changed)
        {
            bool area = document.ReadGeometry().Kind == 1; string current = area ? "WOK" : Path.GetExtension(document.Name).Equals(".dwk", StringComparison.OrdinalIgnoreCase) ? "DWK" : "PWK";
            return new SaveDocumentRequest { Name = document.Name, SourcePath = document.SourcePath, GameIndex = document.GameIndex, ReadOnly = document.IsReadOnly, Modified = document.HasChanges, CurrentFormat = current,
                Formats = (area ? new[] { "WOK" } : new[] { "PWK", "DWK" }).Select(format => new DocumentSaveFormat(format, format + " binary walkmesh", "." + format.ToLowerInvariant())).ToArray(),
                Serialize = format => document.GetBytes(), AcceptContainerSave = () => { document.AcceptContainerSave(); if (changed != null) changed(); },
                Write = (path, format, open, overwrite, backup) => { string result = open ? document.Save(path, overwrite, backup) : ResourceFileWriter.Write(path, document.GetBytes(), overwrite, backup); if (changed != null) changed(); return result; }
            };
        }
    }
    internal sealed class ProjectAssetRegistration
    {
        private ModWorkspace workspace;
        private ModManifest manifest;
        private string relative;
        internal static ProjectAssetRegistration Prepare(DesktopSession session, string path, int gameIndex)
        {
            var project = session.Project;
            if (project == null || project.IsReadOnly) throw new InvalidOperationException("Open a writable mod project to register saved assets.");
            if (gameIndex >= 0 && project.ProjectKotorVersionIndex >= 0 && gameIndex != project.ProjectKotorVersionIndex) throw new InvalidOperationException("The document and active project target different games.");
            var workspace = project.ResolveModWorkspace(); if (workspace == null) throw new InvalidOperationException("Asset registration requires a project linked to a mod.xml manifest.");
            string manifestPath = Path.GetFullPath(Path.Combine(project.ProjectDirectory, project.Project.ModManifestPath)); session.EnsureWritableOutput(manifestPath);
            var manifest = workspace.LoadManifest(manifestPath); string root = workspace.GetModDirectory(manifest).TrimEnd('\\', '/') + Path.DirectorySeparatorChar;
            string full = Path.GetFullPath(path);
            if (!full.StartsWith(root, StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("Save inside the active mod directory to add it to the project: " + root);
            string relative = full.Substring(root.Length); workspace.GetAssetPath(manifest, relative);
            if (String.Equals(full, project.ProjectFilePath, StringComparison.OrdinalIgnoreCase)) throw new IOException("A resource cannot replace the project file.");
            return new ProjectAssetRegistration { workspace = workspace, manifest = manifest, relative = relative };
        }
        internal void Commit() { workspace.RegisterFile(manifest, relative, "asset"); workspace.SaveManifest(manifest, true); }
    }
}
