// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using Odyssey.Classes.Global.Application;

namespace Odyssey.Classes.Systems.ModuleSystem
{
    /// <summary>Describes an SDK project scaffold. Templates do not claim to create a playable module.</summary>
    public sealed class ProjectTemplate
    {
        /// <summary>Stable template identifier stored in the project XML.</summary>
        public string Id { get; private set; }
        /// <summary>User-visible template name.</summary>
        public string Name { get; private set; }
        /// <summary>Category shown by SDK hosts.</summary>
        public string Category { get; private set; }
        /// <summary>Description of the files and folders this template creates.</summary>
        public string Description { get; private set; }
        /// <summary>Category directory beneath Game/K1 or Game/K2.</summary>
        public string ModType { get; private set; }
        internal string[] Folders { get; private set; }
        internal ProjectTemplate(string id, string name, string category, string description, string type, params string[] folders)
        { Id = id; Name = name; Category = category; Description = description; ModType = type; Folders = folders; }
    }

    /// <summary>A validated creation plan. Inspect its destinations before writing; Create rechecks collisions.</summary>
    public sealed class ProjectCreationPlan
    {
        /// <summary>Resolved project directory beneath the selected Game workspace.</summary>
        public string DirectoryPath { get; internal set; }
        /// <summary>New Odyssey project XML path.</summary>
        public string ProjectFilePath { get; internal set; }
        /// <summary>Associated new or existing mod manifest path.</summary>
        public string ManifestPath { get; internal set; }
        /// <summary>Files to create; existing manifests are intentionally excluded.</summary>
        public ReadOnlyCollection<string> Files { get; internal set; }
        internal ModWorkspace Workspace;
        internal ModManifest Manifest;
        internal clsProject Project;
        internal bool CreateDirectory;
        internal string[] Directories;
        internal Dictionary<string, byte[]> Sources;
    }

    /// <summary>Creates projects and optional source scaffolds inside the SDK Game workspace without replacing existing files.</summary>
    public static class ProjectTemplateService
    {
        private static readonly ProjectTemplate[] templates = {
            new ProjectTemplate("empty", "Empty Odyssey Project", "General", "Project XML and a mod manifest. Add resources using SDK editors or import tools.", "MOD"),
            new ProjectTemplate("mod", "Standard Mod Project", "Game Modification", "A mod workspace with optional Override, Modules, lip-sync and streamed-audio folders. No installed game files are changed.", "MOD", "Override", "Modules", "lips", "StreamMusic", "StreamSounds", "{Voice}"),
            new ProjectTemplate("module", "Module / Area Project", "Module Development", "Folders for module and area development, scripts, models, textures and walkmeshes. Import or create the game resources separately.", "MOD", "Modules", "Areas", "Scripts", "Models", "Textures", "Walkmeshes"),
            new ProjectTemplate("dialogue", "Dialogue and Quest Project", "Content Development", "A workspace for dialogue, journal and supporting script resources.", "MOD", "Dialogues", "Journal", "Scripts"),
            new ProjectTemplate("model-texture", "Model and Texture Project", "Content Development", "A workspace for model and texture source assets.", "MOD", "Models", "Textures"),
            new ProjectTemplate("script", "Script Development Project", "Content Development", "A compilable empty NWScript main function, plus optional Scripts and Include folders.", "MOD", "Scripts", "Include"),
            new ProjectTemplate("resources", "Resource Collection Project", "Resource Development", "An indexed project workspace for resources imported or created with SDK tools.", "MOD", "Resources"),
            new ProjectTemplate("sdk", "SDK Extension Project", "SDK Development", "A C# 4 / .NET Framework 4.8 class library referencing this SDK. Open the generated .csproj in Visual Studio to build it.", "SDK", "Source")
        };

        /// <summary>Returns the built-in template descriptions in display order.</summary>
        public static ReadOnlyCollection<ProjectTemplate> GetTemplates() { return Array.AsReadOnly(templates); }

        /// <summary>Plans project creation without writing. Existing assets/manifests remain intact; conflicting new files are rejected.</summary>
        public static ProjectCreationPlan Plan(ModWorkspace workspace, string templateId, int gameIndex, string author, string name, bool createDirectory, bool createResourceDirectories)
        {
            if (workspace == null) throw new ArgumentNullException("workspace");
            if (gameIndex < 0 || gameIndex > 1) throw new ArgumentException("Select K1 or K2 for the new project.", "gameIndex");
            var template = templates.FirstOrDefault(t => t.Id == templateId);
            if (template == null) throw new ArgumentException("Select a supported project template.", "templateId");
            var manifest = new ModManifest { Game = gameIndex == 0 ? "K1" : "K2", ModType = template.ModType, Author = author, Name = name, Description = template.Description };
            string directory = workspace.GetModDirectory(manifest);
            string projectPath = workspace.GetAssetPath(manifest, name + ".odproj");
            string manifestPath = Path.Combine(directory, ModWorkspace.ManifestFileName);
            if (!createDirectory && !Directory.Exists(directory)) throw new DirectoryNotFoundException("The project directory does not exist. Enable Create project directory, or use an existing mod folder: " + directory);
            if (File.Exists(manifestPath)) workspace.LoadManifest(manifestPath); // Identity and containment must match the chosen directory.
            var project = new clsProject(name, gameIndex) { Author = author, TemplateId = template.Id, ModManifestPath = ModWorkspace.ManifestFileName };
            var sources = new Dictionary<string, byte[]>();
            if (template.Id == "script")
                sources.Add(createResourceDirectories ? "Scripts/main.nss" : "main.nss", Encoding.UTF8.GetBytes("// Created by Odyssey SDK.\r\nvoid main()\r\n{\r\n}\r\n"));
            if (template.Id == "sdk")
            {
                string source = createResourceDirectories ? "Source/Extension.cs" : "Extension.cs";
                sources.Add(source, Encoding.UTF8.GetBytes("using Odyssey.Classes.Global.Application;\r\n\r\nnamespace OdysseyExtension\r\n{\r\n    public static class Extension\r\n    {\r\n        public static string Describe(OdysseyContext context)\r\n        {\r\n            return context.GetGame(" + gameIndex + ").GameName;\r\n        }\r\n    }\r\n}\r\n"));
                string assembly = "OdysseyExtension." + author + "." + name;
                sources.Add(assembly + ".csproj", CreateExtensionProject(assembly, source));
            }
            var files = new List<string> { projectPath };
            files.AddRange(sources.Keys.Select(p => workspace.GetAssetPath(manifest, p)));
            if (!File.Exists(manifestPath)) files.Add(manifestPath);
            foreach (string path in files) if (File.Exists(path) || Directory.Exists(path)) throw new IOException("Project creation would replace an existing path: " + path);
            return new ProjectCreationPlan {
                Workspace = workspace, Manifest = manifest, Project = project, CreateDirectory = createDirectory,
                DirectoryPath = directory, ProjectFilePath = projectPath, ManifestPath = manifestPath,
                Files = files.AsReadOnly(), Sources = sources,
                Directories = createResourceDirectories ? template.Folders.Select(p => workspace.GetAssetPath(manifest, p.Replace("{Voice}", gameIndex == 0 ? "StreamWaves" : "StreamVoice"))).ToArray() : new string[0]
            };
        }

        /// <summary>Creates a planned project. Refuses overwrites and rolls back only files/empty directories created by this operation on failure.</summary>
        public static clsProjectManager Create(ProjectCreationPlan plan)
        {
            if (plan == null) throw new ArgumentNullException("plan");
            // Resolve again to catch changed links or destination races after preview.
            if (plan.Workspace.GetModDirectory(plan.Manifest) != plan.DirectoryPath) throw new InvalidDataException("The project destination changed.");
            if (!plan.CreateDirectory && !Directory.Exists(plan.DirectoryPath)) throw new DirectoryNotFoundException(plan.DirectoryPath);
            foreach (string file in plan.Files) if (File.Exists(file) || Directory.Exists(file)) throw new IOException("Project creation would replace an existing path: " + file);
            var createdFiles = new List<string>(); var createdDirectories = new List<string>();
            try
            {
                EnsureDirectory(Path.Combine(plan.Workspace.RootDirectory, "K1"), createdDirectories);
                EnsureDirectory(Path.Combine(plan.Workspace.RootDirectory, "K2"), createdDirectories);
                EnsureDirectory(plan.DirectoryPath, createdDirectories);
                foreach (string directory in plan.Directories) EnsureDirectory(directory, createdDirectories);
                foreach (var source in plan.Sources)
                {
                    string path = plan.Workspace.GetAssetPath(plan.Manifest, source.Key);
                    EnsureDirectory(Path.GetDirectoryName(path), createdDirectories);
                    using (var stream = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                    { createdFiles.Add(path); stream.Write(source.Value, 0, source.Value.Length); }
                }
                if (plan.Files.Contains(plan.ManifestPath)) { plan.Workspace.SaveManifest(plan.Manifest, false); createdFiles.Add(plan.ManifestPath); }
                else plan.Workspace.LoadManifest(plan.ManifestPath);
                clsProjectManager.WriteProjectFile(plan.ProjectFilePath, plan.Project, false); createdFiles.Add(plan.ProjectFilePath);
                return new clsProjectManager(plan.ProjectFilePath);
            }
            catch (Exception failure)
            {
                var cleanupErrors = new List<Exception>();
                foreach (string file in createdFiles.AsEnumerable().Reverse())
                    try { File.Delete(file); } catch (Exception error) { cleanupErrors.Add(error); }
                foreach (string directory in createdDirectories.AsEnumerable().Reverse())
                    try { if (!Directory.EnumerateFileSystemEntries(directory).Any()) Directory.Delete(directory, false); }
                    catch (Exception error) { cleanupErrors.Add(error); }
                if (cleanupErrors.Count > 0) { cleanupErrors.Insert(0, failure); throw new AggregateException("Project creation failed; some newly created files or folders could not be removed.", cleanupErrors); }
                throw;
            }
        }

        private static void EnsureDirectory(string path, List<string> created)
        {
            if (Directory.Exists(path)) return;
            string parent = Path.GetDirectoryName(path);
            if (!String.IsNullOrEmpty(parent) && parent != path) EnsureDirectory(parent, created);
            Directory.CreateDirectory(path); created.Add(path);
        }

        private static byte[] CreateExtensionProject(string assembly, string source)
        {
            const string ns = "http://schemas.microsoft.com/developer/msbuild/2003";
            using (var stream = new MemoryStream())
            {
                using (var writer = XmlWriter.Create(stream, new XmlWriterSettings { Indent = true, Encoding = new UTF8Encoding(false) }))
                {
                    writer.WriteStartElement("Project", ns); writer.WriteAttributeString("ToolsVersion", "15.0");
                    writer.WriteStartElement("Import", ns); writer.WriteAttributeString("Project", @"$(MSBuildExtensionsPath)\$(MSBuildToolsVersion)\Microsoft.Common.props"); writer.WriteEndElement();
                    writer.WriteStartElement("PropertyGroup", ns);
                    writer.WriteStartElement("Configuration", ns); writer.WriteAttributeString("Condition", "'$(Configuration)' == ''"); writer.WriteString("Debug"); writer.WriteEndElement();
                    writer.WriteElementString("ProjectGuid", ns, "{" + Guid.NewGuid().ToString().ToUpperInvariant() + "}");
                    writer.WriteElementString("OutputType", ns, "Library"); writer.WriteElementString("AssemblyName", ns, assembly);
                    writer.WriteElementString("TargetFrameworkVersion", ns, "v4.8"); writer.WriteElementString("LangVersion", ns, "4");
                    writer.WriteElementString("PlatformTarget", ns, IntPtr.Size == 8 ? "x64" : "x86");
                    writer.WriteStartElement("OutputPath", ns); writer.WriteAttributeString("Condition", "'$(OutputPath)' == ''"); writer.WriteString(@"Build\$(Platform)\$(Configuration)\"); writer.WriteEndElement();
                    writer.WriteEndElement(); writer.WriteStartElement("ItemGroup", ns);
                    writer.WriteStartElement("Reference", ns); writer.WriteAttributeString("Include", "System"); writer.WriteEndElement();
                    writer.WriteStartElement("Reference", ns); writer.WriteAttributeString("Include", "Odyssey");
                    writer.WriteElementString("HintPath", ns, typeof(clsMain).Assembly.Location); writer.WriteElementString("Private", ns, "False"); writer.WriteEndElement();
                    writer.WriteStartElement("Compile", ns); writer.WriteAttributeString("Include", source.Replace('/', '\\')); writer.WriteEndElement();
                    writer.WriteEndElement(); writer.WriteStartElement("Import", ns); writer.WriteAttributeString("Project", @"$(MSBuildToolsPath)\Microsoft.CSharp.targets"); writer.WriteEndElement(); writer.WriteEndElement();
                }
                return stream.ToArray();
            }
        }
    }
}
