// Odyssey SDK: clsPackageTypeSelector.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Collections.Generic;

namespace Odyssey.Classes.Systems.Resources
{
    /// <summary>Provides package type selector functionality in the Odyssey.Classes.Systems.Resources namespace.</summary>
    public sealed class clsPackageTypeSelector
    {
        #region Backing Fields

        /// <summary>Stores the package types.</summary>
        private readonly HashSet<string> _packageTypes;

        /// <summary>Stores the package type.</summary>
        private string _packageType;

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>clsPackageTypeSelector</c>.</summary>
        public clsPackageTypeSelector()
        {
            _packageTypes = new HashSet<string>(
                StringComparer.OrdinalIgnoreCase);

            _packageTypes.Add("ERF");
            _packageTypes.Add("MOD");
            _packageTypes.Add("SAV");
            _packageTypes.Add("HAK");

            _packageType = String.Empty;
        }

        /// <summary>Initializes a new instance of <c>clsPackageTypeSelector</c>.</summary>
        /// <param name="packageType">The package type value.</param>
        public clsPackageTypeSelector(string packageType)
            : this()
        {
            SelectPackageType(packageType);
        }

        #endregion

        #region Public Properties

        /// <summary>Gets the package type.</summary>
        public string PackageType
        {
            get { return _packageType; }
        }

        /// <summary>Gets whether this object has selection.</summary>
        public bool HasSelection
        {
            get
            {
                return !String.IsNullOrEmpty(_packageType);
            }
        }

        /// <summary>Gets the file extension.</summary>
        public string FileExtension
        {
            get
            {
                return HasSelection
                    ? "." + _packageType.ToLowerInvariant()
                    : String.Empty;
            }
        }

        /// <summary>Gets the archive signature.</summary>
        public string ArchiveSignature
        {
            get
            {
                return HasSelection
                    ? _packageType.PadRight(4, ' ')
                    : String.Empty;
            }
        }

        /// <summary>Gets the available package types.</summary>
        public string[] AvailablePackageTypes
        {
            get
            {
                string[] result =
                    new string[_packageTypes.Count];

                _packageTypes.CopyTo(result);

                Array.Sort(
                    result,
                    StringComparer.OrdinalIgnoreCase);

                return result;
            }
        }

        #endregion

        #region Public Methods

        /// <summary>Selects package type.</summary>
        /// <param name="packageType">The package type value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: packageType.</exception>
        public void SelectPackageType(string packageType)
        {
            packageType = NormalisePackageType(packageType);

            if (!_packageTypes.Contains(packageType))
            {
                throw new ArgumentException(
                    "Unsupported package type: " + packageType,
                    "packageType");
            }

            _packageType = packageType;
        }

        /// <summary>Attempts to select package type.</summary>
        /// <param name="packageType">The package type value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool TrySelectPackageType(string packageType)
        {
            if (!IsSupportedPackageType(packageType))
            {
                return false;
            }

            SelectPackageType(packageType);

            return true;
        }

        /// <summary>Evaluates the IsSupportedPackageType predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="packageType">The package type value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool IsSupportedPackageType(string packageType)
        {
            if (String.IsNullOrWhiteSpace(packageType))
            {
                return false;
            }

            return _packageTypes.Contains(
                NormalisePackageType(packageType));
        }

        /// <summary>Registers package type.</summary>
        /// <param name="packageType">The package type value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: Package types must contain three characters.; Package types must contain ASCII letters..</exception>
        public void RegisterPackageType(string packageType)
        {
            packageType = NormalisePackageType(packageType);

            if (packageType.Length != 3)
            {
                throw new ArgumentException(
                    "Package types must contain three characters.",
                    "packageType");
            }

            foreach (char character in packageType)
            {
                if (character < 'A' || character > 'Z')
                {
                    throw new ArgumentException(
                        "Package types must contain ASCII letters.",
                        "packageType");
                }
            }

            _packageTypes.Add(packageType);
        }

        /// <summary>Clears selection.</summary>
        public void ClearSelection()
        {
            _packageType = String.Empty;
        }

        /// <summary>Gets required package type.</summary>
        /// <returns>The value of <c>_packageType</c>.</returns>
        /// <exception cref="InvalidOperationException">An explicit check fails: A package type has not been selected..</exception>
        public string GetRequiredPackageType()
        {
            if (!HasSelection)
            {
                throw new InvalidOperationException(
                    "A package type has not been selected.");
            }

            return _packageType;
        }

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The value of <c>_packageType</c>.</returns>
        public override string ToString()
        {
            return _packageType;
        }

        #endregion

        #region Internal Methods

        /// <summary>Performs the normalise package type operation.</summary>
        /// <param name="packageType">The package type value.</param>
        /// <returns>The value of <c>packageType.Trim() .TrimStart(&apos;.&apos;) .ToUpperInvariant()</c>.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: A package type is required..</exception>
        private static string NormalisePackageType(
            string packageType)
        {
            if (String.IsNullOrWhiteSpace(packageType))
            {
                throw new ArgumentException(
                    "A package type is required.",
                    "packageType");
            }

            return packageType.Trim()
                .TrimStart('.')
                .ToUpperInvariant();
        }

        #endregion
    }
}