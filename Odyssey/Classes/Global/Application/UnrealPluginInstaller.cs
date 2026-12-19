// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Web.Script.Serialization;

namespace Odyssey.Classes.Global.Application
{
    /// <summary>Installs a built Odyssey Unreal plugin into a new project-local directory.</summary>
    public static class UnrealPluginInstaller
    {
        private static readonly string[] requiredFiles = {
            "OdysseySDK.uplugin", "Binaries/Win64/UnrealEditor-OdysseySDK.dll",
            "Binaries/Win64/UnrealEditor-OdysseySDKEditor.dll",
            "Binaries/ThirdParty/Odyssey/OdysseyDeveloperTerminal.exe",
            "Binaries/ThirdParty/Odyssey/Odyssey.dll",
            "Binaries/ThirdParty/Odyssey/fmodcl.dll", "Binaries/ThirdParty/Odyssey/fmodex.dll"
        };

        /// <summary>Lists missing native modules and managed host dependencies in a package.</summary>
        public static string[] MissingPackageFiles(string package)
        {
            var missing = new List<string>();
            foreach (string file in requiredFiles) if (!File.Exists(Path.Combine(package, file))) missing.Add(file);
            return missing.ToArray();
        }

        /// <summary>Finds a complete packaged plugin beside the application or in its build workspace.</summary>
        public static string FindPackage(string applicationDirectory)
        {
            for (var directory = new DirectoryInfo(applicationDirectory); directory != null; directory = directory.Parent)
                foreach (string relative in new[] { "Plugins/OdysseySDK", "Unreal/FacePreviewPackage", "Unreal/OdysseySDK", "Build/Unreal/FacePreviewPackage", "Build/Unreal/OdysseySDK" })
                {
                    string candidate = Path.Combine(directory.FullName, relative);
                    if (Directory.Exists(candidate) && MissingPackageFiles(candidate).Length == 0) return candidate;
                }
            return "";
        }

        /// <summary>Validates the selected UE 5.6 project and returns its project-local plugin directory.</summary>
        public static string Destination(string projectPath)
        {
            string project = Path.GetFullPath(projectPath);
            if (!String.Equals(Path.GetExtension(project), ".uproject", StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Choose an Unreal .uproject file.");
            var descriptor = ReadDescriptor(project);
            object value;
            string engine = descriptor.TryGetValue("EngineAssociation", out value) ? Convert.ToString(value) : "";
            if (engine.Length > 1 && Char.IsDigit(engine[0]) && engine[1] == '.' && engine != "5.6" && !engine.StartsWith("5.6.", StringComparison.Ordinal))
                throw new ArgumentException("This plugin targets UE 5.6. The selected project specifies " + engine + ".");
            return Path.Combine(Path.GetDirectoryName(project), "Plugins/OdysseySDK");
        }

        /// <summary>Copies through a private staging directory, then publishes the complete plugin without replacing an existing installation.</summary>
        /// <param name="projectPath">Existing UE 5.6 project; its descriptor is preserved.</param>
        /// <param name="packagePath">Built plugin directory containing native modules and the managed SDK host.</param>
        /// <param name="cancellation">Cancels copying before publication and removes temporary files.</param>
        /// <param name="progress">Optional worker-thread notification for each copied file.</param>
        /// <returns>The installed project-local plugin directory.</returns>
        public static string Install(string projectPath, string packagePath, CancellationToken cancellation, Action<string> progress)
        {
            string destination = Destination(projectPath), source = Path.GetFullPath(packagePath);
            ReadDescriptor(Path.Combine(source, "OdysseySDK.uplugin"));
            string[] missing = MissingPackageFiles(source);
            if (missing.Length != 0) throw new InvalidOperationException("Build the plugin first. Missing: " + String.Join(", ", missing));
            if (File.Exists(destination) || Directory.Exists(destination)) throw new IOException("The destination already exists; no files were replaced: " + destination);
            if (destination.StartsWith(source.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("The destination cannot be inside the source plugin.");
            string plugins = Path.GetDirectoryName(destination), projectDirectory = Path.GetDirectoryName(plugins);
            RejectLink(projectDirectory);
            if (Directory.Exists(plugins)) RejectLink(plugins);
            cancellation.ThrowIfCancellationRequested();
            Directory.CreateDirectory(plugins);
            string temporary = Path.Combine(plugins, ".odyssey-install-" + Guid.NewGuid().ToString("N"));
            if (Path.GetDirectoryName(temporary) != plugins || Path.GetDirectoryName(destination) != plugins || Directory.Exists(temporary) || File.Exists(temporary))
                throw new IOException("Unexpected plugin installation staging path.");
            try
            {
                CopyTree(source, temporary, true, cancellation, progress);
                cancellation.ThrowIfCancellationRequested();
                Directory.Move(temporary, destination);
                return destination;
            }
            finally { if (Directory.Exists(temporary)) Directory.Delete(temporary, true); }
        }

        private static Dictionary<string, object> ReadDescriptor(string path)
        {
            if (!File.Exists(path)) throw new FileNotFoundException("Descriptor not found.", path);
            if (new FileInfo(path).Length > 4 * 1024 * 1024) throw new FormatException("Descriptor exceeds the supported size.");
            var result = new JavaScriptSerializer { MaxJsonLength = 4 * 1024 * 1024 }.DeserializeObject(File.ReadAllText(path)) as Dictionary<string, object>;
            if (result == null) throw new FormatException("The descriptor must contain a JSON object.");
            return result;
        }
        private static void RejectLink(string path)
        {
            if ((File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0)
                throw new IOException("Plugin installation does not follow links or junctions: " + path);
        }
        private static void CopyTree(string source, string destination, bool root, CancellationToken cancellation, Action<string> progress)
        {
            cancellation.ThrowIfCancellationRequested();RejectLink(source);Directory.CreateDirectory(destination);
            byte[] buffer = new byte[81920];
            foreach (string file in Directory.GetFiles(source))
            {
                cancellation.ThrowIfCancellationRequested();RejectLink(file);
                if (progress != null) progress(Path.GetFileName(file));
                using (var input = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.Read))
                using (var output = new FileStream(Path.Combine(destination, Path.GetFileName(file)), FileMode.CreateNew, FileAccess.Write, FileShare.None))
                {
                    int read;
                    while ((read = input.Read(buffer, 0, buffer.Length)) != 0) { cancellation.ThrowIfCancellationRequested();output.Write(buffer, 0, read); }
                }
            }
            foreach (string directory in Directory.GetDirectories(source))
            {
                string name = Path.GetFileName(directory);
                if (root && (String.Equals(name,"HostProject",StringComparison.OrdinalIgnoreCase) || String.Equals(name,"Intermediate",StringComparison.OrdinalIgnoreCase) || String.Equals(name,"Saved",StringComparison.OrdinalIgnoreCase) || name == ".vs" || name == ".git")) continue;
                CopyTree(directory, Path.Combine(destination, name), false, cancellation, progress);
            }
        }
    }
}
