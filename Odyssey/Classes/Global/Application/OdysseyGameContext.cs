// Odyssey SDK: OdysseyGameContext.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.IO;

namespace Odyssey.Classes.Global.Application
{
    /// <summary>Describes a configured game installation and its standard resource locations.</summary>
    public sealed class OdysseyGameContext
    {
        /// <summary>Initializes a new instance of <c>OdysseyGameContext</c>.</summary>
        /// <param name="version">SDK game index: 0 for KotOR, 1 for KotOR II.</param>
        /// <param name="directory">The directory value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: version.</exception>
        public OdysseyGameContext(
            int version,
            string directory)
        {
            if (version != 0 && version != 1)
            {
                throw new ArgumentOutOfRangeException("version");
            }

            Version = version;

            DirectoryPath = String.IsNullOrWhiteSpace(directory)
                ? String.Empty
                : Path.GetFullPath(directory);
        }

        /// <summary>Gets the SDK game index: 0 for KotOR or 1 for KotOR II.</summary>
        public int Version
        {
            get;
            private set;
        }

        /// <summary>Gets the full configured game directory, or an empty string when no directory was supplied.</summary>
        public string DirectoryPath
        {
            get;
            private set;
        }

        /// <summary>Gets the game name.</summary>
        public string GameName
        {
            get
            {
                return Version == 0
                    ? "KotOR I"
                    : "KotOR II: TSL";
            }
        }

        /// <summary>Gets the key path.</summary>
        public string KeyPath
        {
            get
            {
                return Combine("chitin.key");
            }
        }

        /// <summary>Gets the dialog tlk path.</summary>
        public string DialogTlkPath
        {
            get
            {
                return Combine("dialog.tlk");
            }
        }

        /// <summary>Gets the override path.</summary>
        public string OverridePath
        {
            get
            {
                return Combine("override");
            }
        }

        /// <summary>Gets the modules path.</summary>
        public string ModulesPath
        {
            get
            {
                return Combine("modules");
            }
        }

        /// <summary>Gets whether the configured installation has a chitin.key file.</summary>
        /// <remarks>This is an availability check, not validation of every archive or game file.</remarks>
        public bool IsAvailable
        {
            get
            {
                return DirectoryPath.Length != 0 &&
                       File.Exists(KeyPath);
            }
        }

        /// <summary>Combines the current object.</summary>
        /// <param name="name">The name value.</param>
        /// <returns>The value of <c>DirectoryPath.Length == 0 ? String.Empty : Path.Combine(DirectoryPath, name)</c>.</returns>
        private string Combine(string name)
        {
            return DirectoryPath.Length == 0
                ? String.Empty
                : Path.Combine(DirectoryPath, name);
        }

        /// <summary>Throws DirectoryNotFoundException when the configured game is unavailable.</summary>
        /// <exception cref="DirectoryNotFoundException">An explicit validation or operation check in this member fails.</exception>
        public void EnsureAvailable()
        {
            if (!IsAvailable)
            {
                throw new DirectoryNotFoundException(
                    "Game installation unavailable: " + GameName);
            }
        }
    }
}