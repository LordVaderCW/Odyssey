// Odyssey SDK: ModelPreviewState.cs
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

namespace Odyssey.Classes.Systems.ModelSystem.Preview
{
    /// <summary>Defines the available model preview state values.</summary>
    public enum ModelPreviewState
    {
        /// <summary>Selects empty (0).</summary>
        Empty = 0,
        /// <summary>Selects loading (1).</summary>
        Loading = 1,
        /// <summary>Selects ready (2).</summary>
        Ready = 2,
        /// <summary>Selects failed (3).</summary>
        Failed = 3,
        /// <summary>Selects closed (4).</summary>
        Closed = 4
    }
}