// Odyssey SDK: DoorOpenState.cs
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

namespace Odyssey.Classes.Systems.Editor.Doors
{
    /// <summary>Defines the available door open state values.</summary>
    public enum DoorOpenState
    {
        /// <summary>Selects closed (0).</summary>
        Closed = 0,
        /// <summary>Selects open (1).</summary>
        Open = 1
    }
}