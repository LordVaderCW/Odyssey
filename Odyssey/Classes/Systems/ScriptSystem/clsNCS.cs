// Odyssey SDK: clsNCS.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.IO;
using System.Text;

using Odyssey.Classes.Systems.PluginSystem;

namespace Odyssey.Classes.Systems.ScriptSystem
{
    /// <summary>
    /// Provides access to compiled Odyssey NCS script resources
    /// through registered external decompiler plugins.
    /// </summary>
    public static class clsNCS
    {
        /// <summary>Stores the resource extension.</summary>
        public const string ResourceExtension = "ncs";
        /// <summary>Stores the source extension.</summary>
        public const string SourceExtension = "nss";
        /// <summary>Stores the decompile action.</summary>
        public const string DecompileAction = "decompile";

        /// <summary>
        /// Decompiles an NCS resource using the default plugin manager.
        /// </summary>
        /// <param name="ncsBytes">The ncs bytes bytes.</param>
        /// <param name="filename">The file-system path used by this operation.</param>
        /// <param name="resref">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <returns>The resulting <c>clsNCSDecompileResult</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static clsNCSDecompileResult Decompile(
            byte[] ncsBytes,
            string filename,
            string resref,
            int kotorVersionIndex)
        {
            clsPluginManager manager = new clsPluginManager();

            return Decompile(
                manager,
                ncsBytes,
                filename,
                resref,
                kotorVersionIndex,
                GetNCSWorkingDirectory(),
                null);
        }

        /// <summary>
        /// Decompiles an NCS resource using a supplied plugin manager
        /// and working directory.
        /// </summary>
        /// <param name="pluginManager">The plugin manager value.</param>
        /// <param name="ncsBytes">The ncs bytes bytes.</param>
        /// <param name="filename">The file-system path used by this operation.</param>
        /// <param name="resref">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <param name="workingDirectory">The working directory value.</param>
        /// <param name="progressCallback">The progress callback callback. The default is null.</param>
        /// <returns>The value of <c>result</c>.</returns>
        public static clsNCSDecompileResult Decompile(
            clsPluginManager pluginManager,
            byte[] ncsBytes,
            string filename,
            string resref,
            int kotorVersionIndex,
            string workingDirectory,
            Action<clsPluginProgressEventArgs> progressCallback = null)
        {
            if (pluginManager == null)
            {
                throw new ArgumentNullException("pluginManager");
            }

            if (ncsBytes == null)
            {
                throw new ArgumentNullException("ncsBytes");
            }

            if (ncsBytes.Length == 0)
            {
                throw new ArgumentException(
                    "The NCS resource contains no data.",
                    "ncsBytes");
            }

            if (String.IsNullOrWhiteSpace(workingDirectory))
            {
                throw new ArgumentException("workingDirectory");
            }

            int gameNumber = NormalizeGameNumber(kotorVersionIndex);

            string cleanFilename = GetSafeFileName(
                filename,
                "script.ncs");

            string baseName = Path.GetFileNameWithoutExtension(
                cleanFilename);

            if (String.IsNullOrWhiteSpace(resref))
            {
                resref = baseName;
            }

            ReportProgress(
                progressCallback,
                "Checking installed NCS decompiler plugins.",
                5);

            pluginManager.LoadPlugins();

            clsPluginDefinition plugin =
                pluginManager.FindPluginForResource(
                    ResourceExtension,
                    DecompileAction);

            if (plugin == null)
            {
                throw new InvalidOperationException(
                    "No installed plugin is registered for " +
                    ".ncs / decompile.");
            }

            if (!pluginManager.ValidatePluginFiles(plugin))
            {
                throw new InvalidOperationException(
                    "The NCS decompiler is missing required files:" +
                    Environment.NewLine +
                    String.Join(
                        Environment.NewLine,
                        pluginManager.GetMissingRequiredFiles(plugin)
                            .ToArray()));
            }

            ReportProgress(
                progressCallback,
                "Creating NCS decompile workspace.",
                15);

            // Each operation receives its own workspace to prevent
            // collisions between scripts with identical resource names.

            string operationDirectory = Path.Combine(
                Path.GetFullPath(workingDirectory),
                Guid.NewGuid().ToString("N"));

            Directory.CreateDirectory(operationDirectory);

            string inputPath = Path.Combine(
                operationDirectory,
                baseName + ".ncs");

            string outputPath = Path.Combine(
                operationDirectory,
                "decomp_" + baseName + ".nss");

            ReportProgress(
                progressCallback,
                "Writing temporary NCS resource.",
                25);

            File.WriteAllBytes(inputPath, ncsBytes);

            ReportProgress(
                progressCallback,
                "Executing " + plugin.Name + ".",
                40);

            clsPluginExecutionResult execution =
                pluginManager.ExecutePlugin(
                    plugin,
                    inputPath,
                    outputPath,
                    gameNumber,
                    cleanFilename,
                    resref,
                    ResourceExtension,
                    DecompileAction);

            execution.EnsureSuccess();

            if (!execution.ProcessCompleted)
            {
                throw new InvalidOperationException(
                    "The NCS decompiler did not wait for completion.");
            }

            if (!File.Exists(outputPath))
            {
                throw new FileNotFoundException(
                    "The decompiler did not produce an NSS file.",
                    outputPath);
            }

            ReportProgress(
                progressCallback,
                "Reading decompiled NSS source.",
                90);

            string sourceText = ReadTextFile(outputPath);

            clsNCSDecompileResult result =
                new clsNCSDecompileResult(
                    cleanFilename,
                    resref,
                    kotorVersionIndex,
                    gameNumber,
                    operationDirectory,
                    inputPath,
                    outputPath,
                    sourceText,
                    execution);

            ReportProgress(
                progressCallback,
                "NCS decompilation complete.",
                100);

            return result;
        }

        /// <summary>
        /// Decompiles an NCS resource from a physical file.
        /// </summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <returns>The resulting <c>clsNCSDecompileResult</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static clsNCSDecompileResult DecompileFile(
            string filePath,
            int kotorVersionIndex)
        {
            if (String.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("filePath");
            }

            return Decompile(
                File.ReadAllBytes(filePath),
                Path.GetFileName(filePath),
                Path.GetFileNameWithoutExtension(filePath),
                kotorVersionIndex);
        }

        /// <summary>
        /// Returns the default NCS decompilation working directory.
        /// </summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static string GetNCSWorkingDirectory()
        {
            return Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "Odyssey",
                "Working",
                "NCSDecompile");
        }

        /// <summary>
        /// Converts an internal game index to an external plugin
        /// game number.
        /// </summary>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static int NormalizeGameNumber(int kotorVersionIndex)
        {
            switch (kotorVersionIndex)
            {
                case 0:
                    return 1;

                case 1:
                    return 2;

                default:
                    throw new ArgumentOutOfRangeException(
                        "kotorVersionIndex",
                        "Expected game index 0 or 1.");
            }
        }

        /// <summary>Gets safe file name.</summary>
        /// <param name="filename">The file-system path used by this operation.</param>
        /// <param name="fallbackFileName">The fallback file name value.</param>
        /// <returns>The value of <c>baseName + &quot;.ncs&quot;</c>.</returns>
        public static string GetSafeFileName(
            string filename,
            string fallbackFileName)
        {
            string result = String.IsNullOrWhiteSpace(filename)
                ? fallbackFileName
                : filename.Trim();

            result = result.Replace('\\', '/');

            int separator = result.LastIndexOf('/');

            if (separator >= 0)
            {
                result = result.Substring(separator + 1);
            }

            foreach (char invalid in Path.GetInvalidFileNameChars())
            {
                result = result.Replace(invalid, '_');
            }

            result = result.Trim().TrimEnd('.');

            if (String.IsNullOrWhiteSpace(result))
            {
                result = "script.ncs";
            }

            string baseName = Path.GetFileNameWithoutExtension(result);

            if (String.IsNullOrWhiteSpace(baseName))
            {
                baseName = "script";
            }

            string deviceName = baseName.Split('.')[0].ToUpperInvariant();

            if (deviceName == "CON" ||
                deviceName == "PRN" ||
                deviceName == "AUX" ||
                deviceName == "NUL" ||
                System.Text.RegularExpressions.Regex.IsMatch(
                    deviceName, @"^(COM|LPT)[1-9]$"))
            {
                baseName = "_" + baseName;
            }

            return baseName + ".ncs";
        }

        /// <summary>Reads text file.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <returns>The value of <c>reader.ReadToEnd()</c>.</returns>
        public static string ReadTextFile(string filePath)
        {
            using (StreamReader reader = new StreamReader(
                filePath,
                Encoding.GetEncoding(1252),
                true))
            {
                return reader.ReadToEnd();
            }
        }

        /// <summary>Performs the report progress operation.</summary>
        /// <param name="callback">The callback callback.</param>
        /// <param name="status">The status value.</param>
        /// <param name="progressValue">The progress value value.</param>
        private static void ReportProgress(
            Action<clsPluginProgressEventArgs> callback,
            string status,
            int progressValue)
        {
            if (callback != null)
            {
                callback(
                    new clsPluginProgressEventArgs(
                        "Decompiling NCS Script",
                        status,
                        progressValue));
            }
        }
    }
}