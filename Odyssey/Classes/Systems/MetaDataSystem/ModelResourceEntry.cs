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

        public const int ModelResourceType = 2002;

        #endregion

        #region Resource Properties

        public string ResRef { get; private set; }

        public int ResType { get; private set; }

        public int ResourceID { get; private set; }

        public int ResourceIndex { get; private set; }

        public int KotorVerIndex { get; private set; }

        public string ArchivePath { get; private set; }

        public string ArchiveType { get; private set; }

        /// <summary>
        /// Optional reference to the original resource
        /// object supplied by the consuming application.
        /// </summary>
        public object SourceResource { get; private set; }

        #endregion

        #region Metadata Properties

        public ModelMetadataRegistry.Classification Metadata
        {
            get;
            private set;
        }

        public string ModuleName { get; private set; }

        public string Location { get; private set; }

        public string Level { get; private set; }

        public string AreaIdentifier { get; private set; }

        #endregion

        #region Derived Properties

        public bool IsModel
        {
            get
            {
                return this.ResType == ModelResourceType;
            }
        }

        public bool IsMap
        {
            get
            {
                return this.IsModel &&
                       this.Metadata.Category ==
                       ModelMetadataRegistry.MapsCategory;
            }
        }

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

        public string ArchiveName
        {
            get
            {
                return Path.GetFileName(this.ArchivePath);
            }
        }

        public string Category
        {
            get
            {
                return this.Metadata.Category;
            }
        }

        public string Detail
        {
            get
            {
                return this.Metadata.Detail;
            }
        }

        public string Evidence
        {
            get
            {
                return this.Metadata.Evidence;
            }
        }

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

        public override string ToString()
        {
            return this.DisplayName;
        }

        #endregion
    }
}