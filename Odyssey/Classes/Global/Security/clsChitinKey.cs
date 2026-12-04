// Odyssey SDK: clsChitinKey.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.IO;
using System.Text;
using System.Collections;
using System.Collections.Generic;
using Odyssey.Classes.Global.Shared;
using Odyssey.Classes.Systems.FileFormats;

namespace Odyssey.Classes.Global.Security
{
    /// <summary>Provides chitin key functionality in the Odyssey.Classes.Global.Security namespace.</summary>
    public class clsChitinKey
    {
        #region Constants

        /// <summary>Stores the header size.</summary>
        private const int HeaderSize = 64;

        /// <summary>Stores the file entry size.</summary>
        private const int FileEntrySize = 12;

        /// <summary>Stores the key entry size.</summary>
        private const int KeyEntrySize = 22;

        /// <summary>Stores the res ref size.</summary>
        private const int ResRefSize = 16;

        /// <summary>Stores the resource index mask.</summary>
        private const uint ResourceIndexMask = 0x000FFFFF;

        /// <summary>Stores the bif index shift.</summary>
        private const int BifIndexShift = 20;

        #endregion

        #region Fields

        /// <summary>Stores the bif count.</summary>
        private int BIFCount;

        /// <summary>Stores the key count.</summary>
        private int KeyCount;

        /// <summary>Stores the file table off.</summary>
        private int FileTableOff;

        /// <summary>Stores the key table off.</summary>
        private int KeyTableOff;

        /// <summary>Stores the ht bif.</summary>
        private readonly Hashtable htBIF;

        /// <summary>Stores the resource keys.</summary>
        private readonly List<ResourceKeyRecord> m_ResourceKeys;

        /// <summary>Stores the resource lookup.</summary>
        private readonly Dictionary<string, int>
            m_ResourceLookup;

        /// <summary>Stores the warnings.</summary>
        private readonly List<string> m_Warnings;

        /// <summary>Stores the lsum.</summary>
        public long Lsum;

        /// <summary>Stores the llength.</summary>
        public long Llength;

        /// <summary>Stores the biff list.</summary>
        public BIFFEntry[] BiffList;

        /// <summary>Stores the biff list info.</summary>
        public Hashtable BiffListInfo;

        #endregion

        #region Properties

        /// <summary>Gets the key file path.</summary>
        public string KeyFilePath { get; private set; }

        /// <summary>Gets the archive count.</summary>
        public int ArchiveCount
        {
            get
            {
                return this.BIFCount;
            }
        }

        /// <summary>Gets the resource count.</summary>
        public int ResourceCount
        {
            get
            {
                return this.KeyCount;
            }
        }

        /// <summary>Gets the warnings.</summary>
        public IList<string> Warnings
        {
            get
            {
                return this.m_Warnings.AsReadOnly();
            }
        }

        /// <summary>Gets whether this object has warnings.</summary>
        public bool HasWarnings
        {
            get
            {
                return this.m_Warnings.Count > 0;
            }
        }

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>clsChitinKey</c>.</summary>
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

        /// <summary>Initializes a new instance of <c>clsChitinKey</c>.</summary>
        /// <param name="KeyPath">The key path value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: A chitin.key file path must be specified..</exception>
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

        /// <summary>Initializes a new instance of <c>clsChitinKey</c>.</summary>
        /// <param name="data">The data bytes.</param>
        public clsChitinKey(byte[] data)
            : this()
        {
            this.Parse(data);
        }

        /// <summary>Initializes a new instance of <c>clsChitinKey</c>.</summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: stream.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: The supplied stream must be readable..</exception>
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

        /// <summary>Parses the current object.</summary>
        /// <param name="data">The data bytes.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: data.</exception>
        /// <exception cref="InvalidDataException">An explicit check fails: The KEY file header is incomplete..</exception>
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

        /// <summary>Reads header.</summary>
        /// <param name="reader">The reader used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <exception cref="InvalidDataException">An explicit check fails: The resource is not a valid KEY file.; The KEY file contains invalid entry counts..</exception>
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

        /// <summary>Validates table.</summary>
        /// <param name="offset">The offset value.</param>
        /// <param name="count">The count value.</param>
        /// <param name="entrySize">The entry size value.</param>
        /// <param name="fileLength">The file length value.</param>
        /// <param name="tableName">The table name value.</param>
        /// <exception cref="InvalidDataException">An explicit validation or operation check in this member fails.</exception>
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

        /// <summary>Reads bif table.</summary>
        /// <param name="reader">The reader used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="stream">The stream value.</param>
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

        /// <summary>Reads key table.</summary>
        /// <param name="reader">The reader used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <exception cref="InvalidDataException">An explicit validation or operation check in this member fails.</exception>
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

        /// <summary>Reads resource reference.</summary>
        /// <param name="reader">The reader used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <returns>The value of <c>Encoding.ASCII.GetString( data, 0, length)</c>.</returns>
        /// <exception cref="EndOfStreamException">An explicit check fails: Incomplete KEY resource reference..</exception>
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

        /// <summary>Gets bif index.</summary>
        /// <param name="resourceID">The resource id value.</param>
        /// <returns>The value of <c>(int)( unchecked((uint)resourceID) &gt;&gt; BifIndexShift)</c>.</returns>
        public static int GetBifIndex(int resourceID)
        {
            return (int)(
                unchecked((uint)resourceID) >>
                BifIndexShift);
        }

        /// <summary>Gets resource index.</summary>
        /// <param name="resourceID">The resource id value.</param>
        /// <returns>The value of <c>(int)( unchecked((uint)resourceID) &amp; ResourceIndexMask)</c>.</returns>
        public static int GetResourceIndex(
            int resourceID)
        {
            return (int)(
                unchecked((uint)resourceID) &
                ResourceIndexMask);
        }

        /// <summary>Creates resource id.</summary>
        /// <param name="bifIndex">The bif index value.</param>
        /// <param name="resourceIndex">The resource index value.</param>
        /// <returns>The value of <c>unchecked((int)resourceID)</c>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: bifIndex; resourceIndex.</exception>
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

        /// <summary>Creates lookup key.</summary>
        /// <param name="resourceReference">The resource reference value.</param>
        /// <param name="resourceType">The resource type value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Finds bif index.</summary>
        /// <param name="BifName">The bif name value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Gets bif entry.</summary>
        /// <param name="bifIndex">The bif index value.</param>
        /// <returns>The value of <c>this.BiffList[bifIndex]</c>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: bifIndex.</exception>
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

        /// <summary>Gets bif entry.</summary>
        /// <param name="BifName">The bif name value.</param>
        /// <returns>The resulting <c>BIFFEntry</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Gets bif entry for resource.</summary>
        /// <param name="resourceID">The resource id value.</param>
        /// <returns>The value of <c>this.GetBifEntry( GetBifIndex(resourceID))</c>.</returns>
        public BIFFEntry GetBifEntryForResource(
            int resourceID)
        {
            return this.GetBifEntry(
                GetBifIndex(resourceID));
        }

        /// <summary>Gets bif file hash.</summary>
        /// <param name="BifName">The bif name value.</param>
        /// <returns>The resulting <c>Hashtable</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Finds res id for res ref.</summary>
        /// <param name="ResRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="ResType">The res type value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Attempts to find resource id.</summary>
        /// <param name="ResRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="ResType">The res type value.</param>
        /// <param name="resourceID">Receives resource id when the operation returns; inspect the result before using this value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Performs the resource exists operation.</summary>
        /// <param name="ResRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="ResType">The res type value.</param>
        /// <returns>The value of <c>this.TryFindResourceID( ResRef, ResType, out resourceID)</c>.</returns>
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

        /// <summary>Gets keysfor resource type.</summary>
        /// <param name="ResType">The res type value.</param>
        /// <returns>The value of <c>entries</c>.</returns>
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

        /// <summary>Gets keys for resource type.</summary>
        /// <param name="ResType">The res type value.</param>
        /// <returns>The value of <c>entries</c>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: ResType.</exception>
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

        /// <summary>Normalizes archive path.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static string NormalizeArchivePath(
            string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                return string.Empty;
            }

            return path.Replace('/', '\\');
        }

        /// <summary>Normalizes archive name.</summary>
        /// <param name="name">The name value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Validates bif size.</summary>
        /// <param name="filename">The file-system path used by this operation.</param>
        /// <param name="validSizes">The valid sizes value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Evaluates the IsValid predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Validates kotor1.</summary>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Validates kotor2.</summary>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Provides resource key record functionality in the Odyssey.Classes.Global.Security namespace.</summary>
        private sealed class ResourceKeyRecord
        {
            /// <summary>Stores the resource reference.</summary>
            public readonly string ResourceReference;

            /// <summary>Stores the resource type.</summary>
            public readonly int ResourceType;

            /// <summary>Stores the resource id.</summary>
            public readonly int ResourceID;

            /// <summary>Initializes a new instance of <c>ResourceKeyRecord</c>.</summary>
            /// <param name="resourceReference">The resource reference value.</param>
            /// <param name="resourceType">The resource type value.</param>
            /// <param name="resourceID">The resource id value.</param>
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
