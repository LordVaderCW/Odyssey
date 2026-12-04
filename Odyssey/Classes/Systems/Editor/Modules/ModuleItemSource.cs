// Odyssey SDK: ModuleItemSource.cs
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

namespace Odyssey.Classes.Systems.Editor.Modules
{
    /// <summary>Defines the available module item source values.</summary>
    public enum ModuleItemSource
    {
        /// <summary>Selects none (0).</summary>
        None = 0,

        /// <summary>Selects user palette (1).</summary>
        UserPalette = 1,

        /// <summary>Selects global templates (2).</summary>
        GlobalTemplates = 2,

        /// <summary>Selects templates bif (3).</summary>
        TemplatesBif = 3
    }
}
