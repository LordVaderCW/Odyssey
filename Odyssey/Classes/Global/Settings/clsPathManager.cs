// Odyssey SDK: clsPathManager.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Security;
using Microsoft.Win32;

namespace Odyssey.Classes.Global.Settings
{
    /// <summary>Provides path manager functionality in the Odyssey.Classes.Global.Settings namespace.</summary>
    public sealed class clsPathManager
    {
        #region Constants

        /// <summary>Stores the kotor1 version index.</summary>
        public const int Kotor1VersionIndex = 0;
        /// <summary>Stores the kotor2 version index.</summary>
        public const int Kotor2VersionIndex = 1;

        /// <summary>Stores the kotor1 steam app id.</summary>
        public const string Kotor1SteamAppID = "32370";
        /// <summary>Stores the kotor2 steam app id.</summary>
        public const string Kotor2SteamAppID = "208580";

        /// <summary>Stores the kotor1 executable.</summary>
        public const string Kotor1Executable = "swkotor.exe";
        /// <summary>Stores the kotor2 executable.</summary>
        public const string Kotor2Executable = "swkotor2.exe";

        /// <summary>Stores the chitin file name.</summary>
        public const string ChitinFileName = "chitin.key";

        #endregion

        #region Fields

        /// <summary>Stores the options.</summary>
        private Options _options;

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>clsPathManager</c>.</summary>
        public clsPathManager()
            : this(UserSettings.GetSettings())
        {
        }

        /// <summary>Initializes a new instance of <c>clsPathManager</c>.</summary>
        /// <param name="options">The options value.</param>
        public clsPathManager(Options options)
        {
            LoadSettings(options);
        }

        #endregion

        #region Properties

        /// <summary>Gets the current options.</summary>
        public Options CurrentOptions
        {
            get { return this._options; }
        }

        /// <summary>Gets or sets the kotor1 path.</summary>
        public string Kotor1Path { get; set; }

        /// <summary>Gets or sets the kotor2 path.</summary>
        public string Kotor2Path { get; set; }

        /// <summary>Gets or sets the import path.</summary>
        public string ImportPath { get; set; }

        /// <summary>Gets or sets the save path.</summary>
        public string SavePath { get; set; }

        /// <summary>Gets or sets the model export path.</summary>
        public string ModelExportPath { get; set; }

        /// <summary>Gets whether this object has kotor1.</summary>
        public bool HasKotor1
        {
            get
            {
                return IsValidGamePath(
                    this.Kotor1Path,
                    Kotor1VersionIndex);
            }
        }

        /// <summary>Gets whether this object has kotor2.</summary>
        public bool HasKotor2
        {
            get
            {
                return IsValidGamePath(
                    this.Kotor2Path,
                    Kotor2VersionIndex);
            }
        }

        /// <summary>Gets whether this object has any game.</summary>
        public bool HasAnyGame
        {
            get { return this.HasKotor1 || this.HasKotor2; }
        }

        /// <summary>Gets whether this object has both games.</summary>
        public bool HasBothGames
        {
            get { return this.HasKotor1 && this.HasKotor2; }
        }

        /// <summary>Gets whether this object has only one game.</summary>
        public bool HasOnlyOneGame
        {
            get { return this.HasKotor1 != this.HasKotor2; }
        }

        /// <summary>Gets the installed game count.</summary>
        public int InstalledGameCount
        {
            get
            {
                int count = 0;

                if (this.HasKotor1)
                {
                    count++;
                }

                if (this.HasKotor2)
                {
                    count++;
                }

                return count;
            }
        }

        #endregion

        #region Settings Management

        /// <summary>Creates new.</summary>
        public void CreateNew()
        {
            LoadSettings(UserSettings.GetSettings());
        }

        /// <summary>Loads settings.</summary>
        public void LoadSettings()
        {
            LoadSettings(UserSettings.GetSettings());
        }

        /// <summary>Loads settings.</summary>
        /// <param name="options">The options value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: options.</exception>
        public void LoadSettings(Options options)
        {
            if (options == null)
            {
                throw new ArgumentNullException("options");
            }

            this._options = options;

            this.Kotor1Path = NormaliseGamePath(
                options.KotorLocation(0));

            this.Kotor2Path = NormaliseGamePath(
                options.KotorLocation(1));

            this.ImportPath = NormaliseGamePath(
                options.defaultImportLocation);

            this.SavePath = NormaliseGamePath(
                options.defaultSaveLocation);

            this.ModelExportPath = NormaliseGamePath(
                options.ModelExportLocation);
        }

        /// <summary>Applies settings.</summary>
        /// <exception cref="InvalidOperationException">An explicit check fails: No settings instance has been loaded..</exception>
        public void ApplySettings()
        {
            if (this._options == null)
            {
                throw new InvalidOperationException(
                    "No settings instance has been loaded.");
            }

            ApplySettings(this._options);
        }

        /// <summary>Applies settings.</summary>
        /// <param name="options">The options value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: options.</exception>
        public void ApplySettings(Options options)
        {
            if (options == null)
            {
                throw new ArgumentNullException("options");
            }

            options.defaultKotORLocation =
                NormaliseGamePath(this.Kotor1Path);

            options.defaultKotORLocation2 =
                NormaliseGamePath(this.Kotor2Path);

            options.defaultImportLocation =
                NormaliseGamePath(this.ImportPath);

            options.defaultSaveLocation =
                NormaliseGamePath(this.SavePath);

            options.ModelExportLocation =
                NormaliseGamePath(this.ModelExportPath);

            this._options = options;
        }

        /// <summary>Saves settings.</summary>
        public void SaveSettings()
        {
            ApplySettings();

            clsOptionsValidator.SaveValidated(this._options);
        }

        /// <summary>Reloads settings.</summary>
        public void ReloadSettings()
        {
            LoadSettings();
        }

        #endregion

        #region Game Path Management

        /// <summary>Gets game path.</summary>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public string GetGamePath(int kotorVersionIndex)
        {
            ValidateGameVersion(kotorVersionIndex);

            if (kotorVersionIndex == Kotor1VersionIndex)
            {
                return this.Kotor1Path;
            }

            return this.Kotor2Path;
        }

        /// <summary>Sets game path.</summary>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <param name="gamePath">The game path value.</param>
        public void SetGamePath(
            int kotorVersionIndex,
            string gamePath)
        {
            ValidateGameVersion(kotorVersionIndex);

            gamePath = NormaliseGamePath(gamePath);

            if (kotorVersionIndex == Kotor1VersionIndex)
            {
                this.Kotor1Path = gamePath;
            }
            else
            {
                this.Kotor2Path = gamePath;
            }
        }

        /// <summary>Evaluates the IsGameInstalled predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <returns>The value of <c>IsValidGamePath( GetGamePath(kotorVersionIndex), kotorVersionIndex)</c>.</returns>
        public bool IsGameInstalled(int kotorVersionIndex)
        {
            ValidateGameVersion(kotorVersionIndex);

            return IsValidGamePath(
                GetGamePath(kotorVersionIndex),
                kotorVersionIndex);
        }

        /// <summary>Gets installed game versions.</summary>
        /// <returns>The value of <c>versions.ToArray()</c>.</returns>
        public int[] GetInstalledGameVersions()
        {
            List<int> versions = new List<int>();

            if (this.HasKotor1)
            {
                versions.Add(Kotor1VersionIndex);
            }

            if (this.HasKotor2)
            {
                versions.Add(Kotor2VersionIndex);
            }

            return versions.ToArray();
        }

        /// <summary>Gets only installed game version.</summary>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public int GetOnlyInstalledGameVersion()
        {
            if (this.HasKotor1 && !this.HasKotor2)
            {
                return Kotor1VersionIndex;
            }

            if (this.HasKotor2 && !this.HasKotor1)
            {
                return Kotor2VersionIndex;
            }

            return -1;
        }

        /// <summary>Clears game path.</summary>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        public void ClearGamePath(int kotorVersionIndex)
        {
            SetGamePath(kotorVersionIndex, String.Empty);
        }

        #endregion

        #region Game Resource Paths

        /// <summary>Gets chitin path.</summary>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <returns>The value of <c>GetGameResourcePath( kotorVersionIndex, ChitinFileName)</c>.</returns>
        public string GetChitinPath(int kotorVersionIndex)
        {
            return GetGameResourcePath(
                kotorVersionIndex,
                ChitinFileName);
        }

        /// <summary>Gets dialog tlk path.</summary>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <returns>The value of <c>GetGameResourcePath( kotorVersionIndex, &quot;dialog.tlk&quot;)</c>.</returns>
        public string GetDialogTlkPath(int kotorVersionIndex)
        {
            return GetGameResourcePath(
                kotorVersionIndex,
                "dialog.tlk");
        }

        /// <summary>Gets override path.</summary>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <returns>The value of <c>GetGameResourcePath( kotorVersionIndex, &quot;Override&quot;)</c>.</returns>
        public string GetOverridePath(int kotorVersionIndex)
        {
            return GetGameResourcePath(
                kotorVersionIndex,
                "Override");
        }

        /// <summary>Gets modules path.</summary>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <returns>The value of <c>GetGameResourcePath( kotorVersionIndex, &quot;Modules&quot;)</c>.</returns>
        public string GetModulesPath(int kotorVersionIndex)
        {
            return GetGameResourcePath(
                kotorVersionIndex,
                "Modules");
        }

        /// <summary>Gets data path.</summary>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <returns>The value of <c>GetGameResourcePath( kotorVersionIndex, &quot;Data&quot;)</c>.</returns>
        public string GetDataPath(int kotorVersionIndex)
        {
            return GetGameResourcePath(
                kotorVersionIndex,
                "Data");
        }

        /// <summary>Gets rims path.</summary>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <returns>The value of <c>GetGameResourcePath( kotorVersionIndex, &quot;Rims&quot;)</c>.</returns>
        public string GetRimsPath(int kotorVersionIndex)
        {
            return GetGameResourcePath(
                kotorVersionIndex,
                "Rims");
        }

        /// <summary>Gets texture packs path.</summary>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <returns>The value of <c>GetGameResourcePath( kotorVersionIndex, &quot;TexturePacks&quot;)</c>.</returns>
        public string GetTexturePacksPath(int kotorVersionIndex)
        {
            return GetGameResourcePath(
                kotorVersionIndex,
                "TexturePacks");
        }

        /// <summary>Gets stream sounds path.</summary>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <returns>The value of <c>GetGameResourcePath( kotorVersionIndex, &quot;StreamSounds&quot;)</c>.</returns>
        public string GetStreamSoundsPath(int kotorVersionIndex)
        {
            return GetGameResourcePath(
                kotorVersionIndex,
                "StreamSounds");
        }

        /// <summary>Gets stream music path.</summary>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <returns>The value of <c>GetGameResourcePath( kotorVersionIndex, &quot;StreamMusic&quot;)</c>.</returns>
        public string GetStreamMusicPath(int kotorVersionIndex)
        {
            return GetGameResourcePath(
                kotorVersionIndex,
                "StreamMusic");
        }

        /// <summary>Gets executable path.</summary>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <returns>The value of <c>GetGameResourcePath( kotorVersionIndex, executable)</c>.</returns>
        public string GetExecutablePath(int kotorVersionIndex)
        {
            ValidateGameVersion(kotorVersionIndex);

            string executable =
                kotorVersionIndex == Kotor1VersionIndex
                ? Kotor1Executable
                : Kotor2Executable;

            return GetGameResourcePath(
                kotorVersionIndex,
                executable);
        }

        /// <summary>Gets game resource path.</summary>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <param name="relativePath">The relative path value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: A relative resource path is required.; The resource path must be relative.; The resource path is outside the game directory..</exception>
        public string GetGameResourcePath(
            int kotorVersionIndex,
            string relativePath)
        {
            ValidateGameVersion(kotorVersionIndex);

            if (String.IsNullOrWhiteSpace(relativePath))
            {
                throw new ArgumentException(
                    "A relative resource path is required.",
                    "relativePath");
            }

            if (Path.IsPathRooted(relativePath))
            {
                throw new ArgumentException(
                    "The resource path must be relative.",
                    "relativePath");
            }

            string gamePath = GetGamePath(kotorVersionIndex);

            if (String.IsNullOrWhiteSpace(gamePath))
            {
                return String.Empty;
            }

            string root = Path.GetFullPath(gamePath);

            string fullPath = Path.GetFullPath(
                Path.Combine(root, relativePath));

            string rootPrefix = root;

            if (!rootPrefix.EndsWith(
                Path.DirectorySeparatorChar.ToString()))
            {
                rootPrefix += Path.DirectorySeparatorChar;
            }

            if (!fullPath.StartsWith(
                rootPrefix,
                StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException(
                    "The resource path is outside the game directory.",
                    "relativePath");
            }

            return fullPath;
        }

        #endregion

        #region Path Validation

        /// <summary>Validates game version.</summary>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: kotorVersionIndex.</exception>
        public static void ValidateGameVersion(
            int kotorVersionIndex)
        {
            if (kotorVersionIndex != Kotor1VersionIndex &&
                kotorVersionIndex != Kotor2VersionIndex)
            {
                throw new ArgumentOutOfRangeException(
                    "kotorVersionIndex",
                    "The game version must be 0 or 1.");
            }
        }

        /// <summary>Performs the normalise game path operation.</summary>
        /// <param name="gamePath">The game path value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static string NormaliseGamePath(string gamePath)
        {
            if (String.IsNullOrWhiteSpace(gamePath))
            {
                return String.Empty;
            }

            gamePath = gamePath.Trim().Trim('"');

            gamePath = Environment.ExpandEnvironmentVariables(
                gamePath);

            gamePath = gamePath.Replace(
                Path.AltDirectorySeparatorChar,
                Path.DirectorySeparatorChar);

            string root = Path.GetPathRoot(gamePath);

            int minimumLength = String.IsNullOrEmpty(root)
                ? 0
                : root.Length;

            while (gamePath.Length > minimumLength &&
                   gamePath.EndsWith(
                       Path.DirectorySeparatorChar.ToString()))
            {
                gamePath = gamePath.Substring(
                    0,
                    gamePath.Length - 1);
            }

            return gamePath;
        }

        /// <summary>Performs the safe directory exists operation.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static bool SafeDirectoryExists(string path)
        {
            if (String.IsNullOrWhiteSpace(path))
            {
                return false;
            }

            return Directory.Exists(path);
        }

        /// <summary>Performs the safe file exists operation.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static bool SafeFileExists(string path)
        {
            if (String.IsNullOrWhiteSpace(path))
            {
                return false;
            }

            return File.Exists(path);
        }

        /// <summary>Evaluates the HasChitinKey predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="gamePath">The game path value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static bool HasChitinKey(string gamePath)
        {
            if (String.IsNullOrWhiteSpace(gamePath))
            {
                return false;
            }

            try
            {
                gamePath = NormaliseGamePath(gamePath);

                return SafeFileExists(
                    Path.Combine(gamePath, ChitinFileName));
            }
            catch (ArgumentException)
            {
                return false;
            }
        }

        /// <summary>Evaluates the IsValidGamePath predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="gamePath">The game path value.</param>
        /// <returns>The value of <c>HasChitinKey(gamePath)</c>.</returns>
        public static bool IsValidGamePath(string gamePath)
        {
            return HasChitinKey(gamePath);
        }

        /// <summary>Evaluates the IsValidGamePath predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="gamePath">The game path value.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static bool IsValidGamePath(
            string gamePath,
            int kotorVersionIndex)
        {
            ValidateGameVersion(kotorVersionIndex);

            if (!HasChitinKey(gamePath))
            {
                return false;
            }

            gamePath = NormaliseGamePath(gamePath);

            string executable =
                kotorVersionIndex == Kotor1VersionIndex
                ? Kotor1Executable
                : Kotor2Executable;

            return SafeFileExists(
                Path.Combine(gamePath, executable));
        }

        /// <summary>Evaluates the IsValidDirectory predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <returns>The value of <c>SafeDirectoryExists(path)</c>.</returns>
        public static bool IsValidDirectory(string path)
        {
            return SafeDirectoryExists(path);
        }

        /// <summary>Evaluates the IsValidFile predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <returns>The value of <c>SafeFileExists(path)</c>.</returns>
        public static bool IsValidFile(string path)
        {
            return SafeFileExists(path);
        }

        #endregion

        #region Working Directories

        /// <summary>Checks working directories.</summary>
        public void EnsureWorkingDirectories()
        {
            EnsureDirectory(this.ImportPath);
            EnsureDirectory(this.SavePath);
            EnsureDirectory(this.ModelExportPath);
        }

        /// <summary>Checks directory.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        public static void EnsureDirectory(string path)
        {
            if (String.IsNullOrWhiteSpace(path))
            {
                return;
            }

            Directory.CreateDirectory(
                NormaliseGamePath(path));
        }

        /// <summary>Gets invalid configured paths.</summary>
        /// <returns>The value of <c>invalidPaths.ToArray()</c>.</returns>
        public string[] GetInvalidConfiguredPaths()
        {
            List<string> invalidPaths = new List<string>();

            if (!String.IsNullOrWhiteSpace(this.Kotor1Path) &&
                !this.HasKotor1)
            {
                invalidPaths.Add("Kotor1Path");
            }

            if (!String.IsNullOrWhiteSpace(this.Kotor2Path) &&
                !this.HasKotor2)
            {
                invalidPaths.Add("Kotor2Path");
            }

            if (!String.IsNullOrWhiteSpace(this.ImportPath) &&
                !SafeDirectoryExists(this.ImportPath))
            {
                invalidPaths.Add("ImportPath");
            }

            if (!String.IsNullOrWhiteSpace(this.SavePath) &&
                !SafeDirectoryExists(this.SavePath))
            {
                invalidPaths.Add("SavePath");
            }

            if (!String.IsNullOrWhiteSpace(this.ModelExportPath) &&
                !SafeDirectoryExists(this.ModelExportPath))
            {
                invalidPaths.Add("ModelExportPath");
            }

            return invalidPaths.ToArray();
        }

        #endregion

        #region Path Collection Helpers

        /// <summary>Adds unique path.</summary>
        /// <param name="paths">The paths value.</param>
        /// <param name="path">The file-system path used by this operation.</param>
        private static void AddUniquePath(
            List<string> paths,
            string path)
        {
            if (String.IsNullOrWhiteSpace(path))
            {
                return;
            }

            try
            {
                path = NormaliseGamePath(path);

                if (!SafeDirectoryExists(path))
                {
                    return;
                }

                path = Path.GetFullPath(path);

                foreach (string existingPath in paths)
                {
                    if (String.Equals(
                        existingPath,
                        path,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        return;
                    }
                }

                paths.Add(path);
            }
            catch (ArgumentException)
            {
            }
            catch (IOException)
            {
            }
            catch (SecurityException)
            {
            }
            catch (NotSupportedException)
            {
            }
        }

        /// <summary>Gets fixed drive roots.</summary>
        /// <returns>The value of <c>roots.ToArray()</c>.</returns>
        public static string[] GetFixedDriveRoots()
        {
            List<string> roots = new List<string>();

            foreach (DriveInfo drive in DriveInfo.GetDrives())
            {
                try
                {
                    if (drive.IsReady &&
                        drive.DriveType == DriveType.Fixed)
                    {
                        AddUniquePath(
                            roots,
                            drive.RootDirectory.FullName);
                    }
                }
                catch (IOException)
                {
                }
                catch (UnauthorizedAccessException)
                {
                }
            }

            return roots.ToArray();
        }

        #endregion

        #region Registry Detection

        /// <summary>Attempts to registry path.</summary>
        /// <param name="hive">The hive value.</param>
        /// <param name="registryPath">The registry path value.</param>
        /// <param name="valueName">The value name value.</param>
        /// <param name="valueIsFile">The value is file value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static string TryRegistryPath(
            RegistryKey hive,
            string registryPath,
            string valueName,
            bool valueIsFile)
        {
            try
            {
                using (RegistryKey key =
                    hive.OpenSubKey(registryPath))
                {
                    if (key == null)
                    {
                        return String.Empty;
                    }

                    object value = key.GetValue(valueName);

                    if (value == null)
                    {
                        return String.Empty;
                    }

                    string detectedPath =
                        NormaliseGamePath(
                            Convert.ToString(value));

                    if (valueIsFile)
                    {
                        detectedPath = Path.GetDirectoryName(
                            detectedPath);
                    }

                    if (SafeDirectoryExists(detectedPath))
                    {
                        return NormaliseGamePath(detectedPath);
                    }
                }
            }
            catch (SecurityException)
            {
            }
            catch (UnauthorizedAccessException)
            {
            }
            catch (IOException)
            {
            }
            catch (ArgumentException)
            {
            }

            return String.Empty;
        }

        /// <summary>Attempts to game registry path.</summary>
        /// <param name="hive">The hive value.</param>
        /// <param name="registryPath">The registry path value.</param>
        /// <param name="valueName">The value name value.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static string TryGameRegistryPath(
            RegistryKey hive,
            string registryPath,
            string valueName,
            int kotorVersionIndex)
        {
            string detectedPath = TryRegistryPath(
                hive,
                registryPath,
                valueName,
                false);

            if (IsValidGamePath(
                detectedPath,
                kotorVersionIndex))
            {
                return detectedPath;
            }

            return String.Empty;
        }

        /// <summary>Performs the detect registry game path operation.</summary>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static string DetectRegistryGamePath(
            int kotorVersionIndex)
        {
            ValidateGameVersion(kotorVersionIndex);

            string[] registryPaths;

            if (kotorVersionIndex == Kotor1VersionIndex)
            {
                registryPaths = new string[]
                {
                    @"SOFTWARE\BioWare\SW\KOTOR",
                    @"SOFTWARE\WOW6432Node\BioWare\SW\KOTOR"
                };
            }
            else
            {
                registryPaths = new string[]
                {
                    @"SOFTWARE\LucasArts\KotOR2",
                    @"SOFTWARE\WOW6432Node\LucasArts\KotOR2"
                };
            }

            RegistryView[] views = new RegistryView[]
            {
                RegistryView.Registry32,
                RegistryView.Registry64
            };

            foreach (RegistryView view in views)
            {
                try
                {
                    using (RegistryKey hive =
                        RegistryKey.OpenBaseKey(
                            RegistryHive.LocalMachine,
                            view))
                    {
                        foreach (string registryPath
                            in registryPaths)
                        {
                            string detectedPath =
                                TryGameRegistryPath(
                                    hive,
                                    registryPath,
                                    "Path",
                                    kotorVersionIndex);

                            if (detectedPath.Length > 0)
                            {
                                return detectedPath;
                            }
                        }
                    }
                }
                catch (SecurityException)
                {
                }
                catch (UnauthorizedAccessException)
                {
                }
                catch (IOException)
                {
                }
                catch (ArgumentException)
                {
                }
            }

            return String.Empty;
        }

        #endregion

        #region Steam VDF Parsing

        /// <summary>Extracts vdf value.</summary>
        /// <param name="line">The line value.</param>
        /// <param name="keyName">The key name value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static string ExtractVdfValue(
            string line,
            string keyName)
        {
            if (String.IsNullOrEmpty(line) ||
                String.IsNullOrEmpty(keyName))
            {
                return String.Empty;
            }

            string pattern =
                "\"" +
                Regex.Escape(keyName) +
                "\"\\s+\"(?<value>[^\"]+)\"";

            Match match = Regex.Match(
                line,
                pattern,
                RegexOptions.IgnoreCase);

            if (!match.Success)
            {
                return String.Empty;
            }

            return match.Groups["value"].Value.Replace(
                "\\\\",
                "\\");
        }

        /// <summary>Extracts legacy library path.</summary>
        /// <param name="line">The line value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static string ExtractLegacyLibraryPath(
            string line)
        {
            if (String.IsNullOrEmpty(line))
            {
                return String.Empty;
            }

            Match match = Regex.Match(
                line,
                "^\\s*\"\\d+\"\\s+\"(?<path>[^\"]+)\"");

            if (!match.Success)
            {
                return String.Empty;
            }

            string path = match.Groups["path"].Value.Replace(
                "\\\\",
                "\\");

            if (!Path.IsPathRooted(path))
            {
                return String.Empty;
            }

            return path;
        }

        #endregion

        #region Steam Installation Detection

        /// <summary>Gets steam install candidates.</summary>
        /// <returns>The value of <c>steamPaths.ToArray()</c>.</returns>
        public static string[] GetSteamInstallCandidates()
        {
            List<string> steamPaths = new List<string>();

            AddUniquePath(
                steamPaths,
                TryRegistryPath(
                    Registry.CurrentUser,
                    @"Software\Valve\Steam",
                    "SteamPath",
                    false));

            AddUniquePath(
                steamPaths,
                TryRegistryPath(
                    Registry.CurrentUser,
                    @"Software\Valve\Steam",
                    "SteamExe",
                    true));

            AddUniquePath(
                steamPaths,
                TryRegistryPath(
                    Registry.LocalMachine,
                    @"Software\Valve\Steam",
                    "InstallPath",
                    false));

            AddUniquePath(
                steamPaths,
                TryRegistryPath(
                    Registry.LocalMachine,
                    @"Software\WOW6432Node\Valve\Steam",
                    "InstallPath",
                    false));

            string[] relativePaths = new string[]
            {
                "Steam",
                "SteamLibrary",
                @"Games\Steam",
                @"Games\SteamLibrary",
                @"Program Files\Steam",
                @"Program Files (x86)\Steam",
                @"Valve\Steam"
            };

            foreach (string driveRoot in GetFixedDriveRoots())
            {
                foreach (string relativePath in relativePaths)
                {
                    AddUniquePath(
                        steamPaths,
                        Path.Combine(driveRoot, relativePath));
                }
            }

            return steamPaths.ToArray();
        }

        /// <summary>Gets steam library folders from steam path.</summary>
        /// <param name="steamPath">The steam path value.</param>
        /// <returns>The resulting <c>string[]</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static string[] GetSteamLibraryFoldersFromSteamPath(
            string steamPath)
        {
            List<string> libraries = new List<string>();

            if (String.IsNullOrWhiteSpace(steamPath))
            {
                return libraries.ToArray();
            }

            steamPath = NormaliseGamePath(steamPath);

            AddUniquePath(libraries, steamPath);

            string libraryFoldersFile = Path.Combine(
                steamPath,
                @"steamapps\libraryfolders.vdf");

            if (!SafeFileExists(libraryFoldersFile))
            {
                return libraries.ToArray();
            }

            try
            {
                string[] lines = File.ReadAllLines(
                    libraryFoldersFile);

                foreach (string line in lines)
                {
                    string detectedPath =
                        ExtractVdfValue(line, "path");

                    if (String.IsNullOrEmpty(detectedPath))
                    {
                        detectedPath =
                            ExtractLegacyLibraryPath(line);
                    }

                    AddUniquePath(libraries, detectedPath);
                }
            }
            catch (IOException)
            {
            }
            catch (UnauthorizedAccessException)
            {
            }
            catch (SecurityException)
            {
            }

            return libraries.ToArray();
        }

        /// <summary>Gets all steam libraries.</summary>
        /// <returns>The value of <c>libraries.ToArray()</c>.</returns>
        public static string[] GetAllSteamLibraries()
        {
            List<string> libraries = new List<string>();

            foreach (string steamPath
                in GetSteamInstallCandidates())
            {
                string[] detectedLibraries =
                    GetSteamLibraryFoldersFromSteamPath(
                        steamPath);

                foreach (string libraryPath
                    in detectedLibraries)
                {
                    AddUniquePath(libraries, libraryPath);
                }
            }

            return libraries.ToArray();
        }

        /// <summary>Attempts to steam game path.</summary>
        /// <param name="appID">The app id value.</param>
        /// <param name="defaultFolderNames">The default folder names value.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static string TrySteamGamePath(
            string appID,
            string[] defaultFolderNames,
            int kotorVersionIndex)
        {
            foreach (string libraryPath
                in GetAllSteamLibraries())
            {
                string steamAppsPath = Path.Combine(
                    libraryPath,
                    "steamapps");

                if (!SafeDirectoryExists(steamAppsPath))
                {
                    continue;
                }

                string commonPath = Path.Combine(
                    steamAppsPath,
                    "common");

                string manifestPath = Path.Combine(
                    steamAppsPath,
                    "appmanifest_" + appID + ".acf");

                if (SafeFileExists(manifestPath))
                {
                    try
                    {
                        string[] lines = File.ReadAllLines(
                            manifestPath);

                        foreach (string line in lines)
                        {
                            string installDirectory =
                                ExtractVdfValue(
                                    line,
                                    "installdir");

                            if (String.IsNullOrEmpty(
                                installDirectory))
                            {
                                continue;
                            }

                            if (Path.IsPathRooted(
                                installDirectory) ||
                                installDirectory == "." ||
                                installDirectory == ".." ||
                                installDirectory.IndexOfAny(
                                    new char[] { '\\', '/' }) >= 0)
                            {
                                continue;
                            }

                            string detectedPath =
                                Path.Combine(
                                    commonPath,
                                    installDirectory);

                            if (IsValidGamePath(
                                detectedPath,
                                kotorVersionIndex))
                            {
                                return NormaliseGamePath(
                                    detectedPath);
                            }
                        }
                    }
                    catch (IOException)
                    {
                    }
                    catch (UnauthorizedAccessException)
                    {
                    }
                    catch (SecurityException)
                    {
                    }
                }

                foreach (string folderName
                    in defaultFolderNames)
                {
                    string detectedPath = Path.Combine(
                        commonPath,
                        folderName);

                    if (IsValidGamePath(
                        detectedPath,
                        kotorVersionIndex))
                    {
                        return NormaliseGamePath(
                            detectedPath);
                    }
                }
            }

            return String.Empty;
        }

        #endregion

        #region Common Installation Detection

        /// <summary>Attempts to common game path every drive.</summary>
        /// <param name="relativeCandidates">The relative candidates value.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static string TryCommonGamePathEveryDrive(
            string[] relativeCandidates,
            int kotorVersionIndex)
        {
            foreach (string driveRoot in GetFixedDriveRoots())
            {
                foreach (string relativeCandidate
                    in relativeCandidates)
                {
                    string candidate = Path.Combine(
                        driveRoot,
                        relativeCandidate);

                    if (IsValidGamePath(
                        candidate,
                        kotorVersionIndex))
                    {
                        return NormaliseGamePath(candidate);
                    }
                }
            }

            return String.Empty;
        }

        #endregion

        #region Limited Directory Scanning

        /// <summary>Performs the matches folder hint operation.</summary>
        /// <param name="folderName">The folder name value.</param>
        /// <param name="folderNameHints">The folder name hints value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static bool MatchesFolderHint(
            string folderName,
            string[] folderNameHints)
        {
            foreach (string hint in folderNameHints)
            {
                if (folderName.IndexOf(
                    hint,
                    StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>Attempts to limited folder scan.</summary>
        /// <param name="folderNameHints">The folder name hints value.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static string TryLimitedFolderScan(
            string[] folderNameHints,
            int kotorVersionIndex)
        {
            string[] relativeScanRoots = new string[]
            {
                "Games",
                "Steam",
                "SteamLibrary",
                "GOG Games",
                "Program Files",
                "Program Files (x86)"
            };

            foreach (string driveRoot in GetFixedDriveRoots())
            {
                foreach (string relativeRoot
                    in relativeScanRoots)
                {
                    string scanRoot = Path.Combine(
                        driveRoot,
                        relativeRoot);

                    string detectedPath =
                        TryLimitedFolderScanRecursive(
                            scanRoot,
                            folderNameHints,
                            kotorVersionIndex,
                            0,
                            3);

                    if (detectedPath.Length > 0)
                    {
                        return detectedPath;
                    }
                }
            }

            return String.Empty;
        }

        /// <summary>Attempts to limited folder scan recursive.</summary>
        /// <param name="currentPath">The current path value.</param>
        /// <param name="folderNameHints">The folder name hints value.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <param name="depth">The depth value.</param>
        /// <param name="maximumDepth">The maximum depth value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static string TryLimitedFolderScanRecursive(
            string currentPath,
            string[] folderNameHints,
            int kotorVersionIndex,
            int depth,
            int maximumDepth)
        {
            if (depth > maximumDepth ||
                !SafeDirectoryExists(currentPath))
            {
                return String.Empty;
            }

            try
            {
                FileAttributes attributes =
                    File.GetAttributes(currentPath);

                if ((attributes &
                    FileAttributes.ReparsePoint) != 0)
                {
                    return String.Empty;
                }

                if (IsValidGamePath(
                    currentPath,
                    kotorVersionIndex))
                {
                    string currentFolderName =
                        Path.GetFileName(currentPath);

                    if (MatchesFolderHint(
                        currentFolderName,
                        folderNameHints))
                    {
                        return NormaliseGamePath(
                            currentPath);
                    }
                }

                if (depth >= maximumDepth)
                {
                    return String.Empty;
                }

                string[] directories =
                    Directory.GetDirectories(currentPath);

                foreach (string directoryPath in directories)
                {
                    string folderName =
                        Path.GetFileName(directoryPath);

                    bool worthScanning =
                        MatchesFolderHint(
                            folderName,
                            folderNameHints);

                    if (!worthScanning && depth >= 2)
                    {
                        continue;
                    }

                    string detectedPath =
                        TryLimitedFolderScanRecursive(
                            directoryPath,
                            folderNameHints,
                            kotorVersionIndex,
                            depth + 1,
                            maximumDepth);

                    if (detectedPath.Length > 0)
                    {
                        return detectedPath;
                    }
                }
            }
            catch (IOException)
            {
            }
            catch (UnauthorizedAccessException)
            {
            }
            catch (SecurityException)
            {
            }

            return String.Empty;
        }

        #endregion

        #region KotOR I Detection

        /// <summary>Performs the detect kotor1 path operation.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static string DetectKotor1Path()
        {
            string detectedPath =
                DetectRegistryGamePath(Kotor1VersionIndex);

            if (detectedPath.Length > 0)
            {
                return detectedPath;
            }

            detectedPath = TrySteamGamePath(
                Kotor1SteamAppID,
                new string[]
                {
                    "swkotor",
                    "Star Wars Knights of the Old Republic",
                    "Knights of the Old Republic"
                },
                Kotor1VersionIndex);

            if (detectedPath.Length > 0)
            {
                return detectedPath;
            }

            detectedPath = TryCommonGamePathEveryDrive(
                new string[]
                {
                    @"LucasArts\SWKotOR",
                    @"Program Files\LucasArts\SWKotOR",
                    @"Program Files (x86)\LucasArts\SWKotOR",
                    @"Steam\steamapps\common\swkotor",
                    @"SteamLibrary\steamapps\common\swkotor",
                    @"GOG Games\Star Wars - KotOR",
                    @"GOG Games\Star Wars Knights of the Old Republic",
                    @"Games\Star Wars - KotOR",
                    @"Games\Star Wars Knights of the Old Republic"
                },
                Kotor1VersionIndex);

            if (detectedPath.Length > 0)
            {
                return detectedPath;
            }

            return TryLimitedFolderScan(
                new string[]
                {
                    "kotor",
                    "swkotor",
                    "knights of the old republic"
                },
                Kotor1VersionIndex);
        }

        #endregion

        #region KotOR II Detection

        /// <summary>Performs the detect kotor2 path operation.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static string DetectKotor2Path()
        {
            string detectedPath =
                DetectRegistryGamePath(Kotor2VersionIndex);

            if (detectedPath.Length > 0)
            {
                return detectedPath;
            }

            detectedPath = TrySteamGamePath(
                Kotor2SteamAppID,
                new string[]
                {
                    "Knights of the Old Republic II",
                    "Star Wars Knights of the Old Republic II",
                    "swkotor2"
                },
                Kotor2VersionIndex);

            if (detectedPath.Length > 0)
            {
                return detectedPath;
            }

            detectedPath = TryCommonGamePathEveryDrive(
                new string[]
                {
                    @"LucasArts\SWKotOR2",
                    @"Program Files\LucasArts\SWKotOR2",
                    @"Program Files (x86)\LucasArts\SWKotOR2",
                    @"Steam\steamapps\common\Knights of the Old Republic II",
                    @"SteamLibrary\steamapps\common\Knights of the Old Republic II",
                    @"Steam\steamapps\common\swkotor2",
                    @"SteamLibrary\steamapps\common\swkotor2",
                    @"GOG Games\Star Wars - KotOR2",
                    @"GOG Games\Star Wars Knights of the Old Republic II",
                    @"Games\Star Wars - KotOR2",
                    @"Games\Star Wars Knights of the Old Republic II"
                },
                Kotor2VersionIndex);

            if (detectedPath.Length > 0)
            {
                return detectedPath;
            }

            return TryLimitedFolderScan(
                new string[]
                {
                    "kotor2",
                    "swkotor2",
                    "knights of the old republic ii",
                    "old republic ii"
                },
                Kotor2VersionIndex);
        }

        #endregion

        #region Automatic Detection

        /// <summary>Performs the detect game path operation.</summary>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static string DetectGamePath(
            int kotorVersionIndex)
        {
            ValidateGameVersion(kotorVersionIndex);

            if (kotorVersionIndex == Kotor1VersionIndex)
            {
                return DetectKotor1Path();
            }

            return DetectKotor2Path();
        }

        /// <summary>Performs the auto detect kotor1 operation.</summary>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool AutoDetectKotor1()
        {
            string detectedPath = DetectKotor1Path();

            if (String.IsNullOrEmpty(detectedPath))
            {
                return false;
            }

            this.Kotor1Path = detectedPath;

            return true;
        }

        /// <summary>Performs the auto detect kotor2 operation.</summary>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool AutoDetectKotor2()
        {
            string detectedPath = DetectKotor2Path();

            if (String.IsNullOrEmpty(detectedPath))
            {
                return false;
            }

            this.Kotor2Path = detectedPath;

            return true;
        }

        /// <summary>Performs the auto detect game operation.</summary>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool AutoDetectGame(int kotorVersionIndex)
        {
            ValidateGameVersion(kotorVersionIndex);

            if (kotorVersionIndex == Kotor1VersionIndex)
            {
                return AutoDetectKotor1();
            }

            return AutoDetectKotor2();
        }

        /// <summary>Performs the auto detect all operation.</summary>
        /// <returns>The value of <c>detectedCount</c>.</returns>
        public int AutoDetectAll()
        {
            int detectedCount = 0;

            if (AutoDetectKotor1())
            {
                detectedCount++;
            }

            if (AutoDetectKotor2())
            {
                detectedCount++;
            }

            return detectedCount;
        }

        /// <summary>Performs the auto detect missing games operation.</summary>
        /// <returns>The value of <c>detectedCount</c>.</returns>
        public int AutoDetectMissingGames()
        {
            int detectedCount = 0;

            if (!this.HasKotor1 && AutoDetectKotor1())
            {
                detectedCount++;
            }

            if (!this.HasKotor2 && AutoDetectKotor2())
            {
                detectedCount++;
            }

            return detectedCount;
        }

        #endregion
    }
}