// Odyssey SDK: clsMapInfoCreator.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Retained KotOR Tool map assembly/calibration credits: Fred Tetra, T7Nowhere,
// and Gsccc. The Odyssey notice covers Odyssey contributions, not their map data.
// See THIRD-PARTY-NOTICES.md and Documentation/guides/legacy-attribution.md.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.IO;
using System.Collections.Generic;
using System.Text;

namespace Odyssey.Classes.Systems.MapSystem
{
    /// <summary>
    /// Creates the default Odyssey module map database.
    ///
    /// Original map calibration and assembly credits
    /// are retained from the supplied KOTOR Tool source.
    /// </summary>
    public class clsMapInfoCreator
    {
        #region Constants

        /// <summary>Stores the default map info filename.</summary>
        public const string DefaultMapInfoFilename =
            "MapInfo.xml";

        /// <summary>Stores the default map table filename.</summary>
        public const string DefaultMapTableFilename =
            "maptable.txt";

        /// <summary>Stores the default version.</summary>
        public const string DefaultVersion = "2005";

        #endregion

        #region Fields

        /// <summary>Stores the mi.</summary>
        private MapInfo mi;

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>clsMapInfoCreator</c>.</summary>
        public clsMapInfoCreator()
        {
            this.mi = new MapInfo();
        }

        #endregion

        #region Properties

        /// <summary>Gets the map information.</summary>
        public MapInfo MapInformation
        {
            get
            {
                return this.mi;
            }
        }

        /// <summary>Gets the map count.</summary>
        public int MapCount
        {
            get
            {
                return this.mi.Count;
            }
        }

        #endregion

        #region Default Database Creation

        /// <summary>Creates default map info.</summary>
        /// <returns>The value of <c>this.mi</c>.</returns>
        public MapInfo CreateDefaultMapInfo()
        {
            this.mi = new MapInfo();

            this.mi.Version = DefaultVersion;

            this.CreateKotorMaps();
            this.CreateKotor2Maps();

            return this.mi;
        }

        #endregion

        #region Knights of the Old Republic Maps

        /// <summary>Creates kotor maps.</summary>
        private void CreateKotorMaps()
        {
            AddMap(
                "m02aa",
                "Taris - South Apartments",
                "Fred Tetra",
                "Fred Tetra",
                true, 26.93M, 26.58M, 1775, 1857,
                true, 12.47M, 12.54M, 813, 799);

            AddMap(
                "m02ac",
                "Taris - Upper City South",
                "Fred Tetra",
                "Fred Tetra",
                true, 26.82M, 26.82M, 1385, 355,
                true, 13.43M, 13.43M, 695, 179);

            AddMap(
                "m08aa",
                "Taris - Davik's Estate",
                "Fred Tetra",
                "Fred Tetra",
                true, 23.5M, 23.5M, 164, 196,
                true, 0M, 0M, 0, 0);

            AddMap(
                "m10aa",
                "Taris - Black Vulkar Base 1",
                "Fred Tetra",
                "Fred Tetra",
                true, 34.78M, 34.78M, 3268, 1473,
                true, 17.39M, 17.39M, 1634, 737);

            AddMap(
                "m10ab",
                "Taris - Black Vulkar Base 2",
                "Fred Tetra",
                "Fred Tetra",
                true, 43.88M, 44M, 1451, 2644,
                true, 21.94M, 21.94M, 719, 1320);

            AddMap(
                "m10ac",
                "Taris - Black Vulkar Base 3",
                "Fred Tetra",
                "Fred Tetra",
                true, 38.4M, 38.4M, 1188, 1145,
                true, 19.2M, 19.2M, 590, 570);

            AddMap(
                "m11aa",
                "Taris - Hidden Bek Base 1",
                "Fred Tetra",
                "Fred Tetra",
                false, 0M, 0M, 0, 0,
                true, 20.1M, 20.1M, 432, 262);

            AddMap(
                "m16aa",
                "Dantooine - Sandral Estate",
                "Fred Tetra",
                "Fred Tetra",
                false, 0M, 0M, 0, 0,
                true, 31.91M, 31.91M, 446, 813);

            AddMap(
                "m42aa",
                "Unknown World - Elder Settlement",
                "Fred Tetra",
                "Fred Tetra",
                false, 0M, 0M, 0, 0,
                true, 11.66M, 11.66M, 93, 170);

            AddMap(
                "m43aa",
                "Unknown World - Rakatan Settlement",
                "Fred Tetra",
                "Fred Tetra",
                true, 20.06M, 20.5M, 50, 311,
                true, 10.02M, 10.02M, 9, 114);
        }

        #endregion

        #region Knights of the Old Republic II Maps

        /// <summary>Creates kotor2 maps.</summary>
        private void CreateKotor2Maps()
        {
            AddMap(
                "151har",
                "Harbinger - Command Deck",
                "Fred Tetra",
                "Fred Tetra",
                true, 32.62M, 32.62M, -135, 1139,
                false, 16.08M, 16.08M, -942, -838);

            AddMap(
                "201tel",
                "Telos - Citadel Station Docking Module",
                "T7Nowhere",
                "Fred Tetra",
                true, 32.16M, 32.16M, -1884, -1683,
                true, 16.08M, 16.08M, -942, -838);

            AddMap(
                "203tel",
                "Telos - Citadel Station Residential 082 East",
                "T7Nowhere",
                "Fred Tetra",
                true, 27.98M, 28.09M, -1393, -1505,
                true, 14M, 14M, -696, -752);

            AddMap(
                "204tel",
                "Telos - Citadel Station Residential 082 West",
                "T7Nowhere",
                "Fred Tetra",
                true, 43.6M, 43.6M, -3722, -2855,
                true, 21.8M, 21.8M, -1861, -1428);

            AddMap(
                "207tel",
                "Telos - Citadel Station Cantina",
                "T7Nowhere",
                "Fred Tetra",
                true, 67M, 67M, -408, -2812,
                true, 33.56M, 33.56M, -204, -1406);

            AddMap(
                "208tel",
                "Telos - Bumani Exchange Corp.",
                "T7Nowhere",
                "Fred Tetra",
                true, 39.46M, 39.46M, -1686, -509,
                true, 19.7M, 19.7M, -841, -253);

            AddMap(
                "502ond",
                "Onderon - Merchant Quarter",
                "Gsccc",
                "Fred Tetra",
                true, 28.6M, 28.6M, -757, -3040,
                true, 14.29M, 14.29M, -379, -1521);

            AddMap(
                "904mal",
                "Malachor V - Trayus Core",
                "Fred Tetra",
                "Fred Tetra",
                true, 25M, 25M, -3103, -2490,
                true, 12.88M, 12.88M, -1603, -1288);

            AddMap(
                "906mal",
                "Malachor V - Trayus Proving Grounds",
                "Fred Tetra",
                "Fred Tetra",
                true, 28.34M, 28.36M, 1669, -2354,
                true, 7.07M, 7.07M, 415, -589);

            AddMap(
                "851nih",
                "Ravager - Command Deck",
                "Fred Tetra",
                "Fred Tetra",
                true, 21.2473M, 21.2747M, -840, -1173,
                false, 0M, 0M, 0, 0);

            AddMap(
                "101per",
                "Peragus - Administration Level",
                "Fred Tetra",
                "Fred Tetra",
                true, 23.3M, 23.3M, -1125, -3155,
                false, 0M, 0M, 0, 0);

            AddMap(
                "102per",
                "Peragus - Mines",
                "Fred Tetra",
                "Fred Tetra",
                true, 21.61355M, 21.63151M, -1932, -2016,
                false, 0M, 0M, 0, 0);

            AddMap(
                "503ond",
                "Onderon - Iziz Cantina",
                "Fred Tetra",
                "Fred Tetra",
                true, 65.54648M, 65.67685M, 6348, 5060,
                true, 16.33915M, 16.4017M, 1598, 1262);

            AddMap(
                "302nar",
                "Nar Shaddaa - Refugee Area",
                "Fred Tetra",
                "Fred Tetra",
                true, 30.2465M, 30.23979M, -2586, 1226,
                true, 7.553093M, 7.559947M, -645, 306);

            AddMap(
                "301nar",
                "Nar Shaddaa - Refugee Landing Pad",
                "Fred Tetra",
                "Fred Tetra",
                true, 28.904M, 28.8827M, -4582, -1818,
                false, 0M, 0M, 0, 0);

            AddMap(
                "303nar",
                "Nar Shaddaa - Docks",
                "Fred Tetra",
                "Fred Tetra",
                true, 34.44209M, 34.43863M, -3112, -1843,
                false, 0M, 0M, 0, 0);

            AddMap(
                "298tel",
                "Telos - ???",
                "Fred Tetra",
                "Fred Tetra",
                true, 28.68834M, 28.68133M, -2782, 1447,
                true, 14.33659M, 14.33602M, -1390, 722);

            AddMap(
                "610dan",
                "Dantooine - Enclave Sublevel",
                "Fred Tetra",
                "Fred Tetra",
                true, 18.0677M, 18.06721M, -1408, -3437,
                false, 0M, 0M, 0, 0);

            AddMap(
                "001ebo",
                "Ebon Hawk - Interior",
                "Fred Tetra",
                "Fred Tetra",
                true, 51.45989M, 51.51605M, 945, 317,
                true, 13.0136M, 12.94298M, 243, 83);

            AddMap(
                "002ebo",
                "Ebon Hawk - Exterior",
                "Fred Tetra",
                "Fred Tetra",
                true, 41.4488M, 41.46269M, -1033, -1125,
                true, 20.70314M, 20.71898M, -509, -562);

            AddMap(
                "103per",
                "Peragus - Fuel Depot",
                "Fred Tetra",
                "Fred Tetra",
                true, 29.09742M, 29.07998M, -2987, -2106,
                true, 7.28313M, 7.259841M, -746, -528);

            AddMap(
                "105per",
                "Peragus - Dormitories",
                "Fred Tetra",
                "Fred Tetra",
                true, 35.80223M, 35.80211M, -2704, -2272,
                true, 8.952945M, 8.940107M, -681, -571);

            AddMap(
                "401dxn",
                "Dxun - Jungle Landing",
                "Fred Tetra",
                "Fred Tetra",
                true, 15.065M, 15.17198M, -3106, -2743,
                true, 7.528076M, 7.580755M, -1552, -1328);

            AddMap(
                "402dxn",
                "Dxun - Jungle",
                "Fred Tetra",
                "Fred Tetra",
                true, 16.26198M, 16.26204M, -2151, -1838,
                true, 4.062005M, 4.065509M, -537, -464);

            AddMap(
                "262tel",
                "Telos - Secret Academy",
                "Fred Tetra",
                "Fred Tetra",
                true, 18.01213M, 17.84771M, -1241, -2427,
                true, 14.563M, 14.42678M, -1003, -1984);

            AddMap(
                "853nih",
                "Ravager - cutscene",
                "Fred Tetra",
                "Fred Tetra",
                true, 38.50027M, 38.50385M, -9673, 425,
                true, 9.61601M, 9.586327M, -2408, 100);

            AddMap(
                "106per",
                "Peragus - Hangar Bay",
                "Fred Tetra",
                "Fred Tetra",
                true, 27.42084M, 27.42918M, -1870, -932,
                true, 13.735M, 13.71459M, -934, -471);

            AddMap(
                "202tel",
                "Telos - Citadel Station Entertainment 081",
                "Fred Tetra",
                "Fred Tetra",
                true, 43.01873M, 43.04383M, -1784, -2934,
                true, 21.50936M, 21.51281M, -891, -1471);

            AddMap(
                "231tel",
                "Telos - Restoration Zone",
                "Fred Tetra",
                "Fred Tetra",
                true, 10.85743M, 10.8528M, 2333, 1819,
                true, 5.424731M, 5.426398M, 1165, 901);

            AddMap(
                "232tel",
                "Telos - Underground Base",
                "Fred Tetra",
                "Fred Tetra",
                true, 21.45145M, 21.44224M, -2143, -250,
                true, 10.71395M, 10.72112M, -1072, -125);

            MapInfo.Map asteroidMap = AddMap(
                "104per",
                "Peragus - Asteroid Exterior",
                "Fred Tetra",
                "Fred Tetra",
                true, 47.19384M, 47.17387M, -2543, -8030,
                true, 11.79846M, 11.78324M, -635, -2012);

            asteroidMap.SetAlternativeSmallCalibration(
                37.00609M,
                37.00414M,
                -9,
                1058);

            AddMap(
                "233tel",
                "Telos - Czerka Site",
                "Fred Tetra",
                "Fred Tetra",
                true, 18.08691M, 18.03575M, 8124, 3137,
                true, 9.043454M, 9.017874M, 4060, 1566);
        }

        #endregion

        #region Internal Map Creation

        /// <summary>Adds map.</summary>
        /// <param name="mapName">The map name value.</param>
        /// <param name="moduleName">The module name value.</param>
        /// <param name="mapAssembler">The map assembler value.</param>
        /// <param name="mapCalibrator">The map calibrator value.</param>
        /// <param name="hasLargeMap">The has large map value.</param>
        /// <param name="largeXMultiplier">The large x multiplier value.</param>
        /// <param name="largeYMultiplier">The large y multiplier value.</param>
        /// <param name="largeXOffset">The large x offset value.</param>
        /// <param name="largeYOffset">The large y offset value.</param>
        /// <param name="hasSmallMap">The has small map value.</param>
        /// <param name="smallXMultiplier">The small x multiplier value.</param>
        /// <param name="smallYMultiplier">The small y multiplier value.</param>
        /// <param name="smallXOffset">The small x offset value.</param>
        /// <param name="smallYOffset">The small y offset value.</param>
        /// <returns>The value of <c>map</c>.</returns>
        private MapInfo.Map AddMap(
            string mapName,
            string moduleName,
            string mapAssembler,
            string mapCalibrator,
            bool hasLargeMap,
            decimal largeXMultiplier,
            decimal largeYMultiplier,
            int largeXOffset,
            int largeYOffset,
            bool hasSmallMap,
            decimal smallXMultiplier,
            decimal smallYMultiplier,
            int smallXOffset,
            int smallYOffset)
        {
            MapInfo.Map map = new MapInfo.Map(
                mapName,
                moduleName,
                mapAssembler,
                mapCalibrator);

            map.L = hasLargeMap;

            map.LXMul = largeXMultiplier;
            map.LYMul = largeYMultiplier;

            map.LXOff = largeXOffset;
            map.LYOff = largeYOffset;

            map.S = hasSmallMap;

            map.SXMul = smallXMultiplier;
            map.SYMul = smallYMultiplier;

            map.SXOff = smallXOffset;
            map.SYOff = smallYOffset;

            this.mi.AddMap(map);

            return map;
        }

        #endregion

        #region Database Export

        /// <summary>
        /// Creates and writes the default map database
        /// into the specified directory.
        /// </summary>
        /// <param name="installedAppPath">The installed app path value.</param>
        public void Write(string installedAppPath)
        {
            if (string.IsNullOrWhiteSpace(installedAppPath))
            {
                throw new ArgumentException(
                    "An output directory is required.",
                    "installedAppPath");
            }

            Directory.CreateDirectory(installedAppPath);

            this.CreateDefaultMapInfo();

            this.WriteMapInfo(
                Path.Combine(
                    installedAppPath,
                    DefaultMapInfoFilename));

            this.WriteMapTable(
                Path.Combine(
                    installedAppPath,
                    DefaultMapTableFilename));
        }

        /// <summary>
        /// Compatibility method for the original VB API.
        /// </summary>
        /// <param name="InstalledAppPath">The installed app path value.</param>
        public void write(string InstalledAppPath)
        {
            this.Write(InstalledAppPath);
        }

        /// <summary>Writes map info.</summary>
        /// <param name="outputPath">The destination file path. Check this overload&apos;s overwrite behaviour before using an existing file.</param>
        public void WriteMapInfo(string outputPath)
        {
            clsMapInfoSerializer.Save(
                outputPath,
                this.mi);
        }

        /// <summary>Writes map table.</summary>
        /// <param name="outputPath">The destination file path. Check this overload&apos;s overwrite behaviour before using an existing file.</param>
        /// <exception cref="ArgumentException">An explicit check fails: An output file path is required..</exception>
        public void WriteMapTable(string outputPath)
        {
            if (string.IsNullOrWhiteSpace(outputPath))
            {
                throw new ArgumentException(
                    "An output file path is required.",
                    "outputPath");
            }

            string directory =
                Path.GetDirectoryName(
                    Path.GetFullPath(outputPath));

            Directory.CreateDirectory(directory);

            List<string> rows = new List<string>();

            foreach (MapInfo.Map map in this.mi.MapList)
            {
                string row = string.Format(
                    "{0}|{1}|{2}|{3}|{4}|",
                    map.MapName,
                    map.ModuleName,
                    map.MapAssembler,
                    map.S ? "y" : "n",
                    map.L ? "y" : "n");

                rows.Add(row);
            }

            rows.Sort(StringComparer.OrdinalIgnoreCase);

            File.WriteAllLines(
                outputPath,
                rows.ToArray(),
                new UTF8Encoding(false));
        }

        #endregion
    }
}
