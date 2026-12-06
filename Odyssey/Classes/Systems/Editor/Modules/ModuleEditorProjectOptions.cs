// Odyssey SDK: ModuleEditorProjectOptions.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;

namespace Odyssey.Classes.Systems.Editor.Modules
{
    /// <summary>
    /// Represents the persistent configuration of a module editor project.
    /// </summary>
    [Serializable]
    public class ModuleEditorProjectOptions
    {
        #region Properties

        /// <summary>
        /// Gets or sets the output directory for compiled MOD packages.
        /// </summary>
        public string ModuleEditorModOutputPath { get; set; }

        /// <summary>
        /// Gets or sets whether high-resolution maps should be used.
        /// </summary>
        public bool UseHiResMap { get; set; }

        /// <summary>
        /// Gets or sets whether creature resources are visible.
        /// </summary>
        public bool FilterShowCreatures { get; set; }

        /// <summary>
        /// Gets or sets whether door resources are visible.
        /// </summary>
        public bool FilterShowDoors { get; set; }

        /// <summary>
        /// Gets or sets whether placeable resources are visible.
        /// </summary>
        public bool FilterShowPlaceables { get; set; }

        /// <summary>
        /// Gets or sets whether encounter resources are visible.
        /// </summary>
        public bool FilterShowEncounters { get; set; }

        /// <summary>
        /// Gets or sets whether trigger resources are visible.
        /// </summary>
        public bool FilterShowTriggers { get; set; }

        /// <summary>
        /// Gets or sets whether merchant resources are visible.
        /// </summary>
        public bool FilterShowMerchants { get; set; }

        /// <summary>
        /// Gets or sets whether sound resources are visible.
        /// </summary>
        public bool FilterShowSounds { get; set; }

        /// <summary>
        /// Gets or sets whether waypoint resources are visible.
        /// </summary>
        public bool FilterShowWaypoints { get; set; }

        /// <summary>
        /// Gets or sets the preferred map display size.
        /// </summary>
        public string MapSize { get; set; }

        /// <summary>
        /// Gets or sets whether resource labels should be displayed.
        /// </summary>
        public bool ShowItemLabels { get; set; }

        /// <summary>
        /// Gets or sets whether resource tags should be displayed
        /// within the module palette.
        /// </summary>
        public bool ShowTagsOnModulePalette { get; set; }

        /// <summary>
        /// Gets or sets the last horizontal map scroll position.
        /// </summary>
        public int LastScrollPosX { get; set; }

        /// <summary>
        /// Gets or sets the last vertical map scroll position.
        /// </summary>
        public int LastScrollPosY { get; set; }

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new module project configuration
        /// using the default settings.
        /// </summary>
        public ModuleEditorProjectOptions()
        {
            Reset();
        }

        #endregion

        #region Configuration Management

        /// <summary>
        /// Restores all configuration properties to their default values.
        /// </summary>
        public void Reset()
        {
            ModuleEditorModOutputPath = string.Empty;

            UseHiResMap = true;

            FilterShowCreatures = true;
            FilterShowDoors = true;
            FilterShowPlaceables = true;
            FilterShowEncounters = true;
            FilterShowTriggers = true;
            FilterShowMerchants = true;
            FilterShowSounds = true;
            FilterShowWaypoints = true;

            MapSize = "small";

            ShowItemLabels = true;
            ShowTagsOnModulePalette = false;

            LastScrollPosX = 0;
            LastScrollPosY = 0;
        }

        /// <summary>
        /// Creates an independent copy of the current configuration.
        /// </summary>
        /// <returns>The value of <c>(ModuleEditorProjectOptions)MemberwiseClone()</c>.</returns>
        public ModuleEditorProjectOptions Clone()
        {
            return (ModuleEditorProjectOptions)MemberwiseClone();
        }

        /// <summary>
        /// Enables or disables all module resource visibility filters.
        /// </summary>
        /// <param name="visible">
        /// Determines whether resources should be visible.
        /// </param>
        public void SetAllResourceFilters(bool visible)
        {
            FilterShowCreatures = visible;
            FilterShowDoors = visible;
            FilterShowPlaceables = visible;
            FilterShowEncounters = visible;
            FilterShowTriggers = visible;
            FilterShowMerchants = visible;
            FilterShowSounds = visible;
            FilterShowWaypoints = visible;
        }

        /// <summary>
        /// Resets the stored map scroll position.
        /// </summary>
        public void ResetScrollPosition()
        {
            LastScrollPosX = 0;
            LastScrollPosY = 0;
        }

        #endregion
    }
}
