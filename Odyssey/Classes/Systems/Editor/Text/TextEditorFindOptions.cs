// Odyssey SDK: TextEditorFindOptions.cs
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

namespace Odyssey.Classes.Systems.Editor.Text
{
    /// <summary>Defines the available text editor find options values.</summary>
    [Flags]
    public enum TextEditorFindOptions
    {
        /// <summary>Selects none (0).</summary>
        None = 0,
        /// <summary>Selects match case (1).</summary>
        MatchCase = 1,
        /// <summary>Selects whole word (2).</summary>
        WholeWord = 2,
        /// <summary>Selects reverse (4).</summary>
        Reverse = 4,
        /// <summary>Selects wrap around (8).</summary>
        WrapAround = 8
    }
}
