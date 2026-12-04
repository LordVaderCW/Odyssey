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
        private readonly object _streamLock =
            new object();

        private Stream _stream;

        private readonly bool _ownsStream;
        private readonly long _baseOffset;

        public StreamByteDataSource(string path)
            : this(OpenFile(path), true, path)
        {
        }

        public StreamByteDataSource(
            Stream stream,
            bool ownsStream)
            : this(stream, ownsStream, String.Empty)
        {
        }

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

        public long BaseOffset
        {
            get { return _baseOffset; }
        }

        public bool OwnsStream
        {
            get { return _ownsStream; }
        }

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