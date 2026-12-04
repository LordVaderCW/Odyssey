// Odyssey SDK: PlaceableAppearanceEntry.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;

namespace Odyssey.Classes.Systems.Editor.Placeables
{
    /// <summary>Provides placeable appearance entry functionality in the Odyssey.Classes.Systems.Editor.Placeables namespace.</summary>
    public sealed class PlaceableAppearanceEntry
    {
        /// <summary>Initializes a new instance of <c>PlaceableAppearanceEntry</c>.</summary>
        /// <param name="id">The id value.</param>
        /// <param name="label">The label value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: id.</exception>
        public PlaceableAppearanceEntry(int id, string label)
        {
            if (id < 0)
                throw new ArgumentOutOfRangeException("id");

            ID = id;
            Label = label ?? String.Empty;
        }

        /// <summary>Gets the id.</summary>
        public int ID { get; private set; }

        /// <summary>Gets the label.</summary>
        public string Label { get; private set; }

        /// <summary>Gets whether the defined condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsDefined
        {
            get
            {
                return !String.IsNullOrWhiteSpace(Label)
                    && Label != "****";
            }
        }

        /// <summary>Gets the display name.</summary>
        public string DisplayName
        {
            get
            {
                return String.Format("{0} - {1}", ID, Label);
            }
        }

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The value of <c>Label</c>.</returns>
        public override string ToString()
        {
            return Label;
        }
    }
}