// Odyssey SDK: KTSoundInfo.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Globalization;

namespace Odyssey.Classes.Systems.SoundSystem.Resources
{
    /// <summary>
    /// Describes an audio payload contained within a file,
    /// resource archive or proprietary audio container.
    /// </summary>
    [Serializable]
    public class KTSoundInfo
    {
        #region Original Public Fields

        /// <summary>
        /// The size of the playable audio payload in bytes.
        /// </summary>
        public int DataSize;

        /// <summary>
        /// The absolute offset of the playable audio payload
        /// within its containing file or resource archive.
        /// </summary>
        public int DataOffset;

        /// <summary>
        /// The detected audio format identifier.
        /// </summary>
        public string Format;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes an empty audio information instance.
        /// </summary>
        public KTSoundInfo()
        {
            DataSize = 0;
            DataOffset = 0;
            Format = string.Empty;
        }

        /// <summary>
        /// Initializes an audio information instance using
        /// the specified payload boundaries and format.
        /// </summary>
        /// <param name="dataSize">The data size value.</param>
        /// <param name="dataOffset">The data offset value.</param>
        /// <param name="format">The format value.</param>
        public KTSoundInfo(
            int dataSize,
            int dataOffset,
            string format)
        {
            if (dataSize < 0)
            {
                throw new ArgumentOutOfRangeException(
                    "dataSize");
            }

            if (dataOffset < 0)
            {
                throw new ArgumentOutOfRangeException(
                    "dataOffset");
            }

            DataSize = dataSize;
            DataOffset = dataOffset;
            Format = format ?? string.Empty;
        }

        /// <summary>
        /// Initializes a copy of an existing audio
        /// information instance.
        /// </summary>
        /// <param name="source">The source value.</param>
        public KTSoundInfo(KTSoundInfo source)
        {
            if (source == null)
            {
                throw new ArgumentNullException(
                    "source");
            }

            source.Validate();

            DataSize = source.DataSize;
            DataOffset = source.DataOffset;
            Format = source.Format ?? string.Empty;
        }

        #endregion

        #region Payload Properties

        /// <summary>
        /// Gets the absolute ending offset of the audio
        /// payload, exclusive of the final byte.
        /// </summary>
        public long EndOffset
        {
            get
            {
                return (long)DataOffset + DataSize;
            }
        }

        /// <summary>
        /// Determines whether the audio payload contains data.
        /// </summary>
        public bool HasData
        {
            get
            {
                return DataSize > 0;
            }
        }

        /// <summary>
        /// Determines whether the audio payload is empty.
        /// </summary>
        public bool IsEmpty
        {
            get
            {
                return DataSize == 0;
            }
        }

        /// <summary>
        /// Determines whether the stored payload boundaries
        /// are valid.
        /// </summary>
        public bool IsValid
        {
            get
            {
                return DataOffset >= 0 &&
                       DataSize >= 0;
            }
        }

        /// <summary>
        /// Gets the audio payload size in kilobytes.
        /// </summary>
        public double DataSizeKB
        {
            get
            {
                return DataSize / 1024.0;
            }
        }

        /// <summary>
        /// Gets the audio payload size in megabytes.
        /// </summary>
        public double DataSizeMB
        {
            get
            {
                return DataSize / 1048576.0;
            }
        }

        /// <summary>
        /// Determines whether the audio payload begins
        /// at a non-zero absolute file offset.
        /// </summary>
        public bool HasNonZeroOffset
        {
            get
            {
                return DataOffset > 0;
            }
        }

        /// <summary>
        /// Legacy property indicating a non-zero payload
        /// offset. This does not independently establish
        /// whether an audio resource has a proprietary wrapper.
        /// </summary>
        public bool IsWrappedAudio
        {
            get
            {
                return HasNonZeroOffset;
            }
        }

        #endregion

        #region Audio Format Properties

        /// <summary>
        /// Gets the normalized audio format identifier.
        /// </summary>
        public string NormalizedFormat
        {
            get
            {
                return string.IsNullOrWhiteSpace(Format)
                    ? clsSoundFormatInspector.FormatUnknown
                    : Format.Trim().ToUpperInvariant();
            }
        }

        /// <summary>
        /// Determines whether the audio payload is
        /// conventional WAVE audio.
        /// </summary>
        public bool IsWave
        {
            get
            {
                return clsSoundFormatInspector.IsWaveFormat(
                    NormalizedFormat);
            }
        }

        /// <summary>
        /// Determines whether the audio payload has been
        /// identified as MPEG audio.
        /// </summary>
        public bool IsMPEG
        {
            get
            {
                return clsSoundFormatInspector.IsMPEGFormat(
                    NormalizedFormat);
            }
        }

        /// <summary>
        /// Determines whether the audio payload has been
        /// identified as MPEG Layer I audio.
        /// </summary>
        public bool IsMP1
        {
            get
            {
                return MPEGLayer == 1;
            }
        }

        /// <summary>
        /// Determines whether the audio payload has been
        /// identified as MPEG Layer II audio.
        /// </summary>
        public bool IsMP2
        {
            get
            {
                return MPEGLayer == 2;
            }
        }

        /// <summary>
        /// Determines whether the audio payload has been
        /// identified as MPEG Layer III audio.
        /// </summary>
        public bool IsMP3
        {
            get
            {
                return string.Equals(
                           NormalizedFormat,
                           clsSoundFormatInspector.FormatMP3,
                           StringComparison.Ordinal) ||
                       MPEGLayer == 3;
            }
        }

        /// <summary>
        /// Determines whether the audio payload has been
        /// identified as an OGG container.
        /// </summary>
        public bool IsOGG
        {
            get
            {
                return string.Equals(
                    NormalizedFormat,
                    clsSoundFormatInspector.FormatOGG,
                    StringComparison.Ordinal);
            }
        }

        /// <summary>
        /// Determines whether the audio format has been
        /// identified by the sound format inspector.
        /// </summary>
        public bool IsKnownFormat
        {
            get
            {
                return IsWave ||
                       IsMPEG ||
                       IsOGG;
            }
        }

        /// <summary>
        /// Determines whether the audio format is unknown
        /// or unsupported by the format inspector.
        /// </summary>
        public bool IsUnknownFormat
        {
            get
            {
                return !IsKnownFormat;
            }
        }

        /// <summary>
        /// Gets the suggested file extension for the
        /// detected audio payload.
        /// </summary>
        public string FileExtension
        {
            get
            {
                return clsSoundFormatInspector.GetAudioExtension(
                    NormalizedFormat);
            }
        }

        /// <summary>
        /// Gets a human-readable description of the
        /// detected audio format.
        /// </summary>
        public string FormatDescription
        {
            get
            {
                if (IsWave)
                {
                    return "RIFF WAVE Audio";
                }

                if (IsMPEG)
                {
                    string version = MPEGVersion;

                    if (version.Length == 0)
                    {
                        version = "MPEG";
                    }
                    else
                    {
                        version = "MPEG " + version;
                    }

                    switch (MPEGLayer)
                    {
                        case 1:
                            return version + " Layer I Audio";

                        case 2:
                            return version + " Layer II Audio";

                        case 3:
                            return version + " Layer III Audio";

                        default:
                            return version + " Audio";
                    }
                }

                if (IsOGG)
                {
                    return "OGG Audio Container";
                }

                return "Unknown Audio Format";
            }
        }

        #endregion

        #region MPEG Format Properties

        /// <summary>
        /// Gets the original MPEG version identifier.
        ///
        /// 0 = MPEG Version 2.5
        /// 1 = Reserved
        /// 2 = MPEG Version 2
        /// 3 = MPEG Version 1
        ///
        /// Returns -1 when the identifier is unavailable.
        /// </summary>
        public int MPEGVersionID
        {
            get
            {
                int versionID;
                int layerID;

                if (TryGetMPEGIdentifiers(
                    out versionID,
                    out layerID))
                {
                    return versionID;
                }

                return -1;
            }
        }

        /// <summary>
        /// Gets the original MPEG layer identifier.
        ///
        /// 0 = Reserved
        /// 1 = Layer III
        /// 2 = Layer II
        /// 3 = Layer I
        ///
        /// Returns -1 when the identifier is unavailable.
        /// </summary>
        public int MPEGLayerID
        {
            get
            {
                int versionID;
                int layerID;

                if (TryGetMPEGIdentifiers(
                    out versionID,
                    out layerID))
                {
                    return layerID;
                }

                return -1;
            }
        }

        /// <summary>
        /// Gets the human-readable MPEG version number.
        /// </summary>
        public string MPEGVersion
        {
            get
            {
                switch (MPEGVersionID)
                {
                    case 0:
                        return "2.5";

                    case 2:
                        return "2";

                    case 3:
                        return "1";

                    default:
                        return string.Empty;
                }
            }
        }

        /// <summary>
        /// Gets the actual MPEG audio layer number.
        ///
        /// 1 = Layer I
        /// 2 = Layer II
        /// 3 = Layer III
        ///
        /// Returns -1 when the layer is unavailable.
        /// </summary>
        public int MPEGLayer
        {
            get
            {
                if (string.Equals(
                    NormalizedFormat,
                    clsSoundFormatInspector.FormatMP3,
                    StringComparison.Ordinal))
                {
                    return 3;
                }

                switch (MPEGLayerID)
                {
                    case 1:
                        return 3;

                    case 2:
                        return 2;

                    case 3:
                        return 1;

                    default:
                        return -1;
                }
            }
        }

        /// <summary>
        /// Determines whether explicit MPEG version and
        /// layer identifiers are available.
        /// </summary>
        public bool HasMPEGIdentifiers
        {
            get
            {
                int versionID;
                int layerID;

                return TryGetMPEGIdentifiers(
                    out versionID,
                    out layerID);
            }
        }

        #endregion

        #region MPEG Format Identification

        /// <summary>
        /// Extracts MPEG version and layer identifiers from
        /// the original KOTOR audio format description.
        ///
        /// Example: MPEG 3-1
        /// </summary>
        /// <param name="versionID">Receives version id when the operation returns; inspect the result before using this value.</param>
        /// <param name="layerID">Receives layer id when the operation returns; inspect the result before using this value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool TryGetMPEGIdentifiers(
            out int versionID,
            out int layerID)
        {
            versionID = -1;
            layerID = -1;

            string format = NormalizedFormat;

            if (!format.StartsWith(
                "MPEG ",
                StringComparison.Ordinal))
            {
                return false;
            }

            string identifiers =
                format.Substring(5).Trim();

            string[] parts =
                identifiers.Split('-');

            if (parts.Length != 2)
            {
                return false;
            }

            int parsedVersion;
            int parsedLayer;

            if (!int.TryParse(
                parts[0],
                NumberStyles.None,
                CultureInfo.InvariantCulture,
                out parsedVersion))
            {
                return false;
            }

            if (!int.TryParse(
                parts[1],
                NumberStyles.None,
                CultureInfo.InvariantCulture,
                out parsedLayer))
            {
                return false;
            }

            if (parsedVersion < 0 ||
                parsedVersion > 3 ||
                parsedVersion == 1)
            {
                return false;
            }

            if (parsedLayer < 1 ||
                parsedLayer > 3)
            {
                return false;
            }

            versionID = parsedVersion;
            layerID = parsedLayer;

            return true;
        }

        #endregion

        #region Payload Validation

        /// <summary>
        /// Validates the stored audio payload boundaries.
        /// </summary>
        public void Validate()
        {
            if (DataOffset < 0)
            {
                throw new InvalidOperationException(
                    "The audio payload offset cannot be negative.");
            }

            if (DataSize < 0)
            {
                throw new InvalidOperationException(
                    "The audio payload size cannot be negative.");
            }
        }

        /// <summary>
        /// Determines whether the audio payload is contained
        /// entirely within the specified file length.
        /// </summary>
        /// <param name="fileLength">The file length value.</param>
        /// <returns>The value of <c>fileLength &gt;= 0 &amp;&amp; IsValid &amp;&amp; EndOffset &lt;= fileLength</c>.</returns>
        public bool IsWithinFile(long fileLength)
        {
            return fileLength >= 0 &&
                   IsValid &&
                   EndOffset <= fileLength;
        }

        /// <summary>
        /// Determines whether the audio payload is contained
        /// entirely within the specified archive resource.
        /// </summary>
        /// <param name="resourceOffset">The resource offset value.</param>
        /// <param name="resourceLength">The resource length value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool IsWithinResource(
            long resourceOffset,
            long resourceLength)
        {
            if (!IsValid ||
                resourceOffset < 0 ||
                resourceLength < 0)
            {
                return false;
            }

            if (DataOffset < resourceOffset)
            {
                return false;
            }

            long relativeOffset =
                (long)DataOffset - resourceOffset;

            if (relativeOffset > resourceLength)
            {
                return false;
            }

            return DataSize <=
                   resourceLength - relativeOffset;
        }

        /// <summary>
        /// Validates the audio payload against the specified
        /// containing file length.
        /// </summary>
        /// <param name="fileLength">The file length value.</param>
        public void ValidateFileBounds(long fileLength)
        {
            if (fileLength < 0)
            {
                throw new ArgumentOutOfRangeException(
                    "fileLength");
            }

            Validate();

            if (!IsWithinFile(fileLength))
            {
                throw new InvalidOperationException(
                    "The audio payload exceeds the containing file.");
            }
        }

        /// <summary>
        /// Validates the audio payload against the specified
        /// archive resource boundaries.
        /// </summary>
        /// <param name="resourceOffset">The resource offset value.</param>
        /// <param name="resourceLength">The resource length value.</param>
        public void ValidateResourceBounds(
            long resourceOffset,
            long resourceLength)
        {
            if (resourceOffset < 0)
            {
                throw new ArgumentOutOfRangeException(
                    "resourceOffset");
            }

            if (resourceLength < 0)
            {
                throw new ArgumentOutOfRangeException(
                    "resourceLength");
            }

            Validate();

            if (!IsWithinResource(
                resourceOffset,
                resourceLength))
            {
                throw new InvalidOperationException(
                    "The audio payload exceeds the containing resource.");
            }
        }

        #endregion

        #region Resource Offset Operations

        /// <summary>
        /// Gets the audio payload offset relative to the
        /// beginning of its containing archive resource.
        /// </summary>
        /// <param name="resourceOffset">The resource offset value.</param>
        /// <returns>The value of <c>(long)DataOffset - resourceOffset</c>.</returns>
        public long GetRelativeOffset(long resourceOffset)
        {
            if (resourceOffset < 0)
            {
                throw new ArgumentOutOfRangeException(
                    "resourceOffset");
            }

            Validate();

            if (DataOffset < resourceOffset)
            {
                throw new ArgumentException(
                    "The resource offset exceeds the audio payload offset.",
                    "resourceOffset");
            }

            return (long)DataOffset - resourceOffset;
        }

        /// <summary>
        /// Determines whether the audio payload begins after
        /// the beginning of its containing resource.
        /// </summary>
        /// <param name="resourceOffset">The resource offset value.</param>
        /// <returns>The value of <c>GetRelativeOffset(resourceOffset) &gt; 0</c>.</returns>
        public bool HasLeadingData(long resourceOffset)
        {
            return GetRelativeOffset(resourceOffset) > 0;
        }

        /// <summary>
        /// Creates an audio information instance whose offset
        /// is relative to the containing resource.
        /// </summary>
        /// <param name="resourceOffset">The resource offset value.</param>
        /// <returns>The resulting <c>KTSoundInfo</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public KTSoundInfo ToRelativeSoundInfo(
            long resourceOffset)
        {
            long relativeOffset =
                GetRelativeOffset(resourceOffset);

            return new KTSoundInfo(
                DataSize,
                checked((int)relativeOffset),
                Format);
        }

        /// <summary>
        /// Creates an audio information instance using an
        /// absolute offset calculated from a resource base.
        ///
        /// The current DataOffset must be resource-relative.
        /// </summary>
        /// <param name="resourceOffset">The resource offset value.</param>
        /// <returns>The resulting <c>KTSoundInfo</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public KTSoundInfo ToAbsoluteSoundInfo(
            long resourceOffset)
        {
            if (resourceOffset < 0)
            {
                throw new ArgumentOutOfRangeException(
                    "resourceOffset");
            }

            Validate();

            long absoluteOffset = checked(
                resourceOffset + DataOffset);

            if (absoluteOffset > int.MaxValue)
            {
                throw new NotSupportedException(
                    "The absolute audio offset exceeds " +
                    "the supported 32-bit range.");
            }

            return new KTSoundInfo(
                DataSize,
                (int)absoluteOffset,
                Format);
        }

        #endregion

        #region Object Management

        /// <summary>
        /// Resets the audio information to its initial state.
        /// </summary>
        public void Clear()
        {
            DataSize = 0;
            DataOffset = 0;
            Format = string.Empty;
        }

        /// <summary>
        /// Updates the audio information using validated
        /// payload boundaries and a format identifier.
        /// </summary>
        /// <param name="dataSize">The data size value.</param>
        /// <param name="dataOffset">The data offset value.</param>
        /// <param name="format">The format value.</param>
        public void SetSoundInfo(
            int dataSize,
            int dataOffset,
            string format)
        {
            if (dataSize < 0)
            {
                throw new ArgumentOutOfRangeException(
                    "dataSize");
            }

            if (dataOffset < 0)
            {
                throw new ArgumentOutOfRangeException(
                    "dataOffset");
            }

            DataSize = dataSize;
            DataOffset = dataOffset;
            Format = format ?? string.Empty;
        }

        /// <summary>
        /// Creates an independent copy of the current
        /// audio information.
        /// </summary>
        /// <returns>The resulting <c>KTSoundInfo</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public KTSoundInfo Clone()
        {
            return new KTSoundInfo(this);
        }

        /// <summary>
        /// Returns a textual summary of the audio payload.
        /// </summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public override string ToString()
        {
            return string.Format(
                CultureInfo.InvariantCulture,
                "{0} - {1} bytes at offset {2}",
                NormalizedFormat,
                DataSize,
                DataOffset);
        }

        #endregion
    }
}