// Odyssey SDK: ModuleEditorProjectSettings.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace Odyssey.Classes.Systems.Editor.Modules
{
    /// <summary>
    /// Provides persistent XML configuration management
    /// for module editor projects.
    /// </summary>
    public static class ModuleEditorProjectSettings
    {
        #region Constants

        /// <summary>
        /// Defines the standard module project settings filename.
        /// </summary>
        public const string SettingsFileName = "project settings.xml";

        #endregion

        #region Private Fields

        /// <summary>Stores the settings serializer.</summary>
        private static readonly XmlSerializer SettingsSerializer =
            new XmlSerializer(typeof(ModuleEditorProjectOptions));

        /// <summary>Stores the serialization lock.</summary>
        private static readonly object SerializationLock =
            new object();

        #endregion

        #region Path Management

        /// <summary>
        /// Returns the absolute path to a project's settings file.
        /// </summary>
        /// <param name="projectDirectory">
        /// Directory containing the module project.
        /// </param>
        /// <returns>The value of <c>Path.Combine( Path.GetFullPath(projectDirectory), SettingsFileName)</c>.</returns>
        public static string GetSettingsFilePath(
            string projectDirectory)
        {
            if (string.IsNullOrWhiteSpace(projectDirectory))
            {
                throw new ArgumentException(
                    "A project directory must be specified.",
                    "projectDirectory");
            }

            return Path.Combine(
                Path.GetFullPath(projectDirectory),
                SettingsFileName);
        }

        /// <summary>
        /// Determines whether a project settings file exists.
        /// </summary>
        /// <param name="projectDirectory">The project directory value.</param>
        /// <returns>The value of <c>File.Exists( GetSettingsFilePath(projectDirectory))</c>.</returns>
        public static bool SettingsExist(
            string projectDirectory)
        {
            return File.Exists(
                GetSettingsFilePath(projectDirectory));
        }

        #endregion

        #region Loading

        /// <summary>
        /// Loads the settings associated with a module project.
        /// Returns default settings when no settings file exists.
        /// </summary>
        /// <param name="loadPath">
        /// Directory containing the module project.
        /// </param>
        /// <returns>The resulting <c>ModuleEditorProjectOptions</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static ModuleEditorProjectOptions GetSettings(
            string loadPath)
        {
            string filePath = GetSettingsFilePath(loadPath);

            try
            {
                return LoadSettingsFile(filePath);
            }
            catch (FileNotFoundException)
            {
                return new ModuleEditorProjectOptions();
            }
            catch (DirectoryNotFoundException)
            {
                return new ModuleEditorProjectOptions();
            }
        }

        /// <summary>
        /// Loads module project settings from a specific XML file.
        /// </summary>
        /// <param name="filePath">
        /// Absolute or relative path to the settings file.
        /// </param>
        /// <returns>The value of <c>settings</c>.</returns>
        public static ModuleEditorProjectOptions LoadSettingsFile(
            string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException(
                    "A settings file path must be specified.",
                    "filePath");
            }

            XmlReaderSettings readerSettings =
                new XmlReaderSettings();

            readerSettings.DtdProcessing =
                DtdProcessing.Prohibit;

            readerSettings.XmlResolver = null;

            using (FileStream stream = new FileStream(
                filePath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read))
            {
                using (XmlReader reader = XmlReader.Create(
                    stream,
                    readerSettings))
                {
                    lock (SerializationLock)
                    {
                        ModuleEditorProjectOptions settings =
                            SettingsSerializer.Deserialize(reader)
                            as ModuleEditorProjectOptions;

                        if (settings == null)
                        {
                            throw new InvalidDataException(
                                "The file does not contain valid " +
                                "module project settings.");
                        }

                        return settings;
                    }
                }
            }
        }

        /// <summary>
        /// Attempts to load project settings without propagating
        /// expected configuration or file access exceptions.
        /// </summary>
        /// <param name="loadPath">The load path value.</param>
        /// <param name="settings">Receives settings when the operation returns; inspect the result before using this value.</param>
        /// <param name="error">Receives error when the operation returns; inspect the result before using this value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static bool TryGetSettings(
            string loadPath,
            out ModuleEditorProjectOptions settings,
            out Exception error)
        {
            settings = null;
            error = null;

            try
            {
                settings = GetSettings(loadPath);

                return true;
            }
            catch (Exception ex)
            {
                if (!IsSettingsException(ex))
                {
                    throw;
                }

                error = ex;

                return false;
            }
        }

        #endregion

        #region Saving

        /// <summary>
        /// Saves settings to the standard project configuration file.
        /// </summary>
        /// <param name="currentSettings">
        /// Configuration to serialize.
        /// </param>
        /// <param name="savePath">
        /// Directory containing the module project.
        /// </param>
        public static void SaveSettings(
            ModuleEditorProjectOptions currentSettings,
            string savePath)
        {
            SaveSettingsFile(
                currentSettings,
                GetSettingsFilePath(savePath));
        }

        /// <summary>
        /// Saves module project settings to a specified XML file.
        /// Existing settings are replaced only after successful
        /// serialization.
        /// </summary>
        /// <param name="currentSettings">The current settings value.</param>
        /// <param name="filePath">The file-system path used by this operation.</param>
        public static void SaveSettingsFile(
            ModuleEditorProjectOptions currentSettings,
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

            string directory = Path.GetDirectoryName(filePath);

            Directory.CreateDirectory(directory);

            string temporaryPath = Path.Combine(
                directory,
                Guid.NewGuid().ToString("N") + ".tmp");

            ModuleEditorProjectOptions snapshot =
                currentSettings.Clone();

            lock (SerializationLock)
            {
                try
                {
                    using (FileStream stream = new FileStream(
                        temporaryPath,
                        FileMode.CreateNew,
                        FileAccess.Write,
                        FileShare.None))
                    {
                        SettingsSerializer.Serialize(
                            stream,
                            snapshot);

                        stream.Flush(true);
                    }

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
                catch (Exception saveException)
                {
                    try
                    {
                        if (File.Exists(temporaryPath))
                        {
                            File.Delete(temporaryPath);
                        }
                    }
                    catch (Exception cleanupException)
                    {
                        throw new AggregateException(
                            "Saving project settings failed, and " +
                            "the temporary file could not be removed.",
                            saveException,
                            cleanupException);
                    }

                    throw;
                }
            }
        }

        /// <summary>
        /// Attempts to save module project settings without
        /// propagating expected configuration or file exceptions.
        /// </summary>
        /// <param name="currentSettings">The current settings value.</param>
        /// <param name="savePath">The save path value.</param>
        /// <param name="error">Receives error when the operation returns; inspect the result before using this value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static bool TrySaveSettings(
            ModuleEditorProjectOptions currentSettings,
            string savePath,
            out Exception error)
        {
            error = null;

            try
            {
                SaveSettings(
                    currentSettings,
                    savePath);

                return true;
            }
            catch (Exception ex)
            {
                if (!IsSettingsException(ex))
                {
                    throw;
                }

                error = ex;

                return false;
            }
        }

        #endregion

        #region Configuration Management

        /// <summary>
        /// Creates a new default project configuration.
        /// </summary>
        /// <returns>The resulting <c>ModuleEditorProjectOptions</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static ModuleEditorProjectOptions CreateDefaultSettings()
        {
            return new ModuleEditorProjectOptions();
        }

        /// <summary>
        /// Replaces the existing project configuration
        /// with default settings.
        /// </summary>
        /// <param name="projectDirectory">The project directory value.</param>
        /// <returns>The value of <c>settings</c>.</returns>
        public static ModuleEditorProjectOptions ResetSettings(
            string projectDirectory)
        {
            ModuleEditorProjectOptions settings =
                CreateDefaultSettings();

            SaveSettings(
                settings,
                projectDirectory);

            return settings;
        }

        /// <summary>
        /// Deletes the project's persistent settings file.
        /// Does not delete any other project resources.
        /// </summary>
        /// <param name="projectDirectory">The project directory value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static bool DeleteSettings(
            string projectDirectory)
        {
            string filePath =
                GetSettingsFilePath(projectDirectory);

            lock (SerializationLock)
            {
                if (!File.Exists(filePath))
                {
                    return false;
                }

                File.Delete(filePath);

                return true;
            }
        }

        #endregion

        #region Exception Management

        /// <summary>
        /// Determines whether an exception represents an expected
        /// configuration, serialization or file access failure.
        /// </summary>
        /// <param name="error">The error value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static bool IsSettingsException(Exception error)
        {
            AggregateException aggregate =
                error as AggregateException;

            if (aggregate != null)
            {
                foreach (Exception inner in
                    aggregate.Flatten().InnerExceptions)
                {
                    if (!IsSettingsException(inner))
                    {
                        return false;
                    }
                }

                return true;
            }

            return error is IOException ||
                   error is UnauthorizedAccessException ||
                   error is InvalidOperationException ||
                   error is ArgumentException ||
                   error is NotSupportedException ||
                   error is XmlException ||
                   error is System.Security.SecurityException;
        }

        #endregion
    }
}
