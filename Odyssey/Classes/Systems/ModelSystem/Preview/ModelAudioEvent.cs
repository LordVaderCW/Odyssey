// Odyssey SDK: ModelAudioEvent.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;

namespace Odyssey.Classes.Systems.ModelSystem.Preview
{
    /// <summary>Provides model audio event functionality in the Odyssey.Classes.Systems.ModelSystem.Preview namespace.</summary>
    public sealed class ModelAudioEvent
    {
        /// <summary>Gets the label.</summary>
        public string Label { get; private set; }

        /// <summary>Gets the res ref.</summary>
        public string ResRef { get; private set; }

        /// <summary>Initializes a new instance of <c>ModelAudioEvent</c>.</summary>
        /// <param name="label">The label value.</param>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        public ModelAudioEvent(
            string label,
            string resRef)
        {
            Label = label ?? String.Empty;
            ResRef = resRef ?? String.Empty;
        }

        /// <summary>Gets whether the available condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsAvailable
        {
            get
            {
                return !String.IsNullOrEmpty(ResRef);
            }
        }

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The value of <c>Label + &quot; — &quot; + (IsAvailable ? ResRef : &quot;unavailable&quot;)</c>.</returns>
        public override string ToString()
        {
            return Label + " — " +
                (IsAvailable ? ResRef : "unavailable");
        }
    }
}