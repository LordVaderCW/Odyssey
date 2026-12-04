// Odyssey SDK: clsSoundFormatInspector.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.IO;
using System.Text;

namespace Odyssey.Classes.Systems.SoundSystem.Resources
{
    /// <summary>
    /// Provides format identification and payload inspection
    /// for conventional and KOTOR-specific audio resources.
    /// </summary>
    public static class clsSoundFormatInspector
    {
        #region Constants

        /// <summary>Stores the format wave.</summary>
        public const string FormatWave = "WAVE";
        /// <summary>Stores the format mpeg.</summary>
        public const string FormatMPEG = "MPEG";
        /// <summary>Stores the format mp3.</summary>
        public const string FormatMP3 = "MP3";
        /// <summary>Stores the format ogg.</summary>
        public const string FormatOGG = "OGG";
        /// <summary>Stores the format unknown.</summary>
        public const string FormatUnknown = "UNKNOWN";

        /// <summary>Stores the riff header size.</summary>
        private const int RiffHeaderSize = 12;
        /// <summary>Stores the chunk header size.</summary>
        private const int ChunkHeaderSize = 8;

        #endregion

        #region File Inspection

        /// <summary>
        /// Inspects a KOTOR audio file and identifies its
        /// playable audio payload.
        /// </summary>
        /// <param name="filepath">The file-system path used by this operation.</param>
        /// <returns>The value of <c>GetKotorSoundInfo( stream, 0, stream.Length)</c>.</returns>
        public static KTSoundInfo GetKotorSoundInfo(
            string filepath)
        {
            if (string.IsNullOrWhiteSpace(filepath))
            {
                throw new ArgumentException(
                    "An audio file path is required.",
                    "filepath");
            }

            using (FileStream stream = new FileStream(
                filepath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read))
            {
                return GetKotorSoundInfo(
                    stream,
                    0,
                    stream.Length);
            }
        }

        /// <summary>
        /// Inspects an in-memory KOTOR audio resource.
        /// </summary>
        /// <param name="data">The data bytes.</param>
        /// <returns>The value of <c>GetKotorSoundInfo( stream, 0, stream.Length)</c>.</returns>
        public static KTSoundInfo GetKotorSoundInfo(
            byte[] data)
        {
            if (data == null)
            {
                throw new ArgumentNullException("data");
            }

            using (MemoryStream stream =
                new MemoryStream(data, false))
            {
                return GetKotorSoundInfo(
                    stream,
                    0,
                    stream.Length);
            }
        }

        /// <summary>
        /// Inspects an audio resource beginning at the
        /// current stream position.
        /// </summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <returns>The value of <c>GetKotorSoundInfo( stream, stream.Position, stream.Length - stream.Position)</c>.</returns>
        public static KTSoundInfo GetKotorSoundInfo(
            Stream stream)
        {
            ValidateStream(stream);

            return GetKotorSoundInfo(
                stream,
                stream.Position,
                stream.Length - stream.Position);
        }

        /// <summary>
        /// Inspects an audio resource contained within a
        /// bounded region of a stream or resource archive.
        /// Returned offsets are absolute stream offsets.
        /// </summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="resourceOffset">The resource offset value.</param>
        /// <param name="resourceLength">The resource length value.</param>
        /// <returns>The resulting <c>KTSoundInfo</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static KTSoundInfo GetKotorSoundInfo(
            Stream stream,
            long resourceOffset,
            long resourceLength)
        {
            ValidateResourceBounds(
                stream,
                resourceOffset,
                resourceLength);

            long originalPosition = stream.Position;

            try
            {
                long resourceEnd =
                    resourceOffset + resourceLength;

                long riffOffset = FindRiffHeader(
                    stream,
                    resourceOffset,
                    resourceLength);

                if (riffOffset < 0)
                {
                    throw new InvalidDataException(
                        "The sound file does not contain " +
                        "a RIFF header.");
                }

                if (resourceEnd - riffOffset <
                    RiffHeaderSize)
                {
                    throw new InvalidDataException(
                        "The RIFF header is incomplete.");
                }

                stream.Position = riffOffset + 4;

                // The original KOTOR implementation
                // does not use the declared RIFF size.
                ReadUInt32(stream);

                string waveSignature =
                    ReadFourCC(stream);

                if (!string.Equals(
                    waveSignature,
                    "WAVE",
                    StringComparison.Ordinal))
                {
                    throw new InvalidDataException(
                        "The RIFF sound file is not " +
                        "a WAVE file.");
                }

                while (resourceEnd - stream.Position >=
                       ChunkHeaderSize)
                {
                    string chunkName =
                        ReadFourCC(stream);

                    uint chunkSize =
                        ReadUInt32(stream);

                    long chunkOffset =
                        stream.Position;

                    if ((long)chunkSize >
                        resourceEnd - chunkOffset)
                    {
                        throw new InvalidDataException(
                            "The sound file contains an " +
                            "invalid RIFF chunk size.");
                    }

                    long chunkEnd =
                        chunkOffset + chunkSize;

                    if (string.Equals(
                        chunkName,
                        "data",
                        StringComparison.Ordinal))
                    {
                        if (chunkSize == 0)
                        {
                            return InspectWrappedMPEG(
                                stream,
                                chunkOffset,
                                resourceEnd);
                        }

                        return CreateSoundInfo(
                            riffOffset,
                            resourceEnd - riffOffset,
                            FormatWave);
                    }

                    stream.Position = chunkEnd;

                    // RIFF chunks are aligned to
                    // two-byte boundaries.
                    if ((chunkSize & 1U) != 0 &&
                        stream.Position < resourceEnd)
                    {
                        stream.Position++;
                    }
                }

                throw new InvalidDataException(
                    "The sound file does not contain " +
                    "a data chunk.");
            }
            finally
            {
                stream.Position = originalPosition;
            }
        }

        #endregion

        #region General Audio Inspection

        /// <summary>
        /// Identifies conventional audio formats and
        /// KOTOR-specific RIFF-wrapped audio.
        /// </summary>
        /// <param name="filepath">The file-system path used by this operation.</param>
        /// <returns>The value of <c>InspectSound( stream, 0, stream.Length)</c>.</returns>
        public static KTSoundInfo InspectSoundFile(
            string filepath)
        {
            if (string.IsNullOrWhiteSpace(filepath))
            {
                throw new ArgumentException(
                    "An audio file path is required.",
                    "filepath");
            }

            using (FileStream stream = new FileStream(
                filepath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read))
            {
                return InspectSound(
                    stream,
                    0,
                    stream.Length);
            }
        }

        /// <summary>Performs the inspect sound operation.</summary>
        /// <param name="data">The data bytes.</param>
        /// <returns>The value of <c>InspectSound( stream, 0, stream.Length)</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: data.</exception>
        public static KTSoundInfo InspectSound(
            byte[] data)
        {
            if (data == null)
            {
                throw new ArgumentNullException("data");
            }

            using (MemoryStream stream =
                new MemoryStream(data, false))
            {
                return InspectSound(
                    stream,
                    0,
                    stream.Length);
            }
        }

        /// <summary>Performs the inspect sound operation.</summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="resourceOffset">The resource offset value.</param>
        /// <param name="resourceLength">The resource length value.</param>
        /// <returns>The resulting <c>KTSoundInfo</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static KTSoundInfo InspectSound(
            Stream stream,
            long resourceOffset,
            long resourceLength)
        {
            ValidateResourceBounds(
                stream,
                resourceOffset,
                resourceLength);

            long originalPosition = stream.Position;

            try
            {
                stream.Position = resourceOffset;

                int headerLength = (int)Math.Min(
                    resourceLength,
                    12L);

                byte[] header = ReadExactBytes(
                    stream,
                    headerLength);

                // Standard or KOTOR-wrapped WAVE.
                if (HasSignature(header, "RIFF"))
                {
                    return GetKotorSoundInfo(
                        stream,
                        resourceOffset,
                        resourceLength);
                }

                // Conventional OGG audio.
                if (HasSignature(header, "OggS"))
                {
                    return CreateSoundInfo(
                        resourceOffset,
                        resourceLength,
                        FormatOGG);
                }

                // MPEG audio containing an ID3 header.
                if (HasSignature(header, "ID3"))
                {
                    return CreateSoundInfo(
                        resourceOffset,
                        resourceLength,
                        FormatMP3);
                }

                // MPEG audio beginning with a frame.
                if (IsMPEGFrameHeader(header))
                {
                    return CreateSoundInfo(
                        resourceOffset,
                        resourceLength,
                        FormatMP3);
                }

                // Search for an embedded RIFF header
                // following a proprietary wrapper.
                long riffOffset = FindRiffHeader(
                    stream,
                    resourceOffset,
                    resourceLength);

                if (riffOffset >= 0)
                {
                    return GetKotorSoundInfo(
                        stream,
                        resourceOffset,
                        resourceLength);
                }

                return CreateSoundInfo(
                    resourceOffset,
                    resourceLength,
                    FormatUnknown);
            }
            finally
            {
                stream.Position = originalPosition;
            }
        }

        #endregion

        #region MPEG Inspection

        /// <summary>
        /// Identifies MPEG data following a zero-length
        /// RIFF data chunk.
        /// </summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="dataOffset">The data offset value.</param>
        /// <param name="resourceEnd">The resource end value.</param>
        /// <returns>The value of <c>CreateSoundInfo( dataOffset, dataLength, format)</c>.</returns>
        private static KTSoundInfo InspectWrappedMPEG(
            Stream stream,
            long dataOffset,
            long resourceEnd)
        {
            long dataLength =
                resourceEnd - dataOffset;

            string format = FormatMPEG;

            if (dataLength >= 3)
            {
                stream.Position = dataOffset;

                byte[] header =
                    ReadExactBytes(stream, 3);

                // Preserve the original KOTOR Tool
                // MPEG version and layer identifiers.
                int versionID =
                    (header[1] & 0x18) >> 3;

                int layerID =
                    (header[1] & 0x06) >> 1;

                format = string.Format(
                    "MPEG {0}-{1}",
                    versionID,
                    layerID);
            }

            return CreateSoundInfo(
                dataOffset,
                dataLength,
                format);
        }

        /// <summary>
        /// Performs preliminary MPEG frame-header
        /// validation.
        /// </summary>
        /// <param name="header">The header bytes.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static bool IsMPEGFrameHeader(
            byte[] header)
        {
            if (header == null ||
                header.Length < 4)
            {
                return false;
            }

            if (header[0] != 0xFF ||
                (header[1] & 0xE0) != 0xE0)
            {
                return false;
            }

            int versionID =
                (header[1] >> 3) & 0x03;

            int layerID =
                (header[1] >> 1) & 0x03;

            int bitrateIndex =
                (header[2] >> 4) & 0x0F;

            int sampleRateIndex =
                (header[2] >> 2) & 0x03;

            int emphasis =
                header[3] & 0x03;

            return versionID != 1 &&
                   layerID != 0 &&
                   bitrateIndex != 15 &&
                   sampleRateIndex != 3 &&
                   emphasis != 2;
        }

        #endregion

        #region RIFF Inspection

        /// <summary>
        /// Locates the first RIFF signature within
        /// the specified resource boundaries.
        /// </summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="resourceOffset">The resource offset value.</param>
        /// <param name="resourceLength">The resource length value.</param>
        /// <returns>The resulting <c>long</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static long FindRiffHeader(
            Stream stream,
            long resourceOffset,
            long resourceLength)
        {
            ValidateResourceBounds(
                stream,
                resourceOffset,
                resourceLength);

            long originalPosition =
                stream.Position;

            try
            {
                stream.Position = resourceOffset;

                byte[] buffer = new byte[8192];

                byte[] signature =
                    Encoding.ASCII.GetBytes("RIFF");

                int matched = 0;

                long remaining = resourceLength;

                long absolutePosition =
                    resourceOffset;

                while (remaining > 0)
                {
                    int requested = (int)Math.Min(
                        buffer.Length,
                        remaining);

                    int bytesRead = stream.Read(
                        buffer,
                        0,
                        requested);

                    if (bytesRead == 0)
                    {
                        throw new EndOfStreamException(
                            "Unexpected end of audio data.");
                    }

                    for (int index = 0;
                         index < bytesRead;
                         index++)
                    {
                        byte current = buffer[index];

                        if (current == signature[matched])
                        {
                            matched++;

                            if (matched == signature.Length)
                            {
                                return absolutePosition +
                                       index - 3L;
                            }
                        }
                        else
                        {
                            matched =
                                current == signature[0]
                                    ? 1
                                    : 0;
                        }
                    }

                    absolutePosition += bytesRead;

                    remaining -= bytesRead;
                }

                return -1;
            }
            finally
            {
                stream.Position = originalPosition;
            }
        }

        #endregion

        #region Format Identification

        /// <summary>Evaluates the IsWaveFormat predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="format">The format value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static bool IsWaveFormat(
            string format)
        {
            return string.Equals(
                       format,
                       FormatWave,
                       StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(
                       format,
                       "WAV",
                       StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>Evaluates the IsMPEGFormat predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="format">The format value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static bool IsMPEGFormat(
            string format)
        {
            if (string.IsNullOrEmpty(format))
            {
                return false;
            }

            return format.StartsWith(
                       FormatMPEG,
                       StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(
                       format,
                       FormatMP3,
                       StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>Gets audio extension.</summary>
        /// <param name="format">The format value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static string GetAudioExtension(
            string format)
        {
            if (IsWaveFormat(format))
            {
                return ".wav";
            }

            if (IsMPEGFormat(format))
            {
                // MPEG layer identifiers:
                // 1 = Layer III
                // 2 = Layer II
                // 3 = Layer I

                if (format.EndsWith(
                    "-2",
                    StringComparison.Ordinal))
                {
                    return ".mp2";
                }

                if (format.EndsWith(
                    "-3",
                    StringComparison.Ordinal))
                {
                    return ".mp1";
                }

                if (format.EndsWith(
                    "-1",
                    StringComparison.Ordinal) ||
                    string.Equals(
                        format,
                        FormatMP3,
                        StringComparison.OrdinalIgnoreCase))
                {
                    return ".mp3";
                }

                return ".mpeg";
            }

            if (string.Equals(
                format,
                FormatOGG,
                StringComparison.OrdinalIgnoreCase))
            {
                return ".ogg";
            }

            return ".bin";
        }

        #endregion

        #region Binary Reading

        /// <summary>
        /// Reads a four-character ASCII identifier.
        /// </summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <returns>The value of <c>Encoding.ASCII.GetString( ReadExactBytes(stream, 4))</c>.</returns>
        public static string ReadFourCC(
            Stream stream)
        {
            return Encoding.ASCII.GetString(
                ReadExactBytes(stream, 4));
        }

        /// <summary>Reads u int32.</summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <returns>The resulting <c>uint</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static uint ReadUInt32(
            Stream stream)
        {
            byte[] data =
                ReadExactBytes(stream, 4);

            return (uint)data[0] |
                   ((uint)data[1] << 8) |
                   ((uint)data[2] << 16) |
                   ((uint)data[3] << 24);
        }

        /// <summary>Reads exact bytes.</summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="count">The count value.</param>
        /// <returns>The value of <c>buffer</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: stream.</exception>
        /// <exception cref="EndOfStreamException">An explicit check fails: Unexpected end of audio data..</exception>
        private static byte[] ReadExactBytes(
            Stream stream,
            int count)
        {
            if (stream == null)
            {
                throw new ArgumentNullException(
                    "stream");
            }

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
                        "Unexpected end of audio data.");
                }

                offset += bytesRead;
            }

            return buffer;
        }

        /// <summary>Evaluates the HasSignature predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="data">The data bytes.</param>
        /// <param name="signature">The signature value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static bool HasSignature(
            byte[] data,
            string signature)
        {
            if (data == null ||
                data.Length < signature.Length)
            {
                return false;
            }

            for (int index = 0;
                 index < signature.Length;
                 index++)
            {
                if (data[index] !=
                    (byte)signature[index])
                {
                    return false;
                }
            }

            return true;
        }

        #endregion

        #region Validation

        /// <summary>Validates stream.</summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: stream.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: stream.</exception>
        private static void ValidateStream(
            Stream stream)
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
                    "The audio stream must support " +
                    "reading and seeking.",
                    "stream");
            }
        }

        /// <summary>Validates resource bounds.</summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="resourceOffset">The resource offset value.</param>
        /// <param name="resourceLength">The resource length value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: resourceOffset; resourceLength.</exception>
        private static void ValidateResourceBounds(
            Stream stream,
            long resourceOffset,
            long resourceLength)
        {
            ValidateStream(stream);

            if (resourceOffset < 0 ||
                resourceOffset > stream.Length)
            {
                throw new ArgumentOutOfRangeException(
                    "resourceOffset");
            }

            if (resourceLength < 0 ||
                resourceLength >
                stream.Length - resourceOffset)
            {
                throw new ArgumentOutOfRangeException(
                    "resourceLength");
            }
        }

        /// <summary>Creates sound info.</summary>
        /// <param name="dataOffset">The data offset value.</param>
        /// <param name="dataLength">The data length value.</param>
        /// <param name="format">The format value.</param>
        /// <returns>The resulting <c>KTSoundInfo</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="InvalidDataException">An explicit check fails: Invalid audio payload boundaries..</exception>
        /// <exception cref="NotSupportedException">An explicit validation or operation check in this member fails.</exception>
        private static KTSoundInfo CreateSoundInfo(
            long dataOffset,
            long dataLength,
            string format)
        {
            if (dataOffset < 0 ||
                dataLength < 0)
            {
                throw new InvalidDataException(
                    "Invalid audio payload boundaries.");
            }

            if (dataOffset > int.MaxValue ||
                dataLength > int.MaxValue)
            {
                throw new NotSupportedException(
                    "The audio resource exceeds the " +
                    "supported 32-bit offset or size.");
            }

            return new KTSoundInfo(
                (int)dataLength,
                (int)dataOffset,
                format);
        }

        #endregion
    }
}