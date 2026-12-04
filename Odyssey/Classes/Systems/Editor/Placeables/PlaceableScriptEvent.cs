// Odyssey SDK: PlaceableScriptEvent.cs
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

namespace Odyssey.Classes.Systems.Editor.Placeables
{
    /// <summary>Defines the available placeable script event values.</summary>
    public enum PlaceableScriptEvent
    {
        /// <summary>Selects on closed (0).</summary>
        OnClosed = 0,
        /// <summary>Selects on damaged (1).</summary>
        OnDamaged = 1,
        /// <summary>Selects on death (2).</summary>
        OnDeath = 2,
        /// <summary>Selects on disarm (3).</summary>
        OnDisarm = 3,
        /// <summary>Selects on end dialogue (4).</summary>
        OnEndDialogue = 4,
        /// <summary>Selects on heartbeat (5).</summary>
        OnHeartbeat = 5,
        /// <summary>Selects on inv disturbed (6).</summary>
        OnInvDisturbed = 6,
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
        /// <summary>Selects on used (13).</summary>
        OnUsed = 13,
        /// <summary>Selects on user defined (14).</summary>
        OnUserDefined = 14
    }
}