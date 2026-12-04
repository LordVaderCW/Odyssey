// Odyssey SDK: clsResourceTypeRegistry.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Collections.Generic;
using System.Globalization;

namespace Odyssey.Classes.Systems.Resources
{
    /// <summary>Provides resource type registry functionality in the Odyssey.Classes.Systems.Resources namespace.</summary>
    public static class clsResourceTypeRegistry
    {
        #region Resource Type Definitions

        /// <summary>Stores the types.</summary>
        private static readonly Dictionary<int, string> Types =
            new Dictionary<int, string>
        {
            { 0, "res" },
            { 1, "bmp" },
            { 2, "mve" },
            { 3, "tga" },
            { 4, "wav" },
            { 6, "plt" },
            { 7, "ini" },
            { 8, "mp3" },
            { 9, "mpg" },
            { 10, "txt" },
            { 11, "wma" },
            { 12, "wmv" },
            { 13, "xmv" },

            { 2000, "plh" },
            { 2001, "tex" },
            { 2002, "mdl" },
            { 2003, "thg" },
            { 2005, "fnt" },
            { 2007, "lua" },
            { 2008, "slt" },
            { 2009, "nss" },
            { 2010, "ncs" },
            { 2011, "mod" },
            { 2012, "are" },
            { 2013, "set" },
            { 2014, "ifo" },
            { 2015, "bic" },
            { 2016, "wok" },
            { 2017, "2da" },
            { 2018, "tlk" },
            { 2022, "txi" },
            { 2023, "git" },
            { 2024, "bti" },
            { 2025, "uti" },
            { 2026, "btc" },
            { 2027, "utc" },
            { 2029, "dlg" },
            { 2030, "itp" },
            { 2031, "btt" },
            { 2032, "utt" },
            { 2033, "dds" },
            { 2034, "bts" },
            { 2035, "uts" },
            { 2036, "ltr" },
            { 2037, "gff" },
            { 2038, "fac" },
            { 2039, "bts" },
            { 2040, "ute" },
            { 2041, "btd" },
            { 2042, "utd" },
            { 2043, "btp" },
            { 2044, "utp" },
            { 2045, "dft" },
            { 2046, "gic" },
            { 2047, "gui" },
            { 2048, "css" },
            { 2049, "ccs" },
            { 2050, "btm" },
            { 2051, "utm" },
            { 2052, "dwk" },
            { 2053, "pwk" },
            { 2054, "btg" },
            { 2055, "utg" },
            { 2056, "jrl" },
            { 2057, "sav" },
            { 2058, "utw" },
            { 2059, "4pc" },
            { 2060, "ssf" },
            { 2061, "hak" },
            { 2062, "nwm" },
            { 2063, "bik" },
            { 2064, "ndb" },
            { 2065, "ptm" },
            { 2066, "ptt" },

            { 3000, "lyt" },
            { 3001, "vis" },
            { 3002, "rim" },
            { 3003, "pth" },
            { 3004, "lip" },
            { 3005, "bwm" },
            { 3006, "txb" },
            { 3007, "tpc" },
            { 3008, "mdx" },
            { 3009, "rsv" },
            { 3010, "sig" },
            { 3011, "xbx" },

            { 9997, "erf" },
            { 9998, "bif" },
            { 9999, "key" }
        };

        #endregion

        #region Resource Type Descriptions

        /// <summary>Stores the descriptions.</summary>
        private static readonly Dictionary<int, string> Descriptions =
            new Dictionary<int, string>
        {
            { 3, "TGA Images" },
            { 4, "WAV Files" },
            { 2002, "Aurora Model" },
            { 2009, "Script, Source" },
            { 2010, "Script, Compiled" },
            { 2011, "Module" },
            { 2012, "Static Area Info" },
            { 2014, "Module Info File" },
            { 2016, "Walkmesh" },
            { 2017, "2D Array" },
            { 2022, "Extra Texture info" },
            { 2023, "Dynamic Area Info" },
            { 2025, "Blueprint, Item" },
            { 2027, "Blueprint, Character" },
            { 2029, "Dialog" },
            { 2030, "Blueprint Palette File" },
            { 2032, "Blueprint, Triggers" },
            { 2035, "Blueprint, Sound" },
            { 2036, "Letter-combo Probability File" },
            { 2038, "Faction File" },
            { 2040, "Blueprint, Encounter" },
            { 2042, "Blueprint, Doors" },
            { 2044, "Blueprint, Placeables" },
            { 2047, "GUI Elements" },
            { 2051, "Blueprint, Merchant" },
            { 2052, "Door Walkmesh" },
            { 2053, "Placeable Object Walkmesh" },
            { 2055, "Blueprint, " },
            { 2056, "Journal File" },
            { 2058, "Blueprint, Waypoint" },
            { 2060, "Sound Sets" },
            { 3000, "Layouts" },
            { 3003, "Paths" },
            { 3007, "PC Textures" },
            { 3008, "Aurora Model Extension" }
        };

        #endregion

        #region Resource Identification

        /// <summary>Gets id for rsrc type.</summary>
        /// <param name="type">The type value.</param>
        /// <returns>The resulting <c>short</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static short GetIDForRsrcType(string type)
        {
            if (String.IsNullOrWhiteSpace(type))
            {
                return -1;
            }

            type = type.Trim().TrimStart('.');

            if (String.Equals(
                type,
                "bts",
                StringComparison.OrdinalIgnoreCase))
            {
                return 2034;
            }

            foreach (KeyValuePair<int, string> entry in Types)
            {
                if (String.Equals(
                    entry.Value,
                    type,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return (short)entry.Key;
                }
            }

            return -1;
        }

        /// <summary>Gets rsrc type for id.</summary>
        /// <param name="id">The id value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static string GetRsrcTypeForID(int id)
        {
            string value;

            if (Types.TryGetValue(id, out value))
            {
                return value;
            }

            return "Unk (" +
                id.ToString(CultureInfo.InvariantCulture) +
                ")";
        }

        /// <summary>Gets description.</summary>
        /// <param name="id">The id value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static string GetDescription(int id)
        {
            string value;

            if (Descriptions.TryGetValue(id, out value))
            {
                return value;
            }

            return GetRsrcTypeForID(id);
        }

        /// <summary>Gets types.</summary>
        /// <returns>The resulting <c>IDictionary&lt;int, string&gt;</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static IDictionary<int, string> GetTypes()
        {
            return new Dictionary<int, string>(Types);
        }

        #endregion
    }
}