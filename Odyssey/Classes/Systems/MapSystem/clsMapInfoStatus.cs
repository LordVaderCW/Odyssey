using System;
using System.IO;
using System.Data;
using System.Text;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;

namespace Odyssey.Classes.Systems.MapSystem
{
    public sealed class clsMapInfoStatus
    {
        // Retained for callers that explicitly refer to the legacy filename.
        public const string DefaultMapInfoFileName =
            "MapInfo.bfd";

        public const string DefaultXmlMapInfoFileName =
            clsMapInfoCreator.DefaultMapInfoFilename;

        public const string DefaultMapsDirectoryName =
            "maps";

        private string _applicationRootPath;
        private string _mapsPath;
        private string _mapInfoFilePath;
        private bool _useDefaultMapInfoPath;

        private MapInfo _mapInfo;

        private readonly List<MapStatusEntry> _entries;

        public event EventHandler MapInfoLoaded;
        public event EventHandler StatusRefreshed;

        public clsMapInfoStatus()
        {
            _entries = new List<MapStatusEntry>();

            ConfigureApplicationRoot(
                AppDomain.CurrentDomain.BaseDirectory);
        }

        public clsMapInfoStatus(
            string applicationRootPath)
            : this()
        {
            ConfigureApplicationRoot(applicationRootPath);
        }

        public clsMapInfoStatus(
            string applicationRootPath,
            MapInfo mapInfo)
            : this(applicationRootPath)
        {
            LoadMapInfo(mapInfo);
        }

        public string ApplicationRootPath
        {
            get { return _applicationRootPath; }
        }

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

        /// <summary>
        /// Uses MapInfo.xml when present, otherwise MapInfo.bfd. Setting a path
        /// explicitly disables discovery until ConfigureApplicationRoot is called.
        /// </summary>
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

        public MapInfo MapInfo
        {
            get { return _mapInfo; }
        }

        public bool HasMapInfo
        {
            get { return _mapInfo != null; }
        }

        public bool MapInfoFileExists
        {
            get { return File.Exists(MapInfoFilePath); }
        }

        public bool MapsDirectoryExists
        {
            get { return Directory.Exists(_mapsPath); }
        }

        public int MapCount
        {
            get { return _entries.Count; }
        }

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

        public static MapInfo ReadMapInfoFile(
            string filePath)
        {
            return ReadMapInfoFile(
                filePath,
                null);
        }

        /// <summary>
        /// Reads XML or a legacy BFD by content. BinaryFormatter-based BFD files
        /// must come from a trusted source; XML is preferred for new databases.
        /// </summary>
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

        public void LoadMapInfo()
        {
            LoadMapInfo(
                ReadMapInfoFile(MapInfoFilePath));
        }

        public void LoadMapInfo(string filePath)
        {
            MapInfoFilePath = filePath;

            LoadMapInfo();
        }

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

        public string GetSmallMapPath(
            string mapName)
        {
            ValidateMapName(mapName);

            return Path.Combine(
                _mapsPath,
                "map" + mapName + ".map");
        }

        public string GetLargeMapPath(
            string mapName)
        {
            ValidateMapName(mapName);

            return Path.Combine(
                _mapsPath,
                "map" + mapName + "_lg.map");
        }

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

        public void ShowStatus()
        {
            RefreshStatus();
        }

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

        public bool ContainsMap(string mapName)
        {
            return GetMap(mapName) != null;
        }

        public bool IsSmallMapAvailable(string mapName)
        {
            MapStatusEntry entry = GetMap(mapName);

            return entry != null && entry.HasSmallMap;
        }

        public bool IsLargeMapAvailable(string mapName)
        {
            MapStatusEntry entry = GetMap(mapName);

            return entry != null && entry.HasLargeMap;
        }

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

        public MapStatusEntry[] GetAvailableMaps()
        {
            return FilterEntries(
                delegate(MapStatusEntry entry)
                {
                    return entry.HasAnyMap;
                });
        }

        public MapStatusEntry[] GetMissingMaps()
        {
            return FilterEntries(
                delegate(MapStatusEntry entry)
                {
                    return entry.HasMissingFiles;
                });
        }

        public MapStatusEntry[] GetUnsupportedMaps()
        {
            return FilterEntries(
                delegate(MapStatusEntry entry)
                {
                    return entry.IsUnsupported;
                });
        }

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

        public void Clear()
        {
            _mapInfo = null;
            _entries.Clear();
        }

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

        public void ExportInformation(
            string filePath)
        {
            File.WriteAllText(
                filePath,
                GetDetailedInformation(),
                Encoding.UTF8);
        }

        public override string ToString()
        {
            return GetInformation();
        }
    }
}
