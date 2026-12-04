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

        private string m_ProjectFilePath;
        private clsProject m_Project;

        private static readonly XmlSerializer ProjectSerializer =
            new XmlSerializer(typeof(clsProject));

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
        public clsProjectManager(string projectFilePath)
            : this()
        {
            LoadProject(projectFilePath);
        }

        /// <summary>
        /// Initializes a new named project.
        /// The project is not saved automatically.
        /// </summary>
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
        public clsProject ReloadProject()
        {
            return LoadProject();
        }

        /// <summary>
        /// Attempts to load a project file.
        /// The current project is preserved if loading fails.
        /// </summary>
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
            EnsureProjectFilePath();

            SaveProject(
                m_ProjectFilePath,
                m_Project);
        }

        /// <summary>
        /// Saves a specified project to a specified file.
        /// Does not change the currently managed project or path.
        /// </summary>
        public void SaveProject(
            string projectFilePath,
            clsProject project)
        {
            WriteProjectFile(
                projectFilePath,
                project);
        }

        /// <summary>
        /// Saves the current project to a new file and updates
        /// the current project file path.
        /// </summary>
        public void SaveProjectAs(string projectFilePath)
        {
            string normalizedPath =
                NormalizeProjectPath(projectFilePath);

            WriteProjectFile(
                normalizedPath,
                m_Project);

            m_ProjectFilePath = normalizedPath;
        }

        /// <summary>
        /// Attempts to save the current project.
        /// </summary>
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
        public static void WriteProjectFile(
            string projectFilePath,
            clsProject project)
        {
            if (project == null)
            {
                throw new ArgumentNullException("project");
            }

            string filePath =
                NormalizeProjectPath(projectFilePath);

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
        public ArrayList GetProjectOverrideFiles()
        {
            return m_Project.OverrideFiles;
        }

        /// <summary>
        /// Returns the number of standard project modules.
        /// </summary>
        public int GetProjectModuleCount()
        {
            return m_Project.ModuleCount;
        }

        /// <summary>
        /// Returns the resources associated with a module index.
        /// </summary>
        public ArrayList GetProjectModuleFiles(int fileNum)
        {
            return m_Project.GetModuleFiles(fileNum);
        }

        /// <summary>
        /// Returns the resources associated with a named module.
        /// </summary>
        public ArrayList GetProjectModuleFiles(
            string moduleName)
        {
            return m_Project.GetModuleFiles(moduleName);
        }

        /// <summary>
        /// Returns the project's standard module names.
        /// </summary>
        public ArrayList GetProjectModuleNames()
        {
            return m_Project.GetModuleNames();
        }

        /// <summary>
        /// Returns the project's standard module entries.
        /// </summary>
        public List<ModuleFileEntry> GetProjectModules()
        {
            return m_Project.GetModules();
        }

        /// <summary>
        /// Returns the number of lip-sync modules.
        /// </summary>
        public int GetProjectLipsModuleCount()
        {
            return m_Project.LipsModuleCount;
        }

        /// <summary>
        /// Returns resources associated with a lip-sync module.
        /// </summary>
        public ArrayList GetProjectLipsModuleFiles(
            string moduleName)
        {
            return m_Project.GetLipsModuleFiles(
                moduleName);
        }

        /// <summary>
        /// Returns the number of streamed audio modules.
        /// </summary>
        public int GetProjectStreamWavesModuleCount()
        {
            return m_Project.StreamWavesModuleCount;
        }

        /// <summary>
        /// Returns resources associated with an audio module.
        /// </summary>
        public ArrayList GetProjectStreamWavesModuleFiles(
            string moduleName)
        {
            return m_Project.GetStreamWavesModuleFiles(
                moduleName);
        }

        /// <summary>
        /// Returns the standalone streamed audio resources.
        /// </summary>
        public ArrayList GetProjectStreamWavesFiles()
        {
            return m_Project.StreamWavesFiles;
        }

        /// <summary>
        /// Returns all project resource references.
        /// </summary>
        public List<string> GetProjectResourceFiles()
        {
            return m_Project.GetAllResourceFiles();
        }

        /// <summary>
        /// Returns all distinct project resource references.
        /// </summary>
        public List<string> GetUniqueProjectResourceFiles()
        {
            return m_Project.GetUniqueResourceFiles();
        }

        /// <summary>
        /// Returns the total project resource reference count.
        /// </summary>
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
        public List<string> ValidateProject()
        {
            return m_Project.Validate();
        }

        /// <summary>
        /// Validates project structure and optionally checks
        /// whether all referenced resource files exist.
        /// </summary>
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
        public bool IsProjectValid()
        {
            return m_Project.IsValid;
        }

        #endregion

        #region Project Duplication and Backup

        /// <summary>
        /// Creates an independent copy of the current project.
        /// </summary>
        public clsProject CloneProject()
        {
            return m_Project.Clone();
        }

        /// <summary>
        /// Creates and saves an independent project definition.
        /// Does not copy the referenced physical resource files.
        /// </summary>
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

        private void EnsureProjectFilePath()
        {
            if (!HasProjectFilePath)
            {
                throw new InvalidOperationException(
                    "No project file path has been configured.");
            }
        }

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