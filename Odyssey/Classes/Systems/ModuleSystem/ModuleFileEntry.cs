// Odyssey SDK: ModuleFileEntry.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Odyssey.Classes.Systems.ModuleSystem
{
    /// <summary>
    /// Represents a module package and its associated resource files.
    /// </summary>
    [Serializable]
    public class ModuleFileEntry
    {
        #region Private Fields

        /// <summary>Stores the module name.</summary>
        private string m_ModuleName;
        /// <summary>Stores the package type.</summary>
        private string m_PackageType;
        /// <summary>Stores the module files.</summary>
        private ArrayList m_ModuleFiles;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes an empty module file entry.
        /// </summary>
        public ModuleFileEntry()
        {
            m_ModuleName = string.Empty;
            m_PackageType = "MOD";
            m_ModuleFiles = new ArrayList();
        }

        /// <summary>
        /// Initializes a module file entry with a specified name.
        /// </summary>
        /// <param name="name">The name value.</param>
        public ModuleFileEntry(string name)
            : this()
        {
            ModuleName = name;
        }

        /// <summary>
        /// Initializes a named module with a specified package type.
        /// </summary>
        /// <param name="name">The name value.</param>
        /// <param name="packageType">The package type value.</param>
        public ModuleFileEntry(
            string name,
            string packageType)
            : this(name)
        {
            PackageType = packageType;
        }

        /// <summary>
        /// Initializes a module containing an existing collection
        /// of resource filenames.
        /// </summary>
        /// <param name="name">The name value.</param>
        /// <param name="packageType">The package type value.</param>
        /// <param name="moduleFiles">The module files value.</param>
        public ModuleFileEntry(
            string name,
            string packageType,
            IEnumerable<string> moduleFiles)
            : this(name, packageType)
        {
            AddFiles(moduleFiles);
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the name of the module.
        /// </summary>
        public string ModuleName
        {
            get
            {
                return m_ModuleName;
            }
            set
            {
                m_ModuleName = value ?? string.Empty;
            }
        }

        /// <summary>
        /// Gets or sets the module package type.
        /// </summary>
        public string PackageType
        {
            get
            {
                return m_PackageType;
            }
            set
            {
                m_PackageType = value ?? string.Empty;
            }
        }

        /// <summary>
        /// Gets or sets the original XML-compatible resource collection.
        /// </summary>
        [XmlArray]
        [XmlArrayItem(typeof(string))]
        public ArrayList ModuleFiles
        {
            get
            {
                return m_ModuleFiles;
            }
            set
            {
                m_ModuleFiles = value ?? new ArrayList();
            }
        }

        /// <summary>
        /// Returns a case-insensitive lookup table of resource filenames.
        /// Each filename is associated with an empty string.
        /// </summary>
        [XmlIgnore]
        public Hashtable FilesHashTable
        {
            get
            {
                Hashtable files = new Hashtable(
                    m_ModuleFiles.Count,
                    StringComparer.OrdinalIgnoreCase);

                foreach (object item in m_ModuleFiles)
                {
                    string fileName = GetResourceName(item);

                    if (!files.ContainsKey(fileName))
                    {
                        files.Add(
                            fileName,
                            string.Empty);
                    }
                }

                return files;
            }
        }

        /// <summary>
        /// Gets the number of resource entries in the module.
        /// </summary>
        [XmlIgnore]
        public int FileCount
        {
            get
            {
                return m_ModuleFiles.Count;
            }
        }

        /// <summary>
        /// Determines whether the module contains any resources.
        /// </summary>
        [XmlIgnore]
        public bool HasFiles
        {
            get
            {
                return m_ModuleFiles.Count > 0;
            }
        }

        /// <summary>
        /// Determines whether the module resource collection is empty.
        /// </summary>
        [XmlIgnore]
        public bool IsEmpty
        {
            get
            {
                return m_ModuleFiles.Count == 0;
            }
        }

        #endregion

        #region Resource Management

        /// <summary>
        /// Adds a resource filename to the module.
        /// Duplicate filenames are rejected.
        /// </summary>
        /// <returns>
        /// True when the resource was added; otherwise false.
        /// </returns>
        /// <param name="fileName">The file-system path used by this operation.</param>
        public bool AddFile(string fileName)
        {
            ValidateFileName(fileName);

            if (ContainsFile(fileName))
            {
                return false;
            }

            m_ModuleFiles.Add(fileName);

            return true;
        }

        /// <summary>
        /// Adds multiple resource filenames to the module.
        /// </summary>
        /// <returns>
        /// Number of newly added resources.
        /// </returns>
        /// <param name="fileNames">The file names value.</param>
        public int AddFiles(IEnumerable<string> fileNames)
        {
            if (fileNames == null)
            {
                throw new ArgumentNullException("fileNames");
            }

            List<string> pendingFiles =
                new List<string>();

            foreach (string fileName in fileNames)
            {
                ValidateFileName(fileName);

                pendingFiles.Add(fileName);
            }

            int addedCount = 0;

            foreach (string fileName in pendingFiles)
            {
                if (AddFile(fileName))
                {
                    addedCount++;
                }
            }

            return addedCount;
        }

        /// <summary>
        /// Determines whether the specified resource exists
        /// within the module resource collection.
        /// </summary>
        /// <param name="fileName">The file-system path used by this operation.</param>
        /// <returns>The value of <c>IndexOfFile(fileName) &gt;= 0</c>.</returns>
        public bool ContainsFile(string fileName)
        {
            return IndexOfFile(fileName) >= 0;
        }

        /// <summary>
        /// Returns the index of a resource filename.
        /// Returns -1 when the resource does not exist.
        /// </summary>
        /// <param name="fileName">The file-system path used by this operation.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public int IndexOfFile(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
            {
                return -1;
            }

            for (int index = 0;
                 index < m_ModuleFiles.Count;
                 index++)
            {
                string existingFile =
                    GetResourceName(m_ModuleFiles[index]);

                if (string.Equals(
                    existingFile,
                    fileName,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return index;
                }
            }

            return -1;
        }

        /// <summary>
        /// Returns the resource filename at the specified index.
        /// </summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>GetResourceName( m_ModuleFiles[index])</c>.</returns>
        public string GetFile(int index)
        {
            if (index < 0 || index >= m_ModuleFiles.Count)
            {
                throw new ArgumentOutOfRangeException("index");
            }

            return GetResourceName(
                m_ModuleFiles[index]);
        }

        /// <summary>
        /// Removes the first matching resource filename.
        /// </summary>
        /// <param name="fileName">The file-system path used by this operation.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool RemoveFile(string fileName)
        {
            int index = IndexOfFile(fileName);

            if (index < 0)
            {
                return false;
            }

            m_ModuleFiles.RemoveAt(index);

            return true;
        }

        /// <summary>
        /// Removes the resource at the specified index.
        /// </summary>
        /// <param name="index">The index value.</param>
        public void RemoveFileAt(int index)
        {
            if (index < 0 || index >= m_ModuleFiles.Count)
            {
                throw new ArgumentOutOfRangeException("index");
            }

            m_ModuleFiles.RemoveAt(index);
        }

        /// <summary>
        /// Removes all resource entries from the module.
        /// </summary>
        public void ClearFiles()
        {
            m_ModuleFiles.Clear();
        }

        /// <summary>
        /// Returns an independent, strongly typed list
        /// of module resource filenames.
        /// </summary>
        /// <returns>The value of <c>files</c>.</returns>
        public List<string> GetFileList()
        {
            List<string> files = new List<string>(
                m_ModuleFiles.Count);

            foreach (object item in m_ModuleFiles)
            {
                files.Add(GetResourceName(item));
            }

            return files;
        }

        /// <summary>
        /// Returns the module resource filenames as a string array.
        /// </summary>
        /// <returns>The value of <c>GetFileList().ToArray()</c>.</returns>
        public string[] GetFileArray()
        {
            return GetFileList().ToArray();
        }

        /// <summary>
        /// Returns module resource filenames matching an extension.
        /// </summary>
        /// <param name="extension">The extension value.</param>
        /// <returns>The value of <c>files</c>.</returns>
        public List<string> GetFilesByExtension(
            string extension)
        {
            if (string.IsNullOrWhiteSpace(extension))
            {
                throw new ArgumentException(
                    "A resource extension must be specified.",
                    "extension");
            }

            extension = extension.Trim();

            if (!extension.StartsWith(
                ".",
                StringComparison.Ordinal))
            {
                extension = "." + extension;
            }

            List<string> files = new List<string>();

            foreach (object item in m_ModuleFiles)
            {
                string fileName = GetResourceName(item);

                if (fileName.EndsWith(
                    extension,
                    StringComparison.OrdinalIgnoreCase))
                {
                    files.Add(fileName);
                }
            }

            return files;
        }

        /// <summary>
        /// Removes duplicate resource filenames while preserving
        /// the order of their first occurrence.
        /// </summary>
        /// <returns>The value of <c>removedCount</c>.</returns>
        public int RemoveDuplicateFiles()
        {
            HashSet<string> knownFiles =
                new HashSet<string>(
                    StringComparer.OrdinalIgnoreCase);

            ArrayList uniqueFiles = new ArrayList();

            foreach (object item in m_ModuleFiles)
            {
                string fileName = GetResourceName(item);

                if (knownFiles.Add(fileName))
                {
                    uniqueFiles.Add(fileName);
                }
            }

            int removedCount =
                m_ModuleFiles.Count - uniqueFiles.Count;

            m_ModuleFiles.Clear();
            m_ModuleFiles.AddRange(uniqueFiles);

            return removedCount;
        }

        /// <summary>
        /// Sorts module resource filenames alphabetically.
        /// </summary>
        public void SortFiles()
        {
            List<string> files = GetFileList();

            files.Sort(
                StringComparer.OrdinalIgnoreCase);

            m_ModuleFiles.Clear();
            m_ModuleFiles.AddRange(files);
        }

        #endregion

        #region Module Management

        /// <summary>
        /// Creates an independent copy of the module entry
        /// and its resource collection.
        /// </summary>
        /// <returns>The value of <c>result</c>.</returns>
        public ModuleFileEntry Clone()
        {
            ModuleFileEntry result = new ModuleFileEntry(
                ModuleName,
                PackageType);

            result.ModuleFiles = new ArrayList(
                GetFileList());

            return result;
        }

        /// <summary>
        /// Returns a descriptive representation of the module.
        /// </summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public override string ToString()
        {
            return string.Format(
                "{0} [{1}] ({2} files)",
                ModuleName,
                PackageType,
                FileCount);
        }

        #endregion

        #region Validation

        /// <summary>
        /// Validates a resource filename.
        /// </summary>
        /// <param name="fileName">The file-system path used by this operation.</param>
        private static void ValidateFileName(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
            {
                throw new ArgumentException(
                    "A resource filename must be specified.",
                    "fileName");
            }
        }

        /// <summary>
        /// Retrieves a valid string from the legacy resource collection.
        /// </summary>
        /// <param name="item">The item value.</param>
        /// <returns>The value of <c>fileName</c>.</returns>
        private static string GetResourceName(object item)
        {
            string fileName = item as string;

            if (string.IsNullOrWhiteSpace(fileName))
            {
                throw new InvalidOperationException(
                    "The module resource collection contains " +
                    "an invalid resource filename.");
            }

            return fileName;
        }

        #endregion
    }
}