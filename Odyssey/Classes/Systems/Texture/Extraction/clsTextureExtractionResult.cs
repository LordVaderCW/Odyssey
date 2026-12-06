// Odyssey SDK: clsTextureExtractionResult.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;

namespace Odyssey.Classes.Systems.Texture.Extraction
{
    /// <summary>Provides texture extraction result functionality in the Odyssey.Classes.Systems.Texture.Extraction namespace.</summary>
    public class TextureExtractionResult
    {
        /// <summary>Gets or sets the resource.</summary>
        public TextureResourceEntry Resource { get; set; }

        /// <summary>Gets or sets the output path.</summary>
        public string OutputPath { get; set; }

        /// <summary>Gets or sets the success.</summary>
        public bool Success { get; set; }

        /// <summary>Gets or sets the error.</summary>
        public Exception Error { get; set; }

        /// <summary>Gets the error message.</summary>
        public string ErrorMessage
        {
            get
            {
                return this.Error == null
                    ? string.Empty
                    : this.Error.Message;
            }
        }

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public override string ToString()
        {
            if (this.Success)
            {
                return "Exported: " + this.OutputPath;
            }

            return "Failed: " + this.ErrorMessage;
        }
    }
}