// Odyssey SDK: clsProjectManager.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace Odyssey.Classes.Systems.ModuleSystem
{
    /// <summary>
    /// Provides project creation, persistence and management
    /// functionality for Odyssey modification projects.
    /// </summary>
    public class clsProjectManager
    {
        #region Private Fields

        /// <summary>Stores the project file path.</summary>
        private string m_ProjectFilePath;
        /// <summary>Stores the project.</summary>
        private clsProject m_Project;

        /// <summary>Stores the project serializer.</summary>
        private static readonly XmlSerializer ProjectSerializer =
            new XmlSerializer(typeof(clsProject));

        /// <summary>Stores the serialization lock.</summary>
        private static readonly object SerializationLock =
            new object();

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes an empty project manager.
        /// </summary>
        public clsProjectManager()
        {
            m_ProjectFilePath = string.Empty;
            m_Project = new clsProject();
        }

        /// <summary>
        /// Initializes the project manager by loading
        /// an existing project file.
        /// </summary>
        /// <param name="projectFilePath">The project file path value.</param>
        public clsProjectManager(string projectFilePath)
            : this()
        {
            LoadProject(projectFilePath);
        }

        /// <summary>
        /// Initializes a new named project.
        /// The project is not saved automatically.
        /// </summary>
        /// <param name="projectFilePath">The project file path value.</param>
        /// <param name="newProjectName">The new project name value.</param>
        public clsProjectManager(
            string projectFilePath,
            string newProjectName)
            : this()
        {
            ProjectFilePath = projectFilePath;

            Project = new clsProject(
                newProjectName);
        }

        /// <summary>
        /// Initializes a new named project targeting
        /// a specified KOTOR game.
        /// </summary>
        /// <param name="projectFilePath">The project file path value.</param>
        /// <param name="newProjectName">The new project name value.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        public clsProjectManager(
            string projectFilePath,
            string newProjectName,
            int kotorVersionIndex)
            : this()
        {
            ProjectFilePath = projectFilePath;

            Project = new clsProject(
                newProjectName,
                kotorVersionIndex);
        }

        #endregion

        #region Properties

        /// <summary>True when this manager was opened read-only. Save As to a different file creates a writable copy.</summary>
        public bool IsReadOnly { get; private set; }

        /// <summary>Loads a project with an optional guard against saving over its source file.</summary>
        public clsProjectManager(string projectFilePath, bool readOnly) : this(projectFilePath)
        {
            IsReadOnly = readOnly;
        }

        /// <summary>
        /// Gets or sets the currently managed project.
        /// </summary>
        public clsProject Project
        {
            get
            {
                return m_Project;
            }
            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException("value");
                }

                m_Project = value;
            }
        }

        /// <summary>
        /// Gets or sets the current project file path.
        /// </summary>
        public string ProjectFilePath
        {
            get
            {
                return m_ProjectFilePath;
            }
            set
            {
                m_ProjectFilePath =
                    NormalizeProjectPath(value);
            }
        }

        /// <summary>
        /// Gets or sets the project's target game index.
        /// </summary>
        public int ProjectKotorVersionIndex
        {
            get
            {
                return m_Project.KotorVersionIndex;
            }
            set
            {
                if (!clsProject.IsValidGameIndex(value))
                {
                    throw new ArgumentOutOfRangeException(
                        "value");
                }

                m_Project.KotorVersionIndex = value;
            }
        }

        /// <summary>
        /// Gets or sets the current project name.
        /// </summary>
        public string ProjectName
        {
            get
            {
                return m_Project.Name;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException(
                        "A project name must be specified.",
                        "value");
                }

                m_Project.Name = value;
            }
        }

        /// <summary>
        /// Returns the directory containing the project file.
        /// </summary>
        public string ProjectDirectory
        {
            get
            {
                if (string.IsNullOrEmpty(
                    m_ProjectFilePath))
                {
                    return string.Empty;
                }

                return Path.GetDirectoryName(
                    m_ProjectFilePath);
            }
        }

        /// <summary>
        /// Returns the filename of the current project.
        /// </summary>
        public string ProjectFileName
        {
            get
            {
                return Path.GetFileName(
                    m_ProjectFilePath);
            }
        }

        /// <summary>
        /// Determines whether the current project exists on disk.
        /// </summary>
        public bool ProjectFileExists
        {
            get
            {
                return File.Exists(
                    m_ProjectFilePath);
            }
        }

        /// <summary>
        /// Determines whether a project file path is configured.
        /// </summary>
        public bool HasProjectFilePath
        {
            get
            {
                return !string.IsNullOrWhiteSpace(
                    m_ProjectFilePath);
            }
        }

        /// <summary>
        /// Returns the size of the saved project file in bytes.
        /// </summary>
        public long ProjectFileSize
        {
            get
            {
                if (!ProjectFileExists)
                {
                    return 0L;
                }

                return new FileInfo(
                    m_ProjectFilePath).Length;
            }
        }

        #endregion

        #region Project Creation

        /// <summary>
        /// Creates a new project and makes it the current project.
        /// </summary>
        /// <param name="projectFilePath">The project file path value.</param>
        /// <param name="projectName">The project name value.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <returns>The value of <c>m_Project</c>.</returns>
        public clsProject CreateProject(
            string projectFilePath,
            string projectName,
            int kotorVersionIndex)
        {
            string normalizedPath =
                NormalizeProjectPath(projectFilePath);

            clsProject newProject = new clsProject(
                projectName,
                kotorVersionIndex);

            m_ProjectFilePath = normalizedPath;
            m_Project = newProject;

            return m_Project;
        }

        /// <summary>
        /// Replaces the current in-memory project with a new project.
        /// Retains the configured project file path.
        /// </summary>
        /// <returns>The value of <c>m_Project</c>.</returns>
        public clsProject ResetProject()
        {
            m_Project = new clsProject();

            return m_Project;
        }

        #endregion

        #region Project Loading

        /// <summary>
        /// Loads the currently configured project file.
        /// </summary>
        /// <returns>The value of <c>LoadProject( m_ProjectFilePath)</c>.</returns>
        public clsProject LoadProject()
        {
            EnsureProjectFilePath();

            return LoadProject(
                m_ProjectFilePath);
        }

        /// <summary>
        /// Loads an existing project file and makes it
        /// the currently managed project.
        /// </summary>
        /// <param name="projectPath">The project path value.</param>
        /// <returns>The value of <c>m_Project</c>.</returns>
        public clsProject LoadProject(string projectPath)
        {
            string normalizedPath =
                NormalizeProjectPath(projectPath);

            clsProject loadedProject =
                ReadProjectFile(normalizedPath);

            m_Project = loadedProject;
            m_ProjectFilePath = normalizedPath;

            return m_Project;
        }

        /// <summary>
        /// Reloads the current project from disk.
        /// Unsaved in-memory changes are discarded.
        /// </summary>
        /// <returns>The value of <c>LoadProject()</c>.</returns>
        public clsProject ReloadProject()
        {
            return LoadProject();
        }

        /// <summary>
        /// Attempts to load a project file.
        /// The current project is preserved if loading fails.
        /// </summary>
        /// <param name="projectPath">The project path value.</param>
        /// <param name="project">Receives project when the operation returns; inspect the result before using this value.</param>
        /// <param name="error">Receives error when the operation returns; inspect the result before using this value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool TryLoadProject(
            string projectPath,
            out clsProject project,
            out Exception error)
        {
            project = null;
            error = null;

            try
            {
                project = LoadProject(projectPath);

                return true;
            }
            catch (Exception ex)
            {
                if (!IsProjectException(ex))
                {
                    throw;
                }

                error = ex;

                return false;
            }
        }

        /// <summary>
        /// Reads a project file without creating or modifying
        /// a project manager instance.
        /// </summary>
        /// <param name="projectFilePath">The project file path value.</param>
        /// <returns>The value of <c>project</c>.</returns>
        public static clsProject ReadProjectFile(
            string projectFilePath)
        {
            string filePath =
                NormalizeProjectPath(projectFilePath);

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
                        clsProject project =
                            ProjectSerializer.Deserialize(reader)
                            as clsProject;

                        if (project == null)
                        {
                            throw new InvalidDataException(
                                "The file does not contain " +
                                "a valid Odyssey project.");
                        }

                        return project;
                    }
                }
            }
        }

        #endregion

        #region Project Saving

        /// <summary>
        /// Saves the currently managed project.
        /// </summary>
        public void SaveProject()
        {
            if (IsReadOnly) throw new InvalidOperationException("This project is open read-only. Use Save As to create a separate copy.");
            EnsureProjectFilePath();

            SaveProject(
                m_ProjectFilePath,
                m_Project);
        }

        /// <summary>
        /// Saves a specified project to a specified file.
        /// Does not change the currently managed project or path.
        /// </summary>
        /// <param name="projectFilePath">The project file path value.</param>
        /// <param name="project">The project value.</param>
        public void SaveProject(
            string projectFilePath,
            clsProject project)
        {
            if (IsReadOnly && String.Equals(NormalizeProjectPath(projectFilePath), m_ProjectFilePath, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("This project is open read-only. Choose a different destination.");
            WriteProjectFile(
                projectFilePath,
                project);
        }

        /// <summary>
        /// Saves the current project to a new file and updates
        /// the current project file path.
        /// </summary>
        /// <param name="projectFilePath">The project file path value.</param>
        public void SaveProjectAs(string projectFilePath)
        {
            string normalizedPath =
                NormalizeProjectPath(projectFilePath);
            if (IsReadOnly && String.Equals(normalizedPath, m_ProjectFilePath, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("This project is open read-only. Choose a different destination.");
            clsProject snapshot = m_Project.Clone();
            if (!String.IsNullOrWhiteSpace(snapshot.ModManifestPath) && !Path.IsPathRooted(snapshot.ModManifestPath) &&
                !String.Equals(Path.GetDirectoryName(normalizedPath), ProjectDirectory, StringComparison.OrdinalIgnoreCase))
            {
                if (!HasProjectFilePath) throw new InvalidOperationException("Save the original project before relocating a relative mod manifest link.");
                snapshot.ModManifestPath = Path.GetFullPath(Path.Combine(ProjectDirectory, snapshot.ModManifestPath));
            }
            WriteProjectFile(normalizedPath, snapshot);
            m_Project.ModManifestPath = snapshot.ModManifestPath;
            m_ProjectFilePath = normalizedPath;
            IsReadOnly = false;
        }

        /// <summary>Resolves and validates this project's linked Game workspace. Returns null for legacy projects without a manifest link.</summary>
        public ModWorkspace ResolveModWorkspace()
        {
            if (String.IsNullOrWhiteSpace(m_Project.ModManifestPath)) return null;
            EnsureProjectFilePath();
            string manifestPath = Path.GetFullPath(Path.Combine(ProjectDirectory, m_Project.ModManifestPath));
            var directory = new DirectoryInfo(Path.GetDirectoryName(manifestPath));
            for (int level = 0; level < 4 && directory != null; level++) directory = directory.Parent;
            if (directory == null) throw new InvalidDataException("The project manifest must be inside Game/game/type/author/name.");
            var workspace = new ModWorkspace(directory.FullName);
            var manifest = workspace.LoadManifest(manifestPath);
            if (m_Project.KotorVersionIndex != (manifest.Game == "K1" ? 0 : 1))
                throw new InvalidDataException("The project and its mod manifest target different games.");
            return workspace;
        }

        /// <summary>
        /// Attempts to save the current project.
        /// </summary>
        /// <param name="error">Receives error when the operation returns; inspect the result before using this value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool TrySaveProject(out Exception error)
        {
            error = null;

            try
            {
                SaveProject();

                return true;
            }
            catch (Exception ex)
            {
                if (!IsProjectException(ex))
                {
                    throw;
                }

                error = ex;

                return false;
            }
        }

        /// <summary>
        /// Writes a project to disk using temporary-file-based
        /// replacement to protect existing project files.
        /// </summary>
        /// <param name="projectFilePath">The project file path value.</param>
        /// <param name="project">The project value.</param>
        public static void WriteProjectFile(
            string projectFilePath,
            clsProject project)
        {
            WriteProjectFile(projectFilePath, project, true);
        }

        /// <summary>Writes a project atomically; overwrite=false also refuses destinations created during the write.</summary>
        public static void WriteProjectFile(string projectFilePath, clsProject project, bool overwrite)
        {
            if (project == null)
            {
                throw new ArgumentNullException("project");
            }

            string filePath =
                NormalizeProjectPath(projectFilePath);
            if (!overwrite && File.Exists(filePath)) throw new IOException("A project file already exists: " + filePath);

            List<string> validationErrors =
                project.Validate();

            if (validationErrors.Count > 0)
            {
                throw new InvalidDataException(
                    "The project contains validation errors:" +
                    Environment.NewLine +
                    string.Join(
                        Environment.NewLine,
                        validationErrors.ToArray()));
            }

            clsProject snapshot = project.Clone();

            string directory =
                Path.GetDirectoryName(filePath);

            Directory.CreateDirectory(directory);

            string temporaryPath = Path.Combine(
                directory,
                Guid.NewGuid().ToString("N") + ".tmp");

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
                        ProjectSerializer.Serialize(
                            stream,
                            snapshot);

                        stream.Flush(true);
                    }

                    if (overwrite && File.Exists(filePath))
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
                            "Project saving failed and the " +
                            "temporary file could not be removed.",
                            saveException,
                            cleanupException);
                    }

                    throw;
                }
            }
        }

        #endregion

        #region Project Resource Access

        /// <summary>
        /// Returns the project's override resource collection.
        /// </summary>
        /// <returns>The value of <c>m_Project.OverrideFiles</c>.</returns>
        public ArrayList GetProjectOverrideFiles()
        {
            return m_Project.OverrideFiles;
        }

        /// <summary>
        /// Returns the number of standard project modules.
        /// </summary>
        /// <returns>The value of <c>m_Project.ModuleCount</c>.</returns>
        public int GetProjectModuleCount()
        {
            return m_Project.ModuleCount;
        }

        /// <summary>
        /// Returns the resources associated with a module index.
        /// </summary>
        /// <param name="fileNum">The file num value.</param>
        /// <returns>The value of <c>m_Project.GetModuleFiles(fileNum)</c>.</returns>
        public ArrayList GetProjectModuleFiles(int fileNum)
        {
            return m_Project.GetModuleFiles(fileNum);
        }

        /// <summary>
        /// Returns the resources associated with a named module.
        /// </summary>
        /// <param name="moduleName">The module name value.</param>
        /// <returns>The value of <c>m_Project.GetModuleFiles(moduleName)</c>.</returns>
        public ArrayList GetProjectModuleFiles(
            string moduleName)
        {
            return m_Project.GetModuleFiles(moduleName);
        }

        /// <summary>
        /// Returns the project's standard module names.
        /// </summary>
        /// <returns>The value of <c>m_Project.GetModuleNames()</c>.</returns>
        public ArrayList GetProjectModuleNames()
        {
            return m_Project.GetModuleNames();
        }

        /// <summary>
        /// Returns the project's standard module entries.
        /// </summary>
        /// <returns>The value of <c>m_Project.GetModules()</c>.</returns>
        public List<ModuleFileEntry> GetProjectModules()
        {
            return m_Project.GetModules();
        }

        /// <summary>
        /// Returns the number of lip-sync modules.
        /// </summary>
        /// <returns>The value of <c>m_Project.LipsModuleCount</c>.</returns>
        public int GetProjectLipsModuleCount()
        {
            return m_Project.LipsModuleCount;
        }

        /// <summary>
        /// Returns resources associated with a lip-sync module.
        /// </summary>
        /// <param name="moduleName">The module name value.</param>
        /// <returns>The value of <c>m_Project.GetLipsModuleFiles( moduleName)</c>.</returns>
        public ArrayList GetProjectLipsModuleFiles(
            string moduleName)
        {
            return m_Project.GetLipsModuleFiles(
                moduleName);
        }

        /// <summary>
        /// Returns the number of streamed audio modules.
        /// </summary>
        /// <returns>The value of <c>m_Project.StreamWavesModuleCount</c>.</returns>
        public int GetProjectStreamWavesModuleCount()
        {
            return m_Project.StreamWavesModuleCount;
        }

        /// <summary>
        /// Returns resources associated with an audio module.
        /// </summary>
        /// <param name="moduleName">The module name value.</param>
        /// <returns>The value of <c>m_Project.GetStreamWavesModuleFiles( moduleName)</c>.</returns>
        public ArrayList GetProjectStreamWavesModuleFiles(
            string moduleName)
        {
            return m_Project.GetStreamWavesModuleFiles(
                moduleName);
        }

        /// <summary>
        /// Returns the standalone streamed audio resources.
        /// </summary>
        /// <returns>The value of <c>m_Project.StreamWavesFiles</c>.</returns>
        public ArrayList GetProjectStreamWavesFiles()
        {
            return m_Project.StreamWavesFiles;
        }

        /// <summary>
        /// Returns all project resource references.
        /// </summary>
        /// <returns>The value of <c>m_Project.GetAllResourceFiles()</c>.</returns>
        public List<string> GetProjectResourceFiles()
        {
            return m_Project.GetAllResourceFiles();
        }

        /// <summary>
        /// Returns all distinct project resource references.
        /// </summary>
        /// <returns>The value of <c>m_Project.GetUniqueResourceFiles()</c>.</returns>
        public List<string> GetUniqueProjectResourceFiles()
        {
            return m_Project.GetUniqueResourceFiles();
        }

        /// <summary>
        /// Returns the total project resource reference count.
        /// </summary>
        /// <returns>The value of <c>m_Project.TotalResourceCount</c>.</returns>
        public int GetProjectResourceCount()
        {
            return m_Project.TotalResourceCount;
        }

        #endregion

        #region Project Path Management

        /// <summary>
        /// Resolves a project resource path relative to
        /// the project file directory.
        /// </summary>
        /// <param name="resourcePath">The resource path value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public string ResolveProjectResourcePath(
            string resourcePath)
        {
            if (string.IsNullOrWhiteSpace(resourcePath))
            {
                throw new ArgumentException(
                    "A resource path must be specified.",
                    "resourcePath");
            }

            if (Path.IsPathRooted(resourcePath))
            {
                return Path.GetFullPath(resourcePath);
            }

            EnsureProjectFilePath();

            return Path.GetFullPath(
                Path.Combine(
                    ProjectDirectory,
                    resourcePath));
        }

        /// <summary>
        /// Determines whether a referenced project resource
        /// exists on disk.
        /// </summary>
        /// <param name="resourcePath">The resource path value.</param>
        /// <returns>The value of <c>File.Exists( ResolveProjectResourcePath(resourcePath))</c>.</returns>
        public bool ProjectResourceExists(
            string resourcePath)
        {
            return File.Exists(
                ResolveProjectResourcePath(resourcePath));
        }

        /// <summary>
        /// Returns all distinct project resource references
        /// that cannot be located on disk.
        /// </summary>
        /// <returns>The value of <c>missingFiles</c>.</returns>
        public List<string> GetMissingProjectResources()
        {
            List<string> missingFiles =
                new List<string>();

            foreach (string resourcePath in
                m_Project.GetUniqueResourceFiles())
            {
                if (!ProjectResourceExists(resourcePath))
                {
                    missingFiles.Add(resourcePath);
                }
            }

            return missingFiles;
        }

        #endregion

        #region Project Validation

        /// <summary>
        /// Returns structural project validation errors.
        /// </summary>
        /// <returns>The value of <c>m_Project.Validate()</c>.</returns>
        public List<string> ValidateProject()
        {
            return m_Project.Validate();
        }

        /// <summary>
        /// Validates project structure and optionally checks
        /// whether all referenced resource files exist.
        /// </summary>
        /// <param name="checkResourceFiles">The check resource files value.</param>
        /// <returns>The resulting <c>List&lt;string&gt;</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public List<string> ValidateProject(
            bool checkResourceFiles)
        {
            List<string> errors =
                m_Project.Validate();

            if (!checkResourceFiles ||
                errors.Count > 0)
            {
                return errors;
            }

            foreach (string resourcePath in
                GetMissingProjectResources())
            {
                errors.Add(
                    "Missing resource: " + resourcePath);
            }

            return errors;
        }

        /// <summary>
        /// Determines whether the project is structurally valid.
        /// </summary>
        /// <returns>The value of <c>m_Project.IsValid</c>.</returns>
        public bool IsProjectValid()
        {
            return m_Project.IsValid;
        }

        #endregion

        #region Project Duplication and Backup

        /// <summary>
        /// Creates an independent copy of the current project.
        /// </summary>
        /// <returns>The value of <c>m_Project.Clone()</c>.</returns>
        public clsProject CloneProject()
        {
            return m_Project.Clone();
        }

        /// <summary>
        /// Creates and saves an independent project definition.
        /// Does not copy the referenced physical resource files.
        /// </summary>
        /// <param name="destinationPath">The destination path value.</param>
        /// <param name="newProjectName">The new project name value.</param>
        /// <returns>The value of <c>manager</c>.</returns>
        public clsProjectManager DuplicateProject(
            string destinationPath,
            string newProjectName)
        {
            clsProjectManager manager =
                new clsProjectManager(
                    destinationPath,
                    newProjectName);

            manager.Project = m_Project.Clone();
            manager.ProjectName = newProjectName;

            manager.SaveProject();

            return manager;
        }

        /// <summary>
        /// Creates a backup of the existing saved project file.
        /// Unsaved in-memory changes are not included.
        /// </summary>
        /// <returns>The value of <c>BackupProject( backupPath, false)</c>.</returns>
        public string BackupProject()
        {
            EnsureProjectFilePath();

            string backupPath =
                m_ProjectFilePath + ".bak";

            return BackupProject(
                backupPath,
                false);
        }

        /// <summary>
        /// Creates a backup at a specified destination.
        /// </summary>
        /// <param name="backupPath">The backup path value.</param>
        /// <param name="overwrite">Whether an existing output may be replaced.</param>
        /// <returns>The value of <c>destination</c>.</returns>
        public string BackupProject(
            string backupPath,
            bool overwrite)
        {
            EnsureProjectFilePath();

            string destination =
                NormalizeProjectPath(backupPath);

            if (string.Equals(
                m_ProjectFilePath,
                destination,
                StringComparison.OrdinalIgnoreCase))
            {
                throw new IOException(
                    "The backup destination cannot be " +
                    "the original project file.");
            }

            Directory.CreateDirectory(
                Path.GetDirectoryName(destination));

            lock (SerializationLock)
            {
                File.Copy(
                    m_ProjectFilePath,
                    destination,
                    overwrite);
            }

            return destination;
        }

        #endregion

        #region Internal Validation

        /// <summary>Checks project file path.</summary>
        /// <exception cref="InvalidOperationException">An explicit check fails: No project file path has been configured..</exception>
        private void EnsureProjectFilePath()
        {
            if (!HasProjectFilePath)
            {
                throw new InvalidOperationException(
                    "No project file path has been configured.");
            }
        }

        /// <summary>Normalizes project path.</summary>
        /// <param name="projectFilePath">The project file path value.</param>
        /// <returns>The value of <c>Path.GetFullPath( projectFilePath)</c>.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: A project file path must be specified..</exception>
        private static string NormalizeProjectPath(
            string projectFilePath)
        {
            if (string.IsNullOrWhiteSpace(projectFilePath))
            {
                throw new ArgumentException(
                    "A project file path must be specified.",
                    "projectFilePath");
            }

            return Path.GetFullPath(
                projectFilePath);
        }

        /// <summary>Evaluates the IsProjectException predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="error">The error value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static bool IsProjectException(
            Exception error)
        {
            AggregateException aggregate =
                error as AggregateException;

            if (aggregate != null)
            {
                foreach (Exception inner in
                    aggregate.Flatten().InnerExceptions)
                {
                    if (!IsProjectException(inner))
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
