// Odyssey SDK: clsPluginDefinition.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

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

        /// <summary>Stores the installed id.</summary>
        public string InstalledId = "";
        /// <summary>Stores the installed name.</summary>
        public string InstalledName = "";
        /// <summary>Stores the installed directory.</summary>
        public string InstalledDirectory = "";
        /// <summary>Stores the installed version.</summary>
        public string InstalledVersion = "";
        /// <summary>Stores the manifest file name.</summary>
        public string ManifestFileName = "plugin.xml";
        /// <summary>Stores the manifest path.</summary>
        public string ManifestPath = "";

        #endregion

        #region Manifest Information

        /// <summary>Stores the id.</summary>
        public string Id = "";
        /// <summary>Stores the name.</summary>
        public string Name = "";
        /// <summary>Stores the author.</summary>
        public string Author = "";
        /// <summary>Stores the version.</summary>
        public string Version = "";
        /// <summary>Stores the plugin type.</summary>
        public string PluginType = "ExternalTool";
        /// <summary>Stores the description.</summary>
        public string Description = "";

        /// <summary>Stores the enabled.</summary>
        public bool Enabled = true;

        /// <summary>Stores the plugin directory.</summary>
        public string PluginDirectory = "";
        /// <summary>Stores the command ini file name.</summary>
        public string CommandIniFileName = "command.ini";
        /// <summary>Stores the command ini path.</summary>
        public string CommandIniPath = "";

        #endregion

        #region Plugin Layout

        /// <summary>Stores the app folder name.</summary>
        public string AppFolderName = "app";
        /// <summary>Stores the config folder name.</summary>
        public string ConfigFolderName = "config";
        /// <summary>Stores the runtime folder name.</summary>
        public string RuntimeFolderName = "runtime";
        /// <summary>Stores the tools folder name.</summary>
        public string ToolsFolderName = "tools";

        /// <summary>Stores the app directory.</summary>
        public string AppDirectory = "";
        /// <summary>Stores the config directory.</summary>
        public string ConfigDirectory = "";
        /// <summary>Stores the runtime directory.</summary>
        public string RuntimeDirectory = "";
        /// <summary>Stores the tools directory.</summary>
        public string ToolsDirectory = "";

        #endregion

        #region Compatibility Information

        /// <summary>Stores the compatible application.</summary>
        public string CompatibleApplication = "";
        /// <summary>Stores the minimum app version.</summary>
        public string MinimumAppVersion = "";
        /// <summary>Stores the framework.</summary>
        public string Framework = "";
        /// <summary>Stores the platform.</summary>
        public string Platform = "";

        #endregion

        #region Project Information

        /// <summary>Stores the git hub repo.</summary>
        public string GitHubRepo = "";
        /// <summary>Stores the git hub branch.</summary>
        public string GitHubBranch = "";
        /// <summary>Stores the website.</summary>
        public string Website = "";
        /// <summary>Stores the download url.</summary>
        public string DownloadUrl = "";

        #endregion

        #region Capabilities and Requirements

        /// <summary>Stores the resource handles.</summary>
        public List<clsPluginHandle> ResourceHandles;
        /// <summary>Stores the required files.</summary>
        public List<string> RequiredFiles;
        /// <summary>Stores the optional files.</summary>
        public List<string> OptionalFiles;

        #endregion

        /// <summary>Initializes a new instance of <c>clsPluginDefinition</c>.</summary>
        public clsPluginDefinition()
        {
            ResourceHandles = new List<clsPluginHandle>();
            RequiredFiles = new List<string>();
            OptionalFiles = new List<string>();
        }

        /// <summary>Gets whether the installed condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsInstalled
        {
            get
            {
                return !String.IsNullOrWhiteSpace(InstalledId) &&
                       !String.IsNullOrWhiteSpace(PluginDirectory);
            }
        }

        /// <summary>Gets whether this object has download url.</summary>
        public bool HasDownloadUrl
        {
            get
            {
                return !String.IsNullOrWhiteSpace(DownloadUrl);
            }
        }

        /// <summary>Gets whether this object has resource handles.</summary>
        public bool HasResourceHandles
        {
            get
            {
                return ResourceHandles.Count > 0;
            }
        }

        /// <summary>Gets the resource handle count.</summary>
        public int ResourceHandleCount
        {
            get { return ResourceHandles.Count; }
        }

        /// <summary>Gets the required file count.</summary>
        public int RequiredFileCount
        {
            get { return RequiredFiles.Count; }
        }

        /// <summary>Gets the optional file count.</summary>
        public int OptionalFileCount
        {
            get { return OptionalFiles.Count; }
        }

        /// <summary>
        /// Finds the handle associated with a resource operation.
        /// </summary>
        /// <param name="extensionValue">The resource extension.</param>
        /// <param name="actionValue">The resource operation name.</param>
        /// <returns>The resulting <c>clsPluginHandle</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Evaluates the SupportsResource predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="extensionValue">The resource extension.</param>
        /// <param name="actionValue">The resource operation name.</param>
        /// <returns>The value of <c>FindHandle(extensionValue, actionValue) != null</c>.</returns>
        public bool SupportsResource(
            string extensionValue,
            string actionValue)
        {
            return FindHandle(extensionValue, actionValue) != null;
        }

        /// <summary>Adds resource handle.</summary>
        /// <param name="extensionValue">The resource extension.</param>
        /// <param name="actionValue">The resource operation name.</param>
        /// <param name="description">The description value. The default is &quot;&quot;.</param>
        /// <param name="commandSection">The command section value. The default is &quot;Command&quot;.</param>
        /// <exception cref="ArgumentException">An explicit check fails: The resource extension and action are required..</exception>
        /// <exception cref="InvalidOperationException">An explicit check fails: The resource handle already exists..</exception>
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

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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