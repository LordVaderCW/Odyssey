// Odyssey SDK: ByteClassification.cs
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
    /// Defines the characteristics of an individual byte.
    /// </summary>
    [Flags]
    public enum ByteClassification
    {
        /// <summary>Selects none (0).</summary>
        None = 0,
        /// <summary>Selects null (1).</summary>
        Null = 1,
        /// <summary>Selects control (2).</summary>
        Control = 2,
        /// <summary>Selects printable ascii (4).</summary>
        PrintableAscii = 4,
        /// <summary>Selects high ascii (8).</summary>
        HighAscii = 8,
        /// <summary>Selects non printable (16).</summary>
        NonPrintable = 16,
        /// <summary>Selects whitespace (32).</summary>
        Whitespace = 32,
        /// <summary>Selects numeric (64).</summary>
        Numeric = 64,
        /// <summary>Selects alphabetic (128).</summary>
        Alphabetic = 128,
        /// <summary>Selects punctuation (256).</summary>
        Punctuation = 256
    }
}
