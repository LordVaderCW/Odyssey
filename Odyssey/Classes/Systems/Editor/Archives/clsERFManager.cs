// Odyssey SDK: clsERFManager.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using System.Collections.ObjectModel;

using Odyssey.Classes.Systems.FileFormats;

namespace Odyssey.Classes.Systems.Editor.Archives
{
    /// <summary>Provides erf manager functionality in the Odyssey.Classes.Systems.Editor.Archives namespace.</summary>
    public sealed class clsERFManager
    {
        #region Constants

        /// <summary>Stores the maximum resource name length.</summary>
        public const int MaximumResourceNameLength = 16;

        /// <summary>Stores the default archive type.</summary>
        public const string DefaultArchiveType = "ERF";

        #endregion

        #region Fields

        /// <summary>Stores the content files.</summary>
        private readonly List<string> contentFiles =
            new List<string>();

        /// <summary>Stores the output file path.</summary>
        private string outputFilePath = string.Empty;

        /// <summary>Stores the archive type.</summary>
        private string archiveType = DefaultArchiveType;

        /// <summary>Stores the language count.</summary>
        private uint languageCount;

        /// <summary>Stores the supported archive types.</summary>
        private static readonly string[] supportedArchiveTypes =
        {
            "ERF",
            "MOD",
            "SAV",
            "HAK"
        };

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>clsERFManager</c>.</summary>
        public clsERFManager()
        {
        }

        /// <summary>Initializes a new instance of <c>clsERFManager</c>.</summary>
        /// <param name="outputFilePath">The destination file path. Check this overload&apos;s overwrite behaviour before using an existing file.</param>
        /// <param name="archiveType">The archive type value.</param>
        public clsERFManager(
            string outputFilePath,
            string archiveType)
            : this()
        {
            OutputFilePath = outputFilePath;
            ArchiveType = archiveType;
        }

        /// <summary>Initializes a new instance of <c>clsERFManager</c>.</summary>
        /// <param name="outputFilePath">The destination file path. Check this overload&apos;s overwrite behaviour before using an existing file.</param>
        /// <param name="archiveType">The archive type value.</param>
        /// <param name="files">The files value.</param>
        public clsERFManager(
            string outputFilePath,
            string archiveType,
            IEnumerable<string> files)
            : this(outputFilePath, archiveType)
        {
            AddFiles(files);
        }

        #endregion

        #region Events

        /// <summary>Notifies subscribers about the content changed.</summary>
        public event EventHandler ContentChanged;

        /// <summary>Notifies subscribers about the settings changed.</summary>
        public event EventHandler SettingsChanged;

        /// <summary>Notifies subscribers about the build started.</summary>
        public event EventHandler BuildStarted;

        /// <summary>Notifies subscribers about the build completed.</summary>
        public event EventHandler BuildCompleted;

        /// <summary>Performs the on content changed operation.</summary>
        private void OnContentChanged()
        {
            EventHandler handler = ContentChanged;

            if (handler != null)
                handler(this, EventArgs.Empty);
        }

        /// <summary>Performs the on settings changed operation.</summary>
        private void OnSettingsChanged()
        {
            EventHandler handler = SettingsChanged;

            if (handler != null)
                handler(this, EventArgs.Empty);
        }

        /// <summary>Performs the on build started operation.</summary>
        private void OnBuildStarted()
        {
            EventHandler handler = BuildStarted;

            if (handler != null)
                handler(this, EventArgs.Empty);
        }

        /// <summary>Performs the on build completed operation.</summary>
        private void OnBuildCompleted()
        {
            EventHandler handler = BuildCompleted;

            if (handler != null)
                handler(this, EventArgs.Empty);
        }

        #endregion

        #region Archive Properties

        /// <summary>Gets or sets the output file path.</summary>
        public string OutputFilePath
        {
            get
            {
                return outputFilePath;
            }

            set
            {
                string newValue =
                    value ?? string.Empty;

                if (string.Equals(
                    outputFilePath,
                    newValue,
                    StringComparison.Ordinal))
                    return;

                outputFilePath = newValue;

                OnSettingsChanged();
            }
        }

        /// <summary>Gets or sets the archive type.</summary>
        public string ArchiveType
        {
            get
            {
                return archiveType;
            }

            set
            {
                if (string.IsNullOrEmpty(value))
                    throw new ArgumentException(
                        "An archive type is required.",
                        "value");

                string normalized =
                    value.Trim().ToUpperInvariant();

                if (!IsSupportedArchiveType(normalized))
                    throw new ArgumentException(
                        "Unsupported archive type: " +
                        normalized,
                        "value");

                if (archiveType == normalized)
                    return;

                archiveType = normalized;

                OnSettingsChanged();
            }
        }

        /// <summary>Gets the language count.</summary>
        public uint LanguageCount
        {
            get
            {
                return languageCount;
            }
        }

        /// <summary>Gets the output file name.</summary>
        public string OutputFileName
        {
            get
            {
                return string.IsNullOrEmpty(
                    outputFilePath)
                        ? string.Empty
                        : Path.GetFileName(
                            outputFilePath);
            }
        }

        /// <summary>Gets the output directory.</summary>
        public string OutputDirectory
        {
            get
            {
                return string.IsNullOrEmpty(
                    outputFilePath)
                        ? string.Empty
                        : Path.GetDirectoryName(
                            Path.GetFullPath(
                                outputFilePath));
            }
        }

        /// <summary>Gets the archive extension.</summary>
        public string ArchiveExtension
        {
            get
            {
                return "." +
                    archiveType.ToLowerInvariant();
            }
        }

        /// <summary>Gets the output file exists.</summary>
        public bool OutputFileExists
        {
            get
            {
                return File.Exists(outputFilePath);
            }
        }

        #endregion

        #region Content Properties

        /// <summary>Gets the content files.</summary>
        public ReadOnlyCollection<string> ContentFiles
        {
            get
            {
                return contentFiles.AsReadOnly();
            }
        }

        /// <summary>Gets the file count.</summary>
        public int FileCount
        {
            get
            {
                return contentFiles.Count;
            }
        }

        /// <summary>Gets whether this object has files.</summary>
        public bool HasFiles
        {
            get
            {
                return contentFiles.Count > 0;
            }
        }

        /// <summary>Gets whether the empty condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsEmpty
        {
            get
            {
                return contentFiles.Count == 0;
            }
        }

        /// <summary>Gets the total content size.</summary>
        public long TotalContentSize
        {
            get
            {
                long size = 0;

                foreach (string filePath
                    in contentFiles)
                {
                    FileInfo information =
                        new FileInfo(filePath);

                    size = checked(
                        size + information.Length);
                }

                return size;
            }
        }

        /// <summary>Gets the can build.</summary>
        public bool CanBuild
        {
            get
            {
                return GetValidationErrors().Length == 0;
            }
        }

        #endregion

        #region Archive Type System

        /// <summary>Gets supported archive types.</summary>
        /// <returns>The value of <c>(string[]) supportedArchiveTypes.Clone()</c>.</returns>
        public static string[] GetSupportedArchiveTypes()
        {
            return (string[])
                supportedArchiveTypes.Clone();
        }

        /// <summary>Evaluates the IsSupportedArchiveType predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="type">The type value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static bool IsSupportedArchiveType(
            string type)
        {
            if (string.IsNullOrEmpty(type))
                return false;

            foreach (string supportedType
                in supportedArchiveTypes)
            {
                if (string.Equals(
                    supportedType,
                    type.Trim(),
                    StringComparison.OrdinalIgnoreCase))
                    return true;
            }

            return false;
        }

        /// <summary>Sets archive type from extension.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <exception cref="ArgumentException">An explicit check fails: A file path is required.; The file has no archive extension..</exception>
        public void SetArchiveTypeFromExtension(
            string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
                throw new ArgumentException(
                    "A file path is required.",
                    "filePath");

            string extension =
                Path.GetExtension(filePath);

            if (string.IsNullOrEmpty(extension))
                throw new ArgumentException(
                    "The file has no archive extension.",
                    "filePath");

            ArchiveType =
                extension.TrimStart('.');
        }

        /// <summary>Sets output file.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="determineArchiveType">The determine archive type value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: An output file path is required..</exception>
        public void SetOutputFile(
            string filePath,
            bool determineArchiveType)
        {
            if (string.IsNullOrEmpty(filePath))
                throw new ArgumentException(
                    "An output file path is required.",
                    "filePath");

            string fullPath =
                Path.GetFullPath(filePath);

            if (determineArchiveType)
                SetArchiveTypeFromExtension(fullPath);

            OutputFilePath = fullPath;
        }

        /// <summary>Applies archive extension.</summary>
        /// <exception cref="InvalidOperationException">An explicit check fails: The output file path is not configured..</exception>
        public void ApplyArchiveExtension()
        {
            if (string.IsNullOrEmpty(outputFilePath))
                throw new InvalidOperationException(
                    "The output file path is not configured.");

            OutputFilePath = Path.ChangeExtension(
                outputFilePath,
                ArchiveExtension);
        }

        #endregion

        #region Resource Filename System

        /// <summary>Gets resource name.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <returns>The value of <c>Path.GetFileNameWithoutExtension( filePath)</c>.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: A resource file path is required..</exception>
        public static string GetResourceName(
            string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
                throw new ArgumentException(
                    "A resource file path is required.",
                    "filePath");

            return Path.GetFileNameWithoutExtension(
                filePath);
        }

        /// <summary>Gets resource extension.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <returns>The value of <c>Path.GetExtension(filePath) .ToLowerInvariant()</c>.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: A resource file path is required..</exception>
        public static string GetResourceExtension(
            string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
                throw new ArgumentException(
                    "A resource file path is required.",
                    "filePath");

            return Path.GetExtension(filePath)
                .ToLowerInvariant();
        }

        /// <summary>Gets resource key.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <returns>The value of <c>GetResourceName(filePath) .ToLowerInvariant() + GetResourceExtension(filePath)</c>.</returns>
        public static string GetResourceKey(
            string filePath)
        {
            return GetResourceName(filePath)
                .ToLowerInvariant() +
                GetResourceExtension(filePath);
        }

        /// <summary>Evaluates the IsValidResourceName predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="resourceName">The resource name value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static bool IsValidResourceName(
            string resourceName)
        {
            if (string.IsNullOrEmpty(resourceName))
                return false;

            if (resourceName.Length >
                MaximumResourceNameLength)
                return false;

            foreach (char character in resourceName)
            {
                if (character < 32 ||
                    character > 126)
                    return false;
            }

            return resourceName.IndexOfAny(
                Path.GetInvalidFileNameChars()) < 0;
        }

        /// <summary>Validates resource file.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <exception cref="ArgumentException">An explicit check fails: A resource file path is required..</exception>
        /// <exception cref="FileNotFoundException">An explicit check fails: Resource file not found..</exception>
        /// <exception cref="InvalidDataException">An explicit validation or operation check in this member fails.</exception>
        public static void ValidateResourceFile(
            string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
                throw new ArgumentException(
                    "A resource file path is required.",
                    "filePath");

            if (!File.Exists(filePath))
                throw new FileNotFoundException(
                    "Resource file not found.",
                    filePath);

            string resourceName =
                GetResourceName(filePath);

            if (!IsValidResourceName(resourceName))
            {
                throw new InvalidDataException(
                    "Invalid resource name: " +
                    resourceName +
                    ". Resource names must contain " +
                    "between 1 and 16 ASCII characters.");
            }

            if (string.IsNullOrEmpty(
                GetResourceExtension(filePath)))
            {
                throw new InvalidDataException(
                    "The resource has no file extension: " +
                    filePath);
            }
        }

        /// <summary>Attempts to validate resource file.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="errorMessage">Receives error message when the operation returns; inspect the result before using this value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static bool TryValidateResourceFile(
            string filePath,
            out string errorMessage)
        {
            try
            {
                ValidateResourceFile(filePath);

                errorMessage = null;

                return true;
            }
            catch (ArgumentException exception)
            {
                errorMessage = exception.Message;
            }
            catch (IOException exception)
            {
                errorMessage = exception.Message;
            }
            catch (UnauthorizedAccessException exception)
            {
                errorMessage = exception.Message;
            }
            catch (InvalidDataException exception)
            {
                errorMessage = exception.Message;
            }

            return false;
        }

        #endregion

        #region Resource Filtering System

        /// <summary>Evaluates the IsSupportedResourceFile predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static bool IsSupportedResourceFile(
            string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
                return false;

            string extension =
                GetResourceExtension(filePath);

            switch (extension)
            {
                case ".git":
                case ".are":
                case ".ifo":
                case ".pth":
                case ".ncs":
                case ".dlg":

                    return true;
            }

            // Preserve the original VB.NET "*.u??"
            // directory filtering behaviour.

            return extension.Length == 4 &&
                extension.StartsWith(
                    ".u",
                    StringComparison.Ordinal);
        }

        #endregion

        #region Content Search System

        /// <summary>Performs the index of operation.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public int IndexOf(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
                return -1;

            string fullPath =
                Path.GetFullPath(filePath);

            for (int i = 0;
                i < contentFiles.Count;
                i++)
            {
                if (string.Equals(
                    contentFiles[i],
                    fullPath,
                    StringComparison.OrdinalIgnoreCase))
                    return i;
            }

            return -1;
        }

        /// <summary>Performs the index of resource operation.</summary>
        /// <param name="resourceName">The resource name value.</param>
        /// <param name="extension">The extension value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public int IndexOfResource(
            string resourceName,
            string extension)
        {
            if (string.IsNullOrEmpty(resourceName))
                return -1;

            if (string.IsNullOrEmpty(extension))
                return -1;

            string resourceKey =
                resourceName.ToLowerInvariant() +
                "." +
                extension.TrimStart('.')
                    .ToLowerInvariant();

            for (int i = 0;
                i < contentFiles.Count;
                i++)
            {
                if (string.Equals(
                    GetResourceKey(contentFiles[i]),
                    resourceKey,
                    StringComparison.OrdinalIgnoreCase))
                    return i;
            }

            return -1;
        }

        /// <summary>Evaluates the ContainsFile predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <returns>The value of <c>IndexOf(filePath) &gt;= 0</c>.</returns>
        public bool ContainsFile(string filePath)
        {
            return IndexOf(filePath) >= 0;
        }

        /// <summary>Evaluates the ContainsResource predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="resourceName">The resource name value.</param>
        /// <param name="extension">The extension value.</param>
        /// <returns>The value of <c>IndexOfResource( resourceName, extension) &gt;= 0</c>.</returns>
        public bool ContainsResource(
            string resourceName,
            string extension)
        {
            return IndexOfResource(
                resourceName,
                extension) >= 0;
        }

        /// <summary>Gets file.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>contentFiles[index]</c>.</returns>
        public string GetFile(int index)
        {
            ValidateIndex(index);

            return contentFiles[index];
        }

        /// <summary>Gets files.</summary>
        /// <returns>The value of <c>contentFiles.ToArray()</c>.</returns>
        public string[] GetFiles()
        {
            return contentFiles.ToArray();
        }

        /// <summary>Gets resource names.</summary>
        /// <returns>The value of <c>names.ToArray()</c>.</returns>
        public string[] GetResourceNames()
        {
            List<string> names =
                new List<string>();

            foreach (string filePath
                in contentFiles)
            {
                names.Add(
                    GetResourceName(filePath));
            }

            return names.ToArray();
        }

        #endregion

        #region Content Addition System

        /// <summary>Adds file.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <returns>The value of <c>index</c>.</returns>
        /// <exception cref="InvalidOperationException">An explicit validation or operation check in this member fails.</exception>
        public int AddFile(string filePath)
        {
            ValidateResourceFile(filePath);

            string fullPath =
                Path.GetFullPath(filePath);

            string resourceName =
                GetResourceName(fullPath);

            string extension =
                GetResourceExtension(fullPath);

            if (ContainsResource(
                resourceName,
                extension))
            {
                throw new InvalidOperationException(
                    "A resource with the same name " +
                    "and extension already exists: " +
                    GetResourceKey(fullPath));
            }

            contentFiles.Add(fullPath);

            int index = contentFiles.Count - 1;

            OnContentChanged();

            return index;
        }

        /// <summary>Attempts to add file.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="errorMessage">Receives error message when the operation returns; inspect the result before using this value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool TryAddFile(
            string filePath,
            out string errorMessage)
        {
            if (!TryValidateResourceFile(
                filePath,
                out errorMessage))
                return false;

            string fullPath =
                Path.GetFullPath(filePath);

            if (ContainsResource(
                GetResourceName(fullPath),
                GetResourceExtension(fullPath)))
            {
                errorMessage =
                    "Duplicate resource: " +
                    GetResourceKey(fullPath);

                return false;
            }

            contentFiles.Add(fullPath);

            errorMessage = null;

            OnContentChanged();

            return true;
        }

        /// <summary>Adds files.</summary>
        /// <param name="files">The files value.</param>
        /// <returns>The value of <c>pendingFiles.Count</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: files.</exception>
        /// <exception cref="InvalidOperationException">An explicit validation or operation check in this member fails.</exception>
        public int AddFiles(
            IEnumerable<string> files)
        {
            if (files == null)
                throw new ArgumentNullException(
                    "files");

            List<string> pendingFiles =
                new List<string>();

            HashSet<string> resourceKeys =
                new HashSet<string>(
                    StringComparer.OrdinalIgnoreCase);

            foreach (string existingFile
                in contentFiles)
            {
                resourceKeys.Add(
                    GetResourceKey(existingFile));
            }

            foreach (string filePath in files)
            {
                ValidateResourceFile(filePath);

                string fullPath =
                    Path.GetFullPath(filePath);

                string resourceKey =
                    GetResourceKey(fullPath);

                if (!resourceKeys.Add(resourceKey))
                {
                    throw new InvalidOperationException(
                        "Duplicate resource: " +
                        resourceKey);
                }

                pendingFiles.Add(fullPath);
            }

            contentFiles.AddRange(pendingFiles);

            if (pendingFiles.Count > 0)
                OnContentChanged();

            return pendingFiles.Count;
        }

        /// <summary>Attempts to add files.</summary>
        /// <param name="files">The files value.</param>
        /// <param name="rejectedFiles">Receives rejected files when the operation returns; inspect the result before using this value.</param>
        /// <returns>The value of <c>added</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: files.</exception>
        public int TryAddFiles(
            IEnumerable<string> files,
            out string[] rejectedFiles)
        {
            if (files == null)
                throw new ArgumentNullException(
                    "files");

            List<string> rejected =
                new List<string>();

            int added = 0;

            foreach (string filePath in files)
            {
                string errorMessage;

                if (TryAddFile(
                    filePath,
                    out errorMessage))
                {
                    added++;
                }
                else
                {
                    rejected.Add(
                        filePath +
                        ": " +
                        errorMessage);
                }
            }

            rejectedFiles = rejected.ToArray();

            return added;
        }

        #endregion

        #region Directory Import System

        /// <summary>Adds directory.</summary>
        /// <param name="directoryPath">The directory path value.</param>
        /// <returns>The value of <c>AddDirectory( directoryPath, true, false)</c>.</returns>
        public int AddDirectory(
            string directoryPath)
        {
            return AddDirectory(
                directoryPath,
                true,
                false);
        }

        /// <summary>Adds directory.</summary>
        /// <param name="directoryPath">The directory path value.</param>
        /// <param name="filterUnknownFileTypes">The filter unknown file types value.</param>
        /// <returns>The value of <c>AddDirectory( directoryPath, filterUnknownFileTypes, false)</c>.</returns>
        public int AddDirectory(
            string directoryPath,
            bool filterUnknownFileTypes)
        {
            return AddDirectory(
                directoryPath,
                filterUnknownFileTypes,
                false);
        }

        /// <summary>Adds directory.</summary>
        /// <param name="directoryPath">The directory path value.</param>
        /// <param name="filterUnknownFileTypes">The filter unknown file types value.</param>
        /// <param name="includeSubdirectories">The include subdirectories value.</param>
        /// <returns>The value of <c>AddFiles(files)</c>.</returns>
        public int AddDirectory(
            string directoryPath,
            bool filterUnknownFileTypes,
            bool includeSubdirectories)
        {
            string[] files = GetDirectoryFiles(
                directoryPath,
                filterUnknownFileTypes,
                includeSubdirectories);

            return AddFiles(files);
        }

        /// <summary>Attempts to add directory.</summary>
        /// <param name="directoryPath">The directory path value.</param>
        /// <param name="filterUnknownFileTypes">The filter unknown file types value.</param>
        /// <param name="includeSubdirectories">The include subdirectories value.</param>
        /// <param name="rejectedFiles">Receives rejected files when the operation returns; inspect the result before using this value.</param>
        /// <returns>The value of <c>TryAddFiles( files, out rejectedFiles)</c>.</returns>
        public int TryAddDirectory(
            string directoryPath,
            bool filterUnknownFileTypes,
            bool includeSubdirectories,
            out string[] rejectedFiles)
        {
            string[] files = GetDirectoryFiles(
                directoryPath,
                filterUnknownFileTypes,
                includeSubdirectories);

            return TryAddFiles(
                files,
                out rejectedFiles);
        }

        /// <summary>Gets directory files.</summary>
        /// <param name="directoryPath">The directory path value.</param>
        /// <param name="filterUnknownFileTypes">The filter unknown file types value.</param>
        /// <param name="includeSubdirectories">The include subdirectories value.</param>
        /// <returns>The resulting <c>string[]</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: A directory path is required..</exception>
        /// <exception cref="DirectoryNotFoundException">An explicit validation or operation check in this member fails.</exception>
        public static string[] GetDirectoryFiles(
            string directoryPath,
            bool filterUnknownFileTypes,
            bool includeSubdirectories)
        {
            if (string.IsNullOrEmpty(directoryPath))
                throw new ArgumentException(
                    "A directory path is required.",
                    "directoryPath");

            if (!Directory.Exists(directoryPath))
                throw new DirectoryNotFoundException(
                    directoryPath);

            SearchOption searchOption =
                includeSubdirectories
                    ? SearchOption.AllDirectories
                    : SearchOption.TopDirectoryOnly;

            string[] files = Directory.GetFiles(
                directoryPath,
                "*.*",
                searchOption);

            Array.Sort(
                files,
                StringComparer.OrdinalIgnoreCase);

            if (!filterUnknownFileTypes)
                return files;

            List<string> filtered =
                new List<string>();

            foreach (string filePath in files)
            {
                if (IsSupportedResourceFile(filePath))
                    filtered.Add(filePath);
            }

            return filtered.ToArray();
        }

        /// <summary>Adds directory by wildcard.</summary>
        /// <param name="directoryPath">The directory path value.</param>
        /// <param name="wildcard">The wildcard value.</param>
        /// <param name="includeSubdirectories">The include subdirectories value.</param>
        /// <returns>The value of <c>AddFiles(files)</c>.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: A directory path is required.; A search wildcard is required..</exception>
        /// <exception cref="DirectoryNotFoundException">An explicit validation or operation check in this member fails.</exception>
        public int AddDirectoryByWildcard(
            string directoryPath,
            string wildcard,
            bool includeSubdirectories)
        {
            if (string.IsNullOrEmpty(directoryPath))
                throw new ArgumentException(
                    "A directory path is required.",
                    "directoryPath");

            if (string.IsNullOrEmpty(wildcard))
                throw new ArgumentException(
                    "A search wildcard is required.",
                    "wildcard");

            if (!Directory.Exists(directoryPath))
                throw new DirectoryNotFoundException(
                    directoryPath);

            SearchOption searchOption =
                includeSubdirectories
                    ? SearchOption.AllDirectories
                    : SearchOption.TopDirectoryOnly;

            string[] files = Directory.GetFiles(
                directoryPath,
                wildcard,
                searchOption);

            Array.Sort(
                files,
                StringComparer.OrdinalIgnoreCase);

            return AddFiles(files);
        }

        #endregion

        #region Content Removal System

        /// <summary>Removes at.</summary>
        /// <param name="index">The index value.</param>
        public void RemoveAt(int index)
        {
            ValidateIndex(index);

            contentFiles.RemoveAt(index);

            OnContentChanged();
        }

        /// <summary>Removes file.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool RemoveFile(string filePath)
        {
            int index = IndexOf(filePath);

            if (index < 0)
                return false;

            RemoveAt(index);

            return true;
        }

        /// <summary>Removes resource.</summary>
        /// <param name="resourceName">The resource name value.</param>
        /// <param name="extension">The extension value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool RemoveResource(
            string resourceName,
            string extension)
        {
            int index = IndexOfResource(
                resourceName,
                extension);

            if (index < 0)
                return false;

            RemoveAt(index);

            return true;
        }

        /// <summary>Removes items.</summary>
        /// <param name="indices">The indices value.</param>
        /// <returns>The value of <c>orderedIndices.Count</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: indices.</exception>
        public int RemoveItems(
            IEnumerable<int> indices)
        {
            if (indices == null)
                throw new ArgumentNullException(
                    "indices");

            HashSet<int> uniqueIndices =
                new HashSet<int>();

            foreach (int index in indices)
            {
                ValidateIndex(index);

                uniqueIndices.Add(index);
            }

            List<int> orderedIndices =
                new List<int>(uniqueIndices);

            orderedIndices.Sort();

            orderedIndices.Reverse();

            foreach (int index in orderedIndices)
                contentFiles.RemoveAt(index);

            if (orderedIndices.Count > 0)
                OnContentChanged();

            return orderedIndices.Count;
        }

        /// <summary>Clears files.</summary>
        public void ClearFiles()
        {
            if (contentFiles.Count == 0)
                return;

            contentFiles.Clear();

            OnContentChanged();
        }

        #endregion

        #region Content Replacement System

        /// <summary>Replaces file.</summary>
        /// <param name="index">The index value.</param>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <exception cref="InvalidOperationException">An explicit validation or operation check in this member fails.</exception>
        public void ReplaceFile(
            int index,
            string filePath)
        {
            ValidateIndex(index);

            ValidateResourceFile(filePath);

            string fullPath =
                Path.GetFullPath(filePath);

            string resourceKey =
                GetResourceKey(fullPath);

            for (int i = 0;
                i < contentFiles.Count;
                i++)
            {
                if (i == index)
                    continue;

                if (string.Equals(
                    GetResourceKey(contentFiles[i]),
                    resourceKey,
                    StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException(
                        "Duplicate resource: " +
                        resourceKey);
                }
            }

            contentFiles[index] = fullPath;

            OnContentChanged();
        }

        #endregion

        #region Content Ordering System

        /// <summary>Evaluates the CanMoveUp predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>index &gt; 0 &amp;&amp; index &lt; contentFiles.Count</c>.</returns>
        public bool CanMoveUp(int index)
        {
            return index > 0 &&
                index < contentFiles.Count;
        }

        /// <summary>Evaluates the CanMoveDown predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>index &gt;= 0 &amp;&amp; index &lt; contentFiles.Count - 1</c>.</returns>
        public bool CanMoveDown(int index)
        {
            return index >= 0 &&
                index < contentFiles.Count - 1;
        }

        /// <summary>Moves up.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public int MoveUp(int index)
        {
            ValidateIndex(index);

            if (!CanMoveUp(index))
                return index;

            SwapFiles(
                index,
                index - 1);

            return index - 1;
        }

        /// <summary>Moves down.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public int MoveDown(int index)
        {
            ValidateIndex(index);

            if (!CanMoveDown(index))
                return index;

            SwapFiles(
                index,
                index + 1);

            return index + 1;
        }

        /// <summary>Moves to top.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>MoveFile(index, 0)</c>.</returns>
        public int MoveToTop(int index)
        {
            return MoveFile(index, 0);
        }

        /// <summary>Moves to bottom.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>MoveFile( index, contentFiles.Count - 1)</c>.</returns>
        public int MoveToBottom(int index)
        {
            return MoveFile(
                index,
                contentFiles.Count - 1);
        }

        /// <summary>Moves file.</summary>
        /// <param name="sourceIndex">The source index value.</param>
        /// <param name="destinationIndex">The destination index value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public int MoveFile(
            int sourceIndex,
            int destinationIndex)
        {
            ValidateIndex(sourceIndex);

            ValidateIndex(destinationIndex);

            if (sourceIndex == destinationIndex)
                return destinationIndex;

            string filePath =
                contentFiles[sourceIndex];

            contentFiles.RemoveAt(sourceIndex);

            contentFiles.Insert(
                destinationIndex,
                filePath);

            OnContentChanged();

            return destinationIndex;
        }

        /// <summary>Performs the swap files operation.</summary>
        /// <param name="firstIndex">The first index value.</param>
        /// <param name="secondIndex">The second index value.</param>
        public void SwapFiles(
            int firstIndex,
            int secondIndex)
        {
            ValidateIndex(firstIndex);

            ValidateIndex(secondIndex);

            if (firstIndex == secondIndex)
                return;

            string temporary =
                contentFiles[firstIndex];

            contentFiles[firstIndex] =
                contentFiles[secondIndex];

            contentFiles[secondIndex] =
                temporary;

            OnContentChanged();
        }

        /// <summary>Performs the reverse files operation.</summary>
        public void ReverseFiles()
        {
            if (contentFiles.Count < 2)
                return;

            contentFiles.Reverse();

            OnContentChanged();
        }

        /// <summary>Sorts by file name.</summary>
        public void SortByFileName()
        {
            if (contentFiles.Count < 2)
                return;

            contentFiles.Sort(
                delegate(string first, string second)
                {
                    return StringComparer
                        .OrdinalIgnoreCase.Compare(
                            Path.GetFileName(first),
                            Path.GetFileName(second));
                });

            OnContentChanged();
        }

        /// <summary>Sorts by extension.</summary>
        public void SortByExtension()
        {
            if (contentFiles.Count < 2)
                return;

            contentFiles.Sort(
                delegate(string first, string second)
                {
                    int comparison =
                        StringComparer
                            .OrdinalIgnoreCase.Compare(
                                Path.GetExtension(first),
                                Path.GetExtension(second));

                    if (comparison != 0)
                        return comparison;

                    return StringComparer
                        .OrdinalIgnoreCase.Compare(
                            Path.GetFileName(first),
                            Path.GetFileName(second));
                });

            OnContentChanged();
        }

        #endregion

        #region Index Validation System

        /// <summary>Validates index.</summary>
        /// <param name="index">The index value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: index.</exception>
        private void ValidateIndex(int index)
        {
            if (index < 0 ||
                index >= contentFiles.Count)
            {
                throw new ArgumentOutOfRangeException(
                    "index",
                    "The resource index is outside " +
                    "the content collection.");
            }
        }

        #endregion

        #region Build Validation System

        /// <summary>Gets validation errors.</summary>
        /// <returns>The value of <c>errors.ToArray()</c>.</returns>
        public string[] GetValidationErrors()
        {
            List<string> errors =
                new List<string>();

            if (contentFiles.Count == 0)
            {
                errors.Add(
                    "No resource files have been added.");
            }

            if (!IsSupportedArchiveType(archiveType))
            {
                errors.Add(
                    "The archive type is invalid.");
            }

            string fullOutputPath = null;

            if (string.IsNullOrWhiteSpace(
                outputFilePath))
            {
                errors.Add(
                    "An output file path is required.");
            }
            else
            {
                try
                {
                    fullOutputPath =
                        Path.GetFullPath(outputFilePath);

                    string directory =
                        Path.GetDirectoryName(
                            fullOutputPath);

                    if (!Directory.Exists(directory))
                    {
                        errors.Add(
                            "The output directory " +
                            "does not exist: " +
                            directory);
                    }

                    if (Directory.Exists(fullOutputPath))
                    {
                        errors.Add(
                            "The output path references " +
                            "a directory.");
                    }
                }
                catch (ArgumentException exception)
                {
                    errors.Add(exception.Message);
                }
                catch (IOException exception)
                {
                    errors.Add(exception.Message);
                }
                catch (NotSupportedException exception)
                {
                    errors.Add(exception.Message);
                }
            }

            HashSet<string> resourceKeys =
                new HashSet<string>(
                    StringComparer.OrdinalIgnoreCase);

            foreach (string filePath in contentFiles)
            {
                string errorMessage;

                if (!TryValidateResourceFile(
                    filePath,
                    out errorMessage))
                {
                    errors.Add(errorMessage);

                    continue;
                }

                string resourceKey =
                    GetResourceKey(filePath);

                if (!resourceKeys.Add(resourceKey))
                {
                    errors.Add(
                        "Duplicate resource: " +
                        resourceKey);
                }

                if (fullOutputPath != null &&
                    string.Equals(
                        fullOutputPath,
                        filePath,
                        StringComparison.OrdinalIgnoreCase))
                {
                    errors.Add(
                        "The output archive cannot also " +
                        "be an input resource.");
                }
            }

            return errors.ToArray();
        }

        /// <summary>Evaluates the IsValid predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <returns>The value of <c>GetValidationErrors().Length == 0</c>.</returns>
        public bool IsValid()
        {
            return GetValidationErrors().Length == 0;
        }

        /// <summary>Validates the current object.</summary>
        /// <exception cref="InvalidOperationException">An explicit validation or operation check in this member fails.</exception>
        public void Validate()
        {
            string[] errors =
                GetValidationErrors();

            if (errors.Length > 0)
            {
                throw new InvalidOperationException(
                    string.Join(
                        Environment.NewLine,
                        errors));
            }
        }

        /// <summary>Gets validation information.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public string GetValidationInformation()
        {
            string[] errors =
                GetValidationErrors();

            if (errors.Length == 0)
                return "ERF archive validation successful.";

            return string.Join(
                Environment.NewLine,
                errors);
        }

        #endregion

        #region Archive Construction System

        /// <summary>Builds the current object.</summary>
        /// <returns>The value of <c>Build(false)</c>.</returns>
        public clsERF Build()
        {
            return Build(false);
        }

        /// <summary>Builds the current object.</summary>
        /// <param name="overwriteExisting">The overwrite existing value.</param>
        /// <returns>The value of <c>archive</c>.</returns>
        /// <exception cref="IOException">An explicit validation or operation check in this member fails.</exception>
        public clsERF Build(bool overwriteExisting)
        {
            Validate();

            string fullPath =
                Path.GetFullPath(outputFilePath);

            if (File.Exists(fullPath) &&
                !overwriteExisting)
            {
                throw new IOException(
                    "The output archive already exists: " +
                    fullPath);
            }

            string[] files =
                contentFiles.ToArray();

            string type = archiveType;

            OnBuildStarted();

            clsERF archive = new clsERF(
                fullPath,
                type,
                languageCount,
                null,
                files);

            OnBuildCompleted();

            return archive;
        }

        /// <summary>Builds the current object.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="type">The type value.</param>
        /// <param name="overwriteExisting">The overwrite existing value.</param>
        /// <returns>The value of <c>Build(overwriteExisting)</c>.</returns>
        public clsERF Build(
            string filePath,
            string type,
            bool overwriteExisting)
        {
            OutputFilePath = filePath;

            ArchiveType = type;

            return Build(overwriteExisting);
        }

        /// <summary>Builds as.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="overwriteExisting">The overwrite existing value.</param>
        /// <returns>The value of <c>Build(overwriteExisting)</c>.</returns>
        public clsERF BuildAs(
            string filePath,
            bool overwriteExisting)
        {
            OutputFilePath = filePath;

            return Build(overwriteExisting);
        }

        #endregion

        #region Reset System

        /// <summary>Resets the current object.</summary>
        public void Reset()
        {
            contentFiles.Clear();

            outputFilePath = string.Empty;

            archiveType = DefaultArchiveType;

            languageCount = 0U;

            OnContentChanged();

            OnSettingsChanged();
        }

        #endregion

        #region Information System

        /// <summary>Gets information.</summary>
        /// <returns>The value of <c>result.ToString()</c>.</returns>
        public string GetInformation()
        {
            StringBuilder result =
                new StringBuilder();

            result.AppendLine(
                "Odyssey ERF Manager");

            result.AppendLine(
                "Archive Type: " +
                ArchiveType);

            result.AppendLine(
                "Output File: " +
                OutputFilePath);

            result.AppendLine(
                "Resource Count: " +
                FileCount);

            result.AppendLine(
                "Language Count: " +
                LanguageCount);

            result.AppendLine(
                "Ready to Build: " +
                CanBuild);

            return result.ToString();
        }

        /// <summary>Gets content information.</summary>
        /// <returns>The value of <c>result.ToString()</c>.</returns>
        public string GetContentInformation()
        {
            StringBuilder result =
                new StringBuilder();

            for (int i = 0;
                i < contentFiles.Count;
                i++)
            {
                result.AppendLine(
                    i.ToString() +
                    ": " +
                    contentFiles[i]);
            }

            return result.ToString();
        }

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The value of <c>GetInformation()</c>.</returns>
        public override string ToString()
        {
            return GetInformation();
        }

        #endregion
    }
}