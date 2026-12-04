// Odyssey SDK: clsKeyEntry.cs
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

namespace Odyssey.Classes.Global.Security
{
    /// <summary>Provides key entry functionality in the Odyssey.Classes.Global.Security namespace.</summary>
    [Serializable]
    public class KeyEntry
    {
        #region Constants

        /// <summary>Stores the entry size.</summary>
        public const int EntrySize = 22;

        /// <summary>Stores the res ref size.</summary>
        public const int ResRefSize = 16;

        #endregion

        #region Fields

        /// <summary>Stores the index.</summary>
        public int index;

        /// <summary>Stores the res ref.</summary>
        public string ResRef;

        /// <summary>Stores the resource type.</summary>
        public short ResourceType;

        /// <summary>Stores the res id.</summary>
        public int ResID;

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>KeyEntry</c>.</summary>
        /// <param name="sResRef">The s res ref value.</param>
        /// <param name="iResourceType">The i resource type value.</param>
        /// <param name="iResID">The i res id value.</param>
        public KeyEntry(
            string sResRef,
            short iResourceType,
            int iResID)
        {
            this.ResRef = sResRef;

            this.ResourceType = iResourceType;

            this.ResID = iResID;
        }

        /// <summary>Initializes a new instance of <c>KeyEntry</c>.</summary>
        /// <param name="index">The index value.</param>
        /// <param name="fs">The fs used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="offset">The offset value.</param>
        public KeyEntry(
            int index,
            FileStream fs,
            int offset)
            : this(index, (Stream)fs, offset)
        {
        }

        /// <summary>Initializes a new instance of <c>KeyEntry</c>.</summary>
        /// <param name="index">The index value.</param>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="offset">The offset value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: stream.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: stream.</exception>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: offset.</exception>
        /// <exception cref="EndOfStreamException">An explicit check fails: The KEY entry exceeds the stream boundary.; The KEY entry is incomplete..</exception>
        public KeyEntry(
            int index,
            Stream stream,
            int offset)
        {
            if (stream == null)
            {
                throw new ArgumentNullException("stream");
            }

            if (!stream.CanRead || !stream.CanSeek)
            {
                throw new ArgumentException(
                    "The supplied stream must support " +
                    "reading and seeking.",
                    "stream");
            }

            if (offset < 0)
            {
                throw new ArgumentOutOfRangeException(
                    "offset");
            }

            if ((long)offset + EntrySize > stream.Length)
            {
                throw new EndOfStreamException(
                    "The KEY entry exceeds the stream boundary.");
            }

            byte[] data = new byte[EntrySize];

            stream.Seek(
                offset,
                SeekOrigin.Begin);

            int totalBytesRead = 0;

            while (totalBytesRead < EntrySize)
            {
                int bytesRead = stream.Read(
                    data,
                    totalBytesRead,
                    EntrySize - totalBytesRead);

                if (bytesRead == 0)
                {
                    throw new EndOfStreamException(
                        "The KEY entry is incomplete.");
                }

                totalBytesRead += bytesRead;
            }

            this.index = index;

            this.ReadEntry(data, 0);
        }

        /// <summary>Initializes a new instance of <c>KeyEntry</c>.</summary>
        /// <param name="index">The index value.</param>
        /// <param name="data">The data bytes.</param>
        /// <param name="offset">The offset value.</param>
        public KeyEntry(
            int index,
            byte[] data,
            int offset)
        {
            this.index = index;

            this.ReadEntry(data, offset);
        }

        #endregion

        #region Properties

        /// <summary>Gets the text.</summary>
        public string text
        {
            get
            {
                return this.ResRef;
            }
        }

        /// <summary>Gets the bif index.</summary>
        public int BifIndex
        {
            get
            {
                return (int)(
                    unchecked((uint)this.ResID) >> 20);
            }
        }

        /// <summary>Gets the resource index.</summary>
        public int ResourceIndex
        {
            get
            {
                return (int)(
                    unchecked((uint)this.ResID) &
                    0x000FFFFF);
            }
        }

        /// <summary>Gets the resource type id.</summary>
        public int ResourceTypeID
        {
            get
            {
                return unchecked(
                    (ushort)this.ResourceType);
            }
        }

        /// <summary>Gets the extension.</summary>
        public string Extension
        {
            get
            {
                return ResourceTypeRegistry.GetExtension(
                    this.ResourceTypeID);
            }
        }

        /// <summary>Gets the filename.</summary>
        public string Filename
        {
            get
            {
                return this.ResRef +
                       "." +
                       this.Extension;
            }
        }

        #endregion

        #region Binary Entry Parsing

        /// <summary>Reads entry.</summary>
        /// <param name="data">The data bytes.</param>
        /// <param name="offset">The offset value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: data.</exception>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: offset.</exception>
        /// <exception cref="InvalidDataException">An explicit check fails: The KEY entry exceeds the data boundary..</exception>
        private void ReadEntry(
            byte[] data,
            int offset)
        {
            if (data == null)
            {
                throw new ArgumentNullException("data");
            }

            if (offset < 0)
            {
                throw new ArgumentOutOfRangeException(
                    "offset");
            }

            if ((long)offset + EntrySize > data.LongLength)
            {
                throw new InvalidDataException(
                    "The KEY entry exceeds the data boundary.");
            }

            int length = 0;

            while (length < ResRefSize &&
                   data[offset + length] != 0)
            {
                length++;
            }

            this.ResRef = Encoding.ASCII.GetString(
                data,
                offset,
                length);

            this.ResourceType = GetInt16FromArray(
                data,
                offset + 16);

            this.ResID = GetInt32FromArray(
                data,
                offset + 18);
        }

        #endregion

        #region Binary Conversion

        /// <summary>Gets int16 from array.</summary>
        /// <param name="data">The data bytes.</param>
        /// <param name="offset">The offset value.</param>
        /// <returns>The value of <c>unchecked((short)( data[offset] | (data[offset + 1] &lt;&lt; 8)))</c>.</returns>
        private static short GetInt16FromArray(
            byte[] data,
            int offset)
        {
            return unchecked((short)(
                data[offset] |
                (data[offset + 1] << 8)));
        }

        /// <summary>Gets int32 from array.</summary>
        /// <param name="data">The data bytes.</param>
        /// <param name="offset">The offset value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static int GetInt32FromArray(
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

        #region Binary Serialization

        /// <summary>Performs the to byte array operation.</summary>
        /// <returns>The value of <c>data</c>.</returns>
        /// <exception cref="InvalidDataException">An explicit validation or operation check in this member fails.</exception>
        public byte[] ToByteArray()
        {
            string resourceReference =
                this.ResRef ?? string.Empty;

            if (resourceReference.Length > ResRefSize)
            {
                throw new InvalidDataException(
                    "A resource reference cannot exceed " +
                    "16 bytes.");
            }

            for (int i = 0;
                i < resourceReference.Length;
                i++)
            {
                if (resourceReference[i] > 127 ||
                    resourceReference[i] == '\0')
                {
                    throw new InvalidDataException(
                        "Resource references must contain " +
                        "valid ASCII characters.");
                }
            }

            byte[] data = new byte[EntrySize];

            byte[] resourceReferenceData =
                Encoding.ASCII.GetBytes(
                    resourceReference);

            Array.Copy(
                resourceReferenceData,
                0,
                data,
                0,
                resourceReferenceData.Length);

            ushort resourceType =
                unchecked((ushort)this.ResourceType);

            uint resourceID =
                unchecked((uint)this.ResID);

            data[16] = (byte)(resourceType & 0xFF);

            data[17] = (byte)(
                (resourceType >> 8) & 0xFF);

            data[18] = (byte)(resourceID & 0xFF);

            data[19] = (byte)(
                (resourceID >> 8) & 0xFF);

            data[20] = (byte)(
                (resourceID >> 16) & 0xFF);

            data[21] = (byte)(
                (resourceID >> 24) & 0xFF);

            return data;
        }

        #endregion

        #region Overrides

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The value of <c>this.Filename</c>.</returns>
        public override string ToString()
        {
            return this.Filename;
        }

        #endregion
    }
}
