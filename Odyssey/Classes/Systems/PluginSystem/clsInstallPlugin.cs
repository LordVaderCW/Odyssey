// Odyssey SDK: clsInstallPlugin.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.IO;
using System.Xml;
using System.Text;
using System.Diagnostics;
using System.Collections.Generic;

namespace Odyssey.Classes.Systems.PluginSystem
{
    /// <summary>
    /// Installs external Odyssey plugins using dedicated or
    /// manifest-based installation profiles.
    /// </summary>
    public class clsInstallPlugin
    {
        #region Events

        /// <summary>Notifies subscribers about the progress changed.</summary>
        public event EventHandler<clsPluginProgressEventArgs>
            ProgressChanged;

        #endregion

        #region Properties

        /// <summary>Gets or sets the archive extractor path.</summary>
        public string ArchiveExtractorPath
        {
            get;
            set;
        }

        /// <summary>Gets or sets the extraction timeout milliseconds.</summary>
        public int ExtractionTimeoutMilliseconds
        {
            get;
            set;
        }

        /// <summary>Gets or sets the overwrite existing plugin.</summary>
        public bool OverwriteExistingPlugin
        {
            get;
            set;
        }

        /// <summary>Gets or sets the delete package after installation.</summary>
        public bool DeletePackageAfterInstallation
        {
            get;
            set;
        }

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>clsInstallPlugin</c>.</summary>
        public clsInstallPlugin()
        {
            ArchiveExtractorPath = "";

            ExtractionTimeoutMilliseconds = 300000;

            OverwriteExistingPlugin = true;

            DeletePackageAfterInstallation = false;
        }

        #endregion

        #region Plugin Installation Profiles

        /// <summary>Installs plugin.</summary>
        /// <param name="plugin">The plugin value.</param>
        /// <param name="packagePath">The package path value.</param>
        /// <param name="pluginsRoot">The plugins root value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: plugin.</exception>
        public string InstallPlugin(
            clsPluginDefinition plugin,
            string packagePath,
            string pluginsRoot)
        {
            if (plugin == null)
            {
                throw new ArgumentNullException("plugin");
            }

            if (MatchesPlugin(
                plugin,
                "ncsdecomp",
                "DeNCS"))
            {
                return InstallDeNCS(
                    packagePath,
                    pluginsRoot,
                    plugin.Version);
            }

            if (MatchesPlugin(
                plugin,
                "mdlops",
                "MDLOps"))
            {
                return InstallMDLOps(
                    packagePath,
                    pluginsRoot,
                    plugin.Version);
            }

            return InstallGenericPlugin(
                plugin,
                packagePath,
                pluginsRoot);
        }

        /// <summary>Installs de ncs.</summary>
        /// <param name="packagePath">The package path value.</param>
        /// <param name="pluginsRoot">The plugins root value.</param>
        /// <returns>The value of <c>InstallDeNCS( packagePath, pluginsRoot, &quot;1.0.2&quot;)</c>.</returns>
        public string InstallDeNCS(
            string packagePath,
            string pluginsRoot)
        {
            return InstallDeNCS(
                packagePath,
                pluginsRoot,
                "1.0.2");
        }

        /// <summary>Installs de ncs.</summary>
        /// <param name="packagePath">The package path value.</param>
        /// <param name="pluginsRoot">The plugins root value.</param>
        /// <param name="version">The version value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="DirectoryNotFoundException">An explicit check fails: The NCSDecompCLI payload was not found..</exception>
        public string InstallDeNCS(
            string packagePath,
            string pluginsRoot,
            string version)
        {
            if (String.IsNullOrWhiteSpace(version))
            {
                version = "1.0.2";
            }

            return InstallProfile(
                packagePath,
                pluginsRoot,
                "DeNCS",
                delegate(string extractedRoot, string stagingRoot)
                {
                    ReportProgress(
                        "Locating NCSDecompCLI payload.",
                        70);

                    string payloadRoot = FindDirectory(
                        extractedRoot,
                        "NCSDecompCLI");

                    if (String.IsNullOrEmpty(payloadRoot))
                    {
                        payloadRoot = FindFileRoot(
                            extractedRoot,
                            "NCSDecompCLI.exe");
                    }

                    if (String.IsNullOrEmpty(payloadRoot))
                    {
                        throw new DirectoryNotFoundException(
                            "The NCSDecompCLI payload was not found.");
                    }

                    ReportProgress(
                        "Copying DeNCS plugin files.",
                        82);

                    CopyDirectoryContents(
                        payloadRoot,
                        stagingRoot,
                        true);

                    ReportProgress(
                        "Generating DeNCS plugin manifest.",
                        90);

                    WriteDeNCSPluginXml(
                        stagingRoot,
                        version);

                    WriteDeNCSCommandIni(stagingRoot);
                });
        }

        /// <summary>Installs mdl ops.</summary>
        /// <param name="packagePath">The package path value.</param>
        /// <param name="pluginsRoot">The plugins root value.</param>
        /// <returns>The value of <c>InstallMDLOps( packagePath, pluginsRoot, &quot;1.0.2&quot;)</c>.</returns>
        public string InstallMDLOps(
            string packagePath,
            string pluginsRoot)
        {
            return InstallMDLOps(
                packagePath,
                pluginsRoot,
                "1.0.2");
        }

        /// <summary>Installs mdl ops.</summary>
        /// <param name="packagePath">The package path value.</param>
        /// <param name="pluginsRoot">The plugins root value.</param>
        /// <param name="version">The version value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="FileNotFoundException">An explicit check fails: mdlops.exe was not found in the package.; The MDLOps Perl module was not found..</exception>
        public string InstallMDLOps(
            string packagePath,
            string pluginsRoot,
            string version)
        {
            if (String.IsNullOrWhiteSpace(version))
            {
                version = "1.0.2";
            }

            return InstallProfile(
                packagePath,
                pluginsRoot,
                "MDLOps",
                delegate(string extractedRoot, string stagingRoot)
                {
                    ReportProgress(
                        "Locating MDLOps payload.",
                        72);

                    string payloadRoot = FindFileRoot(
                        extractedRoot,
                        "mdlops.exe");

                    if (String.IsNullOrEmpty(payloadRoot))
                    {
                        throw new FileNotFoundException(
                            "mdlops.exe was not found in the package.");
                    }

                    string modulePath = Path.Combine(
                        payloadRoot,
                        "MDLOpsM.pm");

                    if (!File.Exists(modulePath))
                    {
                        throw new FileNotFoundException(
                            "The MDLOps Perl module was not found.",
                            modulePath);
                    }

                    ReportProgress(
                        "Copying MDLOps plugin files.",
                        84);

                    CopyDirectoryContents(
                        payloadRoot,
                        stagingRoot,
                        true);

                    ReportProgress(
                        "Generating MDLOps plugin manifest.",
                        91);

                    WriteMDLOpsPluginXml(
                        stagingRoot,
                        version);

                    WriteMDLOpsCommandIni(stagingRoot);
                });
        }

        /// <summary>
        /// Installs a third-party Odyssey plugin that supplies
        /// its own plugin.xml and command configuration.
        /// </summary>
        /// <param name="plugin">The plugin value.</param>
        /// <param name="packagePath">The package path value.</param>
        /// <param name="pluginsRoot">The plugins root value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public string InstallGenericPlugin(
            clsPluginDefinition plugin,
            string packagePath,
            string pluginsRoot)
        {
            if (plugin == null)
            {
                throw new ArgumentNullException("plugin");
            }

            string directoryName =
                String.IsNullOrWhiteSpace(
                    plugin.InstalledDirectory)
                ? plugin.Id
                : plugin.InstalledDirectory;

            ValidateDirectoryName(directoryName);

            return InstallProfile(
                packagePath,
                pluginsRoot,
                directoryName,
                delegate(string extractedRoot, string stagingRoot)
                {
                    string payloadRoot = FindFileRoot(
                        extractedRoot,
                        "plugin.xml");

                    if (String.IsNullOrEmpty(payloadRoot))
                    {
                        throw new FileNotFoundException(
                            "The plugin package does not contain " +
                            "a plugin.xml manifest.");
                    }

                    clsPluginManager manager =
                        new clsPluginManager(pluginsRoot);

                    clsPluginDefinition manifest =
                        manager.LoadPluginDefinition(
                            Path.Combine(
                                payloadRoot,
                                "plugin.xml"));

                    if (!String.Equals(
                        manifest.Id,
                        plugin.Id,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        throw new InvalidDataException(
                            "The downloaded plugin ID does not " +
                            "match the requested plugin.");
                    }

                    if (!String.IsNullOrWhiteSpace(plugin.Version) &&
                        !String.Equals(
                            manifest.Version,
                            plugin.Version,
                            StringComparison.OrdinalIgnoreCase))
                    {
                        throw new InvalidDataException(
                            "The plugin manifest version does not " +
                            "match the requested version.");
                    }

                    CopyDirectoryContents(
                        payloadRoot,
                        stagingRoot,
                        true);
                });
        }

        /// <summary>Performs the matches plugin operation.</summary>
        /// <param name="plugin">The plugin value.</param>
        /// <param name="id">The id value.</param>
        /// <param name="name">The name value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static bool MatchesPlugin(
            clsPluginDefinition plugin,
            string id,
            string name)
        {
            return String.Equals(
                       (plugin.Id ?? "").Trim(),
                       id,
                       StringComparison.OrdinalIgnoreCase)
                || String.Equals(
                       (plugin.Name ?? "").Trim(),
                       name,
                       StringComparison.OrdinalIgnoreCase);
        }

        #endregion

        #region Installation Transaction

        /// <summary>Installs profile.</summary>
        /// <param name="packagePath">The package path value.</param>
        /// <param name="pluginsRoot">The plugins root value.</param>
        /// <param name="directoryName">The directory name value.</param>
        /// <param name="prepareProfile">The prepare profile callback.</param>
        /// <returns>The value of <c>targetRoot</c>.</returns>
        /// <exception cref="IOException">An explicit check fails: The plugin is already installed..</exception>
        /// <exception cref="InvalidDataException">An explicit validation or operation check in this member fails.</exception>
        /// <exception cref="FileNotFoundException">An explicit check fails: The plugin command configuration is missing..</exception>
        /// <exception cref="AggregateException">An explicit check fails: Plugin installation and rollback failed..</exception>
        private string InstallProfile(
            string packagePath,
            string pluginsRoot,
            string directoryName,
            Action<string, string> prepareProfile)
        {
            ValidateArchivePackageArguments(
                packagePath,
                pluginsRoot);

            ValidateDirectoryName(directoryName);

            packagePath = Path.GetFullPath(packagePath);
            pluginsRoot = Path.GetFullPath(pluginsRoot);

            Directory.CreateDirectory(pluginsRoot);

            string operationId =
                Guid.NewGuid().ToString("N");

            string tempRoot = Path.Combine(
                Path.GetTempPath(),
                "Odyssey_PluginInstall_" + operationId);

            string stagingRoot = Path.Combine(
                pluginsRoot,
                "_Staging_" + operationId);

            string backupRoot = Path.Combine(
                pluginsRoot,
                "_Backup_" + operationId);

            string targetRoot = Path.Combine(
                pluginsRoot,
                directoryName);

            bool existingMoved = false;
            bool stagingMoved = false;
            bool committed = false;

            try
            {
                if (Directory.Exists(targetRoot) &&
                    !OverwriteExistingPlugin)
                {
                    throw new IOException(
                        "The plugin is already installed.");
                }

                if (Directory.Exists(targetRoot))
                {
                    EnsureNotReparsePoint(targetRoot);
                }

                Directory.CreateDirectory(tempRoot);
                Directory.CreateDirectory(stagingRoot);

                ReportProgress(
                    "Extracting plugin package.",
                    60);

                ExtractArchivePackage(
                    packagePath,
                    tempRoot);

                prepareProfile(
                    tempRoot,
                    stagingRoot);

                ReportProgress(
                    "Validating staged plugin.",
                    94);

                clsPluginManager manager =
                    new clsPluginManager(pluginsRoot);

                clsPluginDefinition definition =
                    manager.LoadPluginDefinition(
                        Path.Combine(
                            stagingRoot,
                            "plugin.xml"));

                List<string> missing =
                    manager.GetMissingRequiredFiles(
                        definition);

                if (missing.Count > 0)
                {
                    throw new InvalidDataException(
                        "The staged plugin is incomplete:" +
                        Environment.NewLine +
                        String.Join(
                            Environment.NewLine,
                            missing.ToArray()));
                }

                if (!File.Exists(definition.CommandIniPath))
                {
                    throw new FileNotFoundException(
                        "The plugin command configuration is missing.",
                        definition.CommandIniPath);
                }

                if (Directory.Exists(targetRoot))
                {
                    Directory.Move(
                        targetRoot,
                        backupRoot);

                    existingMoved = true;
                }

                Directory.Move(
                    stagingRoot,
                    targetRoot);

                stagingMoved = true;

                ReportProgress(
                    "Registering installed plugin.",
                    96);

                RegisterInstalledPlugin(
                    pluginsRoot,
                    directoryName,
                    definition);

                committed = true;
            }
            catch (Exception installError)
            {
                if (!committed)
                {
                    try
                    {
                        if (stagingMoved &&
                            Directory.Exists(targetRoot))
                        {
                            DeleteDirectoryTree(targetRoot);
                        }

                        if (existingMoved &&
                            Directory.Exists(backupRoot))
                        {
                            Directory.Move(
                                backupRoot,
                                targetRoot);
                        }
                    }
                    catch (Exception rollbackError)
                    {
                        throw new AggregateException(
                            "Plugin installation and rollback failed.",
                            installError,
                            rollbackError);
                    }
                }

                throw;
            }
            finally
            {
                if (Directory.Exists(tempRoot))
                {
                    DeleteDirectoryTree(tempRoot);
                }

                if (Directory.Exists(stagingRoot))
                {
                    DeleteDirectoryTree(stagingRoot);
                }
            }

            if (committed &&
                Directory.Exists(backupRoot))
            {
                DeleteDirectoryTree(backupRoot);
            }

            if (DeletePackageAfterInstallation)
            {
                ReportProgress(
                    "Cleaning downloaded package.",
                    98);

                CleanupDownloadedPackage(packagePath);
            }

            ReportProgress(
                "Installation complete.",
                100);

            return targetRoot;
        }

        #endregion

        #region Archive Extraction

        /// <summary>
        /// Extracts a ZIP, 7Z or RAR package using 7-Zip.
        /// </summary>
        /// <param name="packagePath">The package path value.</param>
        /// <param name="outputDirectory">The output directory value.</param>
        public void ExtractArchivePackage(
            string packagePath,
            string outputDirectory)
        {
            ValidateArchivePackageArguments(
                packagePath,
                outputDirectory);

            packagePath = Path.GetFullPath(packagePath);

            outputDirectory =
                Path.GetFullPath(outputDirectory);

            string extension =
                clsDownloadPlugin.DetectArchiveExtension(
                    packagePath);

            if (String.IsNullOrEmpty(extension))
            {
                throw new InvalidDataException(
                    "Unsupported or invalid plugin archive.");
            }

            Directory.CreateDirectory(outputDirectory);

            EnsureNotReparsePoint(outputDirectory);

            if (Directory.GetFileSystemEntries(
                outputDirectory).Length > 0)
            {
                throw new IOException(
                    "The archive extraction directory must be empty.");
            }

            string extractor = FindSevenZipExtractor();

            if (String.IsNullOrEmpty(extractor))
            {
                throw new FileNotFoundException(
                    "7-Zip was not found. Configure " +
                    "ArchiveExtractorPath or install 7-Zip.");
            }

            ReportProgress(
                "Inspecting plugin archive.",
                61);

            string archiveListing = RunExternalExtractor(
                extractor,
                "l -slt -ba -- " +
                QuoteArgument(packagePath));

            ValidateArchiveListing(
                archiveListing,
                outputDirectory);

            ReportProgress(
                "Extracting " + extension + " archive.",
                64);

            string arguments =
                "x -y -bd -bb0 -o" +
                QuoteArgument(outputDirectory) +
                " -- " +
                QuoteArgument(packagePath);

            RunExternalExtractor(
                extractor,
                arguments);

            ValidateExtractedPackage(outputDirectory);
        }

        /// <summary>Extracts zip package.</summary>
        /// <param name="packagePath">The package path value.</param>
        /// <param name="outputDirectory">The output directory value.</param>
        public void ExtractZipPackage(
            string packagePath,
            string outputDirectory)
        {
            ValidateArchiveType(packagePath, ".zip");

            ExtractArchivePackage(
                packagePath,
                outputDirectory);
        }

        /// <summary>Performs the extract7z package operation.</summary>
        /// <param name="packagePath">The package path value.</param>
        /// <param name="outputDirectory">The output directory value.</param>
        public void Extract7zPackage(
            string packagePath,
            string outputDirectory)
        {
            ValidateArchiveType(packagePath, ".7z");

            ExtractArchivePackage(
                packagePath,
                outputDirectory);
        }

        /// <summary>Extracts rar package.</summary>
        /// <param name="packagePath">The package path value.</param>
        /// <param name="outputDirectory">The output directory value.</param>
        public void ExtractRarPackage(
            string packagePath,
            string outputDirectory)
        {
            ValidateArchiveType(packagePath, ".rar");

            ExtractArchivePackage(
                packagePath,
                outputDirectory);
        }

        /// <summary>Validates archive type.</summary>
        /// <param name="packagePath">The package path value.</param>
        /// <param name="expectedExtension">The expected extension value.</param>
        /// <exception cref="InvalidDataException">An explicit validation or operation check in this member fails.</exception>
        private static void ValidateArchiveType(
            string packagePath,
            string expectedExtension)
        {
            if (!String.Equals(
                clsDownloadPlugin.DetectArchiveExtension(
                    packagePath),
                expectedExtension,
                StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidDataException(
                    "The package is not a valid " +
                    expectedExtension + " archive.");
            }
        }

        /// <summary>Validates archive package arguments.</summary>
        /// <param name="packagePath">The package path value.</param>
        /// <param name="outputDirectory">The output directory value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: packagePath; outputDirectory.</exception>
        /// <exception cref="FileNotFoundException">An explicit check fails: The plugin package was not found..</exception>
        private static void ValidateArchivePackageArguments(
            string packagePath,
            string outputDirectory)
        {
            if (String.IsNullOrWhiteSpace(packagePath))
            {
                throw new ArgumentException("packagePath");
            }

            if (!File.Exists(packagePath))
            {
                throw new FileNotFoundException(
                    "The plugin package was not found.",
                    packagePath);
            }

            if (String.IsNullOrWhiteSpace(outputDirectory))
            {
                throw new ArgumentException("outputDirectory");
            }
        }

        #endregion

        #region Archive Security Validation

        /// <summary>Validates archive listing.</summary>
        /// <param name="listing">The listing value.</param>
        /// <param name="outputDirectory">The output directory value.</param>
        /// <exception cref="InvalidDataException">An explicit check fails: Archive links are not permitted.; Archive symbolic links are not permitted.; The archive contains no identifiable entries..</exception>
        private static void ValidateArchiveListing(
            string listing,
            string outputDirectory)
        {
            int entryCount = 0;

            using (StringReader reader =
                new StringReader(listing))
            {
                string line;

                while ((line = reader.ReadLine()) != null)
                {
                    if (line.StartsWith(
                        "Path = ",
                        StringComparison.Ordinal))
                    {
                        string relativePath =
                            line.Substring(7).Trim();

                        ValidateArchiveEntryPath(
                            outputDirectory,
                            relativePath);

                        entryCount++;
                    }

                    if (line.StartsWith(
                            "Symbolic Link = ",
                            StringComparison.Ordinal) ||
                        line.StartsWith(
                            "Hard Link = ",
                            StringComparison.Ordinal))
                    {
                        throw new InvalidDataException(
                            "Archive links are not permitted.");
                    }

                    if (line.StartsWith(
                        "Attributes = ",
                        StringComparison.Ordinal))
                    {
                        string attributes =
                            line.Substring(13).Trim();

                        string[] parts =
                            attributes.Split(' ');

                        foreach (string part in parts)
                        {
                            if (part.StartsWith("l") &&
                                part.Length >= 10)
                            {
                                throw new InvalidDataException(
                                    "Archive symbolic links are not permitted.");
                            }
                        }
                    }
                }
            }

            if (entryCount == 0)
            {
                throw new InvalidDataException(
                    "The archive contains no identifiable entries.");
            }
        }

        /// <summary>Validates archive entry path.</summary>
        /// <param name="outputDirectory">The output directory value.</param>
        /// <param name="relativePath">The relative path value.</param>
        /// <exception cref="InvalidDataException">An explicit check fails: An archive entry has an empty path..</exception>
        private static void ValidateArchiveEntryPath(
            string outputDirectory,
            string relativePath)
        {
            if (String.IsNullOrWhiteSpace(relativePath))
            {
                throw new InvalidDataException(
                    "An archive entry has an empty path.");
            }

            string normalized =
                relativePath.Replace(
                    '/',
                    Path.DirectorySeparatorChar);

            normalized = normalized.Replace(
                '\\',
                Path.DirectorySeparatorChar);

            if (Path.IsPathRooted(normalized) ||
                normalized.IndexOf(':') >= 0)
            {
                throw new InvalidDataException(
                    "Unsafe archive entry: " + relativePath);
            }

            string[] parts = normalized.Split(
                Path.DirectorySeparatorChar);

            foreach (string part in parts)
            {
                if (part == ".." || part == ".")
                {
                    throw new InvalidDataException(
                        "Archive traversal path blocked: " +
                        relativePath);
                }

                if (part.Length > 0)
                {
                    ValidateDirectoryName(part);
                }
            }

            clsPluginManager.ResolveContainedPath(
                outputDirectory,
                normalized);
        }

        /// <summary>Validates extracted package.</summary>
        /// <param name="outputDirectory">The output directory value.</param>
        /// <exception cref="InvalidDataException">An explicit check fails: No files were extracted from the package..</exception>
        private static void ValidateExtractedPackage(
            string outputDirectory)
        {
            int fileCount = 0;

            Stack<string> directories =
                new Stack<string>();

            directories.Push(outputDirectory);

            while (directories.Count > 0)
            {
                string directory = directories.Pop();

                EnsureNotReparsePoint(directory);

                foreach (string file in
                    Directory.GetFiles(directory))
                {
                    EnsureNotReparsePoint(file);
                    fileCount++;
                }

                foreach (string child in
                    Directory.GetDirectories(directory))
                {
                    EnsureNotReparsePoint(child);
                    directories.Push(child);
                }
            }

            if (fileCount == 0)
            {
                throw new InvalidDataException(
                    "No files were extracted from the package.");
            }
        }

        /// <summary>Checks not reparse point.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <exception cref="InvalidDataException">An explicit validation or operation check in this member fails.</exception>
        private static void EnsureNotReparsePoint(
            string path)
        {
            FileAttributes attributes =
                File.GetAttributes(path);

            if ((attributes &
                FileAttributes.ReparsePoint) != 0)
            {
                throw new InvalidDataException(
                    "Reparse points are not permitted: " + path);
            }
        }

        #endregion

        #region External Archive Extractor

        /// <summary>Finds seven zip extractor.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="FileNotFoundException">An explicit check fails: The configured archive extractor was not found..</exception>
        public string FindSevenZipExtractor()
        {
            if (!String.IsNullOrWhiteSpace(
                ArchiveExtractorPath))
            {
                string configuredPath =
                    Path.GetFullPath(ArchiveExtractorPath);

                if (!File.Exists(configuredPath))
                {
                    throw new FileNotFoundException(
                        "The configured archive extractor was not found.",
                        configuredPath);
                }

                return configuredPath;
            }

            List<string> candidates =
                new List<string>();

            string baseDirectory =
                AppDomain.CurrentDomain.BaseDirectory;

            candidates.Add(
                Path.Combine(baseDirectory, "7z.exe"));

            candidates.Add(
                Path.Combine(baseDirectory, "7za.exe"));

            candidates.Add(
                Path.Combine(
                    baseDirectory,
                    @"Tools\7z.exe"));

            candidates.Add(
                Path.Combine(
                    baseDirectory,
                    @"Tools\7zip\7z.exe"));

            candidates.Add(
                Path.Combine(
                    baseDirectory,
                    @"Plugins\_Tools\7zip\7z.exe"));

            AddProgramFilesCandidate(
                candidates,
                @"7-Zip\7z.exe");

            AddProgramFilesCandidate(
                candidates,
                @"7-Zip\7za.exe");

            foreach (string candidate in candidates)
            {
                if (File.Exists(candidate))
                {
                    return Path.GetFullPath(candidate);
                }
            }

            return "";
        }

        /// <summary>Adds program files candidate.</summary>
        /// <param name="candidates">The candidates value.</param>
        /// <param name="relativePath">The relative path value.</param>
        private static void AddProgramFilesCandidate(
            List<string> candidates,
            string relativePath)
        {
            string[] variables =
            {
                "ProgramFiles",
                "ProgramFiles(x86)",
                "ProgramW6432"
            };

            foreach (string variable in variables)
            {
                string root =
                    Environment.GetEnvironmentVariable(
                        variable);

                if (!String.IsNullOrWhiteSpace(root))
                {
                    candidates.Add(
                        Path.Combine(
                            root,
                            relativePath));
                }
            }
        }

        /// <summary>Runs external extractor.</summary>
        /// <param name="extractorPath">The extractor path value.</param>
        /// <param name="arguments">The arguments value.</param>
        /// <returns>The value of <c>stdout.ToString()</c>.</returns>
        /// <exception cref="InvalidOperationException">An explicit check fails: The extraction timeout must be positive.; The archive extractor could not be started..</exception>
        /// <exception cref="TimeoutException">An explicit check fails: The archive extractor timed out..</exception>
        private string RunExternalExtractor(
            string extractorPath,
            string arguments)
        {
            if (ExtractionTimeoutMilliseconds <= 0)
            {
                throw new InvalidOperationException(
                    "The extraction timeout must be positive.");
            }

            ProcessStartInfo startInfo =
                new ProcessStartInfo();

            startInfo.FileName = extractorPath;
            startInfo.Arguments = arguments;

            startInfo.WorkingDirectory =
                Path.GetDirectoryName(extractorPath);

            startInfo.UseShellExecute = false;
            startInfo.CreateNoWindow = true;

            startInfo.RedirectStandardOutput = true;
            startInfo.RedirectStandardError = true;

            StringBuilder stdout =
                new StringBuilder();

            StringBuilder stderr =
                new StringBuilder();

            using (Process process = new Process())
            {
                process.StartInfo = startInfo;

                process.OutputDataReceived +=
                    delegate(object sender, DataReceivedEventArgs e)
                    {
                        if (e.Data != null)
                        {
                            lock (stdout)
                            {
                                stdout.AppendLine(e.Data);
                            }
                        }
                    };

                process.ErrorDataReceived +=
                    delegate(object sender, DataReceivedEventArgs e)
                    {
                        if (e.Data != null)
                        {
                            lock (stderr)
                            {
                                stderr.AppendLine(e.Data);
                            }
                        }
                    };

                if (!process.Start())
                {
                    throw new InvalidOperationException(
                        "The archive extractor could not be started.");
                }

                process.BeginOutputReadLine();
                process.BeginErrorReadLine();

                if (!process.WaitForExit(
                    ExtractionTimeoutMilliseconds))
                {
                    if (!process.HasExited)
                    {
                        process.Kill();
                    }

                    process.WaitForExit(5000);

                    throw new TimeoutException(
                        "The archive extractor timed out.");
                }

                process.WaitForExit();

                if (process.ExitCode != 0)
                {
                    throw new InvalidOperationException(
                        "Archive extraction failed." +
                        Environment.NewLine +
                        "Exit code: " + process.ExitCode +
                        Environment.NewLine +
                        stdout.ToString() +
                        Environment.NewLine +
                        stderr.ToString());
                }

                return stdout.ToString();
            }
        }

        #endregion

        #region Directory and File Management

        /// <summary>Finds directory.</summary>
        /// <param name="root">The root value.</param>
        /// <param name="directoryName">The directory name value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="InvalidDataException">An explicit validation or operation check in this member fails.</exception>
        public static string FindDirectory(
            string root,
            string directoryName)
        {
            if (!Directory.Exists(root))
            {
                return null;
            }

            List<string> matches =
                new List<string>();

            Stack<string> pending =
                new Stack<string>();

            pending.Push(root);

            while (pending.Count > 0)
            {
                string directory = pending.Pop();

                EnsureNotReparsePoint(directory);

                if (String.Equals(
                    Path.GetFileName(directory),
                    directoryName,
                    StringComparison.OrdinalIgnoreCase))
                {
                    matches.Add(directory);
                }

                foreach (string child in
                    Directory.GetDirectories(directory))
                {
                    pending.Push(child);
                }
            }

            if (matches.Count > 1)
            {
                throw new InvalidDataException(
                    "Multiple matching plugin directories were found: " +
                    directoryName);
            }

            return matches.Count == 1
                ? matches[0]
                : null;
        }

        /// <summary>Finds file root.</summary>
        /// <param name="root">The root value.</param>
        /// <param name="filename">The file-system path used by this operation.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="InvalidDataException">An explicit validation or operation check in this member fails.</exception>
        public static string FindFileRoot(
            string root,
            string filename)
        {
            if (!Directory.Exists(root))
            {
                return null;
            }

            List<string> matches =
                new List<string>();

            Stack<string> pending =
                new Stack<string>();

            pending.Push(root);

            while (pending.Count > 0)
            {
                string directory = pending.Pop();

                EnsureNotReparsePoint(directory);

                foreach (string file in
                    Directory.GetFiles(directory))
                {
                    EnsureNotReparsePoint(file);

                    if (String.Equals(
                        Path.GetFileName(file),
                        filename,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        matches.Add(directory);
                    }
                }

                foreach (string child in
                    Directory.GetDirectories(directory))
                {
                    pending.Push(child);
                }
            }

            if (matches.Count > 1)
            {
                throw new InvalidDataException(
                    "Multiple matching plugin files were found: " +
                    filename);
            }

            return matches.Count == 1
                ? matches[0]
                : null;
        }

        /// <summary>Copies directory contents.</summary>
        /// <param name="sourceDirectory">The source directory value.</param>
        /// <param name="targetDirectory">The target directory value.</param>
        /// <param name="overwrite">Whether an existing output may be replaced.</param>
        /// <exception cref="DirectoryNotFoundException">An explicit validation or operation check in this member fails.</exception>
        /// <exception cref="IOException">An explicit validation or operation check in this member fails.</exception>
        public static void CopyDirectoryContents(
            string sourceDirectory,
            string targetDirectory,
            bool overwrite)
        {
            if (!Directory.Exists(sourceDirectory))
            {
                throw new DirectoryNotFoundException(
                    sourceDirectory);
            }

            sourceDirectory =
                Path.GetFullPath(sourceDirectory);

            targetDirectory =
                Path.GetFullPath(targetDirectory);

            string sourcePrefix =
                sourceDirectory.TrimEnd(
                    Path.DirectorySeparatorChar) +
                Path.DirectorySeparatorChar;

            if (String.Equals(
                    sourceDirectory,
                    targetDirectory,
                    StringComparison.OrdinalIgnoreCase) ||
                targetDirectory.StartsWith(
                    sourcePrefix,
                    StringComparison.OrdinalIgnoreCase))
            {
                throw new IOException(
                    "The target directory cannot be located " +
                    "inside the source directory.");
            }

            EnsureNotReparsePoint(sourceDirectory);

            Directory.CreateDirectory(targetDirectory);

            EnsureNotReparsePoint(targetDirectory);

            foreach (string sourceFile in
                Directory.GetFiles(sourceDirectory))
            {
                EnsureNotReparsePoint(sourceFile);

                string targetFile = Path.Combine(
                    targetDirectory,
                    Path.GetFileName(sourceFile));

                if (File.Exists(targetFile))
                {
                    EnsureNotReparsePoint(targetFile);
                }

                File.Copy(
                    sourceFile,
                    targetFile,
                    overwrite);
            }

            foreach (string child in
                Directory.GetDirectories(sourceDirectory))
            {
                EnsureNotReparsePoint(child);

                CopyDirectoryContents(
                    child,
                    Path.Combine(
                        targetDirectory,
                        Path.GetFileName(child)),
                    overwrite);
            }
        }

        /// <summary>Deletes directory tree.</summary>
        /// <param name="directory">The directory value.</param>
        private static void DeleteDirectoryTree(string directory)
        {
            FileAttributes attributes =
                File.GetAttributes(directory);

            if ((attributes &
                FileAttributes.ReparsePoint) != 0)
            {
                Directory.Delete(directory, false);
                return;
            }

            foreach (string file in
                Directory.GetFiles(directory))
            {
                FileAttributes fileAttributes =
                    File.GetAttributes(file);

                if ((fileAttributes &
                    FileAttributes.ReparsePoint) == 0)
                {
                    File.SetAttributes(
                        file,
                        FileAttributes.Normal);
                }

                File.Delete(file);
            }

            foreach (string child in
                Directory.GetDirectories(directory))
            {
                DeleteDirectoryTree(child);
            }

            Directory.Delete(directory, false);
        }

        /// <summary>Performs the cleanup downloaded package operation.</summary>
        /// <param name="packagePath">The package path value.</param>
        public static void CleanupDownloadedPackage(
            string packagePath)
        {
            if (String.IsNullOrWhiteSpace(packagePath))
            {
                return;
            }

            if (File.Exists(packagePath))
            {
                EnsureNotReparsePoint(packagePath);

                File.SetAttributes(
                    packagePath,
                    FileAttributes.Normal);

                File.Delete(packagePath);
            }

            string downloadDirectory =
                Path.GetDirectoryName(
                    Path.GetFullPath(packagePath));

            if (String.Equals(
                Path.GetFileName(downloadDirectory),
                "_Downloads",
                StringComparison.OrdinalIgnoreCase))
            {
                if (Directory.Exists(downloadDirectory) &&
                    Directory.GetFileSystemEntries(
                        downloadDirectory).Length == 0)
                {
                    Directory.Delete(
                        downloadDirectory,
                        false);
                }
            }
        }

        /// <summary>Validates directory name.</summary>
        /// <param name="directoryName">The directory name value.</param>
        /// <exception cref="ArgumentException">An explicit validation or operation check in this member fails.</exception>
        private static void ValidateDirectoryName(
            string directoryName)
        {
            if (String.IsNullOrWhiteSpace(directoryName) ||
                directoryName == "." ||
                directoryName == ".." ||
                directoryName.IndexOfAny(
                    Path.GetInvalidFileNameChars()) >= 0 ||
                directoryName.EndsWith(".") ||
                directoryName.EndsWith(" "))
            {
                throw new ArgumentException(
                    "Invalid plugin directory or entry name: " +
                    directoryName);
            }

            string deviceName =
                directoryName.Split('.')[0];

            if (System.Text.RegularExpressions.Regex.IsMatch(
                deviceName,
                @"^(CON|PRN|AUX|NUL|COM[1-9]|LPT[1-9])$",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase))
            {
                throw new ArgumentException(
                    "Reserved Windows filename: " +
                    directoryName);
            }
        }

        /// <summary>Performs the quote argument operation.</summary>
        /// <param name="value">The value value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static string QuoteArgument(string value)
        {
            if (value == null)
            {
                return "\"\"";
            }

            StringBuilder builder =
                new StringBuilder();

            builder.Append('"');

            int backslashes = 0;

            foreach (char character in value)
            {
                if (character == '\\')
                {
                    backslashes++;
                    continue;
                }

                if (character == '"')
                {
                    builder.Append(
                        '\\',
                        backslashes * 2 + 1);

                    builder.Append('"');
                }
                else
                {
                    builder.Append(
                        '\\',
                        backslashes);

                    builder.Append(character);
                }

                backslashes = 0;
            }

            builder.Append(
                '\\',
                backslashes * 2);

            builder.Append('"');

            return builder.ToString();
        }

        #endregion

        #region DeNCS Configuration Writers

        /// <summary>Writes de ncs command ini.</summary>
        /// <param name="pluginDirectory">The plugin directory value.</param>
        public static void WriteDeNCSCommandIni(
            string pluginDirectory)
        {
            StringBuilder builder =
                new StringBuilder();

            builder.AppendLine("[Command]");
            builder.AppendLine("Executable=NCSDecompCLI.exe");

            builder.AppendLine(
                "Arguments=-g {game_name} " +
                "-i \"{input}\" -o \"{output}\"");

            builder.AppendLine(
                "WorkingDirectory={plugin_dir}");

            builder.AppendLine("OutputMode=file");
            builder.AppendLine("OutputExtension=nss");

            builder.AppendLine("CaptureStdOut=True");
            builder.AppendLine("CaptureStdErr=True");

            builder.AppendLine("TimeoutMS=120000");
            builder.AppendLine("WaitForExit=True");
            builder.AppendLine("ShowWindow=False");
            builder.AppendLine("OverwriteOutput=True");

            builder.AppendLine("SuccessExitCode=0");

            builder.AppendLine(
                "TreatStdErrAsFailure=False");

            File.WriteAllText(
                Path.Combine(
                    pluginDirectory,
                    "command.ini"),
                builder.ToString(),
                new UTF8Encoding(false));
        }

        /// <summary>Writes de ncs plugin xml.</summary>
        /// <param name="pluginDirectory">The plugin directory value.</param>
        /// <param name="version">The version value.</param>
        public static void WriteDeNCSPluginXml(
            string pluginDirectory,
            string version)
        {
            clsPluginDefinition plugin =
                new clsPluginDefinition();

            plugin.Id = "ncsdecomp";
            plugin.Name = "DeNCS";

            plugin.Author =
                "JdNoa / Dashus / th3w1zard1";

            plugin.Version = version;

            plugin.Description =
                "Decompiles compiled Odyssey NCS scripts " +
                "into readable NSS source using NCSDecompCLI.";

            plugin.CompatibleApplication = "Odyssey SDK";
            plugin.Framework = "NET40";
            plugin.Platform = "Windows";

            plugin.GitHubRepo =
                "https://github.com/OpenKotOR/DeNCS";

            plugin.Website = plugin.GitHubRepo;

            plugin.GitHubBranch =
                GetVersionTag(version);

            plugin.DownloadUrl = plugin.GitHubRepo;

            plugin.AddResourceHandle(
                "ncs",
                "decompile",
                "Decompile NCS bytecode into NSS source.");

            plugin.RequiredFiles.AddRange(
                new string[]
                {
                    "plugin.xml",
                    "command.ini",
                    "NCSDecompCLI.exe",
                    @"tools\k1_nwscript.nss",
                    @"tools\tsl_nwscript.nss",
                    @"tools\nwnnsscomp_kscript.exe",
                    @"tools\nwnnsscomp_ktool.exe"
                });

            plugin.OptionalFiles.Add(
                "NCSDecompCLI.jar");

            WritePluginManifest(
                pluginDirectory,
                plugin);
        }

        #endregion

        #region MDLOps Configuration Writers

        /// <summary>Writes mdl ops command ini.</summary>
        /// <param name="pluginDirectory">The plugin directory value.</param>
        public static void WriteMDLOpsCommandIni(
            string pluginDirectory)
        {
            StringBuilder builder =
                new StringBuilder();

            builder.AppendLine("[Command]");
            builder.AppendLine("Executable=mdlops.exe");

            builder.AppendLine(
                "Arguments={extra_args} " +
                "-k{game_number} \"{input}\"");

            builder.AppendLine(
                "WorkingDirectory={plugin_dir}");

            builder.AppendLine("OutputMode=file");
            builder.AppendLine("OutputExtension=mdl");

            builder.AppendLine("CaptureStdOut=True");
            builder.AppendLine("CaptureStdErr=True");

            builder.AppendLine("TimeoutMS=300000");
            builder.AppendLine("WaitForExit=True");
            builder.AppendLine("ShowWindow=False");
            builder.AppendLine("OverwriteOutput=True");

            builder.AppendLine("SuccessExitCode=0");

            builder.AppendLine(
                "TreatStdErrAsFailure=False");

            File.WriteAllText(
                Path.Combine(
                    pluginDirectory,
                    "command.ini"),
                builder.ToString(),
                new UTF8Encoding(false));
        }

        /// <summary>Writes mdl ops plugin xml.</summary>
        /// <param name="pluginDirectory">The plugin directory value.</param>
        /// <param name="version">The version value.</param>
        public static void WriteMDLOpsPluginXml(
            string pluginDirectory,
            string version)
        {
            clsPluginDefinition plugin =
                new clsPluginDefinition();

            plugin.Id = "mdlops";
            plugin.Name = "MDLOps";

            plugin.Author =
                "Chuck Chargin Jr. / JdNoa / VP / " +
                "Fair Strides / ndix UR";

            plugin.Version = version;

            plugin.Description =
                "Compiles and decompiles Odyssey MDL/MDX " +
                "models and supported walkmesh resources.";

            plugin.CompatibleApplication = "Odyssey SDK";
            plugin.Framework = "NET40";
            plugin.Platform = "Windows";

            plugin.GitHubRepo =
                "https://github.com/ndixUR/mdlops";

            plugin.Website = plugin.GitHubRepo;

            plugin.GitHubBranch =
                GetVersionTag(version);

            plugin.DownloadUrl = plugin.GitHubRepo;

            plugin.AppFolderName = ".";
            plugin.ConfigFolderName = ".";
            plugin.RuntimeFolderName = ".";
            plugin.ToolsFolderName = ".";

            string[] extensions =
            {
                "mdl",
                "wok",
                "pwk",
                "dwk"
            };

            foreach (string extension in extensions)
            {
                plugin.AddResourceHandle(
                    extension,
                    "compile",
                    "Compile " + extension.ToUpperInvariant() +
                    " resources.");

                plugin.AddResourceHandle(
                    extension,
                    "decompile",
                    "Decompile " + extension.ToUpperInvariant() +
                    " resources.");
            }

            plugin.RequiredFiles.AddRange(
                new string[]
                {
                    "plugin.xml",
                    "command.ini",
                    "mdlops.exe",
                    "defaults.json",
                    "MDLOpsM.pm",
                    "LICENSE",
                    "readme_MDLOps.txt"
                });

            plugin.OptionalFiles.AddRange(
                new string[]
                {
                    "mdlops.pl",
                    "icon.bmp",
                    "README.md",
                    "KotOR_Tutorial.txt",
                    "Quick_tutorial.txt",
                    "replacer_tutorial.txt"
                });

            WritePluginManifest(
                pluginDirectory,
                plugin);
        }

        #endregion

        #region Generic Plugin Manifest Writer

        /// <summary>Writes plugin manifest.</summary>
        /// <param name="pluginDirectory">The plugin directory value.</param>
        /// <param name="plugin">The plugin value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: plugin.</exception>
        public static void WritePluginManifest(
            string pluginDirectory,
            clsPluginDefinition plugin)
        {
            if (plugin == null)
            {
                throw new ArgumentNullException("plugin");
            }

            Directory.CreateDirectory(pluginDirectory);

            XmlDocument document =
                new XmlDocument();

            document.AppendChild(
                document.CreateXmlDeclaration(
                    "1.0",
                    "utf-8",
                    null));

            XmlElement root =
                document.CreateElement("Plugin");

            document.AppendChild(root);

            AppendTextElement(
                document, root, "Id", plugin.Id);

            AppendTextElement(
                document, root, "Name", plugin.Name);

            AppendTextElement(
                document, root, "Author", plugin.Author);

            AppendTextElement(
                document, root, "Version", plugin.Version);

            AppendTextElement(
                document, root, "Type", plugin.PluginType);

            AppendTextElement(
                document, root, "Enabled",
                plugin.Enabled.ToString());

            AppendTextElement(
                document, root, "Description",
                plugin.Description);

            XmlElement compatibility =
                document.CreateElement("Compatibility");

            root.AppendChild(compatibility);

            AppendTextElement(
                document,
                compatibility,
                "Application",
                plugin.CompatibleApplication);

            AppendTextElement(
                document,
                compatibility,
                "MinimumAppVersion",
                plugin.MinimumAppVersion);

            AppendTextElement(
                document,
                compatibility,
                "Framework",
                plugin.Framework);

            AppendTextElement(
                document,
                compatibility,
                "Platform",
                plugin.Platform);

            XmlElement project =
                document.CreateElement("Project");

            root.AppendChild(project);

            AppendTextElement(
                document,
                project,
                "GitHubRepo",
                plugin.GitHubRepo);

            AppendTextElement(
                document,
                project,
                "GitHubBranch",
                plugin.GitHubBranch);

            AppendTextElement(
                document,
                project,
                "Website",
                plugin.Website);

            AppendTextElement(
                document,
                project,
                "DownloadUrl",
                plugin.DownloadUrl);

            XmlElement layout =
                document.CreateElement("Layout");

            root.AppendChild(layout);

            AppendFolderElement(
                document,
                layout,
                "app",
                plugin.AppFolderName);

            AppendFolderElement(
                document,
                layout,
                "config",
                plugin.ConfigFolderName);

            AppendFolderElement(
                document,
                layout,
                "runtime",
                plugin.RuntimeFolderName);

            AppendFolderElement(
                document,
                layout,
                "tools",
                plugin.ToolsFolderName);

            XmlElement handles =
                document.CreateElement("Handles");

            root.AppendChild(handles);

            foreach (clsPluginHandle handle in
                plugin.ResourceHandles)
            {
                XmlElement element =
                    document.CreateElement("Resource");

                element.SetAttribute(
                    "extension",
                    handle.Extension);

                element.SetAttribute(
                    "action",
                    handle.Action);

                element.SetAttribute(
                    "description",
                    handle.Description ?? "");

                element.SetAttribute(
                    "command",
                    handle.CommandSection ?? "Command");

                handles.AppendChild(element);
            }

            XmlElement files =
                document.CreateElement("Files");

            root.AppendChild(files);

            foreach (string file in plugin.RequiredFiles)
            {
                AppendFileElement(
                    document,
                    files,
                    file,
                    true);
            }

            foreach (string file in plugin.OptionalFiles)
            {
                AppendFileElement(
                    document,
                    files,
                    file,
                    false);
            }

            AppendTextElement(
                document,
                root,
                "CommandIni",
                plugin.CommandIniFileName);

            SaveXmlDocument(
                document,
                Path.Combine(
                    pluginDirectory,
                    "plugin.xml"));
        }

        #endregion

        #region Installed Plugin Registration

        /// <summary>Registers installed plugin.</summary>
        /// <param name="pluginsRoot">The plugins root value.</param>
        /// <param name="directoryName">The directory name value.</param>
        /// <param name="plugin">The plugin value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: plugin.</exception>
        /// <exception cref="InvalidDataException">An explicit check fails: The plugin has no ID.; Invalid installed plugin registry..</exception>
        /// <exception cref="InvalidOperationException">An explicit validation or operation check in this member fails.</exception>
        public static void RegisterInstalledPlugin(
            string pluginsRoot,
            string directoryName,
            clsPluginDefinition plugin)
        {
            if (plugin == null)
            {
                throw new ArgumentNullException("plugin");
            }

            ValidateDirectoryName(directoryName);

            if (String.IsNullOrWhiteSpace(plugin.Id))
            {
                throw new InvalidDataException(
                    "The plugin has no ID.");
            }

            Directory.CreateDirectory(pluginsRoot);

            string registryPath = Path.Combine(
                pluginsRoot,
                "InstalledPlugins.xml");

            XmlDocument document;

            if (File.Exists(registryPath))
            {
                document =
                    clsPluginManager.LoadXmlDocument(
                        registryPath);
            }
            else
            {
                document = new XmlDocument();

                document.AppendChild(
                    document.CreateXmlDeclaration(
                        "1.0",
                        "utf-8",
                        null));

                document.AppendChild(
                    document.CreateElement(
                        "PluginLibrary"));
            }

            XmlElement root =
                document.DocumentElement;

            if (root == null ||
                root.Name != "PluginLibrary")
            {
                throw new InvalidDataException(
                    "Invalid installed plugin registry.");
            }

            List<XmlNode> existing =
                new List<XmlNode>();

            foreach (XmlNode node in
                root.SelectNodes("InstalledPlugin"))
            {
                XmlNode idNode =
                    node.SelectSingleNode("Id");

                XmlNode directoryNode =
                    node.SelectSingleNode("Directory");

                bool sameId =
                    idNode != null &&
                    String.Equals(
                        idNode.InnerText,
                        plugin.Id,
                        StringComparison.OrdinalIgnoreCase);

                bool sameDirectory =
                    directoryNode != null &&
                    String.Equals(
                        directoryNode.InnerText,
                        directoryName,
                        StringComparison.OrdinalIgnoreCase);

                if (sameDirectory && !sameId)
                {
                    throw new InvalidOperationException(
                        "The plugin directory is already registered " +
                        "to another plugin.");
                }

                if (sameId)
                {
                    existing.Add(node);
                }
            }

            foreach (XmlNode node in existing)
            {
                root.RemoveChild(node);
            }

            XmlElement installed =
                document.CreateElement("InstalledPlugin");

            AppendTextElement(
                document,
                installed,
                "Id",
                plugin.Id);

            AppendTextElement(
                document,
                installed,
                "Name",
                plugin.Name);

            AppendTextElement(
                document,
                installed,
                "Directory",
                directoryName);

            AppendTextElement(
                document,
                installed,
                "Enabled",
                plugin.Enabled.ToString());

            AppendTextElement(
                document,
                installed,
                "Manifest",
                "plugin.xml");

            AppendTextElement(
                document,
                installed,
                "InstalledVersion",
                plugin.Version);

            root.AppendChild(installed);

            SaveXmlDocument(
                document,
                registryPath);
        }

        #endregion

        #region XML Utilities

        /// <summary>Appends text element.</summary>
        /// <param name="document">The document value.</param>
        /// <param name="parent">The parent value.</param>
        /// <param name="name">The name value.</param>
        /// <param name="value">The value value.</param>
        private static void AppendTextElement(
            XmlDocument document,
            XmlElement parent,
            string name,
            string value)
        {
            XmlElement child =
                document.CreateElement(name);

            child.InnerText = value ?? "";

            parent.AppendChild(child);
        }

        /// <summary>Appends folder element.</summary>
        /// <param name="document">The document value.</param>
        /// <param name="parent">The parent value.</param>
        /// <param name="name">The name value.</param>
        /// <param name="value">The value value.</param>
        private static void AppendFolderElement(
            XmlDocument document,
            XmlElement parent,
            string name,
            string value)
        {
            XmlElement child =
                document.CreateElement("Folder");

            child.SetAttribute("name", name);

            child.InnerText = value ?? ".";

            parent.AppendChild(child);
        }

        /// <summary>Appends file element.</summary>
        /// <param name="document">The document value.</param>
        /// <param name="parent">The parent value.</param>
        /// <param name="filename">The file-system path used by this operation.</param>
        /// <param name="required">The required value.</param>
        private static void AppendFileElement(
            XmlDocument document,
            XmlElement parent,
            string filename,
            bool required)
        {
            XmlElement child =
                document.CreateElement("File");

            child.SetAttribute(
                "required",
                required ? "true" : "false");

            child.InnerText = filename;

            parent.AppendChild(child);
        }

        /// <summary>Saves xml document.</summary>
        /// <param name="document">The document value.</param>
        /// <param name="filePath">The file-system path used by this operation.</param>
        private static void SaveXmlDocument(
            XmlDocument document,
            string filePath)
        {
            string tempPath =
                filePath + "." +
                Guid.NewGuid().ToString("N") +
                ".tmp";

            XmlWriterSettings settings =
                new XmlWriterSettings();

            settings.Encoding =
                new UTF8Encoding(false);

            settings.Indent = true;

            try
            {
                using (XmlWriter writer =
                    XmlWriter.Create(
                        tempPath,
                        settings))
                {
                    document.Save(writer);
                }

                if (File.Exists(filePath))
                {
                    File.Replace(
                        tempPath,
                        filePath,
                        null);
                }
                else
                {
                    File.Move(
                        tempPath,
                        filePath);
                }
            }
            finally
            {
                if (File.Exists(tempPath))
                {
                    File.Delete(tempPath);
                }
            }
        }

        /// <summary>Gets version tag.</summary>
        /// <param name="version">The version value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static string GetVersionTag(string version)
        {
            version = (version ?? "").Trim();

            return version.StartsWith(
                "v",
                StringComparison.OrdinalIgnoreCase)
                ? version
                : "v" + version;
        }

        #endregion

        #region Progress Reporting

        /// <summary>Performs the report progress operation.</summary>
        /// <param name="status">The status value.</param>
        /// <param name="progress">The callback receiving progress updates.</param>
        private void ReportProgress(
            string status,
            int progress)
        {
            EventHandler<clsPluginProgressEventArgs> handler =
                ProgressChanged;

            if (handler != null)
            {
                handler(
                    this,
                    new clsPluginProgressEventArgs(
                        "Installing Plugin",
                        status,
                        progress));
            }
        }

        #endregion
    }
}