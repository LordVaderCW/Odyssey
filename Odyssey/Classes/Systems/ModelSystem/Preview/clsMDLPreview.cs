using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;

using Odyssey.Classes.Global.Shared;
using Odyssey.Classes.Systems.FileFormats;

namespace Odyssey.Classes.Systems.ModelSystem.Preview
{
    public sealed class clsMDLPreview : IDisposable
    {
        public const int ResourceType2DA = 2017;
        public const int ResourceTypeSSF = 2060;

        public const int KotorVersion = 0;
        public const int Kotor2Version = 1;

        private static readonly string[] SoundLabels =
        {
            "Battlecry 1",
            "Battlecry 2",
            "Battlecry 3",
            "Battlecry 4",
            "Battlecry 5",
            "Battlecry 6",

            "Select 1",
            "Select 2",
            "Select 3",

            "Attack grunt 1",
            "Attack grunt 2",
            "Attack grunt 3",

            "Pain grunt 1",
            "Pain grunt 2",

            "Low health",
            "Dead",
            "Critical hit",
            "Target immune",

            "Lay mine",
            "Disarm mine",
            "Begin stealth",
            "Begin search",
            "Begin unlock",
            "Unlock failed",
            "Unlock success",
            "Separated from party",
            "Rejoined party",
            "Poisoned"
        };

        private readonly Dictionary<string, cls2DA>
            _audioTables;

        private readonly List<ModelAudioGroup>
            _audioGroups;

        private readonly List<ModelAudioEvent>
            _audioEvents;

        private IModelPreviewController
            _previewController;

        private IModelPreviewSoundPlayer
            _soundPlayer;

        private Func<string, int, byte[]>
            _audioReader;

        private Func<string, byte[]>
            _soundsetReader;

        private Func<int, string>
            _tlkStringReader;

        private Func<int, string>
            _tlkSoundReader;

        private string _modelDirectory;
        private string _modelName;
        private string _status;

        private int _soundGame;

        private int _selectedGroupIndex;
        private int _selectedSoundIndex;

        private ModelAudioCategory _audioCategory;

        private bool _soundPaused;
        private bool _soundPlaying;
        private bool _soundWithClip;
        private bool _soundLoop;

        private bool _isLoading;
        private bool _hasModel;
        private bool _disposed;
        private bool _ownsSoundPlayer;

        private Task _closeTask;

        public event Action<bool> SendToMax;

        public event EventHandler StatusChanged;
        public event EventHandler AudioCategoryChanged;
        public event EventHandler AudioGroupsChanged;
        public event EventHandler AudioSelectionChanged;
        public event EventHandler SoundPlaybackChanged;
        public event EventHandler ModelChanged;
        public event EventHandler LoadingChanged;

        public clsMDLPreview()
        {
            _audioTables =
                new Dictionary<string, cls2DA>(
                    StringComparer.OrdinalIgnoreCase);

            _audioGroups =
                new List<ModelAudioGroup>();

            _audioEvents =
                new List<ModelAudioEvent>();

            _modelDirectory = String.Empty;
            _modelName = String.Empty;
            _status = String.Empty;

            _selectedGroupIndex = -1;
            _selectedSoundIndex = -1;

            _soundGame = KotorVersion;

            _audioCategory =
                ModelAudioCategory.CreatureSoundsets;
        }

        public clsMDLPreview(
            string directory,
            string modelName)
            : this()
        {
            ReplaceModel(directory, modelName);
        }

        public clsMDLPreview(
            IModelPreviewController controller)
            : this()
        {
            SetPreviewController(controller);
        }

        public clsMDLPreview(
            string directory,
            string modelName,
            IModelPreviewController controller)
            : this(controller)
        {
            ReplaceModel(directory, modelName);
        }

        public string ModelDirectory
        {
            get { return _modelDirectory; }
        }

        public string ModelName
        {
            get { return _modelName; }
        }

        public string Status
        {
            get { return _status; }
        }

        public bool HasModel
        {
            get { return _hasModel; }
        }

        public bool IsLoading
        {
            get { return _isLoading; }
        }

        public bool IsDisposed
        {
            get { return _disposed; }
        }

        public bool IsClosing
        {
            get
            {
                return _closeTask != null &&
                    !_closeTask.IsCompleted;
            }
        }

        public bool IsCloseReady
        {
            get
            {
                return _closeTask != null &&
                    _closeTask.Status ==
                    TaskStatus.RanToCompletion;
            }
        }

        public bool HasPreviewController
        {
            get { return _previewController != null; }
        }

        public bool HasSoundPlayer
        {
            get { return _soundPlayer != null; }
        }

        public bool HasAudioReader
        {
            get { return _audioReader != null; }
        }

        public bool CanSendToMax
        {
            get
            {
                return !_disposed &&
                    _closeTask == null &&
                    !_isLoading &&
                    _hasModel &&
                    SendToMax != null;
            }
        }

        public bool IsAudioEnabled
        {
            get
            {
                return !_disposed &&
                    _closeTask == null &&
                    !_isLoading;
            }
        }

        public int KotorVersionIndex
        {
            get { return _soundGame; }
        }

        public bool IsKotor1
        {
            get { return _soundGame == KotorVersion; }
        }

        public bool IsKotor2
        {
            get { return _soundGame == Kotor2Version; }
        }

        public ModelAudioCategory AudioCategory
        {
            get { return _audioCategory; }

            set { SelectAudioCategory(value); }
        }

        public bool SoundWithClip
        {
            get { return _soundWithClip; }

            set
            {
                EnsureUsable();

                StopPreviewSound();

                _soundWithClip = value;

                if (value)
                {
                    _soundLoop = false;
                }
            }
        }

        public bool SoundLoop
        {
            get { return _soundLoop; }

            set
            {
                EnsureUsable();

                StopPreviewSound();

                _soundLoop =
                    !_soundWithClip && value;
            }
        }

        public bool CanLoopSound
        {
            get { return !_soundWithClip; }
        }

        public bool IsSoundPlaying
        {
            get
            {
                return _soundPlaying && !_soundPaused;
            }
        }

        public bool IsSoundPaused
        {
            get { return _soundPaused; }
        }

        public int AudioGroupCount
        {
            get { return _audioGroups.Count; }
        }

        public int AudioEventCount
        {
            get { return _audioEvents.Count; }
        }

        public int CachedAudioTableCount
        {
            get { return _audioTables.Count; }
        }

        public int SelectedGroupIndex
        {
            get { return _selectedGroupIndex; }

            set { SelectAudioGroup(value); }
        }

        public int SelectedSoundIndex
        {
            get { return _selectedSoundIndex; }

            set { SelectAudioEvent(value); }
        }

        public ModelAudioGroup SelectedAudioGroup
        {
            get
            {
                if (_selectedGroupIndex < 0 ||
                    _selectedGroupIndex >=
                    _audioGroups.Count)
                {
                    return null;
                }

                return _audioGroups[_selectedGroupIndex];
            }
        }

        public ModelAudioEvent SelectedAudioEvent
        {
            get
            {
                if (_selectedSoundIndex < 0 ||
                    _selectedSoundIndex >=
                    _audioEvents.Count)
                {
                    return null;
                }

                return _audioEvents[_selectedSoundIndex];
            }
        }

        public bool CanPlaySound
        {
            get
            {
                ModelAudioEvent item =
                    SelectedAudioEvent;

                return IsAudioEnabled &&
                    _soundPlayer != null &&
                    item != null &&
                    item.IsAvailable;
            }
        }

        private void EnsureUsable()
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(
                    "clsMDLPreview");
            }

            if (_closeTask != null)
            {
                throw new InvalidOperationException(
                    "The preview is closing or closed.");
            }
        }

        private static void ValidateGame(int game)
        {
            if (game != KotorVersion &&
                game != Kotor2Version)
            {
                throw new ArgumentOutOfRangeException(
                    "game");
            }
        }

        private void RaiseEvent(EventHandler handler)
        {
            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        private void SetStatus(string status)
        {
            _status = status ?? String.Empty;

            RaiseEvent(StatusChanged);
        }

        public void SetPreviewController(
            IModelPreviewController controller)
        {
            EnsureUsable();

            if (_previewController != null)
            {
                _previewController.PlaybackChanged -=
                    HandleAnimationPlaybackChanged;
            }

            _previewController = controller;

            if (_previewController != null)
            {
                _previewController.PlaybackChanged +=
                    HandleAnimationPlaybackChanged;
            }
        }

        public void SetSoundPlayer(
            IModelPreviewSoundPlayer player)
        {
            SetSoundPlayer(player, false);
        }

        public void SetSoundPlayer(
            IModelPreviewSoundPlayer player,
            bool ownsPlayer)
        {
            EnsureUsable();

            StopPreviewSound();

            if (_soundPlayer != null &&
                _ownsSoundPlayer &&
                !Object.ReferenceEquals(
                    _soundPlayer, player))
            {
                _soundPlayer.Dispose();
            }

            _soundPlayer = player;
            _ownsSoundPlayer = ownsPlayer;
        }

        public void ConfigureTalkTableReaders(
            Func<int, string> stringReader,
            Func<int, string> soundReader)
        {
            EnsureUsable();

            _tlkStringReader = stringReader;
            _tlkSoundReader = soundReader;
        }

        public static bool IsValidAudioName(
            string value)
        {
            return value != null &&
                Regex.IsMatch(
                    value,
                    @"\A[a-zA-Z0-9_-]{1,64}\z");
        }

        public static string[] GetSoundsetLabels()
        {
            return (string[])SoundLabels.Clone();
        }

        private cls2DA AudioTable(string name)
        {
            cls2DA table;

            if (_audioTables.TryGetValue(
                name, out table))
            {
                return table;
            }

            if (_audioReader == null)
            {
                return null;
            }

            byte[] bytes = _audioReader(
                name,
                ResourceType2DA);

            table = bytes == null
                ? null
                : new cls2DA(bytes);

            _audioTables.Add(name, table);

            return table;
        }

        private static string FindColumn(
            cls2DA table,
            string column)
        {
            if (table == null)
            {
                return null;
            }

            return Array.Find(
                table.ColNames,
                delegate(string name)
                {
                    return String.Equals(
                        name,
                        column,
                        StringComparison.OrdinalIgnoreCase);
                });
        }

        private static string Cell(
            cls2DA table,
            int row,
            string column)
        {
            if (table == null ||
                row < 0 ||
                row >= table.RowCount)
            {
                return String.Empty;
            }

            string actualColumn =
                FindColumn(table, column);

            if (actualColumn == null)
            {
                return String.Empty;
            }

            return table.GetIndiceData(
                row,
                actualColumn) ?? String.Empty;
        }

        private bool ModelMatches(
            cls2DA table,
            int row,
            string column)
        {
            return !String.IsNullOrEmpty(_modelName) &&
                String.Equals(
                    Cell(table, row, column),
                    _modelName,
                    StringComparison.OrdinalIgnoreCase);
        }

        public static string GetAudioEventLabel(
            string column)
        {
            if (String.IsNullOrEmpty(column))
            {
                return String.Empty;
            }

            switch (column.ToLowerInvariant())
            {
                case "opened":
                    return "Open";

                case "closed":
                    return "Close";

                case "destroyed":
                    return "Destroy";

                case "used":
                    return "Use";

                case "locked":
                    return "Locked";

                case "inventorysound":
                    return "Inventory";

                case "powerupsnd":
                    return "Power up";

                case "powerdownsnd":
                    return "Power down";

                case "poweredsnd":
                    return "Powered loop";

                case "resource":
                case "soundresref":
                    return "Sound";

                default:
                    return CultureInfo.InvariantCulture
                        .TextInfo.ToTitleCase(
                            Regex.Replace(
                                column,
                                "([a-z])([0-9])",
                                "$1 $2"));
            }
        }

        private void AddAudioColumns(
            List<ModelAudioEvent> sounds,
            cls2DA table,
            int row,
            IEnumerable<string> columns,
            string prefix)
        {
            foreach (string column in columns)
            {
                string name = Cell(
                    table,
                    row,
                    column);

                sounds.Add(
                    new ModelAudioEvent(
                        prefix +
                        GetAudioEventLabel(column),
                        IsValidAudioName(name)
                            ? name
                            : String.Empty));
            }
        }

        private void AddLinkedSounds(
            List<ModelAudioEvent> sounds,
            string tableName,
            string rowLabel,
            IEnumerable<string> columns,
            string prefix)
        {
            if (String.IsNullOrEmpty(rowLabel) ||
                rowLabel == "****")
            {
                return;
            }

            cls2DA table = AudioTable(tableName);

            if (table == null)
            {
                return;
            }

            int row = Array.IndexOf(
                table.RowLabels,
                rowLabel);

            if (row >= 0)
            {
                AddAudioColumns(
                    sounds,
                    table,
                    row,
                    columns,
                    prefix);
            }
        }

        public void ClearAudioTableCache()
        {
            EnsureUsable();

            _audioTables.Clear();
        }

        public void ConfigureAudio(
            int game,
            string modelName,
            Func<string, int, byte[]> reader)
        {
            EnsureUsable();
            ValidateGame(game);

            if (reader == null)
            {
                throw new ArgumentNullException("reader");
            }

            StopPreviewSound();

            _audioReader = reader;

            _soundsetReader =
                delegate(string name)
                {
                    return reader(
                        name,
                        ResourceTypeSSF);
                };

            _modelName =
                modelName ?? String.Empty;

            _soundGame = game;

            _audioTables.Clear();

            _soundWithClip = false;
            _soundLoop = false;

            _audioCategory =
                DetectAudioCategory();

            LoadAudioCategory();
        }

        public void ConfigureAudio(
            int game,
            string modelName,
            Func<string, int, byte[]> reader,
            Func<int, string> tlkStringReader,
            Func<int, string> tlkSoundReader)
        {
            ConfigureTalkTableReaders(
                tlkStringReader,
                tlkSoundReader);

            ConfigureAudio(
                game,
                modelName,
                reader);
        }

        public ModelAudioCategory DetectAudioCategory()
        {
            string[][] mappings =
            {
                new string[]
                {
                    "genericdoors", "modelname", "1"
                },

                new string[]
                {
                    "placeables", "modelname", "2"
                },

                new string[]
                {
                    "baseitems", "defaultmodel", "3"
                }
            };

            foreach (string[] mapping in mappings)
            {
                cls2DA table;

                try
                {
                    table = AudioTable(mapping[0]);
                }
                catch (IOException)
                {
                    continue;
                }

                if (table == null)
                {
                    continue;
                }

                for (int row = 0;
                    row < table.RowCount;
                    row++)
                {
                    if (ModelMatches(
                        table,
                        row,
                        mapping[1]))
                    {
                        return (ModelAudioCategory)
                            Int32.Parse(
                                mapping[2],
                                CultureInfo.InvariantCulture);
                    }
                }
            }

            return ModelAudioCategory.CreatureSoundsets;
        }

        public void SelectAudioCategory(
            ModelAudioCategory category)
        {
            EnsureUsable();

            if (!Enum.IsDefined(
                typeof(ModelAudioCategory),
                category))
            {
                throw new ArgumentOutOfRangeException(
                    "category");
            }

            _audioCategory = category;

            LoadAudioCategory();
        }

        private void ClearAudioSelection()
        {
            _audioGroups.Clear();
            _audioEvents.Clear();

            _selectedGroupIndex = -1;
            _selectedSoundIndex = -1;
        }

        public void LoadAudioCategory()
        {
            EnsureUsable();

            StopPreviewSound();

            ClearAudioSelection();

            _soundWithClip = false;
            _soundLoop = false;

            if (_audioReader == null)
            {
                SetStatus(
                    "No audio resource reader is configured.");

                RaiseEvent(AudioCategoryChanged);
                RaiseEvent(AudioGroupsChanged);
                RaiseEvent(AudioSelectionChanged);

                return;
            }

            try
            {
                switch (_audioCategory)
                {
                    case ModelAudioCategory.CreatureSoundsets:

                        LoadSoundsetGroups(
                            _audioReader(
                                "soundset",
                                ResourceType2DA));

                        break;

                    case ModelAudioCategory.Doors:

                        LoadObjectAudioGroups(
                            "genericdoors");

                        break;

                    case ModelAudioCategory.Placeables:

                        LoadObjectAudioGroups(
                            "placeables");

                        break;

                    case ModelAudioCategory.ItemsAndWeapons:

                        LoadItemAudioGroups();

                        break;

                    case ModelAudioCategory.AmbientAudio:

                        AddTableGroups(
                            "ambientsound",
                            new string[] { "resource" });

                        AddTableGroups(
                            "ambientmusic",
                            new string[]
                            {
                                "resource",
                                "stinger1",
                                "stinger2",
                                "stinger3"
                            });

                        break;

                    case ModelAudioCategory.GuiSounds:

                        AddTableGroups(
                            "guisounds",
                            new string[] { "soundresref" });

                        break;
                }

                SelectSuggestedAudioGroup();

                if (_audioGroups.Count == 0)
                {
                    SetStatus(
                        "No audio definitions are available.");
                }
                else if (_selectedGroupIndex < 0)
                {
                    SetStatus(
                        "Choose an audio definition and event.");
                }
            }
            catch (Exception exception)
            {
                SetStatus(
                    "Audio definitions unavailable: " +
                    exception.Message);
            }

            RaiseEvent(AudioCategoryChanged);
            RaiseEvent(AudioGroupsChanged);
            RaiseEvent(AudioSelectionChanged);
        }

        private void LoadObjectAudioGroups(
            string tableName)
        {
            string[] columns =
            {
                "opened",
                "closed",
                "destroyed",
                "used",
                "locked"
            };

            cls2DA table = AudioTable(tableName);

            if (table != null)
            {
                for (int row = 0;
                    row < table.RowCount;
                    row++)
                {
                    List<ModelAudioEvent> sounds =
                        new List<ModelAudioEvent>();

                    AddLinkedSounds(
                        sounds,
                        "placeableobjsnds",
                        Cell(table, row, "soundapptype"),
                        columns,
                        String.Empty);

                    _audioGroups.Add(
                        new ModelAudioGroup(
                            Cell(table, row, "label"),
                            Cell(table, row, "modelname"),
                            ModelMatches(
                                table,
                                row,
                                "modelname"),
                            false,
                            sounds));
                }
            }

            AddTableGroups(
                "placeableobjsnds",
                columns);
        }

        private void LoadItemAudioGroups()
        {
            cls2DA table = AudioTable("baseitems");

            cls2DA weapons =
                AudioTable("weaponsounds");

            List<string> weaponColumns =
                new List<string>();

            if (weapons != null)
            {
                foreach (string column in weapons.ColNames)
                {
                    if (!String.Equals(
                            column,
                            "label",
                            StringComparison.OrdinalIgnoreCase) &&
                        !String.Equals(
                            column,
                            "pitchoffset",
                            StringComparison.OrdinalIgnoreCase))
                    {
                        weaponColumns.Add(column);
                    }
                }
            }

            if (table != null)
            {
                for (int row = 0;
                    row < table.RowCount;
                    row++)
                {
                    List<ModelAudioEvent> sounds =
                        new List<ModelAudioEvent>();

                    AddLinkedSounds(
                        sounds,
                        "inventorysnds",
                        Cell(table, row, "invsoundtype"),
                        new string[] { "inventorysound" },
                        String.Empty);

                    AddLinkedSounds(
                        sounds,
                        "weaponsounds",
                        Cell(table, row, "weaponmattype"),
                        weaponColumns,
                        "Impact / ");

                    AddAudioColumns(
                        sounds,
                        table,
                        row,
                        new string[]
                        {
                            "powerupsnd",
                            "powerdownsnd",
                            "poweredsnd"
                        },
                        String.Empty);

                    _audioGroups.Add(
                        new ModelAudioGroup(
                            Cell(table, row, "label"),
                            String.Empty,
                            ModelMatches(
                                table,
                                row,
                                "defaultmodel"),
                            false,
                            sounds));
                }
            }

            AddTableGroups(
                "inventorysnds",
                new string[] { "inventorysound" });

            AddTableGroups(
                "weaponsounds",
                weaponColumns);
        }

        private void AddTableGroups(
            string tableName,
            IEnumerable<string> columns)
        {
            cls2DA table = AudioTable(tableName);

            if (table == null)
            {
                return;
            }

            for (int row = 0;
                row < table.RowCount;
                row++)
            {
                List<ModelAudioEvent> sounds =
                    new List<ModelAudioEvent>();

                AddAudioColumns(
                    sounds,
                    table,
                    row,
                    columns,
                    String.Empty);

                string label = Cell(
                    table,
                    row,
                    "label");

                int strRef;

                if (_tlkStringReader != null &&
                    Int32.TryParse(
                        Cell(table, row, "description"),
                        out strRef) &&
                    strRef >= 0)
                {
                    try
                    {
                        string localized =
                            _tlkStringReader(strRef);

                        if (!String.IsNullOrEmpty(localized))
                        {
                            label = localized;
                        }
                    }
                    catch (Exception)
                    {
                        // Retain the resource label.
                    }
                }

                if (String.IsNullOrEmpty(label) ||
                    label == "****")
                {
                    label = Cell(
                        table,
                        row,
                        "resource");
                }

                if (String.IsNullOrEmpty(label) ||
                    label == "****")
                {
                    label = tableName + " " + row;
                }

                _audioGroups.Add(
                    new ModelAudioGroup(
                        label.Replace("_", " "),
                        String.Empty,
                        false,
                        false,
                        sounds));
            }
        }

        public void ConfigureSoundsets(
            int game,
            string modelName,
            byte[] tableBytes,
            Func<string, byte[]> reader)
        {
            EnsureUsable();
            ValidateGame(game);

            if (reader == null)
            {
                throw new ArgumentNullException("reader");
            }

            StopPreviewSound();

            ClearAudioSelection();

            _soundGame = game;

            _modelName =
                modelName ?? String.Empty;

            _soundsetReader = reader;

            _audioCategory =
                ModelAudioCategory.CreatureSoundsets;

            _soundWithClip = false;
            _soundLoop = false;

            LoadSoundsetGroups(tableBytes);

            SelectSuggestedAudioGroup();

            if (_selectedGroupIndex < 0)
            {
                SetStatus(
                    "Choose a creature soundset and event.");
            }

            RaiseEvent(AudioCategoryChanged);
            RaiseEvent(AudioGroupsChanged);
            RaiseEvent(AudioSelectionChanged);
        }

        private void LoadSoundsetGroups(
            byte[] tableBytes)
        {
            if (tableBytes == null)
            {
                throw new InvalidDataException(
                    "soundset.2da is unavailable.");
            }

            cls2DA table = new cls2DA(tableBytes);

            if (FindColumn(table, "resref") == null)
            {
                throw new InvalidDataException(
                    "soundset.2da has no resref column.");
            }

            for (int row = 0;
                row < table.RowCount;
                row++)
            {
                string name = Cell(
                    table,
                    row,
                    "resref");

                if (!IsValidAudioName(name))
                {
                    continue;
                }

                string label = Cell(
                    table,
                    row,
                    "label");

                if (String.IsNullOrEmpty(label) ||
                    label == "****")
                {
                    label = name;
                }

                bool suggested = String.Equals(
                    name,
                    _modelName,
                    StringComparison.OrdinalIgnoreCase);

                _audioGroups.Add(
                    new ModelAudioGroup(
                        label,
                        name,
                        suggested,
                        true,
                        null));
            }
        }

        public int FindSuggestedAudioGroup()
        {
            int match = -1;

            for (int index = 0;
                index < _audioGroups.Count;
                index++)
            {
                if (!_audioGroups[index].Suggested)
                {
                    continue;
                }

                if (match >= 0)
                {
                    return -1;
                }

                match = index;
            }

            return match;
        }

        public bool SelectSuggestedAudioGroup()
        {
            int index = FindSuggestedAudioGroup();

            if (index < 0)
            {
                return false;
            }

            SelectAudioGroup(index);

            return true;
        }

        public ModelAudioGroup[] GetAudioGroups()
        {
            return _audioGroups.ToArray();
        }

        public ModelAudioEvent[] GetAudioEvents()
        {
            return _audioEvents.ToArray();
        }

        public ModelAudioGroup[] SearchAudioGroups(
            string search)
        {
            search = search ?? String.Empty;

            return _audioGroups.FindAll(
                delegate(ModelAudioGroup group)
                {
                    return group.Name.IndexOf(
                        search,
                        StringComparison.OrdinalIgnoreCase)
                        >= 0 ||
                        group.ResRef.IndexOf(
                            search,
                            StringComparison.OrdinalIgnoreCase)
                        >= 0;
                }).ToArray();
        }

        public ModelAudioEvent[] GetAvailableAudioEvents()
        {
            return _audioEvents.FindAll(
                delegate(ModelAudioEvent item)
                {
                    return item.IsAvailable;
                }).ToArray();
        }

        public void SelectAudioGroup(int index)
        {
            EnsureUsable();

            if (index < -1 ||
                index >= _audioGroups.Count)
            {
                throw new ArgumentOutOfRangeException(
                    "index");
            }

            StopPreviewSound();

            _selectedGroupIndex = index;
            _selectedSoundIndex = -1;

            _audioEvents.Clear();

            ModelAudioGroup group =
                SelectedAudioGroup;

            if (group != null)
            {
                try
                {
                    if (group.IsSoundset)
                    {
                        LoadSelectedSoundset(group);
                    }
                    else
                    {
                        _audioEvents.AddRange(
                            group.Sounds);
                    }

                    SetStatus(
                        _audioEvents.Count == 0
                            ? "No sound mapping is defined."
                            : "Choose a sound event.");
                }
                catch (Exception exception)
                {
                    _audioEvents.Clear();

                    SetStatus(
                        "Soundset unavailable: " +
                        exception.Message);
                }
            }

            RaiseEvent(AudioSelectionChanged);
        }

        public bool SelectAudioGroup(string resRef)
        {
            int index = _audioGroups.FindIndex(
                delegate(ModelAudioGroup group)
                {
                    return String.Equals(
                        group.ResRef,
                        resRef,
                        StringComparison.OrdinalIgnoreCase);
                });

            if (index < 0)
            {
                return false;
            }

            SelectAudioGroup(index);

            return true;
        }

        private void LoadSelectedSoundset(
            ModelAudioGroup group)
        {
            if (_soundsetReader == null)
            {
                throw new InvalidOperationException(
                    "No SSF resource reader is configured.");
            }

            if (_tlkSoundReader == null)
            {
                throw new InvalidOperationException(
                    "No TLK sound reader is configured.");
            }

            byte[] bytes =
                _soundsetReader(group.ResRef);

            if (bytes == null)
            {
                throw new FileNotFoundException(
                    "Soundset resource not found.",
                    group.ResRef);
            }

            _audioEvents.AddRange(
                ReadSoundsetEvents(
                    bytes,
                    _tlkSoundReader));
        }

        public static ModelAudioEvent[] ReadSoundsetEvents(
            byte[] bytes,
            Func<int, string> soundReader)
        {
            if (bytes == null)
            {
                throw new ArgumentNullException("bytes");
            }

            if (soundReader == null)
            {
                throw new ArgumentNullException(
                    "soundReader");
            }

            List<ModelAudioEvent> result =
                new List<ModelAudioEvent>();

            using (MemoryStream stream =
                new MemoryStream(bytes, false))
            using (BinaryReader reader =
                new BinaryReader(stream))
            {
                if (bytes.Length < 12 ||
                    Encoding.ASCII.GetString(
                        reader.ReadBytes(8)) != "SSF V1.1")
                {
                    throw new InvalidDataException(
                        "Invalid SSF header.");
                }

                long offset = reader.ReadUInt32();

                if (offset < 12 ||
                    offset + SoundLabels.Length * 4L >
                    stream.Length)
                {
                    throw new InvalidDataException(
                        "Truncated SSF sound table.");
                }

                stream.Position = offset;

                for (int slot = 0;
                    slot < SoundLabels.Length;
                    slot++)
                {
                    int strRef = reader.ReadInt32();

                    string resRef = strRef < 0
                        ? String.Empty
                        : soundReader(strRef);

                    if (!IsValidAudioName(resRef))
                    {
                        resRef = String.Empty;
                    }

                    result.Add(
                        new ModelAudioEvent(
                            SoundLabels[slot],
                            resRef));
                }
            }

            return result.ToArray();
        }

        public void SelectAudioEvent(int index)
        {
            EnsureUsable();

            if (index < -1 ||
                index >= _audioEvents.Count)
            {
                throw new ArgumentOutOfRangeException(
                    "index");
            }

            StopPreviewSound();

            _selectedSoundIndex = index;

            RaiseEvent(AudioSelectionChanged);
        }

        public bool SelectAudioEvent(string label)
        {
            int index = _audioEvents.FindIndex(
                delegate(ModelAudioEvent item)
                {
                    return String.Equals(
                        item.Label,
                        label,
                        StringComparison.OrdinalIgnoreCase);
                });

            if (index < 0)
            {
                return false;
            }

            SelectAudioEvent(index);

            return true;
        }

        public bool PlayPreviewSound()
        {
            EnsureUsable();

            StopPreviewSound();

            if (!CanPlaySound)
            {
                return false;
            }

            ModelAudioEvent item =
                SelectedAudioEvent;

            try
            {
                _soundPlaying =
                    _soundPlayer.PlayResRef(
                        item.ResRef,
                        _soundGame,
                        _soundLoop && !_soundWithClip);

                _soundPaused = false;

                SetStatus(
                    _soundPlaying
                        ? "Playing " + item.Label +
                            ": " + item.ResRef
                        : "Audio missing or unsupported: " +
                            item.ResRef);

                RaiseEvent(SoundPlaybackChanged);

                return _soundPlaying;
            }
            catch (Exception exception)
            {
                StopPreviewSound();

                SetStatus(
                    "Audio unavailable: " +
                    exception.Message);

                return false;
            }
        }

        public void StopPreviewSound()
        {
            _soundPaused = false;
            _soundPlaying = false;

            if (_soundPlayer != null)
            {
                _soundPlayer.StopSound();
            }

            RaiseEvent(SoundPlaybackChanged);
        }

        public void PausePreviewSound()
        {
            EnsureUsable();

            if (_soundPlayer == null ||
                !_soundPlaying ||
                _soundPaused)
            {
                return;
            }

            _soundPlayer.PauseSound(true);

            _soundPaused = true;

            RaiseEvent(SoundPlaybackChanged);
        }

        public void ResumePreviewSound()
        {
            EnsureUsable();

            if (_soundPlayer == null ||
                !_soundPaused)
            {
                return;
            }

            _soundPlayer.PauseSound(false);

            _soundPaused = false;

            RaiseEvent(SoundPlaybackChanged);
        }

        public void NotifySoundFinished()
        {
            _soundPlaying = false;
            _soundPaused = false;

            RaiseEvent(SoundPlaybackChanged);
        }

        public void HandleAnimationPlaybackChanged(
            string reason,
            bool playing)
        {
            if (!_soundWithClip ||
                !IsAudioEnabled)
            {
                return;
            }

            switch (reason)
            {
                case "stop":
                case "finished":
                case "seek":

                    StopPreviewSound();

                    break;

                case "select":
                case "loop":

                    PlayPreviewSound();

                    break;

                case "toggle":

                    if (!playing)
                    {
                        PausePreviewSound();
                    }
                    else if (_soundPaused)
                    {
                        ResumePreviewSound();
                    }
                    else
                    {
                        PlayPreviewSound();
                    }

                    break;
            }
        }

        public void RequestSendToMax(
            bool includeAnimations)
        {
            EnsureUsable();

            if (!CanSendToMax)
            {
                throw new InvalidOperationException(
                    "The model cannot be sent to 3ds Max.");
            }

            Action<bool> handler = SendToMax;

            if (handler != null)
            {
                handler(includeAnimations);
            }
        }

        public void ShowLoading(string modelName)
        {
            EnsureUsable();

            StopPreviewSound();

            _isLoading = true;

            SetStatus("Loading " + modelName + "...");

            if (_previewController != null)
            {
                _previewController.ShowLoading(
                    modelName);
            }

            RaiseEvent(LoadingChanged);
        }

        public void ShowLoadError(string message)
        {
            EnsureUsable();

            StopPreviewSound();

            _isLoading = false;
            _hasModel = false;

            SetStatus(message);

            if (_previewController != null)
            {
                _previewController.ShowLoadError(
                    message);
            }

            RaiseEvent(LoadingChanged);
        }

        public void CancelLoading()
        {
            EnsureUsable();

            _isLoading = false;

            if (_previewController != null)
            {
                _previewController.CancelLoading();
            }

            SetStatus("Model loading cancelled.");

            RaiseEvent(LoadingChanged);
        }

        public void ReplaceModel(
            string directory,
            string modelName)
        {
            EnsureUsable();

            if (String.IsNullOrWhiteSpace(directory))
            {
                throw new ArgumentException(
                    "A model directory is required.",
                    "directory");
            }

            if (String.IsNullOrWhiteSpace(modelName))
            {
                throw new ArgumentException(
                    "A model name is required.",
                    "modelName");
            }

            StopPreviewSound();

            _modelDirectory =
                Path.GetFullPath(directory);

            _modelName = modelName.Trim();

            _isLoading = false;
            _hasModel = false;

            ClearAudioSelection();

            if (_previewController != null)
            {
                _previewController.ReplaceModel(
                    _modelDirectory,
                    _modelName);
            }

            SetStatus(
                "Model configured: " + _modelName);

            RaiseEvent(ModelChanged);
            RaiseEvent(LoadingChanged);
            RaiseEvent(AudioGroupsChanged);
            RaiseEvent(AudioSelectionChanged);
        }

        public void NotifyModelLoaded()
        {
            EnsureUsable();

            _hasModel = true;
            _isLoading = false;

            SetStatus(
                "Model loaded: " + _modelName);

            RaiseEvent(ModelChanged);
            RaiseEvent(LoadingChanged);
        }

        public Task PrepareForCloseAsync()
        {
            if (_closeTask != null)
            {
                return _closeTask;
            }

            if (_disposed)
            {
                return CreateCompletedTask();
            }

            TaskCompletionSource<object> completion =
                new TaskCompletionSource<object>();

            _closeTask = completion.Task;

            try
            {
                StopPreviewSound();

                Task controllerTask =
                    _previewController == null
                        ? CreateCompletedTask()
                        : _previewController.PrepareCloseAsync();

                if (controllerTask == null)
                {
                    throw new InvalidOperationException(
                        "The controller returned no close task.");
                }

                controllerTask.ContinueWith(
                    delegate(Task task)
                    {
                        if (task.IsCanceled)
                        {
                            completion.TrySetCanceled();
                        }
                        else if (task.IsFaulted)
                        {
                            completion.TrySetException(
                                task.Exception.InnerExceptions);
                        }
                        else
                        {
                            completion.TrySetResult(null);
                        }
                    },
                    TaskScheduler.Default);
            }
            catch (Exception exception)
            {
                completion.TrySetException(exception);
            }

            return _closeTask;
        }

        private static Task CreateCompletedTask()
        {
            TaskCompletionSource<object> completion =
                new TaskCompletionSource<object>();

            completion.SetResult(null);

            return completion.Task;
        }

        public string GetInformation()
        {
            StringBuilder builder =
                new StringBuilder();

            builder.AppendLine(
                "Model Preview");

            builder.AppendLine(
                "Model: " + ModelName);

            builder.AppendLine(
                "Directory: " + ModelDirectory);

            builder.AppendLine(
                "Game: " +
                (IsKotor1 ? "KOTOR" : "KOTOR II"));

            builder.AppendLine(
                "Audio category: " + AudioCategory);

            builder.AppendLine(
                "Audio groups: " + AudioGroupCount);

            builder.AppendLine(
                "Audio events: " + AudioEventCount);

            builder.AppendLine(
                "Cached tables: " +
                CachedAudioTableCount);

            builder.AppendLine(
                "Model loaded: " + HasModel);

            builder.AppendLine(
                "Loading: " + IsLoading);

            builder.AppendLine(
                "Playing sound: " + IsSoundPlaying);

            builder.AppendLine(
                "Sound paused: " + IsSoundPaused);

            builder.AppendLine(
                "Sound linked to clip: " + SoundWithClip);

            builder.AppendLine(
                "Loop sound: " + SoundLoop);

            builder.AppendLine(
                "Status: " + Status);

            return builder.ToString();
        }

        public override string ToString()
        {
            return GetInformation();
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            if (_previewController != null &&
                !IsCloseReady)
            {
                throw new InvalidOperationException(
                    "Complete PrepareForCloseAsync before " +
                    "disposing the model preview.");
            }

            try
            {
                StopPreviewSound();
            }
            finally
            {
                if (_previewController != null)
                {
                    _previewController.PlaybackChanged -=
                        HandleAnimationPlaybackChanged;
                }

                try
                {
                    if (_soundPlayer != null &&
                        _ownsSoundPlayer)
                    {
                        _soundPlayer.Dispose();
                    }
                }
                finally
                {
                    _previewController = null;
                    _soundPlayer = null;

                    _audioReader = null;
                    _soundsetReader = null;

                    _tlkStringReader = null;
                    _tlkSoundReader = null;

                    _audioTables.Clear();
                    _audioGroups.Clear();
                    _audioEvents.Clear();

                    _disposed = true;
                }
            }
        }
    }
}