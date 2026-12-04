using System;

namespace Odyssey.Classes.Systems.ByteSystem.Storage
{
    /// <summary>
    /// Provides thread-safe access to an in-memory
    /// binary resource.
    /// </summary>
    public sealed class MemoryByteDataSource :
        ByteDataSourceBase
    {
        private byte[] _data;

        public MemoryByteDataSource(byte[] data)
            : this(data, String.Empty)
        {
        }

        public MemoryByteDataSource(
            byte[] data,
            string sourcePath)
            : this(data, sourcePath, true)
        {
        }

        internal MemoryByteDataSource(
            byte[] data,
            string sourcePath,
            bool copyData)
            : base(
                GetLength(data),
                sourcePath,
                ByteStorageMode.Memory)
        {
            _data = copyData
                ? (byte[])data.Clone()
                : data;
        }

        private static long GetLength(byte[] data)
        {
            if (data == null)
            {
                throw new ArgumentNullException("data");
            }

            return data.LongLength;
        }

        protected override byte ReadByteCore(long offset)
        {
            return _data[checked((int)offset)];
        }

        protected override int ReadCore(
            long offset,
            byte[] buffer,
            int bufferOffset,
            int count)
        {
            Buffer.BlockCopy(
                _data,
                checked((int)offset),
                buffer,
                bufferOffset,
                count);

            return count;
        }

        protected override void DisposeCore()
        {
            _data = null;
        }
    }
}