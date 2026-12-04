// Odyssey SDK: MapAvailability.cs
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

namespace Odyssey.Classes.Systems.MapSystem
{
    /// <summary>Defines the available map availability values.</summary>
    public enum MapAvailability
    {
        /// <summary>Selects unsupported (0).</summary>
        Unsupported = 0,
        /// <summary>Selects file missing (1).</summary>
        FileMissing = 1,
        /// <summary>Selects available (2).</summary>
        Available = 2
    }
}
