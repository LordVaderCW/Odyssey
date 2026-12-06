// Odyssey SDK: clsRIM.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Odyssey.Classes.Global.Shared;
using Odyssey.Classes.Systems.Resources;

namespace Odyssey.Classes.Systems.FileFormats
{
    /// <summary>
    /// Provides managed reading, inspection and extraction
    /// of RIM V1.0 resource archives used by the Odyssey engine.
    /// </summary>
    public class clsRIM : IDisposable
    {
        #region Constants

        /// <summary>Stores the header size.</summary>
        public const int HeaderSize = 120;
        /// <summary>Stores the key entry size.</summary>
        public const int KeyEntrySize = 32;
        /// <summary>Stores the resource name length.</summary>
        public const int ResourceNameLength = 16;

        /// <summary>Stores the expected signature.</summary>
        public const string ExpectedSignature = "RIM ";
        /// <summary>Stores the expected version.</summary>
        public const string ExpectedVersion = "V1.0";

        /// <summary>Stores the copy buffer size.</summary>
        private const int CopyBufferSize = 65536;

        #endregion

        #region Original Public Fields

        /// <summary>Stores the entry count.</summary>
        public int EntryCount;
        /// <summary>Stores the off key list.</summary>
        public int OffKeyList;
        /// <summary>Stores the key entry list.</summary>
        public ArrayList KeyEntryList;

        #endregion

        #region Private Fields

        /// <summary>Stores the stream.</summary>
        private Stream m_Stream;
        /// <summary>Stores the reader.</summary>
        private BinaryReader m_Reader;

        /// <summary>Stores the owns stream.</summary>
        private bool m_OwnsStream;
        /// <summary>Stores the disposed.</summary>
        private bool m_Disposed;

        /// <summary>Stores the file path.</summary>
        private string m_FilePath;
        /// <summary>Stores the file type.</summary>
        private string m_FileType;
        /// <summary>Stores the version.</summary>
        private string m_Version;

        /// <summary>Stores the archive length.</summary>
        private long m_ArchiveLength;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes an unopened RIM archive.
        /// </summary>
        public clsRIM()
        {
            KeyEntryList = new ArrayList();

            m_FilePath = string.Empty;
            m_FileType = string.Empty;
            m_Version = string.Empty;
        }

        /// <summary>
        /// Opens a memory-resident RIM archive.
        /// </summary>
        /// <param name="indata">The indata bytes.</param>
        public clsRIM(byte[] indata)
            : this()
        {
            Open(indata);
        }

        /// <summary>
        /// Opens a RIM archive from disk.
        /// </summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        public clsRIM(string filePath)
            : this()
        {
            Open(filePath);
        }

        /// <summary>
        /// Opens a RIM archive from a caller-owned stream.
        /// </summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        public clsRIM(Stream stream)
            : this()
        {
            Open(stream, false);
        }

        /// <summary>
        /// Opens a RIM archive from a stream with
        /// configurable stream ownership.
        /// </summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="ownsStream">The owns stream value.</param>
        public clsRIM(
            Stream stream,
            bool ownsStream)
            : this()
        {
            Open(stream, ownsStream);
        }

        #endregion

        #region Archive Properties

        /// <summary>
        /// Returns the archive file signature.
        /// </summary>
        public string FileType
        {
            get
            {
                return m_FileType;
            }
        }

        /// <summary>
        /// Returns the archive format version.
        /// </summary>
        public string Version
        {
            get
            {
                return m_Version;
            }
        }

        /// <summary>
        /// Returns the source archive path, if available.
        /// </summary>
        public string FilePath
        {
            get
            {
                return m_FilePath;
            }
        }

        /// <summary>
        /// Returns the number of resource entries.
        /// </summary>
        public int ResourceCount
        {
            get
            {
                return EntryCount;
            }
        }

        /// <summary>
        /// Returns the resource table offset.
        /// </summary>
        public long ResourceTableOffset
        {
            get
            {
                return unchecked((uint)OffKeyList);
            }
        }

        /// <summary>
        /// Returns the archive length in bytes.
        /// </summary>
        public long ArchiveLength
        {
            get
            {
                return m_ArchiveLength;
            }
        }

        /// <summary>
        /// Determines whether an archive is currently open.
        /// </summary>
        public bool IsOpen
        {
            get
            {
                return !m_Disposed &&
                       m_Stream != null &&
                       m_Reader != null;
            }
        }

        /// <summary>
        /// Determines whether the archive contains no resources.
        /// </summary>
        public bool IsEmpty
        {
            get
            {
                return EntryCount == 0;
            }
        }

        /// <summary>
        /// Determines whether the archive is memory-resident.
        /// </summary>
        public bool IsMemoryResident
        {
            get
            {
                return m_Stream is MemoryStream;
            }
        }

        /// <summary>
        /// Returns the combined size of all resource references.
        /// </summary>
        public long TotalResourceDataLength
        {
            get
            {
                EnsureOpen();

                long length = 0;

                foreach (RIMKeyEntry entry in KeyEntryList)
                {
                    length += entry.DataLength;
                }

                return length;
            }
        }

        #endregion

        #region Archive Opening

        /// <summary>
        /// Opens a RIM archive from disk.
        /// </summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        public void Open(string filePath)
        {
            ThrowIfDisposed();

            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException(
                    "An archive path must be specified.",
                    "filePath");
            }

            string fullPath = Path.GetFullPath(filePath);

            FileStream stream = new FileStream(
                fullPath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read);

            try
            {
                Open(stream, true);

                m_FilePath = fullPath;
            }
            catch
            {
                stream.Dispose();

                throw;
            }
        }

        /// <summary>
        /// Opens a RIM archive from a byte array.
        /// </summary>
        /// <param name="indata">The indata bytes.</param>
        public void Open(byte[] indata)
        {
            ThrowIfDisposed();

            if (indata == null)
            {
                throw new ArgumentNullException("indata");
            }

            byte[] archiveData = (byte[])indata.Clone();

            MemoryStream stream = new MemoryStream(
                archiveData,
                false);

            try
            {
                Open(stream, true);
            }
            catch
            {
                stream.Dispose();

                throw;
            }
        }

        /// <summary>
        /// Opens a caller-owned stream.
        /// </summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        public void Open(Stream stream)
        {
            Open(stream, false);
        }

        /// <summary>
        /// Opens a readable, seekable archive stream.
        /// Archive offsets are relative to stream position zero.
        /// </summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="ownsStream">The owns stream value.</param>
        public void Open(
            Stream stream,
            bool ownsStream)
        {
            ThrowIfDisposed();

            if (stream == null)
            {
                throw new ArgumentNullException("stream");
            }

            if (!stream.CanRead || !stream.CanSeek)
            {
                throw new ArgumentException(
                    "The archive stream must support " +
                    "reading and seeking.",
                    "stream");
            }

            if (object.ReferenceEquals(stream, m_Stream))
            {
                throw new InvalidOperationException(
                    "The specified stream is already open.");
            }

            Close();

            m_Stream = stream;
            m_OwnsStream = ownsStream;

            try
            {
                m_ArchiveLength = stream.Length;

                stream.Seek(0, SeekOrigin.Begin);

                // The stream is managed separately to preserve
                // explicit stream ownership semantics.

                m_Reader = new BinaryReader(
                    new NonClosingStream(stream),
                    Encoding.ASCII);

                ReadHeader();
                ReadResourceTable();
            }
            catch
            {
                Close();

                throw;
            }
        }

        #endregion

        #region Archive Parsing

        /// <summary>
        /// Reads and validates the RIM archive header.
        /// </summary>
        private void ReadHeader()
        {
            if (m_ArchiveLength < HeaderSize)
            {
                throw new InvalidDataException(
                    "The RIM archive header is incomplete.");
            }

            m_Stream.Seek(0, SeekOrigin.Begin);

            m_FileType = Encoding.ASCII.GetString(
                ReadExactBytes(4));

            m_Version = Encoding.ASCII.GetString(
                ReadExactBytes(4));

            if (!string.Equals(
                m_FileType,
                ExpectedSignature,
                StringComparison.Ordinal))
            {
                throw new InvalidDataException(
                    "The file does not contain a valid " +
                    "RIM archive signature.");
            }

            if (!string.Equals(
                m_Version,
                ExpectedVersion,
                StringComparison.Ordinal))
            {
                throw new NotSupportedException(
                    "Unsupported RIM archive version: " +
                    m_Version);
            }

            // Reserved header field.

            m_Reader.ReadUInt32();

            uint resourceCount = m_Reader.ReadUInt32();
            uint resourceTableOffset = m_Reader.ReadUInt32();

            if (resourceCount > int.MaxValue)
            {
                throw new InvalidDataException(
                    "The archive contains too many resources.");
            }

            EntryCount = (int)resourceCount;

            OffKeyList = unchecked(
                (int)resourceTableOffset);

            long tableLength =
                (long)EntryCount * KeyEntrySize;

            long tableEnd =
                ResourceTableOffset + tableLength;

            if (ResourceTableOffset < HeaderSize ||
                tableEnd > m_ArchiveLength)
            {
                throw new InvalidDataException(
                    "The RIM resource table lies outside " +
                    "the archive boundaries.");
            }
        }

        /// <summary>
        /// Reads the complete RIM resource table.
        /// </summary>
        private void ReadResourceTable()
        {
            KeyEntryList = new ArrayList(EntryCount);

            m_Stream.Seek(
                ResourceTableOffset,
                SeekOrigin.Begin);

            for (int index = 0;
                 index < EntryCount;
                 index++)
            {
                string resourceName = ReadResourceName();

                int resourceType = unchecked(
                    (int)m_Reader.ReadUInt32());

                int resourceID = unchecked(
                    (int)m_Reader.ReadUInt32());

                int resourceOffset = unchecked(
                    (int)m_Reader.ReadUInt32());

                int resourceLength = unchecked(
                    (int)m_Reader.ReadUInt32());

                RIMKeyEntry entry = new RIMKeyEntry(
                    resourceName,
                    resourceType,
                    resourceID,
                    resourceOffset,
                    resourceLength,
                    index);

                if (!entry.IsWithinArchive(
                    m_ArchiveLength))
                {
                    throw new InvalidDataException(
                        string.Format(
                            "Resource '{0}' lies outside " +
                            "the archive boundaries.",
                            entry.Filename));
                }

                KeyEntryList.Add(entry);
            }
        }

        /// <summary>
        /// Reads a fixed-length, null-terminated resource name.
        /// </summary>
        /// <returns>The value of <c>Encoding.ASCII.GetString( nameBytes, 0, nameLength)</c>.</returns>
        private string ReadResourceName()
        {
            byte[] nameBytes = ReadExactBytes(
                ResourceNameLength);

            int nameLength = Array.IndexOf(
                nameBytes,
                (byte)0);

            if (nameLength < 0)
            {
                nameLength = nameBytes.Length;
            }

            return Encoding.ASCII.GetString(
                nameBytes,
                0,
                nameLength);
        }

        /// <summary>
        /// Reads an exact number of bytes or throws
        /// when the archive ends unexpectedly.
        /// </summary>
        /// <param name="count">The count value.</param>
        /// <returns>The value of <c>result</c>.</returns>
        private byte[] ReadExactBytes(int count)
        {
            byte[] result = m_Reader.ReadBytes(count);

            if (result.Length != count)
            {
                throw new EndOfStreamException(
                    "Unexpected end of RIM archive.");
            }

            return result;
        }

        #endregion

        #region Resource Information

        /// <summary>
        /// Determines whether a resource table index is valid.
        /// </summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>IsOpen &amp;&amp; index &gt;= 0 &amp;&amp; index &lt; KeyEntryList.Count</c>.</returns>
        public bool IsValidResourceIndex(int index)
        {
            return IsOpen &&
                   index >= 0 &&
                   index < KeyEntryList.Count;
        }

        /// <summary>
        /// Returns resource information at the specified index.
        /// </summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>entry</c>.</returns>
        public RIMKeyEntry GetResourceInfo(int index)
        {
            EnsureOpen();

            if (!IsValidResourceIndex(index))
            {
                throw new ArgumentOutOfRangeException(
                    "index");
            }

            RIMKeyEntry entry =
                KeyEntryList[index] as RIMKeyEntry;

            if (entry == null)
            {
                throw new InvalidDataException(
                    "The resource table contains an " +
                    "invalid resource entry.");
            }

            return entry;
        }

        /// <summary>
        /// Returns information for a named resource.
        /// Returns null when the resource cannot be found.
        /// </summary>
        /// <param name="resourceName">The resource name value.</param>
        /// <param name="resourceType">The resource type value.</param>
        /// <returns>The value of <c>index &gt;= 0 ? GetResourceInfo(index) : null</c>.</returns>
        public RIMKeyEntry GetResourceInfo(
            string resourceName,
            int resourceType)
        {
            int index = FindIndexForResRef(
                resourceName,
                resourceType);

            return index >= 0
                ? GetResourceInfo(index)
                : null;
        }

        /// <summary>
        /// Returns information for a named resource extension.
        /// </summary>
        /// <param name="resourceName">The resource name value.</param>
        /// <param name="extension">The extension value.</param>
        /// <returns>The resulting <c>RIMKeyEntry</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public RIMKeyEntry GetResourceInfo(
            string resourceName,
            string extension)
        {
            int resourceType =
                ResourceTypeRegistry.GetResourceType(
                    extension);

            if (resourceType < 0)
            {
                return null;
            }

            return GetResourceInfo(
                resourceName,
                resourceType);
        }

        /// <summary>
        /// Returns an independent copy of the resource table.
        /// </summary>
        /// <returns>The value of <c>result</c>.</returns>
        public RIMKeyEntry[] GetResourceInfoList()
        {
            EnsureOpen();

            RIMKeyEntry[] result =
                new RIMKeyEntry[KeyEntryList.Count];

            for (int index = 0;
                 index < result.Length;
                 index++)
            {
                result[index] =
                    GetResourceInfo(index).Clone();
            }

            return result;
        }

        /// <summary>
        /// Returns the filenames of all archived resources.
        /// </summary>
        /// <returns>The value of <c>names</c>.</returns>
        public string[] GetResourceNames()
        {
            EnsureOpen();

            string[] names =
                new string[KeyEntryList.Count];

            for (int index = 0;
                 index < names.Length;
                 index++)
            {
                names[index] =
                    GetResourceInfo(index).Filename;
            }

            return names;
        }

        /// <summary>
        /// Returns all resources of the specified type.
        /// </summary>
        /// <param name="resourceType">The resource type value.</param>
        /// <returns>The value of <c>result</c>.</returns>
        public List<RIMKeyEntry> GetResourcesByType(
            int resourceType)
        {
            EnsureOpen();

            List<RIMKeyEntry> result =
                new List<RIMKeyEntry>();

            foreach (RIMKeyEntry entry in KeyEntryList)
            {
                if (entry.ResourceTypeID == resourceType)
                {
                    result.Add(entry);
                }
            }

            return result;
        }

        /// <summary>
        /// Returns all resources matching an extension.
        /// </summary>
        /// <param name="extension">The extension value.</param>
        /// <returns>The resulting <c>List&lt;RIMKeyEntry&gt;</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public List<RIMKeyEntry> GetResourcesByType(
            string extension)
        {
            EnsureOpen();

            int resourceType =
                ResourceTypeRegistry.GetResourceType(
                    extension);

            if (resourceType < 0)
            {
                return new List<RIMKeyEntry>();
            }

            return GetResourcesByType(resourceType);
        }

        /// <summary>
        /// Returns the number of resources of each type.
        /// </summary>
        /// <returns>The value of <c>result</c>.</returns>
        public Dictionary<int, int> GetResourceTypeCounts()
        {
            EnsureOpen();

            Dictionary<int, int> result =
                new Dictionary<int, int>();

            foreach (RIMKeyEntry entry in KeyEntryList)
            {
                int count;

                result.TryGetValue(
                    entry.ResourceTypeID,
                    out count);

                result[entry.ResourceTypeID] =
                    count + 1;
            }

            return result;
        }

        #endregion

        #region Resource Searching

        /// <summary>
        /// Finds a resource table index by name and type.
        /// Returns -1 when the resource cannot be found.
        /// </summary>
        /// <param name="resourceName">The resource name value.</param>
        /// <param name="resourceType">The resource type value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public int FindIndexForResRef(
            string resourceName,
            int resourceType)
        {
            EnsureOpen();

            if (string.IsNullOrWhiteSpace(resourceName))
            {
                return -1;
            }

            for (int index = 0;
                 index < KeyEntryList.Count;
                 index++)
            {
                RIMKeyEntry entry =
                    GetResourceInfo(index);

                if (entry.ResourceTypeID == resourceType &&
                    string.Equals(
                        entry.ResourceName,
                        resourceName,
                        StringComparison.OrdinalIgnoreCase))
                {
                    return index;
                }
            }

            return -1;
        }

        /// <summary>
        /// Finds a resource table index by name and extension.
        /// </summary>
        /// <param name="resourceName">The resource name value.</param>
        /// <param name="extension">The extension value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public int FindIndexForResRef(
            string resourceName,
            string extension)
        {
            EnsureOpen();

            int resourceType =
                ResourceTypeRegistry.GetResourceType(
                    extension);

            if (resourceType < 0)
            {
                return -1;
            }

            return FindIndexForResRef(
                resourceName,
                resourceType);
        }

        /// <summary>
        /// Finds a resource by its stored resource identifier.
        /// The identifier is not assumed to be a table index.
        /// </summary>
        /// <param name="resourceID">The resource id value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public int FindIndexForResourceID(int resourceID)
        {
            EnsureOpen();

            for (int index = 0;
                 index < KeyEntryList.Count;
                 index++)
            {
                if (GetResourceInfo(index).ResourceID ==
                    resourceID)
                {
                    return index;
                }
            }

            return -1;
        }

        /// <summary>
        /// Determines whether a named resource exists.
        /// </summary>
        /// <param name="resourceName">The resource name value.</param>
        /// <param name="resourceType">The resource type value.</param>
        /// <returns>The value of <c>FindIndexForResRef( resourceName, resourceType) &gt;= 0</c>.</returns>
        public bool ResourceExists(
            string resourceName,
            int resourceType)
        {
            return FindIndexForResRef(
                resourceName,
                resourceType) >= 0;
        }

        /// <summary>
        /// Determines whether a named resource extension exists.
        /// </summary>
        /// <param name="resourceName">The resource name value.</param>
        /// <param name="extension">The extension value.</param>
        /// <returns>The value of <c>FindIndexForResRef( resourceName, extension) &gt;= 0</c>.</returns>
        public bool ResourceExists(
            string resourceName,
            string extension)
        {
            return FindIndexForResRef(
                resourceName,
                extension) >= 0;
        }

        #endregion

        #region Resource Reading

        /// <summary>
        /// Original compatibility method for reading
        /// a resource by its table index.
        /// </summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>GetResource(index)</c>.</returns>
        public byte[] GetRIMResource(int index)
        {
            return GetResource(index);
        }

        /// <summary>
        /// Reads a complete resource into memory.
        /// </summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>ReadExactBytes( (int)entry.DataLength)</c>.</returns>
        public byte[] GetResource(int index)
        {
            RIMKeyEntry entry = GetResourceInfo(index);

            ValidateResourceBounds(entry);

            if (entry.DataLength > int.MaxValue)
            {
                throw new NotSupportedException(
                    "The resource is too large to load " +
                    "into a managed byte array.");
            }

            m_Stream.Seek(
                entry.DataOffset,
                SeekOrigin.Begin);

            return ReadExactBytes(
                (int)entry.DataLength);
        }

        /// <summary>
        /// Reads a resource by name and type.
        /// </summary>
        /// <param name="resourceName">The resource name value.</param>
        /// <param name="resourceType">The resource type value.</param>
        /// <returns>The value of <c>GetResource(index)</c>.</returns>
        public byte[] GetResource(
            string resourceName,
            int resourceType)
        {
            int index = FindIndexForResRef(
                resourceName,
                resourceType);

            if (index < 0)
            {
                throw new FileNotFoundException(
                    "The requested RIM resource was not found.",
                    resourceName);
            }

            return GetResource(index);
        }

        /// <summary>
        /// Reads a resource by name and extension.
        /// </summary>
        /// <param name="resourceName">The resource name value.</param>
        /// <param name="extension">The extension value.</param>
        /// <returns>The value of <c>GetResource( resourceName, resourceType)</c>.</returns>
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

            return GetResource(
                resourceName,
                resourceType);
        }

        /// <summary>
        /// Reads a resource using its stored resource identifier.
        /// </summary>
        /// <param name="resourceID">The resource id value.</param>
        /// <returns>The value of <c>GetResource(index)</c>.</returns>
        public byte[] GetResourceByID(int resourceID)
        {
            int index = FindIndexForResourceID(
                resourceID);

            if (index < 0)
            {
                throw new KeyNotFoundException(
                    "The requested resource ID was not found.");
            }

            return GetResource(index);
        }

        /// <summary>
        /// Attempts to read a named resource.
        /// Returns false only when the resource is not found.
        /// Archive reading errors are propagated.
        /// </summary>
        /// <param name="resourceName">The resource name value.</param>
        /// <param name="resourceType">The resource type value.</param>
        /// <param name="resourceData">Receives resource data when the operation returns; inspect the result before using this value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool TryGetResource(
            string resourceName,
            int resourceType,
            out byte[] resourceData)
        {
            resourceData = null;

            int index = FindIndexForResRef(
                resourceName,
                resourceType);

            if (index < 0)
            {
                return false;
            }

            resourceData = GetResource(index);

            return true;
        }

        /// <summary>
        /// Attempts to read a named resource extension.
        /// </summary>
        /// <param name="resourceName">The resource name value.</param>
        /// <param name="extension">The extension value.</param>
        /// <param name="resourceData">Receives resource data when the operation returns; inspect the result before using this value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool TryGetResource(
            string resourceName,
            string extension,
            out byte[] resourceData)
        {
            EnsureOpen();

            resourceData = null;

            int resourceType =
                ResourceTypeRegistry.GetResourceType(
                    extension);

            if (resourceType < 0)
            {
                return false;
            }

            return TryGetResource(
                resourceName,
                resourceType,
                out resourceData);
        }

        /// <summary>
        /// Reads up to the specified number of bytes from
        /// the beginning of a resource.
        /// </summary>
        /// <param name="index">The index value.</param>
        /// <param name="headerLength">The header length value.</param>
        /// <returns>The value of <c>ReadExactBytes(bytesToRead)</c>.</returns>
        public byte[] GetResourceHeader(
            int index,
            int headerLength)
        {
            if (headerLength < 0)
            {
                throw new ArgumentOutOfRangeException(
                    "headerLength");
            }

            RIMKeyEntry entry = GetResourceInfo(index);

            ValidateResourceBounds(entry);

            int bytesToRead = (int)Math.Min(
                (long)headerLength,
                entry.DataLength);

            m_Stream.Seek(
                entry.DataOffset,
                SeekOrigin.Begin);

            return ReadExactBytes(bytesToRead);
        }

        #endregion

        #region Resource Extraction

        /// <summary>
        /// Extracts a resource into a caller-owned output stream.
        /// Does not close the destination stream.
        /// </summary>
        /// <param name="index">The index value.</param>
        /// <param name="destination">The destination used for I/O. Ownership and final position are not yet documented for this overload.</param>
        public void ExtractResource(
            int index,
            Stream destination)
        {
            EnsureOpen();

            if (destination == null)
            {
                throw new ArgumentNullException(
                    "destination");
            }

            if (!destination.CanWrite)
            {
                throw new ArgumentException(
                    "The destination stream is not writable.",
                    "destination");
            }

            if (object.ReferenceEquals(
                destination,
                m_Stream))
            {
                throw new InvalidOperationException(
                    "The archive stream cannot also be " +
                    "the extraction destination.");
            }

            RIMKeyEntry entry = GetResourceInfo(index);

            ValidateResourceBounds(entry);

            m_Stream.Seek(
                entry.DataOffset,
                SeekOrigin.Begin);

            long remaining = entry.DataLength;

            byte[] buffer = new byte[CopyBufferSize];

            while (remaining > 0)
            {
                int bytesToRead = (int)Math.Min(
                    remaining,
                    buffer.Length);

                int bytesRead = m_Stream.Read(
                    buffer,
                    0,
                    bytesToRead);

                if (bytesRead <= 0)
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

        /// <summary>
        /// Extracts a resource to a file.
        /// Existing files are protected unless overwrite is enabled.
        /// </summary>
        /// <param name="index">The index value.</param>
        /// <param name="outputPath">The destination file path. Check this overload&apos;s overwrite behaviour before using an existing file.</param>
        /// <param name="overwrite">Whether an existing output may be replaced. The default is false.</param>
        public void ExtractResource(
            int index,
            string outputPath,
            bool overwrite = false)
        {
            RIMKeyEntry entry = GetResourceInfo(index);

            ValidateResourceBounds(entry);

            if (string.IsNullOrWhiteSpace(outputPath))
            {
                throw new ArgumentException(
                    "An output path must be specified.",
                    "outputPath");
            }

            string fullPath = Path.GetFullPath(outputPath);

            if (!string.IsNullOrEmpty(m_FilePath) &&
                string.Equals(
                    fullPath,
                    m_FilePath,
                    StringComparison.OrdinalIgnoreCase))
            {
                throw new IOException(
                    "The source archive cannot be overwritten " +
                    "during resource extraction.");
            }

            string directory =
                Path.GetDirectoryName(fullPath);

            Directory.CreateDirectory(directory);

            FileMode mode = overwrite
                ? FileMode.Create
                : FileMode.CreateNew;

            using (FileStream destination = new FileStream(
                fullPath,
                mode,
                FileAccess.Write,
                FileShare.None))
            {
                ExtractResource(
                    index,
                    destination);
            }
        }

        /// <summary>
        /// Extracts a named resource to a file.
        /// </summary>
        /// <param name="resourceName">The resource name value.</param>
        /// <param name="extension">The extension value.</param>
        /// <param name="outputPath">The destination file path. Check this overload&apos;s overwrite behaviour before using an existing file.</param>
        /// <param name="overwrite">Whether an existing output may be replaced. The default is false.</param>
        public void ExtractResource(
            string resourceName,
            string extension,
            string outputPath,
            bool overwrite = false)
        {
            int index = FindIndexForResRef(
                resourceName,
                extension);

            if (index < 0)
            {
                throw new FileNotFoundException(
                    "The requested resource was not found.",
                    resourceName);
            }

            ExtractResource(
                index,
                outputPath,
                overwrite);
        }

        /// <summary>
        /// Extracts every resource into the specified directory.
        /// Returns the number of successfully extracted resources.
        /// </summary>
        /// <param name="outputDirectory">The output directory value.</param>
        /// <param name="overwrite">Whether an existing output may be replaced. The default is false.</param>
        /// <returns>The value of <c>extractedCount</c>.</returns>
        public int ExtractAll(
            string outputDirectory,
            bool overwrite = false)
        {
            EnsureOpen();

            string directory =
                PrepareOutputDirectory(outputDirectory);

            int extractedCount = 0;

            for (int index = 0;
                 index < KeyEntryList.Count;
                 index++)
            {
                RIMKeyEntry entry =
                    GetResourceInfo(index);

                string outputPath = GetSafeOutputPath(
                    directory,
                    entry.Filename);

                ExtractResource(
                    index,
                    outputPath,
                    overwrite);

                extractedCount++;
            }

            return extractedCount;
        }

        /// <summary>
        /// Extracts all resources matching a specified type.
        /// </summary>
        /// <param name="resourceType">The resource type value.</param>
        /// <param name="outputDirectory">The output directory value.</param>
        /// <param name="overwrite">Whether an existing output may be replaced. The default is false.</param>
        /// <returns>The value of <c>extractedCount</c>.</returns>
        public int ExtractResourcesByType(
            int resourceType,
            string outputDirectory,
            bool overwrite = false)
        {
            EnsureOpen();

            string directory =
                PrepareOutputDirectory(outputDirectory);

            int extractedCount = 0;

            for (int index = 0;
                 index < KeyEntryList.Count;
                 index++)
            {
                RIMKeyEntry entry =
                    GetResourceInfo(index);

                if (entry.ResourceTypeID != resourceType)
                {
                    continue;
                }

                string outputPath = GetSafeOutputPath(
                    directory,
                    entry.Filename);

                ExtractResource(
                    index,
                    outputPath,
                    overwrite);

                extractedCount++;
            }

            return extractedCount;
        }

        /// <summary>
        /// Extracts all resources matching an extension.
        /// </summary>
        /// <param name="extension">The extension value.</param>
        /// <param name="outputDirectory">The output directory value.</param>
        /// <param name="overwrite">Whether an existing output may be replaced. The default is false.</param>
        /// <returns>The value of <c>ExtractResourcesByType( resourceType, outputDirectory, overwrite)</c>.</returns>
        public int ExtractResourcesByType(
            string extension,
            string outputDirectory,
            bool overwrite = false)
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

            return ExtractResourcesByType(
                resourceType,
                outputDirectory,
                overwrite);
        }

        #endregion

        #region Archive Validation

        /// <summary>
        /// Returns structural validation errors and warnings
        /// associated with the currently loaded archive.
        /// </summary>
        /// <returns>The value of <c>errors</c>.</returns>
        public List<string> ValidateArchive()
        {
            EnsureOpen();

            List<string> errors = new List<string>();

            HashSet<string> filenames =
                new HashSet<string>(
                    StringComparer.OrdinalIgnoreCase);

            HashSet<int> resourceIDs =
                new HashSet<int>();

            if (EntryCount != KeyEntryList.Count)
            {
                errors.Add(
                    "The resource count does not match " +
                    "the resource table.");
            }

            long tableEnd = ResourceTableOffset +
                ((long)EntryCount * KeyEntrySize);

            for (int index = 0;
                 index < KeyEntryList.Count;
                 index++)
            {
                RIMKeyEntry entry =
                    KeyEntryList[index] as RIMKeyEntry;

                if (entry == null)
                {
                    errors.Add(
                        "Invalid resource entry at index " +
                        index.ToString());

                    continue;
                }

                if (string.IsNullOrWhiteSpace(
                    entry.ResourceName))
                {
                    errors.Add(
                        "Empty resource name at index " +
                        index.ToString());
                }

                if (!entry.IsWithinArchive(
                    m_ArchiveLength))
                {
                    errors.Add(
                        "Invalid resource boundaries: " +
                        entry.Filename);
                }

                if (!entry.IsEmpty &&
                    entry.DataOffset < tableEnd)
                {
                    errors.Add(
                        "Resource data overlaps the archive " +
                        "header or resource table: " +
                        entry.Filename);
                }

                if (!filenames.Add(entry.Filename))
                {
                    errors.Add(
                        "Duplicate resource filename: " +
                        entry.Filename);
                }

                if (!resourceIDs.Add(entry.ResourceID))
                {
                    errors.Add(
                        "Duplicate resource ID: " +
                        entry.UnsignedResourceID.ToString());
                }

                if (entry.Index != index)
                {
                    errors.Add(
                        "Incorrect resource table index: " +
                        entry.Filename);
                }
            }

            return errors;
        }

        /// <summary>
        /// Determines whether the archive passes
        /// structural validation.
        /// </summary>
        /// <returns>The value of <c>ValidateArchive().Count == 0</c>.</returns>
        public bool IsValidArchive()
        {
            return ValidateArchive().Count == 0;
        }

        /// <summary>
        /// Validates the boundaries of an individual resource.
        /// </summary>
        /// <param name="entry">The entry value.</param>
        private void ValidateResourceBounds(
            RIMKeyEntry entry)
        {
            if (!entry.IsWithinArchive(
                m_Stream.Length))
            {
                throw new InvalidDataException(
                    "Invalid resource boundaries: " +
                    entry.Filename);
            }
        }

        #endregion

        #region Static Archive Operations

        /// <summary>
        /// Returns resource information from a RIM file
        /// without retaining an open archive.
        /// </summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <returns>The value of <c>archive.GetResourceInfoList()</c>.</returns>
        public static RIMKeyEntry[] GetRIMResourceInfoList(
            string filePath)
        {
            using (clsRIM archive = new clsRIM(filePath))
            {
                return archive.GetResourceInfoList();
            }
        }

        /// <summary>
        /// Reads a resource directly from a RIM archive file.
        /// </summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>archive.GetResource(index)</c>.</returns>
        public static byte[] GetRIMResource(
            string filePath,
            int index)
        {
            using (clsRIM archive = new clsRIM(filePath))
            {
                return archive.GetResource(index);
            }
        }

        /// <summary>
        /// Reads a named resource directly from a RIM archive.
        /// </summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="resourceName">The resource name value.</param>
        /// <param name="extension">The extension value.</param>
        /// <returns>The value of <c>archive.GetResource( resourceName, extension)</c>.</returns>
        public static byte[] GetRIMResource(
            string filePath,
            string resourceName,
            string extension)
        {
            using (clsRIM archive = new clsRIM(filePath))
            {
                return archive.GetResource(
                    resourceName,
                    extension);
            }
        }

        /// <summary>
        /// Determines whether a file contains a readable
        /// RIM V1.0 archive.
        /// </summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static bool IsRIMFile(string filePath)
        {
            try
            {
                using (clsRIM archive =
                    new clsRIM(filePath))
                {
                    return archive.IsValidArchive();
                }
            }
            catch (IOException)
            {
                return false;
            }
            catch (InvalidDataException)
            {
                return false;
            }
            catch (NotSupportedException)
            {
                return false;
            }
            catch (UnauthorizedAccessException)
            {
                return false;
            }
        }

        #endregion

        #region Archive Lifetime Management

        /// <summary>
        /// Closes the currently open archive.
        /// Caller-owned streams remain open.
        /// </summary>
        public void Close()
        {
            try
            {
                if (m_Reader != null)
                {
                    m_Reader.Dispose();
                }
            }
            finally
            {
                try
                {
                    if (m_Stream != null &&
                        m_OwnsStream)
                    {
                        m_Stream.Dispose();
                    }
                }
                finally
                {
                    m_Reader = null;
                    m_Stream = null;
                    m_OwnsStream = false;

                    m_FilePath = string.Empty;
                    m_FileType = string.Empty;
                    m_Version = string.Empty;

                    m_ArchiveLength = 0;

                    EntryCount = 0;
                    OffKeyList = 0;

                    KeyEntryList = new ArrayList();
                }
            }
        }

        /// <summary>
        /// Releases all archive-owned resources.
        /// </summary>
        public void Dispose()
        {
            if (m_Disposed)
            {
                return;
            }

            try
            {
                Close();
            }
            finally
            {
                m_Disposed = true;

                GC.SuppressFinalize(this);
            }
        }

        #endregion

        #region Internal Helpers

        /// <summary>Performs the throw if disposed operation.</summary>
        /// <exception cref="ObjectDisposedException">An explicit validation or operation check in this member fails.</exception>
        private void ThrowIfDisposed()
        {
            if (m_Disposed)
            {
                throw new ObjectDisposedException(
                    typeof(clsRIM).FullName);
            }
        }

        /// <summary>Checks open.</summary>
        /// <exception cref="InvalidOperationException">An explicit check fails: No RIM archive is currently open..</exception>
        private void EnsureOpen()
        {
            ThrowIfDisposed();

            if (!IsOpen)
            {
                throw new InvalidOperationException(
                    "No RIM archive is currently open.");
            }
        }

        /// <summary>Performs the prepare output directory operation.</summary>
        /// <param name="outputDirectory">The output directory value.</param>
        /// <returns>The value of <c>directory</c>.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: An output directory must be specified..</exception>
        private static string PrepareOutputDirectory(
            string outputDirectory)
        {
            if (string.IsNullOrWhiteSpace(
                outputDirectory))
            {
                throw new ArgumentException(
                    "An output directory must be specified.",
                    "outputDirectory");
            }

            string directory =
                Path.GetFullPath(outputDirectory);

            Directory.CreateDirectory(directory);

            return directory;
        }

        /// <summary>Gets safe output path.</summary>
        /// <param name="directory">The directory value.</param>
        /// <param name="filename">The file-system path used by this operation.</param>
        /// <returns>The value of <c>outputPath</c>.</returns>
        /// <exception cref="InvalidDataException">An explicit validation or operation check in this member fails.</exception>
        private static string GetSafeOutputPath(
            string directory,
            string filename)
        {
            if (string.IsNullOrWhiteSpace(filename) ||
                filename.IndexOfAny(
                    Path.GetInvalidFileNameChars()) >= 0 ||
                filename.IndexOf('/') >= 0 ||
                filename.IndexOf('\\') >= 0 ||
                filename == "." ||
                filename == "..")
            {
                throw new InvalidDataException(
                    "The archive contains an invalid " +
                    "resource filename.");
            }

            string root = Path.GetFullPath(directory);

            if (!root.EndsWith(
                Path.DirectorySeparatorChar.ToString(),
                StringComparison.Ordinal))
            {
                root += Path.DirectorySeparatorChar;
            }

            string outputPath = Path.GetFullPath(
                Path.Combine(root, filename));

            if (!outputPath.StartsWith(
                root,
                StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidDataException(
                    "The resource output path lies outside " +
                    "the extraction directory.");
            }

            return outputPath;
        }

        /// <summary>
        /// Returns a descriptive archive summary.
        /// </summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public override string ToString()
        {
            if (!IsOpen)
            {
                return "RIM archive (closed)";
            }

            return string.Format(
                "RIM {0} - {1} resources, {2} bytes",
                Version,
                ResourceCount,
                ArchiveLength);
        }

        #endregion

        #region Framework 4.0 Stream Adapter

        /// <summary>
        /// Provides a non-owning stream adapter for framework
        /// components that automatically dispose their streams.
        /// </summary>
        private sealed class NonClosingStream : Stream
        {
            /// <summary>Stores the inner stream.</summary>
            private readonly Stream m_InnerStream;

            /// <summary>Initializes a new instance of <c>NonClosingStream</c>.</summary>
            /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
            /// <exception cref="ArgumentNullException">An explicit check fails: stream.</exception>
            public NonClosingStream(Stream stream)
            {
                if (stream == null)
                {
                    throw new ArgumentNullException("stream");
                }

                m_InnerStream = stream;
            }

            /// <summary>Gets the can read.</summary>
            public override bool CanRead
            {
                get { return m_InnerStream.CanRead; }
            }

            /// <summary>Gets the can seek.</summary>
            public override bool CanSeek
            {
                get { return m_InnerStream.CanSeek; }
            }

            /// <summary>Gets the can write.</summary>
            public override bool CanWrite
            {
                get { return m_InnerStream.CanWrite; }
            }

            /// <summary>Gets the length.</summary>
            public override long Length
            {
                get { return m_InnerStream.Length; }
            }

            /// <summary>Gets or sets the position.</summary>
            public override long Position
            {
                get { return m_InnerStream.Position; }
                set { m_InnerStream.Position = value; }
            }

            /// <summary>Performs the flush operation.</summary>
            public override void Flush()
            {
                m_InnerStream.Flush();
            }

            /// <summary>Reads the current object.</summary>
            /// <param name="buffer">The buffer bytes.</param>
            /// <param name="offset">The offset value.</param>
            /// <param name="count">The count value.</param>
            /// <returns>The value of <c>m_InnerStream.Read( buffer, offset, count)</c>.</returns>
            public override int Read(
                byte[] buffer,
                int offset,
                int count)
            {
                return m_InnerStream.Read(
                    buffer,
                    offset,
                    count);
            }

            /// <summary>Performs the seek operation.</summary>
            /// <param name="offset">The offset value.</param>
            /// <param name="origin">The origin value.</param>
            /// <returns>The value of <c>m_InnerStream.Seek( offset, origin)</c>.</returns>
            public override long Seek(
                long offset,
                SeekOrigin origin)
            {
                return m_InnerStream.Seek(
                    offset,
                    origin);
            }

            /// <summary>Sets length.</summary>
            /// <param name="value">The value value.</param>
            public override void SetLength(long value)
            {
                m_InnerStream.SetLength(value);
            }

            /// <summary>Writes the current object.</summary>
            /// <param name="buffer">The buffer bytes.</param>
            /// <param name="offset">The offset value.</param>
            /// <param name="count">The count value.</param>
            public override void Write(
                byte[] buffer,
                int offset,
                int count)
            {
                m_InnerStream.Write(
                    buffer,
                    offset,
                    count);
            }

            /// <summary>Releases this object's resources and updates its disposed state.</summary>
            /// <param name="disposing">The disposing value.</param>
            protected override void Dispose(bool disposing)
            {
                // Intentionally preserve the underlying stream.

                base.Dispose(disposing);
            }
        }

        #endregion
    }


}
