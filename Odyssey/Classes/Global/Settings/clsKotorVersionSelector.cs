// Odyssey SDK: clsKotorVersionSelector.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;

namespace Odyssey.Classes.Global.Settings
{
    /// <summary>Provides kotor version selector functionality in the Odyssey.Classes.Global.Settings namespace.</summary>
    public sealed class clsKotorVersionSelector
    {
        /// <summary>Stores the selected version.</summary>
        private KotorGameVersion _selectedVersion;
        /// <summary>Stores the file name.</summary>
        private string _fileName;

        /// <summary>Initializes a new instance of <c>clsKotorVersionSelector</c>.</summary>
        public clsKotorVersionSelector()
        {
            _selectedVersion = KotorGameVersion.Unknown;
            _fileName = String.Empty;
        }

        /// <summary>Initializes a new instance of <c>clsKotorVersionSelector</c>.</summary>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        public clsKotorVersionSelector(int kotorVersionIndex)
            : this()
        {
            SelectVersion(kotorVersionIndex);
        }

        /// <summary>Initializes a new instance of <c>clsKotorVersionSelector</c>.</summary>
        /// <param name="version">The version value.</param>
        public clsKotorVersionSelector(KotorGameVersion version)
            : this()
        {
            SelectVersion(version);
        }

        /// <summary>Gets or sets the file name.</summary>
        public string FileName
        {
            get { return _fileName; }
            set { _fileName = value ?? String.Empty; }
        }

        /// <summary>Gets the selected version.</summary>
        public KotorGameVersion SelectedVersion
        {
            get { return _selectedVersion; }
        }

        /// <summary>Gets the kotor ver index selected.</summary>
        public int KotorVerIndexSelected
        {
            get { return (int)_selectedVersion; }
        }

        /// <summary>Gets whether this object has selection.</summary>
        public bool HasSelection
        {
            get
            {
                return IsValidVersion(
                    (int)_selectedVersion);
            }
        }

        /// <summary>Gets the game name.</summary>
        public string GameName
        {
            get { return GetGameName(_selectedVersion); }
        }

        /// <summary>Selects version.</summary>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: kotorVersionIndex.</exception>
        public void SelectVersion(int kotorVersionIndex)
        {
            if (!IsValidVersion(kotorVersionIndex))
            {
                throw new ArgumentOutOfRangeException(
                    "kotorVersionIndex");
            }

            _selectedVersion =
                (KotorGameVersion)kotorVersionIndex;
        }

        /// <summary>Selects version.</summary>
        /// <param name="version">The version value.</param>
        public void SelectVersion(KotorGameVersion version)
        {
            SelectVersion((int)version);
        }

        /// <summary>Clears selection.</summary>
        public void ClearSelection()
        {
            _selectedVersion = KotorGameVersion.Unknown;
        }

        /// <summary>Gets required version index.</summary>
        /// <returns>The value of <c>(int)_selectedVersion</c>.</returns>
        /// <exception cref="InvalidOperationException">An explicit check fails: A KotOR game version has not been selected..</exception>
        public int GetRequiredVersionIndex()
        {
            if (!HasSelection)
            {
                throw new InvalidOperationException(
                    "A KotOR game version has not been selected.");
            }

            return (int)_selectedVersion;
        }

        /// <summary>Evaluates the IsValidVersion predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="versionIndex">The SDK game index: 0 for KotOR, 1 for KotOR II.</param>
        /// <returns>The value of <c>versionIndex == 0 || versionIndex == 1</c>.</returns>
        public static bool IsValidVersion(int versionIndex)
        {
            return versionIndex == 0 || versionIndex == 1;
        }

        /// <summary>Gets game name.</summary>
        /// <param name="version">The version value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static string GetGameName(KotorGameVersion version)
        {
            switch (version)
            {
                case KotorGameVersion.Kotor1:
                    return "Star Wars: Knights of the Old Republic";

                case KotorGameVersion.Kotor2:
                    return "Star Wars: Knights of the Old Republic II";

                default:
                    return "Unknown";
            }
        }
    }
}