// Odyssey SDK: clsUTT.cs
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
    /// Provides reading and editing of UTT
    /// trigger template resources.
    /// </summary>
    public class clsUTT : clsGFF
    {
        #region Constants

        /// <summary>Stores the resource type.</summary>
        public const int ResourceType = 2032;

        /// <summary>Stores the resource extension.</summary>
        public const string ResourceExtension = "utt";
        /// <summary>Stores the resource signature.</summary>
        public const string ResourceSignature = "UTT ";

        #endregion

        #region Constructors

        /// <summary>
        /// Creates an empty trigger resource.
        /// </summary>
        /// <param name="KotorVerIndex">The kotor ver index value.</param>
        public clsUTT(int KotorVerIndex)
            : base(KotorVerIndex)
        {
            KotorVersionIndex = KotorVerIndex;
        }

        /// <summary>
        /// Loads a trigger resource from a file stream.
        /// </summary>
        /// <param name="fs">The fs used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="KotorVerIndex">The kotor ver index value.</param>
        public clsUTT(
            FileStream fs,
            int KotorVerIndex)
            : base(fs, KotorVerIndex, true)
        {
        }

        /// <summary>
        /// Loads a trigger resource from binary data.
        /// </summary>
        /// <param name="bytes">The bytes bytes.</param>
        /// <param name="KotorVerIndex">The kotor ver index value.</param>
        public clsUTT(
            byte[] bytes,
            int KotorVerIndex)
            : base(bytes, KotorVerIndex, true)
        {
        }

        /// <summary>
        /// Loads a trigger resource from a file.
        /// </summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="KotorVerIndex">The kotor ver index value.</param>
        public clsUTT(
            string filePath,
            int KotorVerIndex)
            : base(filePath, KotorVerIndex, true)
        {
        }

        #endregion
    }
}