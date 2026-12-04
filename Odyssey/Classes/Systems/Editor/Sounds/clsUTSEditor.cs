// Odyssey SDK: clsUTSEditor.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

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
    /// <summary>Provides uts editor functionality in the Odyssey.Classes.Systems.Editor.Sounds namespace.</summary>
    public sealed class clsUTSEditor : IDisposable
    {
        #region Constants

        /// <summary>Stores the resource extension.</summary>
        public const string ResourceExtension = ".uts";

        /// <summary>Stores the maximum res ref length.</summary>
        public const int MaximumResRefLength = 16;

        /// <summary>Stores the hours per day.</summary>
        public const int HoursPerDay = 24;

        /// <summary>Stores the all hours mask.</summary>
        public const uint AllHoursMask = 0x00FFFFFF;

        /// <summary>Stores the default language id.</summary>
        public const int DefaultLanguageID = 0;

        /// <summary>Stores the maximum volume.</summary>
        public const int MaximumVolume = 127;

        /// <summary>Stores the maximum volume variation.</summary>
        public const int MaximumVolumeVariation = 127;

        /// <summary>Stores the interval display scale.</summary>
        public const decimal IntervalDisplayScale = 0.01M;

        #endregion

        #region Backing Fields

        /// <summary>Stores the uts.</summary>
        private readonly clsUTS _uts;

        /// <summary>Stores the dialog tlk.</summary>
        private readonly clsDialogTlk _dialogTlk;

        /// <summary>Stores the kotor version index.</summary>
        private readonly int _kotorVersionIndex;

        /// <summary>Stores the values.</summary>
        private readonly Dictionary<string, object> _values =
            new Dictionary<string, object>(
                StringComparer.Ordinal);

        /// <summary>Stores the original values.</summary>
        private readonly Dictionary<string, object> _originalValues =
            new Dictionary<string, object>(
                StringComparer.Ordinal);

        /// <summary>Stores the sounds.</summary>
        private readonly List<string> _sounds =
            new List<string>();

        /// <summary>Stores the original sounds.</summary>
        private readonly List<string> _originalSounds =
            new List<string>();

        /// <summary>Stores the preview player.</summary>
        private ISoundPreviewPlayer _previewPlayer;

        /// <summary>Stores the owns preview player.</summary>
        private bool _ownsPreviewPlayer;

        /// <summary>Stores the is disposed.</summary>
        private bool _isDisposed;

        /// <summary>Stores the is direct edit.</summary>
        private bool _isDirectEdit;

        /// <summary>Stores the name modified.</summary>
        private bool _nameModified;

        /// <summary>Stores the name lang.</summary>
        private int _nameLang = DefaultLanguageID;

        /// <summary>Stores the editing file path.</summary>
        private string _editingFilePath = string.Empty;

        /// <summary>Stores the project path.</summary>
        private string _projectPath = string.Empty;

        /// <summary>Stores the game directory.</summary>
        private string _gameDirectory = string.Empty;

        /// <summary>Stores the use override files.</summary>
        private bool _useOverrideFiles = true;

        #endregion

        #region Events

        /// <summary>Notifies subscribers about the sound changed.</summary>
        public event EventHandler SoundChanged;

        /// <summary>Notifies subscribers about the sound list changed.</summary>
        public event EventHandler SoundListChanged;

        /// <summary>Notifies subscribers about the sound loaded.</summary>
        public event EventHandler SoundLoaded;

        /// <summary>Notifies subscribers about the sound saved.</summary>
        public event EventHandler SoundSaved;

        /// <summary>Notifies subscribers about the changes applied.</summary>
        public event EventHandler ChangesApplied;

        /// <summary>Notifies subscribers about the changes reset.</summary>
        public event EventHandler ChangesReset;

        /// <summary>Notifies subscribers about the playback started.</summary>
        public event EventHandler PlaybackStarted;

        /// <summary>Notifies subscribers about the stopped playing.</summary>
        public event EventHandler StoppedPlaying;

        /// <summary>Notifies subscribers about the playback paused.</summary>
        public event EventHandler PlaybackPaused;

        /// <summary>Notifies subscribers about the playback resumed.</summary>
        public event EventHandler PlaybackResumed;

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>clsUTSEditor</c>.</summary>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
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

        /// <summary>Initializes a new instance of <c>clsUTSEditor</c>.</summary>
        /// <param name="sound">The sound value.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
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

        /// <summary>Initializes a new instance of <c>clsUTSEditor</c>.</summary>
        /// <param name="sound">The sound value.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <param name="dialogTlk">The dialog tlk value.</param>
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

        /// <summary>Initializes a new instance of <c>clsUTSEditor</c>.</summary>
        /// <param name="sound">The sound value.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <param name="isDirectEdit">The is direct edit value.</param>
        /// <param name="editingPath">The editing path value.</param>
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

        /// <summary>Initializes a new instance of <c>clsUTSEditor</c>.</summary>
        /// <param name="sound">The sound value.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <param name="dialogTlk">The dialog tlk value.</param>
        /// <param name="isDirectEdit">The is direct edit value.</param>
        /// <param name="editingPath">The editing path value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: sound.</exception>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: kotorVersionIndex.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: Direct editing requires a file path..</exception>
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

        /// <summary>Initializes a new instance of <c>clsUTSEditor</c>.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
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

        /// <summary>Initializes a new instance of <c>clsUTSEditor</c>.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <param name="dialogTlk">The dialog tlk value.</param>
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

        /// <summary>Initializes a new instance of <c>clsUTSEditor</c>.</summary>
        /// <param name="resourceData">The resource data bytes.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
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

        /// <summary>Initializes a new instance of <c>clsUTSEditor</c>.</summary>
        /// <param name="resourceData">The resource data bytes.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <param name="dialogTlk">The dialog tlk value.</param>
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

        /// <summary>Initializes a new instance of <c>clsUTSEditor</c>.</summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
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

        /// <summary>Initializes a new instance of <c>clsUTSEditor</c>.</summary>
        /// <param name="sound">The sound value.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <param name="gameDirectory">The root directory of the selected game installation.</param>
        /// <param name="useOverrideFiles">The use override files value.</param>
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

        /// <summary>Initializes a new instance of <c>clsUTSEditor</c>.</summary>
        /// <param name="sound">The sound value.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <param name="dialogTlk">The dialog tlk value.</param>
        /// <param name="gameDirectory">The root directory of the selected game installation.</param>
        /// <param name="useOverrideFiles">The use override files value.</param>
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

        /// <summary>Initializes a new instance of <c>clsUTSEditor</c>.</summary>
        /// <param name="sound">The sound value.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <param name="previewPlayer">The preview player value.</param>
        /// <param name="takeOwnership">The take ownership value.</param>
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

        /// <summary>Initializes a new instance of <c>clsUTSEditor</c>.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <param name="gameDirectory">The root directory of the selected game installation.</param>
        /// <param name="useOverrideFiles">The use override files value.</param>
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

        /// <summary>Gets the uts.</summary>
        public clsUTS UTS
        {
            get { return _uts; }
        }

        /// <summary>Gets the dialog tlk.</summary>
        public clsDialogTlk DialogTlk
        {
            get { return _dialogTlk; }
        }

        /// <summary>Gets whether this object has talk table.</summary>
        public bool HasTalkTable
        {
            get { return _dialogTlk != null; }
        }

        /// <summary>Gets the kotor version index.</summary>
        public int KotorVersionIndex
        {
            get { return _kotorVersionIndex; }
        }

        /// <summary>Gets whether the kotor1 condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsKotor1
        {
            get { return _kotorVersionIndex == 0; }
        }

        /// <summary>Gets whether the kotor2 condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsKotor2
        {
            get { return _kotorVersionIndex == 1; }
        }

        /// <summary>Gets whether the disposed condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsDisposed
        {
            get { return _isDisposed; }
        }

        /// <summary>Gets the game name.</summary>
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

        /// <summary>Gets the editing file path.</summary>
        public string EditingFilePath
        {
            get { return _editingFilePath; }
        }

        /// <summary>Gets the editing file name.</summary>
        public string EditingFileName
        {
            get
            {
                return Path.GetFileName(
                    _editingFilePath);
            }
        }

        /// <summary>Gets the editing directory.</summary>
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

        /// <summary>Gets whether this object has editing path.</summary>
        public bool HasEditingPath
        {
            get
            {
                return !string.IsNullOrWhiteSpace(
                    _editingFilePath);
            }
        }

        /// <summary>Gets the editing file exists.</summary>
        public bool EditingFileExists
        {
            get
            {
                return HasEditingPath &&
                    File.Exists(_editingFilePath);
            }
        }

        /// <summary>Gets whether the direct edit condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsDirectEdit
        {
            get { return _isDirectEdit; }
        }

        /// <summary>Gets whether the save game mode condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsSaveGameMode
        {
            get { return _isDirectEdit; }
        }

        /// <summary>Gets the project path.</summary>
        public string ProjectPath
        {
            get { return _projectPath; }
        }

        /// <summary>Gets the game directory.</summary>
        public string GameDirectory
        {
            get { return _gameDirectory; }
        }

        /// <summary>Gets the use override files.</summary>
        public bool UseOverrideFiles
        {
            get { return _useOverrideFiles; }
        }

        /// <summary>Gets whether this object has changes.</summary>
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

        /// <summary>Gets whether the valid condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsValid
        {
            get
            {
                return !_isDisposed &&
                    ValidateSound();
            }
        }

        /// <summary>Gets the can save.</summary>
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

        /// <summary>Gets or sets the template res ref.</summary>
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

        /// <summary>Gets or sets the localized name.</summary>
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

        /// <summary>Gets or sets the name.</summary>
        public string Name
        {
            get { return LocalizedName; }
            set { LocalizedName = value; }
        }

        /// <summary>Gets or sets the tag.</summary>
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

        /// <summary>Gets or sets the comment.</summary>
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

        /// <summary>Gets or sets the active.</summary>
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

        /// <summary>Gets or sets the name lang.</summary>
        public int NameLang
        {
            get { return _nameLang; }
            set { SetLanguageID(value); }
        }

        /// <summary>Gets or sets the language id.</summary>
        public int LanguageID
        {
            get { return _nameLang; }
            set { SetLanguageID(value); }
        }

        /// <summary>Gets the display name.</summary>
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

        /// <summary>Gets the suggested file name.</summary>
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

        /// <summary>Gets or sets the volume.</summary>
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

        /// <summary>Gets or sets the volume variation.</summary>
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

        /// <summary>Gets or sets the pitch variation.</summary>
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

        /// <summary>Gets or sets the volume percentage.</summary>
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

        /// <summary>Gets or sets the volume variation percentage.</summary>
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

        /// <summary>Gets or sets the pitch variation percentage.</summary>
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

        /// <summary>Gets or sets the positional.</summary>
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

        /// <summary>Gets or sets the random position.</summary>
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

        /// <summary>Gets or sets the position mode.</summary>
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

        /// <summary>Gets or sets the minimum distance.</summary>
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

        /// <summary>Gets or sets the maximum distance.</summary>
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

        /// <summary>Gets or sets the elevation.</summary>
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

        /// <summary>Gets or sets the random range x.</summary>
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

        /// <summary>Gets or sets the random range y.</summary>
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

        /// <summary>Gets the plays everywhere.</summary>
        public bool PlaysEverywhere
        {
            get
            {
                return PositionMode ==
                    SoundPositionMode.Everywhere;
            }
        }

        /// <summary>Gets the plays at specific position.</summary>
        public bool PlaysAtSpecificPosition
        {
            get
            {
                return PositionMode ==
                    SoundPositionMode.SpecificPosition;
            }
        }

        /// <summary>Gets the plays at random position.</summary>
        public bool PlaysAtRandomPosition
        {
            get
            {
                return PositionMode ==
                    SoundPositionMode.RandomPosition;
            }
        }

        /// <summary>Gets the position settings enabled.</summary>
        public bool PositionSettingsEnabled
        {
            get { return !PlaysEverywhere; }
        }

        /// <summary>Gets the random range settings enabled.</summary>
        public bool RandomRangeSettingsEnabled
        {
            get { return PlaysAtRandomPosition; }
        }

        #endregion

        #region Playback Behaviour Properties

        /// <summary>Gets or sets the continuous.</summary>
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

        /// <summary>Gets or sets the looping.</summary>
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

        /// <summary>Gets or sets the random.</summary>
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

        /// <summary>Gets or sets the playback mode.</summary>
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

        /// <summary>Gets or sets the playback order.</summary>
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

        /// <summary>Gets the plays once.</summary>
        public bool PlaysOnce
        {
            get
            {
                return PlaybackMode ==
                    SoundPlaybackMode.Once;
            }
        }

        /// <summary>Gets whether the repeating condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsRepeating
        {
            get
            {
                return PlaybackMode ==
                    SoundPlaybackMode.Repeating;
            }
        }

        /// <summary>Gets whether the looping condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsLooping
        {
            get { return Looping; }
        }

        /// <summary>Gets whether the sequential condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsSequential
        {
            get { return !Random; }
        }

        /// <summary>Gets whether the random playback condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsRandomPlayback
        {
            get { return Random; }
        }

        /// <summary>Gets the can loop.</summary>
        public bool CanLoop
        {
            get { return SoundCount == 1; }
        }

        /// <summary>Gets the can randomize playback.</summary>
        public bool CanRandomizePlayback
        {
            get
            {
                return SoundCount > 1 &&
                    !Looping;
            }
        }

        /// <summary>Gets the can randomize position.</summary>
        public bool CanRandomizePosition
        {
            get { return !Looping; }
        }

        /// <summary>Gets the interval settings enabled.</summary>
        public bool IntervalSettingsEnabled
        {
            get { return IsRepeating; }
        }

        /// <summary>Gets the variation settings enabled.</summary>
        public bool VariationSettingsEnabled
        {
            get { return !Looping; }
        }

        #endregion

        #region Playback Interval Properties

        /// <summary>Gets or sets the interval.</summary>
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

        /// <summary>Gets or sets the interval variation.</summary>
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

        /// <summary>Gets or sets the interval display value.</summary>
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

        /// <summary>Gets or sets the interval variation display value.</summary>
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

        /// <summary>Gets or sets the playback times.</summary>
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

        /// <summary>Gets or sets the hours mask.</summary>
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

        /// <summary>Gets the plays during day.</summary>
        public bool PlaysDuringDay
        {
            get
            {
                return PlaybackTimes ==
                    SoundPlaybackTimes.Day;
            }
        }

        /// <summary>Gets the plays during night.</summary>
        public bool PlaysDuringNight
        {
            get
            {
                return PlaybackTimes ==
                    SoundPlaybackTimes.Night;
            }
        }

        /// <summary>Gets the plays at all times.</summary>
        public bool PlaysAtAllTimes
        {
            get
            {
                return PlaybackTimes ==
                    SoundPlaybackTimes.AllTimes;
            }
        }

        /// <summary>Gets the plays during specific hours.</summary>
        public bool PlaysDuringSpecificHours
        {
            get
            {
                return PlaybackTimes ==
                    SoundPlaybackTimes.SpecificHours;
            }
        }

        /// <summary>Gets the hour settings enabled.</summary>
        public bool HourSettingsEnabled
        {
            get { return PlaysDuringSpecificHours; }
        }

        /// <summary>Gets the enabled hour count.</summary>
        public int EnabledHourCount
        {
            get
            {
                return GetEnabledHours().Length;
            }
        }

        #endregion

        #region Sound List Properties

        /// <summary>Gets the sounds.</summary>
        public IList<string> Sounds
        {
            get
            {
                EnsureNotDisposed();

                return _sounds.AsReadOnly();
            }
        }

        /// <summary>Gets the sound count.</summary>
        public int SoundCount
        {
            get { return _sounds.Count; }
        }

        /// <summary>Gets whether this object has sounds.</summary>
        public bool HasSounds
        {
            get { return _sounds.Count > 0; }
        }

        /// <summary>Gets whether this object has multiple sounds.</summary>
        public bool HasMultipleSounds
        {
            get { return _sounds.Count > 1; }
        }

        /// <summary>Gets whether this object has sound list changes.</summary>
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

        /// <summary>Gets the preview player.</summary>
        public ISoundPreviewPlayer PreviewPlayer
        {
            get { return _previewPlayer; }
        }

        /// <summary>Gets whether this object has preview player.</summary>
        public bool HasPreviewPlayer
        {
            get { return _previewPlayer != null; }
        }

        /// <summary>Gets the owns preview player.</summary>
        public bool OwnsPreviewPlayer
        {
            get { return _ownsPreviewPlayer; }
        }

        /// <summary>Gets whether the preview playing condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsPreviewPlaying
        {
            get
            {
                return _previewPlayer != null &&
                    _previewPlayer.IsPlaying;
            }
        }

        /// <summary>Gets whether the preview paused condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsPreviewPaused
        {
            get
            {
                return _previewPlayer != null &&
                    _previewPlayer.IsPaused;
            }
        }

        /// <summary>Gets the current preview sound.</summary>
        public string CurrentPreviewSound
        {
            get
            {
                return _previewPlayer == null
                    ? string.Empty
                    : _previewPlayer.CurrentSound;
            }
        }

        /// <summary>Gets the preview position.</summary>
        public TimeSpan PreviewPosition
        {
            get
            {
                return _previewPlayer == null
                    ? TimeSpan.Zero
                    : _previewPlayer.Position;
            }
        }

        /// <summary>Gets the preview duration.</summary>
        public TimeSpan PreviewDuration
        {
            get
            {
                return _previewPlayer == null
                    ? TimeSpan.Zero
                    : _previewPlayer.Duration;
            }
        }

        /// <summary>Gets or sets the preview volume.</summary>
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

        /// <summary>Gets the preview progress.</summary>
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

        /// <summary>Gets the preview status.</summary>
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

        /// <summary>Gets value.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <typeparam name="T">The type used for T.</typeparam>
        /// <returns>The value of <c>(T)value</c>.</returns>
        /// <exception cref="InvalidOperationException">An explicit validation or operation check in this member fails.</exception>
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

        /// <summary>Sets value.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <param name="value">The value value.</param>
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

        /// <summary>Reads value.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <param name="defaultValue">The default value value.</param>
        /// <returns>The resulting <c>object</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Reads string.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private string ReadString(
            string fieldName)
        {
            return Convert.ToString(
                ReadValue(
                    fieldName,
                    string.Empty))
                ?? string.Empty;
        }

        /// <summary>Reads byte.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <returns>The value of <c>Convert.ToByte( ReadValue( fieldName, (byte)0))</c>.</returns>
        private byte ReadByte(
            string fieldName)
        {
            return Convert.ToByte(
                ReadValue(
                    fieldName,
                    (byte)0));
        }

        /// <summary>Reads u int32.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <returns>The value of <c>Convert.ToUInt32( ReadValue( fieldName, (uint)0))</c>.</returns>
        private uint ReadUInt32(
            string fieldName)
        {
            return Convert.ToUInt32(
                ReadValue(
                    fieldName,
                    (uint)0));
        }

        /// <summary>Reads int32.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <returns>The value of <c>Convert.ToInt32( ReadValue( fieldName, 0))</c>.</returns>
        private int ReadInt32(
            string fieldName)
        {
            return Convert.ToInt32(
                ReadValue(
                    fieldName,
                    0));
        }

        /// <summary>Reads single.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <returns>The value of <c>Convert.ToSingle( ReadValue( fieldName, 0.0F))</c>.</returns>
        private float ReadSingle(
            string fieldName)
        {
            return Convert.ToSingle(
                ReadValue(
                    fieldName,
                    0.0F));
        }

        /// <summary>Reads boolean.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <returns>The value of <c>ReadByte(fieldName) != 0</c>.</returns>
        private bool ReadBoolean(
            string fieldName)
        {
            return ReadByte(fieldName) != 0;
        }

        /// <summary>Reads localized name.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Performs the setup operation.</summary>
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

        /// <summary>Loads sound list.</summary>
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

        /// <summary>Reloads the current object.</summary>
        public void Reload()
        {
            EnsureNotDisposed();

            StopSound();

            Setup();
        }

        #endregion

        #region Identity and Language System

        /// <summary>Sets sound identity.</summary>
        /// <param name="resourceReference">The resource reference value.</param>
        /// <param name="tag">The tag value.</param>
        /// <param name="name">The name value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: Invalid sound template resource reference..</exception>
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

        /// <summary>Sets sound name.</summary>
        /// <param name="name">The name value.</param>
        public void SetSoundName(
            string name)
        {
            LocalizedName = name;
        }

        /// <summary>Sets sound name.</summary>
        /// <param name="name">The name value.</param>
        /// <param name="languageID">The language id value.</param>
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

        /// <summary>Sets language id.</summary>
        /// <param name="languageID">The language id value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: languageID.</exception>
        /// <exception cref="InvalidOperationException">An explicit validation or operation check in this member fails.</exception>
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

        /// <summary>Resets language id.</summary>
        public void ResetLanguageID()
        {
            SetLanguageID(
                DefaultLanguageID);
        }

        /// <summary>Clears comment.</summary>
        public void ClearComment()
        {
            Comment = string.Empty;
        }

        #endregion

        #region Volume and Pitch System

        /// <summary>Sets volume.</summary>
        /// <param name="volume">The volume value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: volume.</exception>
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

        /// <summary>Sets volume variation.</summary>
        /// <param name="variation">The variation value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: variation.</exception>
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

        /// <summary>Sets volume percentage.</summary>
        /// <param name="percentage">The percentage value.</param>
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

        /// <summary>Sets volume variation percentage.</summary>
        /// <param name="percentage">The percentage value.</param>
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

        /// <summary>Sets pitch variation percentage.</summary>
        /// <param name="percentage">The percentage value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: percentage.</exception>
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

        /// <summary>Configures volume.</summary>
        /// <param name="volume">The volume value.</param>
        /// <param name="variation">The variation value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: volume; variation.</exception>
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

        /// <summary>Resets variations.</summary>
        public void ResetVariations()
        {
            VolumeVariation = 0;

            PitchVariation = 0.0F;

            IntervalVariation = 0;
        }

        /// <summary>Validates percentage.</summary>
        /// <param name="percentage">The percentage value.</param>
        /// <param name="parameterName">The parameter name value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit validation or operation check in this member fails.</exception>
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

        /// <summary>Sets position mode.</summary>
        /// <param name="positionMode">The position mode value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: positionMode.</exception>
        /// <exception cref="InvalidOperationException">An explicit check fails: Looping sounds cannot use random positioning..</exception>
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

        /// <summary>Sets plays everywhere.</summary>
        public void SetPlaysEverywhere()
        {
            SetPositionMode(
                SoundPositionMode.Everywhere);
        }

        /// <summary>Sets specific position.</summary>
        public void SetSpecificPosition()
        {
            SetPositionMode(
                SoundPositionMode.SpecificPosition);
        }

        /// <summary>Sets random position.</summary>
        public void SetRandomPosition()
        {
            SetPositionMode(
                SoundPositionMode.RandomPosition);
        }

        /// <summary>Configures distance.</summary>
        /// <param name="minimumDistance">The minimum distance value.</param>
        /// <param name="maximumDistance">The maximum distance value.</param>
        /// <exception cref="ArgumentException">An explicit validation or operation check in this member fails.</exception>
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

        /// <summary>Configures random range.</summary>
        /// <param name="rangeX">The range x value.</param>
        /// <param name="rangeY">The range y value.</param>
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

        /// <summary>Configures specific position.</summary>
        /// <param name="minimumDistance">The minimum distance value.</param>
        /// <param name="maximumDistance">The maximum distance value.</param>
        /// <param name="elevation">The elevation value.</param>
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

        /// <summary>Configures random position.</summary>
        /// <param name="minimumDistance">The minimum distance value.</param>
        /// <param name="maximumDistance">The maximum distance value.</param>
        /// <param name="elevation">The elevation value.</param>
        /// <param name="rangeX">The range x value.</param>
        /// <param name="rangeY">The range y value.</param>
        /// <exception cref="InvalidOperationException">An explicit check fails: Looping sounds cannot use random positioning..</exception>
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

        /// <summary>Resets position settings.</summary>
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

        /// <summary>Sets playback mode.</summary>
        /// <param name="playbackMode">The playback mode value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: playbackMode.</exception>
        /// <exception cref="InvalidOperationException">An explicit check fails: Looping requires exactly one sound..</exception>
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

        /// <summary>Sets playback order.</summary>
        /// <param name="playbackOrder">The playback order value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: playbackOrder.</exception>
        /// <exception cref="InvalidOperationException">An explicit validation or operation check in this member fails.</exception>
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

        /// <summary>Sets play once.</summary>
        public void SetPlayOnce()
        {
            SetPlaybackMode(
                SoundPlaybackMode.Once);
        }

        /// <summary>Sets repeating.</summary>
        public void SetRepeating()
        {
            SetPlaybackMode(
                SoundPlaybackMode.Repeating);
        }

        /// <summary>Sets looping.</summary>
        public void SetLooping()
        {
            SetPlaybackMode(
                SoundPlaybackMode.Looping);
        }

        /// <summary>Sets sequential playback.</summary>
        public void SetSequentialPlayback()
        {
            SetPlaybackOrder(
                SoundPlaybackOrder.Sequential);
        }

        /// <summary>Sets random playback.</summary>
        public void SetRandomPlayback()
        {
            SetPlaybackOrder(
                SoundPlaybackOrder.Random);
        }

        /// <summary>Normalizes playback settings.</summary>
        public void NormalizePlaybackSettings()
        {
            EnsureNotDisposed();

            NormalizePlaybackSettingsCore();

            RaiseEvent(SoundChanged);
        }

        /// <summary>Normalizes playback settings core.</summary>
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

        /// <summary>Converts display interval to raw.</summary>
        /// <param name="displayValue">The display value value.</param>
        /// <returns>The value of <c>decimal.ToUInt32(rawValue)</c>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: displayValue.</exception>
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

        /// <summary>Converts raw interval to display.</summary>
        /// <param name="rawValue">The raw value value.</param>
        /// <returns>The value of <c>rawValue * IntervalDisplayScale</c>.</returns>
        public static decimal ConvertRawIntervalToDisplay(
            uint rawValue)
        {
            return rawValue *
                IntervalDisplayScale;
        }

        /// <summary>Configures interval.</summary>
        /// <param name="interval">The interval value.</param>
        /// <param name="intervalVariation">The interval variation value.</param>
        public void ConfigureInterval(
            uint interval,
            uint intervalVariation)
        {
            Interval = interval;

            IntervalVariation =
                intervalVariation;
        }

        /// <summary>Configures display interval.</summary>
        /// <param name="interval">The interval value.</param>
        /// <param name="intervalVariation">The interval variation value.</param>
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

        /// <summary>Resets interval.</summary>
        public void ResetInterval()
        {
            Interval = 0;

            IntervalVariation = 0;
        }

        #endregion

        #region Playback Schedule System

        /// <summary>Sets playback times.</summary>
        /// <param name="playbackTimes">The playback times value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: playbackTimes.</exception>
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

        /// <summary>Sets play during day.</summary>
        public void SetPlayDuringDay()
        {
            SetPlaybackTimes(
                SoundPlaybackTimes.Day);
        }

        /// <summary>Sets play during night.</summary>
        public void SetPlayDuringNight()
        {
            SetPlaybackTimes(
                SoundPlaybackTimes.Night);
        }

        /// <summary>Sets play at all times.</summary>
        public void SetPlayAtAllTimes()
        {
            SetPlaybackTimes(
                SoundPlaybackTimes.AllTimes);
        }

        /// <summary>Sets play during specific hours.</summary>
        public void SetPlayDuringSpecificHours()
        {
            SetPlaybackTimes(
                SoundPlaybackTimes.SpecificHours);
        }

        /// <summary>Evaluates the IsValidHour predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="hour">The hour value.</param>
        /// <returns>The value of <c>hour &gt;= 0 &amp;&amp; hour &lt; HoursPerDay</c>.</returns>
        public static bool IsValidHour(
            int hour)
        {
            return hour >= 0 &&
                hour < HoursPerDay;
        }

        /// <summary>Validates hour.</summary>
        /// <param name="hour">The hour value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: hour.</exception>
        private static void ValidateHour(
            int hour)
        {
            if (!IsValidHour(hour))
            {
                throw new ArgumentOutOfRangeException(
                    "hour");
            }
        }

        /// <summary>Evaluates the IsHourEnabled predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="hour">The hour value.</param>
        /// <returns>The value of <c>(HoursMask &amp; mask) != 0</c>.</returns>
        public bool IsHourEnabled(
            int hour)
        {
            ValidateHour(hour);

            uint mask =
                1U << hour;

            return (HoursMask & mask) != 0;
        }

        /// <summary>Sets hour enabled.</summary>
        /// <param name="hour">The hour value.</param>
        /// <param name="enabled">The enabled value.</param>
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

        /// <summary>Performs the enable hour operation.</summary>
        /// <param name="hour">The hour value.</param>
        public void EnableHour(
            int hour)
        {
            SetHourEnabled(
                hour,
                true);
        }

        /// <summary>Performs the disable hour operation.</summary>
        /// <param name="hour">The hour value.</param>
        public void DisableHour(
            int hour)
        {
            SetHourEnabled(
                hour,
                false);
        }

        /// <summary>Performs the toggle hour operation.</summary>
        /// <param name="hour">The hour value.</param>
        public void ToggleHour(
            int hour)
        {
            SetHourEnabled(
                hour,
                !IsHourEnabled(hour));
        }

        /// <summary>Performs the enable all hours operation.</summary>
        public void EnableAllHours()
        {
            HoursMask = AllHoursMask;
        }

        /// <summary>Performs the disable all hours operation.</summary>
        public void DisableAllHours()
        {
            HoursMask = 0;
        }

        /// <summary>Performs the invert hours operation.</summary>
        public void InvertHours()
        {
            HoursMask =
                (HoursMask ^ AllHoursMask) &
                AllHoursMask;
        }

        /// <summary>Gets enabled hours.</summary>
        /// <returns>The value of <c>hours.ToArray()</c>.</returns>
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

        /// <summary>Gets disabled hours.</summary>
        /// <returns>The value of <c>hours.ToArray()</c>.</returns>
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

        /// <summary>Creates hours mask.</summary>
        /// <param name="hours">The hours value.</param>
        /// <returns>The value of <c>mask</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: hours.</exception>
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

        /// <summary>Sets enabled hours.</summary>
        /// <param name="hours">The hours value.</param>
        public void SetEnabledHours(
            IEnumerable<int> hours)
        {
            HoursMask =
                CreateHoursMask(hours);
        }

        /// <summary>Configures specific hours.</summary>
        /// <param name="hours">The hours value.</param>
        public void ConfigureSpecificHours(
            IEnumerable<int> hours)
        {
            uint mask =
                CreateHoursMask(hours);

            HoursMask = mask;

            SetPlayDuringSpecificHours();
        }

        /// <summary>Configures hour range.</summary>
        /// <param name="startHour">The start hour value.</param>
        /// <param name="endHour">The end hour value.</param>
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

        /// <summary>Evaluates the IsScheduledToPlay predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="hour">The hour value.</param>
        /// <param name="isDaytime">The is daytime value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Evaluates the IsValidResRef predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="resourceReference">The resource reference value.</param>
        /// <param name="allowEmpty">The allow empty value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Normalizes sound reference.</summary>
        /// <param name="resourceReference">The resource reference value.</param>
        /// <returns>The value of <c>value</c>.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: A sound resource reference is required.; resourceReference.</exception>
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

        /// <summary>Gets sound.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>_sounds[index]</c>.</returns>
        public string GetSound(
            int index)
        {
            EnsureNotDisposed();

            ValidateSoundIndex(index);

            return _sounds[index];
        }

        /// <summary>Gets sounds.</summary>
        /// <returns>The value of <c>_sounds.ToArray()</c>.</returns>
        public string[] GetSounds()
        {
            EnsureNotDisposed();

            return _sounds.ToArray();
        }

        /// <summary>Gets sound file name.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>GetSound(index) + &quot;.wav&quot;</c>.</returns>
        public string GetSoundFileName(
            int index)
        {
            return GetSound(index) +
                ".wav";
        }

        /// <summary>Performs the index of sound operation.</summary>
        /// <param name="resourceReference">The resource reference value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Evaluates the ContainsSound predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="resourceReference">The resource reference value.</param>
        /// <returns>The value of <c>IndexOfSound( resourceReference) &gt;= 0</c>.</returns>
        public bool ContainsSound(
            string resourceReference)
        {
            return IndexOfSound(
                resourceReference) >= 0;
        }

        /// <summary>Performs the count sound occurrences operation.</summary>
        /// <param name="resourceReference">The resource reference value.</param>
        /// <returns>The value of <c>count</c>.</returns>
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

        /// <summary>Adds sound.</summary>
        /// <param name="resourceReference">The resource reference value.</param>
        /// <returns>The value of <c>index</c>.</returns>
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

        /// <summary>Attempts to add sound.</summary>
        /// <param name="resourceReference">The resource reference value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Adds sounds.</summary>
        /// <param name="resourceReferences">The resource references value.</param>
        /// <returns>The value of <c>pendingSounds.Count</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: resourceReferences.</exception>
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

        /// <summary>Inserts sound.</summary>
        /// <param name="index">The index value.</param>
        /// <param name="resourceReference">The resource reference value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: index.</exception>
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

        /// <summary>Replaces sound.</summary>
        /// <param name="index">The index value.</param>
        /// <param name="resourceReference">The resource reference value.</param>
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

        /// <summary>Sets sounds.</summary>
        /// <param name="resourceReferences">The resource references value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: resourceReferences.</exception>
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

        /// <summary>Removes sound at.</summary>
        /// <param name="index">The index value.</param>
        public void RemoveSoundAt(
            int index)
        {
            EnsureNotDisposed();

            ValidateSoundIndex(index);

            _sounds.RemoveAt(index);

            NotifySoundListChanged();
        }

        /// <summary>Removes sound.</summary>
        /// <param name="resourceReference">The resource reference value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Removes all occurrences.</summary>
        /// <param name="resourceReference">The resource reference value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Removes sounds.</summary>
        /// <param name="indices">The indices value.</param>
        /// <returns>The value of <c>orderedIndices.Count</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: indices.</exception>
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

        /// <summary>Clears sounds.</summary>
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

        /// <summary>Gets unique sounds.</summary>
        /// <returns>The value of <c>result.ToArray()</c>.</returns>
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

        /// <summary>Removes duplicate sounds.</summary>
        /// <returns>The value of <c>removed</c>.</returns>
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

        /// <summary>Validates sound index.</summary>
        /// <param name="index">The index value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: index.</exception>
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

        /// <summary>Performs the notify sound list changed operation.</summary>
        private void NotifySoundListChanged()
        {
            NormalizePlaybackSettingsCore();

            RaiseEvent(SoundListChanged);

            RaiseEvent(SoundChanged);
        }

        #endregion

        #region Sound Ordering System

        /// <summary>Evaluates the CanMoveSoundUp predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>index &gt; 0 &amp;&amp; index &lt; _sounds.Count</c>.</returns>
        public bool CanMoveSoundUp(
            int index)
        {
            return index > 0 &&
                index < _sounds.Count;
        }

        /// <summary>Evaluates the CanMoveSoundDown predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>index &gt;= 0 &amp;&amp; index &lt; _sounds.Count - 1</c>.</returns>
        public bool CanMoveSoundDown(
            int index)
        {
            return index >= 0 &&
                index < _sounds.Count - 1;
        }

        /// <summary>Moves sound up.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Moves sound down.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Moves sound.</summary>
        /// <param name="sourceIndex">The source index value.</param>
        /// <param name="destinationIndex">The destination index value.</param>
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

        /// <summary>Moves sound to top.</summary>
        /// <param name="index">The index value.</param>
        public void MoveSoundToTop(
            int index)
        {
            MoveSound(
                index,
                0);
        }

        /// <summary>Moves sound to bottom.</summary>
        /// <param name="index">The index value.</param>
        public void MoveSoundToBottom(
            int index)
        {
            MoveSound(
                index,
                _sounds.Count - 1);
        }

        /// <summary>Performs the swap sounds operation.</summary>
        /// <param name="firstIndex">The first index value.</param>
        /// <param name="secondIndex">The second index value.</param>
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

        /// <summary>Performs the reverse sounds operation.</summary>
        public void ReverseSounds()
        {
            EnsureNotDisposed();

            _sounds.Reverse();

            NotifySoundListChanged();
        }

        /// <summary>Sorts sounds.</summary>
        public void SortSounds()
        {
            EnsureNotDisposed();

            _sounds.Sort(
                StringComparer.OrdinalIgnoreCase);

            NotifySoundListChanged();
        }

        /// <summary>Performs the shuffle sounds operation.</summary>
        /// <param name="random">The random value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: random.</exception>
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

        /// <summary>Configures resource directories.</summary>
        /// <param name="gameDirectory">The root directory of the selected game installation.</param>
        /// <param name="projectPath">The project path value.</param>
        /// <param name="useOverrideFiles">The use override files value.</param>
        /// <exception cref="DirectoryNotFoundException">An explicit validation or operation check in this member fails.</exception>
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

        /// <summary>Gets sound search directories.</summary>
        /// <returns>The value of <c>directories.ToArray()</c>.</returns>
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

        /// <summary>Finds loose sound file.</summary>
        /// <param name="resourceReference">The resource reference value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Performs the loose sound file exists operation.</summary>
        /// <param name="resourceReference">The resource reference value.</param>
        /// <returns>The value of <c>!string.IsNullOrEmpty( FindLooseSoundFile( resourceReference))</c>.</returns>
        public bool LooseSoundFileExists(
            string resourceReference)
        {
            return !string.IsNullOrEmpty(
                FindLooseSoundFile(
                    resourceReference));
        }

        /// <summary>Gets available loose sounds.</summary>
        /// <returns>The value of <c>result</c>.</returns>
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

        /// <summary>Gets missing loose sounds.</summary>
        /// <returns>The value of <c>missingSounds.ToArray()</c>.</returns>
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

        /// <summary>Performs the attach preview player operation.</summary>
        /// <param name="previewPlayer">The preview player value.</param>
        public void AttachPreviewPlayer(
            ISoundPreviewPlayer previewPlayer)
        {
            AttachPreviewPlayer(
                previewPlayer,
                false);
        }

        /// <summary>Performs the attach preview player operation.</summary>
        /// <param name="previewPlayer">The preview player value.</param>
        /// <param name="takeOwnership">The take ownership value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: previewPlayer.</exception>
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

        /// <summary>Performs the detach preview player operation.</summary>
        public void DetachPreviewPlayer()
        {
            EnsureNotDisposed();

            ReleasePreviewPlayer();
        }

        /// <summary>Releases preview player.</summary>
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

        /// <summary>Performs the preview player stopped playing operation.</summary>
        /// <param name="sender">The object that raised the event.</param>
        /// <param name="e">The e value.</param>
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

        /// <summary>Checks preview player.</summary>
        /// <exception cref="InvalidOperationException">An explicit check fails: No sound preview player has been attached..</exception>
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

        /// <summary>Performs the play sound operation.</summary>
        /// <param name="resourceReference">The resource reference value.</param>
        /// <returns>The value of <c>PlaySound( resourceReference, false)</c>.</returns>
        public bool PlaySound(
            string resourceReference)
        {
            return PlaySound(
                resourceReference,
                false);
        }

        /// <summary>Performs the play sound operation.</summary>
        /// <param name="resourceReference">The resource reference value.</param>
        /// <param name="looping">The looping value.</param>
        /// <returns>The value of <c>started</c>.</returns>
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

        /// <summary>Performs the play sound operation.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>PlaySound( GetSound(index), false)</c>.</returns>
        public bool PlaySound(
            int index)
        {
            return PlaySound(
                GetSound(index),
                false);
        }

        /// <summary>Performs the play sound operation.</summary>
        /// <param name="index">The index value.</param>
        /// <param name="looping">The looping value.</param>
        /// <returns>The value of <c>PlaySound( GetSound(index), looping)</c>.</returns>
        public bool PlaySound(
            int index,
            bool looping)
        {
            return PlaySound(
                GetSound(index),
                looping);
        }

        /// <summary>Performs the play first sound operation.</summary>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool PlayFirstSound()
        {
            if (!HasSounds)
            {
                return false;
            }

            return PlaySound(0);
        }

        /// <summary>Performs the play random sound operation.</summary>
        /// <param name="random">The random value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: random.</exception>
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

        /// <summary>Stops sound.</summary>
        public void StopSound()
        {
            EnsureNotDisposed();

            if (_previewPlayer != null)
            {
                _previewPlayer.Stop();
            }
        }

        /// <summary>Performs the pause sound operation.</summary>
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

        /// <summary>Performs the resume sound operation.</summary>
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

        /// <summary>Performs the restart sound operation.</summary>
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

        /// <summary>Performs the seek sound operation.</summary>
        /// <param name="position">The position value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: position.</exception>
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

        /// <summary>Performs the seek sound percentage operation.</summary>
        /// <param name="percentage">The percentage value.</param>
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

        /// <summary>Evaluates the IsSoundPlaying predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <returns>The value of <c>IsPreviewPlaying</c>.</returns>
        public bool IsSoundPlaying()
        {
            return IsPreviewPlaying;
        }

        /// <summary>Evaluates the IsSoundPaused predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <returns>The value of <c>IsPreviewPaused</c>.</returns>
        public bool IsSoundPaused()
        {
            return IsPreviewPaused;
        }

        /// <summary>Applies template preview volume.</summary>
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

        /// <summary>Formats playback time.</summary>
        /// <param name="time">The time value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Performs the capture original values operation.</summary>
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

        /// <summary>Evaluates the IsFieldModified predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: Unknown sound field..</exception>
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

        /// <summary>Gets modified fields.</summary>
        /// <returns>The value of <c>fields.ToArray()</c>.</returns>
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

        /// <summary>Gets original field value.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <returns>The resulting <c>object</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: Unknown sound field..</exception>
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

        /// <summary>Gets original sounds.</summary>
        /// <returns>The value of <c>_originalSounds.ToArray()</c>.</returns>
        public string[] GetOriginalSounds()
        {
            EnsureNotDisposed();

            return _originalSounds.ToArray();
        }

        /// <summary>Resets field.</summary>
        /// <param name="fieldName">The field name value.</param>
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

        /// <summary>Resets sound list.</summary>
        public void ResetSoundList()
        {
            EnsureNotDisposed();

            _sounds.Clear();

            _sounds.AddRange(
                _originalSounds);

            NotifySoundListChanged();
        }

        /// <summary>Resets changes.</summary>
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

        /// <summary>Cancels changes.</summary>
        public void CancelChanges()
        {
            ResetChanges();
        }

        #endregion

        #region Validation System

        /// <summary>Evaluates the IsFiniteSingle predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="value">The value value.</param>
        /// <returns>The value of <c>!float.IsNaN(value) &amp;&amp; !float.IsInfinity(value)</c>.</returns>
        private static bool IsFiniteSingle(
            float value)
        {
            return !float.IsNaN(value) &&
                !float.IsInfinity(value);
        }

        /// <summary>Validates finite single.</summary>
        /// <param name="value">The value value.</param>
        /// <param name="parameterName">The parameter name value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit validation or operation check in this member fails.</exception>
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

        /// <summary>Validates non negative single.</summary>
        /// <param name="value">The value value.</param>
        /// <param name="parameterName">The parameter name value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit validation or operation check in this member fails.</exception>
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

        /// <summary>Gets validation errors.</summary>
        /// <returns>The value of <c>errors</c>.</returns>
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

        /// <summary>Gets validation warnings.</summary>
        /// <returns>The value of <c>warnings</c>.</returns>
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

        /// <summary>Validates sound.</summary>
        /// <returns>The value of <c>GetValidationErrors().Count == 0</c>.</returns>
        public bool ValidateSound()
        {
            return GetValidationErrors().Count == 0;
        }

        /// <summary>Validates the current object.</summary>
        /// <exception cref="InvalidOperationException">An explicit validation or operation check in this member fails.</exception>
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

        /// <summary>Gets validation information.</summary>
        /// <returns>The value of <c>information.ToString()</c>.</returns>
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

        /// <summary>Writes field.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <param name="fieldType">The field type value.</param>
        /// <param name="value">The value value.</param>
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

        /// <summary>Writes modified field.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <param name="fieldType">The field type value.</param>
        /// <param name="value">The value value.</param>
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

        /// <summary>Writes boolean field.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <param name="value">The value value.</param>
        private void WriteBooleanField(
            string fieldName,
            bool value)
        {
            WriteModifiedField(
                fieldName,
                0,
                (byte)(value ? 1 : 0));
        }

        /// <summary>Evaluates the HasGFFField predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <returns>The value of <c>_uts.VerifyNodeExists( fieldName)</c>.</returns>
        public bool HasGFFField(
            string fieldName)
        {
            EnsureNotDisposed();

            return _uts.VerifyNodeExists(
                fieldName);
        }

        /// <summary>Writes sound list.</summary>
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

        /// <summary>Sets gff node values.</summary>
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

        /// <summary>Applies changes.</summary>
        public void ApplyChanges()
        {
            SetGFFNodeValues();

            CaptureOriginalValues();

            RaiseEvent(ChangesApplied);

            RaiseEvent(SoundChanged);
        }

        /// <summary>Builds resource.</summary>
        /// <returns>The value of <c>_uts</c>.</returns>
        public clsUTS BuildResource()
        {
            ApplyChanges();

            return _uts;
        }

        #endregion

        #region File Configuration System

        /// <summary>Sets editing file path.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <exception cref="ArgumentException">An explicit check fails: An editing file path is required..</exception>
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

        /// <summary>Sets direct edit mode.</summary>
        /// <param name="enabled">The enabled value.</param>
        /// <exception cref="InvalidOperationException">An explicit check fails: Direct editing requires a file path..</exception>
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

        /// <summary>Sets direct edit mode.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        public void SetDirectEditMode(
            string filePath)
        {
            SetEditingFilePath(
                filePath);

            SetDirectEditMode(true);
        }

        /// <summary>Clears editing file path.</summary>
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

        /// <summary>Saves the current object.</summary>
        /// <exception cref="InvalidOperationException">An explicit check fails: No output file path has been specified..</exception>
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

        /// <summary>Saves the current object.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        public void Save(
            string filePath)
        {
            Save(
                filePath,
                true);
        }

        /// <summary>Saves the current object.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="overwrite">Whether an existing output may be replaced.</param>
        /// <exception cref="IOException">An explicit check fails: The output file already exists..</exception>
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

        /// <summary>Saves as.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        public void SaveAs(
            string filePath)
        {
            Save(
                filePath,
                false);
        }

        /// <summary>Saves as.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="overwrite">Whether an existing output may be replaced.</param>
        public void SaveAs(
            string filePath,
            bool overwrite)
        {
            Save(
                filePath,
                overwrite);
        }

        /// <summary>Saves to directory.</summary>
        /// <param name="directory">The directory value.</param>
        /// <param name="overwrite">Whether an existing output may be replaced.</param>
        /// <returns>The value of <c>_editingFilePath</c>.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: An output directory is required..</exception>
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

        /// <summary>Validates output path.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="overwrite">Whether an existing output may be replaced.</param>
        /// <returns>The value of <c>fullPath</c>.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: An output file path is required.; The output file must use the UTS extension..</exception>
        /// <exception cref="DirectoryNotFoundException">An explicit validation or operation check in this member fails.</exception>
        /// <exception cref="IOException">An explicit check fails: The output path is a directory.; The output file already exists..</exception>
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

        /// <summary>Gets editor title.</summary>
        /// <returns>The value of <c>&quot;Sound Editor - KotOR &quot; + (IsKotor1 ? &quot;I&quot; : &quot;II&quot;)</c>.</returns>
        public string GetEditorTitle()
        {
            return "Sound Editor - KotOR " +
                (IsKotor1 ? "I" : "II");
        }

        /// <summary>Gets editor title.</summary>
        /// <param name="name">The name value.</param>
        /// <returns>The value of <c>&quot;Sound Editor - &quot; + (name ?? string.Empty)</c>.</returns>
        public string GetEditorTitle(
            string name)
        {
            return "Sound Editor - " +
                (name ?? string.Empty);
        }

        /// <summary>Gets sound list information.</summary>
        /// <returns>The value of <c>information.ToString()</c>.</returns>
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

        /// <summary>Gets position information.</summary>
        /// <returns>The value of <c>information.ToString()</c>.</returns>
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

        /// <summary>Gets playback information.</summary>
        /// <returns>The value of <c>information.ToString()</c>.</returns>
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

        /// <summary>Gets schedule information.</summary>
        /// <returns>The value of <c>information.ToString()</c>.</returns>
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

        /// <summary>Gets preview information.</summary>
        /// <returns>The value of <c>information.ToString()</c>.</returns>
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

        /// <summary>Gets sound information.</summary>
        /// <returns>The value of <c>information.ToString()</c>.</returns>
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

        /// <summary>Gets information.</summary>
        /// <returns>The value of <c>information.ToString()</c>.</returns>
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

        /// <summary>Gets gff information.</summary>
        /// <returns>The value of <c>_uts.ToString()</c>.</returns>
        public string GetGFFInformation()
        {
            EnsureNotDisposed();

            return _uts.ToString();
        }

        /// <summary>Exports information.</summary>
        /// <param name="outputPath">The destination file path. Check this overload&apos;s overwrite behaviour before using an existing file.</param>
        public void ExportInformation(
            string outputPath)
        {
            File.WriteAllText(
                outputPath,
                GetInformation(),
                Encoding.UTF8);
        }

        /// <summary>Exports gff information.</summary>
        /// <param name="outputPath">The destination file path. Check this overload&apos;s overwrite behaviour before using an existing file.</param>
        public void ExportGFFInformation(
            string outputPath)
        {
            File.WriteAllText(
                outputPath,
                GetGFFInformation(),
                Encoding.UTF8);
        }

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The value of <c>GetInformation()</c>.</returns>
        public override string ToString()
        {
            return GetInformation();
        }

        #endregion

        #region Event System

        /// <summary>Performs the raise event operation.</summary>
        /// <param name="handler">The handler value.</param>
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

        /// <summary>Checks not disposed.</summary>
        /// <exception cref="ObjectDisposedException">An explicit validation or operation check in this member fails.</exception>
        private void EnsureNotDisposed()
        {
            if (_isDisposed)
            {
                throw new ObjectDisposedException(
                    GetType().FullName);
            }
        }

        /// <summary>Releases this object's resources and updates its disposed state.</summary>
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

        /// <summary>Provides sound system preview adapter functionality in the Odyssey.Classes.Systems.Editor.Sounds namespace.</summary>
        private sealed class SoundSystemPreviewAdapter :
            ISoundPreviewPlayer
        {
            #region Backing Fields

            /// <summary>Stores the player.</summary>
            private readonly clsAnimationSoundPlayer _player;

            /// <summary>Stores the owns player.</summary>
            private readonly bool _ownsPlayer;

            /// <summary>Stores the is disposed.</summary>
            private bool _isDisposed;

            #endregion

            #region Events

            /// <summary>Notifies subscribers about the stopped playing.</summary>
            public event EventHandler StoppedPlaying;

            #endregion

            #region Constructors

            /// <summary>Initializes a new instance of <c>SoundSystemPreviewAdapter</c>.</summary>
            /// <param name="player">The player value.</param>
            /// <param name="ownsPlayer">The owns player value.</param>
            /// <exception cref="ArgumentNullException">An explicit check fails: player.</exception>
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

            /// <summary>Gets whether the playing condition holds. Detailed conditions are not yet documented.</summary>
            public bool IsPlaying
            {
                get
                {
                    EnsureNotDisposed();

                    return _player.IsPlaying;
                }
            }

            /// <summary>Gets whether the paused condition holds. Detailed conditions are not yet documented.</summary>
            public bool IsPaused
            {
                get
                {
                    EnsureNotDisposed();

                    return _player.IsPaused;
                }
            }

            /// <summary>Gets the current sound.</summary>
            public string CurrentSound
            {
                get
                {
                    EnsureNotDisposed();

                    return _player.CurrentSoundName
                        ?? string.Empty;
                }
            }

            /// <summary>Gets or sets the volume.</summary>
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

            /// <summary>Gets the position.</summary>
            public TimeSpan Position
            {
                get
                {
                    EnsureNotDisposed();

                    return _player.Position;
                }
            }

            /// <summary>Gets the duration.</summary>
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

            /// <summary>Performs the play operation.</summary>
            /// <param name="resourceReference">The resource reference value.</param>
            /// <param name="kotorVersionIndex">The kotor version index value.</param>
            /// <param name="looping">The looping value.</param>
            /// <returns>The value of <c>_player.PlayResRef( resourceReference, kotorVersionIndex, looping)</c>.</returns>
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

            /// <summary>Stops the current object.</summary>
            public void Stop()
            {
                EnsureNotDisposed();

                _player.StopSound();
            }

            /// <summary>Performs the pause operation.</summary>
            public void Pause()
            {
                EnsureNotDisposed();

                _player.Pause();
            }

            /// <summary>Performs the resume operation.</summary>
            public void Resume()
            {
                EnsureNotDisposed();

                _player.Resume();
            }

            /// <summary>Performs the seek operation.</summary>
            /// <param name="position">The position value.</param>
            public void Seek(TimeSpan position)
            {
                EnsureNotDisposed();

                _player.Seek(position);
            }

            #endregion

            #region Event System

            /// <summary>Performs the on stopped playing operation.</summary>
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

            /// <summary>Checks not disposed.</summary>
            /// <exception cref="ObjectDisposedException">An explicit validation or operation check in this member fails.</exception>
            private void EnsureNotDisposed()
            {
                if (_isDisposed)
                {
                    throw new ObjectDisposedException(
                        GetType().FullName);
                }
            }

            /// <summary>Releases this object's resources and updates its disposed state.</summary>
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

        /// <summary>Initializes preview player.</summary>
        /// <param name="gameDirectory">The root directory of the selected game installation.</param>
        public void InitializePreviewPlayer(
            string gameDirectory)
        {
            InitializePreviewPlayer(
                gameDirectory,
                true);
        }

        /// <summary>Initializes preview player.</summary>
        /// <param name="gameDirectory">The root directory of the selected game installation.</param>
        /// <param name="useOverrideFiles">The use override files value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: A game directory is required..</exception>
        /// <exception cref="DirectoryNotFoundException">An explicit validation or operation check in this member fails.</exception>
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

        /// <summary>Performs the attach sound system player operation.</summary>
        /// <param name="player">The player value.</param>
        public void AttachSoundSystemPlayer(
            clsAnimationSoundPlayer player)
        {
            AttachSoundSystemPlayer(
                player,
                false);
        }

        /// <summary>Performs the attach sound system player operation.</summary>
        /// <param name="player">The player value.</param>
        /// <param name="takeOwnership">The take ownership value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: player.</exception>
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

        /// <summary>Performs the shutdown preview player operation.</summary>
        public void ShutdownPreviewPlayer()
        {
            EnsureNotDisposed();

            DetachPreviewPlayer();
        }

        #endregion
    }
}