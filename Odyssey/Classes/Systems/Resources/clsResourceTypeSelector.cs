// Odyssey SDK: clsResourceTypeSelector.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Collections;
using System.Collections.Generic;

namespace Odyssey.Classes.Systems.Resources
{
    /// <summary>Provides resource type selector functionality in the Odyssey.Classes.Systems.Resources namespace.</summary>
    public sealed class clsResourceTypeSelector
    {
        /// <summary>Stores the resource types.</summary>
        private readonly Dictionary<string, int> _resourceTypes;
        /// <summary>Stores the selected types.</summary>
        private readonly HashSet<string> _selectedTypes;

        /// <summary>Initializes a new instance of <c>clsResourceTypeSelector</c>.</summary>
        public clsResourceTypeSelector()
            : this(GetDefaultResourceTypeID)
        {
        }

        /// <summary>Initializes a new instance of <c>clsResourceTypeSelector</c>.</summary>
        /// <param name="resourceTypeResolver">The resource type resolver callback.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: resourceTypeResolver.</exception>
        public clsResourceTypeSelector(
            Func<string, int> resourceTypeResolver)
        {
            if (resourceTypeResolver == null)
            {
                throw new ArgumentNullException(
                    "resourceTypeResolver");
            }

            _resourceTypes = new Dictionary<string, int>(
                StringComparer.OrdinalIgnoreCase);

            _selectedTypes = new HashSet<string>(
                StringComparer.OrdinalIgnoreCase);

            string[] extensions = new string[]
            {
                "are", "git", "ifo", "ncs",
                "pth", "utc", "utd", "ute",
                "utm", "utp", "uts", "utt",
                "utw"
            };

            foreach (string extension in extensions)
            {
                RegisterResourceType(
                    extension,
                    resourceTypeResolver(extension));
            }
        }

        /// <summary>Gets the count.</summary>
        public int Count
        {
            get { return _selectedTypes.Count; }
        }

        /// <summary>Gets whether this object has selection.</summary>
        public bool HasSelection
        {
            get { return Count > 0; }
        }

        /// <summary>Gets the selected res types.</summary>
        public Hashtable SelectedResTypes
        {
            get
            {
                if (!HasSelection)
                {
                    return null;
                }

                Hashtable result = new Hashtable();

                foreach (string extension in _selectedTypes)
                {
                    result[_resourceTypes[extension]] = 0;
                }

                return result;
            }
        }

        /// <summary>Gets the available resource types.</summary>
        public string[] AvailableResourceTypes
        {
            get
            {
                string[] result =
                    new string[_resourceTypes.Count];

                _resourceTypes.Keys.CopyTo(result, 0);

                Array.Sort(
                    result,
                    StringComparer.OrdinalIgnoreCase);

                return result;
            }
        }

        /// <summary>Gets the selected resource types.</summary>
        public string[] SelectedResourceTypes
        {
            get
            {
                string[] result =
                    new string[_selectedTypes.Count];

                _selectedTypes.CopyTo(result);

                Array.Sort(
                    result,
                    StringComparer.OrdinalIgnoreCase);

                return result;
            }
        }

        /// <summary>Registers resource type.</summary>
        /// <param name="extension">The extension value.</param>
        /// <param name="resourceTypeID">The resource type id value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: resourceTypeID.</exception>
        public void RegisterResourceType(
            string extension,
            int resourceTypeID)
        {
            extension = NormaliseExtension(extension);

            if (resourceTypeID < 0 ||
                resourceTypeID > UInt16.MaxValue)
            {
                throw new ArgumentOutOfRangeException(
                    "resourceTypeID");
            }

            _resourceTypes[extension] = resourceTypeID;
        }

        /// <summary>Sets selected.</summary>
        /// <param name="extension">The extension value.</param>
        /// <param name="selected">The selected value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: extension.</exception>
        public void SetSelected(
            string extension,
            bool selected)
        {
            extension = NormaliseExtension(extension);

            if (!_resourceTypes.ContainsKey(extension))
            {
                throw new ArgumentException(
                    "Unsupported resource type: " + extension,
                    "extension");
            }

            if (selected)
            {
                _selectedTypes.Add(extension);
            }
            else
            {
                _selectedTypes.Remove(extension);
            }
        }

        /// <summary>Selects the current object.</summary>
        /// <param name="extension">The extension value.</param>
        public void Select(string extension)
        {
            SetSelected(extension, true);
        }

        /// <summary>Performs the deselect operation.</summary>
        /// <param name="extension">The extension value.</param>
        public void Deselect(string extension)
        {
            SetSelected(extension, false);
        }

        /// <summary>Evaluates the IsSelected predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="extension">The extension value.</param>
        /// <returns>The value of <c>_selectedTypes.Contains( NormaliseExtension(extension))</c>.</returns>
        public bool IsSelected(string extension)
        {
            return _selectedTypes.Contains(
                NormaliseExtension(extension));
        }

        /// <summary>Selects all.</summary>
        public void SelectAll()
        {
            foreach (string extension in _resourceTypes.Keys)
            {
                _selectedTypes.Add(extension);
            }
        }

        /// <summary>Clears the current object.</summary>
        public void Clear()
        {
            _selectedTypes.Clear();
        }

        /// <summary>Gets selected resource type i ds.</summary>
        /// <returns>The value of <c>result</c>.</returns>
        public int[] GetSelectedResourceTypeIDs()
        {
            HashSet<int> ids = new HashSet<int>();

            foreach (string extension in _selectedTypes)
            {
                ids.Add(_resourceTypes[extension]);
            }

            int[] result = new int[ids.Count];

            ids.CopyTo(result);
            Array.Sort(result);

            return result;
        }

        /// <summary>Performs the normalise extension operation.</summary>
        /// <param name="extension">The extension value.</param>
        /// <returns>The value of <c>extension</c>.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: A resource extension is required.; Invalid resource extension..</exception>
        private static string NormaliseExtension(string extension)
        {
            if (String.IsNullOrWhiteSpace(extension))
            {
                throw new ArgumentException(
                    "A resource extension is required.",
                    "extension");
            }

            extension = extension.Trim()
                .TrimStart('.')
                .ToLowerInvariant();

            if (extension.Length == 0)
            {
                throw new ArgumentException(
                    "Invalid resource extension.",
                    "extension");
            }

            return extension;
        }

        /// <summary>Gets default resource type id.</summary>
        /// <param name="extension">The extension value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: Unknown resource extension..</exception>
        private static int GetDefaultResourceTypeID(
            string extension)
        {
            switch (NormaliseExtension(extension))
            {
                case "ncs": return 2010;
                case "are": return 2012;
                case "ifo": return 2014;
                case "git": return 2023;
                case "utc": return 2027;
                case "utt": return 2032;
                case "uts": return 2035;
                case "ute": return 2040;
                case "utd": return 2042;
                case "utp": return 2044;
                case "utm": return 2051;
                case "utw": return 2058;
                case "pth": return 3003;

                default:
                    throw new ArgumentException(
                        "Unknown resource extension.",
                        "extension");
            }
        }
    }
}