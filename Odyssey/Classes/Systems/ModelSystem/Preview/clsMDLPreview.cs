// Odyssey SDK: clsMDLPreview.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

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
    /// <summary>Provides mdl preview functionality in the Odyssey.Classes.Systems.ModelSystem.Preview namespace.</summary>
    public sealed class clsMDLPreview : IDisposable
    {
        /// <summary>Stores the resource type2 da.</summary>
        public const int ResourceType2DA = 2017;
        /// <summary>Stores the resource type ssf.</summary>
        public const int ResourceTypeSSF = 2060;

        /// <summary>Stores the kotor version.</summary>
        public const int KotorVersion = 0;
        /// <summary>Stores the kotor2 version.</summary>
        public const int Kotor2Version = 1;

        /// <summary>Stores the sound labels.</summary>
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

        /// <summary>Stores the audio tables.</summary>
        private readonly Dictionary<string, cls2DA>
            _audioTables;

        /// <summary>Stores the audio groups.</summary>
        private readonly List<ModelAudioGroup>
            _audioGroups;

        /// <summary>Stores the audio events.</summary>
        private readonly List<ModelAudioEvent>
            _audioEvents;

        /// <summary>Stores the preview controller.</summary>
        private IModelPreviewController
            _previewController;

        /// <summary>Stores the sound player.</summary>
        private IModelPreviewSoundPlayer
            _soundPlayer;

        /// <summary>Stores the audio reader.</summary>
        private Func<string, int, byte[]>
            _audioReader;

        /// <summary>Stores the soundset reader.</summary>
        private Func<string, byte[]>
            _soundsetReader;

        /// <summary>Stores the tlk string reader.</summary>
        private Func<int, string>
            _tlkStringReader;

        /// <summary>Stores the tlk sound reader.</summary>
        private Func<int, string>
            _tlkSoundReader;

        /// <summary>Stores the model directory.</summary>
        private string _modelDirectory;
        /// <summary>Stores the model name.</summary>
        private string _modelName;
        /// <summary>Stores the status.</summary>
        private string _status;

        /// <summary>Stores the sound game.</summary>
        private int _soundGame;

        /// <summary>Stores the selected group index.</summary>
        private int _selectedGroupIndex;
        /// <summary>Stores the selected sound index.</summary>
        private int _selectedSoundIndex;

        /// <summary>Stores the audio category.</summary>
        private ModelAudioCategory _audioCategory;

        /// <summary>Stores the sound paused.</summary>
        private bool _soundPaused;
        /// <summary>Stores the sound playing.</summary>
        private bool _soundPlaying;
        /// <summary>Stores the sound with clip.</summary>
        private bool _soundWithClip;
        /// <summary>Stores the sound loop.</summary>
        private bool _soundLoop;

        /// <summary>Stores the is loading.</summary>
        private bool _isLoading;
        /// <summary>Stores the has model.</summary>
        private bool _hasModel;
        /// <summary>Stores the disposed.</summary>
        private bool _disposed;
        /// <summary>Stores the owns sound player.</summary>
        private bool _ownsSoundPlayer;

        /// <summary>Stores the close task.</summary>
        private Task _closeTask;

        /// <summary>Notifies subscribers about the send to max.</summary>
        public event Action<bool> SendToMax;

        /// <summary>Notifies subscribers about the status changed.</summary>
        public event EventHandler StatusChanged;
        /// <summary>Notifies subscribers about the audio category changed.</summary>
        public event EventHandler AudioCategoryChanged;
        /// <summary>Notifies subscribers about the audio groups changed.</summary>
        public event EventHandler AudioGroupsChanged;
        /// <summary>Notifies subscribers about the audio selection changed.</summary>
        public event EventHandler AudioSelectionChanged;
        /// <summary>Notifies subscribers about the sound playback changed.</summary>
        public event EventHandler SoundPlaybackChanged;
        /// <summary>Notifies subscribers about the model changed.</summary>
        public event EventHandler ModelChanged;
        /// <summary>Notifies subscribers about the loading changed.</summary>
        public event EventHandler LoadingChanged;

        /// <summary>Initializes a new instance of <c>clsMDLPreview</c>.</summary>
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

        /// <summary>Initializes a new instance of <c>clsMDLPreview</c>.</summary>
        /// <param name="directory">The directory value.</param>
        /// <param name="modelName">The model name value.</param>
        public clsMDLPreview(
            string directory,
            string modelName)
            : this()
        {
            ReplaceModel(directory, modelName);
        }

        /// <summary>Initializes a new instance of <c>clsMDLPreview</c>.</summary>
        /// <param name="controller">The controller value.</param>
        public clsMDLPreview(
            IModelPreviewController controller)
            : this()
        {
            SetPreviewController(controller);
        }

        /// <summary>Initializes a new instance of <c>clsMDLPreview</c>.</summary>
        /// <param name="directory">The directory value.</param>
        /// <param name="modelName">The model name value.</param>
        /// <param name="controller">The controller value.</param>
        public clsMDLPreview(
            string directory,
            string modelName,
            IModelPreviewController controller)
            : this(controller)
        {
            ReplaceModel(directory, modelName);
        }

        /// <summary>Gets the model directory.</summary>
        public string ModelDirectory
        {
            get { return _modelDirectory; }
        }

        /// <summary>Gets the model name.</summary>
        public string ModelName
        {
            get { return _modelName; }
        }

        /// <summary>Gets the status.</summary>
        public string Status
        {
            get { return _status; }
        }

        /// <summary>Gets whether this object has model.</summary>
        public bool HasModel
        {
            get { return _hasModel; }
        }

        /// <summary>Gets whether the loading condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsLoading
        {
            get { return _isLoading; }
        }

        /// <summary>Gets whether the disposed condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsDisposed
        {
            get { return _disposed; }
        }

        /// <summary>Gets whether the closing condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsClosing
        {
            get
            {
                return _closeTask != null &&
                    !_closeTask.IsCompleted;
            }
        }

        /// <summary>Gets whether the close ready condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsCloseReady
        {
            get
            {
                return _closeTask != null &&
                    _closeTask.Status ==
                    TaskStatus.RanToCompletion;
            }
        }

        /// <summary>Gets whether this object has preview controller.</summary>
        public bool HasPreviewController
        {
            get { return _previewController != null; }
        }

        /// <summary>Gets whether this object has sound player.</summary>
        public bool HasSoundPlayer
        {
            get { return _soundPlayer != null; }
        }

        /// <summary>Gets whether this object has audio reader.</summary>
        public bool HasAudioReader
        {
            get { return _audioReader != null; }
        }

        /// <summary>Gets the can send to max.</summary>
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

        /// <summary>Gets whether the audio enabled condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsAudioEnabled
        {
            get
            {
                return !_disposed &&
                    _closeTask == null &&
                    !_isLoading;
            }
        }

        /// <summary>Gets the kotor version index.</summary>
        public int KotorVersionIndex
        {
            get { return _soundGame; }
        }

        /// <summary>Gets whether the kotor1 condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsKotor1
        {
            get { return _soundGame == KotorVersion; }
        }

        /// <summary>Gets whether the kotor2 condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsKotor2
        {
            get { return _soundGame == Kotor2Version; }
        }

        /// <summary>Gets or sets the audio category.</summary>
        public ModelAudioCategory AudioCategory
        {
            get { return _audioCategory; }

            set { SelectAudioCategory(value); }
        }

        /// <summary>Gets or sets the sound with clip.</summary>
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

        /// <summary>Gets or sets the sound loop.</summary>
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

        /// <summary>Gets the can loop sound.</summary>
        public bool CanLoopSound
        {
            get { return !_soundWithClip; }
        }

        /// <summary>Gets whether the sound playing condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsSoundPlaying
        {
            get
            {
                return _soundPlaying && !_soundPaused;
            }
        }

        /// <summary>Gets whether the sound paused condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsSoundPaused
        {
            get { return _soundPaused; }
        }

        /// <summary>Gets the audio group count.</summary>
        public int AudioGroupCount
        {
            get { return _audioGroups.Count; }
        }

        /// <summary>Gets the audio event count.</summary>
        public int AudioEventCount
        {
            get { return _audioEvents.Count; }
        }

        /// <summary>Gets the cached audio table count.</summary>
        public int CachedAudioTableCount
        {
            get { return _audioTables.Count; }
        }

        /// <summary>Gets or sets the selected group index.</summary>
        public int SelectedGroupIndex
        {
            get { return _selectedGroupIndex; }

            set { SelectAudioGroup(value); }
        }

        /// <summary>Gets or sets the selected sound index.</summary>
        public int SelectedSoundIndex
        {
            get { return _selectedSoundIndex; }

            set { SelectAudioEvent(value); }
        }

        /// <summary>Gets the selected audio group.</summary>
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

        /// <summary>Gets the selected audio event.</summary>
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

        /// <summary>Gets the can play sound.</summary>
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

        /// <summary>Checks usable.</summary>
        /// <exception cref="ObjectDisposedException">An explicit check fails: clsMDLPreview.</exception>
        /// <exception cref="InvalidOperationException">An explicit check fails: The preview is closing or closed..</exception>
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

        /// <summary>Validates game.</summary>
        /// <param name="game">The game value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: game.</exception>
        private static void ValidateGame(int game)
        {
            if (game != KotorVersion &&
                game != Kotor2Version)
            {
                throw new ArgumentOutOfRangeException(
                    "game");
            }
        }

        /// <summary>Performs the raise event operation.</summary>
        /// <param name="handler">The handler value.</param>
        private void RaiseEvent(EventHandler handler)
        {
            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        /// <summary>Sets status.</summary>
        /// <param name="status">The status value.</param>
        private void SetStatus(string status)
        {
            _status = status ?? String.Empty;

            RaiseEvent(StatusChanged);
        }

        /// <summary>Sets preview controller.</summary>
        /// <param name="controller">The controller value.</param>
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

        /// <summary>Sets sound player.</summary>
        /// <param name="player">The player value.</param>
        public void SetSoundPlayer(
            IModelPreviewSoundPlayer player)
        {
            SetSoundPlayer(player, false);
        }

        /// <summary>Sets sound player.</summary>
        /// <param name="player">The player value.</param>
        /// <param name="ownsPlayer">The owns player value.</param>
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

        /// <summary>Configures talk table readers.</summary>
        /// <param name="stringReader">The string reader callback.</param>
        /// <param name="soundReader">The sound reader callback.</param>
        public void ConfigureTalkTableReaders(
            Func<int, string> stringReader,
            Func<int, string> soundReader)
        {
            EnsureUsable();

            _tlkStringReader = stringReader;
            _tlkSoundReader = soundReader;
        }

        /// <summary>Evaluates the IsValidAudioName predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="value">The value value.</param>
        /// <returns>The value of <c>value != null &amp;&amp; Regex.IsMatch( value, @"&#92;A[a-zA-Z0-9_-]{1,64}&#92;z")</c>.</returns>
        public static bool IsValidAudioName(
            string value)
        {
            return value != null &&
                Regex.IsMatch(
                    value,
                    @"\A[a-zA-Z0-9_-]{1,64}\z");
        }

        /// <summary>Gets soundset labels.</summary>
        /// <returns>The value of <c>(string[])SoundLabels.Clone()</c>.</returns>
        public static string[] GetSoundsetLabels()
        {
            return (string[])SoundLabels.Clone();
        }

        /// <summary>Performs the audio table operation.</summary>
        /// <param name="name">The name value.</param>
        /// <returns>The resulting <c>cls2DA</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Finds column.</summary>
        /// <param name="table">The table value.</param>
        /// <param name="column">The column value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Performs the cell operation.</summary>
        /// <param name="table">The table value.</param>
        /// <param name="row">The row value.</param>
        /// <param name="column">The column value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Performs the model matches operation.</summary>
        /// <param name="table">The table value.</param>
        /// <param name="row">The row value.</param>
        /// <param name="column">The column value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Gets audio event label.</summary>
        /// <param name="column">The column value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Adds audio columns.</summary>
        /// <param name="sounds">The sounds value.</param>
        /// <param name="table">The table value.</param>
        /// <param name="row">The row value.</param>
        /// <param name="columns">The columns value.</param>
        /// <param name="prefix">The prefix value.</param>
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

        /// <summary>Adds linked sounds.</summary>
        /// <param name="sounds">The sounds value.</param>
        /// <param name="tableName">The table name value.</param>
        /// <param name="rowLabel">The row label value.</param>
        /// <param name="columns">The columns value.</param>
        /// <param name="prefix">The prefix value.</param>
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

        /// <summary>Clears audio table cache.</summary>
        public void ClearAudioTableCache()
        {
            EnsureUsable();

            _audioTables.Clear();
        }

        /// <summary>Configures audio.</summary>
        /// <param name="game">The game value.</param>
        /// <param name="modelName">The model name value.</param>
        /// <param name="reader">The reader callback.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: reader.</exception>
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

        /// <summary>Configures audio.</summary>
        /// <param name="game">The game value.</param>
        /// <param name="modelName">The model name value.</param>
        /// <param name="reader">The reader callback.</param>
        /// <param name="tlkStringReader">The tlk string reader callback.</param>
        /// <param name="tlkSoundReader">The tlk sound reader callback.</param>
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

        /// <summary>Performs the detect audio category operation.</summary>
        /// <returns>The resulting <c>ModelAudioCategory</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Selects audio category.</summary>
        /// <param name="category">The category value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: category.</exception>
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

        /// <summary>Clears audio selection.</summary>
        private void ClearAudioSelection()
        {
            _audioGroups.Clear();
            _audioEvents.Clear();

            _selectedGroupIndex = -1;
            _selectedSoundIndex = -1;
        }

        /// <summary>Loads audio category.</summary>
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

        /// <summary>Loads object audio groups.</summary>
        /// <param name="tableName">The table name value.</param>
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

        /// <summary>Loads item audio groups.</summary>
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

        /// <summary>Adds table groups.</summary>
        /// <param name="tableName">The table name value.</param>
        /// <param name="columns">The columns value.</param>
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

        /// <summary>Configures soundsets.</summary>
        /// <param name="game">The game value.</param>
        /// <param name="modelName">The model name value.</param>
        /// <param name="tableBytes">The table bytes bytes.</param>
        /// <param name="reader">The reader callback.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: reader.</exception>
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

        /// <summary>Loads soundset groups.</summary>
        /// <param name="tableBytes">The table bytes bytes.</param>
        /// <exception cref="InvalidDataException">An explicit check fails: soundset.2da is unavailable.; soundset.2da has no resref column..</exception>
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

        /// <summary>Finds suggested audio group.</summary>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Selects suggested audio group.</summary>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Gets audio groups.</summary>
        /// <returns>The value of <c>_audioGroups.ToArray()</c>.</returns>
        public ModelAudioGroup[] GetAudioGroups()
        {
            return _audioGroups.ToArray();
        }

        /// <summary>Gets audio events.</summary>
        /// <returns>The value of <c>_audioEvents.ToArray()</c>.</returns>
        public ModelAudioEvent[] GetAudioEvents()
        {
            return _audioEvents.ToArray();
        }

        /// <summary>Performs the search audio groups operation.</summary>
        /// <param name="search">The search value.</param>
        /// <returns>The resulting <c>ModelAudioGroup[]</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Gets available audio events.</summary>
        /// <returns>The resulting <c>ModelAudioEvent[]</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public ModelAudioEvent[] GetAvailableAudioEvents()
        {
            return _audioEvents.FindAll(
                delegate(ModelAudioEvent item)
                {
                    return item.IsAvailable;
                }).ToArray();
        }

        /// <summary>Selects audio group.</summary>
        /// <param name="index">The index value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: index.</exception>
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

        /// <summary>Selects audio group.</summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Loads selected soundset.</summary>
        /// <param name="group">The group value.</param>
        /// <exception cref="InvalidOperationException">An explicit check fails: No SSF resource reader is configured.; No TLK sound reader is configured..</exception>
        /// <exception cref="FileNotFoundException">An explicit check fails: Soundset resource not found..</exception>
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

        /// <summary>Reads soundset events.</summary>
        /// <param name="bytes">The bytes bytes.</param>
        /// <param name="soundReader">The sound reader callback.</param>
        /// <returns>The value of <c>result.ToArray()</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: bytes; soundReader.</exception>
        /// <exception cref="InvalidDataException">An explicit check fails: Invalid SSF header.; Truncated SSF sound table..</exception>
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

        /// <summary>Selects audio event.</summary>
        /// <param name="index">The index value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: index.</exception>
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

        /// <summary>Selects audio event.</summary>
        /// <param name="label">The label value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Performs the play preview sound operation.</summary>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Stops preview sound.</summary>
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

        /// <summary>Performs the pause preview sound operation.</summary>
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

        /// <summary>Performs the resume preview sound operation.</summary>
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

        /// <summary>Performs the notify sound finished operation.</summary>
        public void NotifySoundFinished()
        {
            _soundPlaying = false;
            _soundPaused = false;

            RaiseEvent(SoundPlaybackChanged);
        }

        /// <summary>Handles animation playback changed.</summary>
        /// <param name="reason">The reason value.</param>
        /// <param name="playing">The playing value.</param>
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

        /// <summary>Performs the request send to max operation.</summary>
        /// <param name="includeAnimations">The include animations value.</param>
        /// <exception cref="InvalidOperationException">An explicit check fails: The model cannot be sent to 3ds Max..</exception>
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

        /// <summary>Shows loading.</summary>
        /// <param name="modelName">The model name value.</param>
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

        /// <summary>Shows load error.</summary>
        /// <param name="message">The message value.</param>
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

        /// <summary>Cancels loading.</summary>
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

        /// <summary>Replaces model.</summary>
        /// <param name="directory">The directory value.</param>
        /// <param name="modelName">The model name value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: A model directory is required.; A model name is required..</exception>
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

        /// <summary>Performs the notify model loaded operation.</summary>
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

        /// <summary>Performs the prepare for close async operation.</summary>
        /// <returns>The resulting <c>Task</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="InvalidOperationException">An explicit check fails: The controller returned no close task..</exception>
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

        /// <summary>Creates completed task.</summary>
        /// <returns>The value of <c>completion.Task</c>.</returns>
        private static Task CreateCompletedTask()
        {
            TaskCompletionSource<object> completion =
                new TaskCompletionSource<object>();

            completion.SetResult(null);

            return completion.Task;
        }

        /// <summary>Gets information.</summary>
        /// <returns>The value of <c>builder.ToString()</c>.</returns>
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

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The value of <c>GetInformation()</c>.</returns>
        public override string ToString()
        {
            return GetInformation();
        }

        /// <summary>Releases this object's resources and updates its disposed state.</summary>
        /// <exception cref="InvalidOperationException">An explicit validation or operation check in this member fails.</exception>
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