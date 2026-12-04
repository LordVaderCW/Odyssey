using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;

using Odyssey.Classes.Systems.ByteSystem.Storage;

namespace Odyssey.Classes.Systems.ByteSystem.Search
{
    /// <summary>
    /// Provides buffered binary pattern searching
    /// using 64-bit resource addressing.
    /// </summary>
    public static class BytePatternSearch
    {
        public const int DefaultBufferSize =
            64 * 1024;

        public static byte[] BuildFindPattern(
            string text,
            ByteFindMode mode)
        {
            if (text == null)
            {
                throw new ArgumentNullException("text");
            }

            if (text.Length == 0)
            {
                throw new ArgumentException(
                    "The search pattern cannot be empty.",
                    "text");
            }

            switch (mode)
            {
                case ByteFindMode.Hex:
                    return ParseHexPattern(text);

                case ByteFindMode.ANSI:
                    return Encoding.Default.GetBytes(text);

                case ByteFindMode.ASCII:
                    return Encoding.ASCII.GetBytes(text);

                case ByteFindMode.UTF8:
                    return Encoding.UTF8.GetBytes(text);

                case ByteFindMode.Unicode:
                    return Encoding.Unicode.GetBytes(text);

                case ByteFindMode.UnicodeBigEndian:
                    return Encoding.BigEndianUnicode
                        .GetBytes(text);

                case ByteFindMode.Binary:
                    return ParseBinaryPattern(text);

                case ByteFindMode.Decimal:
                    return ParseDecimalPattern(text);

                default:
                    throw new ArgumentOutOfRangeException(
                        "mode");
            }
        }

        public static byte[] ParseHexPattern(string text)
        {
            if (text == null)
            {
                throw new ArgumentNullException("text");
            }

            StringBuilder cleaned =
                new StringBuilder();

            for (int i = 0; i < text.Length; i++)
            {
                char value = text[i];

                if (Char.IsWhiteSpace(value) ||
                    value == ',' ||
                    value == '-' ||
                    value == ':')
                {
                    continue;
                }

                if (value == '0' &&
                    i + 1 < text.Length &&
                    (text[i + 1] == 'x' ||
                     text[i + 1] == 'X'))
                {
                    i++;
                    continue;
                }

                if (!Uri.IsHexDigit(value))
                {
                    throw new FormatException(
                        "The hexadecimal pattern " +
                        "contains an invalid character.");
                }

                cleaned.Append(value);
            }

            if (cleaned.Length == 0 ||
                cleaned.Length % 2 != 0)
            {
                throw new FormatException(
                    "The hexadecimal pattern must " +
                    "contain complete bytes.");
            }

            byte[] result =
                new byte[cleaned.Length / 2];

            string valueText =
                cleaned.ToString();

            for (int i = 0; i < result.Length; i++)
            {
                result[i] = Byte.Parse(
                    valueText.Substring(i * 2, 2),
                    NumberStyles.HexNumber,
                    CultureInfo.InvariantCulture);
            }

            return result;
        }

        public static bool TryParseHexPattern(
            string text,
            out byte[] pattern)
        {
            pattern = new byte[0];

            if (text == null)
            {
                return false;
            }

            try
            {
                pattern = ParseHexPattern(text);
                return true;
            }
            catch (FormatException)
            {
                return false;
            }
        }

        public static byte[] ParseBinaryPattern(string text)
        {
            if (text == null)
            {
                throw new ArgumentNullException("text");
            }

            StringBuilder cleaned =
                new StringBuilder();

            for (int i = 0; i < text.Length; i++)
            {
                char value = text[i];

                if (Char.IsWhiteSpace(value) ||
                    value == ',' ||
                    value == '-')
                {
                    continue;
                }

                if (value != '0' && value != '1')
                {
                    throw new FormatException(
                        "The binary pattern contains " +
                        "an invalid character.");
                }

                cleaned.Append(value);
            }

            if (cleaned.Length == 0 ||
                cleaned.Length % 8 != 0)
            {
                throw new FormatException(
                    "The binary pattern must contain " +
                    "complete eight-bit bytes.");
            }

            byte[] result =
                new byte[cleaned.Length / 8];

            for (int i = 0; i < result.Length; i++)
            {
                int value = 0;

                for (int j = 0; j < 8; j++)
                {
                    value = (value << 1) |
                        (cleaned[i * 8 + j] - '0');
                }

                result[i] = (byte)value;
            }

            return result;
        }

        public static byte[] ParseDecimalPattern(
            string text)
        {
            if (text == null)
            {
                throw new ArgumentNullException("text");
            }

            string[] tokens = text.Split(
                new char[]
                {
                    ' ', '\t', '\r', '\n', ',', ';'
                },
                StringSplitOptions.RemoveEmptyEntries);

            if (tokens.Length == 0)
            {
                throw new FormatException(
                    "The decimal pattern is empty.");
            }

            byte[] result =
                new byte[tokens.Length];

            for (int i = 0; i < tokens.Length; i++)
            {
                byte value;

                if (!Byte.TryParse(
                    tokens[i],
                    NumberStyles.None,
                    CultureInfo.InvariantCulture,
                    out value))
                {
                    throw new FormatException(
                        "Decimal byte values must be " +
                        "between 0 and 255.");
                }

                result[i] = value;
            }

            return result;
        }

        private static int[] BuildPrefixTable(
            byte[] pattern)
        {
            int[] prefix =
                new int[pattern.Length];

            int matched = 0;

            for (int i = 1; i < pattern.Length; i++)
            {
                while (matched > 0 &&
                    pattern[i] != pattern[matched])
                {
                    matched = prefix[matched - 1];
                }

                if (pattern[i] == pattern[matched])
                {
                    matched++;
                }

                prefix[i] = matched;
            }

            return prefix;
        }

        public static long Find(
            IByteDataSource source,
            byte[] pattern,
            long startOffset)
        {
            return Find(
                source,
                pattern,
                startOffset,
                CancellationToken.None);
        }

        public static long Find(
            IByteDataSource source,
            byte[] pattern,
            long startOffset,
            CancellationToken cancellationToken)
        {
            if (source == null)
            {
                throw new ArgumentNullException("source");
            }

            return Find(
                source,
                pattern,
                startOffset,
                source.Length,
                cancellationToken,
                null);
        }

        public static long Find(
            IByteDataSource source,
            byte[] pattern,
            long startOffset,
            long endOffsetExclusive,
            CancellationToken cancellationToken,
            Action<long, long> progress)
        {
            ValidateSearch(
                source,
                pattern,
                startOffset,
                endOffsetExclusive);

            cancellationToken.ThrowIfCancellationRequested();

            byte[] searchPattern =
                (byte[])pattern.Clone();

            long searchLength =
                endOffsetExclusive - startOffset;

            if (searchPattern.LongLength > searchLength)
            {
                return -1L;
            }

            int[] prefix =
                BuildPrefixTable(searchPattern);

            byte[] buffer =
                new byte[DefaultBufferSize];

            long position = startOffset;
            int matched = 0;

            while (position < endOffsetExclusive)
            {
                cancellationToken
                    .ThrowIfCancellationRequested();

                int requested = (int)Math.Min(
                    (long)buffer.Length,
                    endOffsetExclusive - position);

                int read = source.Read(
                    position,
                    buffer,
                    0,
                    requested);

                if (read <= 0)
                {
                    throw new EndOfStreamException();
                }

                for (int i = 0; i < read; i++)
                {
                    if ((i & 4095) == 0)
                    {
                        cancellationToken
                            .ThrowIfCancellationRequested();
                    }

                    while (matched > 0 &&
                        buffer[i] != searchPattern[matched])
                    {
                        matched = prefix[matched - 1];
                    }

                    if (buffer[i] == searchPattern[matched])
                    {
                        matched++;
                    }

                    if (matched == searchPattern.Length)
                    {
                        return position + i -
                            searchPattern.Length + 1L;
                    }
                }

                position += read;

                if (progress != null)
                {
                    progress(
                        position - startOffset,
                        searchLength);
                }
            }

            return -1L;
        }

        public static IList<long> FindAll(
            IByteDataSource source,
            byte[] pattern,
            long startOffset,
            int maximumResults,
            CancellationToken cancellationToken)
        {
            if (source == null)
            {
                throw new ArgumentNullException("source");
            }

            ValidateSearch(
                source,
                pattern,
                startOffset,
                source.Length);

            if (maximumResults <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    "maximumResults");
            }

            byte[] searchPattern =
                (byte[])pattern.Clone();

            int[] prefix =
                BuildPrefixTable(searchPattern);

            List<long> results =
                new List<long>();

            byte[] buffer =
                new byte[DefaultBufferSize];

            long position = startOffset;
            int matched = 0;

            while (position < source.Length)
            {
                cancellationToken
                    .ThrowIfCancellationRequested();

                int requested = (int)Math.Min(
                    (long)buffer.Length,
                    source.Length - position);

                int read = source.Read(
                    position,
                    buffer,
                    0,
                    requested);

                if (read <= 0)
                {
                    throw new EndOfStreamException();
                }

                for (int i = 0; i < read; i++)
                {
                    if ((i & 4095) == 0)
                    {
                        cancellationToken
                            .ThrowIfCancellationRequested();
                    }

                    while (matched > 0 &&
                        buffer[i] != searchPattern[matched])
                    {
                        matched = prefix[matched - 1];
                    }

                    if (buffer[i] == searchPattern[matched])
                    {
                        matched++;
                    }

                    if (matched == searchPattern.Length)
                    {
                        results.Add(
                            position + i -
                            searchPattern.Length + 1L);

                        if (results.Count >= maximumResults)
                        {
                            return results.AsReadOnly();
                        }

                        matched = prefix[matched - 1];
                    }
                }

                position += read;
            }

            return results.AsReadOnly();
        }

        private static void ValidateSearch(
            IByteDataSource source,
            byte[] pattern,
            long startOffset,
            long endOffsetExclusive)
        {
            if (source == null)
            {
                throw new ArgumentNullException("source");
            }

            if (source.IsDisposed)
            {
                throw new ObjectDisposedException(
                    "source");
            }

            if (pattern == null)
            {
                throw new ArgumentNullException("pattern");
            }

            if (pattern.Length == 0)
            {
                throw new ArgumentException(
                    "The search pattern cannot be empty.",
                    "pattern");
            }

            if (startOffset < 0L ||
                startOffset > source.Length)
            {
                throw new ArgumentOutOfRangeException(
                    "startOffset");
            }

            if (endOffsetExclusive < startOffset ||
                endOffsetExclusive > source.Length)
            {
                throw new ArgumentOutOfRangeException(
                    "endOffsetExclusive");
            }
        }
    }
}