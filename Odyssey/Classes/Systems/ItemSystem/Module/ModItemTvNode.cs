using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Odyssey.Classes.Systems.ItemSystem.Module
{
    /// <summary>
    /// Represents a hierarchical module item node
    /// independently of any user interface framework.
    /// </summary>
    public class ModItemTvNode
    {
        #region Fields

        private readonly List<ModItemTvNode> _nodes;

        private readonly ReadOnlyCollection<ModItemTvNode>
            _readOnlyNodes;

        #endregion

        #region Legacy Fields

        public int ArrayIndex;

        public int ItemType;

        #endregion

        #region Constructors

        public ModItemTvNode()
            : this(string.Empty)
        {
        }

        public ModItemTvNode(string text)
        {
            this.Text = text ?? string.Empty;

            this.ArrayIndex = 0;
            this.ItemType = 0;

            this._nodes =
                new List<ModItemTvNode>();

            this._readOnlyNodes =
                this._nodes.AsReadOnly();
        }

        public ModItemTvNode(
            string text,
            int arrayIndex,
            int itemType)
            : this(text)
        {
            this.ArrayIndex = arrayIndex;
            this.ItemType = itemType;
        }

        public ModItemTvNode(
            ModItem item,
            int arrayIndex)
            : this()
        {
            if (item == null)
            {
                throw new ArgumentNullException("item");
            }

            this.Item = item;

            this.Text = item.ResRef;

            this.ArrayIndex = arrayIndex;

            this.ItemType = item.ItemType;
        }

        #endregion

        #region Properties

        public string Text { get; set; }

        public object Tag { get; set; }

        public ModItem Item { get; set; }

        public ModItemTvNode Parent
        {
            get;
            private set;
        }

        public ReadOnlyCollection<ModItemTvNode> Nodes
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

        public int Level
        {
            get
            {
                int level = 0;

                ModItemTvNode current = this.Parent;

                while (current != null)
                {
                    level++;

                    current = current.Parent;
                }

                return level;
            }
        }

        #endregion

        #region Node Management

        /// <summary>
        /// Adds a child node while maintaining
        /// the parent-child relationship.
        /// </summary>
        public ModItemTvNode AddNode(
            ModItemTvNode node)
        {
            if (node == null)
            {
                throw new ArgumentNullException("node");
            }

            ModItemTvNode current = this;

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

        public ModItemTvNode AddNode(string text)
        {
            return this.AddNode(
                new ModItemTvNode(text));
        }

        public ModItemTvNode AddNode(
            ModItem item,
            int arrayIndex)
        {
            return this.AddNode(
                new ModItemTvNode(
                    item,
                    arrayIndex));
        }

        public bool RemoveNode(ModItemTvNode node)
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
            foreach (ModItemTvNode node in this._nodes)
            {
                node.Parent = null;
            }

            this._nodes.Clear();
        }

        #endregion

        #region Node Searching

        /// <summary>
        /// Searches for a node by its resource array index.
        /// </summary>
        public ModItemTvNode FindByArrayIndex(
            int arrayIndex,
            int itemType,
            bool recursive)
        {
            foreach (ModItemTvNode node in this._nodes)
            {
                if (node.ArrayIndex == arrayIndex &&
                    node.ItemType == itemType)
                {
                    return node;
                }

                if (recursive)
                {
                    ModItemTvNode result =
                        node.FindByArrayIndex(
                            arrayIndex,
                            itemType,
                            true);

                    if (result != null)
                    {
                        return result;
                    }
                }
            }

            return null;
        }

        public ModItemTvNode FindByText(
            string text,
            bool recursive)
        {
            foreach (ModItemTvNode node in this._nodes)
            {
                if (string.Equals(
                    node.Text,
                    text,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return node;
                }

                if (recursive)
                {
                    ModItemTvNode result =
                        node.FindByText(text, true);

                    if (result != null)
                    {
                        return result;
                    }
                }
            }

            return null;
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