// Odyssey SDK: AppearanceModelNaming.cs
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
    /// Defines how appearance model and texture names
    /// are generated.
    /// </summary>
    public enum AppearanceModelNaming
    {
        /// <summary>Selects uniform (0).</summary>
        Uniform = 0,
        /// <summary>Selects sequential (1).</summary>
        Sequential = 1
    }
}
