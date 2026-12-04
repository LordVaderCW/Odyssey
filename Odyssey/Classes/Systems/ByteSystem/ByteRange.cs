// Odyssey SDK: ByteRange.cs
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
    /// Represents an immutable 64-bit binary resource range.
    /// </summary>
    [Serializable]
    public sealed class ByteRange : IEquatable<ByteRange>
    {
        /// <summary>Stores the empty.</summary>
        private static readonly ByteRange _empty =
            new ByteRange(0L, 0L);

        /// <summary>Initializes a new instance of <c>ByteRange</c>.</summary>
        /// <param name="startOffset">The start offset value.</param>
        /// <param name="length">The length value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: startOffset; length.</exception>
        public ByteRange(long startOffset, long length)
        {
            if (startOffset < 0L)
            {
                throw new ArgumentOutOfRangeException(
                    "startOffset");
            }

            if (length < 0L ||
                length > Int64.MaxValue - startOffset)
            {
                throw new ArgumentOutOfRangeException(
                    "length");
            }

            StartOffset = startOffset;
            Length = length;
        }

        /// <summary>Gets the start offset.</summary>
        public long StartOffset { get; private set; }

        /// <summary>Gets the length.</summary>
        public long Length { get; private set; }

        /// <summary>Gets the end offset.</summary>
        public long EndOffset
        {
            get
            {
                return IsEmpty
                    ? -1L
                    : StartOffset + Length - 1L;
            }
        }

        /// <summary>Gets the end offset exclusive.</summary>
        public long EndOffsetExclusive
        {
            get
            {
                return StartOffset + Length;
            }
        }

        /// <summary>Gets whether the empty condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsEmpty
        {
            get
            {
                return Length == 0L;
            }
        }

        /// <summary>Gets the empty.</summary>
        public static ByteRange Empty
        {
            get
            {
                return _empty;
            }
        }

        /// <summary>Performs the contains operation.</summary>
        /// <param name="offset">The offset value.</param>
        /// <returns>The value of <c>!IsEmpty &amp;&amp; offset &gt;= StartOffset &amp;&amp; offset &lt; EndOffsetExclusive</c>.</returns>
        public bool Contains(long offset)
        {
            return !IsEmpty &&
                offset >= StartOffset &&
                offset < EndOffsetExclusive;
        }

        /// <summary>Performs the contains operation.</summary>
        /// <param name="range">The range value.</param>
        /// <returns>The value of <c>range.StartOffset &gt;= StartOffset &amp;&amp; range.EndOffsetExclusive &lt;= EndOffsetExclusive</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: range.</exception>
        public bool Contains(ByteRange range)
        {
            if (range == null)
            {
                throw new ArgumentNullException("range");
            }

            return range.StartOffset >= StartOffset &&
                range.EndOffsetExclusive <= EndOffsetExclusive;
        }

        /// <summary>Performs the intersects operation.</summary>
        /// <param name="range">The range value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: range.</exception>
        public bool Intersects(ByteRange range)
        {
            if (range == null)
            {
                throw new ArgumentNullException("range");
            }

            return !IsEmpty &&
                !range.IsEmpty &&
                StartOffset < range.EndOffsetExclusive &&
                range.StartOffset < EndOffsetExclusive;
        }

        /// <summary>Performs the intersection operation.</summary>
        /// <param name="range">The range value.</param>
        /// <returns>The resulting <c>ByteRange</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: range.</exception>
        public ByteRange Intersection(ByteRange range)
        {
            if (range == null)
            {
                throw new ArgumentNullException("range");
            }

            if (!Intersects(range))
            {
                return Empty;
            }

            long start = Math.Max(
                StartOffset,
                range.StartOffset);

            long end = Math.Min(
                EndOffsetExclusive,
                range.EndOffsetExclusive);

            return new ByteRange(start, end - start);
        }

        /// <summary>Evaluates the IsWithin predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="dataLength">The data length value.</param>
        /// <returns>The value of <c>dataLength &gt;= 0L &amp;&amp; StartOffset &lt;= dataLength &amp;&amp; EndOffsetExclusive &lt;= dataLength</c>.</returns>
        public bool IsWithin(long dataLength)
        {
            return dataLength >= 0L &&
                StartOffset <= dataLength &&
                EndOffsetExclusive <= dataLength;
        }

        /// <summary>Performs the equals operation.</summary>
        /// <param name="other">The other value.</param>
        /// <returns>The value of <c>other != null &amp;&amp; StartOffset == other.StartOffset &amp;&amp; Length == other.Length</c>.</returns>
        public bool Equals(ByteRange other)
        {
            return other != null &&
                StartOffset == other.StartOffset &&
                Length == other.Length;
        }

        /// <summary>Performs the equals operation.</summary>
        /// <param name="obj">The obj value.</param>
        /// <returns>The value of <c>Equals(obj as ByteRange)</c>.</returns>
        public override bool Equals(object obj)
        {
            return Equals(obj as ByteRange);
        }

        /// <summary>Returns a hash code for this object's equality comparison.</summary>
        /// <returns>The value of <c>(StartOffset.GetHashCode() * 397) ^ Length.GetHashCode()</c>.</returns>
        public override int GetHashCode()
        {
            unchecked
            {
                return
                    (StartOffset.GetHashCode() * 397) ^
                    Length.GetHashCode();
            }
        }

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public override string ToString()
        {
            if (IsEmpty)
            {
                return "Empty";
            }

            return String.Format(
                CultureInfo.InvariantCulture,
                "0x{0:X16}-0x{1:X16}",
                StartOffset,
                EndOffset);
        }
    }
}