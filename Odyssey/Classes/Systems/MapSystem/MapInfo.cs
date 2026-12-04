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

        [XmlArray("MapList")]
        [XmlArrayItem("Map")]
        public List<Map> MapList;

        public string Version;

        #endregion

        #region Constructors

        public MapInfo()
        {
            this.MapList = new List<Map>();
            this.Version = "2005";
        }

        #endregion

        #region Properties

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

        public Map GetMap(int index)
        {
            return this.MapList[index];
        }

        public bool ContainsMap(string mapName)
        {
            return this.GetMap(mapName) != null;
        }

        public bool TryGetMap(
            string mapName,
            out Map map)
        {
            map = this.GetMap(mapName);

            return map != null;
        }

        public bool RemoveMap(string mapName)
        {
            Map map = this.GetMap(mapName);

            if (map == null)
            {
                return false;
            }

            return this.MapList.Remove(map);
        }

        public void Clear()
        {
            this.MapList.Clear();
        }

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

        public List<Map> GetLargeMaps()
        {
            return this.MapList.FindAll(
                delegate(Map map)
                {
                    return map.L;
                });
        }

        public List<Map> GetSmallMaps()
        {
            return this.MapList.FindAll(
                delegate(Map map)
                {
                    return map.S;
                });
        }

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

            public bool L;
            public bool S;
            public bool AltS;

            #endregion

            #region Map Information

            public string Name;
            public string MapName;
            public string ModuleName;
            public string MapAssembler;
            public string MapCalibrator;

            #endregion

            #region Large Map Calibration

            public decimal LXMul;
            public decimal LYMul;

            public int LXOff;
            public int LYOff;

            #endregion

            #region Small Map Calibration

            public decimal SXMul;
            public decimal SYMul;

            public int SXOff;
            public int SYOff;

            #endregion

            #region Alternative Small Map Calibration

            public decimal AltSXMul;
            public decimal AltSYMul;

            public int AltSXOff;
            public int AltSYOff;

            #endregion

            #region Constructors

            public Map()
            {
                this.Name = string.Empty;
                this.MapName = string.Empty;
                this.ModuleName = string.Empty;
                this.MapAssembler = string.Empty;
                this.MapCalibrator = string.Empty;
            }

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

            [XmlIgnore]
            public bool HasLargeMap
            {
                get
                {
                    return this.L;
                }
            }

            [XmlIgnore]
            public bool HasSmallMap
            {
                get
                {
                    return this.S;
                }
            }

            [XmlIgnore]
            public bool HasAlternativeSmallMap
            {
                get
                {
                    return this.AltS;
                }
            }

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