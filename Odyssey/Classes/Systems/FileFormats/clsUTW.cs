// Odyssey SDK: clsUTW.cs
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
    /// Provides reading and editing of UTW
    /// waypoint template resources.
    /// </summary>
    public class clsUTW : clsGFF
    {
        #region Constants

        /// <summary>Stores the resource type.</summary>
        public const int ResourceType = 2058;

        /// <summary>Stores the resource extension.</summary>
        public const string ResourceExtension = "utw";
        /// <summary>Stores the resource signature.</summary>
        public const string ResourceSignature = "UTW ";

        #endregion

        #region Constructors

        /// <summary>
        /// Creates an empty waypoint resource.
        /// </summary>
        /// <param name="KotorVerIndex">The kotor ver index value.</param>
        public clsUTW(int KotorVerIndex)
            : base(KotorVerIndex)
        {
            KotorVersionIndex = KotorVerIndex;
        }

        /// <summary>
        /// Loads a waypoint resource from a file stream.
        /// </summary>
        /// <param name="fs">The fs used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="KotorVerIndex">The kotor ver index value.</param>
        public clsUTW(
            FileStream fs,
            int KotorVerIndex)
            : base(fs, KotorVerIndex, true)
        {
        }

        /// <summary>
        /// Loads a waypoint resource from binary data.
        /// </summary>
        /// <param name="bytes">The bytes bytes.</param>
        /// <param name="KotorVerIndex">The kotor ver index value.</param>
        public clsUTW(
            byte[] bytes,
            int KotorVerIndex)
            : base(bytes, KotorVerIndex, true)
        {
        }

        /// <summary>
        /// Loads a waypoint resource from a file.
        /// </summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="KotorVerIndex">The kotor ver index value.</param>
        public clsUTW(
            string filePath,
            int KotorVerIndex)
            : base(filePath, KotorVerIndex, true)
        {
        }

        #endregion
    }
}