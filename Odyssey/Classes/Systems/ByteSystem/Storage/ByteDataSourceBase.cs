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
        private readonly ReaderWriterLockSlim _lifetimeLock =
            new ReaderWriterLockSlim(
                LockRecursionPolicy.NoRecursion);

        private readonly long _length;
        private readonly string _sourcePath;
        private readonly ByteStorageMode _storageMode;

        private volatile bool _disposed;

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

        public long Length
        {
            get { return _length; }
        }

        public string SourcePath
        {
            get { return _sourcePath; }
        }

        public ByteStorageMode StorageMode
        {
            get { return _storageMode; }
        }

        public bool IsDisposed
        {
            get { return _disposed; }
        }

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

        protected virtual byte ReadByteCore(long offset)
        {
            byte[] buffer = new byte[1];

            if (ReadCore(offset, buffer, 0, 1) != 1)
            {
                throw new EndOfStreamException();
            }

            return buffer[0];
        }

        protected abstract int ReadCore(
            long offset,
            byte[] buffer,
            int bufferOffset,
            int count);

        protected abstract void DisposeCore();

        protected void ThrowIfDisposed()
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(
                    GetType().FullName);
            }
        }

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