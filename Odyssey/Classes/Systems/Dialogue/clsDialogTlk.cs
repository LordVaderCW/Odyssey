// Odyssey SDK: clsDialogTlk.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.IO;
using System.Text;
using System.Collections.Generic;

namespace Odyssey.Classes.Systems.Dialogue
{
    /// <summary>Provides dialog tlk functionality in the Odyssey.Classes.Systems.Dialogue namespace.</summary>
    public class clsDialogTlk : IDisposable
    {
        #region Constants

        /// <summary>Stores the header size.</summary>
        private const int HeaderSize = 20;

        /// <summary>Stores the entry size.</summary>
        private const int EntrySize = 40;

        /// <summary>Stores the sound res ref size.</summary>
        private const int SoundResRefSize = 16;

        /// <summary>Stores the text present flag.</summary>
        private const int TextPresentFlag = 1;

        /// <summary>Stores the sound present flag.</summary>
        private const int SoundPresentFlag = 2;

        /// <summary>Stores the sound length present flag.</summary>
        private const int SoundLengthPresentFlag = 4;

        /// <summary>Stores the file signature.</summary>
        private const string FileSignature = "TLK V3.0";

        #endregion

        #region Fields

        /// <summary>Stores the stream.</summary>
        private Stream m_Stream;

        /// <summary>Stores the reader.</summary>
        private BinaryReader m_Reader;

        /// <summary>Stores the string entries offset.</summary>
        private int m_StringEntriesOffset;

        /// <summary>Stores the disposed.</summary>
        private bool m_Disposed;

        /// <summary>Stores the text encoding.</summary>
        private Encoding m_TextEncoding;
        private bool m_UseLanguageEncoding = true;
        private int m_LanguageID;

        /// <summary>Stores the talk entry list.</summary>
        private readonly List<DialogTlkStrDataElement>
            m_TalkEntryList;

        /// <summary>Stores the string count.</summary>
        public int StringCount;

        #endregion

        #region Properties

        /// <summary>Gets or sets the language ID and its KotOR text encoding, unless TextEncoding was explicitly overridden.</summary>
        public int LanguageID
        {
            get { return m_LanguageID; }
            set { m_LanguageID = value; if (m_UseLanguageEncoding) m_TextEncoding = TalkTableEncoding.ForLanguage(value); }
        }

        /// <summary>Gets whether the memory resident condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsMemoryResident { get; private set; }

        /// <summary>Gets whether the open condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsOpen
        {
            get
            {
                return !this.m_Disposed &&
                       this.m_Reader != null;
            }
        }

        /// <summary>Gets the talk entry count.</summary>
        public int TalkEntryCount
        {
            get
            {
                return this.m_TalkEntryList.Count;
            }
        }

        /// <summary>Gets the talk entry list.</summary>
        public List<DialogTlkStrDataElement> TalkEntryList
        {
            get
            {
                this.ThrowIfDisposed();

                return this.m_TalkEntryList;
            }
        }

        /// <summary>Gets or sets the text encoding.</summary>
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
                this.m_UseLanguageEncoding = false;
            }
        }

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>clsDialogTlk</c>.</summary>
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

        /// <summary>Initializes a new instance of <c>clsDialogTlk</c>.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="memoryResident">The memory resident value. The default is false.</param>
        public clsDialogTlk(
            string path,
            bool memoryResident = false)
            : this()
        {
            this.Open(path, memoryResident);
        }

        /// <summary>Initializes a new instance of <c>clsDialogTlk</c>.</summary>
        /// <param name="data">The data bytes.</param>
        public clsDialogTlk(byte[] data)
            : this()
        {
            this.Open(data);
        }

        /// <summary>Initializes a new instance of <c>clsDialogTlk</c>.</summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        public clsDialogTlk(Stream stream)
            : this()
        {
            this.Open(stream);
        }

        #endregion

        #region Stream Management

        /// <summary>Opens the current object.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="memoryResident">The memory resident value. The default is false.</param>
        /// <exception cref="ArgumentException">An explicit check fails: A talk table file path must be specified..</exception>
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

        /// <summary>Opens the current object.</summary>
        /// <param name="data">The data bytes.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: data.</exception>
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

        /// <summary>Opens the current object.</summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: stream.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: The supplied stream must be readable..</exception>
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

        /// <summary>Initializes stream.</summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="memoryResident">The memory resident value.</param>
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

        /// <summary>Closes the current object.</summary>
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

        /// <summary>Checks open.</summary>
        /// <exception cref="InvalidOperationException">An explicit check fails: No talk table resource is currently open..</exception>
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

        /// <summary>Performs the throw if disposed operation.</summary>
        /// <exception cref="ObjectDisposedException">An explicit check fails: clsDialogTlk.</exception>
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

        /// <summary>Reads header.</summary>
        /// <exception cref="InvalidDataException">An explicit check fails: The talk table header is incomplete.; The resource is not a supported TLK V3.0 file.; The talk table contains an invalid entry count..</exception>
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

        /// <summary>Reads exact bytes.</summary>
        /// <param name="count">The count value.</param>
        /// <returns>The value of <c>data</c>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: count.</exception>
        /// <exception cref="EndOfStreamException">An explicit check fails: Unexpected end of talk table data..</exception>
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

        /// <summary>Evaluates the IsValidStringReference predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="StringRef">The string ref value.</param>
        /// <returns>The value of <c>StringRef &gt;= 0 &amp;&amp; StringRef &lt; this.StringCount</c>.</returns>
        private bool IsValidStringReference(int StringRef)
        {
            return StringRef >= 0 &&
                   StringRef < this.StringCount;
        }

        /// <summary>Gets entry offset.</summary>
        /// <param name="StringRef">The string ref value.</param>
        /// <returns>The value of <c>HeaderSize + ((long)StringRef * EntrySize)</c>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: StringRef.</exception>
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

        /// <summary>Reads entry flags.</summary>
        /// <param name="StringRef">The string ref value.</param>
        /// <returns>The value of <c>this.m_Reader.ReadInt32()</c>.</returns>
        private int ReadEntryFlags(int StringRef)
        {
            this.m_Stream.Seek(
                this.GetEntryOffset(StringRef),
                SeekOrigin.Begin);

            return this.m_Reader.ReadInt32();
        }

        /// <summary>Reads sound resource reference.</summary>
        /// <param name="entryOffset">The entry offset value.</param>
        /// <returns>The value of <c>Encoding.ASCII.GetString( data, 0, length)</c>.</returns>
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

        /// <summary>Reads string data.</summary>
        /// <param name="entryOffset">The entry offset value.</param>
        /// <returns>The value of <c>this.m_TextEncoding.GetString( this.ReadExactBytes(stringLength))</c>.</returns>
        /// <exception cref="InvalidDataException">An explicit check fails: The talk table contains an invalid string entry.; The dialogue string exceeds the resource boundary..</exception>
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

        /// <summary>Gets string.</summary>
        /// <param name="StringRef">The string ref value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Gets sound res ref.</summary>
        /// <param name="StringRef">The string ref value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Gets sound length.</summary>
        /// <param name="StringRef">The string ref value.</param>
        /// <returns>The resulting <c>float</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Gets string data element.</summary>
        /// <param name="StringRef">The string ref value.</param>
        /// <returns>The resulting <c>DialogTlkStrDataElement</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Builds talk entry list.</summary>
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

        /// <summary>Adds talk entry.</summary>
        /// <param name="TalkEntry">The talk entry value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: TalkEntry.</exception>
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

        /// <summary>Adds talk entry.</summary>
        /// <param name="Flags">The flags value.</param>
        /// <param name="Text">The text value.</param>
        /// <param name="SoundResRef">The sound res ref value.</param>
        /// <param name="SoundLength">The sound length value. The default is 0F.</param>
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

        /// <summary>Gets talk entry.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>this.m_TalkEntryList[index]</c>.</returns>
        public DialogTlkStrDataElement GetTalkEntry(
            int index)
        {
            this.ThrowIfDisposed();

            return this.m_TalkEntryList[index];
        }

        /// <summary>Sets talk entry.</summary>
        /// <param name="index">The index value.</param>
        /// <param name="entry">The entry value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: entry.</exception>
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

        /// <summary>Clears talk entry list.</summary>
        public void ClearTalkEntryList()
        {
            this.ThrowIfDisposed();

            this.m_TalkEntryList.Clear();
        }

        #endregion

        #region Talk Table Writing

        /// <summary>Writes list to file.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <exception cref="ArgumentException">An explicit check fails: An output file path must be specified..</exception>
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

        /// <summary>Builds talk table.</summary>
        /// <returns>The value of <c>outputStream.ToArray()</c>.</returns>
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

        /// <summary>Writes talk entry.</summary>
        /// <param name="writer">The writer used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="stringStream">The string stream value.</param>
        /// <param name="entry">The entry value.</param>
        /// <exception cref="InvalidDataException">An explicit check fails: The talk table contains a null entry..</exception>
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

        /// <summary>Releases this object's resources and updates its disposed state.</summary>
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

    /// <summary>Provides dialog tlk str data element functionality in the Odyssey.Classes.Systems.Dialogue namespace.</summary>
    [Serializable]
    public class DialogTlkStrDataElement
    {
        #region Fields

        /// <summary>Stores the flags.</summary>
        public int Flags;

        /// <summary>Stores the text.</summary>
        public string Text;

        /// <summary>Stores the sound res ref.</summary>
        public string SoundResRef;

        /// <summary>Stores the sound length.</summary>
        public float SoundLength;

        /// <summary>Stores the volume variance.</summary>
        public int VolumeVariance;

        /// <summary>Stores the pitch variance.</summary>
        public int PitchVariance;

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>DialogTlkStrDataElement</c>.</summary>
        public DialogTlkStrDataElement()
        {
            this.Flags = 0;

            this.Text = string.Empty;

            this.SoundResRef = string.Empty;

            this.SoundLength = 0F;

            this.VolumeVariance = 0;

            this.PitchVariance = 0;
        }

        /// <summary>Initializes a new instance of <c>DialogTlkStrDataElement</c>.</summary>
        /// <param name="EntryFlags">The entry flags value.</param>
        /// <param name="EntryText">The entry text value.</param>
        /// <param name="EntrySoundResRef">The entry sound res ref value.</param>
        /// <param name="EntrySoundLength">The entry sound length value. The default is 0F.</param>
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

        /// <summary>Gets or sets the has text.</summary>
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

        /// <summary>Gets or sets the has sound.</summary>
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

        /// <summary>Gets or sets the has sound length.</summary>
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

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The value of <c>this.Text ?? string.Empty</c>.</returns>
        public override string ToString()
        {
            return this.Text ?? string.Empty;
        }

        #endregion
    }


}
