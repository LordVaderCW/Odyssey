// Odyssey SDK: ByteInspectionResult.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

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
        /// <summary>Stores the bytes.</summary>
        private readonly byte[] _bytes;

        /// <summary>Initializes a new instance of <c>ByteInspectionResult</c>.</summary>
        /// <param name="offset">The offset value.</param>
        /// <param name="bytes">The bytes bytes.</param>
        /// <param name="byteOrder">The byte order value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: offset; byteOrder.</exception>
        /// <exception cref="ArgumentNullException">An explicit check fails: bytes.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: At least one byte is required..</exception>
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

        /// <summary>Gets the offset.</summary>
        public long Offset { get; private set; }

        /// <summary>Gets the byte order.</summary>
        public ByteOrder ByteOrder { get; private set; }

        /// <summary>Gets the available bytes.</summary>
        public int AvailableBytes
        {
            get { return _bytes.Length; }
        }

        /// <summary>Gets the u int8.</summary>
        public byte UInt8
        {
            get { return _bytes[0]; }
        }

        /// <summary>Gets the int8.</summary>
        public sbyte Int8
        {
            get { return unchecked((sbyte)_bytes[0]); }
        }

        /// <summary>Gets the u int16.</summary>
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

        /// <summary>Gets the int16.</summary>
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

        /// <summary>Gets the u int32.</summary>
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

        /// <summary>Gets the int32.</summary>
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

        /// <summary>Gets the u int64.</summary>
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

        /// <summary>Gets the int64.</summary>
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

        /// <summary>Gets the single.</summary>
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

        /// <summary>Gets the double.</summary>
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

        /// <summary>Gets the offset hex.</summary>
        public string OffsetHex
        {
            get
            {
                return "0x" + Offset.ToString(
                    "X16",
                    CultureInfo.InvariantCulture);
            }
        }

        /// <summary>Gets the hex.</summary>
        public string Hex
        {
            get
            {
                return UInt8.ToString(
                    "X2",
                    CultureInfo.InvariantCulture);
            }
        }

        /// <summary>Gets the binary.</summary>
        public string Binary
        {
            get
            {
                return Convert.ToString(
                    UInt8, 2).PadLeft(8, '0');
            }
        }

        /// <summary>Gets the ascii.</summary>
        public char Ascii
        {
            get
            {
                return ToPrintableAscii(UInt8);
            }
        }

        /// <summary>Gets the classification.</summary>
        public ByteClassification Classification
        {
            get
            {
                return Classify(UInt8);
            }
        }

        /// <summary>Gets bytes.</summary>
        /// <returns>The value of <c>(byte[])_bytes.Clone()</c>.</returns>
        public byte[] GetBytes()
        {
            return (byte[])_bytes.Clone();
        }

        /// <summary>Gets ordered bytes.</summary>
        /// <param name="count">The count value.</param>
        /// <returns>The value of <c>result</c>.</returns>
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

        /// <summary>Performs the to printable ascii operation.</summary>
        /// <param name="value">The value value.</param>
        /// <returns>The value of <c>value &gt;= 32 &amp;&amp; value &lt;= 126 ? (char)value : &apos;.&apos;</c>.</returns>
        public static char ToPrintableAscii(byte value)
        {
            return value >= 32 && value <= 126
                ? (char)value
                : '.';
        }

        /// <summary>Performs the classify operation.</summary>
        /// <param name="value">The value value.</param>
        /// <returns>The value of <c>result</c>.</returns>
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

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The value of <c>OffsetHex + &quot;: &quot; + Hex</c>.</returns>
        public override string ToString()
        {
            return OffsetHex + ": " + Hex;
        }
    }
}