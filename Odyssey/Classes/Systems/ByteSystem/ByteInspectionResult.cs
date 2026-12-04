using System;
using System.Globalization;

namespace Odyssey.Classes.Systems.ByteSystem
{
    /// <summary>
    /// Represents an immutable inspection result
    /// for a binary resource offset.
    /// </summary>
    public sealed class ByteInspectionResult
    {
        private readonly byte[] _bytes;

        public ByteInspectionResult(
            long offset,
            byte[] bytes,
            ByteOrder byteOrder)
        {
            if (offset < 0L)
            {
                throw new ArgumentOutOfRangeException(
                    "offset");
            }

            if (bytes == null)
            {
                throw new ArgumentNullException("bytes");
            }

            if (bytes.Length == 0)
            {
                throw new ArgumentException(
                    "At least one byte is required.",
                    "bytes");
            }

            if (!Enum.IsDefined(
                typeof(ByteOrder), byteOrder))
            {
                throw new ArgumentOutOfRangeException(
                    "byteOrder");
            }

            Offset = offset;
            ByteOrder = byteOrder;

            _bytes = (byte[])bytes.Clone();
        }

        public long Offset { get; private set; }

        public ByteOrder ByteOrder { get; private set; }

        public int AvailableBytes
        {
            get { return _bytes.Length; }
        }

        public byte UInt8
        {
            get { return _bytes[0]; }
        }

        public sbyte Int8
        {
            get { return unchecked((sbyte)_bytes[0]); }
        }

        public ushort? UInt16
        {
            get
            {
                return AvailableBytes >= 2
                    ? (ushort?)BitConverter.ToUInt16(
                        GetOrderedBytes(2), 0)
                    : null;
            }
        }

        public short? Int16
        {
            get
            {
                return AvailableBytes >= 2
                    ? (short?)BitConverter.ToInt16(
                        GetOrderedBytes(2), 0)
                    : null;
            }
        }

        public uint? UInt32
        {
            get
            {
                return AvailableBytes >= 4
                    ? (uint?)BitConverter.ToUInt32(
                        GetOrderedBytes(4), 0)
                    : null;
            }
        }

        public int? Int32
        {
            get
            {
                return AvailableBytes >= 4
                    ? (int?)BitConverter.ToInt32(
                        GetOrderedBytes(4), 0)
                    : null;
            }
        }

        public ulong? UInt64
        {
            get
            {
                return AvailableBytes >= 8
                    ? (ulong?)BitConverter.ToUInt64(
                        GetOrderedBytes(8), 0)
                    : null;
            }
        }

        public long? Int64
        {
            get
            {
                return AvailableBytes >= 8
                    ? (long?)BitConverter.ToInt64(
                        GetOrderedBytes(8), 0)
                    : null;
            }
        }

        public float? Single
        {
            get
            {
                return AvailableBytes >= 4
                    ? (float?)BitConverter.ToSingle(
                        GetOrderedBytes(4), 0)
                    : null;
            }
        }

        public double? Double
        {
            get
            {
                return AvailableBytes >= 8
                    ? (double?)BitConverter.ToDouble(
                        GetOrderedBytes(8), 0)
                    : null;
            }
        }

        public string OffsetHex
        {
            get
            {
                return "0x" + Offset.ToString(
                    "X16",
                    CultureInfo.InvariantCulture);
            }
        }

        public string Hex
        {
            get
            {
                return UInt8.ToString(
                    "X2",
                    CultureInfo.InvariantCulture);
            }
        }

        public string Binary
        {
            get
            {
                return Convert.ToString(
                    UInt8, 2).PadLeft(8, '0');
            }
        }

        public char Ascii
        {
            get
            {
                return ToPrintableAscii(UInt8);
            }
        }

        public ByteClassification Classification
        {
            get
            {
                return Classify(UInt8);
            }
        }

        public byte[] GetBytes()
        {
            return (byte[])_bytes.Clone();
        }

        private byte[] GetOrderedBytes(int count)
        {
            byte[] result = new byte[count];

            Buffer.BlockCopy(
                _bytes, 0, result, 0, count);

            bool requestedLittleEndian =
                ByteOrder ==
                ByteOrder.LittleEndian;

            if (requestedLittleEndian !=
                BitConverter.IsLittleEndian)
            {
                Array.Reverse(result);
            }

            return result;
        }

        public static char ToPrintableAscii(byte value)
        {
            return value >= 32 && value <= 126
                ? (char)value
                : '.';
        }

        public static ByteClassification Classify(byte value)
        {
            ByteClassification result =
                ByteClassification.None;

            if (value == 0)
            {
                result |= ByteClassification.Null;
            }

            if (value < 32 || value == 127)
            {
                result |= ByteClassification.Control;
            }

            if (value >= 128)
            {
                result |= ByteClassification.HighAscii;
            }

            if (value >= 32 && value <= 126)
            {
                result |=
                    ByteClassification.PrintableAscii;
            }
            else
            {
                result |=
                    ByteClassification.NonPrintable;
            }

            if (value == 32 ||
                (value >= 9 && value <= 13))
            {
                result |= ByteClassification.Whitespace;
            }

            if (value >= 48 && value <= 57)
            {
                result |= ByteClassification.Numeric;
            }

            if ((value >= 65 && value <= 90) ||
                (value >= 97 && value <= 122))
            {
                result |= ByteClassification.Alphabetic;
            }

            if ((value >= 33 && value <= 47) ||
                (value >= 58 && value <= 64) ||
                (value >= 91 && value <= 96) ||
                (value >= 123 && value <= 126))
            {
                result |= ByteClassification.Punctuation;
            }

            return result;
        }

        public override string ToString()
        {
            return OffsetHex + ": " + Hex;
        }
    }
}