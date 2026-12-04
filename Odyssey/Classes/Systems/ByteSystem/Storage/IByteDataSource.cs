using System;

namespace Odyssey.Classes.Systems.ByteSystem.Storage
{
    /// <summary>
    /// Defines a read-only, thread-safe binary data source.
    /// </summary>
    public interface IByteDataSource : IDisposable
    {
        long Length { get; }

        ByteStorageMode StorageMode { get; }

        string SourcePath { get; }

        bool IsDisposed { get; }

        byte ReadByte(long offset);

        int Read(
            long offset,
            byte[] buffer,
            int bufferOffset,
            int count);
    }
}