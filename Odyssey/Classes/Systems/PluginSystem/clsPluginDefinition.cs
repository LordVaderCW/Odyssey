using System;
using System.Collections.Generic;

namespace Odyssey.Classes.Systems.PluginSystem
{
    /// <summary>
    /// Contains the registry, manifest, compatibility and resource
    /// handling information associated with an Odyssey plugin.
    /// </summary>
    [Serializable]
    public class clsPluginDefinition
    {
        #region Installed Plugin Information

        public string InstalledId = "";
        public string InstalledName = "";
        public string InstalledDirectory = "";
        public string InstalledVersion = "";
        public string ManifestFileName = "plugin.xml";
        public string ManifestPath = "";

        #endregion

        #region Manifest Information

        public string Id = "";
        public string Name = "";
        public string Author = "";
        public string Version = "";
        public string PluginType = "ExternalTool";
        public string Description = "";

        public bool Enabled = true;

        public string PluginDirectory = "";
        public string CommandIniFileName = "command.ini";
        public string CommandIniPath = "";

        #endregion

        #region Plugin Layout

        public string AppFolderName = "app";
        public string ConfigFolderName = "config";
        public string RuntimeFolderName = "runtime";
        public string ToolsFolderName = "tools";

        public string AppDirectory = "";
        public string ConfigDirectory = "";
        public string RuntimeDirectory = "";
        public string ToolsDirectory = "";

        #endregion

        #region Compatibility Information

        public string CompatibleApplication = "";
        public string MinimumAppVersion = "";
        public string Framework = "";
        public string Platform = "";

        #endregion

        #region Project Information

        public string GitHubRepo = "";
        public string GitHubBranch = "";
        public string Website = "";
        public string DownloadUrl = "";

        #endregion

        #region Capabilities and Requirements

        public List<clsPluginHandle> ResourceHandles;
        public List<string> RequiredFiles;
        public List<string> OptionalFiles;

        #endregion

        public clsPluginDefinition()
        {
            ResourceHandles = new List<clsPluginHandle>();
            RequiredFiles = new List<string>();
            OptionalFiles = new List<string>();
        }

        public bool IsInstalled
        {
            get
            {
                return !String.IsNullOrWhiteSpace(InstalledId) &&
                       !String.IsNullOrWhiteSpace(PluginDirectory);
            }
        }

        public bool HasDownloadUrl
        {
            get
            {
                return !String.IsNullOrWhiteSpace(DownloadUrl);
            }
        }

        public bool HasResourceHandles
        {
            get
            {
                return ResourceHandles.Count > 0;
            }
        }

        public int ResourceHandleCount
        {
            get { return ResourceHandles.Count; }
        }

        public int RequiredFileCount
        {
            get { return RequiredFiles.Count; }
        }

        public int OptionalFileCount
        {
            get { return OptionalFiles.Count; }
        }

        /// <summary>
        /// Finds the handle associated with a resource operation.
        /// </summary>
        public clsPluginHandle FindHandle(
            string extensionValue,
            string actionValue)
        {
            foreach (clsPluginHandle handle in ResourceHandles)
            {
                if (handle != null &&
                    handle.Matches(extensionValue, actionValue))
                {
                    return handle;
                }
            }

            return null;
        }

        public bool SupportsResource(
            string extensionValue,
            string actionValue)
        {
            return FindHandle(extensionValue, actionValue) != null;
        }

        public void AddResourceHandle(
            string extensionValue,
            string actionValue,
            string description = "",
            string commandSection = "Command")
        {
            clsPluginHandle handle = new clsPluginHandle(
                extensionValue,
                actionValue,
                description,
                commandSection);

            if (!handle.IsValid)
            {
                throw new ArgumentException(
                    "The resource extension and action are required.");
            }

            if (SupportsResource(extensionValue, actionValue))
            {
                throw new InvalidOperationException(
                    "The resource handle already exists.");
            }

            ResourceHandles.Add(handle);
        }

        public override string ToString()
        {
            if (!String.IsNullOrWhiteSpace(Name))
            {
                return Name;
            }

            if (!String.IsNullOrWhiteSpace(InstalledName))
            {
                return InstalledName;
            }

            return Id ?? String.Empty;
        }
    }
}