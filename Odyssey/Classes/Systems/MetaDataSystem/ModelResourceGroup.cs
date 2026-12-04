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

        private readonly List<ModelResourceGroup> _groups;

        private readonly List<ModelResourceEntry> _resources;

        #endregion

        #region Properties

        public string Name { get; private set; }

        public string Identity { get; private set; }

        public string Description { get; private set; }

        public int KotorVerIndex { get; private set; }

        public ModelResourceGroup Parent { get; private set; }

        public ReadOnlyCollection<ModelResourceGroup> Groups
        {
            get
            {
                return this._groups.AsReadOnly();
            }
        }

        public ReadOnlyCollection<ModelResourceEntry> Resources
        {
            get
            {
                return this._resources.AsReadOnly();
            }
        }

        public int GroupCount
        {
            get
            {
                return this._groups.Count;
            }
        }

        public int DirectResourceCount
        {
            get
            {
                return this._resources.Count;
            }
        }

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

        public bool IsEmpty
        {
            get
            {
                return this.ResourceCount == 0;
            }
        }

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

        public bool RemoveResource(ModelResourceEntry resource)
        {
            return this._resources.Remove(resource);
        }

        public List<ModelResourceEntry> GetAllResources()
        {
            List<ModelResourceEntry> result =
                new List<ModelResourceEntry>();

            this.CollectResources(result);

            return result;
        }

        private void CollectResources(
            List<ModelResourceEntry> result)
        {
            result.AddRange(this._resources);

            foreach (ModelResourceGroup group in this._groups)
            {
                group.CollectResources(result);
            }
        }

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

        public override string ToString()
        {
            return this.DisplayName;
        }

        #endregion
    }
}