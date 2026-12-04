// Odyssey SDK: clsUTI.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.IO;

namespace Odyssey.Classes.Systems.FileFormats
{
    /// <summary>
    /// Represents an Odyssey Engine Universal Template
    /// Item (UTI) resource.
    ///
    /// UTI resources use the Generic File Format (GFF)
    /// to store item definitions, properties, descriptions,
    /// base item references and associated metadata.
    /// </summary>
    public class clsUTI : clsGFF
    {
        #region Constants

        /// <summary>Stores the resource type.</summary>
        public const int ResourceType = 2025;

        /// <summary>Stores the resource extension.</summary>
        public const string ResourceExtension = "uti";

        /// <summary>Stores the resource signature.</summary>
        public const string ResourceSignature = "UTI ";

        #endregion

        #region Constructors

        /// <summary>
        /// Initialises an empty UTI resource for the
        /// specified KOTOR game version.
        /// </summary>
        /// <param name="KotorVerIndex">
        /// Game version index.
        /// 0 = Knights of the Old Republic.
        /// 1 = Knights of the Old Republic II.
        /// </param>
        public clsUTI(int KotorVerIndex)
            : base(KotorVerIndex)
        {
            this.KotorVersionIndex = KotorVerIndex;
        }

        /// <summary>
        /// Initialises a UTI resource from an existing
        /// file stream.
        /// </summary>
        /// <param name="fs">The fs used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="KotorVerIndex">The kotor ver index value.</param>
        public clsUTI(
            FileStream fs,
            int KotorVerIndex)
            : base(fs, KotorVerIndex, true)
        {
        }

        /// <summary>
        /// Initialises a UTI resource from raw binary data.
        ///
        /// Suitable for resources extracted from BIFF,
        /// ERF, MOD and RIM archives.
        /// </summary>
        /// <param name="bytes">The bytes bytes.</param>
        /// <param name="KotorVerIndex">The kotor ver index value.</param>
        public clsUTI(
            byte[] bytes,
            int KotorVerIndex)
            : base(bytes, KotorVerIndex, true)
        {
        }

        /// <summary>
        /// Initialises a UTI resource directly from
        /// a file on disk.
        /// </summary>
        /// <param name="filepath">The file-system path used by this operation.</param>
        /// <param name="KotorVerIndex">The kotor ver index value.</param>
        public clsUTI(
            string filepath,
            int KotorVerIndex)
            : base(filepath, KotorVerIndex, true)
        {
        }

        #endregion
    }
}