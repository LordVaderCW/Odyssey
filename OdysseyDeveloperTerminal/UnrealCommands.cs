// Odyssey SDK: UnrealCommands.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Script.Serialization;
using Odyssey.Classes.Global.Settings;
using Odyssey.Classes.Systems.ModelSystem.ASCII;
using Odyssey.Classes.Systems.ModelSystem.Export;
using Odyssey.Classes.Systems.Texture;

namespace OdysseyDeveloperTerminal
{
    // Uses the same C# SDK as the Unreal adapter. No Unreal process is started here.
    /// <summary>Provides unreal commands functionality in the OdysseyDeveloperTerminal namespace.</summary>
    internal sealed class UnrealCommands
    {
        /// <summary>Stores the session.</summary>
        private readonly DemoSession session;
        /// <summary>Stores the workspace.</summary>
        private string workspace;
        /// <summary>Stores the required package files.</summary>
        private static readonly string[] RequiredPackageFiles = {
            "OdysseySDK.uplugin", "Binaries/Win64/UnrealEditor-OdysseySDK.dll",
            "Binaries/Win64/UnrealEditor-OdysseySDKEditor.dll",
            "Binaries/ThirdParty/Odyssey/OdysseyDeveloperTerminal.exe",
            "Binaries/ThirdParty/Odyssey/Odyssey.dll",
            "Binaries/ThirdParty/Odyssey/fmodcl.dll", "Binaries/ThirdParty/Odyssey/fmodex.dll"
        };

        /// <summary>Initializes a new instance of <c>UnrealCommands</c>.</summary>
        /// <param name="session">The session value.</param>
        internal UnrealCommands(DemoSession session)
        {
            this.session = session;
            workspace = FindWorkspace(AppDomain.CurrentDomain.BaseDirectory) ?? FindWorkspace(Environment.CurrentDirectory);
        }

        /// <summary>Executes the current object.</summary>
        /// <param name="args">The args value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: Select the directory containing Odyssey.sln and Unreal/OdysseySDK.; Unknown Unreal command. Type &apos;help unreal&apos;..</exception>
        internal void Execute(string[] args)
        {
            string action = args.Length == 1 ? "status" : args[1].ToLowerInvariant();
            switch (action)
            {
                case "games-json":
                    Count(args, 2, 2, "unreal games-json");
                    DiscoverGames(); break;
                case "catalog": case "catalog-json":
                    Count(args, 4, 5, "unreal catalog <model|texture> <filter> [offset]");
                    UnrealAssetCommands.Browse(session, args[2], args[3], args.Length == 5 ? Int32.Parse(args[4]) : 0, action == "catalog-json"); break;
                case "asset":
                    Count(args, 5, 5, "unreal asset <resource> <model|texture> <new-output.gltf|png>");
                    UnrealAssetCommands.Export(session, args[2], args[3], args[4]); break;
                case "status": Count(args, 1, 2, "unreal status"); Status(); break;
                case "workspace":
                    Count(args, 3, 3, "unreal workspace <Odyssey-solution-directory>");
                    string candidate = Path.GetFullPath(args[2]);
                    if (!IsWorkspace(candidate)) throw new ArgumentException("Select the directory containing Odyssey.sln and Unreal/OdysseySDK.");
                    workspace = candidate; TerminalOutput.Success("Workspace selected for this session."); Status(); break;
                case "plugin": Count(args, 2, 3, "unreal plugin [plugin-directory]"); Plugin(args.Length == 3 ? args[2] : DefaultPlugin()); break;
                case "project": Count(args, 3, 3, "unreal project <file.uproject>"); Project(args[2]); break;
                case "install": Count(args, 3, 4, "unreal install <file.uproject> [built-plugin-directory]"); Install(args[2], args.Length == 4 ? args[3] : DefaultPlugin()); break;
                case "blueprints": Count(args, 2, 2, "unreal blueprints"); Blueprints(); break;
                case "workflow": Count(args, 2, 2, "unreal workflow"); Workflow(); break;
                case "texture": Count(args, 4, 4, "unreal texture <input-texture> <new-output.png>"); Texture(args[2], args[3]); break;
                case "model": Count(args, 4, 4, "unreal model <input-ascii-model> <new-output.gltf>"); Model(args[2], args[3]); break;
                default: throw new ArgumentException("Unknown Unreal command. Type 'help unreal'.");
            }
        }

        /// <summary>Returns SDK-discovered installations without changing the active game or saved settings.</summary>
        private static void DiscoverGames()
        {
            Console.WriteLine(new JavaScriptSerializer().Serialize(new {
                schema = 1,
                kotor1 = clsPathManager.DetectKotor1Path() ?? String.Empty,
                kotor2 = clsPathManager.DetectKotor2Path() ?? String.Empty
            }));
        }

        /// <summary>Performs the count operation.</summary>
        /// <param name="args">The args value.</param>
        /// <param name="min">The min value.</param>
        /// <param name="max">The max value.</param>
        /// <param name="usage">The usage value.</param>
        /// <exception cref="ArgumentException">An explicit validation or operation check in this member fails.</exception>
        private static void Count(string[] args, int min, int max, string usage)
        { if (args.Length < min || args.Length > max) throw new ArgumentException("Usage: " + usage); }

        /// <summary>Evaluates the IsWorkspace predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <returns>The value of <c>File.Exists(Path.Combine(path, "Odyssey.sln")) &amp;&amp; File.Exists(Path.Combine(path, "Unreal/OdysseySDK/OdysseySDK.uplugin"))</c>.</returns>
        private static bool IsWorkspace(string path)
        { return File.Exists(Path.Combine(path, "Odyssey.sln")) && File.Exists(Path.Combine(path, "Unreal/OdysseySDK/OdysseySDK.uplugin")); }

        /// <summary>Finds workspace.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static string FindWorkspace(string path)
        {
            for (DirectoryInfo directory = new DirectoryInfo(path); directory != null; directory = directory.Parent)
                if (IsWorkspace(directory.FullName)) return directory.FullName;
            return null;
        }

        /// <summary>Performs the default plugin operation.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="InvalidOperationException">An explicit check fails: Select a workspace with &apos;unreal workspace &lt;directory&gt;&apos;, or supply the built plugin directory..</exception>
        private string DefaultPlugin()
        {
            if (workspace != null) return Path.Combine(workspace, "Build/Unreal/OdysseySDK");
            for (DirectoryInfo directory = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory); directory != null; directory = directory.Parent)
                if (File.Exists(Path.Combine(directory.FullName, "OdysseySDK.uplugin"))) return directory.FullName;
            throw new InvalidOperationException("Select a workspace with 'unreal workspace <directory>', or supply the built plugin directory.");
        }

        /// <summary>Performs the status operation.</summary>
        private void Status()
        {
            TerminalOutput.Table(new[] { "Component", "Details" }, new[] {
                new[] { "Unreal target", "UE 5.6 / Windows 64-bit" },
                new[] { "This terminal", (IntPtr.Size * 8) + "-bit / .NET Framework 4.8" },
                new[] { "Plugin SDK host", "Separate x86 terminal process; FMOD playback stays 32-bit" },
                new[] { "Workspace", workspace ?? "Not selected" }
            });
            if (workspace == null) TerminalOutput.Note("Use unreal workspace <directory> to locate the plugin build and scripts.");
            else
            {
                string package = DefaultPlugin();
                TerminalOutput.KeyValue("Plugin package", package);
                if (File.Exists(Path.Combine(package, "OdysseySDK.uplugin"))) Plugin(package);
                else TerminalOutput.Warning("No packaged plugin found. Use unreal workflow for build instructions.");
            }
            TerminalOutput.Note("Use unreal blueprints for node examples, or unreal texture / unreal model to prepare files for import.");
        }

        /// <summary>Reads descriptor.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="extension">The extension value.</param>
        /// <returns>The value of <c>data</c>.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: The descriptor exceeds 4 MiB.; The descriptor must contain a JSON object..</exception>
        private static Dictionary<string, object> ReadDescriptor(string path, string extension)
        {
            if (!String.Equals(Path.GetExtension(path), extension, StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Expected a " + extension + " file.");
            if (new FileInfo(path).Length > 4 * 1024 * 1024) throw new ArgumentException("The descriptor exceeds 4 MiB.");
            var data = new JavaScriptSerializer { MaxJsonLength = 4 * 1024 * 1024 }.DeserializeObject(File.ReadAllText(path)) as Dictionary<string, object>;
            if (data == null) throw new ArgumentException("The descriptor must contain a JSON object.");
            return data;
        }

        /// <summary>Performs the field operation.</summary>
        /// <param name="data">The data value.</param>
        /// <param name="name">The name value.</param>
        /// <returns>The value of <c>data.TryGetValue(name, out value) &amp;&amp; value != null ? Convert.ToString(value) : &quot;Not specified&quot;</c>.</returns>
        private static string Field(Dictionary<string, object> data, string name)
        { object value; return data.TryGetValue(name, out value) && value != null ? Convert.ToString(value) : "Not specified"; }

        /// <summary>Performs the missing files operation.</summary>
        /// <param name="plugin">The plugin value.</param>
        /// <returns>The value of <c>RequiredPackageFiles.Where(file =&gt; !File.Exists(Path.Combine(plugin, file))).ToArray()</c>.</returns>
        private static string[] MissingFiles(string plugin)
        { return RequiredPackageFiles.Where(file => !File.Exists(Path.Combine(plugin, file))).ToArray(); }

        /// <summary>Performs the plugin operation.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        private void Plugin(string path)
        {
            string plugin = Path.GetFullPath(path);
            var descriptor = ReadDescriptor(Path.Combine(plugin, "OdysseySDK.uplugin"), ".uplugin");
            TerminalOutput.KeyValue("Plugin", Field(descriptor, "FriendlyName"));
            TerminalOutput.KeyValue("Version", Field(descriptor, "VersionName"));
            TerminalOutput.KeyValue("Engine", Field(descriptor, "EngineVersion"));
            TerminalOutput.KeyValue("Directory", plugin);
            string[] missing = MissingFiles(plugin);
            if (missing.Length == 0) TerminalOutput.Success("Editor modules and SDK host files are present.");
            else foreach (string file in missing) TerminalOutput.Warning("Missing: " + file);
            TerminalOutput.Note("File presence does not verify that binaries match the current source. Rebuild after source changes.");
        }

        /// <summary>Performs the project operation.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        private static void Project(string path)
        {
            string project = Path.GetFullPath(path);
            var descriptor = ReadDescriptor(project, ".uproject");
            TerminalOutput.KeyValue("Project", Path.GetFileNameWithoutExtension(project));
            TerminalOutput.KeyValue("Engine association", Field(descriptor, "EngineAssociation"));
            TerminalOutput.KeyValue("File", project);
            string plugin = Path.Combine(Path.GetDirectoryName(project), "Plugins/OdysseySDK");
            TerminalOutput.KeyValue("Project-local Odyssey plugin", File.Exists(Path.Combine(plugin, "OdysseySDK.uplugin")) ? plugin : "Not found");
            object entries;
            bool found = false;
            if (descriptor.TryGetValue("Plugins", out entries) && entries is object[])
                foreach (var item in ((object[])entries).OfType<Dictionary<string, object>>())
                    if (String.Equals(Field(item, "Name"), "OdysseySDK", StringComparison.OrdinalIgnoreCase))
                    { TerminalOutput.KeyValue("Odyssey enabled in descriptor", Field(item, "Enabled")); found = true; }
            if (!found) TerminalOutput.Note("No explicit OdysseySDK entry. Check Edit > Plugins in Unreal; engine-wide or additional plugin paths may also provide it.");
        }

        /// <summary>Performs the reject link operation.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <exception cref="IOException">An explicit validation or operation check in this member fails.</exception>
        private static void RejectLink(string path)
        {
            if ((File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0)
                throw new IOException("Plugin installation does not follow links or junctions: " + path);
        }

        /// <summary>Copies tree.</summary>
        /// <param name="source">The source value.</param>
        /// <param name="destination">The destination value.</param>
        private static void CopyTree(string source, string destination)
        {
            RejectLink(source);
            Directory.CreateDirectory(destination);
            foreach (string file in Directory.GetFiles(source))
            { RejectLink(file); File.Copy(file, Path.Combine(destination, Path.GetFileName(file)), false); }
            foreach (string directory in Directory.GetDirectories(source))
                CopyTree(directory, Path.Combine(destination, Path.GetFileName(directory)));
        }

        /// <summary>Installs the current object.</summary>
        /// <param name="projectPath">The project path value.</param>
        /// <param name="pluginPath">The plugin path value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: The destination cannot be inside the source plugin..</exception>
        /// <exception cref="InvalidOperationException">An explicit validation or operation check in this member fails.</exception>
        /// <exception cref="IOException">An explicit check fails: Unexpected plugin installation path.; Installation staging path already exists..</exception>
        private static void Install(string projectPath, string pluginPath)
        {
            string project = Path.GetFullPath(projectPath), source = Path.GetFullPath(pluginPath);
            var descriptor = ReadDescriptor(project, ".uproject");
            string engine = Field(descriptor, "EngineAssociation");
            if (engine.Length > 1 && Char.IsDigit(engine[0]) && engine[1] == '.' && engine != "5.6" && !engine.StartsWith("5.6.", StringComparison.Ordinal))
                throw new ArgumentException("This plugin targets UE 5.6. The selected project specifies " + engine + ".");
            ReadDescriptor(Path.Combine(source, "OdysseySDK.uplugin"), ".uplugin");
            string[] missing = MissingFiles(source);
            if (missing.Length != 0) throw new InvalidOperationException("Build the plugin first. Missing: " + String.Join(", ", missing));
            string projectDirectory = Path.GetDirectoryName(project);
            string plugins = Path.GetFullPath(Path.Combine(projectDirectory, "Plugins"));
            string destination = Path.GetFullPath(Path.Combine(plugins, "OdysseySDK"));
            if (File.Exists(destination) || Directory.Exists(destination)) throw new IOException("The destination already exists; no files were replaced: " + destination);
            if (destination.StartsWith(source.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("The destination cannot be inside the source plugin.");
            RejectLink(projectDirectory);
            if (Directory.Exists(plugins)) RejectLink(plugins);
            Directory.CreateDirectory(plugins);
            string temporary = Path.GetFullPath(Path.Combine(plugins, ".odyssey-install-" + Guid.NewGuid().ToString("N")));
            // Both the publish path and the owned staging directory must remain direct children of Plugins.
            if (Path.GetDirectoryName(temporary) != plugins || Path.GetDirectoryName(destination) != plugins)
                throw new IOException("Unexpected plugin installation path.");
            if (Directory.Exists(temporary) || File.Exists(temporary)) throw new IOException("Installation staging path already exists.");
            try { CopyTree(source, temporary); Directory.Move(temporary, destination); }
            finally { if (Directory.Exists(temporary)) Directory.Delete(temporary, true); }
            TerminalOutput.Success("Installed plugin files: " + destination);
            TerminalOutput.Note("The project descriptor was not changed. Enable Odyssey SDK in Edit > Plugins, restart Unreal, then open Tools > Odyssey SDK.");
            TerminalOutput.Note("The installed binaries are copies of the selected package. Rebuild the package first when source files have changed.");
        }

        /// <summary>Performs the texture operation.</summary>
        /// <param name="source">The source value.</param>
        /// <param name="destination">The destination value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: Use a new .png output file..</exception>
        private void Texture(string source, string destination)
        {
            if (!String.Equals(Path.GetExtension(destination), ".png", StringComparison.OrdinalIgnoreCase)) throw new ArgumentException("Use a new .png output file.");
            var image = new clsImageSystem();
            image.LoadImageFile(source);
            using (var bitmap = image.CreateBitmap())
            using (var stream = new MemoryStream())
            { bitmap.Save(stream, System.Drawing.Imaging.ImageFormat.Png); session.SaveBytes(destination, stream.ToArray()); }
            TerminalOutput.Success("Texture decoded through Odyssey.");
            TerminalOutput.Note("Import the PNG in Unreal's Content Browser, or use Import texture in Tools > Odyssey SDK. Materials and TXI settings are not generated.");
        }

        /// <summary>Performs the model operation.</summary>
        /// <param name="source">The source value.</param>
        /// <param name="destination">The destination value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: Use a new .gltf output file..</exception>
        private void Model(string source, string destination)
        {
            if (!String.Equals(Path.GetExtension(destination), ".gltf", StringComparison.OrdinalIgnoreCase)) throw new ArgumentException("Use a new .gltf output file.");
            var model = AsciiModel.Read(source);
            model.Validate();
            session.SaveText(destination, new clsGLTFExporter().Export(model));
            foreach (string warning in model.Warnings) TerminalOutput.Warning(warning);
            TerminalOutput.Note("Import the glTF file using Unreal's glTF/Interchange importer. Review scale, materials and animation support after import. Input must be an ASCII model.");
        }

        /// <summary>Performs the blueprints operation.</summary>
        private static void Blueprints()
        {
            TerminalOutput.Table(new[] { "Node", "Purpose" }, new[] {
                new[] { "Configure Odyssey Game", "Select KotOR or KotOR II and its installation directory" },
                new[] { "Execute Odyssey Command", "Run a terminal command asynchronously" },
                new[] { "Reset Odyssey Session", "Discard in-memory edits and configured paths" }
            });
            TerminalOutput.Line("Example: BeginPlay -> Configure Odyssey Game -> Completed -> Execute Odyssey Command");
            TerminalOutput.Line("Command: resource list appearance 5");
            TerminalOutput.Line("Completed -> Print String(Result.Output); Failed -> Print String(Result.Error)");
            TerminalOutput.Note("Search the Odyssey category. The editor panel and Blueprint callers share one session. Chain dependent commands from Completed.");
            TerminalOutput.Note("Get Engine Subsystem > Odyssey Subsystem provides Disconnect and Quote Argument for paths containing spaces.");
        }

        /// <summary>Performs the workflow operation.</summary>
        private void Workflow()
        {
            string build = workspace == null ? ".\\Unreal\\BuildPlugin.ps1" : Path.Combine(workspace, "Unreal/BuildPlugin.ps1");
            string test = workspace == null ? ".\\Unreal\\TestPlugin.ps1" : Path.Combine(workspace, "Unreal/TestPlugin.ps1");
            TerminalOutput.Line("1. Close Unreal and this terminal, then build from a separate PowerShell window:");
            TerminalOutput.Line("   & '" + build.Replace("'", "''") + "' -EngineDirectory '<UE 5.6 directory>'");
            TerminalOutput.Line("2. Reopen the terminal and install: unreal install \"<project.uproject>\"");
            TerminalOutput.Line("3. Enable Odyssey SDK in Unreal's Plugins window, restart, then open Tools > Odyssey SDK.");
            TerminalOutput.Line("4. Optional tests, in a separate PowerShell window:");
            TerminalOutput.Line("   & '" + test.Replace("'", "''") + "' -EngineDirectory '<UE 5.6 directory>'");
            TerminalOutput.Note("These are instructions only. This command does not build, launch Unreal, or run tests. The plugin build stages its x86 host for FMOD playback.");
        }
    }
}
