// Odyssey SDK: ModelResourceGroup.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Odyssey.Classes.Systems.MetaDataSystem
{
    /// <summary>
    /// Represents a hierarchical model resource group
    /// independent of any graphical user interface.
    /// </summary>
    public sealed class ModelResourceGroup
    {
        #region Fields

        /// <summary>Stores the groups.</summary>
        private readonly List<ModelResourceGroup> _groups;

        /// <summary>Stores the resources.</summary>
        private readonly List<ModelResourceEntry> _resources;

        #endregion

        #region Properties

        /// <summary>Gets the name.</summary>
        public string Name { get; private set; }

        /// <summary>Gets the identity.</summary>
        public string Identity { get; private set; }

        /// <summary>Gets the description.</summary>
        public string Description { get; private set; }

        /// <summary>Gets the kotor ver index.</summary>
        public int KotorVerIndex { get; private set; }

        /// <summary>Gets the parent.</summary>
        public ModelResourceGroup Parent { get; private set; }

        /// <summary>Gets the groups.</summary>
        public ReadOnlyCollection<ModelResourceGroup> Groups
        {
            get
            {
                return this._groups.AsReadOnly();
            }
        }

        /// <summary>Gets the resources.</summary>
        public ReadOnlyCollection<ModelResourceEntry> Resources
        {
            get
            {
                return this._resources.AsReadOnly();
            }
        }

        /// <summary>Gets the group count.</summary>
        public int GroupCount
        {
            get
            {
                return this._groups.Count;
            }
        }

        /// <summary>Gets the direct resource count.</summary>
        public int DirectResourceCount
        {
            get
            {
                return this._resources.Count;
            }
        }

        /// <summary>Gets the resource count.</summary>
        public int ResourceCount
        {
            get
            {
                int count = this._resources.Count;

                foreach (ModelResourceGroup group in this._groups)
                {
                    count += group.ResourceCount;
                }

                return count;
            }
        }

        /// <summary>Gets whether the empty condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsEmpty
        {
            get
            {
                return this.ResourceCount == 0;
            }
        }

        /// <summary>Gets the display name.</summary>
        public string DisplayName
        {
            get
            {
                return string.Format(
                    "{0} ({1})",
                    this.Name,
                    this.ResourceCount);
            }
        }

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>ModelResourceGroup</c>.</summary>
        /// <param name="name">The name value.</param>
        /// <param name="identity">The identity value.</param>
        /// <param name="description">The description value.</param>
        /// <param name="gameIndex">The SDK game index: 0 for KotOR, 1 for KotOR II.</param>
        /// <exception cref="ArgumentException">An explicit check fails: A group name is required..</exception>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: gameIndex.</exception>
        public ModelResourceGroup(
            string name,
            string identity,
            string description,
            int gameIndex)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException(
                    "A group name is required.",
                    "name");
            }

            if (!MapModuleMetadata.IsValidGameIndex(gameIndex))
            {
                throw new ArgumentOutOfRangeException("gameIndex");
            }

            this.Name = name;
            this.Identity = identity ?? string.Empty;
            this.Description = description ?? string.Empty;
            this.KotorVerIndex = gameIndex;

            this._groups = new List<ModelResourceGroup>();
            this._resources = new List<ModelResourceEntry>();
        }

        #endregion

        #region Group Management

        /// <summary>Adds group.</summary>
        /// <param name="group">The group value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: group.</exception>
        /// <exception cref="InvalidOperationException">An explicit check fails: The group belongs to a different game.; The group already belongs to a parent.; A circular group reference is not permitted..</exception>
        public void AddGroup(ModelResourceGroup group)
        {
            if (group == null)
            {
                throw new ArgumentNullException("group");
            }

            if (group.KotorVerIndex != this.KotorVerIndex)
            {
                throw new InvalidOperationException(
                    "The group belongs to a different game.");
            }

            if (group.Parent != null)
            {
                throw new InvalidOperationException(
                    "The group already belongs to a parent.");
            }

            ModelResourceGroup current = this;

            while (current != null)
            {
                if (object.ReferenceEquals(current, group))
                {
                    throw new InvalidOperationException(
                        "A circular group reference is not permitted.");
                }

                current = current.Parent;
            }

            if (this.GetGroup(group.Name) != null)
            {
                throw new InvalidOperationException(
                    "A group with the same name already exists.");
            }

            group.Parent = this;

            this._groups.Add(group);
        }

        /// <summary>Gets group.</summary>
        /// <param name="name">The name value.</param>
        /// <returns>The resulting <c>ModelResourceGroup</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public ModelResourceGroup GetGroup(string name)
        {
            foreach (ModelResourceGroup group in this._groups)
            {
                if (string.Equals(
                    group.Name,
                    name,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return group;
                }
            }

            return null;
        }

        /// <summary>Finds group.</summary>
        /// <param name="identity">The identity value.</param>
        /// <returns>The resulting <c>ModelResourceGroup</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public ModelResourceGroup FindGroup(string identity)
        {
            if (string.Equals(
                this.Identity,
                identity,
                StringComparison.OrdinalIgnoreCase))
            {
                return this;
            }

            foreach (ModelResourceGroup group in this._groups)
            {
                ModelResourceGroup result =
                    group.FindGroup(identity);

                if (result != null)
                {
                    return result;
                }
            }

            return null;
        }

        /// <summary>Removes group.</summary>
        /// <param name="name">The name value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool RemoveGroup(string name)
        {
            ModelResourceGroup group = this.GetGroup(name);

            if (group == null)
            {
                return false;
            }

            if (this._groups.Remove(group))
            {
                group.Parent = null;

                return true;
            }

            return false;
        }

        #endregion

        #region Resource Management

        /// <summary>Adds resource.</summary>
        /// <param name="resource">The resource value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: resource.</exception>
        /// <exception cref="InvalidOperationException">An explicit check fails: The resource belongs to a different game..</exception>
        public void AddResource(ModelResourceEntry resource)
        {
            if (resource == null)
            {
                throw new ArgumentNullException("resource");
            }

            if (resource.KotorVerIndex != this.KotorVerIndex)
            {
                throw new InvalidOperationException(
                    "The resource belongs to a different game.");
            }

            this._resources.Add(resource);
        }

        /// <summary>Removes resource.</summary>
        /// <param name="resource">The resource value.</param>
        /// <returns>The value of <c>this._resources.Remove(resource)</c>.</returns>
        public bool RemoveResource(ModelResourceEntry resource)
        {
            return this._resources.Remove(resource);
        }

        /// <summary>Gets all resources.</summary>
        /// <returns>The value of <c>result</c>.</returns>
        public List<ModelResourceEntry> GetAllResources()
        {
            List<ModelResourceEntry> result =
                new List<ModelResourceEntry>();

            this.CollectResources(result);

            return result;
        }

        /// <summary>Performs the collect resources operation.</summary>
        /// <param name="result">The result value.</param>
        private void CollectResources(
            List<ModelResourceEntry> result)
        {
            result.AddRange(this._resources);

            foreach (ModelResourceGroup group in this._groups)
            {
                group.CollectResources(result);
            }
        }

        /// <summary>Finds resources.</summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <returns>The value of <c>result</c>.</returns>
        public List<ModelResourceEntry> FindResources(
            string resRef)
        {
            string name =
                MapModuleMetadata.NormalizeResourceName(resRef);

            List<ModelResourceEntry> result =
                new List<ModelResourceEntry>();

            foreach (ModelResourceEntry resource in
                this.GetAllResources())
            {
                if (string.Equals(
                    resource.ResRef,
                    name,
                    StringComparison.OrdinalIgnoreCase))
                {
                    result.Add(resource);
                }
            }

            return result;
        }

        #endregion

        #region Sorting

        /// <summary>Sorts the current object.</summary>
        public void Sort()
        {
            this._groups.Sort(
                delegate(
                    ModelResourceGroup first,
                    ModelResourceGroup second)
                {
                    return StringComparer.OrdinalIgnoreCase.Compare(
                        first.Name,
                        second.Name);
                });

            this._resources.Sort(
                delegate(
                    ModelResourceEntry first,
                    ModelResourceEntry second)
                {
                    int result =
                        StringComparer.OrdinalIgnoreCase.Compare(
                            first.ResRef,
                            second.ResRef);

                    if (result != 0)
                    {
                        return result;
                    }

                    result =
                        StringComparer.OrdinalIgnoreCase.Compare(
                            first.ArchivePath,
                            second.ArchivePath);

                    if (result != 0)
                    {
                        return result;
                    }

                    return first.ResourceIndex.CompareTo(
                        second.ResourceIndex);
                });

            foreach (ModelResourceGroup group in this._groups)
            {
                group.Sort();
            }
        }

        #endregion

        #region Overrides

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The value of <c>this.DisplayName</c>.</returns>
        public override string ToString()
        {
            return this.DisplayName;
        }

        #endregion
    }
}