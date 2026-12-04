// Odyssey SDK: TriggerScriptEvents.cs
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

namespace Odyssey.Classes.Systems.Editor.Triggers
{
    /// <summary>Defines the available trigger script event values.</summary>
    public enum TriggerScriptEvent
    {
        /// <summary>Selects on click (0).</summary>
        OnClick = 0,
        /// <summary>Selects on disarm (1).</summary>
        OnDisarm = 1,
        /// <summary>Selects on trap triggered (2).</summary>
        OnTrapTriggered = 2,
        /// <summary>Selects on heartbeat (3).</summary>
        OnHeartbeat = 3,
        /// <summary>Selects on enter (4).</summary>
        OnEnter = 4,
        /// <summary>Selects on exit (5).</summary>
        OnExit = 5,
        /// <summary>Selects on user defined (6).</summary>
        OnUserDefined = 6
    }
}
