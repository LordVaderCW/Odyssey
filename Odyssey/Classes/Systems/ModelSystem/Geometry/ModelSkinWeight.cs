// Odyssey SDK: ModelSkinWeight.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;

namespace Odyssey.Classes.Systems.ModelSystem.Geometry
{
    /// <summary>Provides model skin weight functionality in the Odyssey.Classes.Systems.ModelSystem.Geometry namespace.</summary>
    public sealed class ModelSkinWeight
    {
        /// <summary>Gets the bone name.</summary>
        public string BoneName { get; private set; }
        /// <summary>Gets the weight.</summary>
        public double Weight { get; private set; }

        /// <summary>Initializes a new instance of <c>ModelSkinWeight</c>.</summary>
        /// <param name="boneName">The bone name value.</param>
        /// <param name="weight">The weight value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: A bone name is required..</exception>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: weight.</exception>
        public ModelSkinWeight(string boneName, double weight)
        {
            if (string.IsNullOrWhiteSpace(boneName))
                throw new ArgumentException(
                    "A bone name is required.", "boneName");

            if (double.IsNaN(weight) ||
                double.IsInfinity(weight) ||
                weight < 0.0)
            {
                throw new ArgumentOutOfRangeException("weight");
            }

            BoneName = boneName.Trim();
            Weight = weight;
        }

        /// <summary>Clones the current object.</summary>
        /// <returns>The resulting <c>ModelSkinWeight</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public ModelSkinWeight Clone()
        {
            return new ModelSkinWeight(BoneName, Weight);
        }
    }
}