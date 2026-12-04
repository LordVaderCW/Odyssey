using System;
using System.IO;

namespace Odyssey.Classes.Systems.ByteSystem.Storage
{
    /// <summary>
    /// Creates binary data sources using explicit
    /// or automatic storage selection.
    /// </summary>
    public static class ByteDataSourceFactory
    {
        public const long DefaultMemoryThreshold =
            64L * 1024L * 1024L;

        public const long DefaultMappedThreshold =
            1024L * 1024L * 1024L;

        public static ByteStorageMode GetRecommendedMode(
            long length)
        {
            return GetRecommendedMode(
                length,
                DefaultMemoryThreshold,
                DefaultMappedThreshold);
        }

        public static ByteStorageMode GetRecommendedMode(
            long length,
            long memoryThreshold,
            long mappedThreshold)
        {
            if (length < 0L)
            {
                throw new ArgumentOutOfRangeException(
                    "length");
            }

            if (memoryThreshold < 0L ||
                memoryThreshold > Int32.MaxValue)
            {
                throw new ArgumentOutOfRangeException(
                    "memoryThreshold");
            }

            if (mappedThreshold <= memoryThreshold)
            {
                throw new ArgumentOutOfRangeException(
                    "mappedThreshold");
            }

            if (length <= memoryThreshold)
            {
                return ByteStorageMode.Memory;
            }

            if (length < mappedThreshold)
            {
                return ByteStorageMode.Stream;
            }

            return ByteStorageMode.MemoryMapped;
        }

        public static IByteDataSource Open(string path)
        {
            return Open(
                path,
                ByteStorageMode.Automatic);
        }

        public static IByteDataSource Open(
            string path,
            ByteStorageMode storageMode)
        {
            return Open(
                path,
                storageMode,
                DefaultMemoryThreshold,
                DefaultMappedThreshold,
                MappedByteDataSource.DefaultWindowSize);
        }

        public static IByteDataSource Open(
            string path,
            ByteStorageMode storageMode,
            long memoryThreshold,
            long mappedThreshold,
            int mappingWindowSize)
        {
            if (String.IsNullOrWhiteSpace(path))
            {
                throw new ArgumentException(
                    "A valid file path is required.",
                    "path");
            }

            string fullPath =
                Path.GetFullPath(path);

            FileInfo information =
                new FileInfo(fullPath);

            if (!information.Exists)
            {
                throw new FileNotFoundException(
                    "The binary resource was not found.",
                    fullPath);
            }

            long length = information.Length;

            ByteStorageMode mode = storageMode;

            if (mode == ByteStorageMode.Automatic)
            {
                mode = GetRecommendedMode(
                    length,
                    memoryThreshold,
                    mappedThreshold);
            }

            switch (mode)
            {
                case ByteStorageMode.Memory:

                    if (length > Int32.MaxValue)
                    {
                        throw new NotSupportedException(
                            "The resource is too large " +
                            "for an in-memory byte array.");
                    }

                    return new MemoryByteDataSource(
                        File.ReadAllBytes(fullPath),
                        fullPath,
                        false);

                case ByteStorageMode.Stream:

                    return new StreamByteDataSource(
                        fullPath);

                case ByteStorageMode.MemoryMapped:

                    return new MappedByteDataSource(
                        fullPath,
                        mappingWindowSize);

                default:

                    throw new ArgumentOutOfRangeException(
                        "storageMode");
            }
        }

        public static IByteDataSource FromBytes(
            byte[] data)
        {
            return new MemoryByteDataSource(data);
        }

        public static IByteDataSource FromStream(
            Stream stream,
            bool ownsStream)
        {
            return new StreamByteDataSource(
                stream,
                ownsStream);
        }

        public static IByteDataSource FromStreamRegion(
            Stream stream,
            long offset,
            long length,
            bool ownsStream,
            string sourcePath)
        {
            return new StreamByteDataSource(
                stream,
                offset,
                length,
                ownsStream,
                sourcePath);
        }
    }
}