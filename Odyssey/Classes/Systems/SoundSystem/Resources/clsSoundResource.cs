// Odyssey SDK: clsSoundResource.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.IO;

namespace Odyssey.Classes.Systems.SoundSystem.Resources
{
    #region Sound Resource Source

    /// <summary>
    /// Identifies the origin of an audio resource.
    /// </summary>
    public enum SoundResourceSource
    {
        /// <summary>Selects unknown (0).</summary>
        Unknown = 0,
        /// <summary>Selects biff (1).</summary>
        BIFF = 1,
        /// <summary>Selects override (2).</summary>
        Override = 2,
        /// <summary>Selects stream sounds (3).</summary>
        StreamSounds = 3,
        /// <summary>Selects stream voice (4).</summary>
        StreamVoice = 4,
        /// <summary>Selects stream waves (5).</summary>
        StreamWaves = 5,
        /// <summary>Selects stream music (6).</summary>
        StreamMusic = 6,
        /// <summary>Selects external file (7).</summary>
        ExternalFile = 7
    }

    #endregion

    /// <summary>
    /// Represents an audio resource contained within
    /// a standalone file or game resource archive.
    /// </summary>
    public class clsSoundResource
    {
        #region Private Fields

        /// <summary>Stores the filename.</summary>
        private readonly string m_Filename;
        /// <summary>Stores the source path.</summary>
        private readonly string m_SourcePath;
        /// <summary>Stores the source.</summary>
        private readonly SoundResourceSource m_Source;
        /// <summary>Stores the sound info.</summary>
        private readonly KTSoundInfo m_SoundInfo;
        /// <summary>Stores the kotor version index.</summary>
        private readonly int m_KotorVersionIndex;

        /// <summary>Stores the copy buffer size.</summary>
        private const int CopyBufferSize = 65536;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes an audio resource using its source
        /// file and detected audio payload information.
        /// </summary>
        /// <param name="filename">The file-system path used by this operation.</param>
        /// <param name="sourcePath">The source path value.</param>
        /// <param name="source">The source value.</param>
        /// <param name="soundInfo">The sound info value.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        public clsSoundResource(
            string filename,
            string sourcePath,
            SoundResourceSource source,
            KTSoundInfo soundInfo,
            int kotorVersionIndex)
        {
            if (string.IsNullOrWhiteSpace(filename))
            {
                throw new ArgumentException(
                    "A resource filename is required.",
                    "filename");
            }

            if (string.IsNullOrWhiteSpace(sourcePath))
            {
                throw new ArgumentException(
                    "A resource source path is required.",
                    "sourcePath");
            }

            if (soundInfo == null)
            {
                throw new ArgumentNullException(
                    "soundInfo");
            }

            if (kotorVersionIndex < -1 ||
                kotorVersionIndex > 1)
            {
                throw new ArgumentOutOfRangeException(
                    "kotorVersionIndex");
            }

            soundInfo.Validate();

            m_Filename = Path.GetFileName(filename);
            m_SourcePath = Path.GetFullPath(sourcePath);
            m_Source = source;
            m_SoundInfo = soundInfo.Clone();
            m_KotorVersionIndex = kotorVersionIndex;

            if (string.IsNullOrWhiteSpace(m_Filename) ||
                m_Filename == "." ||
                m_Filename == ".." ||
                m_Filename.IndexOfAny(
                    Path.GetInvalidFileNameChars()) >= 0)
            {
                throw new ArgumentException(
                    "The resource filename is invalid.",
                    "filename");
            }
        }

        #endregion

        #region Resource Properties

        /// <summary>
        /// Gets the original resource filename.
        /// </summary>
        public string Filename
        {
            get
            {
                return m_Filename;
            }
        }

        /// <summary>
        /// Gets the resource reference without its extension.
        /// </summary>
        public string ResRef
        {
            get
            {
                return Path.GetFileNameWithoutExtension(
                    m_Filename);
            }
        }

        /// <summary>
        /// Gets the original resource filename extension.
        /// </summary>
        public string Extension
        {
            get
            {
                return Path.GetExtension(
                    m_Filename);
            }
        }

        /// <summary>
        /// Gets the absolute path of the containing file.
        /// </summary>
        public string SourcePath
        {
            get
            {
                return m_SourcePath;
            }
        }

        /// <summary>
        /// Gets the filename of the containing source file.
        /// </summary>
        public string SourceFilename
        {
            get
            {
                return Path.GetFileName(
                    m_SourcePath);
            }
        }

        /// <summary>
        /// Gets the resource source classification.
        /// </summary>
        public SoundResourceSource Source
        {
            get
            {
                return m_Source;
            }
        }

        /// <summary>
        /// Gets an independent copy of the audio information.
        /// </summary>
        public KTSoundInfo SoundInfo
        {
            get
            {
                return m_SoundInfo.Clone();
            }
        }

        /// <summary>
        /// Gets the associated KOTOR version index.
        /// </summary>
        public int KotorVersionIndex
        {
            get
            {
                return m_KotorVersionIndex;
            }
        }

        /// <summary>
        /// Determines whether the resource is archived.
        /// </summary>
        public bool IsArchived
        {
            get
            {
                return m_Source ==
                    SoundResourceSource.BIFF;
            }
        }

        /// <summary>
        /// Determines whether the resource is a loose file.
        /// </summary>
        public bool IsLooseFile
        {
            get
            {
                return !IsArchived;
            }
        }

        /// <summary>
        /// Determines whether the source file exists.
        /// </summary>
        public bool SourceExists
        {
            get
            {
                return File.Exists(
                    m_SourcePath);
            }
        }

        #endregion

        #region Audio Format Properties

        /// <summary>Gets the audio format.</summary>
        public string AudioFormat
        {
            get
            {
                return m_SoundInfo.NormalizedFormat;
            }
        }

        /// <summary>Gets the audio format description.</summary>
        public string AudioFormatDescription
        {
            get
            {
                return m_SoundInfo.FormatDescription;
            }
        }

        /// <summary>Gets the audio extension.</summary>
        public string AudioExtension
        {
            get
            {
                return m_SoundInfo.FileExtension;
            }
        }

        /// <summary>
        /// Gets the suggested filename for exporting
        /// the detected audio payload.
        /// </summary>
        public string AudioFilename
        {
            get
            {
                return ResRef + AudioExtension;
            }
        }

        /// <summary>Gets the audio data size.</summary>
        public int AudioDataSize
        {
            get
            {
                return m_SoundInfo.DataSize;
            }
        }

        /// <summary>Gets the audio data offset.</summary>
        public int AudioDataOffset
        {
            get
            {
                return m_SoundInfo.DataOffset;
            }
        }

        /// <summary>Gets the audio end offset.</summary>
        public long AudioEndOffset
        {
            get
            {
                return m_SoundInfo.EndOffset;
            }
        }

        /// <summary>Gets the audio size kb.</summary>
        public double AudioSizeKB
        {
            get
            {
                return m_SoundInfo.DataSizeKB;
            }
        }

        /// <summary>Gets the audio size mb.</summary>
        public double AudioSizeMB
        {
            get
            {
                return m_SoundInfo.DataSizeMB;
            }
        }

        /// <summary>Gets whether this object has audio data.</summary>
        public bool HasAudioData
        {
            get
            {
                return m_SoundInfo.HasData;
            }
        }

        /// <summary>Gets whether the known format condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsKnownFormat
        {
            get
            {
                return m_SoundInfo.IsKnownFormat;
            }
        }

        /// <summary>Gets whether the wave condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsWave
        {
            get
            {
                return m_SoundInfo.IsWave;
            }
        }

        /// <summary>Gets whether the mpeg condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsMPEG
        {
            get
            {
                return m_SoundInfo.IsMPEG;
            }
        }

        /// <summary>Gets whether the mp1 condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsMP1
        {
            get
            {
                return m_SoundInfo.IsMP1;
            }
        }

        /// <summary>Gets whether the mp2 condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsMP2
        {
            get
            {
                return m_SoundInfo.IsMP2;
            }
        }

        /// <summary>Gets whether the mp3 condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsMP3
        {
            get
            {
                return m_SoundInfo.IsMP3;
            }
        }

        /// <summary>Gets whether the ogg condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsOGG
        {
            get
            {
                return m_SoundInfo.IsOGG;
            }
        }

        #endregion

        #region Resource Validation

        /// <summary>
        /// Validates the resource against its containing file.
        /// </summary>
        public void Validate()
        {
            using (FileStream stream = OpenSourceFile())
            {
                m_SoundInfo.ValidateFileBounds(
                    stream.Length);
            }
        }

        /// <summary>
        /// Determines whether the resource currently has
        /// valid payload boundaries.
        /// </summary>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool IsValidResource()
        {
            if (!SourceExists)
            {
                return false;
            }

            using (FileStream stream = OpenSourceFile())
            {
                return m_SoundInfo.IsWithinFile(
                    stream.Length);
            }
        }

        #endregion

        #region Resource Reading

        /// <summary>
        /// Reads the playable audio payload into memory.
        /// </summary>
        /// <returns>The value of <c>data</c>.</returns>
        public byte[] ReadData()
        {
            using (FileStream stream = OpenSourceFile())
            {
                m_SoundInfo.ValidateFileBounds(
                    stream.Length);

                stream.Position =
                    m_SoundInfo.DataOffset;

                byte[] data =
                    new byte[m_SoundInfo.DataSize];

                int offset = 0;

                while (offset < data.Length)
                {
                    int bytesRead = stream.Read(
                        data,
                        offset,
                        data.Length - offset);

                    if (bytesRead == 0)
                    {
                        throw new EndOfStreamException(
                            "Unexpected end of audio resource.");
                    }

                    offset += bytesRead;
                }

                return data;
            }
        }

        /// <summary>
        /// Creates an independent in-memory stream
        /// containing the playable audio payload.
        ///
        /// The caller is responsible for disposing the stream.
        /// </summary>
        /// <returns>The resulting <c>MemoryStream</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public MemoryStream OpenAudioStream()
        {
            return new MemoryStream(
                ReadData(),
                false);
        }

        /// <summary>
        /// Copies the playable audio payload to a writable
        /// destination stream without loading the entire
        /// resource into memory.
        ///
        /// The destination stream remains open.
        /// </summary>
        /// <param name="destination">The destination used for I/O. Ownership and final position are not yet documented for this overload.</param>
        public void CopyTo(Stream destination)
        {
            if (destination == null)
            {
                throw new ArgumentNullException(
                    "destination");
            }

            if (!destination.CanWrite)
            {
                throw new ArgumentException(
                    "The destination stream must be writable.",
                    "destination");
            }

            using (FileStream source = OpenSourceFile())
            {
                m_SoundInfo.ValidateFileBounds(
                    source.Length);

                source.Position =
                    m_SoundInfo.DataOffset;

                CopyPayload(
                    source,
                    destination,
                    m_SoundInfo.DataSize);
            }
        }

        /// <summary>Opens source file.</summary>
        /// <returns>The resulting <c>FileStream</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private FileStream OpenSourceFile()
        {
            return new FileStream(
                m_SourcePath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read);
        }

        /// <summary>Copies payload.</summary>
        /// <param name="source">The source used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="destination">The destination used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="length">The length value.</param>
        /// <exception cref="EndOfStreamException">An explicit check fails: Unexpected end of audio resource..</exception>
        private static void CopyPayload(
            Stream source,
            Stream destination,
            long length)
        {
            byte[] buffer =
                new byte[CopyBufferSize];

            long remaining = length;

            while (remaining > 0)
            {
                int requested = (int)Math.Min(
                    buffer.Length,
                    remaining);

                int bytesRead = source.Read(
                    buffer,
                    0,
                    requested);

                if (bytesRead == 0)
                {
                    throw new EndOfStreamException(
                        "Unexpected end of audio resource.");
                }

                destination.Write(
                    buffer,
                    0,
                    bytesRead);

                remaining -= bytesRead;
            }
        }

        #endregion

        #region Resource Extraction

        /// <summary>
        /// Extracts the playable audio payload to the
        /// specified output file.
        /// </summary>
        /// <param name="outputPath">The destination file path. Check this overload&apos;s overwrite behaviour before using an existing file.</param>
        /// <param name="overwrite">Whether an existing output may be replaced. The default is false.</param>
        public void Extract(
            string outputPath,
            bool overwrite = false)
        {
            if (string.IsNullOrWhiteSpace(outputPath))
            {
                throw new ArgumentException(
                    "An output file path is required.",
                    "outputPath");
            }

            string fullPath =
                Path.GetFullPath(outputPath);

            if (string.Equals(
                fullPath,
                m_SourcePath,
                StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "The output file cannot be the source file.");
            }

            if (!overwrite &&
                File.Exists(fullPath))
            {
                throw new IOException(
                    "The output file already exists: " +
                    fullPath);
            }

            string directory =
                Path.GetDirectoryName(fullPath);

            Directory.CreateDirectory(directory);

            string temporaryPath = Path.Combine(
                directory,
                Guid.NewGuid().ToString("N") + ".tmp");

            try
            {
                using (FileStream destination =
                    new FileStream(
                        temporaryPath,
                        FileMode.CreateNew,
                        FileAccess.Write,
                        FileShare.None))
                {
                    CopyTo(destination);

                    destination.Flush(true);
                }

                if (overwrite &&
                    File.Exists(fullPath))
                {
                    File.Replace(
                        temporaryPath,
                        fullPath,
                        null);
                }
                else
                {
                    File.Move(
                        temporaryPath,
                        fullPath);
                }
            }
            finally
            {
                if (File.Exists(temporaryPath))
                {
                    File.Delete(temporaryPath);
                }
            }
        }

        /// <summary>
        /// Extracts the audio payload using its original
        /// resource filename.
        /// </summary>
        /// <param name="outputDirectory">The output directory value.</param>
        /// <param name="overwrite">Whether an existing output may be replaced. The default is false.</param>
        /// <returns>The value of <c>outputPath</c>.</returns>
        public string ExtractOriginalFilename(
            string outputDirectory,
            bool overwrite = false)
        {
            if (string.IsNullOrWhiteSpace(
                outputDirectory))
            {
                throw new ArgumentException(
                    "An output directory is required.",
                    "outputDirectory");
            }

            string outputPath = Path.Combine(
                Path.GetFullPath(outputDirectory),
                Filename);

            Extract(
                outputPath,
                overwrite);

            return outputPath;
        }

        /// <summary>
        /// Extracts the audio payload using the filename
        /// extension appropriate for its detected format.
        /// </summary>
        /// <param name="outputDirectory">The output directory value.</param>
        /// <param name="overwrite">Whether an existing output may be replaced. The default is false.</param>
        /// <returns>The value of <c>outputPath</c>.</returns>
        public string ExtractAudio(
            string outputDirectory,
            bool overwrite = false)
        {
            if (string.IsNullOrWhiteSpace(
                outputDirectory))
            {
                throw new ArgumentException(
                    "An output directory is required.",
                    "outputDirectory");
            }

            string outputPath = Path.Combine(
                Path.GetFullPath(outputDirectory),
                AudioFilename);

            Extract(
                outputPath,
                overwrite);

            return outputPath;
        }

        #endregion

        #region External Audio Resources

        /// <summary>
        /// Creates an audio resource from an external file.
        /// </summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <returns>The resulting <c>clsSoundResource</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static clsSoundResource FromFile(
            string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException(
                    "An audio file path is required.",
                    "filePath");
            }

            KTSoundInfo info =
                clsSoundFormatInspector.InspectSoundFile(
                    filePath);

            return new clsSoundResource(
                Path.GetFileName(filePath),
                filePath,
                SoundResourceSource.ExternalFile,
                info,
                -1);
        }

        #endregion

        #region Object Management

        /// <summary>
        /// Creates an independent copy of this resource
        /// descriptor.
        /// </summary>
        /// <returns>The resulting <c>clsSoundResource</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public clsSoundResource Clone()
        {
            return new clsSoundResource(
                m_Filename,
                m_SourcePath,
                m_Source,
                m_SoundInfo,
                m_KotorVersionIndex);
        }

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public override string ToString()
        {
            return string.Format(
                "{0} | {1} | {2} bytes | {3}",
                Filename,
                AudioFormat,
                AudioDataSize,
                Source);
        }

        #endregion
    }
}