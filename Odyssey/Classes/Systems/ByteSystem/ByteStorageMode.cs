// Odyssey SDK: ByteStorageMode.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Odyssey.Classes.Systems.ByteSystem
{
    /// <summary>
    /// Defines the storage mechanism used to access binary data.
    /// </summary>
    public enum ByteStorageMode
    {
        /// <summary>Selects automatic (0).</summary>
        Automatic = 0,
        /// <summary>Selects memory (1).</summary>
        Memory = 1,
        /// <summary>Selects stream (2).</summary>
        Stream = 2,
        /// <summary>Selects memory mapped (3).</summary>
        MemoryMapped = 3
    }
}
