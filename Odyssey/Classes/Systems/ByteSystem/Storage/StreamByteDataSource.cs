// Odyssey SDK: StreamByteDataSource.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.IO;

namespace Odyssey.Classes.Systems.ByteSystem.Storage
{
    /// <summary>
    /// Provides buffered, thread-safe access to
    /// a seekable binary stream.
    /// </summary>
    public sealed class StreamByteDataSource :
        ByteDataSourceBase
    {
        /// <summary>Stores the stream lock.</summary>
        private readonly object _streamLock =
            new object();

        /// <summary>Stores the stream.</summary>
        private Stream _stream;

        /// <summary>Stores the owns stream.</summary>
        private readonly bool _ownsStream;
        /// <summary>Stores the base offset.</summary>
        private readonly long _baseOffset;

        /// <summary>Initializes a new instance of <c>StreamByteDataSource</c>.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        public StreamByteDataSource(string path)
            : this(OpenFile(path), true, path)
        {
        }

        /// <summary>Initializes a new instance of <c>StreamByteDataSource</c>.</summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="ownsStream">The owns stream value.</param>
        public StreamByteDataSource(
            Stream stream,
            bool ownsStream)
            : this(stream, ownsStream, String.Empty)
        {
        }

        /// <summary>Initializes a new instance of <c>StreamByteDataSource</c>.</summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="ownsStream">The owns stream value.</param>
        /// <param name="sourcePath">The source path value.</param>
        public StreamByteDataSource(
            Stream stream,
            bool ownsStream,
            string sourcePath)
            : this(
                stream,
                0L,
                GetStreamLength(stream),
                ownsStream,
                sourcePath)
        {
        }

        /// <summary>Initializes a new instance of <c>StreamByteDataSource</c>.</summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="baseOffset">The base offset value.</param>
        /// <param name="length">The length value.</param>
        /// <param name="ownsStream">The owns stream value.</param>
        /// <param name="sourcePath">The source path value.</param>
        public StreamByteDataSource(
            Stream stream,
            long baseOffset,
            long length,
            bool ownsStream,
            string sourcePath)
            : base(
                ValidateRegion(
                    stream,
                    baseOffset,
                    length),
                sourcePath,
                ByteStorageMode.Stream)
        {
            _stream = stream;
            _baseOffset = baseOffset;
            _ownsStream = ownsStream;
        }

        /// <summary>Gets the base offset.</summary>
        public long BaseOffset
        {
            get { return _baseOffset; }
        }

        /// <summary>Gets the owns stream.</summary>
        public bool OwnsStream
        {
            get { return _ownsStream; }
        }

        /// <summary>Opens file.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <returns>The resulting <c>FileStream</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: A valid file path is required..</exception>
        private static FileStream OpenFile(string path)
        {
            if (String.IsNullOrWhiteSpace(path))
            {
                throw new ArgumentException(
                    "A valid file path is required.",
                    "path");
            }

            return new FileStream(
                path,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read,
                65536,
                FileOptions.RandomAccess);
        }

        /// <summary>Gets stream length.</summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <returns>The value of <c>stream.Length</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: stream.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: stream.</exception>
        private static long GetStreamLength(Stream stream)
        {
            if (stream == null)
            {
                throw new ArgumentNullException("stream");
            }

            if (!stream.CanRead || !stream.CanSeek)
            {
                throw new ArgumentException(
                    "The stream must support reading " +
                    "and seeking.",
                    "stream");
            }

            return stream.Length;
        }

        /// <summary>Validates region.</summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="baseOffset">The base offset value.</param>
        /// <param name="length">The length value.</param>
        /// <returns>The value of <c>length</c>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: baseOffset; length.</exception>
        private static long ValidateRegion(
            Stream stream,
            long baseOffset,
            long length)
        {
            long streamLength =
                GetStreamLength(stream);

            if (baseOffset < 0L ||
                baseOffset > streamLength)
            {
                throw new ArgumentOutOfRangeException(
                    "baseOffset");
            }

            if (length < 0L ||
                length > streamLength - baseOffset)
            {
                throw new ArgumentOutOfRangeException(
                    "length");
            }

            return length;
        }

        /// <summary>Reads byte core.</summary>
        /// <param name="offset">The offset value.</param>
        /// <returns>The value of <c>(byte)value</c>.</returns>
        /// <exception cref="EndOfStreamException">An explicit validation or operation check in this member fails.</exception>
        protected override byte ReadByteCore(long offset)
        {
            lock (_streamLock)
            {
                _stream.Position =
                    _baseOffset + offset;

                int value = _stream.ReadByte();

                if (value < 0)
                {
                    throw new EndOfStreamException();
                }

                return (byte)value;
            }
        }

        /// <summary>Reads core.</summary>
        /// <param name="offset">The offset value.</param>
        /// <param name="buffer">The buffer bytes.</param>
        /// <param name="bufferOffset">The buffer offset value.</param>
        /// <param name="count">The count value.</param>
        /// <returns>The value of <c>_stream.Read( buffer, bufferOffset, count)</c>.</returns>
        protected override int ReadCore(
            long offset,
            byte[] buffer,
            int bufferOffset,
            int count)
        {
            lock (_streamLock)
            {
                _stream.Position =
                    _baseOffset + offset;

                return _stream.Read(
                    buffer,
                    bufferOffset,
                    count);
            }
        }

        /// <summary>Releases resources used by core.</summary>
        protected override void DisposeCore()
        {
            lock (_streamLock)
            {
                Stream stream = _stream;

                _stream = null;

                if (_ownsStream && stream != null)
                {
                    stream.Dispose();
                }
            }
        }
    }
}