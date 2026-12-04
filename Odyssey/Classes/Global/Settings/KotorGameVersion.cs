// Odyssey SDK: KotorGameVersion.cs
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

namespace Odyssey.Classes.Global.Settings
{
    /// <summary>Defines the available kotor game version values.</summary>
    public enum KotorGameVersion
    {
        /// <summary>Selects unknown (-1).</summary>
        Unknown = -1,
        /// <summary>Selects kotor1 (0).</summary>
        Kotor1 = 0,
        /// <summary>Selects kotor2 (1).</summary>
        Kotor2 = 1
    }
}