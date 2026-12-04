// Odyssey SDK: MemoryByteDataSource.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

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
        /// <summary>Stores the data.</summary>
        private byte[] _data;

        /// <summary>Initializes a new instance of <c>MemoryByteDataSource</c>.</summary>
        /// <param name="data">The data bytes.</param>
        public MemoryByteDataSource(byte[] data)
            : this(data, String.Empty)
        {
        }

        /// <summary>Initializes a new instance of <c>MemoryByteDataSource</c>.</summary>
        /// <param name="data">The data bytes.</param>
        /// <param name="sourcePath">The source path value.</param>
        public MemoryByteDataSource(
            byte[] data,
            string sourcePath)
            : this(data, sourcePath, true)
        {
        }

        /// <summary>Initializes a new instance of <c>MemoryByteDataSource</c>.</summary>
        /// <param name="data">The data bytes.</param>
        /// <param name="sourcePath">The source path value.</param>
        /// <param name="copyData">The copy data value.</param>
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

        /// <summary>Gets length.</summary>
        /// <param name="data">The data bytes.</param>
        /// <returns>The value of <c>data.LongLength</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: data.</exception>
        private static long GetLength(byte[] data)
        {
            if (data == null)
            {
                throw new ArgumentNullException("data");
            }

            return data.LongLength;
        }

        /// <summary>Reads byte core.</summary>
        /// <param name="offset">The offset value.</param>
        /// <returns>The value of <c>_data[checked((int)offset)]</c>.</returns>
        protected override byte ReadByteCore(long offset)
        {
            return _data[checked((int)offset)];
        }

        /// <summary>Reads core.</summary>
        /// <param name="offset">The offset value.</param>
        /// <param name="buffer">The buffer bytes.</param>
        /// <param name="bufferOffset">The buffer offset value.</param>
        /// <param name="count">The count value.</param>
        /// <returns>The value of <c>count</c>.</returns>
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

        /// <summary>Releases resources used by core.</summary>
        protected override void DisposeCore()
        {
            _data = null;
        }
    }
}