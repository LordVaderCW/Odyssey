// Odyssey SDK: ByteOrder.cs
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
    /// Defines the byte ordering used when interpreting
    /// multi-byte numerical values.
    /// </summary>
    public enum ByteOrder
    {
        /// <summary>Selects little endian (0).</summary>
        LittleEndian = 0,
        /// <summary>Selects big endian (1).</summary>
        BigEndian = 1
    }
}

