using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using Odyssey.Classes.Global.Shared;

namespace Odyssey.Classes.Global.Security
{
    [Serializable]
    public class KeyEntry
    {
        #region Constants

        public const int EntrySize = 22;

        public const int ResRefSize = 16;

        #endregion

        #region Fields

        public int index;

        public string ResRef;

        public short ResourceType;

        public int ResID;

        #endregion

        #region Constructors

        public KeyEntry(
            string sResRef,
            short iResourceType,
            int iResID)
        {
            this.ResRef = sResRef;

            this.ResourceType = iResourceType;

            this.ResID = iResID;
        }

        public KeyEntry(
            int index,
            FileStream fs,
            int offset)
            : this(index, (Stream)fs, offset)
        {
        }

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

        public string text
        {
            get
            {
                return this.ResRef;
            }
        }

        public int BifIndex
        {
            get
            {
                return (int)(
                    unchecked((uint)this.ResID) >> 20);
            }
        }

        public int ResourceIndex
        {
            get
            {
                return (int)(
                    unchecked((uint)this.ResID) &
                    0x000FFFFF);
            }
        }

        public int ResourceTypeID
        {
            get
            {
                return unchecked(
                    (ushort)this.ResourceType);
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
                return this.ResRef +
                       "." +
                       this.Extension;
            }
        }

        #endregion

        #region Binary Entry Parsing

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

        private static short GetInt16FromArray(
            byte[] data,
            int offset)
        {
            return unchecked((short)(
                data[offset] |
                (data[offset + 1] << 8)));
        }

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

        public override string ToString()
        {
            return this.Filename;
        }

        #endregion
    }
}
