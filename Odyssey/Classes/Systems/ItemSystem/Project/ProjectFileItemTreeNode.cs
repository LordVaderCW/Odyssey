// Odyssey SDK: ProjectFileItemTreeNode.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.IO;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Odyssey.Classes.Systems.ItemSystem.Project
{
    /// <summary>
    /// Represents a project file or hierarchical
    /// project resource group.
    /// </summary>
    public class ProjectFileItemTreeNode
    {
        #region Fields

        /// <summary>Stores the file path.</summary>
        private string m_FilePath;

        /// <summary>Stores the nodes.</summary>
        private readonly List<ProjectFileItemTreeNode>
            _nodes;

        /// <summary>Stores the read only nodes.</summary>
        private readonly ReadOnlyCollection
            <ProjectFileItemTreeNode> _readOnlyNodes;

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>ProjectFileItemTreeNode</c>.</summary>
        public ProjectFileItemTreeNode()
            : this(string.Empty)
        {
        }

        /// <summary>Initializes a new instance of <c>ProjectFileItemTreeNode</c>.</summary>
        /// <param name="NodeName">The node name value.</param>
        public ProjectFileItemTreeNode(string NodeName)
        {
            this.Text =
                NodeName ?? string.Empty;

            this.m_FilePath = string.Empty;

            this._nodes =
                new List<ProjectFileItemTreeNode>();

            this._readOnlyNodes =
                this._nodes.AsReadOnly();
        }

        /// <summary>Initializes a new instance of <c>ProjectFileItemTreeNode</c>.</summary>
        /// <param name="NodeName">The node name value.</param>
        /// <param name="NodeArray">The node array value.</param>
        public ProjectFileItemTreeNode(
            string NodeName,
            ProjectFileItemTreeNode[] NodeArray)
            : this(NodeName)
        {
            if (NodeArray == null)
            {
                return;
            }

            foreach (ProjectFileItemTreeNode node
                in NodeArray)
            {
                this.AddNode(node);
            }
        }

        /// <summary>Initializes a new instance of <c>ProjectFileItemTreeNode</c>.</summary>
        /// <param name="nodeName">The node name value.</param>
        /// <param name="filePath">The file-system path used by this operation.</param>
        public ProjectFileItemTreeNode(
            string nodeName,
            string filePath)
            : this(nodeName)
        {
            this.FilePath = filePath;
        }

        #endregion

        #region Node Properties

        /// <summary>Gets or sets the text.</summary>
        public string Text { get; set; }

        /// <summary>Gets or sets the tag.</summary>
        public object Tag { get; set; }

        /// <summary>Gets the parent.</summary>
        public ProjectFileItemTreeNode Parent
        {
            get;
            private set;
        }

        /// <summary>Gets the nodes.</summary>
        public ReadOnlyCollection<ProjectFileItemTreeNode>
            Nodes
        {
            get { return this._readOnlyNodes; }
        }

        /// <summary>Gets the node count.</summary>
        public int NodeCount
        {
            get { return this._nodes.Count; }
        }

        /// <summary>Gets whether this object has children.</summary>
        public bool HasChildren
        {
            get { return this.NodeCount > 0; }
        }

        /// <summary>Gets whether the root condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsRoot
        {
            get { return this.Parent == null; }
        }

        #endregion

        #region File Properties

        /// <summary>Gets or sets the file path.</summary>
        public string FilePath
        {
            get { return this.m_FilePath; }

            set
            {
                this.m_FilePath =
                    value ?? string.Empty;
            }
        }

        /// <summary>Gets or sets the filename.</summary>
        public string Filename
        {
            get
            {
                return Path.GetFileName(
                    this.m_FilePath);
            }

            set
            {
                ValidateFilename(value);

                string directory =
                    Path.GetDirectoryName(
                        this.m_FilePath);

                if (string.IsNullOrEmpty(directory))
                {
                    this.m_FilePath = value;
                }
                else
                {
                    this.m_FilePath = Path.Combine(
                        directory,
                        value);
                }
            }
        }

        /// <summary>Gets the file extension.</summary>
        public string FileExtension
        {
            get
            {
                return Path.GetExtension(
                    this.m_FilePath);
            }
        }

        /// <summary>Gets the filename without extension.</summary>
        public string FilenameWithoutExtension
        {
            get
            {
                return Path.GetFileNameWithoutExtension(
                    this.m_FilePath);
            }
        }

        /// <summary>Gets the directory path.</summary>
        public string DirectoryPath
        {
            get
            {
                return Path.GetDirectoryName(
                    this.m_FilePath);
            }
        }

        /// <summary>Gets whether this object has file path.</summary>
        public bool HasFilePath
        {
            get
            {
                return !string.IsNullOrWhiteSpace(
                    this.m_FilePath);
            }
        }

        /// <summary>Gets the file exists.</summary>
        public bool FileExists
        {
            get
            {
                return File.Exists(
                    this.m_FilePath);
            }
        }

        /// <summary>Gets the directory exists.</summary>
        public bool DirectoryExists
        {
            get
            {
                return Directory.Exists(
                    this.m_FilePath);
            }
        }

        /// <summary>Gets the file size.</summary>
        public long FileSize
        {
            get
            {
                if (!this.FileExists)
                {
                    return 0L;
                }

                FileInfo info =
                    new FileInfo(this.m_FilePath);

                return info.Length;
            }
        }

        #endregion

        #region Node Management

        /// <summary>Adds node.</summary>
        /// <param name="node">The node value.</param>
        /// <returns>The resulting <c>ProjectFileItemTreeNode</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: node.</exception>
        /// <exception cref="InvalidOperationException">An explicit check fails: Circular node relationships are not permitted..</exception>
        public ProjectFileItemTreeNode AddNode(
            ProjectFileItemTreeNode node)
        {
            if (node == null)
            {
                throw new ArgumentNullException("node");
            }

            ProjectFileItemTreeNode current = this;

            while (current != null)
            {
                if (ReferenceEquals(current, node))
                {
                    throw new InvalidOperationException(
                        "Circular node relationships are not permitted.");
                }

                current = current.Parent;
            }

            if (ReferenceEquals(node.Parent, this))
            {
                return node;
            }

            if (node.Parent != null)
            {
                node.Parent.RemoveNode(node);
            }

            this._nodes.Add(node);

            node.Parent = this;

            return node;
        }

        /// <summary>Adds node.</summary>
        /// <param name="nodeName">The node name value.</param>
        /// <returns>The value of <c>this.AddNode( new ProjectFileItemTreeNode( nodeName))</c>.</returns>
        public ProjectFileItemTreeNode AddNode(
            string nodeName)
        {
            return this.AddNode(
                new ProjectFileItemTreeNode(
                    nodeName));
        }

        /// <summary>Adds file.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <returns>The value of <c>this.AddNode(node)</c>.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: A file path is required..</exception>
        public ProjectFileItemTreeNode AddFile(
            string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException(
                    "A file path is required.",
                    "filePath");
            }

            ProjectFileItemTreeNode node =
                new ProjectFileItemTreeNode(
                    Path.GetFileName(filePath),
                    filePath);

            return this.AddNode(node);
        }

        /// <summary>Removes node.</summary>
        /// <param name="node">The node value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool RemoveNode(
            ProjectFileItemTreeNode node)
        {
            if (node == null)
            {
                return false;
            }

            if (!this._nodes.Remove(node))
            {
                return false;
            }

            node.Parent = null;

            return true;
        }

        /// <summary>Removes the current object.</summary>
        public void Remove()
        {
            if (this.Parent != null)
            {
                this.Parent.RemoveNode(this);
            }
        }

        /// <summary>Clears the current object.</summary>
        public void Clear()
        {
            foreach (ProjectFileItemTreeNode node
                in this._nodes)
            {
                node.Parent = null;
            }

            this._nodes.Clear();
        }

        #endregion

        #region Resource Searching

        /// <summary>Finds by filename.</summary>
        /// <param name="filename">The file-system path used by this operation.</param>
        /// <param name="recursive">The recursive value.</param>
        /// <returns>The resulting <c>ProjectFileItemTreeNode</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public ProjectFileItemTreeNode FindByFilename(
            string filename,
            bool recursive)
        {
            foreach (ProjectFileItemTreeNode node
                in this._nodes)
            {
                if (node.HasFilePath &&
                    string.Equals(
                        node.Filename,
                        filename,
                        StringComparison.OrdinalIgnoreCase))
                {
                    return node;
                }

                if (recursive)
                {
                    ProjectFileItemTreeNode result =
                        node.FindByFilename(
                            filename,
                            true);

                    if (result != null)
                    {
                        return result;
                    }
                }
            }

            return null;
        }

        /// <summary>Gets files by extension.</summary>
        /// <param name="extension">The extension value.</param>
        /// <param name="recursive">The recursive value.</param>
        /// <returns>The value of <c>results</c>.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: A file extension is required..</exception>
        public List<ProjectFileItemTreeNode>
            GetFilesByExtension(
                string extension,
                bool recursive)
        {
            if (string.IsNullOrWhiteSpace(extension))
            {
                throw new ArgumentException(
                    "A file extension is required.",
                    "extension");
            }

            extension =
                "." + extension.Trim().TrimStart('.');

            List<ProjectFileItemTreeNode> results =
                new List<ProjectFileItemTreeNode>();

            this.CollectFilesByExtension(
                extension,
                recursive,
                results);

            return results;
        }

        /// <summary>Performs the collect files by extension operation.</summary>
        /// <param name="extension">The extension value.</param>
        /// <param name="recursive">The recursive value.</param>
        /// <param name="results">The results value.</param>
        private void CollectFilesByExtension(
            string extension,
            bool recursive,
            List<ProjectFileItemTreeNode> results)
        {
            foreach (ProjectFileItemTreeNode node
                in this._nodes)
            {
                if (node.HasFilePath &&
                    string.Equals(
                        node.FileExtension,
                        extension,
                        StringComparison.OrdinalIgnoreCase))
                {
                    results.Add(node);
                }

                if (recursive)
                {
                    node.CollectFilesByExtension(
                        extension,
                        true,
                        results);
                }
            }
        }

        #endregion

        #region Validation

        /// <summary>Validates filename.</summary>
        /// <param name="filename">The file-system path used by this operation.</param>
        /// <exception cref="ArgumentException">An explicit check fails: A filename is required.; The filename is invalid..</exception>
        private static void ValidateFilename(
            string filename)
        {
            if (string.IsNullOrWhiteSpace(filename))
            {
                throw new ArgumentException(
                    "A filename is required.",
                    "filename");
            }

            if (filename.IndexOfAny(
                Path.GetInvalidFileNameChars()) >= 0 ||

                filename.IndexOf('/') >= 0 ||

                filename.IndexOf('\\') >= 0 ||

                filename == "." ||

                filename == "..")
            {
                throw new ArgumentException(
                    "The filename is invalid.",
                    "filename");
            }
        }

        #endregion

        #region Overrides

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The value of <c>this.Text ?? string.Empty</c>.</returns>
        public override string ToString()
        {
            return this.Text ?? string.Empty;
        }

        #endregion
    }
}