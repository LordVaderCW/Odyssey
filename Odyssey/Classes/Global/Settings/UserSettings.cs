using System;
using System.IO;
using System.Security;
using System.Xml.Serialization;
using Microsoft.Win32;

namespace Odyssey.Classes.Global.Settings
{
    public class UserSettings
    {
        #region Constants

        private const string ApplicationName = "Odyssey";

        private const string SettingsFilename = "settings.xml";

        private const string LegacyRegistryPath =
            @"SOFTWARE\SCM\Kotor Tool";

        #endregion

        #region Settings Path Management

        public static string GetApplicationDirectory()
        {
            return AppDomain.CurrentDomain.BaseDirectory;
        }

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

        public static string GetApplicationSettingsPath()
        {
            return Path.Combine(
                GetSettingsDirectory(),
                SettingsFilename);
        }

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

        public static bool SettingsExist()
        {
            return File.Exists(
                GetApplicationSettingsPath());
        }

        public static bool LegacySettingsExist()
        {
            string legacyPath = GetLegacySettingsPath();

            return !string.IsNullOrEmpty(legacyPath) &&
                   File.Exists(legacyPath);
        }

        #endregion

        #region Default Settings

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

        public static void SaveSettings(
            Options currentSettings)
        {
            SaveSettings(
                currentSettings,
                GetApplicationSettingsPath());
        }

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

        public static Options ResetSettings()
        {
            Options options = CreateDefaultSettings();

            SaveSettings(options);

            return options;
        }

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