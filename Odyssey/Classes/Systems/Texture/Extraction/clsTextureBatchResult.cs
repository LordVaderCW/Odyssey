// Odyssey SDK: clsTextureBatchResult.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System.Collections.Generic;

namespace Odyssey.Classes.Systems.Texture.Extraction
{
    /// <summary>Provides texture batch result functionality in the Odyssey.Classes.Systems.Texture.Extraction namespace.</summary>
    public class TextureBatchResult
    {
        /// <summary>Initializes a new instance of <c>TextureBatchResult</c>.</summary>
        public TextureBatchResult()
        {
            this.Entries =
                new List<TextureExtractionResult>();
        }

        /// <summary>Gets or sets the requested count.</summary>
        public int RequestedCount { get; set; }

        /// <summary>Gets or sets the export format.</summary>
        public string ExportFormat { get; set; }

        /// <summary>Gets or sets the output path.</summary>
        public string OutputPath { get; set; }

        /// <summary>Gets the entries.</summary>
        public List<TextureExtractionResult> Entries
        {
            get;
            private set;
        }

        /// <summary>Gets the processed count.</summary>
        public int ProcessedCount
        {
            get
            {
                return this.Entries.Count;
            }
        }

        /// <summary>Gets the exported count.</summary>
        public int ExportedCount
        {
            get
            {
                int count = 0;

                foreach (TextureExtractionResult entry
                    in this.Entries)
                {
                    if (entry.Success)
                    {
                        count++;
                    }
                }

                return count;
            }
        }

        /// <summary>Gets the failed count.</summary>
        public int FailedCount
        {
            get
            {
                return this.ProcessedCount -
                    this.ExportedCount;
            }
        }

        /// <summary>Gets the success.</summary>
        public bool Success
        {
            get
            {
                return this.ProcessedCount ==
                       this.RequestedCount &&
                       this.FailedCount == 0;
            }
        }

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public override string ToString()
        {
            return string.Format(
                "Batch export complete. " +
                "Exported {0} of {1} textures. " +
                "Failed: {2}.",
                this.ExportedCount,
                this.RequestedCount,
                this.FailedCount);
        }
    }
}