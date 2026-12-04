using System;
using System.IO;
using System.Text;
using System.Collections;
using System.Collections.Generic;
using Odyssey.Classes.Global.Shared;

namespace Odyssey.Classes.Systems.FileFormats
{

    // ERF (Encapsulated Resource File)
    // Copyright (C) 2026. LordVaderCW. BioWare, Inc. (RIP)
    //
    // Defects in Previous VB Code
    //
    // 1. ERFLocalizedString assigns _LanguageID to itself rather than the supplied constructor argument.
    // 2. FindIndexForResRef() defaults to zero when a resource cannot be found, potentially extracting an entirely unrelated resource.
    // 3. The archive reader reads 16 bytes per resource table entry, although the actual entry occupies 8 bytes.
    // 4. The reader does not properly use OffsetResList when locating the resource table.
    // 5. The writer's resource type and reserved fields can produce incorrectly sized key entries. Each key entry must occupy exactly 24 bytes.
    // 6. The reader assumes resource table order matches key table order rather than resolving entries using their resource IDs.
    // 7. Resource identification still depends on frmMain, which we can now replace with ResourceTypeRegistry.
    //
    //
    // Fixes during C# Creation. 
    //
    // Note fixes here. 
    //
    // {Date} / {Time}
    //
    //
    // End.


    public class clsERF : IDisposable
    {
        #region Constants

        private const int HeaderSize = 160;
        private const int KeyEntrySize = 24;
        private const int ResourceEntrySize = 8;
        private const int ResRefSize = 16;
        private const int BufferSize = 200000;

        private const string ExpectedVersion = "V1.0";

        private static readonly Encoding ResourceEncoding =
            Encoding.ASCII;

        #endregion

        #region Public Fields

        public int EntryCount;

        public int OffKeyList;

        public int OffsetResList;

        public ArrayList KeyEntryList;

        #endregion

        #region Private Fields

        private Stream fstream;

        private bool m_OwnsStream;

        private bool m_Disposed;

        private readonly object m_SyncRoot =
            new object();

        #endregion

        #region Properties

        public string FileType
        {
            get;
            private set;
        }

        public string Version
        {
            get;
            private set;
        }

        public string FilePath
        {
            get;
            private set;
        }

        public int LanguageCount
        {
            get;
            private set;
        }

        public int LocalizedStringSize
        {
            get;
            private set;
        }

        public int OffsetLocalizedString
        {
            get;
            private set;
        }

        public int BuildYear
        {
            get;
            private set;
        }

        public int BuildDay
        {
            get;
            private set;
        }

        [CLSCompliant(false)]
        public uint DescriptionStrRef
        {
            get;
            private set;
        }

        public ERFLocalizedString[] LocalizedStrings
        {
            get;
            private set;
        }

        public bool IsOpen
        {
            get
            {
                return !this.m_Disposed &&
                       this.fstream != null;
            }
        }

        public long ArchiveLength
        {
            get
            {
                lock (this.m_SyncRoot)
                {
                    this.EnsureOpen();

                    return this.fstream.Length;
                }
            }
        }

        #endregion

        #region Constructors

        public clsERF()
        {
            this.Initialize();
        }

        public clsERF(FileStream fs)
            : this()
        {
            this.Open(fs, false);
        }

        public clsERF(Stream stream)
            : this()
        {
            this.Open(stream, false);
        }

        public clsERF(
            Stream stream,
            bool ownsStream)
            : this()
        {
            this.Open(stream, ownsStream);
        }

        public clsERF(string filepath)
            : this()
        {
            this.Open(filepath);
        }

        public clsERF(byte[] data)
            : this()
        {
            this.Open(data);
        }

        [CLSCompliant(false)]
        public clsERF(
            string outputFilePath,
            string FileType,
            uint DescriptionStrRef,
            ERFLocalizedString[] ERFLocalizedStringList,
            string[] inputFileList)
            : this()
        {
            CreateArchive(
                outputFilePath,
                FileType,
                DescriptionStrRef,
                ERFLocalizedStringList,
                inputFileList);

            this.Open(outputFilePath);
        }

        #endregion

        #region Initialization

        private void Initialize()
        {
            this.EntryCount = 0;

            this.OffKeyList = 0;

            this.OffsetResList = 0;

            this.LanguageCount = 0;

            this.LocalizedStringSize = 0;

            this.OffsetLocalizedString = 0;

            this.BuildYear = 0;

            this.BuildDay = 0;

            this.DescriptionStrRef = uint.MaxValue;

            this.FileType = string.Empty;

            this.Version = string.Empty;

            this.FilePath = null;

            this.KeyEntryList = new ArrayList();

            this.LocalizedStrings =
                new ERFLocalizedString[0];
        }

        #endregion

        #region Archive Opening

        public void Open(string filepath)
        {
            this.ThrowIfDisposed();

            if (string.IsNullOrWhiteSpace(filepath))
            {
                throw new ArgumentException(
                    "An ERF archive path must be specified.",
                    "filepath");
            }

            string fullPath =
                Path.GetFullPath(filepath);

            FileStream stream = new FileStream(
                fullPath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read,
                BufferSize);

            try
            {
                this.Open(stream, true);

                this.FilePath = fullPath;
            }
            catch
            {
                stream.Dispose();

                throw;
            }
        }

        public void Open(byte[] data)
        {
            this.ThrowIfDisposed();

            if (data == null)
            {
                throw new ArgumentNullException("data");
            }

            MemoryStream stream =
                new MemoryStream(data, false);

            try
            {
                this.Open(stream, true);
            }
            catch
            {
                stream.Dispose();

                throw;
            }
        }

        public void Open(
            Stream stream,
            bool ownsStream)
        {
            lock (this.m_SyncRoot)
            {
                this.ThrowIfDisposed();

                if (stream == null)
                {
                    throw new ArgumentNullException(
                        "stream");
                }

                if (!stream.CanRead ||
                    !stream.CanSeek)
                {
                    throw new ArgumentException(
                        "The archive stream must support " +
                        "reading and seeking.",
                        "stream");
                }

                if (Object.ReferenceEquals(
                    this.fstream,
                    stream))
                {
                    throw new InvalidOperationException(
                        "The supplied stream is already open.");
                }

                this.CloseArchive();

                this.fstream = stream;

                this.m_OwnsStream = ownsStream;

                try
                {
                    this.ReadArchive();
                }
                catch
                {
                    this.CloseArchive();

                    throw;
                }
            }
        }

        #endregion

        #region Archive Reading

        private void ReadArchive()
        {
            if (this.fstream.Length < HeaderSize)
            {
                throw new InvalidDataException(
                    "The ERF archive header is incomplete.");
            }

            this.fstream.Position = 0L;

            this.ReadHeader();

            this.ReadLocalizedStrings();

            this.ReadResourceTables();
        }

        private void ReadHeader()
        {
            byte[] header =
                ReadExactBytes(
                    this.fstream,
                    HeaderSize);

            this.FileType =
                ResourceEncoding.GetString(
                    header,
                    0,
                    4).TrimEnd();

            this.Version =
                ResourceEncoding.GetString(
                    header,
                    4,
                    4);

            if (!IsSupportedFileType(this.FileType))
            {
                throw new InvalidDataException(
                    "Unsupported ERF archive type: " +
                    this.FileType);
            }

            if (this.Version != ExpectedVersion)
            {
                throw new InvalidDataException(
                    "Unsupported ERF archive version: " +
                    this.Version);
            }

            this.LanguageCount =
                ReadInt32(header, 8);

            this.LocalizedStringSize =
                ReadInt32(header, 12);

            this.EntryCount =
                ReadInt32(header, 16);

            this.OffsetLocalizedString =
                ReadInt32(header, 20);

            this.OffKeyList =
                ReadInt32(header, 24);

            this.OffsetResList =
                ReadInt32(header, 28);

            this.BuildYear =
                ReadInt32(header, 32);

            this.BuildDay =
                ReadInt32(header, 36);

            this.DescriptionStrRef =
                unchecked((uint)ReadInt32(header, 40));

            if (this.LanguageCount < 0 ||
                this.LocalizedStringSize < 0 ||
                this.EntryCount < 0)
            {
                throw new InvalidDataException(
                    "The ERF header contains invalid counts.");
            }

            ValidateSection(
                this.fstream,
                this.OffsetLocalizedString,
                this.LocalizedStringSize,
                "Localized strings");

            ValidateSection(
                this.fstream,
                this.OffKeyList,
                (long)this.EntryCount * KeyEntrySize,
                "Key table");

            ValidateSection(
                this.fstream,
                this.OffsetResList,
                (long)this.EntryCount * ResourceEntrySize,
                "Resource table");

            if ((long)this.LanguageCount * 8 >
                this.LocalizedStringSize)
            {
                throw new InvalidDataException(
                    "The localized string count is invalid.");
            }
        }

        private void ReadLocalizedStrings()
        {
            this.LocalizedStrings =
                new ERFLocalizedString[
                    this.LanguageCount];

            if (this.LanguageCount == 0)
            {
                return;
            }

            this.fstream.Position =
                this.OffsetLocalizedString;

            long sectionEnd =
                (long)this.OffsetLocalizedString +
                this.LocalizedStringSize;

            bool hasTerminator =
                UsesLegacyStringTerminator(
                    this.FileType);

            for (int i = 0;
                i < this.LanguageCount;
                i++)
            {
                if (sectionEnd -
                    this.fstream.Position < 8)
                {
                    throw new InvalidDataException(
                        "A localized string header " +
                        "is incomplete.");
                }

                byte[] entryHeader =
                    ReadExactBytes(
                        this.fstream,
                        8);

                int languageID =
                    ReadInt32(entryHeader, 0);

                int stringSize =
                    ReadInt32(entryHeader, 4);

                if (stringSize < 0 ||
                    (long)stringSize >
                    sectionEnd - this.fstream.Position)
                {
                    throw new InvalidDataException(
                        "A localized string exceeds " +
                        "its section boundary.");
                }

                byte[] stringData =
                    ReadExactBytes(
                        this.fstream,
                        stringSize);

                string text =
                    ResourceEncoding.GetString(
                        stringData).TrimEnd('\0');

                // Preserve the original KOTOR Tool
                // ERF/HAK terminator convention.

                if (hasTerminator &&
                    this.fstream.Position < sectionEnd &&
                    (stringData.Length == 0 ||
                     stringData[stringData.Length - 1] != 0))
                {
                    int nextByte =
                        this.fstream.ReadByte();

                    if (nextByte != 0)
                    {
                        this.fstream.Position--;
                    }
                }

                this.LocalizedStrings[i] =
                    new ERFLocalizedString(
                        languageID,
                        text);
            }
        }

        private void ReadResourceTables()
        {
            this.KeyEntryList =
                new ArrayList(this.EntryCount);

            int[] resourceOffsets =
                new int[this.EntryCount];

            int[] resourceLengths =
                new int[this.EntryCount];

            this.fstream.Position =
                this.OffsetResList;

            for (int i = 0;
                i < this.EntryCount;
                i++)
            {
                byte[] resourceData =
                    ReadExactBytes(
                        this.fstream,
                        ResourceEntrySize);

                resourceOffsets[i] =
                    ReadInt32(resourceData, 0);

                resourceLengths[i] =
                    ReadInt32(resourceData, 4);

                ValidateSection(
                    this.fstream,
                    resourceOffsets[i],
                    resourceLengths[i],
                    "Resource data");
            }

            this.fstream.Position =
                this.OffKeyList;

            for (int i = 0;
                i < this.EntryCount;
                i++)
            {
                byte[] keyData =
                    ReadExactBytes(
                        this.fstream,
                        KeyEntrySize);

                string resourceName =
                    ReadResourceName(keyData);

                int resourceID =
                    ReadInt32(keyData, 16);

                short resourceType =
                    unchecked((short)
                        ReadUInt16(keyData, 20));

                if (resourceID < 0 ||
                    resourceID >= this.EntryCount)
                {
                    throw new InvalidDataException(
                        "An ERF key references an " +
                        "invalid resource ID.");
                }

                ERFKeyEntry entry =
                    new ERFKeyEntry(
                        resourceName,
                        resourceType,
                        resourceID,
                        resourceOffsets[resourceID],
                        resourceLengths[resourceID],
                        i);

                this.KeyEntryList.Add(entry);
            }
        }

        #endregion

        #region Resource Lookup

        public int FindIndexForResRef(
            string ResRef,
            int ResType)
        {
            lock (this.m_SyncRoot)
            {
                this.EnsureOpen();

                if (string.IsNullOrEmpty(ResRef))
                {
                    return -1;
                }

                for (int i = 0;
                    i < this.KeyEntryList.Count;
                    i++)
                {
                    ERFKeyEntry entry =
                        (ERFKeyEntry)this.KeyEntryList[i];

                    if (string.Equals(
                            entry._ResourceName,
                            ResRef,
                            StringComparison.OrdinalIgnoreCase) &&
                        entry.ResourceTypeID == ResType)
                    {
                        return i;
                    }
                }

                return -1;
            }
        }

        public int FindIndexForResRef(
            string ResRef,
            string extension)
        {
            int resourceType =
                ResourceTypeRegistry.GetResourceType(
                    extension);

            if (resourceType < 0)
            {
                return -1;
            }

            return this.FindIndexForResRef(
                ResRef,
                resourceType);
        }

        public bool ResourceExists(
            string resourceName,
            int resourceType)
        {
            return this.FindIndexForResRef(
                resourceName,
                resourceType) >= 0;
        }

        public bool ResourceExists(
            string resourceName,
            string extension)
        {
            return this.FindIndexForResRef(
                resourceName,
                extension) >= 0;
        }

        public ERFKeyEntry GetResourceInfo(int index)
        {
            lock (this.m_SyncRoot)
            {
                this.EnsureOpen();

                if (index < 0 ||
                    index >= this.KeyEntryList.Count)
                {
                    throw new ArgumentOutOfRangeException(
                        "index");
                }

                return (ERFKeyEntry)
                    this.KeyEntryList[index];
            }
        }

        public ERFKeyEntry GetResourceInfo(
            string resourceName,
            int resourceType)
        {
            lock (this.m_SyncRoot)
            {
                int index =
                    this.FindIndexForResRef(
                        resourceName,
                        resourceType);

                return index >= 0
                    ? this.GetResourceInfo(index)
                    : null;
            }
        }

        public ERFKeyEntry[] GetResourceInfoList()
        {
            lock (this.m_SyncRoot)
            {
                this.EnsureOpen();

                return (ERFKeyEntry[])
                    this.KeyEntryList.ToArray(
                        typeof(ERFKeyEntry));
            }
        }

        public List<ERFKeyEntry> GetResourcesByType(
            int resourceType)
        {
            lock (this.m_SyncRoot)
            {
                this.EnsureOpen();

                List<ERFKeyEntry> resources =
                    new List<ERFKeyEntry>();

                foreach (ERFKeyEntry entry
                    in this.KeyEntryList)
                {
                    if (entry.ResourceTypeID ==
                        resourceType)
                    {
                        resources.Add(entry);
                    }
                }

                return resources;
            }
        }

        #endregion

        #region Resource Reading

        public byte[] getERFResource(int index)
        {
            lock (this.m_SyncRoot)
            {
                this.EnsureOpen();

                ERFKeyEntry entry =
                    this.GetResourceInfo(index);

                ValidateSection(
                    this.fstream,
                    entry._Offset,
                    entry._Length,
                    "Resource data");

                this.fstream.Position =
                    entry._Offset;

                return ReadExactBytes(
                    this.fstream,
                    entry._Length);
            }
        }

        public byte[] getERFResource(
            string ResRef,
            int ResType)
        {
            lock (this.m_SyncRoot)
            {
                int index =
                    this.FindIndexForResRef(
                        ResRef,
                        ResType);

                if (index < 0)
                {
                    throw new FileNotFoundException(
                        "The requested resource was not " +
                        "found in the ERF archive.",
                        ResRef + "." +
                        ResourceTypeRegistry.GetExtension(
                            ResType));
                }

                return this.getERFResource(index);
            }
        }

        public byte[] GetResource(int index)
        {
            return this.getERFResource(index);
        }

        public byte[] GetResource(
            string resourceName,
            int resourceType)
        {
            return this.getERFResource(
                resourceName,
                resourceType);
        }

        public byte[] GetResource(
            string resourceName,
            string extension)
        {
            int resourceType =
                ResourceTypeRegistry.GetResourceType(
                    extension);

            if (resourceType < 0)
            {
                throw new ArgumentException(
                    "Unknown resource extension.",
                    "extension");
            }

            return this.getERFResource(
                resourceName,
                resourceType);
        }

        public bool TryGetResource(
            string resourceName,
            int resourceType,
            out byte[] data)
        {
            lock (this.m_SyncRoot)
            {
                int index =
                    this.FindIndexForResRef(
                        resourceName,
                        resourceType);

                if (index < 0)
                {
                    data = null;

                    return false;
                }

                data = this.getERFResource(index);

                return true;
            }
        }

        #endregion

        #region Resource Header Reading

        public byte[] GetResourceHeader(
            int index,
            int headerLength)
        {
            if (headerLength < 0)
            {
                throw new ArgumentOutOfRangeException(
                    "headerLength");
            }

            lock (this.m_SyncRoot)
            {
                this.EnsureOpen();

                ERFKeyEntry entry =
                    this.GetResourceInfo(index);

                ValidateSection(
                    this.fstream,
                    entry._Offset,
                    entry._Length,
                    "Resource data");

                int readLength =
                    Math.Min(
                        headerLength,
                        entry._Length);

                this.fstream.Position =
                    entry._Offset;

                return ReadExactBytes(
                    this.fstream,
                    readLength);
            }
        }

        public byte[] GetERFTPCResourceHeader(
            int index)
        {
            return this.GetResourceHeader(
                index,
                16);
        }

        #endregion

        #region Resource Extraction

        public void ExtractResource(
            int index,
            Stream destination)
        {
            if (destination == null)
            {
                throw new ArgumentNullException(
                    "destination");
            }

            if (!destination.CanWrite)
            {
                throw new ArgumentException(
                    "The destination stream must be writable.",
                    "destination");
            }

            lock (this.m_SyncRoot)
            {
                this.EnsureOpen();

                if (Object.ReferenceEquals(
                    this.fstream,
                    destination))
                {
                    throw new InvalidOperationException(
                        "The destination cannot be the " +
                        "source archive stream.");
                }

                ERFKeyEntry entry =
                    this.GetResourceInfo(index);

                ValidateSection(
                    this.fstream,
                    entry._Offset,
                    entry._Length,
                    "Resource data");

                this.fstream.Position =
                    entry._Offset;

                CopyExactBytes(
                    this.fstream,
                    destination,
                    entry._Length);
            }
        }

        public void ExtractResource(
            int index,
            string outputPath,
            bool overwrite = false)
        {
            if (string.IsNullOrWhiteSpace(outputPath))
            {
                throw new ArgumentException(
                    "An output path must be specified.",
                    "outputPath");
            }

            lock (this.m_SyncRoot)
            {
                this.EnsureOpen();

                this.GetResourceInfo(index);

                string fullPath =
                    Path.GetFullPath(outputPath);

                FileStream sourceFile =
                    this.fstream as FileStream;

                if (sourceFile != null &&
                    string.Equals(
                        Path.GetFullPath(sourceFile.Name),
                        fullPath,
                        StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException(
                        "The output cannot overwrite " +
                        "the source archive.");
                }

                string directory =
                    Path.GetDirectoryName(fullPath);

                if (!string.IsNullOrEmpty(directory))
                {
                    Directory.CreateDirectory(
                        directory);
                }

                FileMode mode = overwrite
                    ? FileMode.Create
                    : FileMode.CreateNew;

                using (FileStream output =
                    new FileStream(
                        fullPath,
                        mode,
                        FileAccess.Write,
                        FileShare.None,
                        BufferSize))
                {
                    this.ExtractResource(
                        index,
                        output);
                }
            }
        }

        public void ExtractAll(
            string outputDirectory,
            bool overwrite = false)
        {
            if (string.IsNullOrWhiteSpace(
                outputDirectory))
            {
                throw new ArgumentException(
                    "An output directory must be specified.",
                    "outputDirectory");
            }

            lock (this.m_SyncRoot)
            {
                this.EnsureOpen();

                string directory =
                    Path.GetFullPath(
                        outputDirectory);

                Directory.CreateDirectory(directory);

                HashSet<string> filenames =
                    new HashSet<string>(
                        StringComparer.OrdinalIgnoreCase);

                // Validate all filenames before extraction.

                foreach (ERFKeyEntry entry
                    in this.KeyEntryList)
                {
                    ValidateOutputFilename(
                        entry.Filename);

                    if (!filenames.Add(entry.Filename))
                    {
                        throw new InvalidDataException(
                            "The archive contains duplicate " +
                            "output filenames.");
                    }
                }

                for (int i = 0;
                    i < this.KeyEntryList.Count;
                    i++)
                {
                    ERFKeyEntry entry =
                        this.GetResourceInfo(i);

                    string outputPath =
                        Path.Combine(
                            directory,
                            entry.Filename);

                    this.ExtractResource(
                        i,
                        outputPath,
                        overwrite);
                }
            }
        }

        #endregion

        #region Archive Creation

        private sealed class ArchiveInputEntry
        {
            public string FilePath;

            public string ResourceName;

            public int ResourceType;

            public int Length;

            public int Offset;
        }

        [CLSCompliant(false)]
        public static void CreateArchive(
            string outputFilePath,
            string FileType,
            uint DescriptionStrRef,
            ERFLocalizedString[] ERFLocalizedStringList,
            string[] inputFileList)
        {
            if (string.IsNullOrWhiteSpace(
                outputFilePath))
            {
                throw new ArgumentException(
                    "An output archive path must be specified.",
                    "outputFilePath");
            }

            if (inputFileList == null)
            {
                throw new ArgumentNullException(
                    "inputFileList");
            }

            string archiveType =
                NormalizeFileType(FileType);

            string outputPath =
                Path.GetFullPath(outputFilePath);

            ArchiveInputEntry[] entries =
                PrepareInputEntries(
                    inputFileList,
                    outputPath);

            byte[] localizedData =
                BuildLocalizedStringData(
                    archiveType,
                    ERFLocalizedStringList);

            int languageCount =
                ERFLocalizedStringList != null
                    ? ERFLocalizedStringList.Length
                    : 0;

            int localizedOffset = HeaderSize;

            int keyOffset = checked(
                localizedOffset +
                localizedData.Length);

            int resourceOffset = checked(
                keyOffset +
                entries.Length * KeyEntrySize);

            long dataOffset = checked(
                (long)resourceOffset +
                (long)entries.Length *
                ResourceEntrySize);

            for (int i = 0;
                i < entries.Length;
                i++)
            {
                entries[i].Offset =
                    checked((int)dataOffset);

                dataOffset += entries[i].Length;

                if (dataOffset > int.MaxValue)
                {
                    throw new NotSupportedException(
                        "Archives exceeding the signed " +
                        "32-bit size limit are not supported.");
                }
            }

            string directory =
                Path.GetDirectoryName(outputPath);

            Directory.CreateDirectory(directory);

            string temporaryPath =
                Path.Combine(
                    directory,
                    Guid.NewGuid().ToString("N") +
                    ".tmp");

            try
            {
                using (FileStream stream =
                    new FileStream(
                        temporaryPath,
                        FileMode.CreateNew,
                        FileAccess.Write,
                        FileShare.None,
                        BufferSize))
                {
                    using (BinaryWriter writer =
                        new BinaryWriter(
                            stream,
                            ResourceEncoding))
                    {
                        WriteArchiveHeader(
                            writer,
                            archiveType,
                            languageCount,
                            localizedData.Length,
                            entries.Length,
                            localizedOffset,
                            keyOffset,
                            resourceOffset,
                            DescriptionStrRef);

                        writer.Write(localizedData);

                        WriteKeyTable(
                            writer,
                            entries);

                        WriteResourceTable(
                            writer,
                            entries);

                        writer.Flush();

                        WriteResourceData(
                            stream,
                            entries);

                        stream.Flush(true);
                    }
                }

                if (File.Exists(outputPath))
                {
                    File.Replace(
                        temporaryPath,
                        outputPath,
                        null);
                }
                else
                {
                    File.Move(
                        temporaryPath,
                        outputPath);
                }
            }
            finally
            {
                if (File.Exists(temporaryPath))
                {
                    File.Delete(temporaryPath);
                }
            }
        }

        private static ArchiveInputEntry[]
            PrepareInputEntries(
                string[] inputFileList,
                string outputPath)
        {
            ArchiveInputEntry[] entries =
                new ArchiveInputEntry[
                    inputFileList.Length];

            HashSet<string> resourceKeys =
                new HashSet<string>(
                    StringComparer.OrdinalIgnoreCase);

            for (int i = 0;
                i < inputFileList.Length;
                i++)
            {
                if (string.IsNullOrWhiteSpace(
                    inputFileList[i]))
                {
                    throw new ArgumentException(
                        "An input file path is invalid.",
                        "inputFileList");
                }

                string inputPath =
                    Path.GetFullPath(
                        inputFileList[i]);

                if (string.Equals(
                    inputPath,
                    outputPath,
                    StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException(
                        "The output archive cannot also " +
                        "be an input resource.");
                }

                if (!File.Exists(inputPath))
                {
                    throw new FileNotFoundException(
                        "An input resource could not be found.",
                        inputPath);
                }

                string resourceName =
                    Path.GetFileNameWithoutExtension(
                        inputPath);

                ValidateResourceName(resourceName);

                string extension =
                    Path.GetExtension(inputPath);

                int resourceType =
                    ResourceTypeRegistry.GetResourceType(
                        extension);

                if (resourceType < 0 ||
                    resourceType > ushort.MaxValue)
                {
                    throw new InvalidDataException(
                        "Unknown resource extension: " +
                        extension);
                }

                string resourceKey =
                    resourceName + "." +
                    ResourceTypeRegistry.GetExtension(
                        resourceType);

                if (!resourceKeys.Add(resourceKey))
                {
                    throw new InvalidDataException(
                        "Duplicate resource: " +
                        resourceKey);
                }

                FileInfo info =
                    new FileInfo(inputPath);

                if (info.Length > int.MaxValue)
                {
                    throw new NotSupportedException(
                        "The input resource exceeds " +
                        "the supported size limit.");
                }

                ArchiveInputEntry entry =
                    new ArchiveInputEntry();

                entry.FilePath = inputPath;

                entry.ResourceName = resourceName;

                entry.ResourceType = resourceType;

                entry.Length = (int)info.Length;

                entries[i] = entry;
            }

            return entries;
        }

        private static byte[] BuildLocalizedStringData(
            string archiveType,
            ERFLocalizedString[] strings)
        {
            if (strings == null ||
                strings.Length == 0)
            {
                return new byte[0];
            }

            bool addTerminator =
                UsesLegacyStringTerminator(
                    archiveType);

            using (MemoryStream stream =
                new MemoryStream())
            {
                using (BinaryWriter writer =
                    new BinaryWriter(
                        stream,
                        ResourceEncoding))
                {
                    for (int i = 0;
                        i < strings.Length;
                        i++)
                    {
                        ERFLocalizedString entry =
                            strings[i];

                        if (entry == null)
                        {
                            throw new InvalidDataException(
                                "A localized string entry " +
                                "is null.");
                        }

                        byte[] textData =
                            ResourceEncoding.GetBytes(
                                entry.Text);

                        writer.Write(entry._LanguageID);

                        writer.Write(textData.Length);

                        writer.Write(textData);

                        if (addTerminator)
                        {
                            writer.Write((byte)0);
                        }
                    }

                    writer.Flush();

                    return stream.ToArray();
                }
            }
        }

        private static void WriteArchiveHeader(
            BinaryWriter writer,
            string archiveType,
            int languageCount,
            int localizedSize,
            int entryCount,
            int localizedOffset,
            int keyOffset,
            int resourceOffset,
            uint descriptionStrRef)
        {
            DateTime buildDate =
                DateTime.Now;

            writer.Write(
                ResourceEncoding.GetBytes(
                    archiveType.PadRight(4, ' ')));

            writer.Write(
                ResourceEncoding.GetBytes(
                    ExpectedVersion));

            writer.Write(languageCount);

            writer.Write(localizedSize);

            writer.Write(entryCount);

            writer.Write(localizedOffset);

            writer.Write(keyOffset);

            writer.Write(resourceOffset);

            writer.Write(buildDate.Year - 1900);

            writer.Write(buildDate.DayOfYear - 1);

            writer.Write(descriptionStrRef);

            // 116 reserved bytes complete the
            // 160-byte ERF header.

            writer.Write(new byte[116]);
        }

        private static void WriteKeyTable(
            BinaryWriter writer,
            ArchiveInputEntry[] entries)
        {
            for (int i = 0;
                i < entries.Length;
                i++)
            {
                ArchiveInputEntry entry =
                    entries[i];

                byte[] resourceName =
                    new byte[ResRefSize];

                byte[] nameData =
                    ResourceEncoding.GetBytes(
                        entry.ResourceName);

                Array.Copy(
                    nameData,
                    resourceName,
                    nameData.Length);

                // 16-byte resource reference.

                writer.Write(resourceName);

                // 4-byte resource ID.

                writer.Write(i);

                // 2-byte resource type.

                writer.Write(
                    (ushort)entry.ResourceType);

                // 2-byte reserved field.

                writer.Write((ushort)0);
            }
        }

        private static void WriteResourceTable(
            BinaryWriter writer,
            ArchiveInputEntry[] entries)
        {
            for (int i = 0;
                i < entries.Length;
                i++)
            {
                writer.Write(entries[i].Offset);

                writer.Write(entries[i].Length);
            }
        }

        private static void WriteResourceData(
            Stream destination,
            ArchiveInputEntry[] entries)
        {
            for (int i = 0;
                i < entries.Length;
                i++)
            {
                ArchiveInputEntry entry =
                    entries[i];

                using (FileStream input =
                    new FileStream(
                        entry.FilePath,
                        FileMode.Open,
                        FileAccess.Read,
                        FileShare.Read,
                        BufferSize))
                {
                    if (input.Length != entry.Length)
                    {
                        throw new IOException(
                            "An input resource changed " +
                            "during archive creation: " +
                            entry.FilePath);
                    }

                    CopyExactBytes(
                        input,
                        destination,
                        entry.Length);
                }
            }
        }

        #endregion

        #region Archive Type Management

        public static bool IsSupportedFileType(
            string fileType)
        {
            if (string.IsNullOrWhiteSpace(fileType))
            {
                return false;
            }

            switch (fileType.Trim().ToUpperInvariant())
            {
                case "ERF":
                case "MOD":
                case "HAK":
                case "SAV":

                    return true;

                default:

                    return false;
            }
        }

        private static string NormalizeFileType(
            string fileType)
        {
            if (!IsSupportedFileType(fileType))
            {
                throw new ArgumentException(
                    "Unsupported ERF archive type.",
                    "fileType");
            }

            return fileType
                .Trim()
                .ToUpperInvariant();
        }

        private static bool UsesLegacyStringTerminator(
            string fileType)
        {
            return string.Equals(
                       fileType,
                       "ERF",
                       StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(
                       fileType,
                       "HAK",
                       StringComparison.OrdinalIgnoreCase);
        }

        #endregion

        #region Validation

        private static void ValidateResourceName(
            string resourceName)
        {
            if (string.IsNullOrWhiteSpace(
                resourceName))
            {
                throw new InvalidDataException(
                    "The resource name is empty.");
            }

            if (resourceName.Length > ResRefSize)
            {
                throw new InvalidDataException(
                    "Resource references cannot exceed " +
                    "16 ASCII characters: " +
                    resourceName);
            }

            for (int i = 0;
                i < resourceName.Length;
                i++)
            {
                char character =
                    resourceName[i];

                if (character < 32 ||
                    character > 126)
                {
                    throw new InvalidDataException(
                        "The resource name contains " +
                        "unsupported characters.");
                }
            }

            ValidateOutputFilename(resourceName);
        }

        private static void ValidateOutputFilename(
            string filename)
        {
            if (string.IsNullOrWhiteSpace(filename) ||
                filename == "." ||
                filename == ".." ||
                filename.IndexOfAny(
                    Path.GetInvalidFileNameChars()) >= 0 ||
                filename.IndexOf('\\') >= 0 ||
                filename.IndexOf('/') >= 0 ||
                filename.IndexOf(':') >= 0 ||
                filename.EndsWith(".") ||
                filename.EndsWith(" "))
            {
                throw new InvalidDataException(
                    "Invalid resource filename: " +
                    filename);
            }
        }

        private static void ValidateSection(
            Stream stream,
            long offset,
            long length,
            string sectionName)
        {
            if (offset < 0 ||
                length < 0)
            {
                throw new InvalidDataException(
                    sectionName +
                    " contains an invalid offset or length.");
            }

            if (length == 0)
            {
                if (offset > stream.Length)
                {
                    throw new InvalidDataException(
                        sectionName +
                        " has an invalid empty section offset.");
                }

                return;
            }

            if (offset < HeaderSize ||
                offset > stream.Length ||
                length > stream.Length - offset)
            {
                throw new InvalidDataException(
                    sectionName +
                    " exceeds the archive boundary.");
            }
        }

        #endregion

        #region Binary Utilities

        private static string ReadResourceName(
            byte[] data)
        {
            int length = 0;

            while (length < ResRefSize &&
                   data[length] != 0)
            {
                length++;
            }

            return ResourceEncoding.GetString(
                data,
                0,
                length);
        }

        private static byte[] ReadExactBytes(
            Stream stream,
            int count)
        {
            if (count < 0)
            {
                throw new ArgumentOutOfRangeException(
                    "count");
            }

            byte[] data = new byte[count];

            int totalBytesRead = 0;

            while (totalBytesRead < count)
            {
                int bytesRead = stream.Read(
                    data,
                    totalBytesRead,
                    count - totalBytesRead);

                if (bytesRead == 0)
                {
                    throw new EndOfStreamException(
                        "Unexpected end of ERF archive.");
                }

                totalBytesRead += bytesRead;
            }

            return data;
        }

        private static void CopyExactBytes(
            Stream source,
            Stream destination,
            long count)
        {
            byte[] buffer =
                new byte[BufferSize];

            long remaining = count;

            while (remaining > 0)
            {
                int requestedBytes =
                    (int)Math.Min(
                        buffer.Length,
                        remaining);

                int bytesRead =
                    source.Read(
                        buffer,
                        0,
                        requestedBytes);

                if (bytesRead == 0)
                {
                    throw new EndOfStreamException(
                        "The resource data is incomplete.");
                }

                destination.Write(
                    buffer,
                    0,
                    bytesRead);

                remaining -= bytesRead;
            }
        }

        private static int ReadInt32(
            byte[] data,
            int offset)
        {
            return
                data[offset] |
                (data[offset + 1] << 8) |
                (data[offset + 2] << 16) |
                (data[offset + 3] << 24);
        }

        private static int ReadUInt16(
            byte[] data,
            int offset)
        {
            return
                data[offset] |
                (data[offset + 1] << 8);
        }

        #endregion

        #region State Management

        private void EnsureOpen()
        {
            this.ThrowIfDisposed();

            if (this.fstream == null)
            {
                throw new InvalidOperationException(
                    "No ERF archive is currently open.");
            }
        }

        private void ThrowIfDisposed()
        {
            if (this.m_Disposed)
            {
                throw new ObjectDisposedException(
                    "clsERF");
            }
        }

        private void CloseArchive()
        {
            try
            {
                if (this.fstream != null &&
                    this.m_OwnsStream)
                {
                    this.fstream.Dispose();
                }
            }
            finally
            {
                this.fstream = null;

                this.m_OwnsStream = false;

                this.Initialize();
            }
        }

        public void Close()
        {
            lock (this.m_SyncRoot)
            {
                this.CloseArchive();
            }
        }

        public void Dispose()
        {
            lock (this.m_SyncRoot)
            {
                if (this.m_Disposed)
                {
                    return;
                }

                try
                {
                    this.CloseArchive();
                }
                finally
                {
                    this.m_Disposed = true;
                }
            }

            GC.SuppressFinalize(this);
        }

        #endregion

        #region Overrides

        public override string ToString()
        {
            return string.Format(
                "{0} {1}: {2} resources",
                this.FileType,
                this.Version,
                this.EntryCount);
        }

        #endregion
    }


    // Next Class

    [Serializable]
    public class ERFKeyEntry
    {
        #region Constants

        public const int KeyEntrySize = 24;

        public const int ResourceEntrySize = 8;

        public const int ResRefSize = 16;

        #endregion

        #region Fields

        public string _ResourceName;

        public short _ResType;

        public string _ResTypeStr;

        public int _ResourceID;

        public int _Offset;

        public int _Length;

        public int _Index;

        #endregion

        #region Constructors

        public ERFKeyEntry()
        {
            this._ResourceName = string.Empty;

            this._ResTypeStr = string.Empty;

            this._ResourceID = -1;

            this._Index = -1;
        }

        public ERFKeyEntry(
            string ResourceName,
            short ResType,
            int ResourceID,
            int Offset,
            int Length,
            int index)
        {
            this._ResourceName =
                ResourceName;

            this._ResType =
                ResType;

            this._ResTypeStr =
                ResourceTypeRegistry.GetExtension(
                    unchecked((ushort)ResType));

            this._ResourceID =
                ResourceID;

            this._Offset =
                Offset;

            this._Length =
                Length;

            this._Index =
                index;
        }

        #endregion

        #region Properties

        public string ResourceName
        {
            get
            {
                return this._ResourceName;
            }
        }

        public int ResourceTypeID
        {
            get
            {
                return unchecked(
                    (ushort)this._ResType);
            }
        }

        public string Extension
        {
            get
            {
                return ResourceTypeRegistry.GetExtension(
                    this.ResourceTypeID);
            }
        }

        public string Filename
        {
            get
            {
                return this._ResourceName +
                       "." +
                       this.Extension;
            }
        }

        public int ResourceID
        {
            get
            {
                return this._ResourceID;
            }
        }

        public int Index
        {
            get
            {
                return this._Index;
            }
        }

        public long DataOffset
        {
            get
            {
                return unchecked(
                    (uint)this._Offset);
            }
        }

        public long DataLength
        {
            get
            {
                return unchecked(
                    (uint)this._Length);
            }
        }

        public long EndOffset
        {
            get
            {
                return this.DataOffset +
                       this.DataLength;
            }
        }

        public bool IsEmpty
        {
            get
            {
                return this._Length == 0;
            }
        }

        public bool IsKnownResourceType
        {
            get
            {
                return ResourceTypeRegistry
                    .IsKnownResourceType(
                        this.ResourceTypeID);
            }
        }

        #endregion

        #region Validation

        public bool IsWithinArchive(
            long archiveLength)
        {
            if (archiveLength < 0)
            {
                return false;
            }

            return this.DataOffset <= archiveLength &&
                   this.EndOffset <= archiveLength;
        }

        #endregion

        #region Overrides

        public override string ToString()
        {
            return this.Filename;
        }

        #endregion
    }

    // Next Class

    [Serializable]
    public class ERFLocalizedString
    {
        #region Fields

        public int _LanguageID;

        public int _StringSize;

        public char[] _StringText;

        #endregion

        #region Constructors

        public ERFLocalizedString()
        {
            this._LanguageID = 0;

            this._StringSize = 0;

            this._StringText = new char[0];
        }

        public ERFLocalizedString(
            int LanguageID,
            string StringText)
            : this()
        {
            this._LanguageID =
                LanguageID;

            this.Text =
                StringText;
        }

        #endregion

        #region Properties

        public int LanguageID
        {
            get
            {
                return this._LanguageID;
            }

            set
            {
                this._LanguageID = value;
            }
        }

        public string Text
        {
            get
            {
                return this._StringText != null
                    ? new string(this._StringText)
                    : string.Empty;
            }

            set
            {
                string text =
                    value ?? string.Empty;

                this._StringText =
                    text.ToCharArray();

                this._StringSize =
                    Encoding.ASCII.GetByteCount(text);
            }
        }

        public int StringSize
        {
            get
            {
                return Encoding.ASCII.GetByteCount(
                    this.Text);
            }
        }

        public bool IsEmpty
        {
            get
            {
                return string.IsNullOrEmpty(
                    this.Text);
            }
        }

        #endregion

        #region Methods

        public byte[] GetStringBytes()
        {
            return Encoding.ASCII.GetBytes(
                this.Text);
        }

        public void Clear()
        {
            this._StringText = new char[0];

            this._StringSize = 0;
        }

        #endregion

        #region Overrides

        public override string ToString()
        {
            return this.Text;
        }

        #endregion
    }


    /// Dev Notes: 1.12.26
    /// 
    /// The following decisions should be considered before treating this implementation as production-ready:
    /// - Localized strings: 
    ///   I have retained the original ERF/HAK additional null-terminator convention. 
    ///   The reader's handling of this convention is heuristic and needs verification against genuine archives, 
    ///   particularly archives containing multiple localized descriptions.
    ///   
    /// - Encoding: 
    ///   ASCII has been retained from the original source. 
    ///   This does not reliably preserve international descriptions containing non-ASCII characters. 
    ///   Language-specific encoding support remains outstanding.
    ///   
    /// - Archive sizes: 
    ///   Signed 32-bit offsets and lengths are retained for compatibility with the original public fields. 
    ///   Archives exceeding the supported 2 GiB range are not supported by the writer.
    ///   
    /// - Archive modification: 
    ///   This implementation creates and extracts archives. 
    ///   In-place resource replacement, deletion, insertion and 
    ///   archive repacking have not yet been implemented as editing operations.
    ///   
    /// - Stream ownership: 
    ///   Externally supplied streams remain open unless ownership is explicitly transferred. 
    ///   The original archive-creation constructor now also opens the newly created archive for reading.
    ///   
    /// - Extraction safety: 
    ///   Filename validation prevents ordinary path traversal, 
    ///   but additional Windows reserved-name and filesystem junction checks 
    ///   would be advisable when extracting untrusted archives.
    ///   
    /// - Resource registry: 
    ///   Archive creation depends on the accuracy and completeness 
    ///   of our existing ResourceTypeRegistry.
    ///   
    /// - Verification: Compilation, binary round-trip testing and 
    ///   compatibility testing against genuine KOTOR I and KOTOR II archives remain outstanding.

}
