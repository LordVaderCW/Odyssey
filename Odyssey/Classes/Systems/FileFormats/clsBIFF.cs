// Odyssey SDK: clsBIFF.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using Odyssey.Classes.Global.Shared;
using Odyssey.Classes.Global.Security;

namespace Odyssey.Classes.Systems.FileFormats
{
    /// <summary>Provides biff archive functionality in the Odyssey.Classes.Systems.FileFormats namespace.</summary>
    public class BIFFArchive : IDisposable
    {
        #region Constants

        /// <summary>Stores the header size.</summary>
        private const int HeaderSize = 20;

        /// <summary>Stores the variable entry size.</summary>
        private const int VariableEntrySize = 16;

        /// <summary>Stores the fixed entry size.</summary>
        private const int FixedEntrySize = 20;

        /// <summary>Stores the buffer size.</summary>
        private const int BufferSize = 200000;

        /// <summary>Stores the expected signature.</summary>
        private const string ExpectedSignature = "BIFF";

        /// <summary>Stores the expected version.</summary>
        private const string ExpectedVersion = "V1  ";

        #endregion

        #region Fields

        /// <summary>Stores the var res cnt.</summary>
        private int VarResCnt;

        /// <summary>Stores the fixed res cnt.</summary>
        private int FixedResCnt;

        /// <summary>Stores the var res entry off.</summary>
        private int VarResEntryOff;

        /// <summary>Stores the fixed res entry off.</summary>
        private long FixedResEntryOff;

        /// <summary>Stores the fs.</summary>
        private Stream fs;

        /// <summary>Stores the signature.</summary>
        private string signature;

        /// <summary>Stores the version.</summary>
        private string version;

        /// <summary>Stores the owns stream.</summary>
        private bool m_OwnsStream;

        /// <summary>Stores the disposed.</summary>
        private bool m_Disposed;

        /// <summary>Stores the sync root.</summary>
        private readonly object m_SyncRoot =
            new object();

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>BIFFArchive</c>.</summary>
        public BIFFArchive()
        {
        }

        /// <summary>Initializes a new instance of <c>BIFFArchive</c>.</summary>
        /// <param name="fsin">The fsin used for I/O. Ownership and final position are not yet documented for this overload.</param>
        public BIFFArchive(FileStream fsin)
        {
            this.Open(fsin, false);
        }

        /// <summary>Initializes a new instance of <c>BIFFArchive</c>.</summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        public BIFFArchive(Stream stream)
        {
            this.Open(stream, false);
        }

        /// <summary>Initializes a new instance of <c>BIFFArchive</c>.</summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="ownsStream">The owns stream value.</param>
        public BIFFArchive(
            Stream stream,
            bool ownsStream)
        {
            this.Open(stream, ownsStream);
        }

        /// <summary>Initializes a new instance of <c>BIFFArchive</c>.</summary>
        /// <param name="biffPath">The biff path value.</param>
        public BIFFArchive(string biffPath)
        {
            this.Open(biffPath);
        }

        /// <summary>Initializes a new instance of <c>BIFFArchive</c>.</summary>
        /// <param name="data">The data bytes.</param>
        public BIFFArchive(byte[] data)
        {
            this.Open(data);
        }

        #endregion

        #region Properties

        /// <summary>Gets the res count.</summary>
        public int ResCount
        {
            get
            {
                return this.VarResCnt;
            }
        }

        /// <summary>Gets the variable resource count.</summary>
        public int VariableResourceCount
        {
            get
            {
                return this.VarResCnt;
            }
        }

        /// <summary>Gets the fixed resource count.</summary>
        public int FixedResourceCount
        {
            get
            {
                return this.FixedResCnt;
            }
        }

        /// <summary>Gets the total resource count.</summary>
        public long TotalResourceCount
        {
            get
            {
                return (long)this.VarResCnt +
                       this.FixedResCnt;
            }
        }

        /// <summary>Gets the variable resource table offset.</summary>
        public int VariableResourceTableOffset
        {
            get
            {
                return this.VarResEntryOff;
            }
        }

        /// <summary>Gets the fixed resource table offset.</summary>
        public long FixedResourceTableOffset
        {
            get
            {
                return this.FixedResEntryOff;
            }
        }

        /// <summary>Gets the signature.</summary>
        public string Signature
        {
            get
            {
                return this.signature;
            }
        }

        /// <summary>Gets the version.</summary>
        public string Version
        {
            get
            {
                return this.version;
            }
        }

        /// <summary>Gets the file path.</summary>
        public string FilePath
        {
            get;
            private set;
        }

        /// <summary>Gets whether the open condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsOpen
        {
            get
            {
                return !this.m_Disposed &&
                       this.fs != null;
            }
        }

        /// <summary>Gets the archive length.</summary>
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

        /// <summary>Opens the current object.</summary>
        /// <param name="biffPath">The biff path value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: A BIF archive path must be specified..</exception>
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

        /// <summary>Opens the current object.</summary>
        /// <param name="data">The data bytes.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: data.</exception>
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

        /// <summary>Opens the current object.</summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="ownsStream">The owns stream value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: stream.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: stream.</exception>
        /// <exception cref="InvalidOperationException">An explicit check fails: The supplied stream is already open..</exception>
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

        /// <summary>Reads biff header.</summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <exception cref="InvalidDataException">An explicit check fails: The BIF archive header is incomplete.; The supplied resource is not a BIF archive..</exception>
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

        /// <summary>Gets biff resource info.</summary>
        /// <param name="offset">The offset value.</param>
        /// <returns>The resulting <c>BIFFVarRsrcEntryInfo</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Gets resource info.</summary>
        /// <param name="resourceIndex">The resource index value.</param>
        /// <returns>The value of <c>this.getBIFFResourceInfo( resourceIndex)</c>.</returns>
        public BIFFVarRsrcEntryInfo GetResourceInfo(
            int resourceIndex)
        {
            return this.getBIFFResourceInfo(
                resourceIndex);
        }

        /// <summary>Gets resource info by id.</summary>
        /// <param name="resourceID">The resource id value.</param>
        /// <returns>The value of <c>this.getBIFFResourceInfo( resourceIndex)</c>.</returns>
        public BIFFVarRsrcEntryInfo GetResourceInfoByID(
            int resourceID)
        {
            int resourceIndex =
                clsChitinKey.GetResourceIndex(
                    resourceID);

            return this.getBIFFResourceInfo(
                resourceIndex);
        }

        /// <summary>Gets resource info list.</summary>
        /// <returns>The value of <c>entries</c>.</returns>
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

        /// <summary>Gets biff resource info list.</summary>
        /// <param name="biffPath">The biff path value.</param>
        /// <returns>The value of <c>archive.GetResourceInfoList()</c>.</returns>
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

        /// <summary>Gets biff resource.</summary>
        /// <param name="offset">The offset value.</param>
        /// <returns>The value of <c>resource</c>.</returns>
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

        /// <summary>Gets resource.</summary>
        /// <param name="resourceIndex">The resource index value.</param>
        /// <returns>The value of <c>this.getBIFFResource( resourceIndex)</c>.</returns>
        public BIFFVarRsrcEntry GetResource(
            int resourceIndex)
        {
            return this.getBIFFResource(
                resourceIndex);
        }

        /// <summary>Gets resource by id.</summary>
        /// <param name="resourceID">The resource id value.</param>
        /// <returns>The value of <c>this.getBIFFResource( resourceIndex)</c>.</returns>
        public BIFFVarRsrcEntry GetResourceByID(
            int resourceID)
        {
            int resourceIndex =
                clsChitinKey.GetResourceIndex(
                    resourceID);

            return this.getBIFFResource(
                resourceIndex);
        }

        /// <summary>Gets resource data.</summary>
        /// <param name="resourceIndex">The resource index value.</param>
        /// <returns>The value of <c>this.getBIFFResource( resourceIndex).data</c>.</returns>
        public byte[] GetResourceData(
            int resourceIndex)
        {
            return this.getBIFFResource(
                resourceIndex).data;
        }

        /// <summary>Gets resource data by id.</summary>
        /// <param name="resourceID">The resource id value.</param>
        /// <returns>The value of <c>this.GetResourceByID( resourceID).data</c>.</returns>
        public byte[] GetResourceDataByID(
            int resourceID)
        {
            return this.GetResourceByID(
                resourceID).data;
        }

        /// <summary>Gets biff resource.</summary>
        /// <param name="biffPath">The biff path value.</param>
        /// <param name="resourceID">The resource id value.</param>
        /// <returns>The value of <c>archive.GetResourceByID( resourceID)</c>.</returns>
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

        /// <summary>Extracts resource.</summary>
        /// <param name="resourceIndex">The resource index value.</param>
        /// <param name="destination">The destination used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: destination.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: The destination stream must be writable..</exception>
        /// <exception cref="InvalidOperationException">An explicit validation or operation check in this member fails.</exception>
        /// <exception cref="EndOfStreamException">An explicit check fails: The BIF resource is incomplete..</exception>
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

        /// <summary>Extracts resource by id.</summary>
        /// <param name="resourceID">The resource id value.</param>
        /// <param name="destination">The destination used for I/O. Ownership and final position are not yet documented for this overload.</param>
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

        /// <summary>Extracts resource.</summary>
        /// <param name="resourceIndex">The resource index value.</param>
        /// <param name="outputPath">The destination file path. Check this overload&apos;s overwrite behaviour before using an existing file.</param>
        /// <param name="overwrite">Whether an existing output may be replaced. The default is false.</param>
        /// <exception cref="ArgumentException">An explicit check fails: An output file path must be specified..</exception>
        /// <exception cref="InvalidOperationException">An explicit validation or operation check in this member fails.</exception>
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

        /// <summary>Extracts resource by id.</summary>
        /// <param name="resourceID">The resource id value.</param>
        /// <param name="outputPath">The destination file path. Check this overload&apos;s overwrite behaviour before using an existing file.</param>
        /// <param name="overwrite">Whether an existing output may be replaced. The default is false.</param>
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

        /// <summary>Evaluates the IsValidResourceIndex predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="resourceIndex">The resource index value.</param>
        /// <returns>The value of <c>this.IsOpen &amp;&amp; resourceIndex &gt;= 0 &amp;&amp; resourceIndex &lt; this.VarResCnt</c>.</returns>
        public bool IsValidResourceIndex(
            int resourceIndex)
        {
            return this.IsOpen &&
                   resourceIndex >= 0 &&
                   resourceIndex < this.VarResCnt;
        }

        /// <summary>Validates resource index.</summary>
        /// <param name="resourceIndex">The resource index value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: resourceIndex.</exception>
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

        /// <summary>Validates resource boundary.</summary>
        /// <param name="resourceOffset">The resource offset value.</param>
        /// <param name="resourceSize">The resource size value.</param>
        /// <exception cref="InvalidDataException">An explicit validation or operation check in this member fails.</exception>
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

        /// <summary>Reads exact bytes.</summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="count">The count value.</param>
        /// <returns>The value of <c>data</c>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: count.</exception>
        /// <exception cref="EndOfStreamException">An explicit check fails: Unexpected end of BIF archive..</exception>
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

        /// <summary>Reads int32.</summary>
        /// <param name="data">The data bytes.</param>
        /// <param name="offset">The offset value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Checks open.</summary>
        /// <exception cref="InvalidOperationException">An explicit check fails: No BIF archive is currently open..</exception>
        private void EnsureOpen()
        {
            this.ThrowIfDisposed();

            if (this.fs == null)
            {
                throw new InvalidOperationException(
                    "No BIF archive is currently open.");
            }
        }

        /// <summary>Performs the throw if disposed operation.</summary>
        /// <exception cref="ObjectDisposedException">An explicit check fails: BIFFArchive.</exception>
        private void ThrowIfDisposed()
        {
            if (this.m_Disposed)
            {
                throw new ObjectDisposedException(
                    "BIFFArchive");
            }
        }

        /// <summary>Closes archive.</summary>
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

        /// <summary>Closes the current object.</summary>
        public void Close()
        {
            lock (this.m_SyncRoot)
            {
                this.CloseArchive();
            }
        }

        /// <summary>Releases this object's resources and updates its disposed state.</summary>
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

    /// <summary>Provides biff entry functionality in the Odyssey.Classes.Systems.FileFormats namespace.</summary>
    [Serializable]
    public class BIFFEntry
    {
        #region Constants

        /// <summary>Stores the entry size.</summary>
        public const int EntrySize = 12;

        #endregion

        #region Fields

        /// <summary>Stores the index.</summary>
        public int index;

        /// <summary>Stores the filelength.</summary>
        public int filelength;

        /// <summary>Stores the stringoffset.</summary>
        public int stringoffset;

        /// <summary>Stores the stringlength.</summary>
        public int stringlength;

        /// <summary>Stores the location.</summary>
        public int location;

        /// <summary>Stores the filename.</summary>
        public string filename;

        /// <summary>Stores the bi fname.</summary>
        public string BIFname;

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>BIFFEntry</c>.</summary>
        /// <param name="index">The index value.</param>
        /// <param name="fs">The fs used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="offset">The offset value.</param>
        public BIFFEntry(
            int index,
            FileStream fs,
            int offset)
            : this(index, (Stream)fs, offset)
        {
        }

        /// <summary>Initializes a new instance of <c>BIFFEntry</c>.</summary>
        /// <param name="index">The index value.</param>
        /// <param name="ms">The ms value.</param>
        /// <param name="offset">The offset value.</param>
        public BIFFEntry(
            int index,
            MemoryStream ms,
            int offset)
            : this(index, (Stream)ms, offset)
        {
        }

        /// <summary>Initializes a new instance of <c>BIFFEntry</c>.</summary>
        /// <param name="index">The index value.</param>
        /// <param name="data">The data bytes.</param>
        /// <param name="offset">The offset value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: data.</exception>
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

        /// <summary>Initializes a new instance of <c>BIFFEntry</c>.</summary>
        /// <param name="index">The index value.</param>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="offset">The offset value.</param>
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

        /// <summary>Gets the index.</summary>
        public int Index
        {
            get
            {
                return this.index;
            }
        }

        /// <summary>Gets the file length.</summary>
        public long FileLength
        {
            get
            {
                return unchecked(
                    (uint)this.filelength);
            }
        }

        /// <summary>Gets the filename.</summary>
        public string Filename
        {
            get
            {
                return this.filename;
            }
        }

        /// <summary>Gets the archive name.</summary>
        public string ArchiveName
        {
            get
            {
                return this.BIFname;
            }
        }

        /// <summary>Gets the location.</summary>
        public int Location
        {
            get
            {
                return this.location;
            }
        }

        #endregion

        #region Binary Parsing

        /// <summary>Reads entry.</summary>
        /// <param name="index">The index value.</param>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="offset">The offset value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: stream.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: stream.</exception>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: index; offset.</exception>
        /// <exception cref="InvalidDataException">An explicit validation or operation check in this member fails.</exception>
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

        /// <summary>Validates filename boundary.</summary>
        /// <param name="streamLength">The stream length value.</param>
        /// <exception cref="InvalidDataException">An explicit check fails: The BIF filename offset is invalid.; The BIF filename length is invalid..</exception>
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

        /// <summary>Normalizes filename.</summary>
        /// <param name="value">The value value.</param>
        /// <returns>The value of <c>value</c>.</returns>
        /// <exception cref="InvalidDataException">An explicit check fails: The BIF archive filename is empty.; The BIF archive filename is invalid..</exception>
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

        /// <summary>Gets archive name.</summary>
        /// <param name="value">The value value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Gets full path.</summary>
        /// <param name="gameDirectory">The root directory of the selected game installation.</param>
        /// <returns>The value of <c>archivePath</c>.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: A game directory must be specified..</exception>
        /// <exception cref="InvalidDataException">An explicit validation or operation check in this member fails.</exception>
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

        /// <summary>Performs the archive exists operation.</summary>
        /// <param name="gameDirectory">The root directory of the selected game installation.</param>
        /// <returns>The value of <c>File.Exists( this.GetFullPath(gameDirectory))</c>.</returns>
        public bool ArchiveExists(
            string gameDirectory)
        {
            return File.Exists(
                this.GetFullPath(gameDirectory));
        }

        /// <summary>Validates archive length.</summary>
        /// <param name="gameDirectory">The root directory of the selected game installation.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Reads exact bytes.</summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="count">The count value.</param>
        /// <returns>The value of <c>data</c>.</returns>
        /// <exception cref="EndOfStreamException">An explicit check fails: Unexpected end of KEY file..</exception>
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

        /// <summary>Reads int32.</summary>
        /// <param name="data">The data bytes.</param>
        /// <param name="offset">The offset value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Reads u int16.</summary>
        /// <param name="data">The data bytes.</param>
        /// <param name="offset">The offset value.</param>
        /// <returns>The value of <c>data[offset] | (data[offset + 1] &lt;&lt; 8)</c>.</returns>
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

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The value of <c>this.filename ?? string.Empty</c>.</returns>
        public override string ToString()
        {
            return this.filename ??
                   string.Empty;
        }

        #endregion
    }

    /// <summary>Provides biff var rsrc entry functionality in the Odyssey.Classes.Systems.FileFormats namespace.</summary>
    [Serializable]
    public class BIFFVarRsrcEntry
    {
        #region Fields

        /// <summary>Stores the data.</summary>
        public byte[] data;

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>BIFFVarRsrcEntry</c>.</summary>
        public BIFFVarRsrcEntry()
        {
        }

        /// <summary>Initializes a new instance of <c>BIFFVarRsrcEntry</c>.</summary>
        /// <param name="data">The data bytes.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: data.</exception>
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

        /// <summary>Gets the length.</summary>
        public int Length
        {
            get
            {
                return this.data != null
                    ? this.data.Length
                    : 0;
            }
        }

        /// <summary>Gets the long length.</summary>
        public long LongLength
        {
            get
            {
                return this.data != null
                    ? this.data.LongLength
                    : 0L;
            }
        }

        /// <summary>Gets whether this object has data.</summary>
        public bool HasData
        {
            get
            {
                return this.data != null &&
                       this.data.Length > 0;
            }
        }

        /// <summary>Gets whether the empty condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsEmpty
        {
            get
            {
                return !this.HasData;
            }
        }

        #endregion

        #region Methods

        /// <summary>Gets data copy.</summary>
        /// <returns>The resulting <c>byte[]</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public byte[] GetDataCopy()
        {
            if (this.data == null)
            {
                return new byte[0];
            }

            return (byte[])this.data.Clone();
        }

        /// <summary>Clears the current object.</summary>
        public void Clear()
        {
            this.data = null;
        }

        #endregion
    }

    /// <summary>Provides biff var rsrc entry info functionality in the Odyssey.Classes.Systems.FileFormats namespace.</summary>
    [Serializable]
    public class BIFFVarRsrcEntryInfo
    {
        #region Constants

        /// <summary>Stores the entry size.</summary>
        public const int EntrySize = 16;

        /// <summary>Stores the resource index mask.</summary>
        private const uint ResourceIndexMask =
            0x000FFFFF;

        /// <summary>Stores the bif index shift.</summary>
        private const int BifIndexShift = 20;

        #endregion

        #region Fields

        /// <summary>Stores the res id.</summary>
        public int ResID;

        /// <summary>Stores the offset.</summary>
        public int Offset;

        /// <summary>Stores the file size.</summary>
        public int FileSize;

        /// <summary>Stores the resource type.</summary>
        public int ResourceType;

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>BIFFVarRsrcEntryInfo</c>.</summary>
        /// <param name="ResID">The res id value.</param>
        /// <param name="Offset">The offset value.</param>
        /// <param name="FileSize">The file size value.</param>
        /// <param name="ResourceType">The resource type value.</param>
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

        /// <summary>Gets the bif index.</summary>
        public int BifIndex
        {
            get
            {
                return (int)(
                    unchecked((uint)this.ResID) >>
                    BifIndexShift);
            }
        }

        /// <summary>Gets the resource index.</summary>
        public int ResourceIndex
        {
            get
            {
                return (int)(
                    unchecked((uint)this.ResID) &
                    ResourceIndexMask);
            }
        }

        /// <summary>Gets the unsigned resource id.</summary>
        public uint UnsignedResourceID
        {
            get
            {
                return unchecked(
                    (uint)this.ResID);
            }
        }

        /// <summary>Gets the data offset.</summary>
        public long DataOffset
        {
            get
            {
                return unchecked(
                    (uint)this.Offset);
            }
        }

        /// <summary>Gets the data length.</summary>
        public long DataLength
        {
            get
            {
                return unchecked(
                    (uint)this.FileSize);
            }
        }

        /// <summary>Gets the end offset.</summary>
        public long EndOffset
        {
            get
            {
                return this.DataOffset +
                       this.DataLength;
            }
        }

        /// <summary>Gets the extension.</summary>
        public string Extension
        {
            get
            {
                return ResourceTypeRegistry.GetExtension(
                    this.ResourceType);
            }
        }

        /// <summary>Gets whether the empty condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsEmpty
        {
            get
            {
                return this.FileSize == 0;
            }
        }

        /// <summary>Gets whether the known resource type condition holds. Detailed conditions are not yet documented.</summary>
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

        /// <summary>Evaluates the IsWithinArchive predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="archiveLength">The archive length value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Performs the to byte array operation.</summary>
        /// <returns>The value of <c>data</c>.</returns>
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

        /// <summary>Writes int32.</summary>
        /// <param name="data">The data bytes.</param>
        /// <param name="offset">The offset value.</param>
        /// <param name="value">The value value.</param>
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

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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
