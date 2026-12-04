// Odyssey SDK: ReferenceSearchScope.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;

namespace Odyssey.Classes.Systems.Resources.Search
{
    /// <summary>Defines the available reference search scope values.</summary>
    [Flags]
    public enum ReferenceSearchScope
    {
        /// <summary>Selects none (0).</summary>
        None = 0,

        /// <summary>Selects templates (1).</summary>
        Templates = 1,
        /// <summary>Selects ri ms (2).</summary>
        RIMs = 2,
        /// <summary>Selects scripts (4).</summary>
        Scripts = 4,
        /// <summary>Selects all bi fs (8).</summary>
        AllBIFs = 8,

        /// <summary>Selects override (16).</summary>
        Override = 16,
        /// <summary>Selects modules (32).</summary>
        Modules = 32,

        /// <summary>Selects all (Templates | RIMs | Scripts | AllBIFs | Override | Modules).</summary>
        All = Templates |
              RIMs |
              Scripts |
              AllBIFs |
              Override |
              Modules
    }
}