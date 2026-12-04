// Odyssey SDK: MapModuleMetadata.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace Odyssey.Classes.Systems.MetaDataSystem
{
    /// <summary>
    /// Provides descriptive area and room metadata for
    /// Knights of the Old Republic and its sequel.
    ///
    /// Metadata is intended for resource browsing and
    /// does not constitute a runtime module resolver.
    /// </summary>
    public static class MapModuleMetadata
    {
        #region Constants

        /// <summary>Stores the kotor.</summary>
        public const int Kotor = 0;
        /// <summary>Stores the kotor2.</summary>
        public const int Kotor2 = 1;

        /// <summary>Stores the unknown location.</summary>
        public const string UnknownLocation =
            "Unidentified levels";

        /// <summary>Stores the unknown area.</summary>
        public const string UnknownArea =
            "Unknown area";

        #endregion

        #region Regular Expressions

        /// <summary>Stores the k1 area pattern.</summary>
        private static readonly Regex K1AreaPattern =
            new Regex(
                @"^(m[0-9]{2}[a-z]{2})_",
                RegexOptions.IgnoreCase |
                RegexOptions.CultureInvariant);

        /// <summary>Stores the k2 area pattern.</summary>
        private static readonly Regex K2AreaPattern =
            new Regex(
                @"^([0-9]{3}[a-z]{3})(?:[a-z0-9_]|$)",
                RegexOptions.IgnoreCase |
                RegexOptions.CultureInvariant);

        #endregion

        #region KOTOR Area Metadata

        // Research references and confidence information
        // are recorded in the original README.md.
        //
        // M21AA's location remains unestablished.
        // M44AD shares rooms with stunt_unktemp.

        /// <summary>Stores the k1 areas.</summary>
        private static readonly Dictionary<string, string> K1Areas =
            new Dictionary<string, string>(
                StringComparer.OrdinalIgnoreCase)
        {
            { "m19aa", "Tatooine - Temple (cut)" },
            { "m21aa", "Unknown location - Czerka Office (reported cut area)" },
            { "m25ab", "Kashyyyk - Lower Shadowlands B (cut)" },
            { "m31aa", "Sleheyron - Arena A (cut)" },
            { "m31ab", "Sleheyron - Arena B (cut)" },
            { "m31ad", "Sleheyron - Arena D (cut)" },
            { "m44ad", "Unknown World - Temple Summit (revelation / ending scenes)" },

            { "m01aa", "Endar Spire - Command Module" },
            { "m01ab", "Endar Spire - Starboard Section" },

            { "m02aa", "Taris - South Apartments" },
            { "m02ab", "Taris - Upper City North" },
            { "m02ac", "Taris - Upper City South" },
            { "m02ad", "Taris - North Apartments" },
            { "m02ae", "Taris - Upper City Cantina" },
            { "m02af", "Taris - Hideout" },

            { "m03aa", "Taris - Lower City" },
            { "m03ab", "Taris - Lower City Apartments" },
            { "m03ad", "Taris - Lower City Apartments" },
            { "m03ae", "Taris - Javyar's Cantina" },
            { "m03af", "Taris - Swoop Platform" },
            { "m03mg", "Taris - Swoop Track" },

            { "m04aa", "Taris - Undercity" },
            { "m05aa", "Taris - Lower Sewers" },
            { "m05ab", "Taris - Upper Sewers" },

            { "m08aa", "Taris - Davik's Estate" },
            { "m09aa", "Taris - Sith Base" },
            { "m09ab", "Taris - Sith Base" },

            { "m10aa", "Taris - Black Vulkar Base" },
            { "m10ab", "Taris - Black Vulkar Base" },
            { "m10ac", "Taris - Black Vulkar Base" },

            { "m11aa", "Taris - Hidden Bek Base" },
            { "m11ab", "Taris - Hidden Bek Base" },

            { "m12aa", "Ebon Hawk" },
            { "m12ab", "Ebon Hawk - Turret" },

            { "m13aa", "Dantooine - Jedi Enclave" },
            { "m14aa", "Dantooine - Courtyard" },
            { "m14ab", "Dantooine - Matale Grounds" },
            { "m14ac", "Dantooine - Grove" },
            { "m14ad", "Dantooine - Sandral Grounds" },
            { "m14ae", "Dantooine - Crystal Cave" },

            { "m15aa", "Dantooine - Ruins" },
            { "m16aa", "Dantooine - Sandral Estate" },

            { "m17aa", "Tatooine - Anchorhead" },
            { "m17ab", "Tatooine - Docking Bay" },
            { "m17ac", "Tatooine - Droid Shop" },
            { "m17ad", "Tatooine - Hunting Lodge" },
            { "m17ae", "Tatooine - Czerka Office / Tatooine - Swoop Registration" },
            { "m17af", "Tatooine - Cantina" },
            { "m17mg", "Tatooine - Swoop Track" },

            { "m18aa", "Tatooine - Dune Sea" },
            { "m18ab", "Tatooine - Sand People Territory" },
            { "m18ac", "Tatooine - Eastern Dune Sea" },

            { "m20aa", "Tatooine - Sand People Enclave" },

            { "m22aa", "Kashyyyk - Czerka Landing Port" },
            { "m22ab", "Kashyyyk - The Great Walkway" },

            { "m23aa", "Kashyyyk - Village of Rwookrrorro" },
            { "m23ab", "Kashyyyk - Woorwill's Home" },
            { "m23ac", "Kashyyyk - Worrroznor's Home" },
            { "m23ad", "Kashyyyk - Hall of the Chieftain" },

            { "m24aa", "Kashyyyk - Upper Shadowlands" },
            { "m25aa", "Kashyyyk - Lower Shadowlands" },

            { "m26aa", "Manaan - Ahto West" },
            { "m26ab", "Manaan - Ahto East" },
            { "m26ac", "Manaan - West Central" },
            { "m26ad", "Manaan - Docking Bay" },
            { "m26ae", "Manaan - East Central" },
            { "m26mg", "Manaan - Swoop Track" },

            { "m27aa", "Manaan - Sith Base" },
            { "m28aa", "Manaan - Hrakert Station" },
            { "m28ab", "Manaan - Sea Floor" },
            { "m28ac", "Manaan - Kolto Control" },
            { "m28ad", "Manaan - Hrakert Rift" },

            { "m33aa", "Korriban - Dreshdae" },
            { "m33ab", "Korriban - Sith Academy Entrance" },
            { "m34aa", "Korriban - Shyrack Caves" },
            { "m35aa", "Korriban - Sith Academy" },
            { "m36aa", "Korriban - Valley of Dark Lords" },
            { "m37aa", "Korriban - Tomb of Ajunta Pall" },
            { "m38aa", "Korriban - Tomb of Tulak Hord" },
            { "m38ab", "Korriban - Tomb of Marka Ragnos" },
            { "m39aa", "Korriban - Tomb of Naga Sadow" },

            { "m40aa", "Leviathan - Prison Block" },
            { "m40ab", "Leviathan - Command Deck" },
            { "m40ac", "Leviathan - Hangar" },
            { "m40ad", "Leviathan - Bridge" },

            { "m41aa", "Unknown World - Central Beach" },
            { "m41ab", "Unknown World - South Beach" },
            { "m41ac", "Unknown World - North Beach" },
            { "m41ad", "Unknown World - Temple Exterior" },

            { "m42aa", "Unknown World - Elder Settlement" },
            { "m43aa", "Unknown World - Rakatan Settlement" },

            { "m44aa", "Unknown World - Temple Main Floor" },
            { "m44ab", "Unknown World - Temple Catacombs" },
            { "m44ac", "Unknown World - Temple Summit" },

            { "m45aa", "Star Forge - Deck 1" },
            { "m45ab", "Star Forge - Deck 2" },
            { "m45ac", "Star Forge - Command Center" },
            { "m45ad", "Star Forge - Viewing Platform" },

            { "m46aa", "Prison" },
            { "m50aa", "Yavin Station" },

            { "stunt_ebocom", "M12aa" },
            { "stunt_levbridge", "m40ad" }
        };

        #endregion

        #region KOTOR Room Metadata

        /// <summary>Stores the k1 rooms.</summary>
        private static readonly Dictionary<string, string> K1Rooms =
            new Dictionary<string, string>(
                StringComparer.OrdinalIgnoreCase)
        {
            { "m12aa_01c", "Ebon Hawk / M12aa" },
            { "m12aa_01d", "Ebon Hawk / M12aa" },
            { "m12aa_01f", "Ebon Hawk / M12aa" },
            { "m12aa_01h", "Ebon Hawk / M12aa" },
            { "m12aa_01m", "Ebon Hawk / M12aa" },
            { "m12aa_01n", "Ebon Hawk / M12aa" },
            { "m12aa_01o", "Ebon Hawk / M12aa" },

            { "m40ad_08d", "Leviathan - Bridge / m40ad" },
            { "m40ad_25a", "Leviathan - Bridge / m40ad" }
        };

        #endregion

        #region KOTOR II Area Metadata

        // DRO names describe restoration-project usage.
        // They are not verified original-release area names.

        /// <summary>Stores the k2 areas.</summary>
        private static readonly Dictionary<string, string> K2Areas =
            new Dictionary<string, string>(
                StringComparer.OrdinalIgnoreCase)
        {
            { "298tel", "Telos - Military Base Sub-Level (HK Factory)" },
            { "299tel", "Telos - HK Manufacturing Plant" },
            { "352nar", "Nar Shaddaa - Goto's Yacht (cutscene)" },

            { "801dro", "M4-78 - Landing Pad (restored name)" },
            { "802dro", "M4-78 - Central Zone (restored name)" },
            { "803dro", "M4-78 - Environmental Zone (restored name)" },
            { "804dro", "M4-78 - Industrial Zone (restored name)" },
            { "805dro", "M4-78 - Archon Chamber (restored name)" },
            { "806dro", "M4-78 - Archon I Chamber (restored name)" },
            { "807dro", "M4-78 - Archon II Chamber (restored name)" },

            { "001ebo", "Ebon Hawk - Interior" },
            { "002ebo", "Ebon Hawk - Exterior Hull" },
            { "003ebo", "Ebon Hawk - Interior" },

            { "101per", "Peragus - Administration Level" },
            { "102per", "Peragus - Mining Tunnels" },
            { "103per", "Peragus - Fuel Depot" },
            { "104per", "Peragus - Asteroid Exterior" },
            { "105per", "Peragus - Dormitories" },
            { "106per", "Peragus - Hangar Bay" },
            { "107per", "Peragus - Hangar Bay Turret" },

            { "151har", "Harbinger - Command Deck" },
            { "152har", "Harbinger - Crew Quarters" },
            { "153har", "Harbinger - Engine Deck" },

            { "201tel", "Citadel Station - Dock Module" },
            { "202tel", "Citadel Station - Entertainment" },
            { "203tel", "Citadel Station - Residential 082 East" },
            { "204tel", "Citadel Station - Residential 082 West" },
            { "207tel", "Citadel Station - Cantina" },
            { "208tel", "Citadel Station - Bumani Exchange Corp." },
            { "209tel", "Czerka Offices" },
            { "211tel", "Citadel Station - Swoop Race Track" },
            { "220tel", "Citadel Station - Suburban" },
            { "221tel", "Citadel Station - Suburban" },
            { "222tel", "Citadel Station - Entertainment Module 081" },

            { "231tel", "Telos - Restoration Zone" },
            { "232tel", "Telos - Underground Base" },
            { "233tel", "Telos - Czerka Site" },
            { "261tel", "Telos - Polar Plateau" },
            { "262tel", "Telos - Secret Academy" },

            { "301nar", "Nar Shaddaa - Refugee Landing Pad" },
            { "302nar", "Nar Shaddaa - Refugee Quad" },
            { "303nar", "Nar Shaddaa - Docks" },
            { "304nar", "Nar Shaddaa - Jekk'Jekk Tarr" },
            { "305nar", "Nar Shaddaa - Jekk'Jekk Tarr Tunnels" },
            { "306nar", "Nar Shaddaa - Entertainment Promenade" },

            { "351nar", "Nar Shaddaa - Goto's Yacht" },
            { "371nar", "Nar Shaddaa Swoop Track" },

            { "400dxn", "Mandalorian Cache" },
            { "401dxn", "Dxun - Jungle Landing" },
            { "402dxn", "Dxun - Jungle" },
            { "403dxn", "Dxun - Mandalorian Ruins" },
            { "410dxn", "Dxun - Jungle Tomb" },
            { "411dxn", "Dxun - Sith Tomb" },
            { "421dxn", "Dxun - Blockade Turret" },

            { "501ond", "Onderon - Iziz Spaceport" },
            { "502ond", "Onderon - Merchant Quarter" },
            { "503ond", "Onderon - Iziz Cantina" },
            { "504ond", "Onderon - Sky Ramp" },
            { "505ond", "Onderon Turret" },
            { "506ond", "Onderon - Royal Palace" },
            { "510ond", "Onderon Swoop Race Track" },
            { "511ond", "Merchant Quarter" },
            { "512ond", "Iziz - Western Square" },

            { "601dan", "Dantooine - Khoonda Plains" },
            { "602dan", "Dantooine - Khoonda" },
            { "604dan", "Dantooine - Crystal Cave" },
            { "605dan", "Dantooine - Enclave Courtyard" },
            { "610dan", "Dantooine - Enclave Sublevel" },
            { "650dan", "Dantooine - Rebuilt Jedi Enclave" },

            { "701kor", "Korriban - Valley of Dark Lords" },
            { "702kor", "Korriban - Sith Academy" },
            { "710kor", "Korriban - Shyrack Cave" },
            { "711kor", "Korriban - Secret Tomb" },

            { "851nih", "Ravager - Command Deck" },
            { "852nih", "Ravager - Bridge" },
            { "853nih", "853NIH" },

            { "901mal", "Malachor V - Surface" },
            { "902mal", "Malachor V - Depths" },
            { "903mal", "Malachor V - Trayus Academy" },
            { "904mal", "Malachor V - Trayus Core" },
            { "905mal", "Malachor V - Trayus Crescent" },
            { "906mal", "Malachor V - Trayus Proving Grounds" },

            { "950cor", "Ebon Hawk - Interior" }
        };

        #endregion

        #region KOTOR II Room Metadata

        /// <summary>Stores the k2 rooms.</summary>
        private static readonly Dictionary<string, string> K2Rooms =
            new Dictionary<string, string>(
                StringComparer.OrdinalIgnoreCase);

        #endregion

        #region Game Validation

        /// <summary>Evaluates the IsValidGameIndex predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="gameIndex">The SDK game index: 0 for KotOR, 1 for KotOR II.</param>
        /// <returns>The value of <c>gameIndex == Kotor || gameIndex == Kotor2</c>.</returns>
        public static bool IsValidGameIndex(int gameIndex)
        {
            return gameIndex == Kotor ||
                   gameIndex == Kotor2;
        }

        /// <summary>Validates game index.</summary>
        /// <param name="gameIndex">The SDK game index: 0 for KotOR, 1 for KotOR II.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: gameIndex.</exception>
        private static void ValidateGameIndex(int gameIndex)
        {
            if (!IsValidGameIndex(gameIndex))
            {
                throw new ArgumentOutOfRangeException(
                    "gameIndex",
                    "The game index must be 0 or 1.");
            }
        }

        #endregion

        #region Resource Name Normalisation

        /// <summary>Normalizes resource name.</summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static string NormalizeResourceName(string resRef)
        {
            if (string.IsNullOrWhiteSpace(resRef))
            {
                return string.Empty;
            }

            string name = resRef.Trim();

            if (name.EndsWith(
                ".mdl",
                StringComparison.OrdinalIgnoreCase))
            {
                name = name.Substring(0, name.Length - 4);
            }

            return name;
        }

        #endregion

        #region Internal Register Access

        /// <summary>Gets areas.</summary>
        /// <param name="gameIndex">The SDK game index: 0 for KotOR, 1 for KotOR II.</param>
        /// <returns>The value of <c>gameIndex == Kotor ? K1Areas : K2Areas</c>.</returns>
        private static Dictionary<string, string> GetAreas(
            int gameIndex)
        {
            return gameIndex == Kotor ? K1Areas : K2Areas;
        }

        /// <summary>Gets rooms.</summary>
        /// <param name="gameIndex">The SDK game index: 0 for KotOR, 1 for KotOR II.</param>
        /// <returns>The value of <c>gameIndex == Kotor ? K1Rooms : K2Rooms</c>.</returns>
        private static Dictionary<string, string> GetRooms(
            int gameIndex)
        {
            return gameIndex == Kotor ? K1Rooms : K2Rooms;
        }

        /// <summary>Gets area pattern.</summary>
        /// <param name="gameIndex">The SDK game index: 0 for KotOR, 1 for KotOR II.</param>
        /// <returns>The value of <c>gameIndex == Kotor ? K1AreaPattern : K2AreaPattern</c>.</returns>
        private static Regex GetAreaPattern(int gameIndex)
        {
            return gameIndex == Kotor
                ? K1AreaPattern
                : K2AreaPattern;
        }

        #endregion

        #region Area Identification

        /// <summary>
        /// Retrieves the canonical area-family identifier
        /// from an area or model resource name.
        /// </summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="gameIndex">The SDK game index: 0 for KotOR, 1 for KotOR II.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static string GetAreaIdentifier(
            string resRef,
            int gameIndex)
        {
            if (!IsValidGameIndex(gameIndex))
            {
                return string.Empty;
            }

            string name = NormalizeResourceName(resRef);

            if (name.Length == 0)
            {
                return string.Empty;
            }

            if (GetAreas(gameIndex).ContainsKey(name))
            {
                return name.ToLowerInvariant();
            }

            Match match = GetAreaPattern(gameIndex).Match(name);

            if (!match.Success)
            {
                return string.Empty;
            }

            return match.Groups[1].Value.ToLowerInvariant();
        }

        /// <summary>
        /// Retrieves the registered title of an exact area.
        /// </summary>
        /// <param name="areaIdentifier">The area identifier value.</param>
        /// <param name="gameIndex">The SDK game index: 0 for KotOR, 1 for KotOR II.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static string GetAreaName(
            string areaIdentifier,
            int gameIndex)
        {
            if (!IsValidGameIndex(gameIndex))
            {
                return string.Empty;
            }

            string name = NormalizeResourceName(areaIdentifier);
            string result;

            if (GetAreas(gameIndex).TryGetValue(name, out result))
            {
                return result;
            }

            return string.Empty;
        }

        /// <summary>Evaluates the ContainsArea predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="areaIdentifier">The area identifier value.</param>
        /// <param name="gameIndex">The SDK game index: 0 for KotOR, 1 for KotOR II.</param>
        /// <returns>The value of <c>GetAreaName( areaIdentifier, gameIndex).Length &gt; 0</c>.</returns>
        public static bool ContainsArea(
            string areaIdentifier,
            int gameIndex)
        {
            return GetAreaName(
                areaIdentifier,
                gameIndex).Length > 0;
        }

        #endregion

        #region Module Identification

        /// <summary>
        /// Retrieves the descriptive module name associated
        /// with an area or model resource.
        ///
        /// Exact room overrides take precedence over
        /// area-family metadata.
        /// </summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="gameIndex">The SDK game index: 0 for KotOR, 1 for KotOR II.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static string GetModuleName(
            string resRef,
            int gameIndex)
        {
            if (!IsValidGameIndex(gameIndex))
            {
                return string.Empty;
            }

            string name = NormalizeResourceName(resRef);

            if (name.Length == 0)
            {
                return string.Empty;
            }

            string result;

            if (GetRooms(gameIndex).TryGetValue(
                name,
                out result))
            {
                return result;
            }

            string areaIdentifier =
                GetAreaIdentifier(name, gameIndex);

            if (areaIdentifier.Length == 0)
            {
                return string.Empty;
            }

            return GetAreaName(
                areaIdentifier,
                gameIndex);
        }

        /// <summary>Attempts to get module name.</summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="gameIndex">The SDK game index: 0 for KotOR, 1 for KotOR II.</param>
        /// <param name="moduleName">Receives module name when the operation returns; inspect the result before using this value.</param>
        /// <returns>The value of <c>moduleName.Length &gt; 0</c>.</returns>
        public static bool TryGetModuleName(
            string resRef,
            int gameIndex,
            out string moduleName)
        {
            moduleName = GetModuleName(
                resRef,
                gameIndex);

            return moduleName.Length > 0;
        }

        #endregion

        #region Location and Level Identification

        /// <summary>
        /// Separates an area title into its location
        /// and descriptive level name.
        ///
        /// Grouping uses the canonical area family,
        /// rather than individual room aliases.
        /// </summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="gameIndex">The SDK game index: 0 for KotOR, 1 for KotOR II.</param>
        /// <param name="location">Receives location when the operation returns; inspect the result before using this value.</param>
        /// <param name="level">Receives level when the operation returns; inspect the result before using this value.</param>
        public static void GetLevel(
            string resRef,
            int gameIndex,
            out string location,
            out string level)
        {
            location = UnknownLocation;
            level = UnknownArea;

            if (!IsValidGameIndex(gameIndex))
            {
                return;
            }

            string areaIdentifier =
                GetAreaIdentifier(resRef, gameIndex);

            if (areaIdentifier.Length == 0)
            {
                return;
            }

            level = areaIdentifier;

            string title = GetAreaName(
                areaIdentifier,
                gameIndex);

            if (title.Length == 0)
            {
                return;
            }

            int separator = title.IndexOf(
                " - ",
                StringComparison.Ordinal);

            if (separator < 0)
            {
                location = title;
                level = string.Empty;

                return;
            }

            location = title.Substring(0, separator);

            level = title.Substring(separator + 3);

            level = level.Replace(
                " / " + location + " - ",
                " / ");
        }

        /// <summary>Gets location name.</summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="gameIndex">The SDK game index: 0 for KotOR, 1 for KotOR II.</param>
        /// <returns>The value of <c>location</c>.</returns>
        public static string GetLocationName(
            string resRef,
            int gameIndex)
        {
            string location;
            string level;

            GetLevel(
                resRef,
                gameIndex,
                out location,
                out level);

            return location;
        }

        /// <summary>Gets level name.</summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="gameIndex">The SDK game index: 0 for KotOR, 1 for KotOR II.</param>
        /// <returns>The value of <c>level</c>.</returns>
        public static string GetLevelName(
            string resRef,
            int gameIndex)
        {
            string location;
            string level;

            GetLevel(
                resRef,
                gameIndex,
                out location,
                out level);

            return level;
        }

        #endregion

        #region Register Information

        /// <summary>
        /// Returns an independent copy of the area register.
        /// </summary>
        /// <param name="gameIndex">The SDK game index: 0 for KotOR, 1 for KotOR II.</param>
        /// <returns>The resulting <c>Dictionary&lt;string, string&gt;</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static Dictionary<string, string> GetRegisteredAreas(
            int gameIndex)
        {
            ValidateGameIndex(gameIndex);

            return new Dictionary<string, string>(
                GetAreas(gameIndex),
                StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Returns an independent copy of the room register.
        /// </summary>
        /// <param name="gameIndex">The SDK game index: 0 for KotOR, 1 for KotOR II.</param>
        /// <returns>The resulting <c>Dictionary&lt;string, string&gt;</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static Dictionary<string, string> GetRegisteredRooms(
            int gameIndex)
        {
            ValidateGameIndex(gameIndex);

            return new Dictionary<string, string>(
                GetRooms(gameIndex),
                StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>Gets area count.</summary>
        /// <param name="gameIndex">The SDK game index: 0 for KotOR, 1 for KotOR II.</param>
        /// <returns>The value of <c>GetAreas(gameIndex).Count</c>.</returns>
        public static int GetAreaCount(int gameIndex)
        {
            ValidateGameIndex(gameIndex);

            return GetAreas(gameIndex).Count;
        }

        /// <summary>Gets room count.</summary>
        /// <param name="gameIndex">The SDK game index: 0 for KotOR, 1 for KotOR II.</param>
        /// <returns>The value of <c>GetRooms(gameIndex).Count</c>.</returns>
        public static int GetRoomCount(int gameIndex)
        {
            ValidateGameIndex(gameIndex);

            return GetRooms(gameIndex).Count;
        }

        #endregion
    }
}