using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using System.Collections.ObjectModel;

using Odyssey.Classes.Systems.FileFormats;

namespace Odyssey.Classes.Systems.Editor.Archives
{
    public sealed class clsERFManager
    {
        #region Constants

        public const int MaximumResourceNameLength = 16;

        public const string DefaultArchiveType = "ERF";

        #endregion

        #region Fields

        private readonly List<string> contentFiles =
            new List<string>();

        private string outputFilePath = string.Empty;

        private string archiveType = DefaultArchiveType;

        private uint languageCount;

        private static readonly string[] supportedArchiveTypes =
        {
            "ERF",
            "MOD",
            "SAV",
            "HAK"
        };

        #endregion

        #region Constructors

        public clsERFManager()
        {
        }

        public clsERFManager(
            string outputFilePath,
            string archiveType)
            : this()
        {
            OutputFilePath = outputFilePath;
            ArchiveType = archiveType;
        }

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

        public event EventHandler ContentChanged;

        public event EventHandler SettingsChanged;

        public event EventHandler BuildStarted;

        public event EventHandler BuildCompleted;

        private void OnContentChanged()
        {
            EventHandler handler = ContentChanged;

            if (handler != null)
                handler(this, EventArgs.Empty);
        }

        private void OnSettingsChanged()
        {
            EventHandler handler = SettingsChanged;

            if (handler != null)
                handler(this, EventArgs.Empty);
        }

        private void OnBuildStarted()
        {
            EventHandler handler = BuildStarted;

            if (handler != null)
                handler(this, EventArgs.Empty);
        }

        private void OnBuildCompleted()
        {
            EventHandler handler = BuildCompleted;

            if (handler != null)
                handler(this, EventArgs.Empty);
        }

        #endregion

        #region Archive Properties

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

        public uint LanguageCount
        {
            get
            {
                return languageCount;
            }
        }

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

        public string ArchiveExtension
        {
            get
            {
                return "." +
                    archiveType.ToLowerInvariant();
            }
        }

        public bool OutputFileExists
        {
            get
            {
                return File.Exists(outputFilePath);
            }
        }

        #endregion

        #region Content Properties

        public ReadOnlyCollection<string> ContentFiles
        {
            get
            {
                return contentFiles.AsReadOnly();
            }
        }

        public int FileCount
        {
            get
            {
                return contentFiles.Count;
            }
        }

        public bool HasFiles
        {
            get
            {
                return contentFiles.Count > 0;
            }
        }

        public bool IsEmpty
        {
            get
            {
                return contentFiles.Count == 0;
            }
        }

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

        public bool CanBuild
        {
            get
            {
                return GetValidationErrors().Length == 0;
            }
        }

        #endregion

        #region Archive Type System

        public static string[] GetSupportedArchiveTypes()
        {
            return (string[])
                supportedArchiveTypes.Clone();
        }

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

        public static string GetResourceKey(
            string filePath)
        {
            return GetResourceName(filePath)
                .ToLowerInvariant() +
                GetResourceExtension(filePath);
        }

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

        public bool ContainsFile(string filePath)
        {
            return IndexOf(filePath) >= 0;
        }

        public bool ContainsResource(
            string resourceName,
            string extension)
        {
            return IndexOfResource(
                resourceName,
                extension) >= 0;
        }

        public string GetFile(int index)
        {
            ValidateIndex(index);

            return contentFiles[index];
        }

        public string[] GetFiles()
        {
            return contentFiles.ToArray();
        }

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

        public int AddDirectory(
            string directoryPath)
        {
            return AddDirectory(
                directoryPath,
                true,
                false);
        }

        public int AddDirectory(
            string directoryPath,
            bool filterUnknownFileTypes)
        {
            return AddDirectory(
                directoryPath,
                filterUnknownFileTypes,
                false);
        }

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

        public void RemoveAt(int index)
        {
            ValidateIndex(index);

            contentFiles.RemoveAt(index);

            OnContentChanged();
        }

        public bool RemoveFile(string filePath)
        {
            int index = IndexOf(filePath);

            if (index < 0)
                return false;

            RemoveAt(index);

            return true;
        }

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

        public void ClearFiles()
        {
            if (contentFiles.Count == 0)
                return;

            contentFiles.Clear();

            OnContentChanged();
        }

        #endregion

        #region Content Replacement System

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

        public bool CanMoveUp(int index)
        {
            return index > 0 &&
                index < contentFiles.Count;
        }

        public bool CanMoveDown(int index)
        {
            return index >= 0 &&
                index < contentFiles.Count - 1;
        }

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

        public int MoveToTop(int index)
        {
            return MoveFile(index, 0);
        }

        public int MoveToBottom(int index)
        {
            return MoveFile(
                index,
                contentFiles.Count - 1);
        }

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

        public void ReverseFiles()
        {
            if (contentFiles.Count < 2)
                return;

            contentFiles.Reverse();

            OnContentChanged();
        }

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

        public bool IsValid()
        {
            return GetValidationErrors().Length == 0;
        }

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

        public clsERF Build()
        {
            return Build(false);
        }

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

        public clsERF Build(
            string filePath,
            string type,
            bool overwriteExisting)
        {
            OutputFilePath = filePath;

            ArchiveType = type;

            return Build(overwriteExisting);
        }

        public clsERF BuildAs(
            string filePath,
            bool overwriteExisting)
        {
            OutputFilePath = filePath;

            return Build(overwriteExisting);
        }

        #endregion

        #region Reset System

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

        public override string ToString()
        {
            return GetInformation();
        }

        #endregion
    }
}