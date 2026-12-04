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

        private string m_FilePath;

        private readonly List<ProjectFileItemTreeNode>
            _nodes;

        private readonly ReadOnlyCollection
            <ProjectFileItemTreeNode> _readOnlyNodes;

        #endregion

        #region Constructors

        public ProjectFileItemTreeNode()
            : this(string.Empty)
        {
        }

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

        public ProjectFileItemTreeNode(
            string nodeName,
            string filePath)
            : this(nodeName)
        {
            this.FilePath = filePath;
        }

        #endregion

        #region Node Properties

        public string Text { get; set; }

        public object Tag { get; set; }

        public ProjectFileItemTreeNode Parent
        {
            get;
            private set;
        }

        public ReadOnlyCollection<ProjectFileItemTreeNode>
            Nodes
        {
            get { return this._readOnlyNodes; }
        }

        public int NodeCount
        {
            get { return this._nodes.Count; }
        }

        public bool HasChildren
        {
            get { return this.NodeCount > 0; }
        }

        public bool IsRoot
        {
            get { return this.Parent == null; }
        }

        #endregion

        #region File Properties

        public string FilePath
        {
            get { return this.m_FilePath; }

            set
            {
                this.m_FilePath =
                    value ?? string.Empty;
            }
        }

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

        public string FileExtension
        {
            get
            {
                return Path.GetExtension(
                    this.m_FilePath);
            }
        }

        public string FilenameWithoutExtension
        {
            get
            {
                return Path.GetFileNameWithoutExtension(
                    this.m_FilePath);
            }
        }

        public string DirectoryPath
        {
            get
            {
                return Path.GetDirectoryName(
                    this.m_FilePath);
            }
        }

        public bool HasFilePath
        {
            get
            {
                return !string.IsNullOrWhiteSpace(
                    this.m_FilePath);
            }
        }

        public bool FileExists
        {
            get
            {
                return File.Exists(
                    this.m_FilePath);
            }
        }

        public bool DirectoryExists
        {
            get
            {
                return Directory.Exists(
                    this.m_FilePath);
            }
        }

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

        public ProjectFileItemTreeNode AddNode(
            string nodeName)
        {
            return this.AddNode(
                new ProjectFileItemTreeNode(
                    nodeName));
        }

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

        public void Remove()
        {
            if (this.Parent != null)
            {
                this.Parent.RemoveNode(this);
            }
        }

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

        public override string ToString()
        {
            return this.Text ?? string.Empty;
        }

        #endregion
    }
}