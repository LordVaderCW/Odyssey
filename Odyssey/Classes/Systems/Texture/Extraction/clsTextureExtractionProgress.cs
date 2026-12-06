// Odyssey SDK: clsTextureExtractionProgress.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

namespace Odyssey.Classes.Systems.Texture.Extraction
{
    /// <summary>Provides texture extraction progress functionality in the Odyssey.Classes.Systems.Texture.Extraction namespace.</summary>
    public class TextureExtractionProgress
    {
        /// <summary>Gets or sets the current index.</summary>
        public int CurrentIndex { get; set; }

        /// <summary>Gets or sets the total count.</summary>
        public int TotalCount { get; set; }

        /// <summary>Gets or sets the exported count.</summary>
        public int ExportedCount { get; set; }

        /// <summary>Gets or sets the failed count.</summary>
        public int FailedCount { get; set; }

        /// <summary>Gets or sets the resource.</summary>
        public TextureResourceEntry Resource { get; set; }

        /// <summary>Gets or sets the result.</summary>
        public TextureExtractionResult Result { get; set; }

        /// <summary>Gets the percentage.</summary>
        public int Percentage
        {
            get
            {
                if (this.TotalCount <= 0)
                {
                    return 0;
                }

                return (int)(
                    ((long)this.CurrentIndex * 100L) /
                    this.TotalCount);
            }
        }

        /// <summary>Gets the status.</summary>
        public string Status
        {
            get
            {
                string resourceName =
                    this.Resource == null
                    ? "Unknown resource"
                    : this.Resource.ResRef;

                string operation =
                    this.Result != null &&
                    this.Result.Success
                    ? "Exported"
                    : "Failed";

                return string.Format(
                    "{0} {1} ({2}/{3})",
                    operation,
                    resourceName,
                    this.CurrentIndex,
                    this.TotalCount);
            }
        }
    }
}