// Odyssey SDK: ByteDataSourceBase.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.IO;
using System.Threading;

namespace Odyssey.Classes.Systems.ByteSystem.Storage
{
    /// <summary>
    /// Provides common validation, synchronisation
    /// and disposal for binary data sources.
    /// </summary>
    public abstract class ByteDataSourceBase :
        IByteDataSource
    {
        /// <summary>Stores the lifetime lock.</summary>
        private readonly ReaderWriterLockSlim _lifetimeLock =
            new ReaderWriterLockSlim(
                LockRecursionPolicy.NoRecursion);

        /// <summary>Stores the length.</summary>
        private readonly long _length;
        /// <summary>Stores the source path.</summary>
        private readonly string _sourcePath;
        /// <summary>Stores the storage mode.</summary>
        private readonly ByteStorageMode _storageMode;

        /// <summary>Stores the disposed.</summary>
        private volatile bool _disposed;

        /// <summary>Initializes a new instance of <c>ByteDataSourceBase</c>.</summary>
        /// <param name="length">The length value.</param>
        /// <param name="sourcePath">The source path value.</param>
        /// <param name="storageMode">The storage mode value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: length.</exception>
        protected ByteDataSourceBase(
            long length,
            string sourcePath,
            ByteStorageMode storageMode)
        {
            if (length < 0L)
            {
                throw new ArgumentOutOfRangeException(
                    "length");
            }

            _length = length;
            _sourcePath = sourcePath ?? String.Empty;
            _storageMode = storageMode;
        }

        /// <summary>Gets the length.</summary>
        public long Length
        {
            get { return _length; }
        }

        /// <summary>Gets the source path.</summary>
        public string SourcePath
        {
            get { return _sourcePath; }
        }

        /// <summary>Gets the storage mode.</summary>
        public ByteStorageMode StorageMode
        {
            get { return _storageMode; }
        }

        /// <summary>Gets whether the disposed condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsDisposed
        {
            get { return _disposed; }
        }

        /// <summary>Reads byte.</summary>
        /// <param name="offset">The offset value.</param>
        /// <returns>The value of <c>ReadByteCore(offset)</c>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: offset.</exception>
        public byte ReadByte(long offset)
        {
            _lifetimeLock.EnterReadLock();

            try
            {
                ThrowIfDisposed();

                if (offset < 0L || offset >= _length)
                {
                    throw new ArgumentOutOfRangeException(
                        "offset");
                }

                return ReadByteCore(offset);
            }
            finally
            {
                _lifetimeLock.ExitReadLock();
            }
        }

        /// <summary>Reads the current object.</summary>
        /// <param name="offset">The offset value.</param>
        /// <param name="buffer">The buffer bytes.</param>
        /// <param name="bufferOffset">The buffer offset value.</param>
        /// <param name="count">The count value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: buffer.</exception>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: bufferOffset; count; offset.</exception>
        /// <exception cref="IOException">An explicit validation or operation check in this member fails.</exception>
        /// <exception cref="EndOfStreamException">An explicit check fails: The resource ended unexpectedly..</exception>
        public int Read(
            long offset,
            byte[] buffer,
            int bufferOffset,
            int count)
        {
            if (buffer == null)
            {
                throw new ArgumentNullException("buffer");
            }

            if (bufferOffset < 0 ||
                bufferOffset > buffer.Length)
            {
                throw new ArgumentOutOfRangeException(
                    "bufferOffset");
            }

            if (count < 0 ||
                count > buffer.Length - bufferOffset)
            {
                throw new ArgumentOutOfRangeException(
                    "count");
            }

            _lifetimeLock.EnterReadLock();

            try
            {
                ThrowIfDisposed();

                if (offset < 0L || offset > _length)
                {
                    throw new ArgumentOutOfRangeException(
                        "offset");
                }

                int requested = (int)Math.Min(
                    (long)count,
                    _length - offset);

                if (requested == 0)
                {
                    return 0;
                }

                int total = 0;

                while (total < requested)
                {
                    int remaining = requested - total;

                    int read = ReadCore(
                        offset + total,
                        buffer,
                        bufferOffset + total,
                        remaining);

                    if (read < 0 || read > remaining)
                    {
                        throw new IOException(
                            "The data source returned an " +
                            "invalid read count.");
                    }

                    if (read == 0)
                    {
                        throw new EndOfStreamException(
                            "The resource ended unexpectedly.");
                    }

                    total += read;
                }

                return total;
            }
            finally
            {
                _lifetimeLock.ExitReadLock();
            }
        }

        /// <summary>Reads byte core.</summary>
        /// <param name="offset">The offset value.</param>
        /// <returns>The value of <c>buffer[0]</c>.</returns>
        /// <exception cref="EndOfStreamException">An explicit validation or operation check in this member fails.</exception>
        protected virtual byte ReadByteCore(long offset)
        {
            byte[] buffer = new byte[1];

            if (ReadCore(offset, buffer, 0, 1) != 1)
            {
                throw new EndOfStreamException();
            }

            return buffer[0];
        }

        /// <summary>Reads core.</summary>
        /// <param name="offset">The offset value.</param>
        /// <param name="buffer">The buffer bytes.</param>
        /// <param name="bufferOffset">The buffer offset value.</param>
        /// <param name="count">The count value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        protected abstract int ReadCore(
            long offset,
            byte[] buffer,
            int bufferOffset,
            int count);

        /// <summary>Releases resources used by core.</summary>
        protected abstract void DisposeCore();

        /// <summary>Performs the throw if disposed operation.</summary>
        /// <exception cref="ObjectDisposedException">An explicit validation or operation check in this member fails.</exception>
        protected void ThrowIfDisposed()
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(
                    GetType().FullName);
            }
        }

        /// <summary>Releases this object's resources and updates its disposed state.</summary>
        public void Dispose()
        {
            _lifetimeLock.EnterWriteLock();

            try
            {
                if (_disposed)
                {
                    return;
                }

                _disposed = true;

                DisposeCore();
            }
            finally
            {
                _lifetimeLock.ExitWriteLock();
            }

            GC.SuppressFinalize(this);
        }
    }
}