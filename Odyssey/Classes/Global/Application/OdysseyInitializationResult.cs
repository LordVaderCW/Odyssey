// Odyssey SDK: OdysseyInitializationResult.cs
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

namespace Odyssey.Classes.Global.Application
{
    /// <summary>Captures game availability at the time an application context is initialized.</summary>
    public sealed class OdysseyInitializationResult
    {
        /// <summary>Initializes a new instance of <c>OdysseyInitializationResult</c>.</summary>
        /// <param name="context">The context value.</param>
        internal OdysseyInitializationResult(
            OdysseyContext context)
        {
            HasKotor1 = context.Kotor1.IsAvailable;
            HasKotor2 = context.Kotor2.IsAvailable;
        }

        /// <summary>Gets whether KotOR was available when this snapshot was created.</summary>
        public bool HasKotor1
        {
            get;
            private set;
        }

        /// <summary>Gets whether KotOR II was available when this snapshot was created.</summary>
        public bool HasKotor2
        {
            get;
            private set;
        }

        /// <summary>Gets whether either configured game was available at initialization.</summary>
        public bool HasAnyGame
        {
            get
            {
                return HasKotor1 || HasKotor2;
            }
        }
    }
}