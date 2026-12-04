// Odyssey SDK: AppearanceMovementRate.cs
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

namespace Odyssey.Classes.Systems.AppearanceSystem
{
    /// <summary>
    /// Defines the movement rate identifiers supported
    /// by the Odyssey appearance system.
    /// </summary>
    public enum AppearanceMovementRate
    {
        /// <summary>Selects no movement (0).</summary>
        NoMovement = 0,
        /// <summary>Selects wee folk (1).</summary>
        WeeFolk = 1,
        /// <summary>Selects very slow (2).</summary>
        VerySlow = 2,
        /// <summary>Selects slow (3).</summary>
        Slow = 3,
        /// <summary>Selects normal (4).</summary>
        Normal = 4,
        /// <summary>Selects fast (5).</summary>
        Fast = 5,
        /// <summary>Selects very fast (6).</summary>
        VeryFast = 6,
        /// <summary>Selects player (7).</summary>
        Player = 7,
        /// <summary>Selects huge (8).</summary>
        Huge = 8,
        /// <summary>Selects giant (9).</summary>
        Giant = 9,
        /// <summary>Selects d fast (10).</summary>
        DFast = 10
    }
}

