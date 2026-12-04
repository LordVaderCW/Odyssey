using System;
using System.IO;
using System.Text;
using System.Collections.Generic;

namespace Odyssey.Classes.Systems.Dialogue
{
    public class clsDialogTlk : IDisposable
    {
        #region Constants

        private const int HeaderSize = 20;

        private const int EntrySize = 40;

        private const int SoundResRefSize = 16;

        private const int TextPresentFlag = 1;

        private const int SoundPresentFlag = 2;

        private const int SoundLengthPresentFlag = 4;

        private const string FileSignature = "TLK V3.0";

        #endregion

        #region Fields

        private Stream m_Stream;

        private BinaryReader m_Reader;

        private int m_StringEntriesOffset;

        private bool m_Disposed;

        private Encoding m_TextEncoding;

        private readonly List<DialogTlkStrDataElement>
            m_TalkEntryList;

        public int StringCount;

        #endregion

        #region Properties

        public int LanguageID { get; set; }

        public bool IsMemoryResident { get; private set; }

        public bool IsOpen
        {
            get
            {
                return !this.m_Disposed &&
                       this.m_Reader != null;
            }
        }

        public int TalkEntryCount
        {
            get
            {
                return this.m_TalkEntryList.Count;
            }
        }

        public List<DialogTlkStrDataElement> TalkEntryList
        {
            get
            {
                this.ThrowIfDisposed();

                return this.m_TalkEntryList;
            }
        }

        public Encoding TextEncoding
        {
            get
            {
                return this.m_TextEncoding;
            }
            set
            {
                this.ThrowIfDisposed();

                if (value == null)
                {
                    throw new ArgumentNullException("value");
                }

                this.m_TextEncoding = value;
            }
        }

        #endregion

        #region Constructors

        public clsDialogTlk()
        {
            this.m_TalkEntryList =
                new List<DialogTlkStrDataElement>();

            this.m_TextEncoding =
                Encoding.GetEncoding(1252);

            this.LanguageID = 0;

            this.StringCount = 0;

            this.m_StringEntriesOffset = 0;

            this.IsMemoryResident = false;

            this.m_Disposed = false;
        }

        public clsDialogTlk(
            string path,
            bool memoryResident = false)
            : this()
        {
            this.Open(path, memoryResident);
        }

        public clsDialogTlk(byte[] data)
            : this()
        {
            this.Open(data);
        }

        public clsDialogTlk(Stream stream)
            : this()
        {
            this.Open(stream);
        }

        #endregion

        #region Stream Management

        public void Open(
            string path,
            bool memoryResident = false)
        {
            this.ThrowIfDisposed();

            if (string.IsNullOrWhiteSpace(path))
            {
                throw new ArgumentException(
                    "A talk table file path must be specified.",
                    "path");
            }

            if (memoryResident)
            {
                this.Open(File.ReadAllBytes(path));

                return;
            }

            FileStream stream = new FileStream(
                path,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read);

            this.InitializeStream(stream, false);
        }

        public void Open(byte[] data)
        {
            this.ThrowIfDisposed();

            if (data == null)
            {
                throw new ArgumentNullException("data");
            }

            MemoryStream stream = new MemoryStream(
                data,
                false);

            this.InitializeStream(stream, true);
        }

        public void Open(Stream stream)
        {
            this.ThrowIfDisposed();

            if (stream == null)
            {
                throw new ArgumentNullException("stream");
            }

            if (!stream.CanRead)
            {
                throw new ArgumentException(
                    "The supplied stream must be readable.",
                    "stream");
            }

            byte[] data;

            using (MemoryStream buffer = new MemoryStream())
            {
                stream.CopyTo(buffer);

                data = buffer.ToArray();
            }

            this.Open(data);
        }

        private void InitializeStream(
            Stream stream,
            bool memoryResident)
        {
            try
            {
                this.Close();

                this.m_Stream = stream;

                this.m_Reader = new BinaryReader(
                    this.m_Stream,
                    Encoding.ASCII);

                this.IsMemoryResident = memoryResident;

                this.ReadHeader();

                this.m_TalkEntryList.Clear();
            }
            catch
            {
                stream.Dispose();

                this.Close();

                throw;
            }
        }

        public void Close()
        {
            try
            {
                if (this.m_Reader != null)
                {
                    this.m_Reader.Dispose();
                }
                else if (this.m_Stream != null)
                {
                    this.m_Stream.Dispose();
                }
            }
            finally
            {
                this.m_Reader = null;

                this.m_Stream = null;

                this.StringCount = 0;

                this.m_StringEntriesOffset = 0;

                this.IsMemoryResident = false;
            }
        }

        private void EnsureOpen()
        {
            this.ThrowIfDisposed();

            if (this.m_Reader == null ||
                this.m_Stream == null)
            {
                throw new InvalidOperationException(
                    "No talk table resource is currently open.");
            }
        }

        private void ThrowIfDisposed()
        {
            if (this.m_Disposed)
            {
                throw new ObjectDisposedException(
                    "clsDialogTlk");
            }
        }

        #endregion

        #region Header Management

        private void ReadHeader()
        {
            this.EnsureOpen();

            if (this.m_Stream.Length < HeaderSize)
            {
                throw new InvalidDataException(
                    "The talk table header is incomplete.");
            }

            this.m_Stream.Seek(
                0L,
                SeekOrigin.Begin);

            string signature = Encoding.ASCII.GetString(
                this.ReadExactBytes(8));

            if (!string.Equals(
                signature,
                FileSignature,
                StringComparison.Ordinal))
            {
                throw new InvalidDataException(
                    "The resource is not a supported TLK V3.0 file.");
            }

            this.LanguageID =
                this.m_Reader.ReadInt32();

            this.StringCount =
                this.m_Reader.ReadInt32();

            this.m_StringEntriesOffset =
                this.m_Reader.ReadInt32();

            if (this.StringCount < 0)
            {
                throw new InvalidDataException(
                    "The talk table contains an invalid entry count.");
            }

            long entryTableEnd =
                HeaderSize +
                ((long)this.StringCount * EntrySize);

            if (entryTableEnd > this.m_Stream.Length)
            {
                throw new InvalidDataException(
                    "The talk table entry table is incomplete.");
            }

            if (this.m_StringEntriesOffset < entryTableEnd ||
                this.m_StringEntriesOffset >
                    this.m_Stream.Length)
            {
                throw new InvalidDataException(
                    "The talk table string data offset is invalid.");
            }
        }

        #endregion

        #region Binary Data Management

        private byte[] ReadExactBytes(int count)
        {
            if (count < 0)
            {
                throw new ArgumentOutOfRangeException(
                    "count");
            }

            byte[] data =
                this.m_Reader.ReadBytes(count);

            if (data.Length != count)
            {
                throw new EndOfStreamException(
                    "Unexpected end of talk table data.");
            }

            return data;
        }

        private bool IsValidStringReference(int StringRef)
        {
            return StringRef >= 0 &&
                   StringRef < this.StringCount;
        }

        private long GetEntryOffset(int StringRef)
        {
            if (!this.IsValidStringReference(StringRef))
            {
                throw new ArgumentOutOfRangeException(
                    "StringRef");
            }

            return HeaderSize +
                   ((long)StringRef * EntrySize);
        }

        private int ReadEntryFlags(int StringRef)
        {
            this.m_Stream.Seek(
                this.GetEntryOffset(StringRef),
                SeekOrigin.Begin);

            return this.m_Reader.ReadInt32();
        }

        private string ReadSoundResourceReference(
            long entryOffset)
        {
            this.m_Stream.Seek(
                entryOffset + 4L,
                SeekOrigin.Begin);

            byte[] data =
                this.ReadExactBytes(SoundResRefSize);

            int length = Array.IndexOf(
                data,
                (byte)0);

            if (length < 0)
            {
                length = data.Length;
            }

            return Encoding.ASCII.GetString(
                data,
                0,
                length);
        }

        private string ReadStringData(
            long entryOffset)
        {
            this.m_Stream.Seek(
                entryOffset + 28L,
                SeekOrigin.Begin);

            int relativeOffset =
                this.m_Reader.ReadInt32();

            int stringLength =
                this.m_Reader.ReadInt32();

            if (relativeOffset < 0 ||
                stringLength < 0)
            {
                throw new InvalidDataException(
                    "The talk table contains an invalid string entry.");
            }

            long absoluteOffset =
                (long)this.m_StringEntriesOffset +
                relativeOffset;

            if (absoluteOffset > this.m_Stream.Length ||
                stringLength >
                    this.m_Stream.Length - absoluteOffset)
            {
                throw new InvalidDataException(
                    "The dialogue string exceeds the resource boundary.");
            }

            this.m_Stream.Seek(
                absoluteOffset,
                SeekOrigin.Begin);

            return this.m_TextEncoding.GetString(
                this.ReadExactBytes(stringLength));
        }

        #endregion

        #region String Access

        public string GetString(int StringRef)
        {
            this.EnsureOpen();

            if (!this.IsValidStringReference(StringRef))
            {
                return string.Empty;
            }

            int flags =
                this.ReadEntryFlags(StringRef);

            if ((flags & TextPresentFlag) == 0)
            {
                return string.Empty;
            }

            return this.ReadStringData(
                this.GetEntryOffset(StringRef));
        }

        #endregion

        #region Sound Resource Access

        public string GetSoundResRef(int StringRef)
        {
            this.EnsureOpen();

            if (!this.IsValidStringReference(StringRef))
            {
                return string.Empty;
            }

            int flags =
                this.ReadEntryFlags(StringRef);

            if ((flags & SoundPresentFlag) == 0)
            {
                return string.Empty;
            }

            return this.ReadSoundResourceReference(
                this.GetEntryOffset(StringRef));
        }

        public float GetSoundLength(int StringRef)
        {
            this.EnsureOpen();

            if (!this.IsValidStringReference(StringRef))
            {
                return 0F;
            }

            int flags =
                this.ReadEntryFlags(StringRef);

            if ((flags & SoundLengthPresentFlag) == 0)
            {
                return 0F;
            }

            long entryOffset =
                this.GetEntryOffset(StringRef);

            this.m_Stream.Seek(
                entryOffset + 36L,
                SeekOrigin.Begin);

            return this.m_Reader.ReadSingle();
        }

        #endregion

        #region Talk Entry Data

        public DialogTlkStrDataElement GetStringDataElement(
            int StringRef)
        {
            this.EnsureOpen();

            if (!this.IsValidStringReference(StringRef))
            {
                return null;
            }

            long entryOffset =
                this.GetEntryOffset(StringRef);

            DialogTlkStrDataElement entry =
                new DialogTlkStrDataElement();

            entry.Flags =
                this.ReadEntryFlags(StringRef);

            this.m_Stream.Seek(
                entryOffset + 20L,
                SeekOrigin.Begin);

            entry.VolumeVariance =
                this.m_Reader.ReadInt32();

            entry.PitchVariance =
                this.m_Reader.ReadInt32();

            if ((entry.Flags & SoundPresentFlag) != 0)
            {
                entry.SoundResRef =
                    this.ReadSoundResourceReference(
                        entryOffset);
            }

            if ((entry.Flags & SoundLengthPresentFlag) != 0)
            {
                this.m_Stream.Seek(
                    entryOffset + 36L,
                    SeekOrigin.Begin);

                entry.SoundLength =
                    this.m_Reader.ReadSingle();
            }

            if ((entry.Flags & TextPresentFlag) != 0)
            {
                entry.Text =
                    this.ReadStringData(entryOffset);
            }

            return entry;
        }

        #endregion

        #region Talk Entry List Management

        public void BuildTalkEntryList()
        {
            this.EnsureOpen();

            List<DialogTlkStrDataElement> entries =
                new List<DialogTlkStrDataElement>(
                    this.StringCount);

            for (int i = 0; i < this.StringCount; i++)
            {
                entries.Add(
                    this.GetStringDataElement(i));
            }

            this.m_TalkEntryList.Clear();

            this.m_TalkEntryList.AddRange(entries);
        }

        public void AddTalkEntry(
            DialogTlkStrDataElement TalkEntry)
        {
            this.ThrowIfDisposed();

            if (TalkEntry == null)
            {
                throw new ArgumentNullException(
                    "TalkEntry");
            }

            this.m_TalkEntryList.Add(TalkEntry);
        }

        public void AddTalkEntry(
            int Flags,
            string Text,
            string SoundResRef,
            float SoundLength = 0F)
        {
            this.AddTalkEntry(
                new DialogTlkStrDataElement(
                    Flags,
                    Text,
                    SoundResRef,
                    SoundLength));
        }

        public DialogTlkStrDataElement GetTalkEntry(
            int index)
        {
            this.ThrowIfDisposed();

            return this.m_TalkEntryList[index];
        }

        public void SetTalkEntry(
            int index,
            DialogTlkStrDataElement entry)
        {
            this.ThrowIfDisposed();

            if (entry == null)
            {
                throw new ArgumentNullException("entry");
            }

            this.m_TalkEntryList[index] = entry;
        }

        public void ClearTalkEntryList()
        {
            this.ThrowIfDisposed();

            this.m_TalkEntryList.Clear();
        }

        #endregion

        #region Talk Table Writing

        public void WriteListToFile(string path)
        {
            this.ThrowIfDisposed();

            if (string.IsNullOrWhiteSpace(path))
            {
                throw new ArgumentException(
                    "An output file path must be specified.",
                    "path");
            }

            byte[] data = this.BuildTalkTable();

            File.WriteAllBytes(path, data);
        }

        public byte[] BuildTalkTable()
        {
            this.ThrowIfDisposed();

            int entryCount =
                this.m_TalkEntryList.Count;

            int stringDataOffset = checked(
                HeaderSize + entryCount * EntrySize);

            using (MemoryStream entryStream =
                new MemoryStream())
            {
                using (MemoryStream stringStream =
                    new MemoryStream())
                {
                    using (BinaryWriter entryWriter =
                        new BinaryWriter(entryStream))
                    {
                        for (int i = 0; i < entryCount; i++)
                        {
                            this.WriteTalkEntry(
                                entryWriter,
                                stringStream,
                                this.m_TalkEntryList[i]);
                        }

                        entryWriter.Flush();

                        using (MemoryStream outputStream =
                            new MemoryStream())
                        {
                            using (BinaryWriter outputWriter =
                                new BinaryWriter(outputStream))
                            {
                                outputWriter.Write(
                                    Encoding.ASCII.GetBytes(
                                        FileSignature));

                                outputWriter.Write(
                                    this.LanguageID);

                                outputWriter.Write(
                                    entryCount);

                                outputWriter.Write(
                                    stringDataOffset);

                                outputWriter.Write(
                                    entryStream.ToArray());

                                outputWriter.Write(
                                    stringStream.ToArray());

                                outputWriter.Flush();

                                return outputStream.ToArray();
                            }
                        }
                    }
                }
            }
        }

        private void WriteTalkEntry(
            BinaryWriter writer,
            MemoryStream stringStream,
            DialogTlkStrDataElement entry)
        {
            if (entry == null)
            {
                throw new InvalidDataException(
                    "The talk table contains a null entry.");
            }

            byte[] soundReference =
                new byte[SoundResRefSize];

            byte[] textData = new byte[0];

            int relativeStringOffset = 0;

            if ((entry.Flags & SoundPresentFlag) != 0)
            {
                string soundResRef =
                    entry.SoundResRef ?? string.Empty;

                for (int i = 0; i < soundResRef.Length; i++)
                {
                    if (soundResRef[i] > 127 ||
                        soundResRef[i] == '\0')
                    {
                        throw new InvalidDataException(
                            "Sound resource references must " +
                            "contain valid ASCII characters.");
                    }
                }

                byte[] soundData =
                    Encoding.ASCII.GetBytes(soundResRef);

                if (soundData.Length > SoundResRefSize)
                {
                    throw new InvalidDataException(
                        "A sound resource reference cannot " +
                        "exceed 16 bytes.");
                }

                Array.Copy(
                    soundData,
                    soundReference,
                    soundData.Length);
            }

            if ((entry.Flags & TextPresentFlag) != 0)
            {
                textData = this.m_TextEncoding.GetBytes(
                    entry.Text ?? string.Empty);

                relativeStringOffset = checked(
                    (int)stringStream.Position);

                stringStream.Write(
                    textData,
                    0,
                    textData.Length);
            }

            writer.Write(entry.Flags);

            writer.Write(soundReference);

            writer.Write(entry.VolumeVariance);

            writer.Write(entry.PitchVariance);

            writer.Write(relativeStringOffset);

            writer.Write(textData.Length);

            writer.Write(
                (entry.Flags & SoundLengthPresentFlag) != 0
                    ? entry.SoundLength
                    : 0F);
        }

        #endregion

        #region IDisposable Implementation

        public void Dispose()
        {
            if (this.m_Disposed)
            {
                return;
            }

            try
            {
                this.Close();
            }
            finally
            {
                this.m_Disposed = true;

                GC.SuppressFinalize(this);
            }
        }

        #endregion
    }

    [Serializable]
    public class DialogTlkStrDataElement
    {
        #region Fields

        public int Flags;

        public string Text;

        public string SoundResRef;

        public float SoundLength;

        public int VolumeVariance;

        public int PitchVariance;

        #endregion

        #region Constructors

        public DialogTlkStrDataElement()
        {
            this.Flags = 0;

            this.Text = string.Empty;

            this.SoundResRef = string.Empty;

            this.SoundLength = 0F;

            this.VolumeVariance = 0;

            this.PitchVariance = 0;
        }

        public DialogTlkStrDataElement(
            int EntryFlags,
            string EntryText,
            string EntrySoundResRef,
            float EntrySoundLength = 0F)
            : this()
        {
            this.Flags = EntryFlags;

            this.Text =
                EntryText ?? string.Empty;

            this.SoundResRef =
                EntrySoundResRef ?? string.Empty;

            this.SoundLength =
                EntrySoundLength;
        }

        #endregion

        #region Properties

        public bool HasText
        {
            get
            {
                return (this.Flags & 1) != 0;
            }
            set
            {
                if (value)
                {
                    this.Flags |= 1;
                }
                else
                {
                    this.Flags &= ~1;
                }
            }
        }

        public bool HasSound
        {
            get
            {
                return (this.Flags & 2) != 0;
            }
            set
            {
                if (value)
                {
                    this.Flags |= 2;
                }
                else
                {
                    this.Flags &= ~2;
                }
            }
        }

        public bool HasSoundLength
        {
            get
            {
                return (this.Flags & 4) != 0;
            }
            set
            {
                if (value)
                {
                    this.Flags |= 4;
                }
                else
                {
                    this.Flags &= ~4;
                }
            }
        }

        #endregion

        #region Overrides

        public override string ToString()
        {
            return this.Text ?? string.Empty;
        }

        #endregion
    }


}
