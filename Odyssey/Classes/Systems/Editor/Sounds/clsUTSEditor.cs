using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Odyssey.Classes.Systems.FileFormats;
using Odyssey.Classes.Systems.Dialogue;
using Odyssey.Classes.Systems.SoundSystem.Playback;
using Odyssey.Classes.Systems.SoundSystem.Resources;

namespace Odyssey.Classes.Systems.Editor.Sounds
{
    public sealed class clsUTSEditor : IDisposable
    {
        #region Constants

        public const string ResourceExtension = ".uts";

        public const int MaximumResRefLength = 16;

        public const int HoursPerDay = 24;

        public const uint AllHoursMask = 0x00FFFFFF;

        public const int DefaultLanguageID = 0;

        public const int MaximumVolume = 127;

        public const int MaximumVolumeVariation = 127;

        public const decimal IntervalDisplayScale = 0.01M;

        #endregion

        #region Backing Fields

        private readonly clsUTS _uts;

        private readonly clsDialogTlk _dialogTlk;

        private readonly int _kotorVersionIndex;

        private readonly Dictionary<string, object> _values =
            new Dictionary<string, object>(
                StringComparer.Ordinal);

        private readonly Dictionary<string, object> _originalValues =
            new Dictionary<string, object>(
                StringComparer.Ordinal);

        private readonly List<string> _sounds =
            new List<string>();

        private readonly List<string> _originalSounds =
            new List<string>();

        private ISoundPreviewPlayer _previewPlayer;

        private bool _ownsPreviewPlayer;

        private bool _isDisposed;

        private bool _isDirectEdit;

        private bool _nameModified;

        private int _nameLang = DefaultLanguageID;

        private string _editingFilePath = string.Empty;

        private string _projectPath = string.Empty;

        private string _gameDirectory = string.Empty;

        private bool _useOverrideFiles = true;

        #endregion

        #region Events

        public event EventHandler SoundChanged;

        public event EventHandler SoundListChanged;

        public event EventHandler SoundLoaded;

        public event EventHandler SoundSaved;

        public event EventHandler ChangesApplied;

        public event EventHandler ChangesReset;

        public event EventHandler PlaybackStarted;

        public event EventHandler StoppedPlaying;

        public event EventHandler PlaybackPaused;

        public event EventHandler PlaybackResumed;

        #endregion

        #region Constructors

        public clsUTSEditor(
            int kotorVersionIndex)
            : this(
                new clsUTS(kotorVersionIndex),
                kotorVersionIndex,
                null,
                false,
                string.Empty)
        {
        }

        public clsUTSEditor(
            clsUTS sound,
            int kotorVersionIndex)
            : this(
                sound,
                kotorVersionIndex,
                null,
                false,
                string.Empty)
        {
        }

        public clsUTSEditor(
            clsUTS sound,
            int kotorVersionIndex,
            clsDialogTlk dialogTlk)
            : this(
                sound,
                kotorVersionIndex,
                dialogTlk,
                false,
                string.Empty)
        {
        }

        public clsUTSEditor(
            clsUTS sound,
            int kotorVersionIndex,
            bool isDirectEdit,
            string editingPath)
            : this(
                sound,
                kotorVersionIndex,
                null,
                isDirectEdit,
                editingPath)
        {
        }

        public clsUTSEditor(
            clsUTS sound,
            int kotorVersionIndex,
            clsDialogTlk dialogTlk,
            bool isDirectEdit,
            string editingPath)
        {
            if (sound == null)
            {
                throw new ArgumentNullException(
                    "sound");
            }

            if (kotorVersionIndex != 0 &&
                kotorVersionIndex != 1)
            {
                throw new ArgumentOutOfRangeException(
                    "kotorVersionIndex");
            }

            if (isDirectEdit &&
                string.IsNullOrWhiteSpace(editingPath))
            {
                throw new ArgumentException(
                    "Direct editing requires a file path.",
                    "editingPath");
            }

            _uts = sound;

            _dialogTlk = dialogTlk;

            _kotorVersionIndex = kotorVersionIndex;

            _isDirectEdit = isDirectEdit;

            _editingFilePath =
                string.IsNullOrWhiteSpace(editingPath)
                    ? string.Empty
                    : Path.GetFullPath(editingPath);

            Setup();
        }

        public clsUTSEditor(
            string filePath,
            int kotorVersionIndex)
            : this(
                new clsUTS(
                    filePath,
                    kotorVersionIndex),
                kotorVersionIndex,
                null,
                true,
                filePath)
        {
        }

        public clsUTSEditor(
            string filePath,
            int kotorVersionIndex,
            clsDialogTlk dialogTlk)
            : this(
                new clsUTS(
                    filePath,
                    kotorVersionIndex),
                kotorVersionIndex,
                dialogTlk,
                true,
                filePath)
        {
        }

        public clsUTSEditor(
            byte[] resourceData,
            int kotorVersionIndex)
            : this(
                new clsUTS(
                    resourceData,
                    kotorVersionIndex),
                kotorVersionIndex)
        {
        }

        public clsUTSEditor(
            byte[] resourceData,
            int kotorVersionIndex,
            clsDialogTlk dialogTlk)
            : this(
                new clsUTS(
                    resourceData,
                    kotorVersionIndex),
                kotorVersionIndex,
                dialogTlk)
        {
        }

        public clsUTSEditor(
            FileStream stream,
            int kotorVersionIndex)
            : this(
                new clsUTS(
                    stream,
                    kotorVersionIndex),
                kotorVersionIndex)
        {
        }

        public clsUTSEditor(
    clsUTS sound,
    int kotorVersionIndex,
    string gameDirectory,
    bool useOverrideFiles)
            : this(
                sound,
                kotorVersionIndex)
        {
            InitializePreviewPlayer(
                gameDirectory,
                useOverrideFiles);
        }

        public clsUTSEditor(
            clsUTS sound,
            int kotorVersionIndex,
            clsDialogTlk dialogTlk,
            string gameDirectory,
            bool useOverrideFiles)
            : this(
                sound,
                kotorVersionIndex,
                dialogTlk)
        {
            InitializePreviewPlayer(
                gameDirectory,
                useOverrideFiles);
        }

        public clsUTSEditor(
            clsUTS sound,
            int kotorVersionIndex,
            clsAnimationSoundPlayer previewPlayer,
            bool takeOwnership)
            : this(
                sound,
                kotorVersionIndex)
        {
            AttachSoundSystemPlayer(
                previewPlayer,
                takeOwnership);
        }

        public clsUTSEditor(
            string filePath,
            int kotorVersionIndex,
            string gameDirectory,
            bool useOverrideFiles)
            : this(
                filePath,
                kotorVersionIndex)
        {
            InitializePreviewPlayer(
                gameDirectory,
                useOverrideFiles);
        }

        #endregion

        #region Resource Properties

        public clsUTS UTS
        {
            get { return _uts; }
        }

        public clsDialogTlk DialogTlk
        {
            get { return _dialogTlk; }
        }

        public bool HasTalkTable
        {
            get { return _dialogTlk != null; }
        }

        public int KotorVersionIndex
        {
            get { return _kotorVersionIndex; }
        }

        public bool IsKotor1
        {
            get { return _kotorVersionIndex == 0; }
        }

        public bool IsKotor2
        {
            get { return _kotorVersionIndex == 1; }
        }

        public bool IsDisposed
        {
            get { return _isDisposed; }
        }

        public string GameName
        {
            get
            {
                return IsKotor1
                    ? "Knights of the Old Republic"
                    : "Knights of the Old Republic II";
            }
        }

        #endregion

        #region Editing Properties

        public string EditingFilePath
        {
            get { return _editingFilePath; }
        }

        public string EditingFileName
        {
            get
            {
                return Path.GetFileName(
                    _editingFilePath);
            }
        }

        public string EditingDirectory
        {
            get
            {
                return HasEditingPath
                    ? Path.GetDirectoryName(
                        _editingFilePath)
                    : string.Empty;
            }
        }

        public bool HasEditingPath
        {
            get
            {
                return !string.IsNullOrWhiteSpace(
                    _editingFilePath);
            }
        }

        public bool EditingFileExists
        {
            get
            {
                return HasEditingPath &&
                    File.Exists(_editingFilePath);
            }
        }

        public bool IsDirectEdit
        {
            get { return _isDirectEdit; }
        }

        public bool IsSaveGameMode
        {
            get { return _isDirectEdit; }
        }

        public string ProjectPath
        {
            get { return _projectPath; }
        }

        public string GameDirectory
        {
            get { return _gameDirectory; }
        }

        public bool UseOverrideFiles
        {
            get { return _useOverrideFiles; }
        }

        public bool HasChanges
        {
            get
            {
                if (_nameModified ||
                    HasSoundListChanges)
                {
                    return true;
                }

                foreach (
                    KeyValuePair<string, object> entry
                    in _values)
                {
                    object originalValue;

                    if (!_originalValues.TryGetValue(
                        entry.Key,
                        out originalValue))
                    {
                        return true;
                    }

                    if (!object.Equals(
                        entry.Value,
                        originalValue))
                    {
                        return true;
                    }
                }

                return false;
            }
        }

        public bool IsValid
        {
            get
            {
                return !_isDisposed &&
                    ValidateSound();
            }
        }

        public bool CanSave
        {
            get
            {
                return HasEditingPath &&
                    IsValid;
            }
        }

        #endregion

        #region General Sound Properties

        public string TemplateResRef
        {
            get
            {
                return GetValue<string>(
                    "TemplateResRef");
            }

            set
            {
                SetValue(
                    "TemplateResRef",
                    value ?? string.Empty);
            }
        }

        public string LocalizedName
        {
            get
            {
                return GetValue<string>(
                    "LocName");
            }

            set
            {
                EnsureNotDisposed();

                string newValue =
                    value ?? string.Empty;

                if (LocalizedName == newValue)
                {
                    return;
                }

                _nameModified = true;

                SetValue(
                    "LocName",
                    newValue);
            }
        }

        public string Name
        {
            get { return LocalizedName; }
            set { LocalizedName = value; }
        }

        public string Tag
        {
            get
            {
                return GetValue<string>(
                    "Tag");
            }

            set
            {
                SetValue(
                    "Tag",
                    value ?? string.Empty);
            }
        }

        public string Comment
        {
            get
            {
                return GetValue<string>(
                    "Comment");
            }

            set
            {
                SetValue(
                    "Comment",
                    value ?? string.Empty);
            }
        }

        public bool Active
        {
            get
            {
                return GetValue<bool>(
                    "Active");
            }

            set
            {
                SetValue(
                    "Active",
                    value);
            }
        }

        public int NameLang
        {
            get { return _nameLang; }
            set { SetLanguageID(value); }
        }

        public int LanguageID
        {
            get { return _nameLang; }
            set { SetLanguageID(value); }
        }

        public string DisplayName
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(
                    LocalizedName))
                {
                    return LocalizedName;
                }

                if (!string.IsNullOrWhiteSpace(Tag))
                {
                    return Tag;
                }

                if (!string.IsNullOrWhiteSpace(
                    TemplateResRef))
                {
                    return TemplateResRef;
                }

                return "(Unnamed Sound)";
            }
        }

        public string SuggestedFileName
        {
            get
            {
                if (IsValidResRef(
                    TemplateResRef,
                    false))
                {
                    return TemplateResRef +
                        ResourceExtension;
                }

                if (HasEditingPath)
                {
                    return Path.GetFileNameWithoutExtension(
                        _editingFilePath) +
                        ResourceExtension;
                }

                return "sound" +
                    ResourceExtension;
            }
        }

        #endregion

        #region Volume and Pitch Properties

        public byte Volume
        {
            get
            {
                return GetValue<byte>(
                    "Volume");
            }

            set
            {
                SetValue(
                    "Volume",
                    value);
            }
        }

        public byte VolumeVariation
        {
            get
            {
                return GetValue<byte>(
                    "VolumeVrtn");
            }

            set
            {
                SetValue(
                    "VolumeVrtn",
                    value);
            }
        }

        public float PitchVariation
        {
            get
            {
                return GetValue<float>(
                    "PitchVariation");
            }

            set
            {
                SetValue(
                    "PitchVariation",
                    value);
            }
        }

        public double VolumePercentage
        {
            get
            {
                return Volume /
                    (double)MaximumVolume * 100.0;
            }

            set
            {
                SetVolumePercentage(value);
            }
        }

        public double VolumeVariationPercentage
        {
            get
            {
                return VolumeVariation /
                    (double)MaximumVolumeVariation * 100.0;
            }

            set
            {
                SetVolumeVariationPercentage(value);
            }
        }

        public double PitchVariationPercentage
        {
            get
            {
                return PitchVariation * 100.0;
            }

            set
            {
                SetPitchVariationPercentage(value);
            }
        }

        #endregion

        #region Positional Audio Properties

        public bool Positional
        {
            get
            {
                return GetValue<bool>(
                    "Positional");
            }

            set
            {
                SetValue(
                    "Positional",
                    value);
            }
        }

        public bool RandomPosition
        {
            get
            {
                return GetValue<bool>(
                    "RandomPosition");
            }

            set
            {
                SetValue(
                    "RandomPosition",
                    value);
            }
        }

        public SoundPositionMode PositionMode
        {
            get
            {
                if (Positional &&
                    RandomPosition)
                {
                    return SoundPositionMode.RandomPosition;
                }

                if (Positional ||
                    RandomPosition)
                {
                    return SoundPositionMode.SpecificPosition;
                }

                return SoundPositionMode.Everywhere;
            }

            set
            {
                SetPositionMode(value);
            }
        }

        public float MinimumDistance
        {
            get
            {
                return GetValue<float>(
                    "MinDistance");
            }

            set
            {
                SetValue(
                    "MinDistance",
                    value);
            }
        }

        public float MaximumDistance
        {
            get
            {
                return GetValue<float>(
                    "MaxDistance");
            }

            set
            {
                SetValue(
                    "MaxDistance",
                    value);
            }
        }

        public float Elevation
        {
            get
            {
                return GetValue<float>(
                    "Elevation");
            }

            set
            {
                SetValue(
                    "Elevation",
                    value);
            }
        }

        public float RandomRangeX
        {
            get
            {
                return GetValue<float>(
                    "RandomRangeX");
            }

            set
            {
                SetValue(
                    "RandomRangeX",
                    value);
            }
        }

        public float RandomRangeY
        {
            get
            {
                return GetValue<float>(
                    "RandomRangeY");
            }

            set
            {
                SetValue(
                    "RandomRangeY",
                    value);
            }
        }

        public bool PlaysEverywhere
        {
            get
            {
                return PositionMode ==
                    SoundPositionMode.Everywhere;
            }
        }

        public bool PlaysAtSpecificPosition
        {
            get
            {
                return PositionMode ==
                    SoundPositionMode.SpecificPosition;
            }
        }

        public bool PlaysAtRandomPosition
        {
            get
            {
                return PositionMode ==
                    SoundPositionMode.RandomPosition;
            }
        }

        public bool PositionSettingsEnabled
        {
            get { return !PlaysEverywhere; }
        }

        public bool RandomRangeSettingsEnabled
        {
            get { return PlaysAtRandomPosition; }
        }

        #endregion

        #region Playback Behaviour Properties

        public bool Continuous
        {
            get
            {
                return GetValue<bool>(
                    "Continuous");
            }

            set
            {
                SetValue(
                    "Continuous",
                    value);
            }
        }

        public bool Looping
        {
            get
            {
                return GetValue<bool>(
                    "Looping");
            }

            set
            {
                SetValue(
                    "Looping",
                    value);
            }
        }

        public bool Random
        {
            get
            {
                return GetValue<bool>(
                    "Random");
            }

            set
            {
                SetValue(
                    "Random",
                    value);
            }
        }

        public SoundPlaybackMode PlaybackMode
        {
            get
            {
                if (Looping)
                {
                    return SoundPlaybackMode.Looping;
                }

                if (Continuous)
                {
                    return SoundPlaybackMode.Repeating;
                }

                return SoundPlaybackMode.Once;
            }

            set
            {
                SetPlaybackMode(value);
            }
        }

        public SoundPlaybackOrder PlaybackOrder
        {
            get
            {
                return Random
                    ? SoundPlaybackOrder.Random
                    : SoundPlaybackOrder.Sequential;
            }

            set
            {
                SetPlaybackOrder(value);
            }
        }

        public bool PlaysOnce
        {
            get
            {
                return PlaybackMode ==
                    SoundPlaybackMode.Once;
            }
        }

        public bool IsRepeating
        {
            get
            {
                return PlaybackMode ==
                    SoundPlaybackMode.Repeating;
            }
        }

        public bool IsLooping
        {
            get { return Looping; }
        }

        public bool IsSequential
        {
            get { return !Random; }
        }

        public bool IsRandomPlayback
        {
            get { return Random; }
        }

        public bool CanLoop
        {
            get { return SoundCount == 1; }
        }

        public bool CanRandomizePlayback
        {
            get
            {
                return SoundCount > 1 &&
                    !Looping;
            }
        }

        public bool CanRandomizePosition
        {
            get { return !Looping; }
        }

        public bool IntervalSettingsEnabled
        {
            get { return IsRepeating; }
        }

        public bool VariationSettingsEnabled
        {
            get { return !Looping; }
        }

        #endregion

        #region Playback Interval Properties

        public uint Interval
        {
            get
            {
                return GetValue<uint>(
                    "Interval");
            }

            set
            {
                SetValue(
                    "Interval",
                    value);
            }
        }

        public uint IntervalVariation
        {
            get
            {
                return GetValue<uint>(
                    "IntervalVrtn");
            }

            set
            {
                SetValue(
                    "IntervalVrtn",
                    value);
            }
        }

        public decimal IntervalDisplayValue
        {
            get
            {
                return Interval *
                    IntervalDisplayScale;
            }

            set
            {
                Interval =
                    ConvertDisplayIntervalToRaw(value);
            }
        }

        public decimal IntervalVariationDisplayValue
        {
            get
            {
                return IntervalVariation *
                    IntervalDisplayScale;
            }

            set
            {
                IntervalVariation =
                    ConvertDisplayIntervalToRaw(value);
            }
        }

        #endregion

        #region Playback Schedule Properties

        public SoundPlaybackTimes PlaybackTimes
        {
            get
            {
                return (SoundPlaybackTimes)GetValue<int>(
                    "Times");
            }

            set
            {
                SetPlaybackTimes(value);
            }
        }

        public uint HoursMask
        {
            get
            {
                return GetValue<uint>(
                    "Hours");
            }

            set
            {
                SetValue(
                    "Hours",
                    value);
            }
        }

        public bool PlaysDuringDay
        {
            get
            {
                return PlaybackTimes ==
                    SoundPlaybackTimes.Day;
            }
        }

        public bool PlaysDuringNight
        {
            get
            {
                return PlaybackTimes ==
                    SoundPlaybackTimes.Night;
            }
        }

        public bool PlaysAtAllTimes
        {
            get
            {
                return PlaybackTimes ==
                    SoundPlaybackTimes.AllTimes;
            }
        }

        public bool PlaysDuringSpecificHours
        {
            get
            {
                return PlaybackTimes ==
                    SoundPlaybackTimes.SpecificHours;
            }
        }

        public bool HourSettingsEnabled
        {
            get { return PlaysDuringSpecificHours; }
        }

        public int EnabledHourCount
        {
            get
            {
                return GetEnabledHours().Length;
            }
        }

        #endregion

        #region Sound List Properties

        public IList<string> Sounds
        {
            get
            {
                EnsureNotDisposed();

                return _sounds.AsReadOnly();
            }
        }

        public int SoundCount
        {
            get { return _sounds.Count; }
        }

        public bool HasSounds
        {
            get { return _sounds.Count > 0; }
        }

        public bool HasMultipleSounds
        {
            get { return _sounds.Count > 1; }
        }

        public bool HasSoundListChanges
        {
            get
            {
                if (_sounds.Count !=
                    _originalSounds.Count)
                {
                    return true;
                }

                for (
                    int index = 0;
                    index < _sounds.Count;
                    index++)
                {
                    if (!string.Equals(
                        _sounds[index],
                        _originalSounds[index],
                        StringComparison.Ordinal))
                    {
                        return true;
                    }
                }

                return false;
            }
        }

        #endregion

        #region Preview Playback Properties

        public ISoundPreviewPlayer PreviewPlayer
        {
            get { return _previewPlayer; }
        }

        public bool HasPreviewPlayer
        {
            get { return _previewPlayer != null; }
        }

        public bool OwnsPreviewPlayer
        {
            get { return _ownsPreviewPlayer; }
        }

        public bool IsPreviewPlaying
        {
            get
            {
                return _previewPlayer != null &&
                    _previewPlayer.IsPlaying;
            }
        }

        public bool IsPreviewPaused
        {
            get
            {
                return _previewPlayer != null &&
                    _previewPlayer.IsPaused;
            }
        }

        public string CurrentPreviewSound
        {
            get
            {
                return _previewPlayer == null
                    ? string.Empty
                    : _previewPlayer.CurrentSound;
            }
        }

        public TimeSpan PreviewPosition
        {
            get
            {
                return _previewPlayer == null
                    ? TimeSpan.Zero
                    : _previewPlayer.Position;
            }
        }

        public TimeSpan PreviewDuration
        {
            get
            {
                return _previewPlayer == null
                    ? TimeSpan.Zero
                    : _previewPlayer.Duration;
            }
        }

        public float PreviewVolume
        {
            get
            {
                return _previewPlayer == null
                    ? 0.0F
                    : _previewPlayer.Volume;
            }

            set
            {
                EnsurePreviewPlayer();

                if (float.IsNaN(value) ||
                    float.IsInfinity(value) ||
                    value < 0.0F ||
                    value > 1.0F)
                {
                    throw new ArgumentOutOfRangeException(
                        "value");
                }

                _previewPlayer.Volume = value;
            }
        }

        public double PreviewProgress
        {
            get
            {
                double duration =
                    PreviewDuration.TotalMilliseconds;

                if (duration <= 0.0)
                {
                    return 0.0;
                }

                double progress =
                    PreviewPosition.TotalMilliseconds /
                    duration;

                return Math.Max(
                    0.0,
                    Math.Min(1.0, progress));
            }
        }

        public string PreviewStatus
        {
            get
            {
                return FormatPlaybackTime(
                    PreviewPosition) +
                    " / " +
                    FormatPlaybackTime(
                        PreviewDuration);
            }
        }

        #endregion

        #region Internal Value System

        private T GetValue<T>(
            string fieldName)
        {
            EnsureNotDisposed();

            object value;

            if (!_values.TryGetValue(
                fieldName,
                out value))
            {
                throw new InvalidOperationException(
                    "Unknown sound field: " +
                    fieldName);
            }

            return (T)value;
        }

        private void SetValue(
            string fieldName,
            object value)
        {
            EnsureNotDisposed();

            object existingValue;

            if (_values.TryGetValue(
                fieldName,
                out existingValue))
            {
                if (object.Equals(
                    existingValue,
                    value))
                {
                    return;
                }
            }

            _values[fieldName] = value;

            RaiseEvent(SoundChanged);
        }

        private object ReadValue(
            string fieldName,
            object defaultValue)
        {
            if (!_uts.VerifyNodeExists(fieldName))
            {
                return defaultValue;
            }

            object value =
                _uts.GetNodeValue(fieldName);

            return value ?? defaultValue;
        }

        private string ReadString(
            string fieldName)
        {
            return Convert.ToString(
                ReadValue(
                    fieldName,
                    string.Empty))
                ?? string.Empty;
        }

        private byte ReadByte(
            string fieldName)
        {
            return Convert.ToByte(
                ReadValue(
                    fieldName,
                    (byte)0));
        }

        private uint ReadUInt32(
            string fieldName)
        {
            return Convert.ToUInt32(
                ReadValue(
                    fieldName,
                    (uint)0));
        }

        private int ReadInt32(
            string fieldName)
        {
            return Convert.ToInt32(
                ReadValue(
                    fieldName,
                    0));
        }

        private float ReadSingle(
            string fieldName)
        {
            return Convert.ToSingle(
                ReadValue(
                    fieldName,
                    0.0F));
        }

        private bool ReadBoolean(
            string fieldName)
        {
            return ReadByte(fieldName) != 0;
        }

        private string ReadLocalizedName()
        {
            if (!_uts.VerifyNodeExists(
                "LocName"))
            {
                return string.Empty;
            }

            return _uts.GetCExoLocStringNodeValue(
                "LocName",
                _dialogTlk)
                ?? string.Empty;
        }

        #endregion

        #region Setup System

        public void Setup()
        {
            EnsureNotDisposed();

            _values.Clear();

            _values["TemplateResRef"] =
                ReadString("TemplateResRef");

            _values["LocName"] =
                ReadLocalizedName();

            _values["Tag"] =
                ReadString("Tag");

            _values["Comment"] =
                ReadString("Comment");

            _values["Volume"] =
                ReadByte("Volume");

            _values["VolumeVrtn"] =
                ReadByte("VolumeVrtn");

            _values["PitchVariation"] =
                ReadSingle("PitchVariation");

            _values["Positional"] =
                ReadBoolean("Positional");

            _values["RandomPosition"] =
                ReadBoolean("RandomPosition");

            _values["MinDistance"] =
                ReadSingle("MinDistance");

            _values["MaxDistance"] =
                ReadSingle("MaxDistance");

            _values["Elevation"] =
                ReadSingle("Elevation");

            _values["RandomRangeX"] =
                ReadSingle("RandomRangeX");

            _values["RandomRangeY"] =
                ReadSingle("RandomRangeY");

            _values["Active"] =
                ReadBoolean("Active");

            _values["Times"] =
                ReadInt32("Times");

            _values["Hours"] =
                ReadUInt32("Hours");

            _values["Continuous"] =
                ReadBoolean("Continuous");

            _values["Looping"] =
                ReadBoolean("Looping");

            _values["Random"] =
                ReadBoolean("Random");

            _values["Interval"] =
                ReadUInt32("Interval");

            _values["IntervalVrtn"] =
                ReadUInt32("IntervalVrtn");

            LoadSoundList();

            CaptureOriginalValues();

            RaiseEvent(SoundLoaded);

            RaiseEvent(SoundListChanged);

            RaiseEvent(SoundChanged);
        }

        private void LoadSoundList()
        {
            _sounds.Clear();

            if (!_uts.VerifyNodeExists(
                "Sounds"))
            {
                return;
            }

            int count =
                _uts.GetListItemCount(
                    "Sounds");

            for (
                int index = 0;
                index < count;
                index++)
            {
                string nodePath =
                    "Sounds(" +
                    index.ToString(
                        CultureInfo.InvariantCulture) +
                    ").Sound";

                string sound =
                    Convert.ToString(
                        _uts.GetNodeValue(nodePath))
                    ?? string.Empty;

                _sounds.Add(sound);
            }
        }

        public void Reload()
        {
            EnsureNotDisposed();

            StopSound();

            Setup();
        }

        #endregion

        #region Identity and Language System

        public void SetSoundIdentity(
            string resourceReference,
            string tag,
            string name)
        {
            EnsureNotDisposed();

            if (!IsValidResRef(
                resourceReference,
                false))
            {
                throw new ArgumentException(
                    "Invalid sound template resource reference.",
                    "resourceReference");
            }

            TemplateResRef = resourceReference;

            Tag = tag;

            LocalizedName = name;
        }

        public void SetSoundName(
            string name)
        {
            LocalizedName = name;
        }

        public void SetSoundName(
            string name,
            int languageID)
        {
            EnsureNotDisposed();

            SetLanguageID(languageID);

            _nameModified = true;

            _values["LocName"] =
                name ?? string.Empty;

            RaiseEvent(SoundChanged);
        }

        public void SetLanguageID(
            int languageID)
        {
            EnsureNotDisposed();

            if (languageID < 0)
            {
                throw new ArgumentOutOfRangeException(
                    "languageID");
            }

            if (_nameLang == languageID)
            {
                return;
            }

            if (_nameModified)
            {
                throw new InvalidOperationException(
                    "Apply or reset the pending localized " +
                    "name before changing its language.");
            }

            _nameLang = languageID;

            RaiseEvent(SoundChanged);
        }

        public void ResetLanguageID()
        {
            SetLanguageID(
                DefaultLanguageID);
        }

        public void ClearComment()
        {
            Comment = string.Empty;
        }

        #endregion

        #region Volume and Pitch System

        public void SetVolume(
            int volume)
        {
            if (volume < 0 ||
                volume > MaximumVolume)
            {
                throw new ArgumentOutOfRangeException(
                    "volume");
            }

            Volume = (byte)volume;
        }

        public void SetVolumeVariation(
            int variation)
        {
            if (variation < 0 ||
                variation > MaximumVolumeVariation)
            {
                throw new ArgumentOutOfRangeException(
                    "variation");
            }

            VolumeVariation =
                (byte)variation;
        }

        public void SetVolumePercentage(
            double percentage)
        {
            ValidatePercentage(
                percentage,
                "percentage");

            SetVolume(
                (int)Math.Round(
                    percentage /
                    100.0 *
                    MaximumVolume,
                    MidpointRounding.AwayFromZero));
        }

        public void SetVolumeVariationPercentage(
            double percentage)
        {
            ValidatePercentage(
                percentage,
                "percentage");

            SetVolumeVariation(
                (int)Math.Round(
                    percentage /
                    100.0 *
                    MaximumVolumeVariation,
                    MidpointRounding.AwayFromZero));
        }

        public void SetPitchVariationPercentage(
            double percentage)
        {
            if (double.IsNaN(percentage) ||
                double.IsInfinity(percentage) ||
                percentage < 0.0 ||
                percentage / 100.0 > float.MaxValue)
            {
                throw new ArgumentOutOfRangeException(
                    "percentage");
            }

            PitchVariation =
                (float)(percentage / 100.0);
        }

        public void ConfigureVolume(
            int volume,
            int variation)
        {
            if (volume < 0 ||
                volume > MaximumVolume)
            {
                throw new ArgumentOutOfRangeException(
                    "volume");
            }

            if (variation < 0 ||
                variation > MaximumVolumeVariation)
            {
                throw new ArgumentOutOfRangeException(
                    "variation");
            }

            Volume = (byte)volume;

            VolumeVariation = (byte)variation;
        }

        public void ResetVariations()
        {
            VolumeVariation = 0;

            PitchVariation = 0.0F;

            IntervalVariation = 0;
        }

        private static void ValidatePercentage(
            double percentage,
            string parameterName)
        {
            if (double.IsNaN(percentage) ||
                double.IsInfinity(percentage) ||
                percentage < 0.0 ||
                percentage > 100.0)
            {
                throw new ArgumentOutOfRangeException(
                    parameterName);
            }
        }

        #endregion

        #region Positional Audio System

        public void SetPositionMode(
            SoundPositionMode positionMode)
        {
            EnsureNotDisposed();

            if (!Enum.IsDefined(
                typeof(SoundPositionMode),
                positionMode))
            {
                throw new ArgumentOutOfRangeException(
                    "positionMode");
            }

            if (positionMode ==
                SoundPositionMode.RandomPosition &&
                Looping)
            {
                throw new InvalidOperationException(
                    "Looping sounds cannot use random positioning.");
            }

            switch (positionMode)
            {
                case SoundPositionMode.Everywhere:

                    _values["Positional"] = false;

                    _values["RandomPosition"] = false;

                    break;

                case SoundPositionMode.SpecificPosition:

                    _values["Positional"] = true;

                    _values["RandomPosition"] = false;

                    break;

                case SoundPositionMode.RandomPosition:

                    _values["Positional"] = true;

                    _values["RandomPosition"] = true;

                    break;
            }

            RaiseEvent(SoundChanged);
        }

        public void SetPlaysEverywhere()
        {
            SetPositionMode(
                SoundPositionMode.Everywhere);
        }

        public void SetSpecificPosition()
        {
            SetPositionMode(
                SoundPositionMode.SpecificPosition);
        }

        public void SetRandomPosition()
        {
            SetPositionMode(
                SoundPositionMode.RandomPosition);
        }

        public void ConfigureDistance(
            float minimumDistance,
            float maximumDistance)
        {
            ValidateNonNegativeSingle(
                minimumDistance,
                "minimumDistance");

            ValidateNonNegativeSingle(
                maximumDistance,
                "maximumDistance");

            if (maximumDistance < minimumDistance)
            {
                throw new ArgumentException(
                    "Maximum distance cannot be less " +
                    "than minimum distance.");
            }

            MinimumDistance = minimumDistance;

            MaximumDistance = maximumDistance;
        }

        public void ConfigureRandomRange(
            float rangeX,
            float rangeY)
        {
            ValidateNonNegativeSingle(
                rangeX,
                "rangeX");

            ValidateNonNegativeSingle(
                rangeY,
                "rangeY");

            RandomRangeX = rangeX;

            RandomRangeY = rangeY;
        }

        public void ConfigureSpecificPosition(
            float minimumDistance,
            float maximumDistance,
            float elevation)
        {
            ValidateFiniteSingle(
                elevation,
                "elevation");

            ConfigureDistance(
                minimumDistance,
                maximumDistance);

            Elevation = elevation;

            SetSpecificPosition();
        }

        public void ConfigureRandomPosition(
            float minimumDistance,
            float maximumDistance,
            float elevation,
            float rangeX,
            float rangeY)
        {
            EnsureNotDisposed();

            if (Looping)
            {
                throw new InvalidOperationException(
                    "Looping sounds cannot use random positioning.");
            }

            ValidateNonNegativeSingle(
                rangeX,
                "rangeX");

            ValidateNonNegativeSingle(
                rangeY,
                "rangeY");

            ValidateFiniteSingle(
                elevation,
                "elevation");

            ConfigureDistance(
                minimumDistance,
                maximumDistance);

            ConfigureRandomRange(
                rangeX,
                rangeY);

            Elevation = elevation;

            SetRandomPosition();
        }

        public void ResetPositionSettings()
        {
            SetPlaysEverywhere();

            MinimumDistance = 0.0F;

            MaximumDistance = 0.0F;

            Elevation = 0.0F;

            RandomRangeX = 0.0F;

            RandomRangeY = 0.0F;
        }

        #endregion

        #region Playback Behaviour System

        public void SetPlaybackMode(
            SoundPlaybackMode playbackMode)
        {
            EnsureNotDisposed();

            if (!Enum.IsDefined(
                typeof(SoundPlaybackMode),
                playbackMode))
            {
                throw new ArgumentOutOfRangeException(
                    "playbackMode");
            }

            if (playbackMode ==
                SoundPlaybackMode.Looping &&
                !CanLoop)
            {
                throw new InvalidOperationException(
                    "Looping requires exactly one sound.");
            }

            switch (playbackMode)
            {
                case SoundPlaybackMode.Once:

                    _values["Continuous"] = false;

                    _values["Looping"] = false;

                    break;

                case SoundPlaybackMode.Repeating:

                    _values["Continuous"] = true;

                    _values["Looping"] = false;

                    break;

                case SoundPlaybackMode.Looping:

                    _values["Continuous"] = false;

                    _values["Looping"] = true;

                    _values["Random"] = false;

                    if (PlaysAtRandomPosition)
                    {
                        _values["Positional"] = false;

                        _values["RandomPosition"] = false;
                    }

                    break;
            }

            RaiseEvent(SoundChanged);
        }

        public void SetPlaybackOrder(
            SoundPlaybackOrder playbackOrder)
        {
            EnsureNotDisposed();

            if (!Enum.IsDefined(
                typeof(SoundPlaybackOrder),
                playbackOrder))
            {
                throw new ArgumentOutOfRangeException(
                    "playbackOrder");
            }

            if (playbackOrder ==
                SoundPlaybackOrder.Random &&
                !CanRandomizePlayback)
            {
                throw new InvalidOperationException(
                    "Random playback requires multiple " +
                    "non-looping sounds.");
            }

            Random =
                playbackOrder ==
                    SoundPlaybackOrder.Random;
        }

        public void SetPlayOnce()
        {
            SetPlaybackMode(
                SoundPlaybackMode.Once);
        }

        public void SetRepeating()
        {
            SetPlaybackMode(
                SoundPlaybackMode.Repeating);
        }

        public void SetLooping()
        {
            SetPlaybackMode(
                SoundPlaybackMode.Looping);
        }

        public void SetSequentialPlayback()
        {
            SetPlaybackOrder(
                SoundPlaybackOrder.Sequential);
        }

        public void SetRandomPlayback()
        {
            SetPlaybackOrder(
                SoundPlaybackOrder.Random);
        }

        public void NormalizePlaybackSettings()
        {
            EnsureNotDisposed();

            NormalizePlaybackSettingsCore();

            RaiseEvent(SoundChanged);
        }

        private void NormalizePlaybackSettingsCore()
        {
            if (Looping &&
                SoundCount != 1)
            {
                _values["Looping"] = false;

                _values["Continuous"] = false;
            }

            if (SoundCount <= 1 ||
                Looping)
            {
                _values["Random"] = false;
            }

            if (Looping)
            {
                _values["Continuous"] = false;

                if (PlaysAtRandomPosition)
                {
                    _values["Positional"] = false;

                    _values["RandomPosition"] = false;
                }
            }
        }

        #endregion

        #region Playback Interval System

        public static uint ConvertDisplayIntervalToRaw(
            decimal displayValue)
        {
            if (displayValue < 0.0M ||
                displayValue >
                    uint.MaxValue *
                    IntervalDisplayScale)
            {
                throw new ArgumentOutOfRangeException(
                    "displayValue");
            }

            decimal rawValue =
                decimal.Round(
                    displayValue /
                    IntervalDisplayScale,
                    0,
                    MidpointRounding.AwayFromZero);

            return decimal.ToUInt32(rawValue);
        }

        public static decimal ConvertRawIntervalToDisplay(
            uint rawValue)
        {
            return rawValue *
                IntervalDisplayScale;
        }

        public void ConfigureInterval(
            uint interval,
            uint intervalVariation)
        {
            Interval = interval;

            IntervalVariation =
                intervalVariation;
        }

        public void ConfigureDisplayInterval(
            decimal interval,
            decimal intervalVariation)
        {
            uint rawInterval =
                ConvertDisplayIntervalToRaw(
                    interval);

            uint rawVariation =
                ConvertDisplayIntervalToRaw(
                    intervalVariation);

            ConfigureInterval(
                rawInterval,
                rawVariation);
        }

        public void ResetInterval()
        {
            Interval = 0;

            IntervalVariation = 0;
        }

        #endregion

        #region Playback Schedule System

        public void SetPlaybackTimes(
            SoundPlaybackTimes playbackTimes)
        {
            if (!Enum.IsDefined(
                typeof(SoundPlaybackTimes),
                playbackTimes))
            {
                throw new ArgumentOutOfRangeException(
                    "playbackTimes");
            }

            SetValue(
                "Times",
                (int)playbackTimes);
        }

        public void SetPlayDuringDay()
        {
            SetPlaybackTimes(
                SoundPlaybackTimes.Day);
        }

        public void SetPlayDuringNight()
        {
            SetPlaybackTimes(
                SoundPlaybackTimes.Night);
        }

        public void SetPlayAtAllTimes()
        {
            SetPlaybackTimes(
                SoundPlaybackTimes.AllTimes);
        }

        public void SetPlayDuringSpecificHours()
        {
            SetPlaybackTimes(
                SoundPlaybackTimes.SpecificHours);
        }

        public static bool IsValidHour(
            int hour)
        {
            return hour >= 0 &&
                hour < HoursPerDay;
        }

        private static void ValidateHour(
            int hour)
        {
            if (!IsValidHour(hour))
            {
                throw new ArgumentOutOfRangeException(
                    "hour");
            }
        }

        public bool IsHourEnabled(
            int hour)
        {
            ValidateHour(hour);

            uint mask =
                1U << hour;

            return (HoursMask & mask) != 0;
        }

        public void SetHourEnabled(
            int hour,
            bool enabled)
        {
            ValidateHour(hour);

            uint mask =
                1U << hour;

            HoursMask =
                enabled
                    ? HoursMask | mask
                    : HoursMask & ~mask;
        }

        public void EnableHour(
            int hour)
        {
            SetHourEnabled(
                hour,
                true);
        }

        public void DisableHour(
            int hour)
        {
            SetHourEnabled(
                hour,
                false);
        }

        public void ToggleHour(
            int hour)
        {
            SetHourEnabled(
                hour,
                !IsHourEnabled(hour));
        }

        public void EnableAllHours()
        {
            HoursMask = AllHoursMask;
        }

        public void DisableAllHours()
        {
            HoursMask = 0;
        }

        public void InvertHours()
        {
            HoursMask =
                (HoursMask ^ AllHoursMask) &
                AllHoursMask;
        }

        public int[] GetEnabledHours()
        {
            List<int> hours =
                new List<int>();

            for (
                int hour = 0;
                hour < HoursPerDay;
                hour++)
            {
                if (IsHourEnabled(hour))
                {
                    hours.Add(hour);
                }
            }

            return hours.ToArray();
        }

        public int[] GetDisabledHours()
        {
            List<int> hours =
                new List<int>();

            for (
                int hour = 0;
                hour < HoursPerDay;
                hour++)
            {
                if (!IsHourEnabled(hour))
                {
                    hours.Add(hour);
                }
            }

            return hours.ToArray();
        }

        public static uint CreateHoursMask(
            IEnumerable<int> hours)
        {
            if (hours == null)
            {
                throw new ArgumentNullException(
                    "hours");
            }

            uint mask = 0;

            foreach (int hour in hours)
            {
                ValidateHour(hour);

                mask |= 1U << hour;
            }

            return mask;
        }

        public void SetEnabledHours(
            IEnumerable<int> hours)
        {
            HoursMask =
                CreateHoursMask(hours);
        }

        public void ConfigureSpecificHours(
            IEnumerable<int> hours)
        {
            uint mask =
                CreateHoursMask(hours);

            HoursMask = mask;

            SetPlayDuringSpecificHours();
        }

        public void ConfigureHourRange(
            int startHour,
            int endHour)
        {
            ValidateHour(startHour);

            ValidateHour(endHour);

            uint mask = 0;

            int hour = startHour;

            while (true)
            {
                mask |= 1U << hour;

                if (hour == endHour)
                {
                    break;
                }

                hour =
                    (hour + 1) %
                    HoursPerDay;
            }

            HoursMask = mask;

            SetPlayDuringSpecificHours();
        }

        public bool IsScheduledToPlay(
            int hour,
            bool isDaytime)
        {
            ValidateHour(hour);

            if (!Active)
            {
                return false;
            }

            switch (PlaybackTimes)
            {
                case SoundPlaybackTimes.Day:

                    return isDaytime;

                case SoundPlaybackTimes.Night:

                    return !isDaytime;

                case SoundPlaybackTimes.AllTimes:

                    return true;

                case SoundPlaybackTimes.SpecificHours:

                    return IsHourEnabled(hour);

                default:

                    return false;
            }
        }

        #endregion

        #region Sound Reference Validation

        public static bool IsValidResRef(
            string resourceReference,
            bool allowEmpty)
        {
            if (string.IsNullOrEmpty(
                resourceReference))
            {
                return allowEmpty;
            }

            if (resourceReference.Length >
                MaximumResRefLength)
            {
                return false;
            }

            foreach (
                char character
                in resourceReference)
            {
                bool valid =
                    (character >= 'a' &&
                        character <= 'z') ||

                    (character >= 'A' &&
                        character <= 'Z') ||

                    (character >= '0' &&
                        character <= '9') ||

                    character == '_';

                if (!valid)
                {
                    return false;
                }
            }

            return true;
        }

        public static string NormalizeSoundReference(
            string resourceReference)
        {
            if (string.IsNullOrWhiteSpace(
                resourceReference))
            {
                throw new ArgumentException(
                    "A sound resource reference is required.",
                    "resourceReference");
            }

            string value =
                resourceReference.Trim();

            if (value.EndsWith(
                ".wav",
                StringComparison.OrdinalIgnoreCase))
            {
                value =
                    value.Substring(
                        0,
                        value.Length - 4);
            }

            if (!IsValidResRef(
                value,
                false))
            {
                throw new ArgumentException(
                    "Sound references must contain no more " +
                    "than 16 valid resource-name characters.",
                    "resourceReference");
            }

            return value;
        }

        #endregion

        #region Sound List Management

        public string GetSound(
            int index)
        {
            EnsureNotDisposed();

            ValidateSoundIndex(index);

            return _sounds[index];
        }

        public string[] GetSounds()
        {
            EnsureNotDisposed();

            return _sounds.ToArray();
        }

        public string GetSoundFileName(
            int index)
        {
            return GetSound(index) +
                ".wav";
        }

        public int IndexOfSound(
            string resourceReference)
        {
            EnsureNotDisposed();

            string value =
                NormalizeSoundReference(
                    resourceReference);

            for (
                int index = 0;
                index < _sounds.Count;
                index++)
            {
                if (string.Equals(
                    _sounds[index],
                    value,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return index;
                }
            }

            return -1;
        }

        public bool ContainsSound(
            string resourceReference)
        {
            return IndexOfSound(
                resourceReference) >= 0;
        }

        public int CountSoundOccurrences(
            string resourceReference)
        {
            EnsureNotDisposed();

            string value =
                NormalizeSoundReference(
                    resourceReference);

            int count = 0;

            foreach (string sound in _sounds)
            {
                if (string.Equals(
                    sound,
                    value,
                    StringComparison.OrdinalIgnoreCase))
                {
                    count++;
                }
            }

            return count;
        }

        public int AddSound(
            string resourceReference)
        {
            EnsureNotDisposed();

            string value =
                NormalizeSoundReference(
                    resourceReference);

            int index = _sounds.Count;

            _sounds.Add(value);

            NotifySoundListChanged();

            return index;
        }

        public bool TryAddSound(
            string resourceReference)
        {
            EnsureNotDisposed();

            string value;

            try
            {
                value =
                    NormalizeSoundReference(
                        resourceReference);
            }
            catch (ArgumentException)
            {
                return false;
            }

            _sounds.Add(value);

            NotifySoundListChanged();

            return true;
        }

        public int AddSounds(
            IEnumerable<string> resourceReferences)
        {
            EnsureNotDisposed();

            if (resourceReferences == null)
            {
                throw new ArgumentNullException(
                    "resourceReferences");
            }

            List<string> pendingSounds =
                new List<string>();

            foreach (
                string resourceReference
                in resourceReferences)
            {
                pendingSounds.Add(
                    NormalizeSoundReference(
                        resourceReference));
            }

            if (pendingSounds.Count > 0)
            {
                _sounds.AddRange(
                    pendingSounds);

                NotifySoundListChanged();
            }

            return pendingSounds.Count;
        }

        public void InsertSound(
            int index,
            string resourceReference)
        {
            EnsureNotDisposed();

            if (index < 0 ||
                index > _sounds.Count)
            {
                throw new ArgumentOutOfRangeException(
                    "index");
            }

            _sounds.Insert(
                index,
                NormalizeSoundReference(
                    resourceReference));

            NotifySoundListChanged();
        }

        public void ReplaceSound(
            int index,
            string resourceReference)
        {
            EnsureNotDisposed();

            ValidateSoundIndex(index);

            string value =
                NormalizeSoundReference(
                    resourceReference);

            if (string.Equals(
                _sounds[index],
                value,
                StringComparison.Ordinal))
            {
                return;
            }

            _sounds[index] = value;

            NotifySoundListChanged();
        }

        public void SetSounds(
            IEnumerable<string> resourceReferences)
        {
            EnsureNotDisposed();

            if (resourceReferences == null)
            {
                throw new ArgumentNullException(
                    "resourceReferences");
            }

            List<string> pendingSounds =
                new List<string>();

            foreach (
                string resourceReference
                in resourceReferences)
            {
                pendingSounds.Add(
                    NormalizeSoundReference(
                        resourceReference));
            }

            _sounds.Clear();

            _sounds.AddRange(
                pendingSounds);

            NotifySoundListChanged();
        }

        public void RemoveSoundAt(
            int index)
        {
            EnsureNotDisposed();

            ValidateSoundIndex(index);

            _sounds.RemoveAt(index);

            NotifySoundListChanged();
        }

        public bool RemoveSound(
            string resourceReference)
        {
            int index =
                IndexOfSound(
                    resourceReference);

            if (index < 0)
            {
                return false;
            }

            RemoveSoundAt(index);

            return true;
        }

        public int RemoveAllOccurrences(
            string resourceReference)
        {
            EnsureNotDisposed();

            string value =
                NormalizeSoundReference(
                    resourceReference);

            int removed =
                _sounds.RemoveAll(
                    delegate(string sound)
                    {
                        return string.Equals(
                            sound,
                            value,
                            StringComparison.OrdinalIgnoreCase);
                    });

            if (removed > 0)
            {
                NotifySoundListChanged();
            }

            return removed;
        }

        public int RemoveSounds(
            IEnumerable<int> indices)
        {
            EnsureNotDisposed();

            if (indices == null)
            {
                throw new ArgumentNullException(
                    "indices");
            }

            HashSet<int> uniqueIndices =
                new HashSet<int>();

            foreach (int index in indices)
            {
                ValidateSoundIndex(index);

                uniqueIndices.Add(index);
            }

            List<int> orderedIndices =
                new List<int>(
                    uniqueIndices);

            orderedIndices.Sort();

            orderedIndices.Reverse();

            foreach (int index in orderedIndices)
            {
                _sounds.RemoveAt(index);
            }

            if (orderedIndices.Count > 0)
            {
                NotifySoundListChanged();
            }

            return orderedIndices.Count;
        }

        public void ClearSounds()
        {
            EnsureNotDisposed();

            if (_sounds.Count == 0)
            {
                return;
            }

            _sounds.Clear();

            NotifySoundListChanged();
        }

        public string[] GetUniqueSounds()
        {
            EnsureNotDisposed();

            HashSet<string> references =
                new HashSet<string>(
                    StringComparer.OrdinalIgnoreCase);

            List<string> result =
                new List<string>();

            foreach (string sound in _sounds)
            {
                if (references.Add(sound))
                {
                    result.Add(sound);
                }
            }

            return result.ToArray();
        }

        public int RemoveDuplicateSounds()
        {
            EnsureNotDisposed();

            string[] uniqueSounds =
                GetUniqueSounds();

            int removed =
                _sounds.Count -
                uniqueSounds.Length;

            if (removed > 0)
            {
                _sounds.Clear();

                _sounds.AddRange(
                    uniqueSounds);

                NotifySoundListChanged();
            }

            return removed;
        }

        private void ValidateSoundIndex(
            int index)
        {
            if (index < 0 ||
                index >= _sounds.Count)
            {
                throw new ArgumentOutOfRangeException(
                    "index");
            }
        }

        private void NotifySoundListChanged()
        {
            NormalizePlaybackSettingsCore();

            RaiseEvent(SoundListChanged);

            RaiseEvent(SoundChanged);
        }

        #endregion

        #region Sound Ordering System

        public bool CanMoveSoundUp(
            int index)
        {
            return index > 0 &&
                index < _sounds.Count;
        }

        public bool CanMoveSoundDown(
            int index)
        {
            return index >= 0 &&
                index < _sounds.Count - 1;
        }

        public bool MoveSoundUp(
            int index)
        {
            EnsureNotDisposed();

            if (!CanMoveSoundUp(index))
            {
                return false;
            }

            MoveSound(
                index,
                index - 1);

            return true;
        }

        public bool MoveSoundDown(
            int index)
        {
            EnsureNotDisposed();

            if (!CanMoveSoundDown(index))
            {
                return false;
            }

            MoveSound(
                index,
                index + 1);

            return true;
        }

        public void MoveSound(
            int sourceIndex,
            int destinationIndex)
        {
            EnsureNotDisposed();

            ValidateSoundIndex(sourceIndex);

            ValidateSoundIndex(destinationIndex);

            if (sourceIndex == destinationIndex)
            {
                return;
            }

            string sound =
                _sounds[sourceIndex];

            _sounds.RemoveAt(sourceIndex);

            _sounds.Insert(
                destinationIndex,
                sound);

            NotifySoundListChanged();
        }

        public void MoveSoundToTop(
            int index)
        {
            MoveSound(
                index,
                0);
        }

        public void MoveSoundToBottom(
            int index)
        {
            MoveSound(
                index,
                _sounds.Count - 1);
        }

        public void SwapSounds(
            int firstIndex,
            int secondIndex)
        {
            EnsureNotDisposed();

            ValidateSoundIndex(firstIndex);

            ValidateSoundIndex(secondIndex);

            if (firstIndex == secondIndex)
            {
                return;
            }

            string value =
                _sounds[firstIndex];

            _sounds[firstIndex] =
                _sounds[secondIndex];

            _sounds[secondIndex] =
                value;

            NotifySoundListChanged();
        }

        public void ReverseSounds()
        {
            EnsureNotDisposed();

            _sounds.Reverse();

            NotifySoundListChanged();
        }

        public void SortSounds()
        {
            EnsureNotDisposed();

            _sounds.Sort(
                StringComparer.OrdinalIgnoreCase);

            NotifySoundListChanged();
        }

        public void ShuffleSounds(
            System.Random random)
        {
            EnsureNotDisposed();

            if (random == null)
            {
                throw new ArgumentNullException(
                    "random");
            }

            for (
                int index = _sounds.Count - 1;
                index > 0;
                index--)
            {
                int otherIndex =
                    random.Next(index + 1);

                string value =
                    _sounds[index];

                _sounds[index] =
                    _sounds[otherIndex];

                _sounds[otherIndex] =
                    value;
            }

            NotifySoundListChanged();
        }

        #endregion

        #region Resource Directory System

        public void ConfigureResourceDirectories(
            string gameDirectory,
            string projectPath,
            bool useOverrideFiles)
        {
            EnsureNotDisposed();

            string gamePath =
                string.IsNullOrWhiteSpace(gameDirectory)
                    ? string.Empty
                    : Path.GetFullPath(gameDirectory);

            string projectDirectory =
                string.IsNullOrWhiteSpace(projectPath)
                    ? string.Empty
                    : Path.GetFullPath(projectPath);

            if (!string.IsNullOrEmpty(gamePath) &&
                !Directory.Exists(gamePath))
            {
                throw new DirectoryNotFoundException(
                    gamePath);
            }

            if (!string.IsNullOrEmpty(projectDirectory) &&
                !Directory.Exists(projectDirectory))
            {
                throw new DirectoryNotFoundException(
                    projectDirectory);
            }

            _gameDirectory = gamePath;

            _projectPath = projectDirectory;

            _useOverrideFiles = useOverrideFiles;
        }

        public string[] GetSoundSearchDirectories()
        {
            EnsureNotDisposed();

            List<string> directories =
                new List<string>();

            if (!string.IsNullOrEmpty(
                _projectPath))
            {
                directories.Add(
                    Path.Combine(
                        _projectPath,
                        "extras"));
            }

            if (!string.IsNullOrEmpty(
                _gameDirectory))
            {
                if (_useOverrideFiles)
                {
                    directories.Add(
                        Path.Combine(
                            _gameDirectory,
                            "Override"));
                }

                directories.Add(
                    Path.Combine(
                        _gameDirectory,
                        "StreamSounds"));

                directories.Add(
                    Path.Combine(
                        _gameDirectory,
                        "StreamVoice"));

                directories.Add(
                    Path.Combine(
                        _gameDirectory,
                        "StreamMusic"));
            }

            return directories.ToArray();
        }

        public string FindLooseSoundFile(
            string resourceReference)
        {
            string fileName =
                NormalizeSoundReference(
                    resourceReference) +
                ".wav";

            foreach (
                string directory
                in GetSoundSearchDirectories())
            {
                string filePath =
                    Path.Combine(
                        directory,
                        fileName);

                if (File.Exists(filePath))
                {
                    return filePath;
                }
            }

            return string.Empty;
        }

        public bool LooseSoundFileExists(
            string resourceReference)
        {
            return !string.IsNullOrEmpty(
                FindLooseSoundFile(
                    resourceReference));
        }

        public string[] GetAvailableLooseSounds()
        {
            EnsureNotDisposed();

            HashSet<string> references =
                new HashSet<string>(
                    StringComparer.OrdinalIgnoreCase);

            foreach (
                string directory
                in GetSoundSearchDirectories())
            {
                if (!Directory.Exists(directory))
                {
                    continue;
                }

                string[] files =
                    Directory.GetFiles(
                        directory,
                        "*.wav",
                        SearchOption.TopDirectoryOnly);

                foreach (string file in files)
                {
                    string resourceReference =
                        Path.GetFileNameWithoutExtension(
                            file);

                    if (IsValidResRef(
                        resourceReference,
                        false))
                    {
                        references.Add(
                            resourceReference);
                    }
                }
            }

            string[] result =
                new string[references.Count];

            references.CopyTo(result);

            Array.Sort(
                result,
                StringComparer.OrdinalIgnoreCase);

            return result;
        }

        public string[] GetMissingLooseSounds()
        {
            EnsureNotDisposed();

            List<string> missingSounds =
                new List<string>();

            foreach (
                string sound
                in GetUniqueSounds())
            {
                if (!LooseSoundFileExists(sound))
                {
                    missingSounds.Add(sound);
                }
            }

            return missingSounds.ToArray();
        }

        #endregion

        #region Preview Player Management

        public void AttachPreviewPlayer(
            ISoundPreviewPlayer previewPlayer)
        {
            AttachPreviewPlayer(
                previewPlayer,
                false);
        }

        public void AttachPreviewPlayer(
            ISoundPreviewPlayer previewPlayer,
            bool takeOwnership)
        {
            EnsureNotDisposed();

            if (previewPlayer == null)
            {
                throw new ArgumentNullException(
                    "previewPlayer");
            }

            if (object.ReferenceEquals(
                _previewPlayer,
                previewPlayer))
            {
                _ownsPreviewPlayer =
                    takeOwnership;

                return;
            }

            DetachPreviewPlayer();

            _previewPlayer = previewPlayer;

            _ownsPreviewPlayer =
                takeOwnership;

            _previewPlayer.StoppedPlaying +=
                PreviewPlayerStoppedPlaying;
        }

        public void DetachPreviewPlayer()
        {
            EnsureNotDisposed();

            ReleasePreviewPlayer();
        }

        private void ReleasePreviewPlayer()
        {
            ISoundPreviewPlayer player =
                _previewPlayer;

            bool ownsPlayer =
                _ownsPreviewPlayer;

            _previewPlayer = null;

            _ownsPreviewPlayer = false;

            if (player == null)
            {
                return;
            }

            player.StoppedPlaying -=
                PreviewPlayerStoppedPlaying;

            if (ownsPlayer)
            {
                player.Dispose();
            }
        }

        private void PreviewPlayerStoppedPlaying(
            object sender,
            EventArgs e)
        {
            if (!_isDisposed &&
                object.ReferenceEquals(
                    sender,
                    _previewPlayer))
            {
                RaiseEvent(StoppedPlaying);
            }
        }

        private void EnsurePreviewPlayer()
        {
            EnsureNotDisposed();

            if (_previewPlayer == null)
            {
                throw new InvalidOperationException(
                    "No sound preview player has been attached.");
            }
        }

        #endregion

        #region Preview Playback System

        public bool PlaySound(
            string resourceReference)
        {
            return PlaySound(
                resourceReference,
                false);
        }

        public bool PlaySound(
            string resourceReference,
            bool looping)
        {
            EnsurePreviewPlayer();

            string value =
                NormalizeSoundReference(
                    resourceReference);

            _previewPlayer.Stop();

            bool started =
                _previewPlayer.Play(
                    value,
                    _kotorVersionIndex,
                    looping);

            if (started)
            {
                RaiseEvent(PlaybackStarted);
            }

            return started;
        }

        public bool PlaySound(
            int index)
        {
            return PlaySound(
                GetSound(index),
                false);
        }

        public bool PlaySound(
            int index,
            bool looping)
        {
            return PlaySound(
                GetSound(index),
                looping);
        }

        public bool PlayFirstSound()
        {
            if (!HasSounds)
            {
                return false;
            }

            return PlaySound(0);
        }

        public bool PlayRandomSound(
            System.Random random)
        {
            EnsureNotDisposed();

            if (random == null)
            {
                throw new ArgumentNullException(
                    "random");
            }

            if (!HasSounds)
            {
                return false;
            }

            return PlaySound(
                random.Next(SoundCount));
        }

        public void StopSound()
        {
            EnsureNotDisposed();

            if (_previewPlayer != null)
            {
                _previewPlayer.Stop();
            }
        }

        public void PauseSound()
        {
            EnsurePreviewPlayer();

            if (_previewPlayer.IsPaused)
            {
                return;
            }

            if (!_previewPlayer.IsPlaying)
            {
                return;
            }

            _previewPlayer.Pause();

            if (_previewPlayer.IsPaused)
            {
                RaiseEvent(PlaybackPaused);
            }
        }

        public void ResumeSound()
        {
            EnsurePreviewPlayer();

            if (!_previewPlayer.IsPaused)
            {
                return;
            }

            _previewPlayer.Resume();

            if (!_previewPlayer.IsPaused &&
                _previewPlayer.IsPlaying)
            {
                RaiseEvent(PlaybackResumed);
            }
        }

        public void RestartSound()
        {
            EnsurePreviewPlayer();

            string currentSound =
                _previewPlayer.CurrentSound;

            if (string.IsNullOrWhiteSpace(
                currentSound))
            {
                return;
            }

            _previewPlayer.Seek(
                TimeSpan.Zero);

            if (_previewPlayer.IsPaused)
            {
                ResumeSound();
            }
        }

        public void SeekSound(
            TimeSpan position)
        {
            EnsurePreviewPlayer();

            if (position < TimeSpan.Zero ||
                position > PreviewDuration)
            {
                throw new ArgumentOutOfRangeException(
                    "position");
            }

            _previewPlayer.Seek(position);
        }

        public void SeekSoundPercentage(
            double percentage)
        {
            EnsurePreviewPlayer();

            ValidatePercentage(
                percentage,
                "percentage");

            double milliseconds =
                PreviewDuration.TotalMilliseconds *
                percentage /
                100.0;

            SeekSound(
                TimeSpan.FromMilliseconds(
                    milliseconds));
        }

        public bool IsSoundPlaying()
        {
            return IsPreviewPlaying;
        }

        public bool IsSoundPaused()
        {
            return IsPreviewPaused;
        }

        public void ApplyTemplatePreviewVolume()
        {
            PreviewVolume =
                Math.Max(
                    0.0F,
                    Math.Min(
                        1.0F,
                        Volume /
                        (float)MaximumVolume));
        }

        public static string FormatPlaybackTime(
            TimeSpan time)
        {
            if (time < TimeSpan.Zero)
            {
                time = TimeSpan.Zero;
            }

            long totalMinutes =
                (long)time.TotalMinutes;

            return string.Format(
                CultureInfo.InvariantCulture,
                "{0:00}:{1:00}:{2:00}",
                totalMinutes,
                time.Seconds,
                time.Milliseconds / 10);
        }

        #endregion

        #region Change Tracking System

        private void CaptureOriginalValues()
        {
            _originalValues.Clear();

            foreach (
                KeyValuePair<string, object> entry
                in _values)
            {
                _originalValues.Add(
                    entry.Key,
                    entry.Value);
            }

            _originalSounds.Clear();

            _originalSounds.AddRange(
                _sounds);

            _nameModified = false;
        }

        public bool IsFieldModified(
            string fieldName)
        {
            EnsureNotDisposed();

            if (fieldName == "Sounds")
            {
                return HasSoundListChanges;
            }

            object currentValue;

            object originalValue;

            if (!_values.TryGetValue(
                fieldName,
                out currentValue))
            {
                throw new ArgumentException(
                    "Unknown sound field.",
                    "fieldName");
            }

            if (fieldName == "LocName" &&
                _nameModified)
            {
                return true;
            }

            if (!_originalValues.TryGetValue(
                fieldName,
                out originalValue))
            {
                return true;
            }

            return !object.Equals(
                currentValue,
                originalValue);
        }

        public string[] GetModifiedFields()
        {
            EnsureNotDisposed();

            List<string> fields =
                new List<string>();

            foreach (string field in _values.Keys)
            {
                if (IsFieldModified(field))
                {
                    fields.Add(field);
                }
            }

            if (HasSoundListChanges)
            {
                fields.Add("Sounds");
            }

            fields.Sort(
                StringComparer.Ordinal);

            return fields.ToArray();
        }

        public object GetOriginalFieldValue(
            string fieldName)
        {
            EnsureNotDisposed();

            if (fieldName == "Sounds")
            {
                return _originalSounds.ToArray();
            }

            object value;

            if (!_originalValues.TryGetValue(
                fieldName,
                out value))
            {
                throw new ArgumentException(
                    "Unknown sound field.",
                    "fieldName");
            }

            return value;
        }

        public string[] GetOriginalSounds()
        {
            EnsureNotDisposed();

            return _originalSounds.ToArray();
        }

        public void ResetField(
            string fieldName)
        {
            EnsureNotDisposed();

            if (fieldName == "Sounds")
            {
                ResetSoundList();

                return;
            }

            object value =
                GetOriginalFieldValue(
                    fieldName);

            if (fieldName == "LocName")
            {
                _nameModified = false;
            }

            _values[fieldName] = value;

            RaiseEvent(SoundChanged);
        }

        public void ResetSoundList()
        {
            EnsureNotDisposed();

            _sounds.Clear();

            _sounds.AddRange(
                _originalSounds);

            NotifySoundListChanged();
        }

        public void ResetChanges()
        {
            EnsureNotDisposed();

            StopSound();

            _values.Clear();

            foreach (
                KeyValuePair<string, object> entry
                in _originalValues)
            {
                _values.Add(
                    entry.Key,
                    entry.Value);
            }

            _sounds.Clear();

            _sounds.AddRange(
                _originalSounds);

            _nameModified = false;

            RaiseEvent(ChangesReset);

            RaiseEvent(SoundListChanged);

            RaiseEvent(SoundChanged);
        }

        public void CancelChanges()
        {
            ResetChanges();
        }

        #endregion

        #region Validation System

        private static bool IsFiniteSingle(
            float value)
        {
            return !float.IsNaN(value) &&
                !float.IsInfinity(value);
        }

        private static void ValidateFiniteSingle(
            float value,
            string parameterName)
        {
            if (!IsFiniteSingle(value))
            {
                throw new ArgumentOutOfRangeException(
                    parameterName);
            }
        }

        private static void ValidateNonNegativeSingle(
            float value,
            string parameterName)
        {
            if (!IsFiniteSingle(value) ||
                value < 0.0F)
            {
                throw new ArgumentOutOfRangeException(
                    parameterName);
            }
        }

        public List<string> GetValidationErrors()
        {
            EnsureNotDisposed();

            List<string> errors =
                new List<string>();

            if (!IsValidResRef(
                TemplateResRef,
                true))
            {
                errors.Add(
                    "Invalid template resource reference.");
            }

            if (Volume > MaximumVolume)
            {
                errors.Add(
                    "Volume exceeds the supported range.");
            }

            if (VolumeVariation >
                MaximumVolumeVariation)
            {
                errors.Add(
                    "Volume variation exceeds the supported range.");
            }

            if (!IsFiniteSingle(PitchVariation) ||
                PitchVariation < 0.0F)
            {
                errors.Add(
                    "Pitch variation is invalid.");
            }

            if (!IsFiniteSingle(MinimumDistance) ||
                MinimumDistance < 0.0F)
            {
                errors.Add(
                    "Minimum distance is invalid.");
            }

            if (!IsFiniteSingle(MaximumDistance) ||
                MaximumDistance < 0.0F)
            {
                errors.Add(
                    "Maximum distance is invalid.");
            }

            if (MaximumDistance <
                MinimumDistance)
            {
                errors.Add(
                    "Maximum distance cannot be less " +
                    "than minimum distance.");
            }

            if (!IsFiniteSingle(Elevation))
            {
                errors.Add(
                    "Elevation is invalid.");
            }

            if (!IsFiniteSingle(RandomRangeX) ||
                RandomRangeX < 0.0F)
            {
                errors.Add(
                    "Random range X is invalid.");
            }

            if (!IsFiniteSingle(RandomRangeY) ||
                RandomRangeY < 0.0F)
            {
                errors.Add(
                    "Random range Y is invalid.");
            }

            if (!Enum.IsDefined(
                typeof(SoundPlaybackTimes),
                PlaybackTimes))
            {
                errors.Add(
                    "Playback times value is invalid.");
            }

            if ((HoursMask & ~AllHoursMask) != 0)
            {
                errors.Add(
                    "The hourly playback mask contains " +
                    "unsupported bits.");
            }

            if (Continuous &&
                Looping)
            {
                errors.Add(
                    "Continuous and looping playback " +
                    "cannot both be enabled.");
            }

            if (RandomPosition &&
                !Positional)
            {
                errors.Add(
                    "Random positioning requires positional audio.");
            }

            if (Looping &&
                SoundCount != 1)
            {
                errors.Add(
                    "Looping requires exactly one sound.");
            }

            if (Looping &&
                Random)
            {
                errors.Add(
                    "Looping sounds cannot use random playback.");
            }

            if (Looping &&
                RandomPosition)
            {
                errors.Add(
                    "Looping sounds cannot use random positioning.");
            }

            if (Random &&
                SoundCount <= 1)
            {
                errors.Add(
                    "Random playback requires multiple sounds.");
            }

            for (
                int index = 0;
                index < _sounds.Count;
                index++)
            {
                if (!IsValidResRef(
                    _sounds[index],
                    false))
                {
                    errors.Add(
                        "Invalid sound reference at index " +
                        index.ToString(
                            CultureInfo.InvariantCulture) +
                        ": " +
                        _sounds[index]);
                }
            }

            return errors;
        }

        public List<string> GetValidationWarnings()
        {
            EnsureNotDisposed();

            List<string> warnings =
                new List<string>();

            if (!HasSounds)
            {
                warnings.Add(
                    "The sound template contains no audio resources.");
            }

            if (!Active)
            {
                warnings.Add(
                    "The sound template is inactive.");
            }

            if (Volume == 0)
            {
                warnings.Add(
                    "The sound template volume is zero.");
            }

            if (PlaysDuringSpecificHours &&
                EnabledHourCount == 0)
            {
                warnings.Add(
                    "Specific-hour playback is enabled, " +
                    "but no hours have been selected.");
            }

            if (IsRepeating &&
                Interval == 0)
            {
                warnings.Add(
                    "Repeating playback has a zero interval.");
            }

            if (IntervalVariation >
                Interval)
            {
                warnings.Add(
                    "Interval variation exceeds the base interval.");
            }

            if (VolumeVariation >
                Volume)
            {
                warnings.Add(
                    "Volume variation exceeds the base volume.");
            }

            if (PositionSettingsEnabled &&
                MaximumDistance == 0.0F)
            {
                warnings.Add(
                    "Positional audio has a zero maximum distance.");
            }

            if (string.IsNullOrWhiteSpace(
                TemplateResRef))
            {
                warnings.Add(
                    "The sound template has no TemplateResRef.");
            }

            if (string.IsNullOrWhiteSpace(Tag))
            {
                warnings.Add(
                    "The sound template has no tag.");
            }

            return warnings;
        }

        public bool ValidateSound()
        {
            return GetValidationErrors().Count == 0;
        }

        public void Validate()
        {
            List<string> errors =
                GetValidationErrors();

            if (errors.Count == 0)
            {
                return;
            }

            throw new InvalidOperationException(
                string.Join(
                    Environment.NewLine,
                    errors.ToArray()));
        }

        public string GetValidationInformation()
        {
            StringBuilder information =
                new StringBuilder();

            List<string> errors =
                GetValidationErrors();

            List<string> warnings =
                GetValidationWarnings();

            information.AppendLine(
                "Errors: " + errors.Count);

            foreach (string error in errors)
            {
                information.AppendLine(error);
            }

            information.AppendLine(
                "Warnings: " + warnings.Count);

            foreach (string warning in warnings)
            {
                information.AppendLine(warning);
            }

            return information.ToString();
        }

        #endregion

        #region GFF Field System

        private void WriteField(
            string fieldName,
            int fieldType,
            object value)
        {
            if (!_uts.VerifyNodeExists(
                fieldName))
            {
                _uts.AddFieldToStruct(
                    string.Empty,
                    fieldName,
                    fieldType,
                    value);

                return;
            }

            _uts.SetNodeValue(
                fieldName,
                value);
        }

        private void WriteModifiedField(
            string fieldName,
            int fieldType,
            object value)
        {
            if (IsFieldModified(fieldName) ||
                !_uts.VerifyNodeExists(fieldName))
            {
                WriteField(
                    fieldName,
                    fieldType,
                    value);
            }
        }

        private void WriteBooleanField(
            string fieldName,
            bool value)
        {
            WriteModifiedField(
                fieldName,
                0,
                (byte)(value ? 1 : 0));
        }

        public bool HasGFFField(
            string fieldName)
        {
            EnsureNotDisposed();

            return _uts.VerifyNodeExists(
                fieldName);
        }

        private void WriteSoundList()
        {
            bool listExists =
                _uts.VerifyNodeExists(
                    "Sounds");

            if (listExists &&
                !HasSoundListChanges)
            {
                return;
            }

            if (!listExists)
            {
                _uts.AddFieldToStruct(
                    string.Empty,
                    "Sounds",
                    15,
                    new GFFList(0));
            }

            _uts.ClearListElements(
                "Sounds");

            foreach (string sound in _sounds)
            {
                GFF_Struct structure =
                    new GFF_Struct(
                        1,
                        0);

                structure.fields[0] =
                    new GFF_Field(
                        GFFField.GFF_CResRef,
                        "Sound",
                        sound);

                _uts.AddListElement(
                    "Sounds",
                    structure);
            }
        }

        #endregion

        #region GFF Synchronization System

        private void SetGFFNodeValues()
        {
            EnsureNotDisposed();

            Validate();

            WriteModifiedField(
                "TemplateResRef",
                11,
                TemplateResRef);

            if (!_uts.VerifyNodeExists(
                "LocName"))
            {
                _uts.AddFieldToStruct(
                    string.Empty,
                    "LocName",
                    12,
                    new GFFExoLocString(
                        LocalizedName,
                        _nameLang));
            }
            else if (_nameModified)
            {
                _uts.SetCExoLocStringNodeValue(
                    "LocName",
                    LocalizedName,
                    _nameLang);
            }

            WriteModifiedField(
                "Tag",
                10,
                Tag);

            WriteModifiedField(
                "Comment",
                10,
                Comment);

            WriteModifiedField(
                "Volume",
                0,
                Volume);

            WriteModifiedField(
                "VolumeVrtn",
                0,
                VolumeVariation);

            WriteModifiedField(
                "PitchVariation",
                8,
                PitchVariation);

            WriteBooleanField(
                "Positional",
                Positional);

            WriteBooleanField(
                "RandomPosition",
                RandomPosition);

            WriteModifiedField(
                "MinDistance",
                8,
                MinimumDistance);

            WriteModifiedField(
                "MaxDistance",
                8,
                MaximumDistance);

            WriteModifiedField(
                "Elevation",
                8,
                Elevation);

            WriteModifiedField(
                "RandomRangeX",
                8,
                RandomRangeX);

            WriteModifiedField(
                "RandomRangeY",
                8,
                RandomRangeY);

            WriteBooleanField(
                "Active",
                Active);

            WriteModifiedField(
                "Times",
                0,
                checked((byte)PlaybackTimes));

            WriteModifiedField(
                "Hours",
                4,
                HoursMask);

            WriteBooleanField(
                "Continuous",
                Continuous);

            WriteBooleanField(
                "Looping",
                Looping);

            WriteBooleanField(
                "Random",
                Random);

            WriteModifiedField(
                "Interval",
                4,
                Interval);

            WriteModifiedField(
                "IntervalVrtn",
                4,
                IntervalVariation);

            WriteSoundList();
        }

        public void ApplyChanges()
        {
            SetGFFNodeValues();

            CaptureOriginalValues();

            RaiseEvent(ChangesApplied);

            RaiseEvent(SoundChanged);
        }

        public clsUTS BuildResource()
        {
            ApplyChanges();

            return _uts;
        }

        #endregion

        #region File Configuration System

        public void SetEditingFilePath(
            string filePath)
        {
            EnsureNotDisposed();

            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException(
                    "An editing file path is required.",
                    "filePath");
            }

            _editingFilePath =
                Path.GetFullPath(filePath);

            RaiseEvent(SoundChanged);
        }

        public void SetDirectEditMode(
            bool enabled)
        {
            EnsureNotDisposed();

            if (enabled &&
                !HasEditingPath)
            {
                throw new InvalidOperationException(
                    "Direct editing requires a file path.");
            }

            _isDirectEdit = enabled;

            RaiseEvent(SoundChanged);
        }

        public void SetDirectEditMode(
            string filePath)
        {
            SetEditingFilePath(
                filePath);

            SetDirectEditMode(true);
        }

        public void ClearEditingFilePath()
        {
            EnsureNotDisposed();

            _editingFilePath =
                string.Empty;

            _isDirectEdit = false;

            RaiseEvent(SoundChanged);
        }

        #endregion

        #region Saving System

        public void Save()
        {
            EnsureNotDisposed();

            if (!HasEditingPath)
            {
                throw new InvalidOperationException(
                    "No output file path has been specified.");
            }

            Save(
                _editingFilePath,
                true);
        }

        public void Save(
            string filePath)
        {
            Save(
                filePath,
                true);
        }

        public void Save(
            string filePath,
            bool overwrite)
        {
            EnsureNotDisposed();

            string fullPath =
                ValidateOutputPath(
                    filePath,
                    overwrite);

            Validate();

            string directory =
                Path.GetDirectoryName(
                    fullPath);

            string temporaryPath =
                Path.Combine(
                    directory,
                    Guid.NewGuid().ToString("N") +
                    ResourceExtension);

            try
            {
                SetGFFNodeValues();

                _uts.WriteFile(
                    temporaryPath,
                    clsUTS.ResourceSignature);

                if (File.Exists(fullPath))
                {
                    if (!overwrite)
                    {
                        throw new IOException(
                            "The output file already exists.");
                    }

                    File.Replace(
                        temporaryPath,
                        fullPath,
                        null);
                }
                else
                {
                    File.Move(
                        temporaryPath,
                        fullPath);
                }
            }
            finally
            {
                if (File.Exists(temporaryPath))
                {
                    File.Delete(temporaryPath);
                }
            }

            _editingFilePath = fullPath;

            CaptureOriginalValues();

            RaiseEvent(SoundSaved);

            RaiseEvent(SoundChanged);
        }

        public void SaveAs(
            string filePath)
        {
            Save(
                filePath,
                false);
        }

        public void SaveAs(
            string filePath,
            bool overwrite)
        {
            Save(
                filePath,
                overwrite);
        }

        public string SaveToDirectory(
            string directory,
            bool overwrite)
        {
            EnsureNotDisposed();

            if (string.IsNullOrWhiteSpace(directory))
            {
                throw new ArgumentException(
                    "An output directory is required.",
                    "directory");
            }

            string outputPath =
                Path.Combine(
                    directory,
                    SuggestedFileName);

            Save(
                outputPath,
                overwrite);

            return _editingFilePath;
        }

        private static string ValidateOutputPath(
            string filePath,
            bool overwrite)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException(
                    "An output file path is required.",
                    "filePath");
            }

            string fullPath =
                Path.GetFullPath(filePath);

            if (!string.Equals(
                Path.GetExtension(fullPath),
                ResourceExtension,
                StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException(
                    "The output file must use the UTS extension.",
                    "filePath");
            }

            string directory =
                Path.GetDirectoryName(
                    fullPath);

            if (!Directory.Exists(directory))
            {
                throw new DirectoryNotFoundException(
                    directory);
            }

            if (Directory.Exists(fullPath))
            {
                throw new IOException(
                    "The output path is a directory.");
            }

            if (!overwrite &&
                File.Exists(fullPath))
            {
                throw new IOException(
                    "The output file already exists.");
            }

            return fullPath;
        }

        #endregion

        #region Information System

        public string GetEditorTitle()
        {
            return "Sound Editor - KotOR " +
                (IsKotor1 ? "I" : "II");
        }

        public string GetEditorTitle(
            string name)
        {
            return "Sound Editor - " +
                (name ?? string.Empty);
        }

        public string GetSoundListInformation()
        {
            EnsureNotDisposed();

            StringBuilder information =
                new StringBuilder();

            information.AppendLine(
                "Sound Count: " +
                SoundCount);

            for (
                int index = 0;
                index < _sounds.Count;
                index++)
            {
                information.AppendLine(
                    index.ToString("D3") +
                    ": " +
                    _sounds[index]);
            }

            return information.ToString();
        }

        public string GetPositionInformation()
        {
            StringBuilder information =
                new StringBuilder();

            information.AppendLine(
                "Position Mode: " +
                PositionMode);

            information.AppendLine(
                "Positional: " +
                Positional);

            information.AppendLine(
                "Random Position: " +
                RandomPosition);

            information.AppendLine(
                "Minimum Distance: " +
                MinimumDistance);

            information.AppendLine(
                "Maximum Distance: " +
                MaximumDistance);

            information.AppendLine(
                "Elevation: " +
                Elevation);

            information.AppendLine(
                "Random Range X: " +
                RandomRangeX);

            information.AppendLine(
                "Random Range Y: " +
                RandomRangeY);

            return information.ToString();
        }

        public string GetPlaybackInformation()
        {
            StringBuilder information =
                new StringBuilder();

            information.AppendLine(
                "Playback Mode: " +
                PlaybackMode);

            information.AppendLine(
                "Playback Order: " +
                PlaybackOrder);

            information.AppendLine(
                "Volume: " +
                Volume);

            information.AppendLine(
                "Volume Variation: " +
                VolumeVariation);

            information.AppendLine(
                "Pitch Variation: " +
                PitchVariation);

            information.AppendLine(
                "Interval (Raw): " +
                Interval);

            information.AppendLine(
                "Interval Variation (Raw): " +
                IntervalVariation);

            information.AppendLine(
                "Interval (Display): " +
                IntervalDisplayValue);

            information.AppendLine(
                "Interval Variation (Display): " +
                IntervalVariationDisplayValue);

            return information.ToString();
        }

        public string GetScheduleInformation()
        {
            StringBuilder information =
                new StringBuilder();

            information.AppendLine(
                "Active: " +
                Active);

            information.AppendLine(
                "Playback Times: " +
                PlaybackTimes);

            information.AppendLine(
                "Hours Mask: 0x" +
                HoursMask.ToString("X8"));

            information.AppendLine(
                "Enabled Hours: " +
                EnabledHourCount);

            foreach (
                int hour
                in GetEnabledHours())
            {
                information.AppendLine(
                    hour.ToString("D2") +
                    ":00");
            }

            return information.ToString();
        }

        public string GetPreviewInformation()
        {
            EnsureNotDisposed();

            StringBuilder information =
                new StringBuilder();

            information.AppendLine(
                "Preview Player Attached: " +
                HasPreviewPlayer);

            information.AppendLine(
                "Playing: " +
                IsPreviewPlaying);

            information.AppendLine(
                "Paused: " +
                IsPreviewPaused);

            information.AppendLine(
                "Current Sound: " +
                CurrentPreviewSound);

            information.AppendLine(
                "Position: " +
                PreviewPosition);

            information.AppendLine(
                "Duration: " +
                PreviewDuration);

            information.AppendLine(
                "Status: " +
                PreviewStatus);

            information.AppendLine(
                "Progress: " +
                (PreviewProgress * 100.0)
                    .ToString("F2") +
                "%");

            return information.ToString();
        }

        public string GetSoundInformation()
        {
            StringBuilder information =
                new StringBuilder();

            information.AppendLine(
                "Name: " +
                DisplayName);

            information.AppendLine(
                "Template ResRef: " +
                TemplateResRef);

            information.AppendLine(
                "Tag: " +
                Tag);

            information.AppendLine(
                "Language ID: " +
                LanguageID);

            information.AppendLine(
                "Comment: " +
                Comment);

            information.AppendLine();

            information.Append(
                GetSoundListInformation());

            information.AppendLine();

            information.Append(
                GetPositionInformation());

            information.AppendLine();

            information.Append(
                GetPlaybackInformation());

            information.AppendLine();

            information.Append(
                GetScheduleInformation());

            return information.ToString();
        }

        public string GetInformation()
        {
            EnsureNotDisposed();

            StringBuilder information =
                new StringBuilder();

            information.AppendLine(
                "Odyssey Sound Editor");

            information.AppendLine(
                "Game: " +
                GameName);

            information.AppendLine(
                "Editing Path: " +
                EditingFilePath);

            information.AppendLine(
                "Direct Edit: " +
                IsDirectEdit);

            information.AppendLine(
                "Has Changes: " +
                HasChanges);

            information.AppendLine(
                "Valid Resource: " +
                IsValid);

            information.AppendLine();

            information.Append(
                GetSoundInformation());

            information.AppendLine();

            information.Append(
                GetValidationInformation());

            return information.ToString();
        }

        public string GetGFFInformation()
        {
            EnsureNotDisposed();

            return _uts.ToString();
        }

        public void ExportInformation(
            string outputPath)
        {
            File.WriteAllText(
                outputPath,
                GetInformation(),
                Encoding.UTF8);
        }

        public void ExportGFFInformation(
            string outputPath)
        {
            File.WriteAllText(
                outputPath,
                GetGFFInformation(),
                Encoding.UTF8);
        }

        public override string ToString()
        {
            return GetInformation();
        }

        #endregion

        #region Event System

        private void RaiseEvent(
            EventHandler handler)
        {
            if (handler != null)
            {
                handler(
                    this,
                    EventArgs.Empty);
            }
        }

        #endregion

        #region Disposal System

        private void EnsureNotDisposed()
        {
            if (_isDisposed)
            {
                throw new ObjectDisposedException(
                    GetType().FullName);
            }
        }

        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            _isDisposed = true;

            try
            {
                ReleasePreviewPlayer();
            }
            finally
            {
                SoundChanged = null;

                SoundListChanged = null;

                SoundLoaded = null;

                SoundSaved = null;

                ChangesApplied = null;

                ChangesReset = null;

                PlaybackStarted = null;

                StoppedPlaying = null;

                PlaybackPaused = null;

                PlaybackResumed = null;

                GC.SuppressFinalize(this);
            }
        }

        #endregion

        #region SoundSystem Preview Adapter

        private sealed class SoundSystemPreviewAdapter :
            ISoundPreviewPlayer
        {
            #region Backing Fields

            private readonly clsAnimationSoundPlayer _player;

            private readonly bool _ownsPlayer;

            private bool _isDisposed;

            #endregion

            #region Events

            public event EventHandler StoppedPlaying;

            #endregion

            #region Constructors

            public SoundSystemPreviewAdapter(
                clsAnimationSoundPlayer player,
                bool ownsPlayer)
            {
                if (player == null)
                {
                    throw new ArgumentNullException("player");
                }

                _player = player;

                _ownsPlayer = ownsPlayer;

                _player.StoppedPlaying += OnStoppedPlaying;
            }

            #endregion

            #region Playback Properties

            public bool IsPlaying
            {
                get
                {
                    EnsureNotDisposed();

                    return _player.IsPlaying;
                }
            }

            public bool IsPaused
            {
                get
                {
                    EnsureNotDisposed();

                    return _player.IsPaused;
                }
            }

            public string CurrentSound
            {
                get
                {
                    EnsureNotDisposed();

                    return _player.CurrentSoundName
                        ?? string.Empty;
                }
            }

            public float Volume
            {
                get
                {
                    EnsureNotDisposed();

                    return _player.Volume;
                }

                set
                {
                    EnsureNotDisposed();

                    _player.Volume = value;
                }
            }

            public TimeSpan Position
            {
                get
                {
                    EnsureNotDisposed();

                    return _player.Position;
                }
            }

            public TimeSpan Duration
            {
                get
                {
                    EnsureNotDisposed();

                    return _player.Duration;
                }
            }

            #endregion

            #region Playback System

            public bool Play(
                string resourceReference,
                int kotorVersionIndex,
                bool looping)
            {
                EnsureNotDisposed();

                return _player.PlayResRef(
                    resourceReference,
                    kotorVersionIndex,
                    looping);
            }

            public void Stop()
            {
                EnsureNotDisposed();

                _player.StopSound();
            }

            public void Pause()
            {
                EnsureNotDisposed();

                _player.Pause();
            }

            public void Resume()
            {
                EnsureNotDisposed();

                _player.Resume();
            }

            public void Seek(TimeSpan position)
            {
                EnsureNotDisposed();

                _player.Seek(position);
            }

            #endregion

            #region Event System

            private void OnStoppedPlaying()
            {
                if (_isDisposed)
                {
                    return;
                }

                EventHandler handler = StoppedPlaying;

                if (handler != null)
                {
                    handler(this, EventArgs.Empty);
                }
            }

            #endregion

            #region Disposal System

            private void EnsureNotDisposed()
            {
                if (_isDisposed)
                {
                    throw new ObjectDisposedException(
                        GetType().FullName);
                }
            }

            public void Dispose()
            {
                if (_isDisposed)
                {
                    return;
                }

                _isDisposed = true;

                _player.StoppedPlaying -= OnStoppedPlaying;

                try
                {
                    if (_ownsPlayer)
                    {
                        _player.Dispose();
                    }
                }
                finally
                {
                    StoppedPlaying = null;
                }

                GC.SuppressFinalize(this);
            }

            #endregion
        }

        #endregion

        #region SoundSystem Integration

        public void InitializePreviewPlayer(
            string gameDirectory)
        {
            InitializePreviewPlayer(
                gameDirectory,
                true);
        }

        public void InitializePreviewPlayer(
            string gameDirectory,
            bool useOverrideFiles)
        {
            EnsureNotDisposed();

            if (string.IsNullOrWhiteSpace(gameDirectory))
            {
                throw new ArgumentException(
                    "A game directory is required.",
                    "gameDirectory");
            }

            string fullPath =
                Path.GetFullPath(gameDirectory);

            if (!Directory.Exists(fullPath))
            {
                throw new DirectoryNotFoundException(
                    fullPath);
            }

            clsAnimationSoundPlayer player =
                new clsAnimationSoundPlayer();

            SoundSystemPreviewAdapter adapter = null;

            try
            {
                player.Initialize();

                player.ConfigureGame(
                    fullPath,
                    _kotorVersionIndex,
                    useOverrideFiles);

                adapter =
                    new SoundSystemPreviewAdapter(
                        player,
                        true);

                AttachPreviewPlayer(
                    adapter,
                    true);

                _gameDirectory = fullPath;

                _useOverrideFiles = useOverrideFiles;
            }
            catch
            {
                if (adapter != null)
                {
                    adapter.Dispose();
                }
                else
                {
                    player.Dispose();
                }

                throw;
            }
        }

        public void AttachSoundSystemPlayer(
            clsAnimationSoundPlayer player)
        {
            AttachSoundSystemPlayer(
                player,
                false);
        }

        public void AttachSoundSystemPlayer(
            clsAnimationSoundPlayer player,
            bool takeOwnership)
        {
            EnsureNotDisposed();

            if (player == null)
            {
                throw new ArgumentNullException(
                    "player");
            }

            SoundSystemPreviewAdapter adapter =
                new SoundSystemPreviewAdapter(
                    player,
                    takeOwnership);

            try
            {
                AttachPreviewPlayer(
                    adapter,
                    true);
            }
            catch
            {
                adapter.Dispose();

                throw;
            }
        }

        public void ShutdownPreviewPlayer()
        {
            EnsureNotDisposed();

            DetachPreviewPlayer();
        }

        #endregion
    }
}