// Odyssey SDK: Options.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.IO;
using System.Collections.Generic;

namespace Odyssey.Classes.Global.Settings
{
    /// <summary>Carries host-configurable installation paths and SDK behaviour settings.</summary>
    /// <remarks>Supplying Options to clsMain.Initialize avoids loading global UserSettings. Persisting this object is a separate operation.</remarks>
    [Serializable]
    public class Options
    {
        #region Resource Locations

        /// <summary>Stores the current data location.</summary>
        public string CurrentDataLocation;
        /// <summary>Stores the current kot or location.</summary>
        public string CurrentKotORLocation;
        /// <summary>Stores the current module location.</summary>
        public string CurrentModuleLocation;
        /// <summary>Stores the current override location.</summary>
        public string CurrentOverrideLocation;
        /// <summary>Stores the current key file location.</summary>
        public string CurrentKeyFileLocation;
        /// <summary>Stores the current rims location.</summary>
        public string CurrentRimsLocation;

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>Options</c>.</summary>
        public Options()
        {
            this.GameInstallations = new List<GameInstallationProfile>();
            this.ModuleExtractPath = string.Empty;
            this.bModelExtraction_EachModelInOwnDirectory = true;
        }

        #endregion

        #region Properties

        /// <summary>Optional named installation profiles. Legacy root settings remain supported.</summary>
        public List<GameInstallationProfile> GameInstallations { get; set; }

        /// <summary>Finds the profile matching the selected legacy root, preferring the default for that game.</summary>
        public GameInstallationProfile GetInstallation(int gameIndex)
        {
            string directory = KotorLocation(gameIndex);
            if (String.IsNullOrWhiteSpace(directory) || GameInstallations == null) return null;
            string root = Path.GetFullPath(directory).TrimEnd('\\', '/');
            GameInstallationProfile found = null;
            foreach (GameInstallationProfile profile in GameInstallations)
                if (profile != null && profile.GameVersion == gameIndex && !String.IsNullOrWhiteSpace(profile.DirectoryPath) &&
                    String.Equals(root, Path.GetFullPath(profile.DirectoryPath).TrimEnd('\\', '/'), StringComparison.OrdinalIgnoreCase))
                { found = profile; if (profile.IsDefault) break; }
            return found;
        }

        /// <summary>Gets or sets the b model extraction extract animations.</summary>
        public bool bModelExtraction_ExtractAnimations { get; set; }

        /// <summary>Gets or sets the b model extraction convert skin to trimesh.</summary>
        public bool bModelExtraction_ConvertSkinToTrimesh { get; set; }

        /// <summary>Gets or sets the b model extraction each model in own directory.</summary>
        public bool bModelExtraction_EachModelInOwnDirectory { get; set; }

        /// <summary>Gets or sets the model export location.</summary>
        public string ModelExportLocation { get; set; }

        /// <summary>Gets or sets the module extract path.</summary>
        public string ModuleExtractPath { get; set; }

        /// <summary>Gets or sets the KotOR installation root containing chitin.key.</summary>
        public string defaultKotORLocation { get; set; }

        /// <summary>Gets or sets the KotOR II installation root containing chitin.key.</summary>
        public string defaultKotORLocation2 { get; set; }

        /// <summary>Gets or sets the default save location.</summary>
        public string defaultSaveLocation { get; set; }

        /// <summary>Gets or sets the default import location.</summary>
        public string defaultImportLocation { get; set; }

        /// <summary>Gets or sets whether game-resource lookup checks Override before KEY/BIF archives.</summary>
        public bool bUseOverrideFiles { get; set; }

        /// <summary>Gets or sets the b always unknown gf fas text.</summary>
        public bool bAlwaysUnknownGFFasText { get; set; }

        /// <summary>Gets or sets the b always convert tpc2 tga.</summary>
        public bool bAlwaysConvertTPC2TGA { get; set; }

        #endregion

        #region Game Paths

        /// <summary>Gets the configured installation path for an SDK game index.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The configured path for index 0 or 1, or null for any other index.</returns>
        public string KotorLocation(int index)
        {
            switch (index)
            {
                case 0:
                    return this.defaultKotORLocation;

                case 1:
                    return this.defaultKotORLocation2;

                default:
                    return null;
            }
        }

        /// <summary>Combines the configured game directory with chitin.key.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The key-file path, or null when the selected installation path is absent or the index is invalid. This method does not test file existence.</returns>
        public string KeyFileLocation(int index)
        {
            string location = this.KotorLocation(index);

            if (string.IsNullOrWhiteSpace(location))
            {
                return null;
            }

            var profile = GetInstallation(index);
            return profile == null ? Path.Combine(location, "chitin.key") : profile.Resolve(profile.KeyFile, "chitin.key");
        }

        #endregion
    }
}
