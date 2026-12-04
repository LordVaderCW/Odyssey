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
        private static readonly ByteRange _empty =
            new ByteRange(0L, 0L);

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

        public long StartOffset { get; private set; }

        public long Length { get; private set; }

        public long EndOffset
        {
            get
            {
                return IsEmpty
                    ? -1L
                    : StartOffset + Length - 1L;
            }
        }

        public long EndOffsetExclusive
        {
            get
            {
                return StartOffset + Length;
            }
        }

        public bool IsEmpty
        {
            get
            {
                return Length == 0L;
            }
        }

        public static ByteRange Empty
        {
            get
            {
                return _empty;
            }
        }

        public bool Contains(long offset)
        {
            return !IsEmpty &&
                offset >= StartOffset &&
                offset < EndOffsetExclusive;
        }

        public bool Contains(ByteRange range)
        {
            if (range == null)
            {
                throw new ArgumentNullException("range");
            }

            return range.StartOffset >= StartOffset &&
                range.EndOffsetExclusive <= EndOffsetExclusive;
        }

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

        public bool IsWithin(long dataLength)
        {
            return dataLength >= 0L &&
                StartOffset <= dataLength &&
                EndOffsetExclusive <= dataLength;
        }

        public bool Equals(ByteRange other)
        {
            return other != null &&
                StartOffset == other.StartOffset &&
                Length == other.Length;
        }

        public override bool Equals(object obj)
        {
            return Equals(obj as ByteRange);
        }

        public override int GetHashCode()
        {
            unchecked
            {
                return
                    (StartOffset.GetHashCode() * 397) ^
                    Length.GetHashCode();
            }
        }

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