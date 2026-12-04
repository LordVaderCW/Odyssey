// Odyssey SDK: ModelAnimationTrackType.cs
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

namespace Odyssey.Classes.Systems.ModelSystem.Animation
{
    /// <summary>Defines the available model animation track type values.</summary>
    public enum ModelAnimationTrackType
    {
        /// <summary>Selects translation (0).</summary>
        Translation = 0,
        /// <summary>Selects rotation (1).</summary>
        Rotation = 1,
        /// <summary>Selects scale (2).</summary>
        Scale = 2
    }
}
