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
        public const int DefaultWindowSize =
            16 * 1024 * 1024;

        private readonly object _mappingLock =
            new object();

        private FileStream _fileStream;

        private MemoryMappedFile _mappedFile;

        private MemoryMappedViewAccessor _accessor;

        private readonly int _windowSize;

        private long _windowStart = -1L;
        private long _windowLength;

        public MappedByteDataSource(string path)
            : this(path, DefaultWindowSize)
        {
        }

        public MappedByteDataSource(
            string path,
            int windowSize)
            : this(
                OpenFile(path, windowSize),
                path,
                windowSize)
        {
        }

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

        public int WindowSize
        {
            get { return _windowSize; }
        }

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

        protected override byte ReadByteCore(long offset)
        {
            lock (_mappingLock)
            {
                EnsureWindow(offset);

                return _accessor.ReadByte(
                    offset - _windowStart);
            }
        }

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