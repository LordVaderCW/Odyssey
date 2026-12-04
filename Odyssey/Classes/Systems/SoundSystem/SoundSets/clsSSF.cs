// Odyssey SDK: clsSSF.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.IO;
using System.Text;
using Odyssey.Classes.Systems.Dialogue;

namespace Odyssey.Classes.Systems.SoundSystem.SoundSets
{
    /// <summary>
    /// Provides reading, editing and writing of SSF V1.1
    /// soundset resources.
    /// </summary>
    public class clsSSF
    {
        #region Constants

        /// <summary>Stores the header size.</summary>
        public const int HeaderSize = 12;
        /// <summary>Stores the reference count.</summary>
        public const int ReferenceCount = 40;
        /// <summary>Stores the empty reference.</summary>
        public const int EmptyReference = -1;
        /// <summary>Stores the invalid reference.</summary>
        public const int InvalidReference = -999;

        /// <summary>Stores the file signature.</summary>
        public const string FileSignature = "SSF ";
        /// <summary>Stores the file version.</summary>
        public const string FileVersion = "V1.1";
        /// <summary>Stores the resource extension.</summary>
        public const string ResourceExtension = "ssf";

        #endregion

        #region Private Fields

        /// <summary>Stores the ref array.</summary>
        private readonly int[] m_RefArray;

        /// <summary>Stores the dialog tlk.</summary>
        private clsDialogTlk m_DialogTlk;

        /// <summary>Stores the kotor version index.</summary>
        private int m_KotorVersionIndex;

        #endregion

        #region Constructors

        /// <summary>
        /// Creates an empty soundset.
        /// </summary>
        public clsSSF()
        {
            m_RefArray = new int[ReferenceCount];

            m_KotorVersionIndex = -1;

            Clear();
        }

        /// <summary>Initializes a new instance of <c>clsSSF</c>.</summary>
        /// <param name="KotorVerIndex">The kotor ver index value.</param>
        public clsSSF(int KotorVerIndex)
            : this()
        {
            KotorVersionIndex = KotorVerIndex;
        }

        /// <summary>Initializes a new instance of <c>clsSSF</c>.</summary>
        /// <param name="DialogTlk">The dialog tlk value.</param>
        public clsSSF(clsDialogTlk DialogTlk)
            : this()
        {
            m_DialogTlk = DialogTlk;
        }

        /// <summary>Initializes a new instance of <c>clsSSF</c>.</summary>
        /// <param name="data">The data bytes.</param>
        /// <param name="KotorVerIndex">The kotor ver index value.</param>
        public clsSSF(
            byte[] data,
            int KotorVerIndex)
            : this(KotorVerIndex)
        {
            Load(data);
        }

        /// <summary>Initializes a new instance of <c>clsSSF</c>.</summary>
        /// <param name="data">The data bytes.</param>
        /// <param name="DialogTlk">The dialog tlk value.</param>
        public clsSSF(
            byte[] data,
            clsDialogTlk DialogTlk)
            : this(DialogTlk)
        {
            Load(data);
        }

        /// <summary>Initializes a new instance of <c>clsSSF</c>.</summary>
        /// <param name="fs">The fs used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="KotorVerIndex">The kotor ver index value.</param>
        public clsSSF(
            FileStream fs,
            int KotorVerIndex)
            : this(KotorVerIndex)
        {
            Load(fs);
        }

        /// <summary>Initializes a new instance of <c>clsSSF</c>.</summary>
        /// <param name="fs">The fs used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="DialogTlk">The dialog tlk value.</param>
        public clsSSF(
            FileStream fs,
            clsDialogTlk DialogTlk)
            : this(DialogTlk)
        {
            Load(fs);
        }

        /// <summary>Initializes a new instance of <c>clsSSF</c>.</summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="DialogTlk">The dialog tlk value.</param>
        public clsSSF(
            Stream stream,
            clsDialogTlk DialogTlk)
            : this(DialogTlk)
        {
            Load(stream);
        }

        /// <summary>Initializes a new instance of <c>clsSSF</c>.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="KotorVerIndex">The kotor ver index value.</param>
        public clsSSF(
            string filePath,
            int KotorVerIndex)
            : this(KotorVerIndex)
        {
            Load(filePath);
        }

        /// <summary>Initializes a new instance of <c>clsSSF</c>.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="DialogTlk">The dialog tlk value.</param>
        public clsSSF(
            string filePath,
            clsDialogTlk DialogTlk)
            : this(DialogTlk)
        {
            Load(filePath);
        }

        /// <summary>Initializes a new instance of <c>clsSSF</c>.</summary>
        /// <param name="data">The data bytes.</param>
        public clsSSF(byte[] data)
            : this()
        {
            Load(data);
        }

        /// <summary>Initializes a new instance of <c>clsSSF</c>.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        public clsSSF(string filePath)
            : this()
        {
            Load(filePath);
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the externally managed talk table.
        /// Odyssey does not take ownership of this object.
        /// </summary>
        public clsDialogTlk DialogTlk
        {
            get
            {
                return m_DialogTlk;
            }
            set
            {
                m_DialogTlk = value;
            }
        }

        /// <summary>Gets or sets the kotor version index.</summary>
        public int KotorVersionIndex
        {
            get
            {
                return m_KotorVersionIndex;
            }
            set
            {
                if (value < -1 || value > 1)
                {
                    throw new ArgumentOutOfRangeException(
                        "value");
                }

                m_KotorVersionIndex = value;
            }
        }

        /// <summary>Gets the count.</summary>
        public int Count
        {
            get
            {
                return ReferenceCount;
            }
        }

        /// <summary>Gets the assigned reference count.</summary>
        public int AssignedReferenceCount
        {
            get
            {
                int count = 0;

                for (int index = 0;
                     index < ReferenceCount;
                     index++)
                {
                    if (m_RefArray[index] != EmptyReference)
                    {
                        count++;
                    }
                }

                return count;
            }
        }

        /// <summary>Gets the empty reference count.</summary>
        public int EmptyReferenceCount
        {
            get
            {
                return ReferenceCount -
                       AssignedReferenceCount;
            }
        }

        /// <summary>Gets whether this object has dialog tlk.</summary>
        public bool HasDialogTlk
        {
            get
            {
                return m_DialogTlk != null;
            }
        }

        /// <summary>Gets whether the empty condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsEmpty
        {
            get
            {
                return AssignedReferenceCount == 0;
            }
        }

        #endregion

        #region Indexer

        /// <summary>
        /// Gets or sets a soundset string reference.
        /// </summary>
        /// <param name="index">The index value.</param>
        public int this[int index]
        {
            get
            {
                return GetReference(index);
            }
            set
            {
                SetReference(index, value);
            }
        }

        #endregion

        #region Reference Access

        /// <summary>Evaluates the IsValidIndex predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>index &gt;= 0 &amp;&amp; index &lt; ReferenceCount</c>.</returns>
        public bool IsValidIndex(int index)
        {
            return index >= 0 &&
                   index < ReferenceCount;
        }

        /// <summary>Validates index.</summary>
        /// <param name="index">The index value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: index.</exception>
        private void ValidateIndex(int index)
        {
            if (!IsValidIndex(index))
            {
                throw new ArgumentOutOfRangeException(
                    "index");
            }
        }

        /// <summary>Gets reference.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>m_RefArray[index]</c>.</returns>
        public int GetReference(int index)
        {
            ValidateIndex(index);

            return m_RefArray[index];
        }

        /// <summary>Sets reference.</summary>
        /// <param name="index">The index value.</param>
        /// <param name="stringReference">The string reference value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: stringReference.</exception>
        public void SetReference(
            int index,
            int stringReference)
        {
            ValidateIndex(index);

            if (stringReference < EmptyReference)
            {
                throw new ArgumentOutOfRangeException(
                    "stringReference");
            }

            m_RefArray[index] = stringReference;
        }

        /// <summary>Attempts to get reference.</summary>
        /// <param name="index">The index value.</param>
        /// <param name="stringReference">Receives string reference when the operation returns; inspect the result before using this value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool TryGetReference(
            int index,
            out int stringReference)
        {
            stringReference = EmptyReference;

            if (!IsValidIndex(index))
            {
                return false;
            }

            stringReference = m_RefArray[index];

            return true;
        }

        /// <summary>Evaluates the HasReference predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>GetReference(index) != EmptyReference</c>.</returns>
        public bool HasReference(int index)
        {
            return GetReference(index) != EmptyReference;
        }

        /// <summary>Clears reference.</summary>
        /// <param name="index">The index value.</param>
        public void ClearReference(int index)
        {
            SetReference(index, EmptyReference);
        }

        /// <summary>Clears the current object.</summary>
        public void Clear()
        {
            for (int index = 0;
                 index < ReferenceCount;
                 index++)
            {
                m_RefArray[index] = EmptyReference;
            }
        }

        /// <summary>Gets references.</summary>
        /// <returns>The value of <c>(int[])m_RefArray.Clone()</c>.</returns>
        public int[] GetReferences()
        {
            return (int[])m_RefArray.Clone();
        }

        /// <summary>Sets references.</summary>
        /// <param name="references">The references value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: references.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: references.</exception>
        public void SetReferences(int[] references)
        {
            if (references == null)
            {
                throw new ArgumentNullException(
                    "references");
            }

            if (references.Length != ReferenceCount)
            {
                throw new ArgumentException(
                    "The soundset must contain exactly " +
                    ReferenceCount.ToString() +
                    " references.",
                    "references");
            }

            for (int index = 0;
                 index < references.Length;
                 index++)
            {
                if (references[index] < EmptyReference)
                {
                    throw new ArgumentException(
                        "The soundset contains an invalid " +
                        "string reference.",
                        "references");
                }
            }

            Array.Copy(
                references,
                m_RefArray,
                ReferenceCount);
        }

        #endregion

        #region Legacy Compatibility

        /// <summary>
        /// Compatibility replacement for the original
        /// VB.NET indexed RefArray property.
        ///
        /// Returns InvalidReference when the supplied
        /// index is outside the soundset reference table.
        /// </summary>
        /// <param name="index">The soundset entry index.</param>
        /// <returns>The associated TLK string reference.</returns>
        public int RefArray(int index)
        {
            return IsValidIndex(index)
                ? m_RefArray[index]
                : InvalidReference;
        }

        /// <summary>
        /// Compatibility replacement for the original
        /// VB.NET indexed RefArray property setter.
        ///
        /// Invalid indices are ignored for compatibility
        /// with the original implementation.
        /// </summary>
        /// <param name="index">The soundset entry index.</param>
        /// <param name="value">The TLK string reference.</param>
        public void RefArray(
            int index,
            int value)
        {
            if (IsValidIndex(index))
            {
                SetReference(index, value);
            }
        }

        /// <summary>
        /// Resolves the dialogue text associated with
        /// the specified soundset entry.
        ///
        /// Preserves the original invalid-index response.
        /// </summary>
        /// <param name="index">The soundset entry index.</param>
        /// <returns>The associated dialogue text.</returns>
        public string RefArrayString(int index)
        {
            if (!IsValidIndex(index))
            {
                return "Invalid clsSSF array index!";
            }

            return GetReferenceString(index);
        }

        /// <summary>
        /// Resolves the audio resource reference associated
        /// with the specified soundset entry.
        /// </summary>
        /// <param name="index">The soundset entry index.</param>
        /// <returns>The associated audio resource reference.</returns>
        public string RefArraySoundResRef(int index)
        {
            return GetSoundResRef(index);
        }

        #endregion

        #region Extended API Compatibility

        /// <summary>
        /// Gets the TLK string reference associated with
        /// the specified soundset entry.
        ///
        /// Provides compatibility with existing Odyssey
        /// implementation examples.
        /// </summary>
        /// <param name="index">The soundset entry index.</param>
        /// <returns>The associated TLK string reference.</returns>
        public int GetRefArray(int index)
        {
            return GetReference(index);
        }

        /// <summary>
        /// Sets the TLK string reference associated with
        /// the specified soundset entry.
        /// </summary>
        /// <param name="index">The soundset entry index.</param>
        /// <param name="value">The TLK string reference.</param>
        public void SetRefArray(
            int index,
            int value)
        {
            SetReference(index, value);
        }

        /// <summary>
        /// Resolves the localized dialogue text associated
        /// with the specified soundset entry.
        /// </summary>
        /// <param name="index">The soundset entry index.</param>
        /// <returns>The associated localized dialogue text.</returns>
        public string GetRefArrayString(int index)
        {
            return GetReferenceString(index);
        }

        /// <summary>
        /// Resolves the audio resource reference associated
        /// with the specified soundset entry.
        /// </summary>
        /// <param name="index">The soundset entry index.</param>
        /// <returns>The associated audio resource reference.</returns>
        public string GetRefArraySoundResRef(int index)
        {
            return GetSoundResRef(index);
        }

        /// <summary>
        /// Gets the recorded audio duration associated
        /// with the specified soundset entry.
        /// </summary>
        /// <param name="index">The soundset entry index.</param>
        /// <returns>The recorded duration in seconds.</returns>
        public float GetRefArraySoundLength(int index)
        {
            return GetSoundLength(index);
        }

        #endregion

        #region Talk Table Integration

        /// <summary>Performs the require dialog tlk operation.</summary>
        /// <returns>The value of <c>m_DialogTlk</c>.</returns>
        /// <exception cref="InvalidOperationException">An explicit check fails: No dialog talk table has been assigned..</exception>
        private clsDialogTlk RequireDialogTlk()
        {
            if (m_DialogTlk == null)
            {
                throw new InvalidOperationException(
                    "No dialog talk table has been assigned.");
            }

            return m_DialogTlk;
        }

        /// <summary>
        /// Resolves the text associated with a soundset entry.
        /// </summary>
        /// <param name="index">The index value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public string GetReferenceString(int index)
        {
            int reference = GetReference(index);

            if (reference == EmptyReference)
            {
                return string.Empty;
            }

            return RequireDialogTlk().GetString(reference);
        }

        /// <summary>
        /// Resolves the audio resource reference associated
        /// with a soundset entry.
        /// </summary>
        /// <param name="index">The index value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public string GetSoundResRef(int index)
        {
            int reference = GetReference(index);

            if (reference == EmptyReference)
            {
                return string.Empty;
            }

            return RequireDialogTlk().GetSoundResRef(
                reference);
        }

        /// <summary>Gets sound length.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The resulting <c>float</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public float GetSoundLength(int index)
        {
            int reference = GetReference(index);

            if (reference == EmptyReference)
            {
                return 0.0F;
            }

            return RequireDialogTlk().GetSoundLength(
                reference);
        }

        /// <summary>Evaluates the HasSound predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>!string.IsNullOrEmpty( GetSoundResRef(index))</c>.</returns>
        public bool HasSound(int index)
        {
            return !string.IsNullOrEmpty(
                GetSoundResRef(index));
        }

        #endregion

        #region Loading

        /// <summary>Loads the current object.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <exception cref="ArgumentException">An explicit check fails: A soundset file path is required..</exception>
        public void Load(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException(
                    "A soundset file path is required.",
                    "filePath");
            }

            using (FileStream stream = new FileStream(
                filePath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read))
            {
                Load(stream);
            }
        }

        /// <summary>Loads the current object.</summary>
        /// <param name="data">The data bytes.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: data.</exception>
        public void Load(byte[] data)
        {
            if (data == null)
            {
                throw new ArgumentNullException("data");
            }

            using (MemoryStream stream =
                new MemoryStream(data, false))
            {
                Load(stream);
            }
        }

        /// <summary>
        /// Loads a soundset from the current stream position.
        /// The caller retains ownership of the stream.
        /// </summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        public void Load(Stream stream)
        {
            if (stream == null)
            {
                throw new ArgumentNullException("stream");
            }

            if (!stream.CanRead || !stream.CanSeek)
            {
                throw new ArgumentException(
                    "The stream must support reading " +
                    "and seeking.",
                    "stream");
            }

            long origin = stream.Position;

            if (stream.Length - origin < HeaderSize)
            {
                throw new InvalidDataException(
                    "The SSF header is incomplete.");
            }

            string signature = Encoding.ASCII.GetString(
                ReadExactBytes(stream, 4));

            string version = Encoding.ASCII.GetString(
                ReadExactBytes(stream, 4));

            if (!string.Equals(
                signature,
                FileSignature,
                StringComparison.Ordinal))
            {
                throw new InvalidDataException(
                    "Invalid SSF file signature.");
            }

            if (!string.Equals(
                version,
                FileVersion,
                StringComparison.Ordinal))
            {
                throw new NotSupportedException(
                    "Unsupported SSF version: " + version);
            }

            uint tableOffset = ReadUInt32(stream);

            long tableLength =
                (long)ReferenceCount * sizeof(int);

            long availableLength =
                stream.Length - origin;

            if (tableOffset < HeaderSize ||
                (long)tableOffset + tableLength >
                availableLength)
            {
                throw new InvalidDataException(
                    "The SSF reference table is incomplete.");
            }

            stream.Seek(
                origin + tableOffset,
                SeekOrigin.Begin);

            int[] references = new int[ReferenceCount];

            for (int index = 0;
                 index < ReferenceCount;
                 index++)
            {
                int reference = unchecked(
                    (int)ReadUInt32(stream));

                if (reference < EmptyReference)
                {
                    throw new InvalidDataException(
                        string.Format(
                            "Invalid SSF string reference {0} " +
                            "at entry index {1}.",
                            reference,
                            index));
                }

                references[index] = reference;
            }

            // Commit only after the entire table is read.

            Array.Copy(
                references,
                m_RefArray,
                ReferenceCount);
        }

        #endregion

        #region Writing

        /// <summary>Writes file.</summary>
        /// <param name="filepath">The file-system path used by this operation.</param>
        /// <exception cref="ArgumentException">An explicit check fails: An output file path is required..</exception>
        public void WriteFile(string filepath)
        {
            if (string.IsNullOrWhiteSpace(filepath))
            {
                throw new ArgumentException(
                    "An output file path is required.",
                    "filepath");
            }

            using (FileStream stream = new FileStream(
                filepath,
                FileMode.Create,
                FileAccess.Write,
                FileShare.None))
            {
                Write(stream);
            }
        }

        /// <summary>
        /// Writes an SSF resource without closing the
        /// caller-owned output stream.
        /// </summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        public void Write(Stream stream)
        {
            if (stream == null)
            {
                throw new ArgumentNullException("stream");
            }

            if (!stream.CanWrite)
            {
                throw new ArgumentException(
                    "The output stream is not writable.",
                    "stream");
            }

            byte[] header = Encoding.ASCII.GetBytes(
                FileSignature + FileVersion);

            stream.Write(header, 0, header.Length);

            WriteUInt32(stream, HeaderSize);

            for (int index = 0;
                 index < ReferenceCount;
                 index++)
            {
                WriteUInt32(
                    stream,
                    unchecked((uint)m_RefArray[index]));
            }
        }

        /// <summary>Performs the to byte array operation.</summary>
        /// <returns>The value of <c>stream.ToArray()</c>.</returns>
        public byte[] ToByteArray()
        {
            using (MemoryStream stream = new MemoryStream())
            {
                Write(stream);

                return stream.ToArray();
            }
        }

        #endregion

        #region Binary Helpers

        /// <summary>Reads exact bytes.</summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="count">The count value.</param>
        /// <returns>The value of <c>buffer</c>.</returns>
        /// <exception cref="EndOfStreamException">An explicit check fails: Unexpected end of SSF data..</exception>
        private static byte[] ReadExactBytes(
            Stream stream,
            int count)
        {
            byte[] buffer = new byte[count];

            int offset = 0;

            while (offset < count)
            {
                int bytesRead = stream.Read(
                    buffer,
                    offset,
                    count - offset);

                if (bytesRead == 0)
                {
                    throw new EndOfStreamException(
                        "Unexpected end of SSF data.");
                }

                offset += bytesRead;
            }

            return buffer;
        }

        /// <summary>Reads u int32.</summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <returns>The resulting <c>uint</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static uint ReadUInt32(Stream stream)
        {
            byte[] data = ReadExactBytes(stream, 4);

            return (uint)data[0] |
                   ((uint)data[1] << 8) |
                   ((uint)data[2] << 16) |
                   ((uint)data[3] << 24);
        }

        /// <summary>Writes u int32.</summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="value">The value value.</param>
        private static void WriteUInt32(
            Stream stream,
            uint value)
        {
            byte[] data = new byte[4];

            data[0] = (byte)(value & 0xFF);
            data[1] = (byte)((value >> 8) & 0xFF);
            data[2] = (byte)((value >> 16) & 0xFF);
            data[3] = (byte)((value >> 24) & 0xFF);

            stream.Write(data, 0, data.Length);
        }

        #endregion

        #region General Operations

        /// <summary>Clones the current object.</summary>
        /// <returns>The value of <c>result</c>.</returns>
        public clsSSF Clone()
        {
            clsSSF result = new clsSSF(
                m_KotorVersionIndex);

            result.DialogTlk = m_DialogTlk;

            Array.Copy(
                m_RefArray,
                result.m_RefArray,
                ReferenceCount);

            return result;
        }

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public override string ToString()
        {
            return string.Format(
                "SSF {0} - {1}/{2} assigned references",
                FileVersion,
                AssignedReferenceCount,
                ReferenceCount);
        }

        #endregion
    }
}