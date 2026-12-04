// Odyssey SDK: TriggerType.cs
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
    /// <summary>Defines the available trigger type values.</summary>
    public enum TriggerType
    {
        /// <summary>Selects generic (0).</summary>
        Generic = 0,
        /// <summary>Selects transition (1).</summary>
        Transition = 1,
        /// <summary>Selects trap (2).</summary>
        Trap = 2
    }
}