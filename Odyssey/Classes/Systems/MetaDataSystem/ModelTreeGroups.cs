// Odyssey SDK: ModelTreeGroups.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Collections.Generic;

namespace Odyssey.Classes.Systems.MetaDataSystem
{
    /// <summary>
    /// Organises model resources into hierarchical
    /// categories, locations and levels.
    ///
    /// No graphical user interface dependencies.
    /// </summary>
    public static class ModelTreeGroups
    {
        #region Constants

        /// <summary>Stores the group prefix.</summary>
        private const string GroupPrefix = "mdl-group:";

        /// <summary>Stores the map group prefix.</summary>
        private const string MapGroupPrefix = "mdl-group:Maps/";

        /// <summary>Stores the category description.</summary>
        private const string CategoryDescription =
            "Model naming group. Individual models retain " +
            "their original archive identity.";

        /// <summary>Stores the map description.</summary>
        private const string MapDescription =
            "Map models grouped by location and level.";

        #endregion

        #region Resource Grouping

        /// <summary>
        /// Builds a model hierarchy from the supplied
        /// resource collection.
        ///
        /// Non-model resources and resources belonging
        /// to other games are excluded.
        /// </summary>
        /// <param name="resources">The resources value.</param>
        /// <param name="gameIndex">The SDK game index: 0 for KotOR, 1 for KotOR II.</param>
        /// <returns>The value of <c>Apply( resources, gameIndex, false)</c>.</returns>
        public static ModelResourceGroup Apply(
            IEnumerable<ModelResourceEntry> resources,
            int gameIndex)
        {
            return Apply(
                resources,
                gameIndex,
                false);
        }

        /// <summary>
        /// Builds a model hierarchy with optional
        /// restriction to BIFF archive resources.
        /// </summary>
        /// <param name="resources">The resources value.</param>
        /// <param name="gameIndex">The SDK game index: 0 for KotOR, 1 for KotOR II.</param>
        /// <param name="biffOnly">The biff only value.</param>
        /// <returns>The value of <c>root</c>.</returns>
        public static ModelResourceGroup Apply(
            IEnumerable<ModelResourceEntry> resources,
            int gameIndex,
            bool biffOnly)
        {
            if (resources == null)
            {
                throw new ArgumentNullException("resources");
            }

            if (!MapModuleMetadata.IsValidGameIndex(gameIndex))
            {
                throw new ArgumentOutOfRangeException("gameIndex");
            }

            ModelResourceGroup root =
                new ModelResourceGroup(
                    "Models",
                    "mdl-root",
                    "Classified model resources.",
                    gameIndex);

            SortedDictionary<string, List<ModelResourceEntry>> groups =
                new SortedDictionary<string, List<ModelResourceEntry>>(
                    StringComparer.OrdinalIgnoreCase);

            foreach (ModelResourceEntry resource in resources)
            {
                if (resource == null)
                {
                    throw new ArgumentException(
                        "The resource collection contains a null entry.",
                        "resources");
                }

                if (!resource.IsModel)
                {
                    continue;
                }

                if (resource.KotorVerIndex != gameIndex)
                {
                    continue;
                }

                if (biffOnly &&
                    !string.Equals(
                        resource.ArchiveType,
                        "BIFF",
                        StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                string category = resource.Category;

                List<ModelResourceEntry> entries;

                if (!groups.TryGetValue(category, out entries))
                {
                    entries = new List<ModelResourceEntry>();

                    groups.Add(category, entries);
                }

                entries.Add(resource);
            }

            foreach (
                KeyValuePair<string, List<ModelResourceEntry>> group
                in groups)
            {
                ModelResourceGroup folder =
                    new ModelResourceGroup(
                        group.Key,
                        GroupPrefix + group.Key,
                        CategoryDescription,
                        gameIndex);

                if (string.Equals(
                    group.Key,
                    ModelMetadataRegistry.MapsCategory,
                    StringComparison.OrdinalIgnoreCase))
                {
                    AddMapLevels(
                        folder,
                        group.Value,
                        gameIndex);
                }
                else
                {
                    foreach (ModelResourceEntry resource in group.Value)
                    {
                        folder.AddResource(resource);
                    }
                }

                root.AddGroup(folder);
            }

            root.Sort();

            return root;
        }

        #endregion

        #region Map Grouping

        /// <summary>Adds map levels.</summary>
        /// <param name="maps">The maps value.</param>
        /// <param name="resources">The resources value.</param>
        /// <param name="gameIndex">The SDK game index: 0 for KotOR, 1 for KotOR II.</param>
        private static void AddMapLevels(
            ModelResourceGroup maps,
            List<ModelResourceEntry> resources,
            int gameIndex)
        {
            SortedDictionary<
                string,
                SortedDictionary<string, List<ModelResourceEntry>>>
                locations =
                    new SortedDictionary<
                        string,
                        SortedDictionary<string, List<ModelResourceEntry>>>(
                            StringComparer.OrdinalIgnoreCase);

            foreach (ModelResourceEntry resource in resources)
            {
                string location;
                string level;

                MapModuleMetadata.GetLevel(
                    resource.ResRef,
                    gameIndex,
                    out location,
                    out level);

                SortedDictionary<string, List<ModelResourceEntry>>
                    levels;

                if (!locations.TryGetValue(location, out levels))
                {
                    levels =
                        new SortedDictionary<
                            string,
                            List<ModelResourceEntry>>(
                                StringComparer.OrdinalIgnoreCase);

                    locations.Add(location, levels);
                }

                List<ModelResourceEntry> levelResources;

                if (!levels.TryGetValue(level, out levelResources))
                {
                    levelResources =
                        new List<ModelResourceEntry>();

                    levels.Add(level, levelResources);
                }

                levelResources.Add(resource);
            }

            foreach (
                KeyValuePair<
                    string,
                    SortedDictionary<string, List<ModelResourceEntry>>>
                location in locations)
            {
                ModelResourceGroup locationFolder =
                    MapFolder(
                        location.Key,
                        location.Key,
                        gameIndex);

                foreach (
                    KeyValuePair<string, List<ModelResourceEntry>> level
                    in location.Value)
                {
                    ModelResourceGroup target = locationFolder;

                    if (level.Key.Length > 0)
                    {
                        target = MapFolder(
                            level.Key,
                            location.Key + "/" + level.Key,
                            gameIndex);

                        locationFolder.AddGroup(target);
                    }

                    foreach (ModelResourceEntry resource in level.Value)
                    {
                        target.AddResource(resource);
                    }
                }

                maps.AddGroup(locationFolder);
            }
        }

        /// <summary>Performs the map folder operation.</summary>
        /// <param name="title">The title value.</param>
        /// <param name="identity">The identity value.</param>
        /// <param name="gameIndex">The SDK game index: 0 for KotOR, 1 for KotOR II.</param>
        /// <returns>The resulting <c>ModelResourceGroup</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static ModelResourceGroup MapFolder(
            string title,
            string identity,
            int gameIndex)
        {
            return new ModelResourceGroup(
                title,
                MapGroupPrefix + identity,
                MapDescription,
                gameIndex);
        }

        #endregion

        #region Resource Retrieval

        /// <summary>
        /// Retrieves all resources contained within a
        /// group and its descendant groups.
        /// </summary>
        /// <param name="group">The group value.</param>
        /// <returns>The value of <c>group.GetAllResources()</c>.</returns>
        public static List<ModelResourceEntry> ResourceLeaves(
            ModelResourceGroup group)
        {
            if (group == null)
            {
                throw new ArgumentNullException("group");
            }

            return group.GetAllResources();
        }

        /// <summary>
        /// Retrieves all resources in a specified category.
        /// </summary>
        /// <param name="root">The root value.</param>
        /// <param name="category">The category value.</param>
        /// <returns>The resulting <c>List&lt;ModelResourceEntry&gt;</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static List<ModelResourceEntry> GetCategoryResources(
            ModelResourceGroup root,
            string category)
        {
            if (root == null)
            {
                throw new ArgumentNullException("root");
            }

            ModelResourceGroup group = root.GetGroup(category);

            if (group == null)
            {
                return new List<ModelResourceEntry>();
            }

            return group.GetAllResources();
        }

        /// <summary>
        /// Retrieves all map resources from a location.
        /// </summary>
        /// <param name="root">The root value.</param>
        /// <param name="location">The location value.</param>
        /// <returns>The resulting <c>List&lt;ModelResourceEntry&gt;</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static List<ModelResourceEntry> GetLocationResources(
            ModelResourceGroup root,
            string location)
        {
            if (root == null)
            {
                throw new ArgumentNullException("root");
            }

            ModelResourceGroup maps =
                root.GetGroup(ModelMetadataRegistry.MapsCategory);

            if (maps == null)
            {
                return new List<ModelResourceEntry>();
            }

            ModelResourceGroup group = maps.GetGroup(location);

            if (group == null)
            {
                return new List<ModelResourceEntry>();
            }

            return group.GetAllResources();
        }

        /// <summary>
        /// Retrieves resources belonging to a canonical
        /// area-family identifier.
        /// </summary>
        /// <param name="root">The root value.</param>
        /// <param name="areaIdentifier">The area identifier value.</param>
        /// <returns>The resulting <c>List&lt;ModelResourceEntry&gt;</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static List<ModelResourceEntry> GetAreaResources(
            ModelResourceGroup root,
            string areaIdentifier)
        {
            if (root == null)
            {
                throw new ArgumentNullException("root");
            }

            List<ModelResourceEntry> result =
                new List<ModelResourceEntry>();

            if (string.IsNullOrWhiteSpace(areaIdentifier))
            {
                return result;
            }

            string identifier =
                MapModuleMetadata.GetAreaIdentifier(
                    areaIdentifier,
                    root.KotorVerIndex);

            if (identifier.Length == 0)
            {
                identifier = areaIdentifier.Trim();
            }

            foreach (ModelResourceEntry resource in
                root.GetAllResources())
            {
                if (resource.IsMap &&
                    string.Equals(
                        resource.AreaIdentifier,
                        identifier,
                        StringComparison.OrdinalIgnoreCase))
                {
                    result.Add(resource);
                }
            }

            return result;
        }

        #endregion

        #region Archive Identification

        /// <summary>
        /// Retrieves the source archive path of a resource.
        ///
        /// Replaces graphical parent-node traversal.
        /// </summary>
        /// <param name="resource">The resource value.</param>
        /// <returns>The value of <c>resource.ArchivePath</c>.</returns>
        public static string FindArchive(
            ModelResourceEntry resource)
        {
            if (resource == null)
            {
                throw new ArgumentNullException("resource");
            }

            return resource.ArchivePath;
        }

        /// <summary>Gets archive type.</summary>
        /// <param name="resource">The resource value.</param>
        /// <returns>The value of <c>resource.ArchiveType</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: resource.</exception>
        public static string GetArchiveType(
            ModelResourceEntry resource)
        {
            if (resource == null)
            {
                throw new ArgumentNullException("resource");
            }

            return resource.ArchiveType;
        }

        /// <summary>
        /// Retrieves the distinct archive paths associated
        /// with a resource group.
        /// </summary>
        /// <param name="group">The group value.</param>
        /// <returns>The value of <c>result</c>.</returns>
        public static string[] GetSourceArchives(
            ModelResourceGroup group)
        {
            if (group == null)
            {
                throw new ArgumentNullException("group");
            }

            SortedSet<string> archives =
                new SortedSet<string>(
                    StringComparer.OrdinalIgnoreCase);

            foreach (ModelResourceEntry resource in
                group.GetAllResources())
            {
                if (!string.IsNullOrWhiteSpace(resource.ArchivePath))
                {
                    archives.Add(resource.ArchivePath);
                }
            }

            string[] result = new string[archives.Count];

            archives.CopyTo(result);

            return result;
        }

        #endregion

        #region Group Statistics

        /// <summary>Gets category counts.</summary>
        /// <param name="root">The root value.</param>
        /// <returns>The value of <c>result</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: root.</exception>
        public static Dictionary<string, int> GetCategoryCounts(
            ModelResourceGroup root)
        {
            if (root == null)
            {
                throw new ArgumentNullException("root");
            }

            Dictionary<string, int> result =
                new Dictionary<string, int>(
                    StringComparer.OrdinalIgnoreCase);

            foreach (ModelResourceGroup group in root.Groups)
            {
                result.Add(
                    group.Name,
                    group.ResourceCount);
            }

            return result;
        }

        #endregion
    }
}