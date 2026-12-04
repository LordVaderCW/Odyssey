// Odyssey SDK: clsMapInfoStatus.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.IO;
using System.Data;
using System.Text;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;

namespace Odyssey.Classes.Systems.MapSystem
{
    /// <summary>Provides map info status functionality in the Odyssey.Classes.Systems.MapSystem namespace.</summary>
    public sealed class clsMapInfoStatus
    {
        // Retained for callers that explicitly refer to the legacy filename.
        /// <summary>Stores the default map info file name.</summary>
        public const string DefaultMapInfoFileName =
            "MapInfo.bfd";

        /// <summary>Stores the default xml map info file name.</summary>
        public const string DefaultXmlMapInfoFileName =
            clsMapInfoCreator.DefaultMapInfoFilename;

        /// <summary>Stores the default maps directory name.</summary>
        public const string DefaultMapsDirectoryName =
            "maps";

        /// <summary>Stores the application root path.</summary>
        private string _applicationRootPath;
        /// <summary>Stores the maps path.</summary>
        private string _mapsPath;
        /// <summary>Stores the map info file path.</summary>
        private string _mapInfoFilePath;
        /// <summary>Stores the use default map info path.</summary>
        private bool _useDefaultMapInfoPath;

        /// <summary>Stores the map info.</summary>
        private MapInfo _mapInfo;

        /// <summary>Stores the entries.</summary>
        private readonly List<MapStatusEntry> _entries;

        /// <summary>Notifies subscribers about the map info loaded.</summary>
        public event EventHandler MapInfoLoaded;
        /// <summary>Notifies subscribers about the status refreshed.</summary>
        public event EventHandler StatusRefreshed;

        /// <summary>Initializes a new instance of <c>clsMapInfoStatus</c>.</summary>
        public clsMapInfoStatus()
        {
            _entries = new List<MapStatusEntry>();

            ConfigureApplicationRoot(
                AppDomain.CurrentDomain.BaseDirectory);
        }

        /// <summary>Initializes a new instance of <c>clsMapInfoStatus</c>.</summary>
        /// <param name="applicationRootPath">The application root path value.</param>
        public clsMapInfoStatus(
            string applicationRootPath)
            : this()
        {
            ConfigureApplicationRoot(applicationRootPath);
        }

        /// <summary>Initializes a new instance of <c>clsMapInfoStatus</c>.</summary>
        /// <param name="applicationRootPath">The application root path value.</param>
        /// <param name="mapInfo">The map info value.</param>
        public clsMapInfoStatus(
            string applicationRootPath,
            MapInfo mapInfo)
            : this(applicationRootPath)
        {
            LoadMapInfo(mapInfo);
        }

        /// <summary>Gets the application root path.</summary>
        public string ApplicationRootPath
        {
            get { return _applicationRootPath; }
        }

        /// <summary>Gets or sets the maps path.</summary>
        public string MapsPath
        {
            get { return _mapsPath; }

            set
            {
                if (String.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException(
                        "A maps directory is required.",
                        "value");
                }

                _mapsPath = Path.GetFullPath(value);
            }
        }

        /// <summary>Gets or sets the map database path.</summary>
        /// <remarks>Default discovery prefers the XML database, falls back to MapInfo.bfd when XML is absent, and selects XML when neither exists. Explicit assignment disables discovery until ConfigureApplicationRoot is called again.</remarks>
        public string MapInfoFilePath
        {
            get
            {
                if (!_useDefaultMapInfoPath)
                    return _mapInfoFilePath;

                string xmlPath = Path.Combine(
                    _applicationRootPath, DefaultXmlMapInfoFileName);
                string binaryPath = Path.Combine(
                    _applicationRootPath, DefaultMapInfoFileName);

                return File.Exists(xmlPath) || !File.Exists(binaryPath)
                    ? xmlPath
                    : binaryPath;
            }

            set
            {
                if (String.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException(
                        "A map information path is required.",
                        "value");
                }

                _mapInfoFilePath =
                    Path.GetFullPath(value);
                _useDefaultMapInfoPath = false;
            }
        }

        /// <summary>Gets the map info.</summary>
        public MapInfo MapInfo
        {
            get { return _mapInfo; }
        }

        /// <summary>Gets whether this object has map info.</summary>
        public bool HasMapInfo
        {
            get { return _mapInfo != null; }
        }

        /// <summary>Gets the map info file exists.</summary>
        public bool MapInfoFileExists
        {
            get { return File.Exists(MapInfoFilePath); }
        }

        /// <summary>Gets the maps directory exists.</summary>
        public bool MapsDirectoryExists
        {
            get { return Directory.Exists(_mapsPath); }
        }

        /// <summary>Gets the map count.</summary>
        public int MapCount
        {
            get { return _entries.Count; }
        }

        /// <summary>Gets the available map count.</summary>
        public int AvailableMapCount
        {
            get
            {
                return _entries.FindAll(
                    delegate(MapStatusEntry entry)
                    {
                        return entry.HasAnyMap;
                    }).Count;
            }
        }

        /// <summary>Gets the missing map count.</summary>
        public int MissingMapCount
        {
            get
            {
                return _entries.FindAll(
                    delegate(MapStatusEntry entry)
                    {
                        return entry.HasMissingFiles;
                    }).Count;
            }
        }

        /// <summary>Gets the unsupported map count.</summary>
        public int UnsupportedMapCount
        {
            get
            {
                return _entries.FindAll(
                    delegate(MapStatusEntry entry)
                    {
                        return entry.IsUnsupported;
                    }).Count;
            }
        }

        /// <summary>Gets the available small map count.</summary>
        public int AvailableSmallMapCount
        {
            get
            {
                return _entries.FindAll(
                    delegate(MapStatusEntry entry)
                    {
                        return entry.HasSmallMap;
                    }).Count;
            }
        }

        /// <summary>Gets the available large map count.</summary>
        public int AvailableLargeMapCount
        {
            get
            {
                return _entries.FindAll(
                    delegate(MapStatusEntry entry)
                    {
                        return entry.HasLargeMap;
                    }).Count;
            }
        }

        /// <summary>Sets the application root and restores default map-file and database discovery.</summary>
        /// <param name="applicationRootPath">The application root path value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: An application root is required..</exception>
        public void ConfigureApplicationRoot(
            string applicationRootPath)
        {
            if (String.IsNullOrWhiteSpace(
                applicationRootPath))
            {
                throw new ArgumentException(
                    "An application root is required.",
                    "applicationRootPath");
            }

            _applicationRootPath =
                Path.GetFullPath(applicationRootPath);

            _mapsPath = Path.Combine(
                _applicationRootPath,
                DefaultMapsDirectoryName);

            _mapInfoFilePath = Path.Combine(
                _applicationRootPath,
                DefaultXmlMapInfoFileName);
            _useDefaultMapInfoPath = true;
        }

        /// <summary>Creates map info formatter.</summary>
        /// <param name="type">The type value.</param>
        /// <returns>The resulting <c>BinaryFormatter</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: type.</exception>
        public static BinaryFormatter CreateMapInfoFormatter(
            Type type)
        {
            if (type == null)
            {
                throw new ArgumentNullException("type");
            }

            ISurrogateSelector selector =
                new MyMapInfoSurrogate(type.Assembly);

            StreamingContext context =
                new StreamingContext(
                    StreamingContextStates.All);

            return new BinaryFormatter(
                selector,
                context);
        }

        /// <summary>Reads XML or a legacy BFD map database by inspecting its content.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <returns>The map metadata read from the selected representation.</returns>
        /// <remarks>Legacy BFD deserialization uses BinaryFormatter compatibility handling: read only trusted files. Loading does not convert or rewrite the input. Prefer XML for new databases.</remarks>
        public static MapInfo ReadMapInfoFile(
            string filePath)
        {
            return ReadMapInfoFile(
                filePath,
                null);
        }

        /// <summary>Reads XML or a legacy BFD map database by inspecting its content.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="legacyFormatter">The legacy formatter value.</param>
        /// <returns>The map metadata read from the selected representation.</returns>
        /// <remarks>Legacy BFD deserialization uses BinaryFormatter compatibility handling: read only trusted files. Loading does not convert or rewrite the input. Prefer XML for new databases.</remarks>
        public static MapInfo ReadMapInfoFile(
            string filePath,
            IFormatter legacyFormatter)
        {
            if (String.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException(
                    "A map information file is required.",
                    "filePath");
            }

            using (FileStream stream =
                File.OpenRead(filePath))
            {
                // Detect the BinaryFormatter stream header, not the extension.
                // XML is passed straight to XmlReader so its encoding detection
                // and validation also apply to renamed files and BOMs.
                if (!HasBinaryMapHeader(stream))
                    return clsMapInfoSerializer.Load(stream);

                try
                {
                    BinaryFormatter formatter =
                        new BinaryFormatter();

                    object result =
                        formatter.Deserialize(stream);

                    MapInfo mapInfo = result as MapInfo;

                    if (mapInfo == null)
                    {
                        throw new SerializationException(
                            "The file does not contain MapInfo.");
                    }

                    return mapInfo;
                }
                catch (SerializationException)
                {
                    if (legacyFormatter == null)
                    {
                        throw;
                    }

                    stream.Position = 0;

                    object result =
                        legacyFormatter.Deserialize(stream);

                    MapInfo mapInfo = result as MapInfo;

                    if (mapInfo == null)
                    {
                        throw new SerializationException(
                            "Legacy MapInfo conversion failed.");
                    }

                    return mapInfo;
                }
            }
        }

        /// <summary>Evaluates the HasBinaryMapHeader predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static bool HasBinaryMapHeader(Stream stream)
        {
            byte[] header = new byte[17];
            int count = 0;
            while (count < header.Length)
            {
                int read = stream.Read(header, count, header.Length - count);
                if (read == 0)
                    break;
                count += read;
            }
            stream.Position = 0;

            // SerializedStreamHeader, root/header IDs, major version 1,
            // minor version 0. IDs intentionally remain unrestricted.
            if (count != header.Length || header[0] != 0 || header[9] != 1)
                return false;
            for (int i = 10; i < header.Length; i++)
                if (header[i] != 0)
                    return false;
            return true;
        }

        /// <summary>Loads map info.</summary>
        public void LoadMapInfo()
        {
            LoadMapInfo(
                ReadMapInfoFile(MapInfoFilePath));
        }

        /// <summary>Loads map info.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        public void LoadMapInfo(string filePath)
        {
            MapInfoFilePath = filePath;

            LoadMapInfo();
        }

        /// <summary>Loads map info.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="legacyFormatter">The legacy formatter value.</param>
        public void LoadMapInfo(
            string filePath,
            IFormatter legacyFormatter)
        {
            MapInfoFilePath = filePath;

            LoadMapInfo(
                ReadMapInfoFile(
                    MapInfoFilePath,
                    legacyFormatter));
        }

        /// <summary>Loads map info.</summary>
        /// <param name="mapInfo">The map info value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: mapInfo.</exception>
        public void LoadMapInfo(MapInfo mapInfo)
        {
            if (mapInfo == null)
            {
                throw new ArgumentNullException("mapInfo");
            }

            _mapInfo = mapInfo;

            RefreshStatus();

            EventHandler handler = MapInfoLoaded;

            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        /// <summary>Validates map name.</summary>
        /// <param name="mapName">The map name value.</param>
        /// <exception cref="InvalidDataException">An explicit check fails: Invalid map resource name..</exception>
        private static void ValidateMapName(
            string mapName)
        {
            if (String.IsNullOrWhiteSpace(mapName) ||
                mapName.IndexOfAny(
                    Path.GetInvalidFileNameChars()) >= 0 ||
                mapName == "." ||
                mapName == "..")
            {
                throw new InvalidDataException(
                    "Invalid map resource name.");
            }
        }

        /// <summary>Gets small map path.</summary>
        /// <param name="mapName">The map name value.</param>
        /// <returns>The value of <c>Path.Combine( _mapsPath, &quot;map&quot; + mapName + &quot;.map&quot;)</c>.</returns>
        public string GetSmallMapPath(
            string mapName)
        {
            ValidateMapName(mapName);

            return Path.Combine(
                _mapsPath,
                "map" + mapName + ".map");
        }

        /// <summary>Gets large map path.</summary>
        /// <param name="mapName">The map name value.</param>
        /// <returns>The value of <c>Path.Combine( _mapsPath, &quot;map&quot; + mapName + &quot;_lg.map&quot;)</c>.</returns>
        public string GetLargeMapPath(
            string mapName)
        {
            ValidateMapName(mapName);

            return Path.Combine(
                _mapsPath,
                "map" + mapName + "_lg.map");
        }

        /// <summary>Checks availability.</summary>
        /// <param name="supported">The supported value.</param>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <returns>The resulting <c>MapAvailability</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static MapAvailability CheckAvailability(
            bool supported,
            string filePath)
        {
            if (!supported)
            {
                return MapAvailability.Unsupported;
            }

            return File.Exists(filePath)
                ? MapAvailability.Available
                : MapAvailability.FileMissing;
        }

        /// <summary>Rechecks map-file availability against the currently loaded metadata.</summary>
        /// <exception cref="InvalidOperationException">An explicit check fails: Map information has not been loaded..</exception>
        public void RefreshStatus()
        {
            if (_mapInfo == null)
            {
                throw new InvalidOperationException(
                    "Map information has not been loaded.");
            }

            List<MapStatusEntry> entries =
                new List<MapStatusEntry>();

            foreach (object item in _mapInfo.MapList)
            {
                MapInfo.Map map = (MapInfo.Map)item;

                MapStatusEntry entry =
                    new MapStatusEntry();

                entry.MapName = map.MapName;
                entry.ModuleName = map.ModuleName;
                entry.MapAssembler = map.MapAssembler;
                entry.MapCalibrator = map.MapCalibrator;

                entry.SmallMapPath =
                    GetSmallMapPath(map.MapName);

                entry.LargeMapPath =
                    GetLargeMapPath(map.MapName);

                entry.SmallMapStatus =
                    CheckAvailability(
                        map.S,
                        entry.SmallMapPath);

                entry.LargeMapStatus =
                    CheckAvailability(
                        map.L,
                        entry.LargeMapPath);

                entries.Add(entry);
            }

            entries.Sort(
                delegate(
                    MapStatusEntry first,
                    MapStatusEntry second)
                {
                    return String.Compare(
                        first.MapName,
                        second.MapName,
                        StringComparison.OrdinalIgnoreCase);
                });

            _entries.Clear();
            _entries.AddRange(entries);

            EventHandler handler = StatusRefreshed;

            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        /// <summary>Shows status.</summary>
        public void ShowStatus()
        {
            RefreshStatus();
        }

        /// <summary>Gets entries.</summary>
        /// <returns>The value of <c>result.ToArray()</c>.</returns>
        public MapStatusEntry[] GetEntries()
        {
            List<MapStatusEntry> result =
                new List<MapStatusEntry>();

            foreach (MapStatusEntry entry in _entries)
            {
                result.Add(entry.Clone());
            }

            return result.ToArray();
        }

        /// <summary>Gets map.</summary>
        /// <param name="mapName">The map name value.</param>
        /// <returns>The resulting <c>MapStatusEntry</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public MapStatusEntry GetMap(string mapName)
        {
            MapStatusEntry entry = _entries.Find(
                delegate(MapStatusEntry item)
                {
                    return String.Equals(
                        item.MapName,
                        mapName,
                        StringComparison.OrdinalIgnoreCase);
                });

            return entry == null
                ? null
                : entry.Clone();
        }

        /// <summary>Evaluates the ContainsMap predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="mapName">The map name value.</param>
        /// <returns>The value of <c>GetMap(mapName) != null</c>.</returns>
        public bool ContainsMap(string mapName)
        {
            return GetMap(mapName) != null;
        }

        /// <summary>Evaluates the IsSmallMapAvailable predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="mapName">The map name value.</param>
        /// <returns>The value of <c>entry != null &amp;&amp; entry.HasSmallMap</c>.</returns>
        public bool IsSmallMapAvailable(string mapName)
        {
            MapStatusEntry entry = GetMap(mapName);

            return entry != null && entry.HasSmallMap;
        }

        /// <summary>Evaluates the IsLargeMapAvailable predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="mapName">The map name value.</param>
        /// <returns>The value of <c>entry != null &amp;&amp; entry.HasLargeMap</c>.</returns>
        public bool IsLargeMapAvailable(string mapName)
        {
            MapStatusEntry entry = GetMap(mapName);

            return entry != null && entry.HasLargeMap;
        }

        /// <summary>Performs the filter entries operation.</summary>
        /// <param name="predicate">The predicate value.</param>
        /// <returns>The value of <c>result.ToArray()</c>.</returns>
        private MapStatusEntry[] FilterEntries(
            Predicate<MapStatusEntry> predicate)
        {
            List<MapStatusEntry> result =
                new List<MapStatusEntry>();

            foreach (MapStatusEntry entry in _entries)
            {
                if (predicate(entry))
                {
                    result.Add(entry.Clone());
                }
            }

            return result.ToArray();
        }

        /// <summary>Gets available maps.</summary>
        /// <returns>The resulting <c>MapStatusEntry[]</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public MapStatusEntry[] GetAvailableMaps()
        {
            return FilterEntries(
                delegate(MapStatusEntry entry)
                {
                    return entry.HasAnyMap;
                });
        }

        /// <summary>Gets missing maps.</summary>
        /// <returns>The resulting <c>MapStatusEntry[]</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public MapStatusEntry[] GetMissingMaps()
        {
            return FilterEntries(
                delegate(MapStatusEntry entry)
                {
                    return entry.HasMissingFiles;
                });
        }

        /// <summary>Gets unsupported maps.</summary>
        /// <returns>The resulting <c>MapStatusEntry[]</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public MapStatusEntry[] GetUnsupportedMaps()
        {
            return FilterEntries(
                delegate(MapStatusEntry entry)
                {
                    return entry.IsUnsupported;
                });
        }

        /// <summary>Performs the search maps operation.</summary>
        /// <param name="search">The search value.</param>
        /// <returns>The resulting <c>MapStatusEntry[]</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public MapStatusEntry[] SearchMaps(string search)
        {
            search = search ?? String.Empty;

            return FilterEntries(
                delegate(MapStatusEntry entry)
                {
                    return (entry.MapName ?? String.Empty)
                        .IndexOf(
                            search,
                            StringComparison.OrdinalIgnoreCase)
                        >= 0 ||
                        (entry.ModuleName ?? String.Empty)
                        .IndexOf(
                            search,
                            StringComparison.OrdinalIgnoreCase)
                        >= 0;
                });
        }

        /// <summary>Builds data table.</summary>
        /// <returns>The value of <c>table</c>.</returns>
        public DataTable BuildDataTable()
        {
            DataTable table =
                new DataTable("MapInfoStatus");

            string[] columns =
            {
                "Map Name",
                "Small map",
                "Large map",
                "Module Description",
                "Map Assembler",
                "Map Calibrator"
            };

            foreach (string name in columns)
            {
                DataColumn column =
                    new DataColumn(name, typeof(string));

                column.DefaultValue = String.Empty;

                table.Columns.Add(column);
            }

            foreach (MapStatusEntry entry in _entries)
            {
                table.Rows.Add(
                    entry.MapName,
                    entry.SmallMapStatusText,
                    entry.LargeMapStatusText,
                    entry.ModuleName,
                    entry.MapAssembler,
                    entry.MapCalibrator);
            }

            return table;
        }

        /// <summary>Builds data view.</summary>
        /// <returns>The value of <c>view</c>.</returns>
        public DataView BuildDataView()
        {
            DataView view =
                BuildDataTable().DefaultView;

            view.AllowDelete = false;
            view.AllowNew = false;
            view.AllowEdit = false;

            view.Sort = "[Map Name] ASC";

            return view;
        }

        /// <summary>Gets missing file paths.</summary>
        /// <returns>The value of <c>result.ToArray()</c>.</returns>
        public string[] GetMissingFilePaths()
        {
            List<string> result =
                new List<string>();

            foreach (MapStatusEntry entry in _entries)
            {
                if (entry.SmallMapStatus ==
                    MapAvailability.FileMissing)
                {
                    result.Add(entry.SmallMapPath);
                }

                if (entry.LargeMapStatus ==
                    MapAvailability.FileMissing)
                {
                    result.Add(entry.LargeMapPath);
                }
            }

            return result.ToArray();
        }

        /// <summary>Clears the current object.</summary>
        public void Clear()
        {
            _mapInfo = null;
            _entries.Clear();
        }

        /// <summary>Gets information.</summary>
        /// <returns>The value of <c>builder.ToString()</c>.</returns>
        public string GetInformation()
        {
            StringBuilder builder =
                new StringBuilder();

            builder.AppendLine(
                "Map Information Status");

            builder.AppendLine(
                "Application root: " +
                ApplicationRootPath);

            builder.AppendLine(
                "Maps directory: " + MapsPath);

            builder.AppendLine(
                "Map information file: " +
                MapInfoFilePath);

            builder.AppendLine(
                "Total maps: " + MapCount);

            builder.AppendLine(
                "Available maps: " + AvailableMapCount);

            builder.AppendLine(
                "Missing maps: " + MissingMapCount);

            builder.AppendLine(
                "Unsupported maps: " +
                UnsupportedMapCount);

            builder.AppendLine(
                "Available small maps: " +
                AvailableSmallMapCount);

            builder.AppendLine(
                "Available large maps: " +
                AvailableLargeMapCount);

            return builder.ToString();
        }

        /// <summary>Gets detailed information.</summary>
        /// <returns>The value of <c>builder.ToString()</c>.</returns>
        public string GetDetailedInformation()
        {
            StringBuilder builder =
                new StringBuilder(GetInformation());

            builder.AppendLine();

            foreach (MapStatusEntry entry in _entries)
            {
                builder.AppendLine(entry.ToString());
            }

            return builder.ToString();
        }

        /// <summary>Exports information.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        public void ExportInformation(
            string filePath)
        {
            File.WriteAllText(
                filePath,
                GetDetailedInformation(),
                Encoding.UTF8);
        }

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The value of <c>GetInformation()</c>.</returns>
        public override string ToString()
        {
            return GetInformation();
        }
    }
}
