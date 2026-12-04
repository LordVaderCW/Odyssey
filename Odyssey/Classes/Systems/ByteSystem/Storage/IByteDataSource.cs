// Odyssey SDK: IByteDataSource.cs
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
    /// Defines a read-only, thread-safe binary data source.
    /// </summary>
    public interface IByteDataSource : IDisposable
    {
        /// <summary>Gets the length.</summary>
        long Length { get; }

        /// <summary>Gets the storage mode.</summary>
        ByteStorageMode StorageMode { get; }

        /// <summary>Gets the source path.</summary>
        string SourcePath { get; }

        /// <summary>Gets whether the disposed condition holds. Detailed conditions are not yet documented.</summary>
        bool IsDisposed { get; }

        /// <summary>Reads byte.</summary>
        /// <param name="offset">The offset value.</param>
        /// <returns>The resulting <c>byte</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        byte ReadByte(long offset);

        /// <summary>Reads the current object.</summary>
        /// <param name="offset">The offset value.</param>
        /// <param name="buffer">The buffer bytes.</param>
        /// <param name="bufferOffset">The buffer offset value.</param>
        /// <param name="count">The count value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        int Read(
            long offset,
            byte[] buffer,
            int bufferOffset,
            int count);
    }
}