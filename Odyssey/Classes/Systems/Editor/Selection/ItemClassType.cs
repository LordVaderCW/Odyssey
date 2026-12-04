// Odyssey SDK: ItemClassType.cs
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

namespace Odyssey.Classes.Systems.Editor.Selection
{
    /// <summary>Defines the available item class type values.</summary>
    public enum ItemClassType
    {
        /// <summary>Selects none (0).</summary>
        None = 0,
        /// <summary>Selects reference (1).</summary>
        Reference = 1,
        /// <summary>Selects instance (2).</summary>
        Instance = 2
    }
}
