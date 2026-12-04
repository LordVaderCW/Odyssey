// Odyssey SDK: DoorScriptEvent.cs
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
    /// <summary>Defines the available door script event values.</summary>
    public enum DoorScriptEvent
    {
        /// <summary>Selects on click (0).</summary>
        OnClick = 0,
        /// <summary>Selects on closed (1).</summary>
        OnClosed = 1,
        /// <summary>Selects on damaged (2).</summary>
        OnDamaged = 2,
        /// <summary>Selects on death (3).</summary>
        OnDeath = 3,
        /// <summary>Selects on disarm (4).</summary>
        OnDisarm = 4,
        /// <summary>Selects on fail to open (5).</summary>
        OnFailToOpen = 5,
        /// <summary>Selects on heartbeat (6).</summary>
        OnHeartbeat = 6,
        /// <summary>Selects on lock (7).</summary>
        OnLock = 7,
        /// <summary>Selects on melee attacked (8).</summary>
        OnMeleeAttacked = 8,
        /// <summary>Selects on open (9).</summary>
        OnOpen = 9,
        /// <summary>Selects on spell cast at (10).</summary>
        OnSpellCastAt = 10,
        /// <summary>Selects on trap triggered (11).</summary>
        OnTrapTriggered = 11,
        /// <summary>Selects on unlock (12).</summary>
        OnUnlock = 12,
        /// <summary>Selects on user defined (13).</summary>
        OnUserDefined = 13
    }
}