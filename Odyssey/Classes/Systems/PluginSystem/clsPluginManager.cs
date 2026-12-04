using System;
using System.IO;
using System.Text;
using System.Xml;
using System.Diagnostics;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Odyssey.Classes.Systems.PluginSystem
{
    /// <summary>
    /// Provides discovery, configuration, validation, installation
    /// and execution services for Odyssey external plugins.
    /// </summary>
    public class clsPluginManager
    {
        #region Fields

        private readonly string _pluginsRoot;
        private readonly string _installedPluginsPath;
        private readonly string _availablePluginsPath;

        private readonly List<clsPluginDefinition> _plugins;
        private readonly List<clsPluginDefinition> _availablePlugins;

        #endregion

        #region Events

        public event EventHandler<clsPluginProgressEventArgs>
            ProgressChanged;

        #endregion

        #region Constructors

        public clsPluginManager()
            : this(Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Plugins"))
        {
        }

        public clsPluginManager(string pluginsRoot)
        {
            if (String.IsNullOrWhiteSpace(pluginsRoot))
            {
                throw new ArgumentException(
                    "A plugin root directory is required.",
                    "pluginsRoot");
            }

            _pluginsRoot = Path.GetFullPath(pluginsRoot);

            _installedPluginsPath = Path.Combine(
                _pluginsRoot,
                "InstalledPlugins.xml");

            _availablePluginsPath = Path.Combine(
                _pluginsRoot,
                "AvailablePlugins.xml");

            _plugins = new List<clsPluginDefinition>();

            _availablePlugins =
                new List<clsPluginDefinition>();
        }

        #endregion

        #region Properties

        public string PluginsRoot
        {
            get { return _pluginsRoot; }
        }

        public string InstalledPluginsPath
        {
            get { return _installedPluginsPath; }
        }

        public string AvailablePluginsPath
        {
            get { return _availablePluginsPath; }
        }

        public List<clsPluginDefinition> Plugins
        {
            get { return _plugins; }
        }

        public List<clsPluginDefinition> AvailablePlugins
        {
            get { return _availablePlugins; }
        }

        public int InstalledPluginCount
        {
            get { return _plugins.Count; }
        }

        public int AvailablePluginCount
        {
            get { return _availablePlugins.Count; }
        }

        #endregion

        #region Plugin Library Initialization

        /// <summary>
        /// Creates the plugin directory and registry files
        /// when they do not already exist.
        /// </summary>
        public void EnsurePluginsRootExists()
        {
            Directory.CreateDirectory(_pluginsRoot);

            CreateLibraryIfMissing(_installedPluginsPath);
            CreateLibraryIfMissing(_availablePluginsPath);
        }

        private static void CreateLibraryIfMissing(
            string filePath)
        {
            if (File.Exists(filePath))
            {
                return;
            }

            const string xml =
                "<?xml version=\"1.0\" encoding=\"utf-8\"?>" +
                "\r\n<PluginLibrary />";

            using (FileStream stream = new FileStream(
                filePath,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None))
            {
                using (StreamWriter writer = new StreamWriter(
                    stream,
                    new UTF8Encoding(false)))
                {
                    writer.Write(xml);
                }
            }
        }

        /// <summary>
        /// Reloads installed and available plugin libraries.
        /// </summary>
        public void ReloadPlugins()
        {
            LoadPlugins();
            LoadAvailablePlugins();
        }

        #endregion

        #region Installed Plugin Loading

        public void LoadPlugins()
        {
            EnsurePluginsRootExists();

            XmlDocument document =
                LoadXmlDocument(_installedPluginsPath);

            ValidateLibraryDocument(document);

            List<clsPluginDefinition> loaded =
                new List<clsPluginDefinition>();

            XmlNodeList nodes = document.SelectNodes(
                "/PluginLibrary/InstalledPlugin");

            foreach (XmlNode node in nodes)
            {
                clsPluginDefinition record =
                    LoadInstalledPluginRecord(node);

                if (!record.Enabled)
                {
                    continue;
                }

                if (!File.Exists(record.ManifestPath))
                {
                    throw new FileNotFoundException(
                        "Installed plugin manifest was not found.",
                        record.ManifestPath);
                }

                clsPluginDefinition plugin =
                    LoadPluginDefinition(
                        record.ManifestPath,
                        record);

                loaded.Add(plugin);
            }

            _plugins.Clear();
            _plugins.AddRange(loaded);
        }

        public clsPluginDefinition LoadInstalledPluginRecord(
            XmlNode installedNode)
        {
            if (installedNode == null)
            {
                throw new ArgumentNullException("installedNode");
            }

            clsPluginDefinition plugin =
                new clsPluginDefinition();

            plugin.InstalledId = GetXmlNodeText(
                installedNode, "Id", "");

            plugin.InstalledName = GetXmlNodeText(
                installedNode,
                "Name",
                plugin.InstalledId);

            plugin.InstalledDirectory = GetXmlNodeText(
                installedNode,
                "Directory",
                plugin.InstalledName);

            plugin.InstalledVersion = GetXmlNodeText(
                installedNode,
                "InstalledVersion",
                "");

            plugin.ManifestFileName = GetXmlNodeText(
                installedNode,
                "Manifest",
                "plugin.xml");

            plugin.Enabled = ParseBoolean(
                GetXmlNodeText(
                    installedNode,
                    "Enabled",
                    "True"),
                true);

            if (String.IsNullOrWhiteSpace(
                plugin.InstalledDirectory))
            {
                throw new InvalidDataException(
                    "An installed plugin has no directory.");
            }

            plugin.PluginDirectory = ResolveContainedPath(
                _pluginsRoot,
                plugin.InstalledDirectory);

            plugin.ManifestPath = ResolveContainedPath(
                plugin.PluginDirectory,
                plugin.ManifestFileName);

            return plugin;
        }

        #endregion

        #region Available Plugin Loading

        public void LoadAvailablePlugins()
        {
            EnsurePluginsRootExists();

            XmlDocument document =
                LoadXmlDocument(_availablePluginsPath);

            ValidateLibraryDocument(document);

            List<clsPluginDefinition> loaded =
                new List<clsPluginDefinition>();

            XmlNodeList nodes = document.SelectNodes(
                "/PluginLibrary/AvailablePlugin");

            foreach (XmlNode node in nodes)
            {
                clsPluginDefinition plugin =
                    new clsPluginDefinition();

                plugin.Id = GetXmlNodeText(
                    node, "Id", "");

                plugin.Name = GetXmlNodeText(
                    node, "Name", plugin.Id);

                plugin.Author = GetXmlNodeText(
                    node, "Author", "");

                plugin.Version = GetXmlNodeText(
                    node, "Version", "");

                plugin.PluginType = GetXmlNodeText(
                    node, "Type", "ExternalTool");

                plugin.Description = GetXmlNodeText(
                    node, "Description", "");

                plugin.GitHubRepo = GetXmlNodeText(
                    node, "GitHubRepo", "");

                plugin.GitHubBranch = GetXmlNodeText(
                    node, "GitHubBranch", "");

                plugin.Website = GetXmlNodeText(
                    node, "Website", "");

                plugin.DownloadUrl = GetXmlNodeText(
                    node, "DownloadUrl", "");

                plugin.InstalledDirectory = GetXmlNodeText(
                    node, "Directory", "");

                plugin.Enabled = ParseBoolean(
                    GetXmlNodeText(
                        node, "Enabled", "True"),
                    true);

                loaded.Add(plugin);
            }

            _availablePlugins.Clear();
            _availablePlugins.AddRange(loaded);
        }

        #endregion

        #region Plugin Manifest Loading

        public clsPluginDefinition LoadPluginDefinition(
            string pluginXmlPath)
        {
            return LoadPluginDefinition(
                pluginXmlPath,
                null);
        }

        public clsPluginDefinition LoadPluginDefinition(
            string pluginXmlPath,
            clsPluginDefinition installedRecord)
        {
            if (String.IsNullOrWhiteSpace(pluginXmlPath))
            {
                throw new ArgumentException("pluginXmlPath");
            }

            pluginXmlPath = Path.GetFullPath(pluginXmlPath);

            XmlDocument document =
                LoadXmlDocument(pluginXmlPath);

            XmlNode node = document.SelectSingleNode("/Plugin");

            if (node == null)
            {
                throw new InvalidDataException(
                    "Invalid plugin manifest. Missing Plugin root.");
            }

            clsPluginDefinition plugin =
                new clsPluginDefinition();

            if (installedRecord != null)
            {
                plugin.InstalledId =
                    installedRecord.InstalledId;

                plugin.InstalledName =
                    installedRecord.InstalledName;

                plugin.InstalledDirectory =
                    installedRecord.InstalledDirectory;

                plugin.InstalledVersion =
                    installedRecord.InstalledVersion;

                plugin.ManifestFileName =
                    installedRecord.ManifestFileName;

                plugin.Enabled =
                    installedRecord.Enabled;
            }

            plugin.ManifestPath = pluginXmlPath;

            plugin.PluginDirectory =
                Path.GetDirectoryName(pluginXmlPath);

            plugin.Id = GetXmlNodeText(
                node,
                "Id",
                String.IsNullOrWhiteSpace(plugin.InstalledId)
                    ? Path.GetFileName(plugin.PluginDirectory)
                    : plugin.InstalledId);

            plugin.Name = GetXmlNodeText(
                node,
                "Name",
                String.IsNullOrWhiteSpace(plugin.InstalledName)
                    ? plugin.Id
                    : plugin.InstalledName);

            plugin.Author = GetXmlNodeText(
                node, "Author", "");

            plugin.Version = GetXmlNodeText(
                node, "Version", "");

            plugin.PluginType = GetXmlNodeText(
                node, "Type", "ExternalTool");

            plugin.Description = GetXmlNodeText(
                node, "Description", "");

            plugin.Enabled = plugin.Enabled &&
                ParseBoolean(
                    GetXmlNodeText(node, "Enabled", "True"),
                    true);

            plugin.CompatibleApplication = GetXmlNodeText(
                node, "Compatibility/Application", "");

            plugin.MinimumAppVersion = GetXmlNodeText(
                node, "Compatibility/MinimumAppVersion", "");

            plugin.Framework = GetXmlNodeText(
                node, "Compatibility/Framework", "");

            plugin.Platform = GetXmlNodeText(
                node, "Compatibility/Platform", "");

            plugin.GitHubRepo = GetXmlNodeText(
                node,
                "Project/GitHubRepo",
                GetXmlNodeText(node, "GitHubRepo", ""));

            plugin.GitHubBranch = GetXmlNodeText(
                node,
                "Project/GitHubBranch",
                GetXmlNodeText(node, "GitHubBranch", ""));

            plugin.Website = GetXmlNodeText(
                node,
                "Project/Website",
                GetXmlNodeText(node, "Website", ""));

            plugin.DownloadUrl = GetXmlNodeText(
                node,
                "Project/DownloadUrl",
                GetXmlNodeText(node, "DownloadUrl", ""));

            plugin.AppFolderName = GetXmlNodeText(
                node, "Layout/Folder[@name='app']", "app");

            plugin.ConfigFolderName = GetXmlNodeText(
                node, "Layout/Folder[@name='config']", "config");

            plugin.RuntimeFolderName = GetXmlNodeText(
                node, "Layout/Folder[@name='runtime']", "runtime");

            plugin.ToolsFolderName = GetXmlNodeText(
                node, "Layout/Folder[@name='tools']", "tools");

            plugin.AppDirectory = ResolveContainedPath(
                plugin.PluginDirectory,
                plugin.AppFolderName);

            plugin.ConfigDirectory = ResolveContainedPath(
                plugin.PluginDirectory,
                plugin.ConfigFolderName);

            plugin.RuntimeDirectory = ResolveContainedPath(
                plugin.PluginDirectory,
                plugin.RuntimeFolderName);

            plugin.ToolsDirectory = ResolveContainedPath(
                plugin.PluginDirectory,
                plugin.ToolsFolderName);

            plugin.CommandIniFileName = GetXmlNodeText(
                node,
                "CommandIni",
                "command.ini");

            plugin.CommandIniPath = ResolveContainedPath(
                plugin.PluginDirectory,
                plugin.CommandIniFileName);

            LoadPluginHandles(plugin, node);
            LoadPluginFiles(plugin, node);

            return plugin;
        }

        private static void LoadPluginHandles(
            clsPluginDefinition plugin,
            XmlNode pluginNode)
        {
            plugin.ResourceHandles.Clear();

            foreach (XmlNode node in
                pluginNode.SelectNodes("Handles/Resource"))
            {
                string extension = GetXmlAttribute(
                    node, "extension", "");

                string action = GetXmlAttribute(
                    node, "action", "");

                string description = GetXmlAttribute(
                    node, "description", "");

                string section = GetXmlAttribute(
                    node,
                    "command",
                    GetXmlAttribute(
                        node,
                        "commandSection",
                        "Command"));

                clsPluginHandle handle =
                    new clsPluginHandle(
                        extension,
                        action,
                        description,
                        section);

                if (handle.IsValid)
                {
                    plugin.ResourceHandles.Add(handle);
                }
            }
        }

        private static void LoadPluginFiles(
            clsPluginDefinition plugin,
            XmlNode pluginNode)
        {
            plugin.RequiredFiles.Clear();
            plugin.OptionalFiles.Clear();

            foreach (XmlNode node in
                pluginNode.SelectNodes("Files/File"))
            {
                string fileName = node.InnerText.Trim();

                if (fileName.Length == 0)
                {
                    continue;
                }

                // Validate that the declared file remains
                // within the plugin directory.

                ResolveContainedPath(
                    plugin.PluginDirectory,
                    fileName);

                bool required = ParseBoolean(
                    GetXmlAttribute(
                        node,
                        "required",
                        "True"),
                    true);

                if (required)
                {
                    plugin.RequiredFiles.Add(fileName);
                }
                else
                {
                    plugin.OptionalFiles.Add(fileName);
                }
            }
        }

        #endregion

        #region Plugin Validation

        public bool ValidatePluginFiles(
            clsPluginDefinition plugin)
        {
            return plugin != null &&
                   GetMissingRequiredFiles(plugin).Count == 0;
        }

        public List<string> GetMissingRequiredFiles(
            clsPluginDefinition plugin)
        {
            if (plugin == null)
            {
                throw new ArgumentNullException("plugin");
            }

            List<string> missing = new List<string>();

            foreach (string fileName in plugin.RequiredFiles)
            {
                string path = ResolveContainedPath(
                    plugin.PluginDirectory,
                    fileName);

                if (!File.Exists(path))
                {
                    missing.Add(fileName);
                }
            }

            return missing;
        }

        public List<string> GetMissingOptionalFiles(
            clsPluginDefinition plugin)
        {
            if (plugin == null)
            {
                throw new ArgumentNullException("plugin");
            }

            List<string> missing = new List<string>();

            foreach (string fileName in plugin.OptionalFiles)
            {
                string path = ResolveContainedPath(
                    plugin.PluginDirectory,
                    fileName);

                if (!File.Exists(path))
                {
                    missing.Add(fileName);
                }
            }

            return missing;
        }

        #endregion

        #region Plugin Discovery

        public clsPluginDefinition FindPluginById(string id)
        {
            foreach (clsPluginDefinition plugin in _plugins)
            {
                if (String.Equals(
                    plugin.Id,
                    id,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return plugin;
                }
            }

            return null;
        }

        public clsPluginDefinition FindAvailablePluginById(
            string id)
        {
            foreach (clsPluginDefinition plugin in
                _availablePlugins)
            {
                if (String.Equals(
                    plugin.Id,
                    id,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return plugin;
                }
            }

            return null;
        }

        public clsPluginDefinition FindPluginForResource(
            string extensionValue,
            string actionValue)
        {
            foreach (clsPluginDefinition plugin in _plugins)
            {
                if (plugin.Enabled &&
                    plugin.SupportsResource(
                        extensionValue,
                        actionValue))
                {
                    return plugin;
                }
            }

            return null;
        }

        public List<clsPluginDefinition> FindPluginsForResource(
            string extensionValue,
            string actionValue)
        {
            List<clsPluginDefinition> result =
                new List<clsPluginDefinition>();

            foreach (clsPluginDefinition plugin in _plugins)
            {
                if (plugin.Enabled &&
                    plugin.SupportsResource(
                        extensionValue,
                        actionValue))
                {
                    result.Add(plugin);
                }
            }

            return result;
        }

        public bool IsPluginInstalled(string id)
        {
            return FindPluginById(id) != null;
        }

        public bool SupportsResource(
            string extensionValue,
            string actionValue)
        {
            return FindPluginForResource(
                extensionValue,
                actionValue) != null;
        }

        #endregion

        #region NWScript Integration

        public string GetNWScriptPath(
            clsPluginDefinition plugin,
            int gameNumber)
        {
            if (plugin == null)
            {
                throw new ArgumentNullException("plugin");
            }

            string filename;

            switch (gameNumber)
            {
                case 1:
                    filename = "k1_nwscript.nss";
                    break;

                case 2:
                    filename = "tsl_nwscript.nss";
                    break;

                default:
                    throw new ArgumentOutOfRangeException(
                        "gameNumber");
            }

            return Path.Combine(
                plugin.ToolsDirectory,
                filename);
        }

        #endregion

        #region Plugin Command Configuration

        public clsPluginCommand LoadPluginCommand(
            clsPluginDefinition plugin)
        {
            return LoadPluginCommand(plugin, "Command");
        }

        public clsPluginCommand LoadPluginCommand(
            clsPluginDefinition plugin,
            string sectionName)
        {
            if (plugin == null)
            {
                throw new ArgumentNullException("plugin");
            }

            if (!File.Exists(plugin.CommandIniPath))
            {
                throw new FileNotFoundException(
                    "Plugin command configuration was not found.",
                    plugin.CommandIniPath);
            }

            clsPluginCommand command =
                new clsPluginCommand();

            command.SectionName =
                String.IsNullOrWhiteSpace(sectionName)
                ? "Command"
                : sectionName.Trim();

            Dictionary<string, string> values =
                ReadIniSection(
                    plugin.CommandIniPath,
                    command.SectionName);

            if (values.Count == 0)
            {
                throw new InvalidDataException(
                    "Plugin command section was not found: " +
                    command.SectionName);
            }

            command.Enabled = ParseBoolean(
                GetIniValue(values, "Enabled", "True"),
                true);

            command.DisabledReason = GetIniValue(
                values, "Reason", "");

            command.Executable = GetIniValue(
                values, "Executable", "");

            command.Arguments = GetIniValue(
                values, "Arguments", "");

            command.WorkingDirectory = GetIniValue(
                values,
                "WorkingDirectory",
                "{plugin_dir}");

            command.OutputMode = GetIniValue(
                values, "OutputMode", "File");

            command.OutputExtension = GetIniValue(
                values, "OutputExtension", ".txt");

            command.CaptureStdOut = ParseBoolean(
                GetIniValue(values, "CaptureStdOut", "True"),
                true);

            command.CaptureStdErr = ParseBoolean(
                GetIniValue(values, "CaptureStdErr", "True"),
                true);

            command.TimeoutMS = ParseInteger(
                GetIniValue(values, "TimeoutMS", "15000"),
                15000);

            string timeoutSeconds = GetIniValue(
                values,
                "TimeoutSeconds",
                "");

            if (!String.IsNullOrWhiteSpace(timeoutSeconds))
            {
                command.TimeoutMS = checked(
                    ParseInteger(timeoutSeconds, 15) * 1000);
            }

            command.WaitForExit = ParseBoolean(
                GetIniValue(values, "WaitForExit", "True"),
                true);

            command.ShowWindow = ParseBoolean(
                GetIniValue(values, "ShowWindow", "False"),
                false);

            command.OverwriteOutput = ParseBoolean(
                GetIniValue(values, "OverwriteOutput", "True"),
                true);

            command.SuccessExitCode = ParseInteger(
                GetIniValue(values, "SuccessExitCode", "0"),
                0);

            command.TreatStdErrAsFailure = ParseBoolean(
                GetIniValue(
                    values,
                    "TreatStdErrAsFailure",
                    "False"),
                false);

            return command;
        }

        public bool HasCommandSection(
            clsPluginDefinition plugin,
            string sectionName)
        {
            if (plugin == null ||
                String.IsNullOrWhiteSpace(sectionName) ||
                !File.Exists(plugin.CommandIniPath))
            {
                return false;
            }

            return ReadIniSection(
                plugin.CommandIniPath,
                sectionName).Count > 0;
        }

        private static string ResolveCommandSectionForAction(
            clsPluginDefinition plugin,
            string extensionValue,
            string actionValue)
        {
            clsPluginHandle handle = plugin.FindHandle(
                extensionValue,
                actionValue);

            if (handle == null)
            {
                throw new InvalidOperationException(
                    "The plugin does not support the requested " +
                    "resource operation.");
            }

            return String.IsNullOrWhiteSpace(
                handle.CommandSection)
                ? "Command"
                : handle.CommandSection;
        }

        #endregion

        #region Plugin Execution

        public clsPluginExecutionResult ExecutePluginCommand(
            clsPluginDefinition plugin,
            string commandSection,
            string extraArguments = "",
            bool forceNoWait = false)
        {
            return ExecutePluginInternal(
                plugin,
                "",
                "",
                0,
                "",
                "",
                "",
                "",
                extraArguments,
                String.IsNullOrWhiteSpace(commandSection)
                    ? "Command"
                    : commandSection,
                forceNoWait);
        }

        public clsPluginExecutionResult ExecutePlugin(
            clsPluginDefinition plugin,
            string inputPath,
            string outputPath,
            int gameNumber,
            string filename,
            string resref,
            string extensionValue,
            string actionValue = "",
            string extraArguments = "")
        {
            return ExecutePluginInternal(
                plugin,
                inputPath,
                outputPath,
                gameNumber,
                filename,
                resref,
                extensionValue,
                actionValue,
                extraArguments,
                "",
                false);
        }

        /// <summary>
        /// Executes a plugin on a background task without
        /// introducing a Windows Forms dependency.
        /// </summary>
        public Task<clsPluginExecutionResult> ExecutePluginAsync(
            clsPluginDefinition plugin,
            string inputPath,
            string outputPath,
            int gameNumber,
            string filename,
            string resref,
            string extensionValue,
            string actionValue = "",
            string extraArguments = "")
        {
            return Task.Factory.StartNew(
                delegate
                {
                    return ExecutePlugin(
                        plugin,
                        inputPath,
                        outputPath,
                        gameNumber,
                        filename,
                        resref,
                        extensionValue,
                        actionValue,
                        extraArguments);
                },
                System.Threading.CancellationToken.None,
                TaskCreationOptions.None,
                TaskScheduler.Default);
        }

        private clsPluginExecutionResult ExecutePluginInternal(
            clsPluginDefinition plugin,
            string inputPath,
            string outputPath,
            int gameNumber,
            string filename,
            string resref,
            string extensionValue,
            string actionValue,
            string extraArguments,
            string commandSection,
            bool forceNoWait)
        {
            clsPluginExecutionResult result =
                new clsPluginExecutionResult();

            result.InputPath = inputPath ?? "";
            result.OutputPath = outputPath ?? "";

            result.Extension =
                clsPluginHandle.NormalizeExtension(extensionValue);

            result.Action =
                clsPluginHandle.NormalizeAction(actionValue);

            Stopwatch timer = Stopwatch.StartNew();

            try
            {
                if (plugin == null)
                {
                    throw new ArgumentNullException("plugin");
                }

                result.PluginId = plugin.Id;
                result.PluginName = plugin.Name;

                if (!plugin.Enabled)
                {
                    throw new InvalidOperationException(
                        "The plugin is disabled.");
                }

                if (!String.IsNullOrWhiteSpace(inputPath))
                {
                    inputPath = Path.GetFullPath(inputPath);

                    if (!File.Exists(inputPath))
                    {
                        throw new FileNotFoundException(
                            "Plugin input file was not found.",
                            inputPath);
                    }
                }

                if (!String.IsNullOrWhiteSpace(outputPath))
                {
                    outputPath = Path.GetFullPath(outputPath);
                }

                result.InputPath = inputPath ?? "";
                result.OutputPath = outputPath ?? "";

                List<string> missing =
                    GetMissingRequiredFiles(plugin);

                if (missing.Count > 0)
                {
                    throw new InvalidOperationException(
                        "Plugin is missing required files:" +
                        Environment.NewLine +
                        String.Join(
                            Environment.NewLine,
                            missing.ToArray()));
                }

                if (String.IsNullOrWhiteSpace(commandSection))
                {
                    commandSection =
                        String.IsNullOrWhiteSpace(actionValue)
                        ? "Command"
                        : ResolveCommandSectionForAction(
                            plugin,
                            extensionValue,
                            actionValue);
                }

                clsPluginCommand command =
                    LoadPluginCommand(plugin, commandSection);

                result.CommandSection = command.SectionName;
                result.OutputMode = command.OutputMode;

                if (!command.Enabled)
                {
                    result.CommandDisabled = true;

                    result.DisabledReason =
                        String.IsNullOrWhiteSpace(
                            command.DisabledReason)
                        ? "Plugin command is disabled."
                        : command.DisabledReason;

                    result.ErrorMessage =
                        result.DisabledReason;

                    return result;
                }

                if (forceNoWait)
                {
                    command.WaitForExit = false;
                    command.CaptureStdOut = false;
                    command.CaptureStdErr = false;
                }

                command.Validate();

                result.ExecutablePath = ResolvePluginPath(
                    plugin,
                    command.Executable);

                result.WorkingDirectory = ResolvePluginPath(
                    plugin,
                    command.WorkingDirectory);

                result.Arguments = ResolveCommandArguments(
                    plugin,
                    command.Arguments,
                    inputPath,
                    outputPath,
                    gameNumber,
                    filename,
                    resref,
                    extensionValue,
                    actionValue,
                    extraArguments);

                if (!File.Exists(result.ExecutablePath))
                {
                    throw new FileNotFoundException(
                        "Plugin executable was not found.",
                        result.ExecutablePath);
                }

                if (!Directory.Exists(result.WorkingDirectory))
                {
                    throw new DirectoryNotFoundException(
                        result.WorkingDirectory);
                }

                PrepareOutputPath(
                    inputPath,
                    outputPath,
                    command);

                RunPluginProcess(command, result);

                if (result.Success &&
                    result.ProcessCompleted)
                {
                    FinalizePluginOutput(
                        command,
                        result,
                        outputPath);
                }
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.ErrorMessage = ex.Message;
                result.DiagnosticMessage = ex.ToString();
            }
            finally
            {
                timer.Stop();
                result.ExecutionDuration = timer.Elapsed;
            }

            return result;
        }

        private static void PrepareOutputPath(
            string inputPath,
            string outputPath,
            clsPluginCommand command)
        {
            if (!command.ProducesOutput ||
                String.IsNullOrWhiteSpace(outputPath))
            {
                return;
            }

            if (!String.IsNullOrWhiteSpace(inputPath) &&
                String.Equals(
                    Path.GetFullPath(inputPath),
                    Path.GetFullPath(outputPath),
                    StringComparison.OrdinalIgnoreCase))
            {
                throw new IOException(
                    "Plugin input and output paths cannot be identical.");
            }

            Directory.CreateDirectory(
                Path.GetDirectoryName(outputPath));

            if (File.Exists(outputPath))
            {
                if (!command.OverwriteOutput)
                {
                    throw new IOException(
                        "The plugin output file already exists.");
                }

                File.Delete(outputPath);
            }
        }

        private static void RunPluginProcess(
            clsPluginCommand command,
            clsPluginExecutionResult result)
        {
            ProcessStartInfo startInfo =
                new ProcessStartInfo();

            startInfo.FileName = result.ExecutablePath;
            startInfo.Arguments = result.Arguments;

            startInfo.WorkingDirectory =
                result.WorkingDirectory;

            startInfo.UseShellExecute = false;
            startInfo.CreateNoWindow = !command.ShowWindow;

            startInfo.RedirectStandardOutput =
                command.CaptureStdOut &&
                command.WaitForExit;

            startInfo.RedirectStandardError =
                command.CaptureStdErr &&
                command.WaitForExit;

            StringBuilder stdout = new StringBuilder();
            StringBuilder stderr = new StringBuilder();

            using (Process process = new Process())
            {
                process.StartInfo = startInfo;

                if (startInfo.RedirectStandardOutput)
                {
                    process.OutputDataReceived +=
                        delegate(object sender, DataReceivedEventArgs e)
                        {
                            if (e.Data != null)
                            {
                                lock (stdout)
                                {
                                    stdout.AppendLine(e.Data);
                                }
                            }
                        };
                }

                if (startInfo.RedirectStandardError)
                {
                    process.ErrorDataReceived +=
                        delegate(object sender, DataReceivedEventArgs e)
                        {
                            if (e.Data != null)
                            {
                                lock (stderr)
                                {
                                    stderr.AppendLine(e.Data);
                                }
                            }
                        };
                }

                if (!process.Start())
                {
                    throw new InvalidOperationException(
                        "The plugin process could not be started.");
                }

                result.ProcessStarted = true;

                if (!command.WaitForExit)
                {
                    result.Success = true;
                    return;
                }

                if (startInfo.RedirectStandardOutput)
                {
                    process.BeginOutputReadLine();
                }

                if (startInfo.RedirectStandardError)
                {
                    process.BeginErrorReadLine();
                }

                bool completed;

                if (command.TimeoutMS > 0)
                {
                    completed = process.WaitForExit(
                        command.TimeoutMS);
                }
                else
                {
                    process.WaitForExit();
                    completed = true;
                }

                if (!completed)
                {
                    result.TimedOut = true;
                    result.Success = false;

                    result.ErrorMessage =
                        "Plugin execution timed out.";

                    if (!process.HasExited)
                    {
                        process.Kill();
                    }

                    process.WaitForExit(5000);
                }
                else
                {
                    // Completes asynchronous output processing.
                    process.WaitForExit();

                    result.ProcessCompleted = true;
                    result.ExitCode = process.ExitCode;

                    result.Success =
                        result.ExitCode ==
                        command.SuccessExitCode;
                }

                lock (stdout)
                {
                    result.StandardOutput =
                        stdout.ToString();
                }

                lock (stderr)
                {
                    result.StandardError =
                        stderr.ToString();
                }

                if (command.TreatStdErrAsFailure &&
                    result.HasStandardError)
                {
                    result.Success = false;

                    if (!result.TimedOut)
                    {
                        result.ErrorMessage =
                            "The plugin reported an error.";
                    }
                }

                if (!result.Success &&
                    String.IsNullOrWhiteSpace(
                        result.ErrorMessage))
                {
                    result.ErrorMessage =
                        "Plugin process failed with exit code " +
                        result.ExitCode.ToString(
                            CultureInfo.InvariantCulture) +
                        ".";
                }
            }
        }

        private static void FinalizePluginOutput(
            clsPluginCommand command,
            clsPluginExecutionResult result,
            string outputPath)
        {
            if (!command.ProducesOutput ||
                String.IsNullOrWhiteSpace(outputPath))
            {
                return;
            }

            if (command.UsesStandardOutput)
            {
                File.WriteAllText(
                    outputPath,
                    result.StandardOutput,
                    new UTF8Encoding(false));
            }

            result.OutputCreated = File.Exists(outputPath);

            if (!result.OutputCreated)
            {
                result.Success = false;

                result.ErrorMessage =
                    "The plugin completed but did not create " +
                    "the expected output file.";
            }
        }

        #endregion

        #region Plugin Path and Argument Resolution

        public string ResolvePluginPath(
            clsPluginDefinition plugin,
            string value)
        {
            if (plugin == null)
            {
                throw new ArgumentNullException("plugin");
            }

            if (String.IsNullOrWhiteSpace(value))
            {
                return plugin.PluginDirectory;
            }

            Dictionary<string, string> tokens =
                CreateDirectoryTokens(plugin);

            string resolved = ExpandTokens(
                value.Trim(),
                tokens);

            if (!Path.IsPathRooted(resolved))
            {
                resolved = Path.Combine(
                    plugin.PluginDirectory,
                    resolved);
            }

            return Path.GetFullPath(resolved);
        }

        public string ResolveCommandArguments(
            clsPluginDefinition plugin,
            string arguments,
            string inputPath,
            string outputPath,
            int gameNumber,
            string filename,
            string resref,
            string extensionValue,
            string actionValue,
            string extraArguments = "")
        {
            if (plugin == null)
            {
                throw new ArgumentNullException("plugin");
            }

            arguments = arguments ?? "";
            inputPath = inputPath ?? "";
            outputPath = outputPath ?? "";
            extraArguments = (extraArguments ?? "").Trim();

            Dictionary<string, string> tokens =
                CreateDirectoryTokens(plugin);

            tokens["input"] = inputPath;
            tokens["output"] = outputPath;

            tokens["game"] = gameNumber.ToString(
                CultureInfo.InvariantCulture);

            tokens["game_number"] = tokens["game"];

            tokens["game_name"] =
                gameNumber == 2 ? "tsl" :
                gameNumber == 1 ? "k1" : "";

            tokens["nwscript"] =
                gameNumber == 1 || gameNumber == 2
                ? GetNWScriptPath(plugin, gameNumber)
                : "";

            tokens["filename"] = filename ?? "";
            tokens["resref"] = resref ?? "";

            tokens["extension"] =
                clsPluginHandle.NormalizeExtension(
                    extensionValue);

            tokens["action"] =
                clsPluginHandle.NormalizeAction(
                    actionValue);

            tokens["extra_args"] = extraArguments;

            tokens["sidecar_mdx"] =
                inputPath.Length > 0
                ? Path.ChangeExtension(inputPath, ".mdx")
                : "";

            tokens["sidecar_mdl"] =
                inputPath.Length > 0
                ? Path.ChangeExtension(inputPath, ".mdl")
                : "";

            tokens["output_mdl"] =
                outputPath.Length > 0
                ? Path.ChangeExtension(outputPath, ".mdl")
                : "";

            tokens["output_mdx"] =
                outputPath.Length > 0
                ? Path.ChangeExtension(outputPath, ".mdx")
                : "";

            tokens["texture_output"] =
                outputPath.Length > 0
                ? Path.Combine(
                    Path.GetDirectoryName(
                        Path.GetFullPath(outputPath)),
                    "textures")
                : "";

            bool hasExtraArguments =
                arguments.IndexOf(
                    "{extra_args}",
                    StringComparison.OrdinalIgnoreCase) >= 0;

            string result = ExpandTokens(
                arguments,
                tokens);

            if (!hasExtraArguments &&
                extraArguments.Length > 0)
            {
                result = extraArguments + " " + result;
            }

            return result.Trim();
        }

        private static Dictionary<string, string>
            CreateDirectoryTokens(clsPluginDefinition plugin)
        {
            Dictionary<string, string> tokens =
                new Dictionary<string, string>(
                    StringComparer.OrdinalIgnoreCase);

            tokens["plugin_dir"] = plugin.PluginDirectory;
            tokens["working_dir"] = plugin.PluginDirectory;
            tokens["app_dir"] = plugin.AppDirectory;
            tokens["config_dir"] = plugin.ConfigDirectory;
            tokens["runtime_dir"] = plugin.RuntimeDirectory;
            tokens["tools_dir"] = plugin.ToolsDirectory;

            return tokens;
        }

        private static string ExpandTokens(
            string template,
            Dictionary<string, string> tokens)
        {
            return Regex.Replace(
                template ?? "",
                @"\{([A-Za-z0-9_]+)\}",
                delegate(Match match)
                {
                    string value;

                    if (!tokens.TryGetValue(
                        match.Groups[1].Value,
                        out value))
                    {
                        throw new InvalidDataException(
                            "Unknown plugin command token: " +
                            match.Value);
                    }

                    return value ?? "";
                });
        }

        #endregion

        #region Plugin Installation

        public string InstallAvailablePlugin(
            clsPluginDefinition plugin,
            string downloadRoot)
        {
            return InstallAvailablePlugin(
                plugin,
                downloadRoot,
                null);
        }

        public string InstallAvailablePlugin(
            clsPluginDefinition plugin,
            string downloadRoot,
            string archiveExtractorPath)
        {
            if (plugin == null)
            {
                throw new ArgumentNullException("plugin");
            }

            if (!plugin.Enabled)
            {
                throw new InvalidOperationException(
                    "The available plugin is disabled.");
            }

            clsDownloadPlugin downloader =
                new clsDownloadPlugin();

            clsInstallPlugin installer =
                new clsInstallPlugin();

            installer.ArchiveExtractorPath =
                archiveExtractorPath;

            downloader.ProgressChanged +=
                ChildPluginProgressChanged;

            installer.ProgressChanged +=
                ChildPluginProgressChanged;

            try
            {
                string packagePath =
                    downloader.DownloadPlugin(
                        plugin,
                        downloadRoot);

                string installedPath =
                    installer.InstallPlugin(
                        plugin,
                        packagePath,
                        _pluginsRoot);

                LoadPlugins();

                return installedPath;
            }
            finally
            {
                downloader.ProgressChanged -=
                    ChildPluginProgressChanged;

                installer.ProgressChanged -=
                    ChildPluginProgressChanged;
            }
        }

        private void ChildPluginProgressChanged(
            object sender,
            clsPluginProgressEventArgs e)
        {
            EventHandler<clsPluginProgressEventArgs> handler =
                ProgressChanged;

            if (handler != null)
            {
                handler(this, e);
            }
        }

        #endregion

        #region XML and INI Utilities

        internal static XmlDocument LoadXmlDocument(
            string filePath)
        {
            XmlReaderSettings settings =
                new XmlReaderSettings();

            settings.DtdProcessing = DtdProcessing.Prohibit;
            settings.XmlResolver = null;

            settings.MaxCharactersInDocument =
                16L * 1024L * 1024L;

            XmlDocument document = new XmlDocument();
            document.XmlResolver = null;

            using (XmlReader reader = XmlReader.Create(
                filePath,
                settings))
            {
                document.Load(reader);
            }

            return document;
        }

        private static void ValidateLibraryDocument(
            XmlDocument document)
        {
            if (document.DocumentElement == null ||
                document.DocumentElement.Name != "PluginLibrary")
            {
                throw new InvalidDataException(
                    "Invalid plugin library document.");
            }
        }

        private static Dictionary<string, string> ReadIniSection(
            string iniPath,
            string sectionName)
        {
            Dictionary<string, string> values =
                new Dictionary<string, string>(
                    StringComparer.OrdinalIgnoreCase);

            bool inSection = false;

            foreach (string rawLine in File.ReadAllLines(iniPath))
            {
                string line = rawLine.Trim();

                if (line.Length == 0 ||
                    line.StartsWith(";") ||
                    line.StartsWith("#"))
                {
                    continue;
                }

                if (line.StartsWith("[") &&
                    line.EndsWith("]"))
                {
                    string currentSection = line.Substring(
                        1,
                        line.Length - 2).Trim();

                    inSection = String.Equals(
                        currentSection,
                        sectionName,
                        StringComparison.OrdinalIgnoreCase);

                    continue;
                }

                if (!inSection)
                {
                    continue;
                }

                int equalsIndex = line.IndexOf('=');

                if (equalsIndex <= 0)
                {
                    continue;
                }

                string key = line.Substring(
                    0,
                    equalsIndex).Trim();

                string value = line.Substring(
                    equalsIndex + 1).Trim();

                values[key] = value;
            }

            return values;
        }

        private static string GetIniValue(
            Dictionary<string, string> values,
            string key,
            string defaultValue)
        {
            string value;

            return values.TryGetValue(key, out value)
                ? value
                : defaultValue;
        }

        private static string GetXmlNodeText(
            XmlNode parent,
            string xpath,
            string defaultValue)
        {
            if (parent == null)
            {
                return defaultValue;
            }

            XmlNode node = parent.SelectSingleNode(xpath);

            return node == null
                ? defaultValue
                : node.InnerText.Trim();
        }

        private static string GetXmlAttribute(
            XmlNode node,
            string attributeName,
            string defaultValue)
        {
            if (node == null ||
                node.Attributes == null ||
                node.Attributes[attributeName] == null)
            {
                return defaultValue;
            }

            return node.Attributes[attributeName].Value.Trim();
        }

        private static bool ParseBoolean(
            string value,
            bool defaultValue)
        {
            if (value == null)
            {
                return defaultValue;
            }

            switch (value.Trim().ToLowerInvariant())
            {
                case "true":
                case "1":
                case "yes":
                case "enabled":
                    return true;

                case "false":
                case "0":
                case "no":
                case "disabled":
                    return false;

                default:
                    return defaultValue;
            }
        }

        private static int ParseInteger(
            string value,
            int defaultValue)
        {
            int result;

            return Int32.TryParse(
                value,
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out result)
                ? result
                : defaultValue;
        }

        internal static string ResolveContainedPath(
            string rootDirectory,
            string relativePath)
        {
            if (String.IsNullOrWhiteSpace(relativePath))
            {
                throw new ArgumentException("relativePath");
            }

            if (Path.IsPathRooted(relativePath))
            {
                throw new InvalidDataException(
                    "A relative plugin path was expected.");
            }

            string root = Path.GetFullPath(rootDirectory)
                .TrimEnd(
                    Path.DirectorySeparatorChar,
                    Path.AltDirectorySeparatorChar);

            string target = Path.GetFullPath(
                Path.Combine(root, relativePath));

            string prefix =
                root + Path.DirectorySeparatorChar;

            if (!String.Equals(
                    target,
                    root,
                    StringComparison.OrdinalIgnoreCase) &&
                !target.StartsWith(
                    prefix,
                    StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidDataException(
                    "Plugin path escapes its root directory: " +
                    relativePath);
            }

            return target;
        }

        #endregion
    }
}