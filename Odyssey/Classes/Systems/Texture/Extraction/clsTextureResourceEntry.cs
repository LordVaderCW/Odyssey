// Odyssey SDK: clsTextureResourceEntry.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;

namespace Odyssey.Classes.Systems.Texture.Extraction
{
    /// <summary>Defines the available texture container type values.</summary>
    public enum TextureContainerType
    {
        /// <summary>Selects unknown (0).</summary>
        Unknown = 0,
        /// <summary>Selects loose file (1).</summary>
        LooseFile = 1,
        /// <summary>Selects biff (2).</summary>
        BIFF = 2,
        /// <summary>Selects erf (3).</summary>
        ERF = 3,
        /// <summary>Selects rim (4).</summary>
        RIM = 4
    }

    /// <summary>Provides texture resource entry functionality in the Odyssey.Classes.Systems.Texture.Extraction namespace.</summary>
    [Serializable]
    public class TextureResourceEntry
    {
        #region Constructors

        /// <summary>Initializes a new instance of <c>TextureResourceEntry</c>.</summary>
        public TextureResourceEntry()
        {
            this.ResRef = string.Empty;
            this.FilePath = string.Empty;
            this.ResourceType = -1;
            this.LocalResID = -1;
            this.ContainerType = TextureContainerType.Unknown;
        }

        /// <summary>Initializes a new instance of <c>TextureResourceEntry</c>.</summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="resourceType">The resource type value.</param>
        /// <param name="localResID">The local res id value.</param>
        /// <param name="containerType">The container type value.</param>
        public TextureResourceEntry(
            string resRef,
            string filePath,
            int resourceType,
            int localResID,
            TextureContainerType containerType)
        {
            this.ResRef = resRef;
            this.FilePath = filePath;
            this.ResourceType = resourceType;
            this.LocalResID = localResID;
            this.ContainerType = containerType;
        }

        #endregion

        #region Properties

        /// <summary>Gets or sets the res ref.</summary>
        public string ResRef { get; set; }

        /// <summary>Gets or sets the file path.</summary>
        public string FilePath { get; set; }

        /// <summary>Gets or sets the resource type.</summary>
        public int ResourceType { get; set; }

        /// <summary>Gets or sets the local res id.</summary>
        public int LocalResID { get; set; }

        /// <summary>Gets or sets the container type.</summary>
        public TextureContainerType ContainerType { get; set; }

        #endregion

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The value of <c>this.ResRef ?? string.Empty</c>.</returns>
        public override string ToString()
        {
            return this.ResRef ?? string.Empty;
        }
    }
}