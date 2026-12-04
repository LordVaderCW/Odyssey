// Odyssey SDK: ErrorSeverity.cs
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

namespace Odyssey.Classes.Systems.ErrorSystem
{
    /// <summary>Defines the available error severity values.</summary>
    public enum ErrorSeverity
    {
        /// <summary>Selects information (0).</summary>
        Information = 0,

        /// <summary>Selects warning (1).</summary>
        Warning = 1,

        /// <summary>Selects error (2).</summary>
        Error = 2,

        /// <summary>Selects critical (3).</summary>
        Critical = 3,

        /// <summary>Selects fatal (4).</summary>
        Fatal = 4
    }
}
