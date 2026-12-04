// Odyssey SDK: CreatureScriptEvent.cs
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

namespace Odyssey.Classes.Systems.Editor.Creatures
{
    /// <summary>Defines the available creature script event values.</summary>
    public enum CreatureScriptEvent
    {
        /// <summary>Selects on attacked (0).</summary>
        OnAttacked = 0,
        /// <summary>Selects on blocked (1).</summary>
        OnBlocked = 1,
        /// <summary>Selects on damaged (2).</summary>
        OnDamaged = 2,
        /// <summary>Selects on death (3).</summary>
        OnDeath = 3,
        /// <summary>Selects on dialogue (4).</summary>
        OnDialogue = 4,
        /// <summary>Selects on disturbed (5).</summary>
        OnDisturbed = 5,
        /// <summary>Selects on end dialogue (6).</summary>
        OnEndDialogue = 6,
        /// <summary>Selects on end round (7).</summary>
        OnEndRound = 7,
        /// <summary>Selects on heartbeat (8).</summary>
        OnHeartbeat = 8,
        /// <summary>Selects on notice (9).</summary>
        OnNotice = 9,
        /// <summary>Selects on rested (10).</summary>
        OnRested = 10,
        /// <summary>Selects on spawn (11).</summary>
        OnSpawn = 11,
        /// <summary>Selects on spell at (12).</summary>
        OnSpellAt = 12,
        /// <summary>Selects on user defined (13).</summary>
        OnUserDefined = 13
    }
}
