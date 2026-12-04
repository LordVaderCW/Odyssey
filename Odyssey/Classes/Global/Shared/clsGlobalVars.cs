// Odyssey SDK: clsGlobalVars.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System.IO;
using Odyssey.Classes.Systems.FileFormats;

namespace Odyssey.Classes.Global.Shared
{
    /// <summary>Provides global vars functionality in the Odyssey.Classes.Global.Shared namespace.</summary>
    public class clsGlobalVars : clsGFF
    {
        #region Constructors

        /// <summary>Initializes a new instance of <c>clsGlobalVars</c>.</summary>
        /// <param name="KotorVerIndex">The kotor ver index value.</param>
        public clsGlobalVars(int KotorVerIndex)
            : base(KotorVerIndex)
        {
        }

        /// <summary>Initializes a new instance of <c>clsGlobalVars</c>.</summary>
        /// <param name="fs">The fs used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="KotorVerIndex">The kotor ver index value.</param>
        public clsGlobalVars(
            FileStream fs,
            int KotorVerIndex)
            : base(fs, KotorVerIndex, true)
        {
        }

        /// <summary>Initializes a new instance of <c>clsGlobalVars</c>.</summary>
        /// <param name="bytes">The bytes bytes.</param>
        /// <param name="KotorVerIndex">The kotor ver index value.</param>
        public clsGlobalVars(
            byte[] bytes,
            int KotorVerIndex)
            : base(bytes, KotorVerIndex, true)
        {
        }

        /// <summary>Initializes a new instance of <c>clsGlobalVars</c>.</summary>
        /// <param name="filepath">The file-system path used by this operation.</param>
        /// <param name="KotorVerIndex">The kotor ver index value.</param>
        public clsGlobalVars(
            string filepath,
            int KotorVerIndex)
            : base(filepath, KotorVerIndex, true)
        {
        }

        #endregion
    }
}