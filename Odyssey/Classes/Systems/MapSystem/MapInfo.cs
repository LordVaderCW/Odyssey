// Odyssey SDK: MapInfo.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Odyssey.Classes.Systems.MapSystem
{
    /// <summary>
    /// Contains module map definitions and calibration data
    /// for the Odyssey Engine.
    /// </summary>
    [Serializable]
    [XmlRoot("MapInfo")]
    public class MapInfo
    {
        #region Fields

        /// <summary>Stores the map list.</summary>
        [XmlArray("MapList")]
        [XmlArrayItem("Map")]
        public List<Map> MapList;

        /// <summary>Stores the version.</summary>
        public string Version;

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>MapInfo</c>.</summary>
        public MapInfo()
        {
            this.MapList = new List<Map>();
            this.Version = "2005";
        }

        #endregion

        #region Properties

        /// <summary>Gets the count.</summary>
        [XmlIgnore]
        public int Count
        {
            get
            {
                return this.MapList.Count;
            }
        }

        #endregion

        #region Map Management

        /// <summary>Adds map.</summary>
        /// <param name="map">The map value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: map.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: A map resource name is required..</exception>
        /// <exception cref="InvalidOperationException">An explicit validation or operation check in this member fails.</exception>
        public void AddMap(Map map)
        {
            if (map == null)
            {
                throw new ArgumentNullException("map");
            }

            if (string.IsNullOrWhiteSpace(map.MapName))
            {
                throw new ArgumentException(
                    "A map resource name is required.",
                    "map");
            }

            if (this.ContainsMap(map.MapName))
            {
                throw new InvalidOperationException(
                    "A map with the same resource name already exists: " +
                    map.MapName);
            }

            this.MapList.Add(map);
        }

        /// <summary>Gets map.</summary>
        /// <param name="mapName">The map name value.</param>
        /// <returns>The resulting <c>Map</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public Map GetMap(string mapName)
        {
            if (string.IsNullOrWhiteSpace(mapName))
            {
                return null;
            }

            foreach (Map map in this.MapList)
            {
                if (string.Equals(
                    map.MapName,
                    mapName,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return map;
                }
            }

            return null;
        }

        /// <summary>Gets map.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>this.MapList[index]</c>.</returns>
        public Map GetMap(int index)
        {
            return this.MapList[index];
        }

        /// <summary>Evaluates the ContainsMap predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="mapName">The map name value.</param>
        /// <returns>The value of <c>this.GetMap(mapName) != null</c>.</returns>
        public bool ContainsMap(string mapName)
        {
            return this.GetMap(mapName) != null;
        }

        /// <summary>Attempts to get map.</summary>
        /// <param name="mapName">The map name value.</param>
        /// <param name="map">Receives map when the operation returns; inspect the result before using this value.</param>
        /// <returns>The value of <c>map != null</c>.</returns>
        public bool TryGetMap(
            string mapName,
            out Map map)
        {
            map = this.GetMap(mapName);

            return map != null;
        }

        /// <summary>Removes map.</summary>
        /// <param name="mapName">The map name value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool RemoveMap(string mapName)
        {
            Map map = this.GetMap(mapName);

            if (map == null)
            {
                return false;
            }

            return this.MapList.Remove(map);
        }

        /// <summary>Clears the current object.</summary>
        public void Clear()
        {
            this.MapList.Clear();
        }

        /// <summary>Sorts the current object.</summary>
        public void Sort()
        {
            this.MapList.Sort(
                delegate(Map first, Map second)
                {
                    return StringComparer.OrdinalIgnoreCase.Compare(
                        first.MapName,
                        second.MapName);
                });
        }

        /// <summary>Gets large maps.</summary>
        /// <returns>The resulting <c>List&lt;Map&gt;</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public List<Map> GetLargeMaps()
        {
            return this.MapList.FindAll(
                delegate(Map map)
                {
                    return map.L;
                });
        }

        /// <summary>Gets small maps.</summary>
        /// <returns>The resulting <c>List&lt;Map&gt;</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public List<Map> GetSmallMaps()
        {
            return this.MapList.FindAll(
                delegate(Map map)
                {
                    return map.S;
                });
        }

        /// <summary>Gets alternative small maps.</summary>
        /// <returns>The resulting <c>List&lt;Map&gt;</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public List<Map> GetAlternativeSmallMaps()
        {
            return this.MapList.FindAll(
                delegate(Map map)
                {
                    return map.AltS;
                });
        }

        #endregion

        #region Map Definition

        /// <summary>
        /// Represents an individual module map and its
        /// associated calibration information.
        /// </summary>
        [Serializable]
        public class Map
        {
            #region Availability Flags

            /// <summary>Stores the l.</summary>
            public bool L;
            /// <summary>Stores the s.</summary>
            public bool S;
            /// <summary>Stores the alt s.</summary>
            public bool AltS;

            #endregion

            #region Map Information

            /// <summary>Stores the name.</summary>
            public string Name;
            /// <summary>Stores the map name.</summary>
            public string MapName;
            /// <summary>Stores the module name.</summary>
            public string ModuleName;
            /// <summary>Stores the map assembler.</summary>
            public string MapAssembler;
            /// <summary>Stores the map calibrator.</summary>
            public string MapCalibrator;

            #endregion

            #region Large Map Calibration

            /// <summary>Stores the lx mul.</summary>
            public decimal LXMul;
            /// <summary>Stores the ly mul.</summary>
            public decimal LYMul;

            /// <summary>Stores the lx off.</summary>
            public int LXOff;
            /// <summary>Stores the ly off.</summary>
            public int LYOff;

            #endregion

            #region Small Map Calibration

            /// <summary>Stores the sx mul.</summary>
            public decimal SXMul;
            /// <summary>Stores the sy mul.</summary>
            public decimal SYMul;

            /// <summary>Stores the sx off.</summary>
            public int SXOff;
            /// <summary>Stores the sy off.</summary>
            public int SYOff;

            #endregion

            #region Alternative Small Map Calibration

            /// <summary>Stores the alt sx mul.</summary>
            public decimal AltSXMul;
            /// <summary>Stores the alt sy mul.</summary>
            public decimal AltSYMul;

            /// <summary>Stores the alt sx off.</summary>
            public int AltSXOff;
            /// <summary>Stores the alt sy off.</summary>
            public int AltSYOff;

            #endregion

            #region Constructors

            /// <summary>Initializes a new instance of <c>Map</c>.</summary>
            public Map()
            {
                this.Name = string.Empty;
                this.MapName = string.Empty;
                this.ModuleName = string.Empty;
                this.MapAssembler = string.Empty;
                this.MapCalibrator = string.Empty;
            }

            /// <summary>Initializes a new instance of <c>Map</c>.</summary>
            /// <param name="mapName">The map name value.</param>
            /// <param name="moduleName">The module name value.</param>
            /// <param name="mapAssembler">The map assembler value.</param>
            /// <param name="mapCalibrator">The map calibrator value.</param>
            public Map(
                string mapName,
                string moduleName,
                string mapAssembler,
                string mapCalibrator)
                : this()
            {
                this.MapName = mapName;
                this.ModuleName = moduleName;
                this.MapAssembler = mapAssembler;
                this.MapCalibrator = mapCalibrator;
            }

            #endregion

            #region Properties

            /// <summary>Gets whether this object has large map.</summary>
            [XmlIgnore]
            public bool HasLargeMap
            {
                get
                {
                    return this.L;
                }
            }

            /// <summary>Gets whether this object has small map.</summary>
            [XmlIgnore]
            public bool HasSmallMap
            {
                get
                {
                    return this.S;
                }
            }

            /// <summary>Gets whether this object has alternative small map.</summary>
            [XmlIgnore]
            public bool HasAlternativeSmallMap
            {
                get
                {
                    return this.AltS;
                }
            }

            /// <summary>Gets whether this object has large calibration.</summary>
            [XmlIgnore]
            public bool HasLargeCalibration
            {
                get
                {
                    return this.L &&
                           this.LXMul != 0M &&
                           this.LYMul != 0M;
                }
            }

            /// <summary>Gets whether this object has small calibration.</summary>
            [XmlIgnore]
            public bool HasSmallCalibration
            {
                get
                {
                    return this.S &&
                           this.SXMul != 0M &&
                           this.SYMul != 0M;
                }
            }

            /// <summary>Gets whether this object has alternative small calibration.</summary>
            [XmlIgnore]
            public bool HasAlternativeSmallCalibration
            {
                get
                {
                    return this.AltS &&
                           this.AltSXMul != 0M &&
                           this.AltSYMul != 0M;
                }
            }

            #endregion

            #region Calibration Management

            /// <summary>Sets large calibration.</summary>
            /// <param name="xMultiplier">The x multiplier value.</param>
            /// <param name="yMultiplier">The y multiplier value.</param>
            /// <param name="xOffset">The x offset value.</param>
            /// <param name="yOffset">The y offset value.</param>
            public void SetLargeCalibration(
                decimal xMultiplier,
                decimal yMultiplier,
                int xOffset,
                int yOffset)
            {
                this.L = true;

                this.LXMul = xMultiplier;
                this.LYMul = yMultiplier;

                this.LXOff = xOffset;
                this.LYOff = yOffset;
            }

            /// <summary>Sets small calibration.</summary>
            /// <param name="xMultiplier">The x multiplier value.</param>
            /// <param name="yMultiplier">The y multiplier value.</param>
            /// <param name="xOffset">The x offset value.</param>
            /// <param name="yOffset">The y offset value.</param>
            public void SetSmallCalibration(
                decimal xMultiplier,
                decimal yMultiplier,
                int xOffset,
                int yOffset)
            {
                this.S = true;

                this.SXMul = xMultiplier;
                this.SYMul = yMultiplier;

                this.SXOff = xOffset;
                this.SYOff = yOffset;
            }

            /// <summary>Sets alternative small calibration.</summary>
            /// <param name="xMultiplier">The x multiplier value.</param>
            /// <param name="yMultiplier">The y multiplier value.</param>
            /// <param name="xOffset">The x offset value.</param>
            /// <param name="yOffset">The y offset value.</param>
            public void SetAlternativeSmallCalibration(
                decimal xMultiplier,
                decimal yMultiplier,
                int xOffset,
                int yOffset)
            {
                this.AltS = true;

                this.AltSXMul = xMultiplier;
                this.AltSYMul = yMultiplier;

                this.AltSXOff = xOffset;
                this.AltSYOff = yOffset;
            }

            #endregion

            #region Overrides

            /// <summary>Returns the text representation of this object.</summary>
            /// <returns>The value of <c>string.Format( &quot;{0} - {1}&quot;, this.MapName, this.ModuleName)</c>.</returns>
            public override string ToString()
            {
                return string.Format(
                    "{0} - {1}",
                    this.MapName,
                    this.ModuleName);
            }

            #endregion
        }

        #endregion
    }
}