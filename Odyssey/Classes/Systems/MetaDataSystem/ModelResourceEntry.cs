// Odyssey SDK: ModelResourceEntry.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.IO;

namespace Odyssey.Classes.Systems.MetaDataSystem
{
    /// <summary>
    /// Represents an individual resource and its
    /// descriptive model metadata.
    /// </summary>
    public sealed class ModelResourceEntry
    {
        #region Constants

        /// <summary>Stores the model resource type.</summary>
        public const int ModelResourceType = 2002;

        #endregion

        #region Resource Properties

        /// <summary>Gets the res ref.</summary>
        public string ResRef { get; private set; }

        /// <summary>Gets the res type.</summary>
        public int ResType { get; private set; }

        /// <summary>Gets the resource id.</summary>
        public int ResourceID { get; private set; }

        /// <summary>Gets the resource index.</summary>
        public int ResourceIndex { get; private set; }

        /// <summary>Gets the kotor ver index.</summary>
        public int KotorVerIndex { get; private set; }

        /// <summary>Gets the archive path.</summary>
        public string ArchivePath { get; private set; }

        /// <summary>Gets the archive type.</summary>
        public string ArchiveType { get; private set; }

        /// <summary>
        /// Optional reference to the original resource
        /// object supplied by the consuming application.
        /// </summary>
        public object SourceResource { get; private set; }

        #endregion

        #region Metadata Properties

        /// <summary>Gets the metadata.</summary>
        public ModelMetadataRegistry.Classification Metadata
        {
            get;
            private set;
        }

        /// <summary>Gets the module name.</summary>
        public string ModuleName { get; private set; }

        /// <summary>Gets the location.</summary>
        public string Location { get; private set; }

        /// <summary>Gets the level.</summary>
        public string Level { get; private set; }

        /// <summary>Gets the area identifier.</summary>
        public string AreaIdentifier { get; private set; }

        #endregion

        #region Derived Properties

        /// <summary>Gets whether the model condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsModel
        {
            get
            {
                return this.ResType == ModelResourceType;
            }
        }

        /// <summary>Gets whether the map condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsMap
        {
            get
            {
                return this.IsModel &&
                       this.Metadata.Category ==
                       ModelMetadataRegistry.MapsCategory;
            }
        }

        /// <summary>Gets the filename.</summary>
        public string Filename
        {
            get
            {
                if (this.IsModel)
                {
                    return this.ResRef + ".mdl";
                }

                return this.ResRef;
            }
        }

        /// <summary>Gets the archive name.</summary>
        public string ArchiveName
        {
            get
            {
                return Path.GetFileName(this.ArchivePath);
            }
        }

        /// <summary>Gets the category.</summary>
        public string Category
        {
            get
            {
                return this.Metadata.Category;
            }
        }

        /// <summary>Gets the detail.</summary>
        public string Detail
        {
            get
            {
                return this.Metadata.Detail;
            }
        }

        /// <summary>Gets the evidence.</summary>
        public string Evidence
        {
            get
            {
                return this.Metadata.Evidence;
            }
        }

        /// <summary>Gets the display name.</summary>
        public string DisplayName
        {
            get
            {
                if (!this.IsMap)
                {
                    return this.Filename;
                }

                string moduleName =
                    string.IsNullOrEmpty(this.ModuleName)
                    ? "Module name unavailable"
                    : this.ModuleName;

                return this.Filename + " | " + moduleName;
            }
        }

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>ModelResourceEntry</c>.</summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="resourceType">The resource type value.</param>
        /// <param name="resourceID">The resource id value.</param>
        /// <param name="resourceIndex">The resource index value.</param>
        /// <param name="gameIndex">The SDK game index: 0 for KotOR, 1 for KotOR II.</param>
        /// <param name="archivePath">The archive path value.</param>
        /// <param name="archiveType">The archive type value.</param>
        public ModelResourceEntry(
            string resRef,
            int resourceType,
            int resourceID,
            int resourceIndex,
            int gameIndex,
            string archivePath,
            string archiveType)
            : this(
                resRef,
                resourceType,
                resourceID,
                resourceIndex,
                gameIndex,
                archivePath,
                archiveType,
                null)
        {
        }

        /// <summary>Initializes a new instance of <c>ModelResourceEntry</c>.</summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="resourceType">The resource type value.</param>
        /// <param name="resourceID">The resource id value.</param>
        /// <param name="resourceIndex">The resource index value.</param>
        /// <param name="gameIndex">The SDK game index: 0 for KotOR, 1 for KotOR II.</param>
        /// <param name="archivePath">The archive path value.</param>
        /// <param name="archiveType">The archive type value.</param>
        /// <param name="sourceResource">The source resource value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: gameIndex; resourceType.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: A resource name is required..</exception>
        public ModelResourceEntry(
            string resRef,
            int resourceType,
            int resourceID,
            int resourceIndex,
            int gameIndex,
            string archivePath,
            string archiveType,
            object sourceResource)
        {
            if (!MapModuleMetadata.IsValidGameIndex(gameIndex))
            {
                throw new ArgumentOutOfRangeException("gameIndex");
            }

            string normalizedName =
                MapModuleMetadata.NormalizeResourceName(resRef);

            if (normalizedName.Length == 0)
            {
                throw new ArgumentException(
                    "A resource name is required.",
                    "resRef");
            }

            if (resourceType < 0 || resourceType > ushort.MaxValue)
            {
                throw new ArgumentOutOfRangeException("resourceType");
            }

            this.ResRef = normalizedName;
            this.ResType = resourceType;
            this.ResourceID = resourceID;
            this.ResourceIndex = resourceIndex;
            this.KotorVerIndex = gameIndex;

            this.ArchivePath = archivePath ?? string.Empty;

            this.ArchiveType = string.IsNullOrWhiteSpace(archiveType)
                ? string.Empty
                : archiveType.Trim().ToUpperInvariant();

            this.SourceResource = sourceResource;

            this.InitializeMetadata();
        }

        #endregion

        #region Metadata Initialization

        /// <summary>Initializes metadata.</summary>
        private void InitializeMetadata()
        {
            this.ModuleName = string.Empty;
            this.Location = string.Empty;
            this.Level = string.Empty;
            this.AreaIdentifier = string.Empty;

            if (!this.IsModel)
            {
                this.Metadata =
                    new ModelMetadataRegistry.Classification(
                        "Other resources",
                        "Non-model resource",
                        "Resource type");

                return;
            }

            this.Metadata = ModelMetadataRegistry.Classify(
                this.ResRef,
                this.KotorVerIndex);

            if (!this.IsMap)
            {
                return;
            }

            this.ModuleName =
                MapModuleMetadata.GetModuleName(
                    this.ResRef,
                    this.KotorVerIndex);

            this.AreaIdentifier =
                MapModuleMetadata.GetAreaIdentifier(
                    this.ResRef,
                    this.KotorVerIndex);

            string location;
            string level;

            MapModuleMetadata.GetLevel(
                this.ResRef,
                this.KotorVerIndex,
                out location,
                out level);

            this.Location = location;
            this.Level = level;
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