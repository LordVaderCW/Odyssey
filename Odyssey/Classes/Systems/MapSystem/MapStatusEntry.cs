// Odyssey SDK: MapStatusEntry.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;

namespace Odyssey.Classes.Systems.MapSystem
{
    /// <summary>Provides map status entry functionality in the Odyssey.Classes.Systems.MapSystem namespace.</summary>
    public sealed class MapStatusEntry
    {
        /// <summary>Gets or sets the map name.</summary>
        public string MapName { get; set; }

        /// <summary>Gets or sets the module name.</summary>
        public string ModuleName { get; set; }

        /// <summary>Gets or sets the map assembler.</summary>
        public string MapAssembler { get; set; }

        /// <summary>Gets or sets the map calibrator.</summary>
        public string MapCalibrator { get; set; }

        /// <summary>Gets or sets the small map path.</summary>
        public string SmallMapPath { get; set; }

        /// <summary>Gets or sets the large map path.</summary>
        public string LargeMapPath { get; set; }

        /// <summary>Gets or sets the small map status.</summary>
        public MapAvailability SmallMapStatus { get; set; }

        /// <summary>Gets or sets the large map status.</summary>
        public MapAvailability LargeMapStatus { get; set; }

        /// <summary>Initializes a new instance of <c>MapStatusEntry</c>.</summary>
        public MapStatusEntry()
        {
            MapName = String.Empty;
            ModuleName = String.Empty;
            MapAssembler = String.Empty;
            MapCalibrator = String.Empty;

            SmallMapPath = String.Empty;
            LargeMapPath = String.Empty;

            SmallMapStatus = MapAvailability.Unsupported;
            LargeMapStatus = MapAvailability.Unsupported;
        }

        /// <summary>Gets whether this object has small map.</summary>
        public bool HasSmallMap
        {
            get
            {
                return SmallMapStatus ==
                    MapAvailability.Available;
            }
        }

        /// <summary>Gets whether this object has large map.</summary>
        public bool HasLargeMap
        {
            get
            {
                return LargeMapStatus ==
                    MapAvailability.Available;
            }
        }

        /// <summary>Gets whether this object has any map.</summary>
        public bool HasAnyMap
        {
            get { return HasSmallMap || HasLargeMap; }
        }

        /// <summary>Gets whether this object has missing files.</summary>
        public bool HasMissingFiles
        {
            get
            {
                return SmallMapStatus ==
                    MapAvailability.FileMissing ||
                    LargeMapStatus ==
                    MapAvailability.FileMissing;
            }
        }

        /// <summary>Gets whether the unsupported condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsUnsupported
        {
            get
            {
                return SmallMapStatus ==
                    MapAvailability.Unsupported &&
                    LargeMapStatus ==
                    MapAvailability.Unsupported;
            }
        }

        /// <summary>Gets status text.</summary>
        /// <param name="availability">The availability value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: availability.</exception>
        public static string GetStatusText(
            MapAvailability availability)
        {
            switch (availability)
            {
                case MapAvailability.Available:
                    return "Available";

                case MapAvailability.FileMissing:
                    return "File Missing";

                case MapAvailability.Unsupported:
                    return "Unsupported";

                default:
                    throw new ArgumentOutOfRangeException(
                        "availability");
            }
        }

        /// <summary>Gets the small map status text.</summary>
        public string SmallMapStatusText
        {
            get
            {
                return GetStatusText(SmallMapStatus);
            }
        }

        /// <summary>Gets the large map status text.</summary>
        public string LargeMapStatusText
        {
            get
            {
                return GetStatusText(LargeMapStatus);
            }
        }

        /// <summary>Clones the current object.</summary>
        /// <returns>The value of <c>(MapStatusEntry)MemberwiseClone()</c>.</returns>
        public MapStatusEntry Clone()
        {
            return (MapStatusEntry)MemberwiseClone();
        }

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public override string ToString()
        {
            return String.Format(
                "{0}: Small = {1}, Large = {2}",
                MapName,
                SmallMapStatusText,
                LargeMapStatusText);
        }
    }
}