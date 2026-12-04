// Odyssey SDK: ByteDataSourceFactory.cs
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
    /// Creates binary data sources using explicit
    /// or automatic storage selection.
    /// </summary>
    public static class ByteDataSourceFactory
    {
        /// <summary>Stores the default memory threshold.</summary>
        public const long DefaultMemoryThreshold =
            64L * 1024L * 1024L;

        /// <summary>Stores the default mapped threshold.</summary>
        public const long DefaultMappedThreshold =
            1024L * 1024L * 1024L;

        /// <summary>Gets recommended mode.</summary>
        /// <param name="length">The length value.</param>
        /// <returns>The value of <c>GetRecommendedMode( length, DefaultMemoryThreshold, DefaultMappedThreshold)</c>.</returns>
        public static ByteStorageMode GetRecommendedMode(
            long length)
        {
            return GetRecommendedMode(
                length,
                DefaultMemoryThreshold,
                DefaultMappedThreshold);
        }

        /// <summary>Gets recommended mode.</summary>
        /// <param name="length">The length value.</param>
        /// <param name="memoryThreshold">The memory threshold value.</param>
        /// <param name="mappedThreshold">The mapped threshold value.</param>
        /// <returns>The resulting <c>ByteStorageMode</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: length; memoryThreshold; mappedThreshold.</exception>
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

        /// <summary>Opens the current object.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <returns>The value of <c>Open( path, ByteStorageMode.Automatic)</c>.</returns>
        public static IByteDataSource Open(string path)
        {
            return Open(
                path,
                ByteStorageMode.Automatic);
        }

        /// <summary>Opens the current object.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="storageMode">The storage mode value.</param>
        /// <returns>The resulting <c>IByteDataSource</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Opens the current object.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="storageMode">The storage mode value.</param>
        /// <param name="memoryThreshold">The memory threshold value.</param>
        /// <param name="mappedThreshold">The mapped threshold value.</param>
        /// <param name="mappingWindowSize">The mapping window size value.</param>
        /// <returns>The resulting <c>IByteDataSource</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: A valid file path is required..</exception>
        /// <exception cref="FileNotFoundException">An explicit check fails: The binary resource was not found..</exception>
        /// <exception cref="NotSupportedException">An explicit validation or operation check in this member fails.</exception>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: storageMode.</exception>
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

        /// <summary>Performs the from bytes operation.</summary>
        /// <param name="data">The data bytes.</param>
        /// <returns>The resulting <c>IByteDataSource</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static IByteDataSource FromBytes(
            byte[] data)
        {
            return new MemoryByteDataSource(data);
        }

        /// <summary>Performs the from stream operation.</summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="ownsStream">The owns stream value.</param>
        /// <returns>The resulting <c>IByteDataSource</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static IByteDataSource FromStream(
            Stream stream,
            bool ownsStream)
        {
            return new StreamByteDataSource(
                stream,
                ownsStream);
        }

        /// <summary>Performs the from stream region operation.</summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="offset">The offset value.</param>
        /// <param name="length">The length value.</param>
        /// <param name="ownsStream">The owns stream value.</param>
        /// <param name="sourcePath">The source path value.</param>
        /// <returns>The resulting <c>IByteDataSource</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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