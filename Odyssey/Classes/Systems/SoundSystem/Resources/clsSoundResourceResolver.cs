// Odyssey SDK: clsSoundResourceResolver.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;

using Odyssey.Classes.Global.Security;
using Odyssey.Classes.Systems.FileFormats;

namespace Odyssey.Classes.Systems.SoundSystem.Resources
{
    /// <summary>
    /// Resolves audio resources from KOTOR installations,
    /// BIFF archives and streamed audio directories.
    /// </summary>
    public class clsSoundResourceResolver
    {
        #region Constants

        /// <summary>Stores the kotor.</summary>
        public const int Kotor = 0;
        /// <summary>Stores the kotor2.</summary>
        public const int Kotor2 = 1;

        /// <summary>Stores the wave resource type.</summary>
        public const int WaveResourceType = 4;

        /// <summary>Stores the sound archive name.</summary>
        private const string SoundArchiveName = "sounds";

        #endregion

        #region Private Fields

        /// <summary>Stores the game directory.</summary>
        private readonly string m_GameDirectory;
        /// <summary>Stores the kotor version index.</summary>
        private readonly int m_KotorVersionIndex;

        /// <summary>Stores the chitin key.</summary>
        private clsChitinKey m_ChitinKey;

        /// <summary>Stores the sound bif files hash.</summary>
        private Hashtable m_SoundBifFilesHash;

        /// <summary>Stores the sounds bif path.</summary>
        private string m_SoundsBifPath;

        /// <summary>Stores the sounds res info.</summary>
        private BIFFVarRsrcEntryInfo[] m_SoundsResInfo;

        /// <summary>Stores the archive initialized.</summary>
        private bool m_ArchiveInitialized;

        /// <summary>Stores the use override files.</summary>
        private bool m_UseOverrideFiles;

        /// <summary>Stores the prefer override files.</summary>
        private bool m_PreferOverrideFiles;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a resolver for the specified
        /// KOTOR installation.
        /// </summary>
        /// <param name="gameDirectory">The root directory of the selected game installation.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <param name="useOverrideFiles">The use override files value. The default is true.</param>
        public clsSoundResourceResolver(
            string gameDirectory,
            int kotorVersionIndex,
            bool useOverrideFiles = true)
        {
            if (string.IsNullOrWhiteSpace(
                gameDirectory))
            {
                throw new ArgumentException(
                    "A game installation directory is required.",
                    "gameDirectory");
            }

            if (kotorVersionIndex != Kotor &&
                kotorVersionIndex != Kotor2)
            {
                throw new ArgumentOutOfRangeException(
                    "kotorVersionIndex");
            }

            m_GameDirectory =
                Path.GetFullPath(gameDirectory);

            if (!Directory.Exists(m_GameDirectory))
            {
                throw new DirectoryNotFoundException(
                    m_GameDirectory);
            }

            m_KotorVersionIndex =
                kotorVersionIndex;

            m_UseOverrideFiles =
                useOverrideFiles;

            m_PreferOverrideFiles = false;

            m_SoundsBifPath = string.Empty;

            m_SoundBifFilesHash =
                new Hashtable(
                    StringComparer.OrdinalIgnoreCase);

            m_SoundsResInfo =
                new BIFFVarRsrcEntryInfo[0];
        }

        #endregion

        #region Configuration Properties

        /// <summary>Gets the game directory.</summary>
        public string GameDirectory
        {
            get
            {
                return m_GameDirectory;
            }
        }

        /// <summary>Gets the kotor version index.</summary>
        public int KotorVersionIndex
        {
            get
            {
                return m_KotorVersionIndex;
            }
        }

        /// <summary>Gets or sets the use override files.</summary>
        public bool UseOverrideFiles
        {
            get
            {
                return m_UseOverrideFiles;
            }
            set
            {
                m_UseOverrideFiles = value;
            }
        }

        /// <summary>
        /// Determines whether override resources take
        /// precedence over archived resources.
        ///
        /// False preserves the original animation
        /// sound player's BIFF-first behaviour.
        /// </summary>
        public bool PreferOverrideFiles
        {
            get
            {
                return m_PreferOverrideFiles;
            }
            set
            {
                m_PreferOverrideFiles = value;
            }
        }

        /// <summary>Gets the chitin key path.</summary>
        public string ChitinKeyPath
        {
            get
            {
                return Path.Combine(
                    m_GameDirectory,
                    "chitin.key");
            }
        }

        /// <summary>Gets the override directory.</summary>
        public string OverrideDirectory
        {
            get
            {
                return Path.Combine(
                    m_GameDirectory,
                    "Override");
            }
        }

        /// <summary>Gets the stream sounds directory.</summary>
        public string StreamSoundsDirectory
        {
            get
            {
                return Path.Combine(
                    m_GameDirectory,
                    "StreamSounds");
            }
        }

        /// <summary>Gets the stream voice directory.</summary>
        public string StreamVoiceDirectory
        {
            get
            {
                return Path.Combine(
                    m_GameDirectory,
                    "StreamVoice");
            }
        }

        /// <summary>Gets the stream waves directory.</summary>
        public string StreamWavesDirectory
        {
            get
            {
                return Path.Combine(
                    m_GameDirectory,
                    "streamwaves");
            }
        }

        /// <summary>Gets the stream music directory.</summary>
        public string StreamMusicDirectory
        {
            get
            {
                return Path.Combine(
                    m_GameDirectory,
                    "StreamMusic");
            }
        }

        #endregion

        #region Archive Properties

        /// <summary>Gets whether the archive initialized condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsArchiveInitialized
        {
            get
            {
                return m_ArchiveInitialized;
            }
        }

        /// <summary>Gets the sounds bif path.</summary>
        public string SoundsBifPath
        {
            get
            {
                EnsureArchiveInitialized();

                return m_SoundsBifPath;
            }
        }

        /// <summary>Gets the archived sound count.</summary>
        public int ArchivedSoundCount
        {
            get
            {
                EnsureArchiveInitialized();

                return m_SoundBifFilesHash.Count;
            }
        }

        /// <summary>Gets whether this object has sound archive.</summary>
        public bool HasSoundArchive
        {
            get
            {
                EnsureArchiveInitialized();

                return !string.IsNullOrEmpty(
                    m_SoundsBifPath);
            }
        }

        #endregion

        #region Archive Initialization

        /// <summary>
        /// Initializes the KEY and BIFF audio resource index.
        /// </summary>
        public void Initialize()
        {
            EnsureArchiveInitialized();
        }

        /// <summary>Checks archive initialized.</summary>
        /// <exception cref="FileNotFoundException">An explicit check fails: The game KEY file could not be located.; The game sound archive could not be located..</exception>
        /// <exception cref="InvalidDataException">An explicit validation or operation check in this member fails.</exception>
        private void EnsureArchiveInitialized()
        {
            if (m_ArchiveInitialized)
            {
                return;
            }

            if (!File.Exists(ChitinKeyPath))
            {
                throw new FileNotFoundException(
                    "The game KEY file could not be located.",
                    ChitinKeyPath);
            }

            clsChitinKey key =
                new clsChitinKey(
                    ChitinKeyPath);

            BIFFEntry archiveEntry =
                key.GetBifEntry(
                    SoundArchiveName);

            if (archiveEntry == null)
            {
                m_ChitinKey = key;

                m_ArchiveInitialized = true;

                return;
            }

            string archivePath =
                archiveEntry.GetFullPath(
                    m_GameDirectory);

            if (!File.Exists(archivePath))
            {
                throw new FileNotFoundException(
                    "The game sound archive could not be located.",
                    archivePath);
            }

            Hashtable sourceHash =
                key.GetBIFFileHash(
                    SoundArchiveName);

            Hashtable soundHash =
                new Hashtable(
                    StringComparer.OrdinalIgnoreCase);

            if (sourceHash != null)
            {
                foreach (DictionaryEntry entry in sourceHash)
                {
                    string filename =
                        Convert.ToString(entry.Key);

                    if (string.IsNullOrWhiteSpace(
                        filename))
                    {
                        continue;
                    }

                    if (soundHash.ContainsKey(filename))
                    {
                        throw new InvalidDataException(
                            "Duplicate sound resource: " +
                            filename);
                    }

                    soundHash.Add(
                        filename,
                        entry.Value);
                }
            }

            BIFFVarRsrcEntryInfo[] resourceInfo =
                BIFFArchive.GetBIFFResourceInfoList(
                    archivePath);

            m_ChitinKey = key;

            m_SoundsBifPath = archivePath;

            m_SoundBifFilesHash = soundHash;

            m_SoundsResInfo = resourceInfo;

            m_ArchiveInitialized = true;
        }

        /// <summary>
        /// Clears the current resource index.
        /// The index will be rebuilt when required.
        /// </summary>
        public void ClearArchiveCache()
        {
            m_ChitinKey = null;

            m_SoundsBifPath = string.Empty;

            m_SoundBifFilesHash =
                new Hashtable(
                    StringComparer.OrdinalIgnoreCase);

            m_SoundsResInfo =
                new BIFFVarRsrcEntryInfo[0];

            m_ArchiveInitialized = false;
        }

        /// <summary>
        /// Rebuilds the KEY and BIFF resource index.
        /// </summary>
        public void Refresh()
        {
            ClearArchiveCache();

            EnsureArchiveInitialized();
        }

        #endregion

        #region Resource Name Normalization

        /// <summary>
        /// Normalizes an audio resource reference.
        ///
        /// Resource references without extensions are
        /// assigned the conventional WAV extension.
        /// </summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static string NormalizeSoundFileName(
            string resRef)
        {
            if (string.IsNullOrWhiteSpace(resRef))
            {
                return string.Empty;
            }

            string filename = resRef.Trim();

            if (filename == "." ||
                filename == ".." ||
                filename.IndexOfAny(
                    Path.GetInvalidFileNameChars()) >= 0 ||
                filename.IndexOf('\\') >= 0 ||
                filename.IndexOf('/') >= 0)
            {
                throw new ArgumentException(
                    "An audio resource reference must " +
                    "contain a filename only.",
                    "resRef");
            }

            if (Path.GetExtension(filename).Length == 0)
            {
                filename += ".wav";
            }

            return filename;
        }

        #endregion

        #region General Resource Resolution

        /// <summary>
        /// Resolves an audio resource using the configured
        /// archive and loose-file search priority.
        ///
        /// Returns null when the resource cannot be located.
        /// </summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <returns>The resulting <c>clsSoundResource</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public clsSoundResource Resolve(
            string resRef)
        {
            string filename =
                NormalizeSoundFileName(resRef);

            if (filename.Length == 0)
            {
                return null;
            }

            clsSoundResource resource;

            if (UseOverrideFiles &&
                PreferOverrideFiles)
            {
                resource = ResolveOverrideSound(
                    filename);

                if (resource != null)
                {
                    return resource;
                }
            }

            resource = ResolveArchivedSound(
                filename);

            if (resource != null)
            {
                return resource;
            }

            if (UseOverrideFiles &&
                !PreferOverrideFiles)
            {
                resource = ResolveOverrideSound(
                    filename);

                if (resource != null)
                {
                    return resource;
                }
            }

            return ResolveStreamedSound(
                filename);
        }

        /// <summary>
        /// Attempts to resolve an audio resource.
        ///
        /// Returns false for missing resources.
        /// Invalid files and archive errors remain exceptions.
        /// </summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="resource">Receives resource when the operation returns; inspect the result before using this value.</param>
        /// <returns>The value of <c>resource != null</c>.</returns>
        public bool TryResolve(
            string resRef,
            out clsSoundResource resource)
        {
            resource = Resolve(resRef);

            return resource != null;
        }

        /// <summary>
        /// Resolves an audio resource or throws an exception
        /// if it cannot be located.
        /// </summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <returns>The value of <c>resource</c>.</returns>
        public clsSoundResource ResolveRequired(
            string resRef)
        {
            clsSoundResource resource =
                Resolve(resRef);

            if (resource == null)
            {
                throw new FileNotFoundException(
                    "The requested audio resource " +
                    "could not be located.",
                    resRef);
            }

            return resource;
        }

        /// <summary>Performs the resource exists operation.</summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <returns>The value of <c>Resolve(resRef) != null</c>.</returns>
        public bool ResourceExists(
            string resRef)
        {
            return Resolve(resRef) != null;
        }

        #endregion

        #region Archived Sound Resolution

        /// <summary>
        /// Resolves an audio resource directly from
        /// the game's sound BIFF archive.
        /// </summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <returns>The resulting <c>clsSoundResource</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public clsSoundResource ResolveArchivedSound(
            string resRef)
        {
            string filename =
                NormalizeSoundFileName(resRef);

            if (filename.Length == 0)
            {
                return null;
            }

            EnsureArchiveInitialized();

            if (!m_SoundBifFilesHash.ContainsKey(
                filename))
            {
                return null;
            }

            int index = Convert.ToInt32(
                m_SoundBifFilesHash[filename]);

            if (index < 0 ||
                index >= m_SoundsResInfo.Length)
            {
                throw new InvalidDataException(
                    "Invalid BIFF sound resource index.");
            }

            BIFFVarRsrcEntryInfo entry =
                m_SoundsResInfo[index];

            KTSoundInfo info;

            using (FileStream stream =
                new FileStream(
                    m_SoundsBifPath,
                    FileMode.Open,
                    FileAccess.Read,
                    FileShare.Read))
            {
                info =
                    clsSoundFormatInspector.InspectSound(
                        stream,
                        entry.DataOffset,
                        entry.DataLength);

                info.ValidateFileBounds(
                    stream.Length);

                info.ValidateResourceBounds(
                    entry.DataOffset,
                    entry.DataLength);
            }

            return new clsSoundResource(
                filename,
                m_SoundsBifPath,
                SoundResourceSource.BIFF,
                info,
                m_KotorVersionIndex);
        }

        /// <summary>
        /// Determines whether the archive index contains
        /// the specified audio resource.
        /// </summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool ArchivedSoundExists(
            string resRef)
        {
            string filename =
                NormalizeSoundFileName(resRef);

            if (filename.Length == 0)
            {
                return false;
            }

            EnsureArchiveInitialized();

            return m_SoundBifFilesHash.ContainsKey(
                filename);
        }

        /// <summary>
        /// Returns a sorted list of indexed sound filenames.
        /// </summary>
        /// <returns>The value of <c>filenames</c>.</returns>
        public List<string> GetArchivedSoundNames()
        {
            EnsureArchiveInitialized();

            List<string> filenames =
                new List<string>();

            foreach (object key in
                m_SoundBifFilesHash.Keys)
            {
                filenames.Add(
                    Convert.ToString(key));
            }

            filenames.Sort(
                StringComparer.OrdinalIgnoreCase);

            return filenames;
        }

        #endregion

        #region Override Sound Resolution

        /// <summary>
        /// Resolves an audio resource directly from
        /// the game's override directory.
        /// </summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <returns>The resulting <c>clsSoundResource</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public clsSoundResource ResolveOverrideSound(
            string resRef)
        {
            string filename =
                NormalizeSoundFileName(resRef);

            if (filename.Length == 0)
            {
                return null;
            }

            return ResolveLooseFile(
                OverrideDirectory,
                filename,
                SoundResourceSource.Override);
        }

        #endregion

        #region Streamed Sound Resolution

        /// <summary>
        /// Resolves an audio resource from the game's
        /// streamed audio directories.
        /// </summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <returns>The resulting <c>clsSoundResource</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public clsSoundResource ResolveStreamedSound(
            string resRef)
        {
            string filename =
                NormalizeSoundFileName(resRef);

            if (filename.Length == 0)
            {
                return null;
            }

            clsSoundResource resource =
                ResolveLooseFile(
                    StreamSoundsDirectory,
                    filename,
                    SoundResourceSource.StreamSounds);

            if (resource != null)
            {
                return resource;
            }

            if (m_KotorVersionIndex == Kotor2)
            {
                resource = ResolveLooseFile(
                    StreamVoiceDirectory,
                    filename,
                    SoundResourceSource.StreamVoice);

                if (resource != null)
                {
                    return resource;
                }

                resource = ResolveLooseFile(
                    StreamWavesDirectory,
                    filename,
                    SoundResourceSource.StreamWaves);
            }
            else
            {
                resource = ResolveLooseFile(
                    StreamWavesDirectory,
                    filename,
                    SoundResourceSource.StreamWaves);

                if (resource != null)
                {
                    return resource;
                }

                resource = ResolveLooseFile(
                    StreamVoiceDirectory,
                    filename,
                    SoundResourceSource.StreamVoice);
            }

            if (resource != null)
            {
                return resource;
            }

            resource = ResolveLooseFile(
                StreamMusicDirectory,
                filename,
                SoundResourceSource.StreamMusic);

            if (resource != null)
            {
                return resource;
            }

            if (m_KotorVersionIndex == Kotor2)
            {
                resource = ResolveRecursiveFile(
                    StreamVoiceDirectory,
                    filename,
                    SoundResourceSource.StreamVoice);

                if (resource != null)
                {
                    return resource;
                }

                return ResolveRecursiveFile(
                    StreamWavesDirectory,
                    filename,
                    SoundResourceSource.StreamWaves);
            }

            resource = ResolveRecursiveFile(
                StreamWavesDirectory,
                filename,
                SoundResourceSource.StreamWaves);

            if (resource != null)
            {
                return resource;
            }

            return ResolveRecursiveFile(
                StreamVoiceDirectory,
                filename,
                SoundResourceSource.StreamVoice);
        }

        #endregion

        #region Loose File Resolution

        /// <summary>Resolves loose file.</summary>
        /// <param name="directory">The directory value.</param>
        /// <param name="filename">The file-system path used by this operation.</param>
        /// <param name="source">The source value.</param>
        /// <returns>The resulting <c>clsSoundResource</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private clsSoundResource ResolveLooseFile(
            string directory,
            string filename,
            SoundResourceSource source)
        {
            string candidate =
                Path.Combine(
                    directory,
                    filename);

            if (!File.Exists(candidate))
            {
                return null;
            }

            return CreateLooseResource(
                candidate,
                source);
        }

        /// <summary>Resolves recursive file.</summary>
        /// <param name="directory">The directory value.</param>
        /// <param name="filename">The file-system path used by this operation.</param>
        /// <param name="source">The source value.</param>
        /// <returns>The resulting <c>clsSoundResource</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private clsSoundResource ResolveRecursiveFile(
            string directory,
            string filename,
            SoundResourceSource source)
        {
            string candidate =
                FindStreamFile(
                    directory,
                    filename);

            if (candidate.Length == 0)
            {
                return null;
            }

            return CreateLooseResource(
                candidate,
                source);
        }

        /// <summary>Creates loose resource.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="source">The source value.</param>
        /// <returns>The resulting <c>clsSoundResource</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private clsSoundResource CreateLooseResource(
            string filePath,
            SoundResourceSource source)
        {
            KTSoundInfo info =
                clsSoundFormatInspector.InspectSoundFile(
                    filePath);

            return new clsSoundResource(
                Path.GetFileName(filePath),
                filePath,
                source,
                info,
                m_KotorVersionIndex);
        }

        #endregion

        #region Recursive File Discovery

        /// <summary>
        /// Searches a directory hierarchy for an exact
        /// audio filename.
        ///
        /// Reparse-point directories are excluded to
        /// prevent recursive junction traversal.
        /// </summary>
        /// <param name="directory">The directory value.</param>
        /// <param name="filename">The file-system path used by this operation.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static string FindStreamFile(
            string directory,
            string filename)
        {
            if (string.IsNullOrWhiteSpace(directory))
            {
                throw new ArgumentException(
                    "A search directory is required.",
                    "directory");
            }

            filename =
                NormalizeSoundFileName(filename);

            if (filename.Length == 0 ||
                !Directory.Exists(directory))
            {
                return string.Empty;
            }

            Stack<string> pendingDirectories =
                new Stack<string>();

            pendingDirectories.Push(
                Path.GetFullPath(directory));

            while (pendingDirectories.Count > 0)
            {
                string currentDirectory =
                    pendingDirectories.Pop();

                string[] files =
                    Directory.GetFiles(
                        currentDirectory);

                Array.Sort(
                    files,
                    StringComparer.OrdinalIgnoreCase);

                foreach (string file in files)
                {
                    if (string.Equals(
                        Path.GetFileName(file),
                        filename,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        return file;
                    }
                }

                string[] directories =
                    Directory.GetDirectories(
                        currentDirectory);

                Array.Sort(
                    directories,
                    StringComparer.OrdinalIgnoreCase);

                for (int index =
                    directories.Length - 1;
                    index >= 0;
                    index--)
                {
                    FileAttributes attributes =
                        File.GetAttributes(
                            directories[index]);

                    if ((attributes &
                         FileAttributes.ReparsePoint) != 0)
                    {
                        continue;
                    }

                    pendingDirectories.Push(
                        directories[index]);
                }
            }

            return string.Empty;
        }

        #endregion

        #region External Audio Resolution

        /// <summary>
        /// Resolves an audio file independently of the
        /// configured KOTOR installation.
        /// </summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <returns>The value of <c>clsSoundResource.FromFile( filePath)</c>.</returns>
        public static clsSoundResource ResolveExternalFile(
            string filePath)
        {
            return clsSoundResource.FromFile(
                filePath);
        }

        #endregion

        #region Audio Format Inspection

        /// <summary>Performs the inspect sound file operation.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <returns>The value of <c>clsSoundFormatInspector.InspectSoundFile( filePath)</c>.</returns>
        public static KTSoundInfo InspectSoundFile(
            string filePath)
        {
            return clsSoundFormatInspector.InspectSoundFile(
                filePath);
        }

        /// <summary>Gets kotor sound info.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <returns>The value of <c>clsSoundFormatInspector.GetKotorSoundInfo( filePath)</c>.</returns>
        public static KTSoundInfo GetKotorSoundInfo(
            string filePath)
        {
            return clsSoundFormatInspector.GetKotorSoundInfo(
                filePath);
        }

        /// <summary>Performs the inspect sound data operation.</summary>
        /// <param name="data">The data bytes.</param>
        /// <returns>The value of <c>clsSoundFormatInspector.InspectSound( data)</c>.</returns>
        public static KTSoundInfo InspectSoundData(
            byte[] data)
        {
            return clsSoundFormatInspector.InspectSound(
                data);
        }

        #endregion

        #region Resource Extraction

        /// <summary>
        /// Resolves and reads an audio payload into memory.
        /// </summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <returns>The value of <c>ResolveRequired( resRef).ReadData()</c>.</returns>
        public byte[] ReadSoundData(
            string resRef)
        {
            return ResolveRequired(
                resRef).ReadData();
        }

        /// <summary>
        /// Resolves and extracts an audio resource using
        /// the specified destination filename.
        /// </summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="outputPath">The destination file path. Check this overload&apos;s overwrite behaviour before using an existing file.</param>
        /// <param name="overwrite">Whether an existing output may be replaced. The default is false.</param>
        public void ExtractSound(
            string resRef,
            string outputPath,
            bool overwrite = false)
        {
            clsSoundResource resource =
                ResolveRequired(resRef);

            resource.Extract(
                outputPath,
                overwrite);
        }

        /// <summary>
        /// Resolves and extracts an audio resource using
        /// its automatically detected audio extension.
        /// </summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="outputDirectory">The output directory value.</param>
        /// <param name="overwrite">Whether an existing output may be replaced. The default is false.</param>
        /// <returns>The value of <c>resource.ExtractAudio( outputDirectory, overwrite)</c>.</returns>
        public string ExtractAudio(
            string resRef,
            string outputDirectory,
            bool overwrite = false)
        {
            clsSoundResource resource =
                ResolveRequired(resRef);

            return resource.ExtractAudio(
                outputDirectory,
                overwrite);
        }

        #endregion
    }
}