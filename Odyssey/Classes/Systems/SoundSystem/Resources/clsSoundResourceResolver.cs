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

        public const int Kotor = 0;
        public const int Kotor2 = 1;

        public const int WaveResourceType = 4;

        private const string SoundArchiveName = "sounds";

        #endregion

        #region Private Fields

        private readonly string m_GameDirectory;
        private readonly int m_KotorVersionIndex;

        private clsChitinKey m_ChitinKey;

        private Hashtable m_SoundBifFilesHash;

        private string m_SoundsBifPath;

        private BIFFVarRsrcEntryInfo[] m_SoundsResInfo;

        private bool m_ArchiveInitialized;

        private bool m_UseOverrideFiles;

        private bool m_PreferOverrideFiles;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a resolver for the specified
        /// KOTOR installation.
        /// </summary>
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

        public string GameDirectory
        {
            get
            {
                return m_GameDirectory;
            }
        }

        public int KotorVersionIndex
        {
            get
            {
                return m_KotorVersionIndex;
            }
        }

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

        public string ChitinKeyPath
        {
            get
            {
                return Path.Combine(
                    m_GameDirectory,
                    "chitin.key");
            }
        }

        public string OverrideDirectory
        {
            get
            {
                return Path.Combine(
                    m_GameDirectory,
                    "Override");
            }
        }

        public string StreamSoundsDirectory
        {
            get
            {
                return Path.Combine(
                    m_GameDirectory,
                    "StreamSounds");
            }
        }

        public string StreamVoiceDirectory
        {
            get
            {
                return Path.Combine(
                    m_GameDirectory,
                    "StreamVoice");
            }
        }

        public string StreamWavesDirectory
        {
            get
            {
                return Path.Combine(
                    m_GameDirectory,
                    "streamwaves");
            }
        }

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

        public bool IsArchiveInitialized
        {
            get
            {
                return m_ArchiveInitialized;
            }
        }

        public string SoundsBifPath
        {
            get
            {
                EnsureArchiveInitialized();

                return m_SoundsBifPath;
            }
        }

        public int ArchivedSoundCount
        {
            get
            {
                EnsureArchiveInitialized();

                return m_SoundBifFilesHash.Count;
            }
        }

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
        public static clsSoundResource ResolveExternalFile(
            string filePath)
        {
            return clsSoundResource.FromFile(
                filePath);
        }

        #endregion

        #region Audio Format Inspection

        public static KTSoundInfo InspectSoundFile(
            string filePath)
        {
            return clsSoundFormatInspector.InspectSoundFile(
                filePath);
        }

        public static KTSoundInfo GetKotorSoundInfo(
            string filePath)
        {
            return clsSoundFormatInspector.GetKotorSoundInfo(
                filePath);
        }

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