// Odyssey SDK: clsUTP.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System.IO;

namespace Odyssey.Classes.Systems.FileFormats
{
    /// <summary>
    /// Provides reading and editing of UTP
    /// placeable template resources.
    /// </summary>
    public class clsUTP : clsGFF
    {
        #region Constants

        /// <summary>Stores the resource type.</summary>
        public const int ResourceType = 2044;

        /// <summary>Stores the resource extension.</summary>
        public const string ResourceExtension = "utp";
        /// <summary>Stores the resource signature.</summary>
        public const string ResourceSignature = "UTP ";

        #endregion

        #region Constructors

        /// <summary>
        /// Creates an empty placeable resource.
        /// </summary>
        /// <param name="KotorVerIndex">The kotor ver index value.</param>
        public clsUTP(int KotorVerIndex)
            : base(KotorVerIndex)
        {
            KotorVersionIndex = KotorVerIndex;
        }

        /// <summary>
        /// Loads a placeable resource from a file stream.
        /// </summary>
        /// <param name="fs">The fs used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="KotorVerIndex">The kotor ver index value.</param>
        public clsUTP(
            FileStream fs,
            int KotorVerIndex)
            : base(fs, KotorVerIndex, true)
        {
        }

        /// <summary>
        /// Loads a placeable resource from binary data.
        /// </summary>
        /// <param name="bytes">The bytes bytes.</param>
        /// <param name="KotorVerIndex">The kotor ver index value.</param>
        public clsUTP(
            byte[] bytes,
            int KotorVerIndex)
            : base(bytes, KotorVerIndex, true)
        {
        }

        /// <summary>
        /// Loads a placeable resource from a file.
        /// </summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="KotorVerIndex">The kotor ver index value.</param>
        public clsUTP(
            string filePath,
            int KotorVerIndex)
            : base(filePath, KotorVerIndex, true)
        {
        }

        #endregion
    }
}