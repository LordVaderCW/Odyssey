// Odyssey SDK: MappedByteDataSource.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.IO;
using System.IO.MemoryMappedFiles;

namespace Odyssey.Classes.Systems.ByteSystem.Storage
{
    /// <summary>
    /// Provides windowed memory-mapped access to
    /// large binary resources.
    /// </summary>
    public sealed class MappedByteDataSource :
        ByteDataSourceBase
    {
        /// <summary>Stores the default window size.</summary>
        public const int DefaultWindowSize =
            16 * 1024 * 1024;

        /// <summary>Stores the mapping lock.</summary>
        private readonly object _mappingLock =
            new object();

        /// <summary>Stores the file stream.</summary>
        private FileStream _fileStream;

        /// <summary>Stores the mapped file.</summary>
        private MemoryMappedFile _mappedFile;

        /// <summary>Stores the accessor.</summary>
        private MemoryMappedViewAccessor _accessor;

        /// <summary>Stores the window size.</summary>
        private readonly int _windowSize;

        /// <summary>Stores the window start.</summary>
        private long _windowStart = -1L;
        /// <summary>Stores the window length.</summary>
        private long _windowLength;

        /// <summary>Initializes a new instance of <c>MappedByteDataSource</c>.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        public MappedByteDataSource(string path)
            : this(path, DefaultWindowSize)
        {
        }

        /// <summary>Initializes a new instance of <c>MappedByteDataSource</c>.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="windowSize">The window size value.</param>
        public MappedByteDataSource(
            string path,
            int windowSize)
            : this(
                OpenFile(path, windowSize),
                path,
                windowSize)
        {
        }

        /// <summary>Initializes a new instance of <c>MappedByteDataSource</c>.</summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="windowSize">The window size value.</param>
        private MappedByteDataSource(
            FileStream stream,
            string path,
            int windowSize)
            : base(
                stream.Length,
                path,
                ByteStorageMode.MemoryMapped)
        {
            _windowSize = windowSize;
            _fileStream = stream;

            try
            {
                if (Length > 0L)
                {
                    _mappedFile =
                        MemoryMappedFile.CreateFromFile(
                            _fileStream,
                            null,
                            0L,
                            MemoryMappedFileAccess.Read,
                            null,
                            HandleInheritability.None,
                            true);
                }
            }
            catch
            {
                _fileStream.Dispose();
                _fileStream = null;

                throw;
            }
        }

        /// <summary>Gets the window size.</summary>
        public int WindowSize
        {
            get { return _windowSize; }
        }

        /// <summary>Opens file.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="windowSize">The window size value.</param>
        /// <returns>The resulting <c>FileStream</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: A valid file path is required..</exception>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: windowSize.</exception>
        private static FileStream OpenFile(
            string path,
            int windowSize)
        {
            if (String.IsNullOrWhiteSpace(path))
            {
                throw new ArgumentException(
                    "A valid file path is required.",
                    "path");
            }

            if (windowSize < 65536 ||
                windowSize > 256 * 1024 * 1024)
            {
                throw new ArgumentOutOfRangeException(
                    "windowSize");
            }

            return new FileStream(
                path,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read);
        }

        /// <summary>Checks window.</summary>
        /// <param name="offset">The offset value.</param>
        private void EnsureWindow(long offset)
        {
            if (_accessor != null &&
                offset >= _windowStart &&
                offset - _windowStart < _windowLength)
            {
                return;
            }

            CloseWindow();

            long start =
                offset - offset % _windowSize;

            long length = Math.Min(
                (long)_windowSize,
                Length - start);

            MemoryMappedViewAccessor accessor =
                _mappedFile.CreateViewAccessor(
                    start,
                    length,
                    MemoryMappedFileAccess.Read);

            _accessor = accessor;
            _windowStart = start;
            _windowLength = length;
        }

        /// <summary>Closes window.</summary>
        private void CloseWindow()
        {
            MemoryMappedViewAccessor accessor =
                _accessor;

            _accessor = null;
            _windowStart = -1L;
            _windowLength = 0L;

            if (accessor != null)
            {
                accessor.Dispose();
            }
        }

        /// <summary>Reads byte core.</summary>
        /// <param name="offset">The offset value.</param>
        /// <returns>The value of <c>_accessor.ReadByte( offset - _windowStart)</c>.</returns>
        protected override byte ReadByteCore(long offset)
        {
            lock (_mappingLock)
            {
                EnsureWindow(offset);

                return _accessor.ReadByte(
                    offset - _windowStart);
            }
        }

        /// <summary>Reads core.</summary>
        /// <param name="offset">The offset value.</param>
        /// <param name="buffer">The buffer bytes.</param>
        /// <param name="bufferOffset">The buffer offset value.</param>
        /// <param name="count">The count value.</param>
        /// <returns>The value of <c>total</c>.</returns>
        /// <exception cref="EndOfStreamException">An explicit validation or operation check in this member fails.</exception>
        protected override int ReadCore(
            long offset,
            byte[] buffer,
            int bufferOffset,
            int count)
        {
            lock (_mappingLock)
            {
                int total = 0;

                while (total < count)
                {
                    long currentOffset =
                        offset + total;

                    EnsureWindow(currentOffset);

                    long relativeOffset =
                        currentOffset - _windowStart;

                    int available = (int)Math.Min(
                        (long)(count - total),
                        _windowLength - relativeOffset);

                    int read = _accessor.ReadArray<byte>(
                        relativeOffset,
                        buffer,
                        bufferOffset + total,
                        available);

                    if (read <= 0)
                    {
                        throw new EndOfStreamException();
                    }

                    total += read;
                }

                return total;
            }
        }

        /// <summary>Releases resources used by core.</summary>
        protected override void DisposeCore()
        {
            lock (_mappingLock)
            {
                try
                {
                    CloseWindow();
                }
                finally
                {
                    try
                    {
                        if (_mappedFile != null)
                        {
                            _mappedFile.Dispose();
                        }
                    }
                    finally
                    {
                        _mappedFile = null;

                        if (_fileStream != null)
                        {
                            try
                            {
                                _fileStream.Dispose();
                            }
                            finally
                            {
                                _fileStream = null;
                            }
                        }
                    }
                }
            }
        }
    }
}