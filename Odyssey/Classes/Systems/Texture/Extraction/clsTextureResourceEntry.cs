using System;

namespace Odyssey.Classes.Systems.FileFormats.Media
{
    public enum TextureContainerType
    {
        Unknown = 0,
        LooseFile = 1,
        BIFF = 2,
        ERF = 3,
        RIM = 4
    }

    [Serializable]
    public class TextureResourceEntry
    {
        #region Constructors

        public TextureResourceEntry()
        {
            this.ResRef = string.Empty;
            this.FilePath = string.Empty;
            this.ResourceType = -1;
            this.LocalResID = -1;
            this.ContainerType = TextureContainerType.Unknown;
        }

        public TextureResourceEntry(
            string resRef,
            string filePath,
            int resourceType,
            int localResID,
            TextureContainerType containerType)
        {
            this.ResRef = resRef;
            this.FilePath = filePath;
            this.ResourceType = resourceType;
            this.LocalResID = localResID;
            this.ContainerType = containerType;
        }

        #endregion

        #region Properties

        public string ResRef { get; set; }

        public string FilePath { get; set; }

        public int ResourceType { get; set; }

        public int LocalResID { get; set; }

        public TextureContainerType ContainerType { get; set; }

        #endregion

        public override string ToString()
        {
            return this.ResRef ?? string.Empty;
        }
    }
}