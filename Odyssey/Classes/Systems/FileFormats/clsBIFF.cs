using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using Odyssey.Classes.Global.Shared;
using Odyssey.Classes.Global.Security;

namespace Odyssey.Classes.Systems.FileFormats
{
    public class BIFFArchive : IDisposable
    {
        #region Constants

        private const int HeaderSize = 20;

        private const int VariableEntrySize = 16;

        private const int FixedEntrySize = 20;

        private const int BufferSize = 200000;

        private const string ExpectedSignature = "BIFF";

        private const string ExpectedVersion = "V1  ";

        #endregion

        #region Fields

        private int VarResCnt;

        private int FixedResCnt;

        private int VarResEntryOff;

        private long FixedResEntryOff;

        private Stream fs;

        private string signature;

        private string version;

        private bool m_OwnsStream;

        private bool m_Disposed;

        private readonly object m_SyncRoot =
            new object();

        #endregion

        #region Constructors

        public BIFFArchive()
        {
        }

        public BIFFArchive(FileStream fsin)
        {
            this.Open(fsin, false);
        }

        public BIFFArchive(Stream stream)
        {
            this.Open(stream, false);
        }

        public BIFFArchive(
            Stream stream,
            bool ownsStream)
        {
            this.Open(stream, ownsStream);
        }

        public BIFFArchive(string biffPath)
        {
            this.Open(biffPath);
        }

        public BIFFArchive(byte[] data)
        {
            this.Open(data);
        }

        #endregion

        #region Properties

        public int ResCount
        {
            get
            {
                return this.VarResCnt;
            }
        }

        public int VariableResourceCount
        {
            get
            {
                return this.VarResCnt;
            }
        }

        public int FixedResourceCount
        {
            get
            {
                return this.FixedResCnt;
            }
        }

        public long TotalResourceCount
        {
            get
            {
                return (long)this.VarResCnt +
                       this.FixedResCnt;
            }
        }

        public int VariableResourceTableOffset
        {
            get
            {
                return this.VarResEntryOff;
            }
        }

        public long FixedResourceTableOffset
        {
            get
            {
                return this.FixedResEntryOff;
            }
        }

        public string Signature
        {
            get
            {
                return this.signature;
            }
        }

        public string Version
        {
            get
            {
                return this.version;
            }
        }

        public string FilePath
        {
            get;
            private set;
        }

        public bool IsOpen
        {
            get
            {
                return !this.m_Disposed &&
                       this.fs != null;
            }
        }

        public long ArchiveLength
        {
            get
            {
                lock (this.m_SyncRoot)
                {
                    this.EnsureOpen();

                    return this.fs.Length;
                }
            }
        }

        #endregion

        #region Archive Opening

        public void Open(string biffPath)
        {
            this.ThrowIfDisposed();

            if (string.IsNullOrWhiteSpace(biffPath))
            {
                throw new ArgumentException(
                    "A BIF archive path must be specified.",
                    "biffPath");
            }

            string fullPath =
                Path.GetFullPath(biffPath);

            FileStream stream = new FileStream(
                fullPath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.ReadWrite,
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
                        "The BIF archive stream must support " +
                        "reading and seeking.",
                        "stream");
                }

                if (Object.ReferenceEquals(
                    this.fs,
                    stream))
                {
                    throw new InvalidOperationException(
                        "The supplied stream is already open.");
                }

                this.CloseArchive();

                this.fs = stream;

                this.m_OwnsStream = ownsStream;

                try
                {
                    this.readBIFFHeader(this.fs);
                }
                catch
                {
                    this.CloseArchive();

                    throw;
                }
            }
        }

        #endregion

        #region Header Parsing

        private void readBIFFHeader(Stream stream)
        {
            if (stream.Length < HeaderSize)
            {
                throw new InvalidDataException(
                    "The BIF archive header is incomplete.");
            }

            stream.Seek(
                0L,
                SeekOrigin.Begin);

            byte[] header =
                ReadExactBytes(
                    stream,
                    HeaderSize);

            this.signature =
                Encoding.ASCII.GetString(
                    header,
                    0,
                    4);

            this.version =
                Encoding.ASCII.GetString(
                    header,
                    4,
                    4);

            if (this.signature != ExpectedSignature)
            {
                throw new InvalidDataException(
                    "The supplied resource is not a BIF archive.");
            }

            if (this.version != ExpectedVersion)
            {
                throw new InvalidDataException(
                    "Unsupported BIF archive version: " +
                    this.version);
            }

            this.VarResCnt =
                ReadInt32(header, 8);

            this.FixedResCnt =
                ReadInt32(header, 12);

            this.VarResEntryOff =
                ReadInt32(header, 16);

            if (this.VarResCnt < 0 ||
                this.FixedResCnt < 0)
            {
                throw new InvalidDataException(
                    "The BIF archive contains invalid " +
                    "resource counts.");
            }

            if (this.VarResEntryOff < HeaderSize)
            {
                throw new InvalidDataException(
                    "The variable resource table offset " +
                    "is invalid.");
            }

            long variableTableLength =
                (long)this.VarResCnt *
                VariableEntrySize;

            this.FixedResEntryOff =
                (long)this.VarResEntryOff +
                variableTableLength;

            long fixedTableLength =
                (long)this.FixedResCnt *
                FixedEntrySize;

            long tableEnd =
                this.FixedResEntryOff +
                fixedTableLength;

            if (tableEnd > stream.Length)
            {
                throw new InvalidDataException(
                    "The BIF resource tables exceed " +
                    "the archive boundary.");
            }
        }

        #endregion

        #region Resource Information

        public BIFFVarRsrcEntryInfo getBIFFResourceInfo(
            int offset)
        {
            lock (this.m_SyncRoot)
            {
                this.EnsureOpen();

                this.ValidateResourceIndex(offset);

                long entryOffset =
                    (long)this.VarResEntryOff +
                    ((long)offset * VariableEntrySize);

                this.fs.Seek(
                    entryOffset,
                    SeekOrigin.Begin);

                byte[] entryData =
                    ReadExactBytes(
                        this.fs,
                        VariableEntrySize);

                int resourceID =
                    ReadInt32(entryData, 0);

                int resourceOffset =
                    ReadInt32(entryData, 4);

                int resourceSize =
                    ReadInt32(entryData, 8);

                int resourceType =
                    ReadInt32(entryData, 12);

                this.ValidateResourceBoundary(
                    resourceOffset,
                    resourceSize);

                return new BIFFVarRsrcEntryInfo(
                    resourceID,
                    resourceOffset,
                    resourceSize,
                    resourceType);
            }
        }

        public BIFFVarRsrcEntryInfo GetResourceInfo(
            int resourceIndex)
        {
            return this.getBIFFResourceInfo(
                resourceIndex);
        }

        public BIFFVarRsrcEntryInfo GetResourceInfoByID(
            int resourceID)
        {
            int resourceIndex =
                clsChitinKey.GetResourceIndex(
                    resourceID);

            return this.getBIFFResourceInfo(
                resourceIndex);
        }

        public BIFFVarRsrcEntryInfo[]
            GetResourceInfoList()
        {
            lock (this.m_SyncRoot)
            {
                this.EnsureOpen();

                BIFFVarRsrcEntryInfo[] entries =
                    new BIFFVarRsrcEntryInfo[
                        this.VarResCnt];

                for (int i = 0;
                    i < this.VarResCnt;
                    i++)
                {
                    entries[i] =
                        this.getBIFFResourceInfo(i);
                }

                return entries;
            }
        }

        public static BIFFVarRsrcEntryInfo[]
            GetBIFFResourceInfoList(
                string biffPath)
        {
            using (BIFFArchive archive =
                new BIFFArchive(biffPath))
            {
                return archive.GetResourceInfoList();
            }
        }

        #endregion

        #region Resource Extraction

        public BIFFVarRsrcEntry getBIFFResource(
            int offset)
        {
            lock (this.m_SyncRoot)
            {
                this.EnsureOpen();

                BIFFVarRsrcEntryInfo resourceInfo =
                    this.getBIFFResourceInfo(offset);

                this.fs.Seek(
                    resourceInfo.Offset,
                    SeekOrigin.Begin);

                BIFFVarRsrcEntry resource =
                    new BIFFVarRsrcEntry();

                resource.data =
                    ReadExactBytes(
                        this.fs,
                        resourceInfo.FileSize);

                return resource;
            }
        }

        public BIFFVarRsrcEntry GetResource(
            int resourceIndex)
        {
            return this.getBIFFResource(
                resourceIndex);
        }

        public BIFFVarRsrcEntry GetResourceByID(
            int resourceID)
        {
            int resourceIndex =
                clsChitinKey.GetResourceIndex(
                    resourceID);

            return this.getBIFFResource(
                resourceIndex);
        }

        public byte[] GetResourceData(
            int resourceIndex)
        {
            return this.getBIFFResource(
                resourceIndex).data;
        }

        public byte[] GetResourceDataByID(
            int resourceID)
        {
            return this.GetResourceByID(
                resourceID).data;
        }

        public static BIFFVarRsrcEntry getBIFFResource(
            string biffPath,
            int resourceID)
        {
            using (BIFFArchive archive =
                new BIFFArchive(biffPath))
            {
                return archive.GetResourceByID(
                    resourceID);
            }
        }

        #endregion

        #region Stream Extraction

        public void ExtractResource(
            int resourceIndex,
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
                    this.fs,
                    destination))
                {
                    throw new InvalidOperationException(
                        "The destination cannot be the " +
                        "source archive stream.");
                }

                BIFFVarRsrcEntryInfo resourceInfo =
                    this.getBIFFResourceInfo(
                        resourceIndex);

                this.fs.Seek(
                    resourceInfo.Offset,
                    SeekOrigin.Begin);

                byte[] buffer =
                    new byte[BufferSize];

                long remaining =
                    resourceInfo.FileSize;

                while (remaining > 0)
                {
                    int requestedBytes =
                        (int)Math.Min(
                            buffer.Length,
                            remaining);

                    int bytesRead =
                        this.fs.Read(
                            buffer,
                            0,
                            requestedBytes);

                    if (bytesRead == 0)
                    {
                        throw new EndOfStreamException(
                            "The BIF resource is incomplete.");
                    }

                    destination.Write(
                        buffer,
                        0,
                        bytesRead);

                    remaining -= bytesRead;
                }
            }
        }

        public void ExtractResourceByID(
            int resourceID,
            Stream destination)
        {
            int resourceIndex =
                clsChitinKey.GetResourceIndex(
                    resourceID);

            this.ExtractResource(
                resourceIndex,
                destination);
        }

        #endregion

        #region File Extraction

        public void ExtractResource(
            int resourceIndex,
            string outputPath,
            bool overwrite = false)
        {
            if (string.IsNullOrWhiteSpace(outputPath))
            {
                throw new ArgumentException(
                    "An output file path must be specified.",
                    "outputPath");
            }

            lock (this.m_SyncRoot)
            {
                this.EnsureOpen();

                this.getBIFFResourceInfo(
                    resourceIndex);

                string fullPath =
                    Path.GetFullPath(outputPath);

                FileStream sourceFile =
                    this.fs as FileStream;

                if (sourceFile != null &&
                    string.Equals(
                        Path.GetFullPath(sourceFile.Name),
                        fullPath,
                        StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException(
                        "The output file cannot overwrite " +
                        "the source BIF archive.");
                }

                string directory =
                    Path.GetDirectoryName(fullPath);

                if (!string.IsNullOrEmpty(directory))
                {
                    Directory.CreateDirectory(directory);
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
                        resourceIndex,
                        output);
                }
            }
        }

        public void ExtractResourceByID(
            int resourceID,
            string outputPath,
            bool overwrite = false)
        {
            int resourceIndex =
                clsChitinKey.GetResourceIndex(
                    resourceID);

            this.ExtractResource(
                resourceIndex,
                outputPath,
                overwrite);
        }

        #endregion

        #region Resource Validation

        public bool IsValidResourceIndex(
            int resourceIndex)
        {
            return this.IsOpen &&
                   resourceIndex >= 0 &&
                   resourceIndex < this.VarResCnt;
        }

        private void ValidateResourceIndex(
            int resourceIndex)
        {
            if (resourceIndex < 0 ||
                resourceIndex >= this.VarResCnt)
            {
                throw new ArgumentOutOfRangeException(
                    "resourceIndex",
                    "The resource index is outside " +
                    "the BIF resource table.");
            }
        }

        private void ValidateResourceBoundary(
            int resourceOffset,
            int resourceSize)
        {
            if (resourceOffset < 0 ||
                resourceSize < 0)
            {
                throw new InvalidDataException(
                    "The BIF resource contains an invalid " +
                    "offset or size.");
            }

            long resourceEnd =
                (long)resourceOffset +
                resourceSize;

            if (resourceEnd > this.fs.Length)
            {
                throw new InvalidDataException(
                    "The BIF resource exceeds " +
                    "the archive boundary.");
            }
        }

        #endregion

        #region Binary Utilities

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
                        "Unexpected end of BIF archive.");
                }

                totalBytesRead += bytesRead;
            }

            return data;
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

        #endregion

        #region State Management

        private void EnsureOpen()
        {
            this.ThrowIfDisposed();

            if (this.fs == null)
            {
                throw new InvalidOperationException(
                    "No BIF archive is currently open.");
            }
        }

        private void ThrowIfDisposed()
        {
            if (this.m_Disposed)
            {
                throw new ObjectDisposedException(
                    "BIFFArchive");
            }
        }

        private void CloseArchive()
        {
            try
            {
                if (this.fs != null &&
                    this.m_OwnsStream)
                {
                    this.fs.Dispose();
                }
            }
            finally
            {
                this.fs = null;

                this.m_OwnsStream = false;

                this.VarResCnt = 0;

                this.FixedResCnt = 0;

                this.VarResEntryOff = 0;

                this.FixedResEntryOff = 0L;

                this.signature = null;

                this.version = null;

                this.FilePath = null;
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
    }

    [Serializable]
    public class BIFFEntry
    {
        #region Constants

        public const int EntrySize = 12;

        #endregion

        #region Fields

        public int index;

        public int filelength;

        public int stringoffset;

        public int stringlength;

        public int location;

        public string filename;

        public string BIFname;

        #endregion

        #region Constructors

        public BIFFEntry(
            int index,
            FileStream fs,
            int offset)
            : this(index, (Stream)fs, offset)
        {
        }

        public BIFFEntry(
            int index,
            MemoryStream ms,
            int offset)
            : this(index, (Stream)ms, offset)
        {
        }

        public BIFFEntry(
            int index,
            byte[] data,
            int offset)
        {
            if (data == null)
            {
                throw new ArgumentNullException("data");
            }

            using (MemoryStream stream =
                new MemoryStream(data, false))
            {
                this.ReadEntry(
                    index,
                    stream,
                    offset);
            }
        }

        public BIFFEntry(
            int index,
            Stream stream,
            int offset)
        {
            this.ReadEntry(
                index,
                stream,
                offset);
        }

        #endregion

        #region Properties

        public int Index
        {
            get
            {
                return this.index;
            }
        }

        public long FileLength
        {
            get
            {
                return unchecked(
                    (uint)this.filelength);
            }
        }

        public string Filename
        {
            get
            {
                return this.filename;
            }
        }

        public string ArchiveName
        {
            get
            {
                return this.BIFname;
            }
        }

        public int Location
        {
            get
            {
                return this.location;
            }
        }

        #endregion

        #region Binary Parsing

        private void ReadEntry(
            int index,
            Stream stream,
            int offset)
        {
            if (stream == null)
            {
                throw new ArgumentNullException(
                    "stream");
            }

            if (!stream.CanRead ||
                !stream.CanSeek)
            {
                throw new ArgumentException(
                    "The supplied stream must support " +
                    "reading and seeking.",
                    "stream");
            }

            if (index < 0)
            {
                throw new ArgumentOutOfRangeException(
                    "index");
            }

            if (offset < 0)
            {
                throw new ArgumentOutOfRangeException(
                    "offset");
            }

            if ((long)offset + EntrySize >
                stream.Length)
            {
                throw new InvalidDataException(
                    "The BIF entry exceeds the " +
                    "KEY file boundary.");
            }

            this.index = index;

            stream.Seek(
                offset,
                SeekOrigin.Begin);

            byte[] entryData =
                ReadExactBytes(
                    stream,
                    EntrySize);

            this.filelength =
                ReadInt32(entryData, 0);

            this.stringoffset =
                ReadInt32(entryData, 4);

            this.stringlength =
                ReadUInt16(entryData, 8);

            this.location =
                ReadUInt16(entryData, 10);

            this.ValidateFilenameBoundary(
                stream.Length);

            stream.Seek(
                this.stringoffset,
                SeekOrigin.Begin);

            byte[] filenameData =
                ReadExactBytes(
                    stream,
                    this.stringlength);

            int filenameLength =
                Array.IndexOf(
                    filenameData,
                    (byte)0);

            if (filenameLength < 0)
            {
                filenameLength =
                    filenameData.Length;
            }

            string archiveFilename =
                Encoding.ASCII.GetString(
                    filenameData,
                    0,
                    filenameLength);

            this.filename =
                NormalizeFilename(
                    archiveFilename);

            this.BIFname =
                GetArchiveName(
                    this.filename);
        }

        private void ValidateFilenameBoundary(
            long streamLength)
        {
            if (this.stringoffset < 0)
            {
                throw new InvalidDataException(
                    "The BIF filename offset is invalid.");
            }

            if (this.stringlength <= 0)
            {
                throw new InvalidDataException(
                    "The BIF filename length is invalid.");
            }

            long filenameEnd =
                (long)this.stringoffset +
                this.stringlength;

            if (filenameEnd > streamLength)
            {
                throw new InvalidDataException(
                    "The BIF filename exceeds the " +
                    "KEY file boundary.");
            }
        }

        #endregion

        #region Filename Management

        private static string NormalizeFilename(
            string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                throw new InvalidDataException(
                    "The BIF archive filename is empty.");
            }

            value = value.Replace('/', '\\');

            value = value.Replace(':', '\\');

            while (value.Contains(@"\\"))
            {
                value = value.Replace(
                    @"\\",
                    @"\");
            }

            value = value.TrimStart('\\');

            if (string.IsNullOrEmpty(value))
            {
                throw new InvalidDataException(
                    "The BIF archive filename is invalid.");
            }

            return value;
        }

        private static string GetArchiveName(
            string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return string.Empty;
            }

            int separatorIndex =
                value.LastIndexOf('\\');

            if (separatorIndex >= 0)
            {
                value = value.Substring(
                    separatorIndex + 1);
            }

            if (value.EndsWith(
                ".bif",
                StringComparison.OrdinalIgnoreCase))
            {
                value = value.Substring(
                    0,
                    value.Length - 4);
            }

            return value;
        }

        public string GetFullPath(
            string gameDirectory)
        {
            if (string.IsNullOrWhiteSpace(
                gameDirectory))
            {
                throw new ArgumentException(
                    "A game directory must be specified.",
                    "gameDirectory");
            }

            string rootPath =
                Path.GetFullPath(gameDirectory);

            if (!rootPath.EndsWith(
                Path.DirectorySeparatorChar.ToString()))
            {
                rootPath +=
                    Path.DirectorySeparatorChar;
            }

            string relativePath =
                this.filename.Replace(
                    '\\',
                    Path.DirectorySeparatorChar);

            string archivePath =
                Path.GetFullPath(
                    Path.Combine(
                        rootPath,
                        relativePath));

            if (!archivePath.StartsWith(
                rootPath,
                StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidDataException(
                    "The BIF archive path resolves " +
                    "outside the game directory.");
            }

            return archivePath;
        }

        public bool ArchiveExists(
            string gameDirectory)
        {
            return File.Exists(
                this.GetFullPath(gameDirectory));
        }

        public bool ValidateArchiveLength(
            string gameDirectory)
        {
            string archivePath =
                this.GetFullPath(gameDirectory);

            if (!File.Exists(archivePath))
            {
                return false;
            }

            FileInfo info =
                new FileInfo(archivePath);

            return info.Length ==
                   this.FileLength;
        }

        #endregion

        #region Binary Utilities

        private static byte[] ReadExactBytes(
            Stream stream,
            int count)
        {
            byte[] data = new byte[count];

            int totalBytesRead = 0;

            while (totalBytesRead < count)
            {
                int bytesRead =
                    stream.Read(
                        data,
                        totalBytesRead,
                        count - totalBytesRead);

                if (bytesRead == 0)
                {
                    throw new EndOfStreamException(
                        "Unexpected end of KEY file.");
                }

                totalBytesRead += bytesRead;
            }

            return data;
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

        #region Overrides

        public override string ToString()
        {
            return this.filename ??
                   string.Empty;
        }

        #endregion
    }

    [Serializable]
    public class BIFFVarRsrcEntry
    {
        #region Fields

        public byte[] data;

        #endregion

        #region Constructors

        public BIFFVarRsrcEntry()
        {
        }

        public BIFFVarRsrcEntry(byte[] data)
        {
            if (data == null)
            {
                throw new ArgumentNullException(
                    "data");
            }

            this.data = data;
        }

        #endregion

        #region Properties

        public int Length
        {
            get
            {
                return this.data != null
                    ? this.data.Length
                    : 0;
            }
        }

        public long LongLength
        {
            get
            {
                return this.data != null
                    ? this.data.LongLength
                    : 0L;
            }
        }

        public bool HasData
        {
            get
            {
                return this.data != null &&
                       this.data.Length > 0;
            }
        }

        public bool IsEmpty
        {
            get
            {
                return !this.HasData;
            }
        }

        #endregion

        #region Methods

        public byte[] GetDataCopy()
        {
            if (this.data == null)
            {
                return new byte[0];
            }

            return (byte[])this.data.Clone();
        }

        public void Clear()
        {
            this.data = null;
        }

        #endregion
    }

    [Serializable]
    public class BIFFVarRsrcEntryInfo
    {
        #region Constants

        public const int EntrySize = 16;

        private const uint ResourceIndexMask =
            0x000FFFFF;

        private const int BifIndexShift = 20;

        #endregion

        #region Fields

        public int ResID;

        public int Offset;

        public int FileSize;

        public int ResourceType;

        #endregion

        #region Constructors

        public BIFFVarRsrcEntryInfo(
            int ResID,
            int Offset,
            int FileSize,
            int ResourceType)
        {
            this.ResID = ResID;

            this.Offset = Offset;

            this.FileSize = FileSize;

            this.ResourceType = ResourceType;
        }

        #endregion

        #region Properties

        public int BifIndex
        {
            get
            {
                return (int)(
                    unchecked((uint)this.ResID) >>
                    BifIndexShift);
            }
        }

        public int ResourceIndex
        {
            get
            {
                return (int)(
                    unchecked((uint)this.ResID) &
                    ResourceIndexMask);
            }
        }

        public uint UnsignedResourceID
        {
            get
            {
                return unchecked(
                    (uint)this.ResID);
            }
        }

        public long DataOffset
        {
            get
            {
                return unchecked(
                    (uint)this.Offset);
            }
        }

        public long DataLength
        {
            get
            {
                return unchecked(
                    (uint)this.FileSize);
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

        public string Extension
        {
            get
            {
                return ResourceTypeRegistry.GetExtension(
                    this.ResourceType);
            }
        }

        public bool IsEmpty
        {
            get
            {
                return this.FileSize == 0;
            }
        }

        public bool IsKnownResourceType
        {
            get
            {
                return ResourceTypeRegistry
                    .IsKnownResourceType(
                        this.ResourceType);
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

        #region Binary Serialization

        public byte[] ToByteArray()
        {
            byte[] data = new byte[EntrySize];

            WriteInt32(
                data,
                0,
                this.ResID);

            WriteInt32(
                data,
                4,
                this.Offset);

            WriteInt32(
                data,
                8,
                this.FileSize);

            WriteInt32(
                data,
                12,
                this.ResourceType);

            return data;
        }

        private static void WriteInt32(
            byte[] data,
            int offset,
            int value)
        {
            uint unsignedValue =
                unchecked((uint)value);

            data[offset] =
                (byte)(unsignedValue & 0xFF);

            data[offset + 1] =
                (byte)((unsignedValue >> 8) & 0xFF);

            data[offset + 2] =
                (byte)((unsignedValue >> 16) & 0xFF);

            data[offset + 3] =
                (byte)((unsignedValue >> 24) & 0xFF);
        }

        #endregion

        #region Overrides

        public override string ToString()
        {
            return string.Format(
                "Resource {0} ({1}), Offset: {2}, Size: {3}",
                this.ResourceIndex,
                this.Extension,
                this.DataOffset,
                this.DataLength);
        }

        #endregion
    }

}
