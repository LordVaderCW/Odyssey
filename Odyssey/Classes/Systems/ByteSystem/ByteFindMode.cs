// Odyssey SDK: ByteFindMode.cs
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
    /// Defines the encoding used when constructing
    /// a binary search pattern.
    /// </summary>
    public enum ByteFindMode
    {
        /// <summary>Selects hex (0).</summary>
        Hex = 0,
        /// <summary>Selects ansi (1).</summary>
        ANSI = 1,
        /// <summary>Selects ascii (2).</summary>
        ASCII = 2,
        /// <summary>Selects utf8 (3).</summary>
        UTF8 = 3,
        /// <summary>Selects unicode (4).</summary>
        Unicode = 4,
        /// <summary>Selects unicode big endian (5).</summary>
        UnicodeBigEndian = 5,
        /// <summary>Selects binary (6).</summary>
        Binary = 6,
        /// <summary>Selects decimal (7).</summary>
        Decimal = 7
    }
}