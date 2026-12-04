// Odyssey SDK: clsResourceTypeRegistry.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Globalization;

namespace Odyssey.Classes.Global.Shared
{
    /// <summary>Provides resource type registry functionality in the Odyssey.Classes.Global.Shared namespace.</summary>
    public static class ResourceTypeRegistry
    {
        #region Fields

        /// <summary>Stores the resource types.</summary>
        private static readonly Dictionary<int, string>
            m_ResourceTypes =
                new Dictionary<int, string>();

        /// <summary>Stores the resource extensions.</summary>
        private static readonly Dictionary<string, int>
            m_ResourceExtensions =
                new Dictionary<string, int>(
                    StringComparer.OrdinalIgnoreCase);

        /// <summary>Stores the sync root.</summary>
        private static readonly object m_SyncRoot =
            new object();

        #endregion

        #region Static Constructor

        /// <summary>Initializes shared state for <c>ResourceTypeRegistry</c>.</summary>
        static ResourceTypeRegistry()
        {
            // Standard resource types.

            Register(0, "res");
            Register(1, "bmp");
            Register(2, "mve");
            Register(3, "tga");
            Register(4, "wav");
            Register(6, "plt");
            Register(7, "ini");
            Register(8, "bmu");
            Register(9, "mpg");
            Register(10, "txt");
            Register(11, "wma");
            Register(12, "wmv");
            Register(13, "xmv");

            // Aurora and Odyssey resource types.

            Register(2000, "plh");
            Register(2001, "tex");
            Register(2002, "mdl");
            Register(2003, "thg");
            Register(2005, "fnt");
            Register(2007, "lua");
            Register(2008, "slt");
            Register(2009, "nss");
            Register(2010, "ncs");
            Register(2011, "mod");
            Register(2012, "are");
            Register(2013, "set");
            Register(2014, "ifo");
            Register(2015, "bic");
            Register(2016, "wok");
            Register(2017, "2da");
            Register(2018, "tlk");

            Register(2022, "txi");
            Register(2023, "git");
            Register(2024, "bti");
            Register(2025, "uti");
            Register(2026, "btc");
            Register(2027, "utc");
            Register(2029, "dlg");
            Register(2030, "itp");
            Register(2031, "btt");
            Register(2032, "utt");
            Register(2033, "dds");
            Register(2034, "bts");
            Register(2035, "uts");
            Register(2036, "ltr");
            Register(2037, "gff");
            Register(2038, "fac");
            Register(2039, "bte");
            Register(2040, "ute");
            Register(2041, "btd");
            Register(2042, "utd");
            Register(2043, "btp");
            Register(2044, "utp");
            Register(2045, "dft");
            Register(2046, "gic");
            Register(2047, "gui");
            Register(2048, "css");
            Register(2049, "ccs");
            Register(2050, "btm");
            Register(2051, "utm");
            Register(2052, "dwk");
            Register(2053, "pwk");
            Register(2054, "btg");
            Register(2055, "utg");
            Register(2056, "jrl");
            Register(2057, "sav");
            Register(2058, "utw");
            Register(2059, "4pc");
            Register(2060, "ssf");
            Register(2061, "hak");
            Register(2062, "nwm");
            Register(2063, "bik");
            Register(2064, "ndb");
            Register(2065, "ptm");
            Register(2066, "ptt");

            // Odyssey-specific resource types.

            Register(3000, "lyt");
            Register(3001, "vis");
            Register(3002, "rim");
            Register(3003, "pth");
            Register(3004, "lip");
            Register(3005, "bwm");
            Register(3006, "txb");
            Register(3007, "tpc");
            Register(3008, "mdx");
            Register(3009, "rsv");
            Register(3010, "sig");
            Register(3011, "mab");
        }

        #endregion

        #region Registration

        /// <summary>Registers the current object.</summary>
        /// <param name="resourceType">The resource type value.</param>
        /// <param name="extension">The extension value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: resourceType.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: A resource extension must be specified..</exception>
        /// <exception cref="InvalidOperationException">An explicit check fails: The resource type is already registered.; The resource extension is already registered..</exception>
        public static void Register(
            int resourceType,
            string extension)
        {
            if (resourceType < 0 ||
                resourceType > ushort.MaxValue)
            {
                throw new ArgumentOutOfRangeException(
                    "resourceType");
            }

            extension = NormalizeExtension(extension);

            if (string.IsNullOrEmpty(extension))
            {
                throw new ArgumentException(
                    "A resource extension must be specified.",
                    "extension");
            }

            lock (m_SyncRoot)
            {
                string existingExtension;

                if (m_ResourceTypes.TryGetValue(
                    resourceType,
                    out existingExtension))
                {
                    if (string.Equals(
                        existingExtension,
                        extension,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        return;
                    }

                    throw new InvalidOperationException(
                        "The resource type is already registered.");
                }

                if (m_ResourceExtensions.ContainsKey(extension))
                {
                    throw new InvalidOperationException(
                        "The resource extension is already registered.");
                }

                m_ResourceTypes.Add(
                    resourceType,
                    extension);

                m_ResourceExtensions.Add(
                    extension,
                    resourceType);
            }
        }

        #endregion

        #region Resource Type Access

        /// <summary>Gets extension.</summary>
        /// <param name="resourceType">The resource type value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static string GetExtension(
            int resourceType)
        {
            string extension;

            lock (m_SyncRoot)
            {
                if (m_ResourceTypes.TryGetValue(
                    resourceType,
                    out extension))
                {
                    return extension;
                }
            }

            return "type" +
                resourceType.ToString(
                    CultureInfo.InvariantCulture);
        }

        /// <summary>Gets resource type.</summary>
        /// <param name="extension">The extension value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static int GetResourceType(
            string extension)
        {
            extension = NormalizeExtension(extension);

            int resourceType;

            lock (m_SyncRoot)
            {
                if (m_ResourceExtensions.TryGetValue(
                    extension,
                    out resourceType))
                {
                    return resourceType;
                }
            }

            return -1;
        }

        /// <summary>Attempts to get extension.</summary>
        /// <param name="resourceType">The resource type value.</param>
        /// <param name="extension">Receives extension when the operation returns; inspect the result before using this value.</param>
        /// <returns>The value of <c>m_ResourceTypes.TryGetValue( resourceType, out extension)</c>.</returns>
        public static bool TryGetExtension(
            int resourceType,
            out string extension)
        {
            lock (m_SyncRoot)
            {
                return m_ResourceTypes.TryGetValue(
                    resourceType,
                    out extension);
            }
        }

        /// <summary>Attempts to get resource type.</summary>
        /// <param name="extension">The extension value.</param>
        /// <param name="resourceType">Receives resource type when the operation returns; inspect the result before using this value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static bool TryGetResourceType(
            string extension,
            out int resourceType)
        {
            extension = NormalizeExtension(extension);

            lock (m_SyncRoot)
            {
                if (m_ResourceExtensions.TryGetValue(
                    extension,
                    out resourceType))
                {
                    return true;
                }
            }

            resourceType = -1;

            return false;
        }

        /// <summary>Evaluates the IsKnownResourceType predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="resourceType">The resource type value.</param>
        /// <returns>The value of <c>m_ResourceTypes.ContainsKey( resourceType)</c>.</returns>
        public static bool IsKnownResourceType(
            int resourceType)
        {
            lock (m_SyncRoot)
            {
                return m_ResourceTypes.ContainsKey(
                    resourceType);
            }
        }

        /// <summary>Evaluates the IsKnownExtension predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="extension">The extension value.</param>
        /// <returns>The value of <c>GetResourceType(extension) &gt;= 0</c>.</returns>
        public static bool IsKnownExtension(
            string extension)
        {
            return GetResourceType(extension) >= 0;
        }

        /// <summary>Gets registered resource types.</summary>
        /// <returns>The resulting <c>Dictionary&lt;int, string&gt;</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static Dictionary<int, string>
            GetRegisteredResourceTypes()
        {
            lock (m_SyncRoot)
            {
                return new Dictionary<int, string>(
                    m_ResourceTypes);
            }
        }

        /// <summary>Gets the count.</summary>
        public static int Count
        {
            get
            {
                lock (m_SyncRoot)
                {
                    return m_ResourceTypes.Count;
                }
            }
        }

        #endregion

        #region Extension Management

        /// <summary>Normalizes extension.</summary>
        /// <param name="extension">The extension value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static string NormalizeExtension(
            string extension)
        {
            if (string.IsNullOrWhiteSpace(extension))
            {
                return string.Empty;
            }

            return extension
                .Trim()
                .TrimStart('.')
                .ToLowerInvariant();
        }

        #endregion
    }
}
