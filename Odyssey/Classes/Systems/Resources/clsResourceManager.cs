using System;
using System.IO;
using Odyssey.Classes.Global.Application;

namespace Odyssey.Classes.Systems.Resources
{
    public sealed class clsResourceManager
    {
        #region Fields

        private readonly OdysseyContext context;

        #endregion

        #region Constructor

        public clsResourceManager(OdysseyContext context)
        {
            if (context == null)
            {
                throw new ArgumentNullException("context");
            }

            this.context = context;

            Catalog = new clsResourceCatalog();
        }

        #endregion

        #region Properties

        public clsResourceCatalog Catalog
        {
            get;
            private set;
        }

        #endregion

        #region Validation

        internal static void ValidateName(string name)
        {
            if (String.IsNullOrWhiteSpace(name) ||
                name == "." ||
                name == ".." ||
                name.IndexOfAny(
                    Path.GetInvalidFileNameChars()) >= 0 ||
                name.IndexOfAny(
                    new char[] { '/', '\\', ':' }) >= 0)
            {
                throw new ArgumentException(
                    "Invalid resource name.",
                    "name");
            }
        }

        #endregion

        #region Game Resource Retrieval

        public byte[] GetGameResource(
            int version,
            string resRef,
            string type)
        {
            ValidateName(resRef);

            int id =
                clsResourceTypeRegistry.GetIDForRsrcType(type);

            if (id < 0)
            {
                throw new ArgumentException(
                    "Unknown resource type.",
                    "type");
            }

            OdysseyGameContext game =
                context.GetGame(version);

            game.EnsureAvailable();

            if (context.Settings.bUseOverrideFiles)
            {
                string path = Path.Combine(
                    game.OverridePath,
                    resRef + "." +
                    clsResourceTypeRegistry.GetRsrcTypeForID(id));

                if (File.Exists(path))
                {
                    return File.ReadAllBytes(path);
                }
            }

            return GetBIFFResourceData(
                version,
                resRef,
                id);
        }

        public byte[] GetBIFFResourceData(
            int version,
            string resRef,
            int type)
        {
            OdysseyGameContext game =
                context.GetGame(version);

            foreach (clsResourceCatalog.Entry entry
                in Catalog.ReadKey(game))
            {
                if (entry.ResourceType == type &&
                    String.Equals(
                        entry.ResRef,
                        resRef,
                        StringComparison.OrdinalIgnoreCase))
                {
                    return Read(entry);
                }
            }

            return null;
        }

        public byte[] GetTemplateBifResourceData(
            int version,
            string resRef,
            int type)
        {
            OdysseyGameContext game =
                context.GetGame(version);

            foreach (clsResourceCatalog.Entry entry
                in Catalog.ReadKey(game))
            {
                if (entry.ResourceType == type &&
                    String.Equals(
                        entry.ResRef,
                        resRef,
                        StringComparison.OrdinalIgnoreCase) &&
                    String.Equals(
                        Path.GetFileName(entry.ArchivePath),
                        "templates.bif",
                        StringComparison.OrdinalIgnoreCase))
                {
                    return Read(entry);
                }
            }

            return null;
        }

        #endregion

        #region Resource Entry Reading

        public byte[] Read(clsResourceCatalog.Entry entry)
        {
            if (entry == null)
            {
                throw new ArgumentNullException("entry");
            }

            if (entry.Offset < 0)
            {
                return GetBIFFResource(
                    entry.ArchivePath,
                    checked((int)entry.ResourceID));
            }

            using (BinaryReader reader =
                new BinaryReader(
                    File.OpenRead(entry.ArchivePath)))
            {
                return ReadRange(
                    reader,
                    entry.Offset,
                    entry.Length);
            }
        }

        private static byte[] ReadRange(
            BinaryReader reader,
            long offset,
            long length)
        {
            clsResourceCatalog.CheckRange(
                reader.BaseStream,
                offset,
                length);

            reader.BaseStream.Position = offset;

            byte[] data = reader.ReadBytes(
                checked((int)length));

            if (data.LongLength != length)
            {
                throw new EndOfStreamException();
            }

            return data;
        }

        #endregion

        #region BIF Resource Retrieval

        public static byte[] GetBIFFResource(
            string path,
            int resourceID)
        {
            if (resourceID < 0 ||
                resourceID > 0xFFFFF)
            {
                throw new ArgumentOutOfRangeException(
                    "resourceID");
            }

            using (BinaryReader reader =
                new BinaryReader(File.OpenRead(path)))
            {
                if (clsResourceCatalog.ReadName(reader, 4) != "BIFF" ||
                    clsResourceCatalog.ReadName(reader, 4) != "V1  ")
                {
                    throw new InvalidDataException(
                        "Unsupported BIF header.");
                }

                uint count = reader.ReadUInt32();

                reader.ReadUInt32();

                uint table = reader.ReadUInt32();

                clsResourceCatalog.CheckRange(
                    reader.BaseStream,
                    table,
                    16L * count);

                reader.BaseStream.Position = table;

                for (uint i = 0; i < count; i++)
                {
                    uint id = reader.ReadUInt32();
                    uint offset = reader.ReadUInt32();
                    uint length = reader.ReadUInt32();

                    reader.ReadUInt32();

                    if ((id & 0xFFFFF) == (uint)resourceID)
                    {
                        return ReadRange(
                            reader,
                            offset,
                            length);
                    }
                }

                throw new FileNotFoundException(
                    "BIF resource not found.");
            }
        }

        #endregion

        #region Archive Resource Retrieval

        public byte[] GetArchiveResource(
            string path,
            int index)
        {
            clsResourceCatalog.Entry[] entries =
                Catalog.ReadArchive(path);

            if (index < 0 || index >= entries.Length)
            {
                throw new ArgumentOutOfRangeException("index");
            }

            return Read(entries[index]);
        }

        public byte[] GetArchiveResource(
            string path,
            string resRef,
            int type)
        {
            foreach (clsResourceCatalog.Entry entry
                in Catalog.ReadArchive(path))
            {
                if (entry.ResourceType == type &&
                    String.Equals(
                        entry.ResRef,
                        resRef,
                        StringComparison.OrdinalIgnoreCase))
                {
                    return Read(entry);
                }
            }

            return null;
        }

        #endregion
    }
}