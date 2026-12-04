using System;
using System.IO;
using System.Text;
using System.Collections;
using System.Collections.Generic;
using Odyssey.Classes.Global.Shared;
using Odyssey.Classes.Systems.FileFormats;

namespace Odyssey.Classes.Global.Security
{
    public class clsChitinKey
    {
        #region Constants

        private const int HeaderSize = 64;

        private const int FileEntrySize = 12;

        private const int KeyEntrySize = 22;

        private const int ResRefSize = 16;

        private const uint ResourceIndexMask = 0x000FFFFF;

        private const int BifIndexShift = 20;

        #endregion

        #region Fields

        private int BIFCount;

        private int KeyCount;

        private int FileTableOff;

        private int KeyTableOff;

        private readonly Hashtable htBIF;

        private readonly List<ResourceKeyRecord> m_ResourceKeys;

        private readonly Dictionary<string, int>
            m_ResourceLookup;

        private readonly List<string> m_Warnings;

        public long Lsum;

        public long Llength;

        public BIFFEntry[] BiffList;

        public Hashtable BiffListInfo;

        #endregion

        #region Properties

        public string KeyFilePath { get; private set; }

        public int ArchiveCount
        {
            get
            {
                return this.BIFCount;
            }
        }

        public int ResourceCount
        {
            get
            {
                return this.KeyCount;
            }
        }

        public IList<string> Warnings
        {
            get
            {
                return this.m_Warnings.AsReadOnly();
            }
        }

        public bool HasWarnings
        {
            get
            {
                return this.m_Warnings.Count > 0;
            }
        }

        #endregion

        #region Constructors

        private clsChitinKey()
        {
            this.htBIF = new Hashtable(
                StringComparer.OrdinalIgnoreCase);

            this.BiffListInfo = new Hashtable(
                StringComparer.OrdinalIgnoreCase);

            this.m_ResourceKeys =
                new List<ResourceKeyRecord>();

            this.m_ResourceLookup =
                new Dictionary<string, int>(
                    StringComparer.OrdinalIgnoreCase);

            this.m_Warnings =
                new List<string>();

            this.BiffList = new BIFFEntry[0];
        }

        public clsChitinKey(string KeyPath)
            : this()
        {
            if (string.IsNullOrWhiteSpace(KeyPath))
            {
                throw new ArgumentException(
                    "A chitin.key file path must be specified.",
                    "KeyPath");
            }

            this.KeyFilePath =
                Path.GetFullPath(KeyPath);

            byte[] data =
                File.ReadAllBytes(this.KeyFilePath);

            this.Parse(data);
        }

        public clsChitinKey(byte[] data)
            : this()
        {
            this.Parse(data);
        }

        public clsChitinKey(Stream stream)
            : this()
        {
            if (stream == null)
            {
                throw new ArgumentNullException("stream");
            }

            if (!stream.CanRead)
            {
                throw new ArgumentException(
                    "The supplied stream must be readable.",
                    "stream");
            }

            using (MemoryStream buffer =
                new MemoryStream())
            {
                stream.CopyTo(buffer);

                this.Parse(buffer.ToArray());
            }
        }

        #endregion

        #region KEY File Parsing

        private void Parse(byte[] data)
        {
            if (data == null)
            {
                throw new ArgumentNullException("data");
            }

            if (data.Length < HeaderSize)
            {
                throw new InvalidDataException(
                    "The KEY file header is incomplete.");
            }

            this.Llength = data.LongLength;

            this.Lsum = 0L;

            for (int i = 0; i < data.Length; i++)
            {
                this.Lsum += data[i];
            }

            using (MemoryStream stream =
                new MemoryStream(data, false))
            {
                using (BinaryReader reader =
                    new BinaryReader(
                        stream,
                        Encoding.ASCII))
                {
                    this.ReadHeader(reader);

                    this.ReadBifTable(reader, stream);

                    this.ReadKeyTable(reader);
                }
            }
        }

        private void ReadHeader(BinaryReader reader)
        {
            reader.BaseStream.Seek(
                0L,
                SeekOrigin.Begin);

            string signature = Encoding.ASCII.GetString(
                reader.ReadBytes(4));

            string version = Encoding.ASCII.GetString(
                reader.ReadBytes(4));

            if (signature != "KEY ")
            {
                throw new InvalidDataException(
                    "The resource is not a valid KEY file.");
            }

            if (version != "V1  ")
            {
                throw new InvalidDataException(
                    "Unsupported KEY file version: " +
                    version);
            }

            this.BIFCount =
                reader.ReadInt32();

            this.KeyCount =
                reader.ReadInt32();

            this.FileTableOff =
                reader.ReadInt32();

            this.KeyTableOff =
                reader.ReadInt32();

            if (this.BIFCount < 0 ||
                this.KeyCount < 0)
            {
                throw new InvalidDataException(
                    "The KEY file contains invalid entry counts.");
            }

            if (this.BIFCount > 4096)
            {
                throw new InvalidDataException(
                    "The KEY file exceeds the supported " +
                    "BIF archive index range.");
            }

            this.ValidateTable(
                this.FileTableOff,
                this.BIFCount,
                FileEntrySize,
                reader.BaseStream.Length,
                "BIF");

            this.ValidateTable(
                this.KeyTableOff,
                this.KeyCount,
                KeyEntrySize,
                reader.BaseStream.Length,
                "Resource");
        }

        private void ValidateTable(
            int offset,
            int count,
            int entrySize,
            long fileLength,
            string tableName)
        {
            long tableEnd =
                (long)offset +
                ((long)count * entrySize);

            if (offset < HeaderSize ||
                offset > fileLength ||
                tableEnd > fileLength)
            {
                throw new InvalidDataException(
                    tableName +
                    " table exceeds the KEY file boundary.");
            }
        }

        private void ReadBifTable(
            BinaryReader reader,
            MemoryStream stream)
        {
            this.BiffList =
                new BIFFEntry[this.BIFCount];

            for (int i = 0; i < this.BIFCount; i++)
            {
                int entryOffset = checked(
                    this.FileTableOff +
                    (FileEntrySize * i));

                BIFFEntry entry = new BIFFEntry(
                    i,
                    stream,
                    entryOffset);

                this.BiffList[i] = entry;

                string archiveName = entry.BIFname;

                string archivePath =
                    NormalizeArchivePath(entry.filename);

                if (!this.BiffListInfo.ContainsKey(
                    archiveName))
                {
                    this.BiffListInfo.Add(
                        archiveName,
                        entry);
                }
                else
                {
                    this.m_Warnings.Add(
                        "Duplicate BIF archive name: " +
                        archiveName);
                }

                if (!this.htBIF.ContainsKey(
                    archivePath))
                {
                    this.htBIF.Add(
                        archivePath,
                        entry.filelength);
                }
                else
                {
                    this.m_Warnings.Add(
                        "Duplicate BIF archive path: " +
                        archivePath);
                }
            }
        }

        private void ReadKeyTable(BinaryReader reader)
        {
            this.m_ResourceKeys.Capacity =
                this.KeyCount;

            for (int i = 0; i < this.KeyCount; i++)
            {
                long entryOffset =
                    (long)this.KeyTableOff +
                    ((long)i * KeyEntrySize);

                reader.BaseStream.Seek(
                    entryOffset,
                    SeekOrigin.Begin);

                string resourceReference =
                    ReadResourceReference(reader);

                int resourceType =
                    reader.ReadUInt16();

                int resourceID =
                    reader.ReadInt32();

                int bifIndex =
                    GetBifIndex(resourceID);

                if (bifIndex >= this.BIFCount)
                {
                    throw new InvalidDataException(
                        "Resource '" +
                        resourceReference +
                        "' references an invalid BIF archive.");
                }

                ResourceKeyRecord record =
                    new ResourceKeyRecord(
                        resourceReference,
                        resourceType,
                        resourceID);

                this.m_ResourceKeys.Add(record);

                string lookupKey =
                    CreateLookupKey(
                        resourceReference,
                        resourceType);

                if (!this.m_ResourceLookup.ContainsKey(
                    lookupKey))
                {
                    this.m_ResourceLookup.Add(
                        lookupKey,
                        resourceID);
                }
                else
                {
                    this.m_Warnings.Add(
                        "Duplicate resource reference: " +
                        resourceReference +
                        " (Type " +
                        resourceType.ToString() +
                        ")");
                }
            }
        }

        private static string ReadResourceReference(
            BinaryReader reader)
        {
            byte[] data =
                reader.ReadBytes(ResRefSize);

            if (data.Length != ResRefSize)
            {
                throw new EndOfStreamException(
                    "Incomplete KEY resource reference.");
            }

            int length =
                Array.IndexOf(data, (byte)0);

            if (length < 0)
            {
                length = data.Length;
            }

            return Encoding.ASCII.GetString(
                data,
                0,
                length);
        }

        #endregion

        #region Resource ID Management

        public static int GetBifIndex(int resourceID)
        {
            return (int)(
                unchecked((uint)resourceID) >>
                BifIndexShift);
        }

        public static int GetResourceIndex(
            int resourceID)
        {
            return (int)(
                unchecked((uint)resourceID) &
                ResourceIndexMask);
        }

        public static int CreateResourceID(
            int bifIndex,
            int resourceIndex)
        {
            if (bifIndex < 0 ||
                bifIndex > 4095)
            {
                throw new ArgumentOutOfRangeException(
                    "bifIndex");
            }

            if (resourceIndex < 0 ||
                resourceIndex > ResourceIndexMask)
            {
                throw new ArgumentOutOfRangeException(
                    "resourceIndex");
            }

            uint resourceID =
                ((uint)bifIndex << BifIndexShift) |
                (uint)resourceIndex;

            return unchecked((int)resourceID);
        }

        private static string CreateLookupKey(
            string resourceReference,
            int resourceType)
        {
            return resourceReference +
                   ":" +
                   resourceType.ToString(
                       System.Globalization.CultureInfo
                           .InvariantCulture);
        }

        #endregion

        #region BIF Archive Access

        public int FindBifIndex(string BifName)
        {
            if (string.IsNullOrWhiteSpace(BifName))
            {
                return -1;
            }

            string requestedName =
                NormalizeArchiveName(BifName);

            for (int i = 0;
                i < this.BiffList.Length;
                i++)
            {
                string archiveName =
                    NormalizeArchiveName(
                        this.BiffList[i].BIFname);

                if (string.Equals(
                    archiveName,
                    requestedName,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return i;
                }
            }

            return -1;
        }

        public BIFFEntry GetBifEntry(int bifIndex)
        {
            if (bifIndex < 0 ||
                bifIndex >= this.BiffList.Length)
            {
                throw new ArgumentOutOfRangeException(
                    "bifIndex");
            }

            return this.BiffList[bifIndex];
        }

        public BIFFEntry GetBifEntry(string BifName)
        {
            int index =
                this.FindBifIndex(BifName);

            if (index < 0)
            {
                return null;
            }

            return this.BiffList[index];
        }

        public BIFFEntry GetBifEntryForResource(
            int resourceID)
        {
            return this.GetBifEntry(
                GetBifIndex(resourceID));
        }

        public Hashtable GetBIFFileHash(
            string BifName)
        {
            int bifIndex =
                this.FindBifIndex(BifName);

            if (bifIndex < 0)
            {
                return null;
            }

            Hashtable resources = new Hashtable(
                StringComparer.OrdinalIgnoreCase);

            foreach (ResourceKeyRecord record
                in this.m_ResourceKeys)
            {
                if (GetBifIndex(record.ResourceID) !=
                    bifIndex)
                {
                    continue;
                }

                string extension =
                    ResourceTypeRegistry.GetExtension(
                        record.ResourceType);

                string filename =
                    record.ResourceReference +
                    "." +
                    extension;

                if (!resources.ContainsKey(filename))
                {
                    resources.Add(
                        filename,
                        GetResourceIndex(
                            record.ResourceID));
                }
            }

            return resources;
        }

        #endregion

        #region Resource Lookup

        public int FindResIDForResRef(
            string ResRef,
            int ResType)
        {
            int resourceID;

            if (this.TryFindResourceID(
                ResRef,
                ResType,
                out resourceID))
            {
                return resourceID;
            }

            return -1;
        }

        public bool TryFindResourceID(
            string ResRef,
            int ResType,
            out int resourceID)
        {
            resourceID = -1;

            if (string.IsNullOrWhiteSpace(ResRef))
            {
                return false;
            }

            if (ResType < 0 ||
                ResType > ushort.MaxValue)
            {
                return false;
            }

            string lookupKey =
                CreateLookupKey(
                    ResRef,
                    ResType);

            int result;

            if (this.m_ResourceLookup.TryGetValue(
                lookupKey,
                out result))
            {
                resourceID = result;

                return true;
            }

            return false;
        }

        public bool ResourceExists(
            string ResRef,
            int ResType)
        {
            int resourceID;

            return this.TryFindResourceID(
                ResRef,
                ResType,
                out resourceID);
        }

        public ArrayList GetKeysforResourceType(
            short ResType)
        {
            ArrayList entries = new ArrayList();

            int resourceType =
                unchecked((ushort)ResType);

            foreach (ResourceKeyRecord record
                in this.m_ResourceKeys)
            {
                if (record.ResourceType != resourceType)
                {
                    continue;
                }

                entries.Add(
                    new KeyEntry(
                        record.ResourceReference,
                        ResType,
                        record.ResourceID));
            }

            return entries;
        }

        public List<KeyEntry> GetKeysForResourceType(
            int ResType)
        {
            if (ResType < 0 ||
                ResType > ushort.MaxValue)
            {
                throw new ArgumentOutOfRangeException(
                    "ResType");
            }

            List<KeyEntry> entries =
                new List<KeyEntry>();

            foreach (ResourceKeyRecord record
                in this.m_ResourceKeys)
            {
                if (record.ResourceType != ResType)
                {
                    continue;
                }

                entries.Add(
                    new KeyEntry(
                        record.ResourceReference,
                        unchecked((short)ResType),
                        record.ResourceID));
            }

            return entries;
        }

        #endregion

        #region Archive Path Management

        private static string NormalizeArchivePath(
            string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                return string.Empty;
            }

            return path.Replace('/', '\\');
        }

        private static string NormalizeArchiveName(
            string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return string.Empty;
            }

            name = NormalizeArchivePath(name);

            int separatorIndex =
                name.LastIndexOf('\\');

            if (separatorIndex >= 0)
            {
                name = name.Substring(
                    separatorIndex + 1);
            }

            if (name.EndsWith(
                ".bif",
                StringComparison.OrdinalIgnoreCase))
            {
                name = name.Substring(
                    0,
                    name.Length - 4);
            }

            return name;
        }

        #endregion

        #region Installation Validation

        private bool ValidateBifSize(
            string filename,
            params long[] validSizes)
        {
            filename =
                NormalizeArchivePath(filename);

            if (!this.htBIF.ContainsKey(filename))
            {
                return false;
            }

            long actualSize =
                Convert.ToInt64(
                    this.htBIF[filename]);

            for (int i = 0;
                i < validSizes.Length;
                i++)
            {
                if (actualSize == validSizes[i])
                {
                    return true;
                }
            }

            return false;
        }

        public bool IsValid(int index)
        {
            switch (index)
            {
                case 0:

                    return this.ValidateKotor1();

                case 1:

                    return this.ValidateKotor2();

                default:

                    return false;
            }
        }

        private bool ValidateKotor1()
        {
            return
                this.ValidateBifSize(
                    @"data\2da.bif", 431840) &&

                this.ValidateBifSize(
                    @"data\gui.bif", 1621224) &&

                this.ValidateBifSize(
                    @"data\items.bif", 16362316) &&

                this.ValidateBifSize(
                    @"data\layouts.bif", 141915) &&

                this.ValidateBifSize(
                    @"data\legacy.bif", 196688) &&

                this.ValidateBifSize(
                    @"data\lightmaps.bif", 3811348) &&

                this.ValidateBifSize(
                    @"data\lightmaps10.bif", 4945347) &&

                this.ValidateBifSize(
                    @"data\lightmaps11.bif", 6972364) &&

                this.ValidateBifSize(
                    @"data\lightmaps12.bif", 5192454) &&

                this.ValidateBifSize(
                    @"data\lightmaps13.bif", 23308504) &&

                this.ValidateBifSize(
                    @"data\lightmaps2.bif", 2177180) &&

                this.ValidateBifSize(
                    @"data\lightmaps3.bif", 3630567) &&

                this.ValidateBifSize(
                    @"data\lightmaps4.bif", 19326133) &&

                this.ValidateBifSize(
                    @"data\lightmaps5.bif", 9694141) &&

                this.ValidateBifSize(
                    @"data\lightmaps6.bif", 12061343) &&

                this.ValidateBifSize(
                    @"data\lightmaps7.bif", 7490884) &&

                this.ValidateBifSize(
                    @"data\lightmaps8.bif", 11259740) &&

                this.ValidateBifSize(
                    @"data\lightmaps9.bif", 4121097) &&

                this.ValidateBifSize(
                    @"data\models.bif", 954052730) &&

                this.ValidateBifSize(
                    @"data\party.bif", 6862196) &&

                this.ValidateBifSize(
                    @"data\player.bif", 15791965) &&

                this.ValidateBifSize(
                    @"data\scripts.bif", 4723499) &&

                this.ValidateBifSize(
                    @"data\sounds.bif", 194679056) &&

                this.ValidateBifSize(
                    @"data\templates.bif", 6259440) &&

                this.ValidateBifSize(
                    @"data\_newbif.bif", 77337) &&

                this.ValidateBifSize(
                    @"data\textures.bif", 920772);
        }

        private bool ValidateKotor2()
        {
            return
                this.ValidateBifSize(
                    @"data\2da.bif", 908682) &&

                this.ValidateBifSize(
                    @"data\dialogs.bif",
                    12059157,
                    12061533) &&

                this.ValidateBifSize(
                    @"data\templates.bif", 4255689) &&

                this.ValidateBifSize(
                    @"data\lightmaps.bif", 91195876) &&

                this.ValidateBifSize(
                    @"data\models.bif", 866238402) &&

                this.ValidateBifSize(
                    @"data\textures.bif", 592529) &&

                this.ValidateBifSize(
                    @"data\gui.bif", 3163669) &&

                this.ValidateBifSize(
                    @"data\layouts.bif", 153782) &&

                this.ValidateBifSize(
                    @"data\legacy.bif", 196688) &&

                this.ValidateBifSize(
                    @"data\scripts.bif",
                    5412777,
                    5415098) &&

                this.ValidateBifSize(
                    @"data\sounds.bif", 259696688);
        }

        #endregion

        #region Internal Resource Record

        private sealed class ResourceKeyRecord
        {
            public readonly string ResourceReference;

            public readonly int ResourceType;

            public readonly int ResourceID;

            public ResourceKeyRecord(
                string resourceReference,
                int resourceType,
                int resourceID)
            {
                this.ResourceReference =
                    resourceReference;

                this.ResourceType =
                    resourceType;

                this.ResourceID =
                    resourceID;
            }
        }

        #endregion
    }
}
