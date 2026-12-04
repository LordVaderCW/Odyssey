// Odyssey SDK: ModItemTvNode.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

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

        /// <summary>Stores the nodes.</summary>
        private readonly List<ModItemTvNode> _nodes;

        /// <summary>Stores the read only nodes.</summary>
        private readonly ReadOnlyCollection<ModItemTvNode>
            _readOnlyNodes;

        #endregion

        #region Legacy Fields

        /// <summary>Stores the array index.</summary>
        public int ArrayIndex;

        /// <summary>Stores the item type.</summary>
        public int ItemType;

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>ModItemTvNode</c>.</summary>
        public ModItemTvNode()
            : this(string.Empty)
        {
        }

        /// <summary>Initializes a new instance of <c>ModItemTvNode</c>.</summary>
        /// <param name="text">The text value.</param>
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

        /// <summary>Initializes a new instance of <c>ModItemTvNode</c>.</summary>
        /// <param name="text">The text value.</param>
        /// <param name="arrayIndex">The array index value.</param>
        /// <param name="itemType">The item type value.</param>
        public ModItemTvNode(
            string text,
            int arrayIndex,
            int itemType)
            : this(text)
        {
            this.ArrayIndex = arrayIndex;
            this.ItemType = itemType;
        }

        /// <summary>Initializes a new instance of <c>ModItemTvNode</c>.</summary>
        /// <param name="item">The item value.</param>
        /// <param name="arrayIndex">The array index value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: item.</exception>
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

        /// <summary>Gets or sets the text.</summary>
        public string Text { get; set; }

        /// <summary>Gets or sets the tag.</summary>
        public object Tag { get; set; }

        /// <summary>Gets or sets the item.</summary>
        public ModItem Item { get; set; }

        /// <summary>Gets the parent.</summary>
        public ModItemTvNode Parent
        {
            get;
            private set;
        }

        /// <summary>Gets the nodes.</summary>
        public ReadOnlyCollection<ModItemTvNode> Nodes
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

        /// <summary>Gets the level.</summary>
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
        /// <param name="node">The node value.</param>
        /// <returns>The resulting <c>ModItemTvNode</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Adds node.</summary>
        /// <param name="text">The text value.</param>
        /// <returns>The value of <c>this.AddNode( new ModItemTvNode(text))</c>.</returns>
        public ModItemTvNode AddNode(string text)
        {
            return this.AddNode(
                new ModItemTvNode(text));
        }

        /// <summary>Adds node.</summary>
        /// <param name="item">The item value.</param>
        /// <param name="arrayIndex">The array index value.</param>
        /// <returns>The value of <c>this.AddNode( new ModItemTvNode( item, arrayIndex))</c>.</returns>
        public ModItemTvNode AddNode(
            ModItem item,
            int arrayIndex)
        {
            return this.AddNode(
                new ModItemTvNode(
                    item,
                    arrayIndex));
        }

        /// <summary>Removes node.</summary>
        /// <param name="node">The node value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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
        /// <param name="arrayIndex">The array index value.</param>
        /// <param name="itemType">The item type value.</param>
        /// <param name="recursive">The recursive value.</param>
        /// <returns>The resulting <c>ModItemTvNode</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Finds by text.</summary>
        /// <param name="text">The text value.</param>
        /// <param name="recursive">The recursive value.</param>
        /// <returns>The resulting <c>ModItemTvNode</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The value of <c>this.Text ?? string.Empty</c>.</returns>
        public override string ToString()
        {
            return this.Text ?? string.Empty;
        }

        #endregion
    }
}