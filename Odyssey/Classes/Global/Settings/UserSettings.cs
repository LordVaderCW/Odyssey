// Odyssey SDK: UserSettings.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.IO;
using System.Security;
using System.Xml.Serialization;
using Microsoft.Win32;

namespace Odyssey.Classes.Global.Settings
{
    /// <summary>Provides user settings functionality in the Odyssey.Classes.Global.Settings namespace.</summary>
    public class UserSettings
    {
        #region Constants

        /// <summary>Stores the application name.</summary>
        private const string ApplicationName = "Odyssey";

        /// <summary>Stores the settings filename.</summary>
        private const string SettingsFilename = "settings.xml";

        /// <summary>Stores the legacy registry path.</summary>
        private const string LegacyRegistryPath =
            @"SOFTWARE\SCM\Kotor Tool";

        #endregion

        #region Settings Path Management

        /// <summary>Gets application directory.</summary>
        /// <returns>The value of <c>AppDomain.CurrentDomain.BaseDirectory</c>.</returns>
        public static string GetApplicationDirectory()
        {
            return AppDomain.CurrentDomain.BaseDirectory;
        }

        /// <summary>Gets settings directory.</summary>
        /// <returns>The value of <c>Path.Combine( localApplicationData, ApplicationName)</c>.</returns>
        /// <exception cref="DirectoryNotFoundException">An explicit validation or operation check in this member fails.</exception>
        public static string GetSettingsDirectory()
        {
            string localApplicationData =
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData);

            if (string.IsNullOrEmpty(localApplicationData))
            {
                throw new DirectoryNotFoundException(
                    "The local application data directory " +
                    "could not be resolved.");
            }

            return Path.Combine(
                localApplicationData,
                ApplicationName);
        }

        /// <summary>Gets application settings path.</summary>
        /// <returns>The value of <c>Path.Combine( GetSettingsDirectory(), SettingsFilename)</c>.</returns>
        public static string GetApplicationSettingsPath()
        {
            return Path.Combine(
                GetSettingsDirectory(),
                SettingsFilename);
        }

        /// <summary>Gets legacy settings path.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static string GetLegacySettingsPath()
        {
            string installPath = GetLegacyInstallPath();

            if (string.IsNullOrEmpty(installPath))
            {
                return null;
            }

            return Path.Combine(
                installPath,
                SettingsFilename);
        }

        /// <summary>Gets legacy install path.</summary>
        /// <returns>The value of <c>installPath</c>.</returns>
        private static string GetLegacyInstallPath()
        {
            string installPath = ReadLegacyInstallPath(
                RegistryView.Registry32);

            if (string.IsNullOrEmpty(installPath) &&
                Environment.Is64BitOperatingSystem)
            {
                installPath = ReadLegacyInstallPath(
                    RegistryView.Registry64);
            }

            return installPath;
        }

        /// <summary>Reads legacy install path.</summary>
        /// <param name="registryView">The registry view value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static string ReadLegacyInstallPath(
            RegistryView registryView)
        {
            try
            {
                using (RegistryKey baseKey =
                    RegistryKey.OpenBaseKey(
                        RegistryHive.LocalMachine,
                        registryView))
                {
                    using (RegistryKey registryKey =
                        baseKey.OpenSubKey(LegacyRegistryPath))
                    {
                        if (registryKey == null)
                        {
                            return null;
                        }

                        object installPath =
                            registryKey.GetValue("path");

                        if (installPath == null)
                        {
                            return null;
                        }

                        return Convert.ToString(installPath);
                    }
                }
            }
            catch (SecurityException)
            {
                return null;
            }
            catch (UnauthorizedAccessException)
            {
                return null;
            }
            catch (IOException)
            {
                return null;
            }
        }

        #endregion

        #region Settings Detection

        /// <summary>Performs the settings exist operation.</summary>
        /// <returns>The value of <c>File.Exists( GetApplicationSettingsPath())</c>.</returns>
        public static bool SettingsExist()
        {
            return File.Exists(
                GetApplicationSettingsPath());
        }

        /// <summary>Performs the legacy settings exist operation.</summary>
        /// <returns>The value of <c>!string.IsNullOrEmpty(legacyPath) &amp;&amp; File.Exists(legacyPath)</c>.</returns>
        public static bool LegacySettingsExist()
        {
            string legacyPath = GetLegacySettingsPath();

            return !string.IsNullOrEmpty(legacyPath) &&
                   File.Exists(legacyPath);
        }

        #endregion

        #region Default Settings

        /// <summary>Creates default settings.</summary>
        /// <returns>The value of <c>options</c>.</returns>
        public static Options CreateDefaultSettings()
        {
            Options options = new Options();

            options.defaultSaveLocation =
                GetLegacyInstallPath();

            if (string.IsNullOrWhiteSpace(
                options.defaultSaveLocation))
            {
                options.defaultSaveLocation =
                    GetApplicationDirectory();
            }

            options.defaultSaveLocation =
                EnsureTrailingDirectorySeparator(
                    options.defaultSaveLocation);

            return options;
        }

        /// <summary>Checks trailing directory separator.</summary>
        /// <param name="directoryPath">The directory path value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static string EnsureTrailingDirectorySeparator(
            string directoryPath)
        {
            if (string.IsNullOrEmpty(directoryPath))
            {
                return directoryPath;
            }

            if (!directoryPath.EndsWith(
                    Path.DirectorySeparatorChar.ToString()) &&
                !directoryPath.EndsWith(
                    Path.AltDirectorySeparatorChar.ToString()))
            {
                directoryPath += Path.DirectorySeparatorChar;
            }

            return directoryPath;
        }

        #endregion

        #region Load Settings

        /// <summary>Gets settings.</summary>
        /// <returns>The resulting <c>Options</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static Options GetSettings()
        {
            string settingsPath =
                GetApplicationSettingsPath();

            if (File.Exists(settingsPath))
            {
                return LoadSettings(settingsPath);
            }

            string legacySettingsPath =
                GetLegacySettingsPath();

            if (!string.IsNullOrEmpty(legacySettingsPath) &&
                File.Exists(legacySettingsPath))
            {
                Options options =
                    LoadSettings(legacySettingsPath);

                // Migrate legacy settings without modifying
                // the original KOTOR Tool configuration.

                SaveSettings(options);

                return options;
            }

            return CreateDefaultSettings();
        }

        /// <summary>Loads settings.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <returns>The value of <c>options</c>.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: A settings file path must be specified..</exception>
        /// <exception cref="FileNotFoundException">An explicit check fails: The specified settings file does not exist..</exception>
        /// <exception cref="InvalidDataException">An explicit validation or operation check in this member fails.</exception>
        public static Options LoadSettings(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException(
                    "A settings file path must be specified.",
                    "filePath");
            }

            filePath = Path.GetFullPath(filePath);

            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException(
                    "The specified settings file does not exist.",
                    filePath);
            }

            XmlSerializer xmlSerializer =
                new XmlSerializer(typeof(Options));

            using (FileStream fileStream =
                new FileStream(
                    filePath,
                    FileMode.Open,
                    FileAccess.Read,
                    FileShare.Read))
            {
                Options options =
                    xmlSerializer.Deserialize(fileStream)
                    as Options;

                if (options == null)
                {
                    throw new InvalidDataException(
                        "The settings file does not contain " +
                        "a valid Odyssey configuration.");
                }

                return options;
            }
        }

        /// <summary>Attempts to get settings.</summary>
        /// <param name="options">Receives options when the operation returns; inspect the result before using this value.</param>
        /// <param name="error">Receives error when the operation returns; inspect the result before using this value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static bool TryGetSettings(
            out Options options,
            out Exception error)
        {
            try
            {
                options = GetSettings();
                error = null;

                return true;
            }
            catch (Exception ex)
            {
                options = null;
                error = ex;

                return false;
            }
        }

        #endregion

        #region Save Settings

        /// <summary>Saves settings.</summary>
        /// <param name="currentSettings">The current settings value.</param>
        public static void SaveSettings(
            Options currentSettings)
        {
            SaveSettings(
                currentSettings,
                GetApplicationSettingsPath());
        }

        /// <summary>Saves settings.</summary>
        /// <param name="currentSettings">The current settings value.</param>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: currentSettings.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: A settings file path must be specified..</exception>
        public static void SaveSettings(
            Options currentSettings,
            string filePath)
        {
            if (currentSettings == null)
            {
                throw new ArgumentNullException(
                    "currentSettings");
            }

            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException(
                    "A settings file path must be specified.",
                    "filePath");
            }

            filePath = Path.GetFullPath(filePath);

            string directoryPath =
                Path.GetDirectoryName(filePath);

            if (!Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
            }

            string temporaryPath = Path.Combine(
                directoryPath,
                Guid.NewGuid().ToString("N") + ".tmp");

            try
            {
                XmlSerializer xmlSerializer =
                    new XmlSerializer(typeof(Options));

                using (FileStream fileStream =
                    new FileStream(
                        temporaryPath,
                        FileMode.CreateNew,
                        FileAccess.Write,
                        FileShare.None))
                {
                    xmlSerializer.Serialize(
                        fileStream,
                        currentSettings);

                    fileStream.Flush(true);
                }

                // Replace the existing configuration only
                // after serialization has completed.

                if (File.Exists(filePath))
                {
                    File.Replace(
                        temporaryPath,
                        filePath,
                        null);
                }
                else
                {
                    File.Move(
                        temporaryPath,
                        filePath);
                }
            }
            finally
            {
                if (File.Exists(temporaryPath))
                {
                    File.Delete(temporaryPath);
                }
            }
        }

        /// <summary>Attempts to save settings.</summary>
        /// <param name="currentSettings">The current settings value.</param>
        /// <param name="error">Receives error when the operation returns; inspect the result before using this value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static bool TrySaveSettings(
            Options currentSettings,
            out Exception error)
        {
            try
            {
                SaveSettings(currentSettings);

                error = null;

                return true;
            }
            catch (Exception ex)
            {
                error = ex;

                return false;
            }
        }

        #endregion

        #region Reset Settings

        /// <summary>Resets settings.</summary>
        /// <returns>The value of <c>options</c>.</returns>
        public static Options ResetSettings()
        {
            Options options = CreateDefaultSettings();

            SaveSettings(options);

            return options;
        }

        /// <summary>Deletes settings.</summary>
        public static void DeleteSettings()
        {
            string settingsPath =
                GetApplicationSettingsPath();

            if (File.Exists(settingsPath))
            {
                File.Delete(settingsPath);
            }
        }

        #endregion
    }
}