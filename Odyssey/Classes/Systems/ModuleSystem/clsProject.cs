// Odyssey SDK: clsProject.cs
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
    /// Represents a complete Odyssey modification project,
    /// including modules, override resources, lip-sync packages,
    /// streamed audio resources and deployment configuration.
    /// </summary>
    [Serializable]
    public class clsProject
    {
        #region Constants

        /// <summary>Stores the game unspecified.</summary>
        public const int GameUnspecified = -1;
        /// <summary>Stores the game kotor.</summary>
        public const int GameKotor = 0;
        /// <summary>Stores the game kotor2.</summary>
        public const int GameKotor2 = 1;

        /// <summary>Stores the operation success.</summary>
        public const int OperationSuccess = 0;
        /// <summary>Stores the operation failed.</summary>
        public const int OperationFailed = -1;

        #endregion

        #region Private Fields

        /// <summary>Stores the override files.</summary>
        private ArrayList m_OverrideFiles;
        /// <summary>Stores the modules.</summary>
        private ArrayList m_Modules;
        /// <summary>Stores the lips modules.</summary>
        private ArrayList m_LipsModules;
        /// <summary>Stores the stream waves files.</summary>
        private ArrayList m_StreamWavesFiles;
        /// <summary>Stores the stream waves modules.</summary>
        private ArrayList m_StreamWavesModules;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes an empty modification project.
        /// </summary>
        public clsProject()
        {
            Name = "Project";

            DebugFilePath = string.Empty;
            ReleaseFilePath = string.Empty;

            m_OverrideFiles = new ArrayList();
            m_Modules = new ArrayList();
            m_LipsModules = new ArrayList();
            m_StreamWavesFiles = new ArrayList();
            m_StreamWavesModules = new ArrayList();

            KotorVersionIndex = GameUnspecified;
        }

        /// <summary>
        /// Initializes a named modification project.
        /// </summary>
        /// <param name="projectName">The project name value.</param>
        public clsProject(string projectName)
            : this()
        {
            ValidateName(projectName, "projectName");

            Name = projectName;
        }

        /// <summary>
        /// Initializes a named project targeting a specified game.
        /// </summary>
        /// <param name="projectName">The project name value.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        public clsProject(
            string projectName,
            int kotorVersionIndex)
            : this(projectName)
        {
            if (!IsValidGameIndex(kotorVersionIndex))
            {
                throw new ArgumentOutOfRangeException(
                    "kotorVersionIndex");
            }

            KotorVersionIndex = kotorVersionIndex;
        }

        #endregion

        #region Project Properties

        /// <summary>
        /// Gets or sets the project name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>Gets or sets the project author. Optional for legacy project files.</summary>
        public string Author { get; set; }

        /// <summary>Gets or sets the SDK template identifier used to create the project.</summary>
        public string TemplateId { get; set; }

        /// <summary>Gets or sets the associated mod.xml path, relative to the project file unless absolute.</summary>
        public string ModManifestPath { get; set; }

        /// <summary>
        /// Gets or sets the debug deployment path.
        /// </summary>
        public string DebugFilePath { get; set; }

        /// <summary>
        /// Gets or sets the release deployment path.
        /// </summary>
        public string ReleaseFilePath { get; set; }

        /// <summary>
        /// Gets or sets the target game index.
        /// -1 = unspecified, 0 = KOTOR, 1 = KOTOR II.
        /// </summary>
        public int KotorVersionIndex { get; set; }

        /// <summary>
        /// Gets the display name of the target game.
        /// </summary>
        [XmlIgnore]
        public string GameName
        {
            get
            {
                switch (KotorVersionIndex)
                {
                    case GameKotor:
                        return "Knights of the Old Republic";

                    case GameKotor2:
                        return "Knights of the Old Republic II";

                    default:
                        return "Unspecified";
                }
            }
        }

        /// <summary>
        /// Determines whether a supported target game is selected.
        /// </summary>
        [XmlIgnore]
        public bool HasTargetGame
        {
            get
            {
                return KotorVersionIndex == GameKotor ||
                       KotorVersionIndex == GameKotor2;
            }
        }

        #endregion

        #region Resource Collections

        /// <summary>
        /// Gets or sets the project's override resource collection.
        /// </summary>
        [XmlArray]
        [XmlArrayItem(typeof(string))]
        public ArrayList OverrideFiles
        {
            get
            {
                return m_OverrideFiles;
            }
            set
            {
                m_OverrideFiles = value ?? new ArrayList();
            }
        }

        /// <summary>
        /// Gets or sets the project's module collection.
        /// </summary>
        [XmlArray]
        [XmlArrayItem(typeof(ModuleFileEntry))]
        public ArrayList Modules
        {
            get
            {
                return m_Modules;
            }
            set
            {
                m_Modules = value ?? new ArrayList();
            }
        }

        /// <summary>
        /// Gets or sets the project's lip-sync module collection.
        /// </summary>
        [XmlArray]
        [XmlArrayItem(typeof(ModuleFileEntry))]
        public ArrayList LipsModules
        {
            get
            {
                return m_LipsModules;
            }
            set
            {
                m_LipsModules = value ?? new ArrayList();
            }
        }

        /// <summary>
        /// Gets or sets the project's standalone streamed audio files.
        /// </summary>
        [XmlArray]
        [XmlArrayItem(typeof(string))]
        public ArrayList StreamWavesFiles
        {
            get
            {
                return m_StreamWavesFiles;
            }
            set
            {
                m_StreamWavesFiles = value ?? new ArrayList();
            }
        }

        /// <summary>
        /// Gets or sets the project's streamed audio module collection.
        /// </summary>
        [XmlArray]
        [XmlArrayItem(typeof(ModuleFileEntry))]
        public ArrayList StreamWavesModules
        {
            get
            {
                return m_StreamWavesModules;
            }
            set
            {
                m_StreamWavesModules = value ?? new ArrayList();
            }
        }

        #endregion

        #region Resource Statistics

        /// <summary>Gets the module count.</summary>
        [XmlIgnore]
        public int ModuleCount
        {
            get { return m_Modules.Count; }
        }

        /// <summary>Gets the lips module count.</summary>
        [XmlIgnore]
        public int LipsModuleCount
        {
            get { return m_LipsModules.Count; }
        }

        /// <summary>Gets the stream waves module count.</summary>
        [XmlIgnore]
        public int StreamWavesModuleCount
        {
            get { return m_StreamWavesModules.Count; }
        }

        /// <summary>Gets the override file count.</summary>
        [XmlIgnore]
        public int OverrideFileCount
        {
            get { return m_OverrideFiles.Count; }
        }

        /// <summary>Gets the stream waves file count.</summary>
        [XmlIgnore]
        public int StreamWavesFileCount
        {
            get { return m_StreamWavesFiles.Count; }
        }

        /// <summary>Gets the total module count.</summary>
        [XmlIgnore]
        public int TotalModuleCount
        {
            get
            {
                return ModuleCount +
                       LipsModuleCount +
                       StreamWavesModuleCount;
            }
        }

        /// <summary>
        /// Returns the total number of resource references
        /// contained within the project.
        /// </summary>
        [XmlIgnore]
        public int TotalResourceCount
        {
            get
            {
                return OverrideFileCount +
                       StreamWavesFileCount +
                       CountModuleResources(m_Modules) +
                       CountModuleResources(m_LipsModules) +
                       CountModuleResources(m_StreamWavesModules);
            }
        }

        /// <summary>Gets whether the empty condition holds. Detailed conditions are not yet documented.</summary>
        [XmlIgnore]
        public bool IsEmpty
        {
            get
            {
                return TotalModuleCount == 0 &&
                       TotalResourceCount == 0;
            }
        }

        #endregion

        #region Resource Hash Tables

        /// <summary>
        /// Returns a case-insensitive lookup table of override files.
        /// </summary>
        [XmlIgnore]
        public Hashtable OverrideFilesHashTable
        {
            get
            {
                return CreateFileHashTable(m_OverrideFiles);
            }
        }

        /// <summary>
        /// Returns a case-insensitive lookup table of streamed audio files.
        /// </summary>
        [XmlIgnore]
        public Hashtable StreamWavesFilesHashTable
        {
            get
            {
                return CreateFileHashTable(m_StreamWavesFiles);
            }
        }

        #endregion

        #region Standard Module Management

        /// <summary>
        /// Returns the index of a named module.
        /// </summary>
        /// <param name="moduleName">The module name value.</param>
        /// <returns>The value of <c>FindModuleIndex( m_Modules, moduleName)</c>.</returns>
        public int GetModuleIndex(string moduleName)
        {
            return FindModuleIndex(
                m_Modules,
                moduleName);
        }

        /// <summary>
        /// Returns a module at the specified index.
        /// </summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>GetModuleEntry(m_Modules, index)</c>.</returns>
        public ModuleFileEntry GetModule(int index)
        {
            return GetModuleEntry(m_Modules, index);
        }

        /// <summary>
        /// Returns a named module or null when not found.
        /// </summary>
        /// <param name="moduleName">The module name value.</param>
        /// <returns>The value of <c>GetModuleEntry( m_Modules, GetModuleIndex(moduleName))</c>.</returns>
        public ModuleFileEntry GetModule(string moduleName)
        {
            return GetModuleEntry(
                m_Modules,
                GetModuleIndex(moduleName));
        }

        /// <summary>Evaluates the ContainsModule predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="moduleName">The module name value.</param>
        /// <returns>The value of <c>GetModuleIndex(moduleName) &gt;= 0</c>.</returns>
        public bool ContainsModule(string moduleName)
        {
            return GetModuleIndex(moduleName) >= 0;
        }

        /// <summary>Adds module.</summary>
        /// <param name="name">The name value.</param>
        /// <returns>The value of <c>AddModuleEntry( m_Modules, name)</c>.</returns>
        public int AddModule(string name)
        {
            return AddModuleEntry(
                m_Modules,
                name);
        }

        /// <summary>Adds module.</summary>
        /// <param name="module">The module value.</param>
        /// <returns>The value of <c>AddModuleEntry( m_Modules, module)</c>.</returns>
        public int AddModule(ModuleFileEntry module)
        {
            return AddModuleEntry(
                m_Modules,
                module);
        }

        /// <summary>Adds module file.</summary>
        /// <param name="moduleName">The module name value.</param>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <returns>The value of <c>AddFileToModule( m_Modules, moduleName, filePath)</c>.</returns>
        public int AddModuleFile(
            string moduleName,
            string filePath)
        {
            return AddFileToModule(
                m_Modules,
                moduleName,
                filePath);
        }

        /// <summary>Removes module.</summary>
        /// <param name="moduleName">The module name value.</param>
        public void RemoveModule(string moduleName)
        {
            RemoveModuleEntry(
                m_Modules,
                moduleName);
        }

        /// <summary>Removes all modules.</summary>
        public void RemoveAllModules()
        {
            m_Modules.Clear();
        }

        /// <summary>Removes all module files.</summary>
        /// <param name="moduleName">The module name value.</param>
        public void RemoveAllModuleFiles(string moduleName)
        {
            ClearModuleFiles(
                m_Modules,
                moduleName);
        }

        /// <summary>Gets module names.</summary>
        /// <returns>The value of <c>GetModuleNameList(m_Modules)</c>.</returns>
        public ArrayList GetModuleNames()
        {
            return GetModuleNameList(m_Modules);
        }

        /// <summary>Gets module files.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>GetModuleFileCollection( m_Modules, index)</c>.</returns>
        public ArrayList GetModuleFiles(int index)
        {
            return GetModuleFileCollection(
                m_Modules,
                index);
        }

        /// <summary>Gets module files.</summary>
        /// <param name="moduleName">The module name value.</param>
        /// <returns>The value of <c>GetModuleFiles( GetModuleIndex(moduleName))</c>.</returns>
        public ArrayList GetModuleFiles(string moduleName)
        {
            return GetModuleFiles(
                GetModuleIndex(moduleName));
        }

        /// <summary>Removes module file.</summary>
        /// <param name="moduleName">The module name value.</param>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <returns>The value of <c>RemoveFileFromModule( m_Modules, moduleName, filePath)</c>.</returns>
        public int RemoveModuleFile(
            string moduleName,
            string filePath)
        {
            return RemoveFileFromModule(
                m_Modules,
                moduleName,
                filePath);
        }

        /// <summary>
        /// Returns a strongly typed list of standard modules.
        /// </summary>
        /// <returns>The value of <c>GetTypedModuleList(m_Modules)</c>.</returns>
        public List<ModuleFileEntry> GetModules()
        {
            return GetTypedModuleList(m_Modules);
        }

        #endregion

        #region Override Resource Management

        /// <summary>
        /// Adds an override resource and returns its collection index.
        /// </summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <returns>The value of <c>AddStandaloneFile( m_OverrideFiles, filePath)</c>.</returns>
        public int AddOverrideFile(string filePath)
        {
            return AddStandaloneFile(
                m_OverrideFiles,
                filePath);
        }

        /// <summary>Gets override file index.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <returns>The value of <c>FindFileIndex( m_OverrideFiles, filePath)</c>.</returns>
        public int GetOverrideFileIndex(string filePath)
        {
            return FindFileIndex(
                m_OverrideFiles,
                filePath);
        }

        /// <summary>Evaluates the ContainsOverrideFile predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <returns>The value of <c>GetOverrideFileIndex(filePath) &gt;= 0</c>.</returns>
        public bool ContainsOverrideFile(string filePath)
        {
            return GetOverrideFileIndex(filePath) >= 0;
        }

        /// <summary>Removes override file.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <returns>The value of <c>RemoveStandaloneFile( m_OverrideFiles, filePath)</c>.</returns>
        public int RemoveOverrideFile(string filePath)
        {
            return RemoveStandaloneFile(
                m_OverrideFiles,
                filePath);
        }

        /// <summary>Removes all override files.</summary>
        public void RemoveAllOverrideFiles()
        {
            m_OverrideFiles.Clear();
        }

        /// <summary>Gets override file array.</summary>
        /// <returns>The value of <c>GetTypedFileList( m_OverrideFiles).ToArray()</c>.</returns>
        public string[] GetOverrideFileArray()
        {
            return GetTypedFileList(
                m_OverrideFiles).ToArray();
        }

        #endregion

        #region Lip-Sync Module Management

        /// <summary>Gets lips module index.</summary>
        /// <param name="moduleName">The module name value.</param>
        /// <returns>The value of <c>FindModuleIndex( m_LipsModules, moduleName)</c>.</returns>
        public int GetLipsModuleIndex(string moduleName)
        {
            return FindModuleIndex(
                m_LipsModules,
                moduleName);
        }

        /// <summary>Gets lips module.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>GetModuleEntry( m_LipsModules, index)</c>.</returns>
        public ModuleFileEntry GetLipsModule(int index)
        {
            return GetModuleEntry(
                m_LipsModules,
                index);
        }

        /// <summary>Gets lips module.</summary>
        /// <param name="moduleName">The module name value.</param>
        /// <returns>The value of <c>GetLipsModule( GetLipsModuleIndex(moduleName))</c>.</returns>
        public ModuleFileEntry GetLipsModule(string moduleName)
        {
            return GetLipsModule(
                GetLipsModuleIndex(moduleName));
        }

        /// <summary>Evaluates the ContainsLipsModule predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="moduleName">The module name value.</param>
        /// <returns>The value of <c>GetLipsModuleIndex(moduleName) &gt;= 0</c>.</returns>
        public bool ContainsLipsModule(string moduleName)
        {
            return GetLipsModuleIndex(moduleName) >= 0;
        }

        /// <summary>Adds lips module.</summary>
        /// <param name="name">The name value.</param>
        /// <returns>The value of <c>AddModuleEntry( m_LipsModules, name)</c>.</returns>
        public int AddLipsModule(string name)
        {
            return AddModuleEntry(
                m_LipsModules,
                name);
        }

        /// <summary>Adds lips module.</summary>
        /// <param name="module">The module value.</param>
        /// <returns>The value of <c>AddModuleEntry( m_LipsModules, module)</c>.</returns>
        public int AddLipsModule(ModuleFileEntry module)
        {
            return AddModuleEntry(
                m_LipsModules,
                module);
        }

        /// <summary>Adds lips module file.</summary>
        /// <param name="moduleName">The module name value.</param>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <returns>The value of <c>AddFileToModule( m_LipsModules, moduleName, filePath)</c>.</returns>
        public int AddLipsModuleFile(
            string moduleName,
            string filePath)
        {
            return AddFileToModule(
                m_LipsModules,
                moduleName,
                filePath);
        }

        /// <summary>Removes lips module.</summary>
        /// <param name="moduleName">The module name value.</param>
        public void RemoveLipsModule(string moduleName)
        {
            RemoveModuleEntry(
                m_LipsModules,
                moduleName);
        }

        /// <summary>Removes all lips modules.</summary>
        public void RemoveAllLipsModules()
        {
            m_LipsModules.Clear();
        }

        /// <summary>Removes all lips module files.</summary>
        /// <param name="moduleName">The module name value.</param>
        public void RemoveAllLipsModuleFiles(
            string moduleName)
        {
            ClearModuleFiles(
                m_LipsModules,
                moduleName);
        }

        /// <summary>Gets lips module names.</summary>
        /// <returns>The value of <c>GetModuleNameList(m_LipsModules)</c>.</returns>
        public ArrayList GetLipsModuleNames()
        {
            return GetModuleNameList(m_LipsModules);
        }

        /// <summary>Gets lips module files.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>GetModuleFileCollection( m_LipsModules, index)</c>.</returns>
        public ArrayList GetLipsModuleFiles(int index)
        {
            return GetModuleFileCollection(
                m_LipsModules,
                index);
        }

        /// <summary>Gets lips module files.</summary>
        /// <param name="moduleName">The module name value.</param>
        /// <returns>The value of <c>GetLipsModuleFiles( GetLipsModuleIndex(moduleName))</c>.</returns>
        public ArrayList GetLipsModuleFiles(
            string moduleName)
        {
            return GetLipsModuleFiles(
                GetLipsModuleIndex(moduleName));
        }

        /// <summary>Removes lips module file.</summary>
        /// <param name="moduleName">The module name value.</param>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <returns>The value of <c>RemoveFileFromModule( m_LipsModules, moduleName, filePath)</c>.</returns>
        public int RemoveLipsModuleFile(
            string moduleName,
            string filePath)
        {
            return RemoveFileFromModule(
                m_LipsModules,
                moduleName,
                filePath);
        }

        /// <summary>Gets lips modules.</summary>
        /// <returns>The value of <c>GetTypedModuleList(m_LipsModules)</c>.</returns>
        public List<ModuleFileEntry> GetLipsModules()
        {
            return GetTypedModuleList(m_LipsModules);
        }

        #endregion

        #region Streamed Audio Module Management

        /// <summary>Gets stream waves module index.</summary>
        /// <param name="moduleName">The module name value.</param>
        /// <returns>The value of <c>FindModuleIndex( m_StreamWavesModules, moduleName)</c>.</returns>
        public int GetStreamWavesModuleIndex(
            string moduleName)
        {
            return FindModuleIndex(
                m_StreamWavesModules,
                moduleName);
        }

        /// <summary>Gets stream waves module.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>GetModuleEntry( m_StreamWavesModules, index)</c>.</returns>
        public ModuleFileEntry GetStreamWavesModule(
            int index)
        {
            return GetModuleEntry(
                m_StreamWavesModules,
                index);
        }

        /// <summary>Gets stream waves module.</summary>
        /// <param name="moduleName">The module name value.</param>
        /// <returns>The value of <c>GetStreamWavesModule( GetStreamWavesModuleIndex(moduleName))</c>.</returns>
        public ModuleFileEntry GetStreamWavesModule(
            string moduleName)
        {
            return GetStreamWavesModule(
                GetStreamWavesModuleIndex(moduleName));
        }

        /// <summary>Evaluates the ContainsStreamWavesModule predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="moduleName">The module name value.</param>
        /// <returns>The value of <c>GetStreamWavesModuleIndex(moduleName) &gt;= 0</c>.</returns>
        public bool ContainsStreamWavesModule(
            string moduleName)
        {
            return GetStreamWavesModuleIndex(moduleName) >= 0;
        }

        /// <summary>Adds stream waves module.</summary>
        /// <param name="name">The name value.</param>
        /// <returns>The value of <c>AddModuleEntry( m_StreamWavesModules, name)</c>.</returns>
        public int AddStreamWavesModule(string name)
        {
            return AddModuleEntry(
                m_StreamWavesModules,
                name);
        }

        /// <summary>Adds stream waves module.</summary>
        /// <param name="module">The module value.</param>
        /// <returns>The value of <c>AddModuleEntry( m_StreamWavesModules, module)</c>.</returns>
        public int AddStreamWavesModule(
            ModuleFileEntry module)
        {
            return AddModuleEntry(
                m_StreamWavesModules,
                module);
        }

        /// <summary>Adds stream waves module file.</summary>
        /// <param name="moduleName">The module name value.</param>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <returns>The value of <c>AddFileToModule( m_StreamWavesModules, moduleName, filePath)</c>.</returns>
        public int AddStreamWavesModuleFile(
            string moduleName,
            string filePath)
        {
            return AddFileToModule(
                m_StreamWavesModules,
                moduleName,
                filePath);
        }

        /// <summary>Removes stream waves module.</summary>
        /// <param name="moduleName">The module name value.</param>
        public void RemoveStreamWavesModule(
            string moduleName)
        {
            RemoveModuleEntry(
                m_StreamWavesModules,
                moduleName);
        }

        /// <summary>Removes all stream waves modules.</summary>
        public void RemoveAllStreamWavesModules()
        {
            m_StreamWavesModules.Clear();
        }

        /// <summary>Removes all stream waves module files.</summary>
        /// <param name="moduleName">The module name value.</param>
        public void RemoveAllStreamWavesModuleFiles(
            string moduleName)
        {
            ClearModuleFiles(
                m_StreamWavesModules,
                moduleName);
        }

        /// <summary>Gets stream waves module names.</summary>
        /// <returns>The value of <c>GetModuleNameList( m_StreamWavesModules)</c>.</returns>
        public ArrayList GetStreamWavesModuleNames()
        {
            return GetModuleNameList(
                m_StreamWavesModules);
        }

        /// <summary>Gets stream waves module files.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>GetModuleFileCollection( m_StreamWavesModules, index)</c>.</returns>
        public ArrayList GetStreamWavesModuleFiles(
            int index)
        {
            return GetModuleFileCollection(
                m_StreamWavesModules,
                index);
        }

        /// <summary>Gets stream waves module files.</summary>
        /// <param name="moduleName">The module name value.</param>
        /// <returns>The value of <c>GetStreamWavesModuleFiles( GetStreamWavesModuleIndex(moduleName))</c>.</returns>
        public ArrayList GetStreamWavesModuleFiles(
            string moduleName)
        {
            return GetStreamWavesModuleFiles(
                GetStreamWavesModuleIndex(moduleName));
        }

        /// <summary>Removes stream waves module file.</summary>
        /// <param name="moduleName">The module name value.</param>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <returns>The value of <c>RemoveFileFromModule( m_StreamWavesModules, moduleName, filePath)</c>.</returns>
        public int RemoveStreamWavesModuleFile(
            string moduleName,
            string filePath)
        {
            return RemoveFileFromModule(
                m_StreamWavesModules,
                moduleName,
                filePath);
        }

        /// <summary>Gets stream waves modules.</summary>
        /// <returns>The value of <c>GetTypedModuleList( m_StreamWavesModules)</c>.</returns>
        public List<ModuleFileEntry> GetStreamWavesModules()
        {
            return GetTypedModuleList(
                m_StreamWavesModules);
        }

        #endregion

        #region Standalone Streamed Audio Management

        /// <summary>Adds stream waves file.</summary>
        /// <param name="name">The name value.</param>
        /// <returns>The value of <c>AddStandaloneFile( m_StreamWavesFiles, name)</c>.</returns>
        public int AddStreamWavesFile(string name)
        {
            return AddStandaloneFile(
                m_StreamWavesFiles,
                name);
        }

        /// <summary>Gets stream waves file index.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <returns>The value of <c>FindFileIndex( m_StreamWavesFiles, filePath)</c>.</returns>
        public int GetStreamWavesFileIndex(string filePath)
        {
            return FindFileIndex(
                m_StreamWavesFiles,
                filePath);
        }

        /// <summary>Evaluates the ContainsStreamWavesFile predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <returns>The value of <c>GetStreamWavesFileIndex(filePath) &gt;= 0</c>.</returns>
        public bool ContainsStreamWavesFile(string filePath)
        {
            return GetStreamWavesFileIndex(filePath) >= 0;
        }

        /// <summary>Removes stream waves file.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <returns>The value of <c>RemoveStandaloneFile( m_StreamWavesFiles, filePath)</c>.</returns>
        public int RemoveStreamWavesFile(string filePath)
        {
            return RemoveStandaloneFile(
                m_StreamWavesFiles,
                filePath);
        }

        /// <summary>Removes all stream waves files.</summary>
        public void RemoveAllStreamWavesFiles()
        {
            m_StreamWavesFiles.Clear();
        }

        /// <summary>Gets stream waves file array.</summary>
        /// <returns>The value of <c>GetTypedFileList( m_StreamWavesFiles).ToArray()</c>.</returns>
        public string[] GetStreamWavesFileArray()
        {
            return GetTypedFileList(
                m_StreamWavesFiles).ToArray();
        }

        #endregion

        #region Project Management

        /// <summary>
        /// Removes all resource references without changing
        /// the project name, game or deployment configuration.
        /// </summary>
        public void ClearResources()
        {
            RemoveAllModules();
            RemoveAllOverrideFiles();
            RemoveAllLipsModules();
            RemoveAllStreamWavesModules();
            RemoveAllStreamWavesFiles();
        }

        /// <summary>
        /// Returns every resource reference contained in the project.
        /// Duplicate references are preserved.
        /// </summary>
        /// <returns>The value of <c>files</c>.</returns>
        public List<string> GetAllResourceFiles()
        {
            List<string> files = new List<string>();

            files.AddRange(
                GetTypedFileList(m_OverrideFiles));

            files.AddRange(
                GetTypedFileList(m_StreamWavesFiles));

            AppendModuleResources(files, m_Modules);
            AppendModuleResources(files, m_LipsModules);
            AppendModuleResources(files, m_StreamWavesModules);

            return files;
        }

        /// <summary>
        /// Returns every distinct resource reference.
        /// </summary>
        /// <returns>The value of <c>result</c>.</returns>
        public List<string> GetUniqueResourceFiles()
        {
            HashSet<string> knownFiles =
                new HashSet<string>(
                    StringComparer.OrdinalIgnoreCase);

            List<string> result = new List<string>();

            foreach (string filePath in GetAllResourceFiles())
            {
                if (knownFiles.Add(filePath))
                {
                    result.Add(filePath);
                }
            }

            return result;
        }

        /// <summary>
        /// Creates an independent copy of the entire project,
        /// including its module and resource collections.
        /// </summary>
        /// <returns>The value of <c>result</c>.</returns>
        public clsProject Clone()
        {
            clsProject result = new clsProject();

            result.Name = Name;
            result.Author = Author;
            result.TemplateId = TemplateId;
            result.ModManifestPath = ModManifestPath;
            result.DebugFilePath = DebugFilePath;
            result.ReleaseFilePath = ReleaseFilePath;
            result.KotorVersionIndex = KotorVersionIndex;

            result.OverrideFiles =
                new ArrayList(GetOverrideFileArray());

            result.StreamWavesFiles =
                new ArrayList(GetStreamWavesFileArray());

            result.Modules =
                CloneModuleCollection(m_Modules);

            result.LipsModules =
                CloneModuleCollection(m_LipsModules);

            result.StreamWavesModules =
                CloneModuleCollection(m_StreamWavesModules);

            return result;
        }

        /// <summary>
        /// Returns a descriptive representation of the project.
        /// </summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public override string ToString()
        {
            return string.Format(
                "{0} [{1}] - {2} modules, {3} resources",
                Name,
                GameName,
                TotalModuleCount,
                TotalResourceCount);
        }

        #endregion

        #region Project Validation

        /// <summary>
        /// Determines whether a game index is supported.
        /// </summary>
        /// <param name="gameIndex">The SDK game index: 0 for KotOR, 1 for KotOR II.</param>
        /// <returns>The value of <c>gameIndex == GameUnspecified || gameIndex == GameKotor || gameIndex == GameKotor2</c>.</returns>
        public static bool IsValidGameIndex(int gameIndex)
        {
            return gameIndex == GameUnspecified ||
                   gameIndex == GameKotor ||
                   gameIndex == GameKotor2;
        }

        /// <summary>
        /// Validates the project's configuration and resource collections.
        /// Returns a collection of validation errors.
        /// </summary>
        /// <returns>The value of <c>errors</c>.</returns>
        public List<string> Validate()
        {
            List<string> errors = new List<string>();

            if (string.IsNullOrWhiteSpace(Name))
            {
                errors.Add("The project name is missing.");
            }

            if (!IsValidGameIndex(KotorVersionIndex))
            {
                errors.Add("The target game index is invalid.");
            }

            ValidateFileCollection(
                m_OverrideFiles,
                "Override files",
                errors);

            ValidateFileCollection(
                m_StreamWavesFiles,
                "Streamed audio files",
                errors);

            ValidateModuleCollection(
                m_Modules,
                "Modules",
                errors);

            ValidateModuleCollection(
                m_LipsModules,
                "Lip-sync modules",
                errors);

            ValidateModuleCollection(
                m_StreamWavesModules,
                "Streamed audio modules",
                errors);

            return errors;
        }

        /// <summary>
        /// Determines whether the project passes structural validation.
        /// </summary>
        [XmlIgnore]
        public bool IsValid
        {
            get
            {
                return Validate().Count == 0;
            }
        }

        #endregion

        #region Internal Module Collection Operations

        /// <summary>Finds module index.</summary>
        /// <param name="modules">The modules value.</param>
        /// <param name="moduleName">The module name value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static int FindModuleIndex(
            ArrayList modules,
            string moduleName)
        {
            if (string.IsNullOrWhiteSpace(moduleName))
            {
                return -1;
            }

            for (int index = 0;
                 index < modules.Count;
                 index++)
            {
                ModuleFileEntry module =
                    RequireModule(modules[index]);

                if (string.Equals(
                    module.ModuleName,
                    moduleName,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return index;
                }
            }

            return -1;
        }

        /// <summary>Gets module entry.</summary>
        /// <param name="modules">The modules value.</param>
        /// <param name="index">The index value.</param>
        /// <returns>The resulting <c>ModuleFileEntry</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static ModuleFileEntry GetModuleEntry(
            ArrayList modules,
            int index)
        {
            if (index < 0 || index >= modules.Count)
            {
                return null;
            }

            return RequireModule(modules[index]);
        }

        /// <summary>Adds module entry.</summary>
        /// <param name="modules">The modules value.</param>
        /// <param name="moduleName">The module name value.</param>
        /// <returns>The value of <c>AddModuleEntry( modules, new ModuleFileEntry(moduleName))</c>.</returns>
        private static int AddModuleEntry(
            ArrayList modules,
            string moduleName)
        {
            ValidateName(moduleName, "moduleName");

            return AddModuleEntry(
                modules,
                new ModuleFileEntry(moduleName));
        }

        /// <summary>Adds module entry.</summary>
        /// <param name="modules">The modules value.</param>
        /// <param name="module">The module value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: module.</exception>
        private static int AddModuleEntry(
            ArrayList modules,
            ModuleFileEntry module)
        {
            if (module == null)
            {
                throw new ArgumentNullException("module");
            }

            ValidateName(
                module.ModuleName,
                "module.ModuleName");

            int existingIndex = FindModuleIndex(
                modules,
                module.ModuleName);

            if (existingIndex >= 0)
            {
                return existingIndex;
            }

            return modules.Add(module);
        }

        /// <summary>Removes module entry.</summary>
        /// <param name="modules">The modules value.</param>
        /// <param name="moduleName">The module name value.</param>
        private static void RemoveModuleEntry(
            ArrayList modules,
            string moduleName)
        {
            int index = FindModuleIndex(
                modules,
                moduleName);

            if (index >= 0)
            {
                modules.RemoveAt(index);
            }
        }

        /// <summary>Adds file to module.</summary>
        /// <param name="modules">The modules value.</param>
        /// <param name="moduleName">The module name value.</param>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static int AddFileToModule(
            ArrayList modules,
            string moduleName,
            string filePath)
        {
            ModuleFileEntry module = GetModuleEntry(
                modules,
                FindModuleIndex(modules, moduleName));

            if (module == null)
            {
                return OperationFailed;
            }

            module.AddFile(filePath);

            return OperationSuccess;
        }

        /// <summary>Removes file from module.</summary>
        /// <param name="modules">The modules value.</param>
        /// <param name="moduleName">The module name value.</param>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static int RemoveFileFromModule(
            ArrayList modules,
            string moduleName,
            string filePath)
        {
            ModuleFileEntry module = GetModuleEntry(
                modules,
                FindModuleIndex(modules, moduleName));

            if (module == null)
            {
                return OperationFailed;
            }

            return module.RemoveFile(filePath)
                ? OperationSuccess
                : OperationFailed;
        }

        /// <summary>Clears module files.</summary>
        /// <param name="modules">The modules value.</param>
        /// <param name="moduleName">The module name value.</param>
        private static void ClearModuleFiles(
            ArrayList modules,
            string moduleName)
        {
            ModuleFileEntry module = GetModuleEntry(
                modules,
                FindModuleIndex(modules, moduleName));

            if (module != null)
            {
                module.ClearFiles();
            }
        }

        /// <summary>Gets module file collection.</summary>
        /// <param name="modules">The modules value.</param>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>module != null ? module.ModuleFiles : null</c>.</returns>
        private static ArrayList GetModuleFileCollection(
            ArrayList modules,
            int index)
        {
            ModuleFileEntry module =
                GetModuleEntry(modules, index);

            return module != null
                ? module.ModuleFiles
                : null;
        }

        /// <summary>Gets module name list.</summary>
        /// <param name="modules">The modules value.</param>
        /// <returns>The value of <c>names</c>.</returns>
        private static ArrayList GetModuleNameList(
            ArrayList modules)
        {
            ArrayList names = new ArrayList(
                modules.Count);

            foreach (object item in modules)
            {
                names.Add(
                    RequireModule(item).ModuleName);
            }

            return names;
        }

        /// <summary>Gets typed module list.</summary>
        /// <param name="modules">The modules value.</param>
        /// <returns>The value of <c>result</c>.</returns>
        private static List<ModuleFileEntry> GetTypedModuleList(
            ArrayList modules)
        {
            List<ModuleFileEntry> result =
                new List<ModuleFileEntry>(
                    modules.Count);

            foreach (object item in modules)
            {
                result.Add(RequireModule(item));
            }

            return result;
        }

        /// <summary>Clones module collection.</summary>
        /// <param name="modules">The modules value.</param>
        /// <returns>The value of <c>result</c>.</returns>
        private static ArrayList CloneModuleCollection(
            ArrayList modules)
        {
            ArrayList result = new ArrayList(
                modules.Count);

            foreach (object item in modules)
            {
                result.Add(
                    RequireModule(item).Clone());
            }

            return result;
        }

        /// <summary>Performs the count module resources operation.</summary>
        /// <param name="modules">The modules value.</param>
        /// <returns>The value of <c>count</c>.</returns>
        private static int CountModuleResources(
            ArrayList modules)
        {
            int count = 0;

            foreach (object item in modules)
            {
                count += RequireModule(item).FileCount;
            }

            return count;
        }

        /// <summary>Appends module resources.</summary>
        /// <param name="destination">The destination value.</param>
        /// <param name="modules">The modules value.</param>
        private static void AppendModuleResources(
            List<string> destination,
            ArrayList modules)
        {
            foreach (object item in modules)
            {
                destination.AddRange(
                    RequireModule(item).GetFileList());
            }
        }

        #endregion

        #region Internal File Collection Operations

        /// <summary>Finds file index.</summary>
        /// <param name="files">The files value.</param>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static int FindFileIndex(
            ArrayList files,
            string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                return -1;
            }

            for (int index = 0;
                 index < files.Count;
                 index++)
            {
                string existingFile =
                    RequireFileName(files[index]);

                if (string.Equals(
                    existingFile,
                    filePath,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return index;
                }
            }

            return -1;
        }

        /// <summary>Adds standalone file.</summary>
        /// <param name="files">The files value.</param>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static int AddStandaloneFile(
            ArrayList files,
            string filePath)
        {
            ValidateName(filePath, "filePath");

            int existingIndex = FindFileIndex(
                files,
                filePath);

            if (existingIndex >= 0)
            {
                return existingIndex;
            }

            return files.Add(filePath);
        }

        /// <summary>Removes standalone file.</summary>
        /// <param name="files">The files value.</param>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static int RemoveStandaloneFile(
            ArrayList files,
            string filePath)
        {
            int index = FindFileIndex(
                files,
                filePath);

            if (index < 0)
            {
                return OperationFailed;
            }

            files.RemoveAt(index);

            return OperationSuccess;
        }

        /// <summary>Gets typed file list.</summary>
        /// <param name="files">The files value.</param>
        /// <returns>The value of <c>result</c>.</returns>
        private static List<string> GetTypedFileList(
            ArrayList files)
        {
            List<string> result = new List<string>(
                files.Count);

            foreach (object item in files)
            {
                result.Add(RequireFileName(item));
            }

            return result;
        }

        /// <summary>Creates file hash table.</summary>
        /// <param name="files">The files value.</param>
        /// <returns>The value of <c>result</c>.</returns>
        private static Hashtable CreateFileHashTable(
            ArrayList files)
        {
            Hashtable result = new Hashtable(
                files.Count,
                StringComparer.OrdinalIgnoreCase);

            foreach (object item in files)
            {
                string filePath = RequireFileName(item);

                if (!result.ContainsKey(filePath))
                {
                    result.Add(
                        filePath,
                        string.Empty);
                }
            }

            return result;
        }

        #endregion

        #region Internal Validation

        /// <summary>Validates name.</summary>
        /// <param name="value">The value value.</param>
        /// <param name="parameterName">The parameter name value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: A non-empty value must be specified..</exception>
        private static void ValidateName(
            string value,
            string parameterName)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException(
                    "A non-empty value must be specified.",
                    parameterName);
            }
        }

        /// <summary>Performs the require module operation.</summary>
        /// <param name="value">The value value.</param>
        /// <returns>The value of <c>module</c>.</returns>
        /// <exception cref="InvalidOperationException">An explicit validation or operation check in this member fails.</exception>
        private static ModuleFileEntry RequireModule(
            object value)
        {
            ModuleFileEntry module =
                value as ModuleFileEntry;

            if (module == null)
            {
                throw new InvalidOperationException(
                    "The module collection contains " +
                    "an invalid module entry.");
            }

            return module;
        }

        /// <summary>Performs the require file name operation.</summary>
        /// <param name="value">The value value.</param>
        /// <returns>The value of <c>filePath</c>.</returns>
        /// <exception cref="InvalidOperationException">An explicit validation or operation check in this member fails.</exception>
        private static string RequireFileName(
            object value)
        {
            string filePath = value as string;

            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new InvalidOperationException(
                    "The resource collection contains " +
                    "an invalid file reference.");
            }

            return filePath;
        }

        /// <summary>Validates file collection.</summary>
        /// <param name="files">The files value.</param>
        /// <param name="collectionName">The collection name value.</param>
        /// <param name="errors">The errors value.</param>
        private static void ValidateFileCollection(
            ArrayList files,
            string collectionName,
            List<string> errors)
        {
            HashSet<string> knownFiles =
                new HashSet<string>(
                    StringComparer.OrdinalIgnoreCase);

            for (int index = 0;
                 index < files.Count;
                 index++)
            {
                string filePath = files[index] as string;

                if (string.IsNullOrWhiteSpace(filePath))
                {
                    errors.Add(
                        string.Format(
                            "{0}: Invalid resource at index {1}.",
                            collectionName,
                            index));

                    continue;
                }

                if (!knownFiles.Add(filePath))
                {
                    errors.Add(
                        string.Format(
                            "{0}: Duplicate resource '{1}'.",
                            collectionName,
                            filePath));
                }
            }
        }

        /// <summary>Validates module collection.</summary>
        /// <param name="modules">The modules value.</param>
        /// <param name="collectionName">The collection name value.</param>
        /// <param name="errors">The errors value.</param>
        private static void ValidateModuleCollection(
            ArrayList modules,
            string collectionName,
            List<string> errors)
        {
            HashSet<string> knownModules =
                new HashSet<string>(
                    StringComparer.OrdinalIgnoreCase);

            for (int index = 0;
                 index < modules.Count;
                 index++)
            {
                ModuleFileEntry module =
                    modules[index] as ModuleFileEntry;

                if (module == null)
                {
                    errors.Add(
                        string.Format(
                            "{0}: Invalid module at index {1}.",
                            collectionName,
                            index));

                    continue;
                }

                if (string.IsNullOrWhiteSpace(
                    module.ModuleName))
                {
                    errors.Add(
                        string.Format(
                            "{0}: Module at index {1} has no name.",
                            collectionName,
                            index));
                }
                else if (!knownModules.Add(module.ModuleName))
                {
                    errors.Add(
                        string.Format(
                            "{0}: Duplicate module '{1}'.",
                            collectionName,
                            module.ModuleName));
                }

                if (string.IsNullOrWhiteSpace(
                    module.PackageType))
                {
                    errors.Add(
                        string.Format(
                            "{0}: Module '{1}' has no package type.",
                            collectionName,
                            module.ModuleName));
                }

                ValidateFileCollection(
                    module.ModuleFiles,
                    collectionName + "/" + module.ModuleName,
                    errors);
            }
        }

        #endregion
    }
}
