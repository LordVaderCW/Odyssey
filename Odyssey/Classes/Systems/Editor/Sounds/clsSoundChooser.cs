// Odyssey SDK: clsSoundChooser.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.IO;
using System.Text;
using System.Collections;
using System.Collections.Generic;
using Odyssey.Classes.Systems.SoundSystem.Resources;

namespace Odyssey.Classes.Systems.Editor.Sounds
{
    /// <summary>Provides sound chooser functionality in the Odyssey.Classes.Systems.Editor.Sounds namespace.</summary>
    public sealed class clsSoundChooser : IDisposable
    {
        #region Constants

        /// <summary>Stores the maximum res ref length.</summary>
        public const int MaximumResRefLength = 16;

        /// <summary>Stores the sound extension.</summary>
        public const string SoundExtension = ".wav";

        #endregion

        #region Backing Fields

        /// <summary>Stores the sound bif files hash.</summary>
        private Hashtable _soundBifFilesHash;

        /// <summary>Stores the stream sounds files hash.</summary>
        private Hashtable _streamSoundsFilesHash;

        /// <summary>Stores the filters.</summary>
        private readonly List<SoundChooserFilterItem>
            _filters = new List<SoundChooserFilterItem>();

        /// <summary>Stores the sounds.</summary>
        private readonly List<SoundChooserEntry>
            _sounds = new List<SoundChooserEntry>();

        /// <summary>Stores the selected sounds.</summary>
        private readonly List<SoundChooserEntry>
            _selectedSounds = new List<SoundChooserEntry>();

        /// <summary>Stores the owner editor.</summary>
        private clsUTSEditor _ownerEditor;

        /// <summary>Stores the resource resolver.</summary>
        private clsSoundResourceResolver _resourceResolver;

        /// <summary>Stores the filter text.</summary>
        private string _filterText = String.Empty;

        /// <summary>Stores the selected filter index.</summary>
        private int _selectedFilterIndex;

        /// <summary>Stores the look sounds bif.</summary>
        private bool _lookSoundsBif = true;

        /// <summary>Stores the look stream sounds.</summary>
        private bool _lookStreamSounds = true;

        /// <summary>Stores the match case.</summary>
        private bool _matchCase;

        /// <summary>Stores the allow duplicate sounds.</summary>
        private bool _allowDuplicateSounds = true;

        /// <summary>Stores the allow multiple selection.</summary>
        private bool _allowMultipleSelection = true;

        /// <summary>Stores the accepted.</summary>
        private bool _accepted;

        /// <summary>Stores the is disposed.</summary>
        private bool _isDisposed;

        /// <summary>Stores the preview started.</summary>
        private bool _previewStarted;

        /// <summary>Stores the current preview entry.</summary>
        private SoundChooserEntry _currentPreviewEntry;

        #endregion

        #region Events

        /// <summary>Notifies subscribers about the sound list changed.</summary>
        public event EventHandler SoundListChanged;
        /// <summary>Notifies subscribers about the filter changed.</summary>
        public event EventHandler FilterChanged;
        /// <summary>Notifies subscribers about the selection changed.</summary>
        public event EventHandler SelectionChanged;
        /// <summary>Notifies subscribers about the playback started.</summary>
        public event EventHandler PlaybackStarted;
        /// <summary>Notifies subscribers about the stopped playing.</summary>
        public event EventHandler StoppedPlaying;
        /// <summary>Notifies subscribers about the selection accepted.</summary>
        public event EventHandler SelectionAccepted;
        /// <summary>Notifies subscribers about the selection cancelled.</summary>
        public event EventHandler SelectionCancelled;

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>clsSoundChooser</c>.</summary>
        public clsSoundChooser()
        {
            SetupFilters();

            SelectAllFilesFilter();
        }

        /// <summary>Initializes a new instance of <c>clsSoundChooser</c>.</summary>
        /// <param name="soundBifFilesHash">The sound bif files hash value.</param>
        /// <param name="streamSoundsFilesHash">The stream sounds files hash value.</param>
        public clsSoundChooser(
            Hashtable soundBifFilesHash,
            Hashtable streamSoundsFilesHash)
            : this()
        {
            SetSoundFileHashes(
                soundBifFilesHash,
                streamSoundsFilesHash);
        }

        /// <summary>Initializes a new instance of <c>clsSoundChooser</c>.</summary>
        /// <param name="ownerEditor">The owner editor value.</param>
        public clsSoundChooser(clsUTSEditor ownerEditor)
            : this()
        {
            AttachSoundEditor(ownerEditor);
        }

        /// <summary>Initializes a new instance of <c>clsSoundChooser</c>.</summary>
        /// <param name="ownerEditor">The owner editor value.</param>
        /// <param name="soundBifFilesHash">The sound bif files hash value.</param>
        /// <param name="streamSoundsFilesHash">The stream sounds files hash value.</param>
        public clsSoundChooser(
            clsUTSEditor ownerEditor,
            Hashtable soundBifFilesHash,
            Hashtable streamSoundsFilesHash)
            : this(
                soundBifFilesHash,
                streamSoundsFilesHash)
        {
            AttachSoundEditor(ownerEditor);
        }

        /// <summary>Initializes a new instance of <c>clsSoundChooser</c>.</summary>
        /// <param name="resourceResolver">The resource resolver value.</param>
        public clsSoundChooser(
            clsSoundResourceResolver resourceResolver)
            : this()
        {
            AttachResourceResolver(resourceResolver);

            LoadSoundResources();
        }

        /// <summary>Initializes a new instance of <c>clsSoundChooser</c>.</summary>
        /// <param name="resourceResolver">The resource resolver value.</param>
        /// <param name="ownerEditor">The owner editor value.</param>
        public clsSoundChooser(
            clsSoundResourceResolver resourceResolver,
            clsUTSEditor ownerEditor)
            : this(resourceResolver)
        {
            AttachSoundEditor(ownerEditor);
        }

        #endregion

        #region General Properties

        /// <summary>Gets whether the disposed condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsDisposed
        {
            get { return _isDisposed; }
        }

        /// <summary>Gets the accepted.</summary>
        public bool Accepted
        {
            get { return _accepted; }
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

        /// <summary>Gets the sound count text.</summary>
        public string SoundCountText
        {
            get
            {
                return SoundCount +
                    (SoundCount == 1
                        ? " Sound"
                        : " Sounds");
            }
        }

        /// <summary>Gets the sounds.</summary>
        public IList<SoundChooserEntry> Sounds
        {
            get
            {
                return _sounds.ToArray();
            }
        }

        /// <summary>Gets or sets the allow duplicate sounds.</summary>
        public bool AllowDuplicateSounds
        {
            get { return _allowDuplicateSounds; }
            set
            {
                EnsureNotDisposed();

                if (_allowDuplicateSounds == value)
                {
                    return;
                }

                _allowDuplicateSounds = value;

                RefreshSounds();
            }
        }

        #endregion

        #region Resource Properties

        /// <summary>Gets or sets the sound bif files hash.</summary>
        public Hashtable SoundBifFilesHash
        {
            get
            {
                return CloneHashtable(
                    _soundBifFilesHash);
            }
            set
            {
                EnsureNotDisposed();

                _soundBifFilesHash =
                    CloneHashtable(value);

                RefreshSounds();
            }
        }

        /// <summary>Gets or sets the stream sounds files hash.</summary>
        public Hashtable StreamSoundsFilesHash
        {
            get
            {
                return CloneHashtable(
                    _streamSoundsFilesHash);
            }
            set
            {
                EnsureNotDisposed();

                _streamSoundsFilesHash =
                    CloneHashtable(value);

                RefreshSounds();
            }
        }

        /// <summary>Gets the archived resource count.</summary>
        public int ArchivedResourceCount
        {
            get
            {
                return _soundBifFilesHash == null
                    ? 0
                    : _soundBifFilesHash.Count;
            }
        }

        /// <summary>Gets the streamed resource count.</summary>
        public int StreamedResourceCount
        {
            get
            {
                return _streamSoundsFilesHash == null
                    ? 0
                    : _streamSoundsFilesHash.Count;
            }
        }

        /// <summary>Gets the total resource count.</summary>
        public int TotalResourceCount
        {
            get
            {
                return ArchivedResourceCount +
                    StreamedResourceCount;
            }
        }

        /// <summary>Gets the resource resolver.</summary>
        public clsSoundResourceResolver ResourceResolver
        {
            get { return _resourceResolver; }
        }

        /// <summary>Gets whether this object has resource resolver.</summary>
        public bool HasResourceResolver
        {
            get { return _resourceResolver != null; }
        }

        #endregion

        #region Filter Properties

        /// <summary>Gets the filters.</summary>
        public IList<SoundChooserFilterItem> Filters
        {
            get { return _filters.AsReadOnly(); }
        }

        /// <summary>Gets the filter count.</summary>
        public int FilterCount
        {
            get { return _filters.Count; }
        }

        /// <summary>Gets or sets the filter text.</summary>
        public string FilterText
        {
            get { return _filterText; }
            set
            {
                EnsureNotDisposed();

                value = value ?? String.Empty;

                if (_filterText == value)
                {
                    return;
                }

                _filterText = value;

                NotifyFilterChanged();
            }
        }

        /// <summary>Gets or sets the selected filter index.</summary>
        public int SelectedFilterIndex
        {
            get { return _selectedFilterIndex; }
            set { SelectFilter(value); }
        }

        /// <summary>Gets the selected filter.</summary>
        public SoundChooserFilterItem SelectedFilter
        {
            get
            {
                if (_selectedFilterIndex < 0 ||
                    _selectedFilterIndex >= _filters.Count)
                {
                    return null;
                }

                return _filters[_selectedFilterIndex];
            }
        }

        /// <summary>Gets the selected filter prefix.</summary>
        public string SelectedFilterPrefix
        {
            get
            {
                return SelectedFilter == null
                    ? String.Empty
                    : SelectedFilter.Filter;
            }
        }

        /// <summary>Gets or sets the look sounds bif.</summary>
        public bool LookSoundsBif
        {
            get { return _lookSoundsBif; }
            set
            {
                EnsureNotDisposed();

                if (_lookSoundsBif == value)
                {
                    return;
                }

                _lookSoundsBif = value;

                NotifyFilterChanged();
            }
        }

        /// <summary>Gets or sets the look stream sounds.</summary>
        public bool LookStreamSounds
        {
            get { return _lookStreamSounds; }
            set
            {
                EnsureNotDisposed();

                if (_lookStreamSounds == value)
                {
                    return;
                }

                _lookStreamSounds = value;

                NotifyFilterChanged();
            }
        }

        /// <summary>Gets or sets the match case.</summary>
        public bool MatchCase
        {
            get { return _matchCase; }
            set
            {
                EnsureNotDisposed();

                if (_matchCase == value)
                {
                    return;
                }

                _matchCase = value;

                NotifyFilterChanged();
            }
        }

        #endregion

        #region Selection Properties

        /// <summary>Gets the selected sounds.</summary>
        public IList<SoundChooserEntry> SelectedSounds
        {
            get { return _selectedSounds.ToArray(); }
        }

        /// <summary>Gets the selected sound count.</summary>
        public int SelectedSoundCount
        {
            get { return _selectedSounds.Count; }
        }

        /// <summary>Gets whether this object has selection.</summary>
        public bool HasSelection
        {
            get { return _selectedSounds.Count > 0; }
        }

        /// <summary>Gets the selected sound.</summary>
        public SoundChooserEntry SelectedSound
        {
            get
            {
                return HasSelection
                    ? _selectedSounds[0]
                    : null;
            }
        }

        /// <summary>Gets the selected sound name.</summary>
        public string SelectedSoundName
        {
            get
            {
                return HasSelection
                    ? SelectedSound.ResRef
                    : String.Empty;
            }
        }

        /// <summary>Gets the selected sound filename.</summary>
        public string SelectedSoundFilename
        {
            get
            {
                return HasSelection
                    ? SelectedSound.Filename
                    : String.Empty;
            }
        }

        /// <summary>Gets or sets the allow multiple selection.</summary>
        public bool AllowMultipleSelection
        {
            get { return _allowMultipleSelection; }
            set
            {
                EnsureNotDisposed();

                _allowMultipleSelection = value;

                if (!value && _selectedSounds.Count > 1)
                {
                    _selectedSounds.RemoveRange(
                        1,
                        _selectedSounds.Count - 1);

                    RaiseEvent(SelectionChanged);
                }
            }
        }

        /// <summary>Gets the can accept.</summary>
        public bool CanAccept
        {
            get
            {
                return !_isDisposed &&
                    HasSelection;
            }
        }

        #endregion

        #region Playback Properties

        /// <summary>Gets the sound editor.</summary>
        public clsUTSEditor SoundEditor
        {
            get { return _ownerEditor; }
        }

        /// <summary>Gets whether this object has sound editor.</summary>
        public bool HasSoundEditor
        {
            get { return _ownerEditor != null; }
        }

        /// <summary>Gets whether the sound playing condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsSoundPlaying
        {
            get
            {
                return !_isDisposed &&
                    _ownerEditor != null &&
                    _ownerEditor.IsSoundPlaying();
            }
        }

        /// <summary>Gets the can play sound.</summary>
        public bool CanPlaySound
        {
            get
            {
                return !_isDisposed &&
                    HasSoundEditor &&
                    HasSelection &&
                    !IsSoundPlaying;
            }
        }

        /// <summary>Gets the can stop sound.</summary>
        public bool CanStopSound
        {
            get
            {
                return !_isDisposed &&
                    HasSoundEditor &&
                    _previewStarted &&
                    IsSoundPlaying;
            }
        }

        /// <summary>Gets the current preview entry.</summary>
        public SoundChooserEntry CurrentPreviewEntry
        {
            get { return _currentPreviewEntry; }
        }

        #endregion

        #region Event Helpers

        /// <summary>Performs the raise event operation.</summary>
        /// <param name="handler">The handler value.</param>
        private void RaiseEvent(EventHandler handler)
        {
            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        /// <summary>Performs the notify filter changed operation.</summary>
        private void NotifyFilterChanged()
        {
            RefreshSounds();

            RaiseEvent(FilterChanged);
        }

        /// <summary>Checks not disposed.</summary>
        /// <exception cref="ObjectDisposedException">An explicit check fails: clsSoundChooser.</exception>
        private void EnsureNotDisposed()
        {
            if (_isDisposed)
            {
                throw new ObjectDisposedException(
                    "clsSoundChooser");
            }
        }

        #endregion

        #region Default Filters

        /// <summary>Performs the setup filters operation.</summary>
        public void SetupFilters()
        {
            EnsureNotDisposed();

            _filters.Clear();

            _filters.Add(
                new SoundChooserFilterItem(
                    "Ambient - Single shot", "as_"));

            _filters.Add(
                new SoundChooserFilterItem(
                    "Ambient - Looping", "al_"));

            _filters.Add(
                new SoundChooserFilterItem(
                    "Animals - Single shot", "as_an_"));

            _filters.Add(
                new SoundChooserFilterItem(
                    "Electronic - Single shot", "as_el_"));

            _filters.Add(
                new SoundChooserFilterItem(
                    "Environment - Single shot", "as_en_"));

            _filters.Add(
                new SoundChooserFilterItem(
                    "Mechanical - Single shot", "as_me_"));

            _filters.Add(
                new SoundChooserFilterItem(
                    "Natural - Single shot", "as_nt_"));

            _filters.Add(
                new SoundChooserFilterItem(
                    "Other - Single shot", "as_ot_"));

            _filters.Add(
                new SoundChooserFilterItem(
                    "People - Single shot", "as_pl_"));

            _filters.Add(
                new SoundChooserFilterItem(
                    "Visual Effects - Single shot", "as_en_"));

            _filters.Add(
                new SoundChooserFilterItem(
                    "Animals - Looping", "al_an_"));

            _filters.Add(
                new SoundChooserFilterItem(
                    "Electronic - Looping", "al_el_"));

            _filters.Add(
                new SoundChooserFilterItem(
                    "Environment - Looping", "al_en_"));

            _filters.Add(
                new SoundChooserFilterItem(
                    "Mechanical - Looping", "al_me_"));

            _filters.Add(
                new SoundChooserFilterItem(
                    "Natural - Looping", "al_nt_"));

            _filters.Add(
                new SoundChooserFilterItem(
                    "Other - Looping", "al_ot_"));

            _filters.Add(
                new SoundChooserFilterItem(
                    "People - Looping", "al_pl_"));

            _filters.Add(
                new SoundChooserFilterItem(
                    "Visual Effects - Looping", "al_en_"));

            _filters.Add(
                new SoundChooserFilterItem(
                    "All Files", String.Empty));

            _selectedFilterIndex =
                _filters.Count - 1;

            NotifyFilterChanged();
        }

        #endregion

        #region Filter Management

        /// <summary>Gets filter.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>_filters[index]</c>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: index.</exception>
        public SoundChooserFilterItem GetFilter(int index)
        {
            if (index < 0 || index >= _filters.Count)
            {
                throw new ArgumentOutOfRangeException(
                    "index");
            }

            return _filters[index];
        }

        /// <summary>Finds filter.</summary>
        /// <param name="name">The name value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public int FindFilter(string name)
        {
            for (int i = 0; i < _filters.Count; i++)
            {
                if (String.Equals(
                    _filters[i].Text,
                    name,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>Finds filter by prefix.</summary>
        /// <param name="prefix">The prefix value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public int FindFilterByPrefix(string prefix)
        {
            prefix = prefix ?? String.Empty;

            for (int i = 0; i < _filters.Count; i++)
            {
                if (String.Equals(
                    _filters[i].Filter,
                    prefix,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>Selects filter.</summary>
        /// <param name="index">The index value.</param>
        public void SelectFilter(int index)
        {
            EnsureNotDisposed();

            GetFilter(index);

            if (_selectedFilterIndex == index)
            {
                return;
            }

            _selectedFilterIndex = index;

            NotifyFilterChanged();
        }

        /// <summary>Selects filter.</summary>
        /// <param name="name">The name value.</param>
        /// <exception cref="KeyNotFoundException">An explicit validation or operation check in this member fails.</exception>
        public void SelectFilter(string name)
        {
            int index = FindFilter(name);

            if (index < 0)
            {
                throw new KeyNotFoundException(
                    "Sound filter not found: " + name);
            }

            SelectFilter(index);
        }

        /// <summary>Selects filter by prefix.</summary>
        /// <param name="prefix">The prefix value.</param>
        /// <exception cref="KeyNotFoundException">An explicit validation or operation check in this member fails.</exception>
        public void SelectFilterByPrefix(string prefix)
        {
            int index = FindFilterByPrefix(prefix);

            if (index < 0)
            {
                throw new KeyNotFoundException(
                    "Sound filter prefix not found: " +
                    prefix);
            }

            SelectFilter(index);
        }

        /// <summary>Selects all files filter.</summary>
        public void SelectAllFilesFilter()
        {
            SelectFilterByPrefix(String.Empty);
        }

        /// <summary>Adds filter.</summary>
        /// <param name="name">The name value.</param>
        /// <param name="prefix">The prefix value.</param>
        public void AddFilter(
            string name,
            string prefix)
        {
            EnsureNotDisposed();

            _filters.Add(
                new SoundChooserFilterItem(
                    name,
                    prefix));

            RaiseEvent(FilterChanged);
        }

        /// <summary>Removes filter at.</summary>
        /// <param name="index">The index value.</param>
        /// <exception cref="InvalidOperationException">An explicit check fails: The All Files filter cannot be removed..</exception>
        public void RemoveFilterAt(int index)
        {
            EnsureNotDisposed();

            GetFilter(index);

            if (_filters[index].IsAllFiles)
            {
                throw new InvalidOperationException(
                    "The All Files filter cannot be removed.");
            }

            _filters.RemoveAt(index);

            _selectedFilterIndex =
                FindFilterByPrefix(String.Empty);

            NotifyFilterChanged();
        }

        /// <summary>Gets filter names.</summary>
        /// <returns>The value of <c>names</c>.</returns>
        public string[] GetFilterNames()
        {
            string[] names = new string[_filters.Count];

            for (int i = 0; i < _filters.Count; i++)
            {
                names[i] = _filters[i].Text;
            }

            return names;
        }

        /// <summary>Configures filter.</summary>
        /// <param name="prefix">The prefix value.</param>
        /// <param name="searchText">The search text value.</param>
        /// <param name="includeArchived">The include archived value.</param>
        /// <param name="includeStreamed">The include streamed value.</param>
        /// <param name="matchCase">The match case value. The default is false.</param>
        /// <exception cref="ArgumentException">An explicit check fails: The filter prefix is not registered..</exception>
        public void ConfigureFilter(
            string prefix,
            string searchText,
            bool includeArchived,
            bool includeStreamed,
            bool matchCase = false)
        {
            EnsureNotDisposed();

            int index = FindFilterByPrefix(prefix);

            if (index < 0)
            {
                throw new ArgumentException(
                    "The filter prefix is not registered.",
                    "prefix");
            }

            _selectedFilterIndex = index;

            _filterText = searchText ?? String.Empty;

            _lookSoundsBif = includeArchived;

            _lookStreamSounds = includeStreamed;

            _matchCase = matchCase;

            NotifyFilterChanged();
        }

        /// <summary>Resets filters.</summary>
        public void ResetFilters()
        {
            EnsureNotDisposed();

            _filterText = String.Empty;

            _lookSoundsBif = true;
            _lookStreamSounds = true;

            _matchCase = false;

            _selectedFilterIndex =
                FindFilterByPrefix(String.Empty);

            NotifyFilterChanged();
        }

        /// <summary>Shows archived sounds only.</summary>
        public void ShowArchivedSoundsOnly()
        {
            ConfigureFilter(
                SelectedFilterPrefix,
                _filterText,
                true,
                false,
                _matchCase);
        }

        /// <summary>Shows streamed sounds only.</summary>
        public void ShowStreamedSoundsOnly()
        {
            ConfigureFilter(
                SelectedFilterPrefix,
                _filterText,
                false,
                true,
                _matchCase);
        }

        /// <summary>Shows all sound sources.</summary>
        public void ShowAllSoundSources()
        {
            ConfigureFilter(
                SelectedFilterPrefix,
                _filterText,
                true,
                true,
                _matchCase);
        }

        #endregion

        #region Resource Hash Management

        /// <summary>Clones hashtable.</summary>
        /// <param name="source">The source value.</param>
        /// <returns>The value of <c>source == null ? null : (Hashtable)source.Clone()</c>.</returns>
        private static Hashtable CloneHashtable(
            Hashtable source)
        {
            return source == null
                ? null
                : (Hashtable)source.Clone();
        }

        /// <summary>Sets sound file hashes.</summary>
        /// <param name="soundBifFilesHash">The sound bif files hash value.</param>
        /// <param name="streamSoundsFilesHash">The stream sounds files hash value.</param>
        public void SetSoundFileHashes(
            Hashtable soundBifFilesHash,
            Hashtable streamSoundsFilesHash)
        {
            EnsureNotDisposed();

            _soundBifFilesHash =
                CloneHashtable(soundBifFilesHash);

            _streamSoundsFilesHash =
                CloneHashtable(streamSoundsFilesHash);

            RefreshSounds();
        }

        /// <summary>Clears sound file hashes.</summary>
        public void ClearSoundFileHashes()
        {
            EnsureNotDisposed();

            _soundBifFilesHash = null;

            _streamSoundsFilesHash = null;

            RefreshSounds();
        }

        #endregion

        #region Resource Resolver Integration

        /// <summary>Performs the attach resource resolver operation.</summary>
        /// <param name="resolver">The resolver value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: resolver.</exception>
        public void AttachResourceResolver(
            clsSoundResourceResolver resolver)
        {
            EnsureNotDisposed();

            if (resolver == null)
            {
                throw new ArgumentNullException(
                    "resolver");
            }

            _resourceResolver = resolver;
        }

        /// <summary>Performs the detach resource resolver operation.</summary>
        public void DetachResourceResolver()
        {
            EnsureNotDisposed();

            _resourceResolver = null;
        }

        /// <summary>Configures game.</summary>
        /// <param name="gameDirectory">The root directory of the selected game installation.</param>
        /// <param name="gameIndex">The SDK game index: 0 for KotOR, 1 for KotOR II.</param>
        /// <param name="useOverrideFiles">The use override files value. The default is true.</param>
        public void ConfigureGame(
            string gameDirectory,
            int gameIndex,
            bool useOverrideFiles = true)
        {
            AttachResourceResolver(
                new clsSoundResourceResolver(
                    gameDirectory,
                    gameIndex,
                    useOverrideFiles));

            LoadSoundResources();
        }

        /// <summary>Loads sound resources.</summary>
        /// <exception cref="InvalidOperationException">An explicit check fails: No sound resource resolver is attached..</exception>
        public void LoadSoundResources()
        {
            EnsureNotDisposed();

            if (_resourceResolver == null)
            {
                throw new InvalidOperationException(
                    "No sound resource resolver is attached.");
            }

            Hashtable archived = new Hashtable(
                StringComparer.OrdinalIgnoreCase);

            Hashtable streamed = new Hashtable(
                StringComparer.OrdinalIgnoreCase);

            foreach (string name in
                _resourceResolver.GetArchivedSoundNames())
            {
                string filename =
                    NormalizeSoundFilename(name);

                archived[filename] = name;
            }

            string streamDirectory =
                _resourceResolver.StreamSoundsDirectory;

            if (Directory.Exists(streamDirectory))
            {
                string[] files = Directory.GetFiles(
                    streamDirectory,
                    "*.wav",
                    SearchOption.TopDirectoryOnly);

                foreach (string filePath in files)
                {
                    streamed[
                        Path.GetFileName(filePath)] =
                        filePath;
                }
            }

            SetSoundFileHashes(
                archived,
                streamed);
        }

        /// <summary>Reloads sound resources.</summary>
        /// <exception cref="InvalidOperationException">An explicit check fails: No sound resource resolver is attached..</exception>
        public void ReloadSoundResources()
        {
            EnsureNotDisposed();

            if (_resourceResolver == null)
            {
                throw new InvalidOperationException(
                    "No sound resource resolver is attached.");
            }

            _resourceResolver.Refresh();

            LoadSoundResources();
        }

        /// <summary>Resolves sound.</summary>
        /// <param name="soundName">The sound name value.</param>
        /// <returns>The value of <c>_resourceResolver.Resolve( NormalizeSoundFilename(soundName))</c>.</returns>
        /// <exception cref="InvalidOperationException">An explicit check fails: No sound resource resolver is attached..</exception>
        public clsSoundResource ResolveSound(
            string soundName)
        {
            EnsureNotDisposed();

            if (_resourceResolver == null)
            {
                throw new InvalidOperationException(
                    "No sound resource resolver is attached.");
            }

            return _resourceResolver.Resolve(
                NormalizeSoundFilename(soundName));
        }

        /// <summary>Resolves selected sound.</summary>
        /// <returns>The resulting <c>clsSoundResource</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public clsSoundResource ResolveSelectedSound()
        {
            if (!HasSelection)
            {
                return null;
            }

            return ResolveSound(
                SelectedSound.Filename);
        }

        #endregion

        #region Sound Name Utilities

        /// <summary>Normalizes sound filename.</summary>
        /// <param name="soundName">The sound name value.</param>
        /// <returns>The value of <c>filename</c>.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: A sound name is required..</exception>
        public static string NormalizeSoundFilename(
            string soundName)
        {
            if (String.IsNullOrWhiteSpace(soundName))
            {
                throw new ArgumentException(
                    "A sound name is required.",
                    "soundName");
            }

            string filename =
                Path.GetFileName(soundName.Trim());

            if (!filename.EndsWith(
                SoundExtension,
                StringComparison.OrdinalIgnoreCase))
            {
                filename += SoundExtension;
            }

            return filename;
        }

        /// <summary>Normalizes sound res ref.</summary>
        /// <param name="soundName">The sound name value.</param>
        /// <returns>The value of <c>Path.GetFileNameWithoutExtension( NormalizeSoundFilename(soundName))</c>.</returns>
        public static string NormalizeSoundResRef(
            string soundName)
        {
            return Path.GetFileNameWithoutExtension(
                NormalizeSoundFilename(soundName));
        }

        /// <summary>Evaluates the IsValidSoundResRef predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static bool IsValidSoundResRef(
            string resRef)
        {
            if (String.IsNullOrEmpty(resRef) ||
                resRef.Length > MaximumResRefLength)
            {
                return false;
            }

            foreach (char character in resRef)
            {
                bool valid =
                    character >= 'A' && character <= 'Z' ||
                    character >= 'a' && character <= 'z' ||
                    character >= '0' && character <= '9' ||
                    character == '_';

                if (!valid)
                {
                    return false;
                }
            }

            return true;
        }

        #endregion

        #region Sound List Filtering

        /// <summary>Performs the matches filter operation.</summary>
        /// <param name="filename">The file-system path used by this operation.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private bool MatchesFilter(string filename)
        {
            StringComparison comparison =
                _matchCase
                ? StringComparison.Ordinal
                : StringComparison.OrdinalIgnoreCase;

            string prefix = SelectedFilterPrefix;

            if (prefix.Length > 0 &&
                !filename.StartsWith(prefix, comparison))
            {
                return false;
            }

            return filename.IndexOf(
                _filterText,
                comparison) >= 0;
        }

        /// <summary>Adds hash entries.</summary>
        /// <param name="resources">The resources value.</param>
        /// <param name="source">The source value.</param>
        /// <param name="knownSounds">The known sounds value.</param>
        private void AddHashEntries(
            Hashtable resources,
            SoundResourceSource source,
            HashSet<string> knownSounds)
        {
            if (resources == null)
            {
                return;
            }

            foreach (DictionaryEntry resource in resources)
            {
                if (resource.Key == null)
                {
                    continue;
                }

                string filename =
                    NormalizeSoundFilename(
                        resource.Key.ToString());

                if (!MatchesFilter(filename))
                {
                    continue;
                }

                string resRef =
                    Path.GetFileNameWithoutExtension(
                        filename);

                if (!_allowDuplicateSounds &&
                    !knownSounds.Add(resRef))
                {
                    continue;
                }

                _sounds.Add(
                    new SoundChooserEntry(
                        filename,
                        source,
                        resource.Value));
            }
        }

        /// <summary>Refreshes sounds.</summary>
        public void RefreshSounds()
        {
            EnsureNotDisposed();

            _sounds.Clear();

            _selectedSounds.Clear();

            _accepted = false;

            HashSet<string> knownSounds =
                new HashSet<string>(
                    StringComparer.OrdinalIgnoreCase);

            if (_lookSoundsBif)
            {
                AddHashEntries(
                    _soundBifFilesHash,
                    SoundResourceSource.BIFF,
                    knownSounds);
            }

            if (_lookStreamSounds)
            {
                AddHashEntries(
                    _streamSoundsFilesHash,
                    SoundResourceSource.StreamSounds,
                    knownSounds);
            }

            _sounds.Sort(
                delegate(
                    SoundChooserEntry first,
                    SoundChooserEntry second)
                {
                    int comparison = String.Compare(
                        first.ResRef,
                        second.ResRef,
                        StringComparison.OrdinalIgnoreCase);

                    if (comparison != 0)
                    {
                        return comparison;
                    }

                    return first.Source.CompareTo(
                        second.Source);
                });

            RaiseEvent(SoundListChanged);
            RaiseEvent(SelectionChanged);
        }

        /// <summary>Adds sound file hashes to list.</summary>
        public void AddSoundFileHashesToList()
        {
            RefreshSounds();
        }

        /// <summary>Gets sounds.</summary>
        /// <returns>The value of <c>_sounds.ToArray()</c>.</returns>
        public SoundChooserEntry[] GetSounds()
        {
            return _sounds.ToArray();
        }

        /// <summary>Gets sound names.</summary>
        /// <returns>The value of <c>names</c>.</returns>
        public string[] GetSoundNames()
        {
            string[] names = new string[_sounds.Count];

            for (int i = 0; i < _sounds.Count; i++)
            {
                names[i] = _sounds[i].ResRef;
            }

            return names;
        }

        /// <summary>Gets sound filenames.</summary>
        /// <returns>The value of <c>names</c>.</returns>
        public string[] GetSoundFilenames()
        {
            string[] names = new string[_sounds.Count];

            for (int i = 0; i < _sounds.Count; i++)
            {
                names[i] = _sounds[i].Filename;
            }

            return names;
        }

        /// <summary>Gets sound.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>_sounds[index]</c>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: index.</exception>
        public SoundChooserEntry GetSound(int index)
        {
            if (index < 0 || index >= _sounds.Count)
            {
                throw new ArgumentOutOfRangeException(
                    "index");
            }

            return _sounds[index];
        }

        /// <summary>Finds sound.</summary>
        /// <param name="soundName">The sound name value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public int FindSound(string soundName)
        {
            string resRef =
                NormalizeSoundResRef(soundName);

            for (int i = 0; i < _sounds.Count; i++)
            {
                if (String.Equals(
                    _sounds[i].ResRef,
                    resRef,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>Evaluates the ContainsSound predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="soundName">The sound name value.</param>
        /// <returns>The value of <c>FindSound(soundName) &gt;= 0</c>.</returns>
        public bool ContainsSound(string soundName)
        {
            return FindSound(soundName) >= 0;
        }

        /// <summary>Finds sounds.</summary>
        /// <param name="searchText">The search text value.</param>
        /// <returns>The value of <c>results.ToArray()</c>.</returns>
        public SoundChooserEntry[] FindSounds(
            string searchText)
        {
            searchText = searchText ?? String.Empty;

            List<SoundChooserEntry> results =
                new List<SoundChooserEntry>();

            foreach (SoundChooserEntry sound in _sounds)
            {
                if (sound.ResRef.IndexOf(
                    searchText,
                    StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    results.Add(sound);
                }
            }

            return results.ToArray();
        }

        /// <summary>Gets sounds by source.</summary>
        /// <param name="source">The source value.</param>
        /// <returns>The value of <c>results.ToArray()</c>.</returns>
        public SoundChooserEntry[] GetSoundsBySource(
            SoundResourceSource source)
        {
            List<SoundChooserEntry> results =
                new List<SoundChooserEntry>();

            foreach (SoundChooserEntry sound in _sounds)
            {
                if (sound.Source == source)
                {
                    results.Add(sound);
                }
            }

            return results.ToArray();
        }

        #endregion

        #region Selection Management

        /// <summary>Selects sound.</summary>
        /// <param name="index">The index value.</param>
        public void SelectSound(int index)
        {
            EnsureNotDisposed();

            SoundChooserEntry sound = GetSound(index);

            _selectedSounds.Clear();

            _selectedSounds.Add(sound);

            _accepted = false;

            RaiseEvent(SelectionChanged);
        }

        /// <summary>Selects sound.</summary>
        /// <param name="soundName">The sound name value.</param>
        /// <exception cref="KeyNotFoundException">An explicit validation or operation check in this member fails.</exception>
        public void SelectSound(string soundName)
        {
            int index = FindSound(soundName);

            if (index < 0)
            {
                throw new KeyNotFoundException(
                    "Sound not found: " + soundName);
            }

            SelectSound(index);
        }

        /// <summary>Attempts to select sound.</summary>
        /// <param name="soundName">The sound name value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool TrySelectSound(string soundName)
        {
            int index = FindSound(soundName);

            if (index < 0)
            {
                return false;
            }

            SelectSound(index);

            return true;
        }

        /// <summary>Adds selected sound.</summary>
        /// <param name="index">The index value.</param>
        public void AddSelectedSound(int index)
        {
            EnsureNotDisposed();

            SoundChooserEntry sound = GetSound(index);

            if (!_allowMultipleSelection)
            {
                SelectSound(index);

                return;
            }

            if (_selectedSounds.Contains(sound))
            {
                return;
            }

            _selectedSounds.Add(sound);

            _accepted = false;

            RaiseEvent(SelectionChanged);
        }

        /// <summary>Adds selected sound.</summary>
        /// <param name="soundName">The sound name value.</param>
        /// <exception cref="KeyNotFoundException">An explicit validation or operation check in this member fails.</exception>
        public void AddSelectedSound(string soundName)
        {
            int index = FindSound(soundName);

            if (index < 0)
            {
                throw new KeyNotFoundException(
                    "Sound not found: " + soundName);
            }

            AddSelectedSound(index);
        }

        /// <summary>Selects sounds.</summary>
        /// <param name="indices">The indices value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: indices.</exception>
        public void SelectSounds(IEnumerable<int> indices)
        {
            EnsureNotDisposed();

            if (indices == null)
            {
                throw new ArgumentNullException(
                    "indices");
            }

            List<SoundChooserEntry> selection =
                new List<SoundChooserEntry>();

            foreach (int index in indices)
            {
                SoundChooserEntry sound = GetSound(index);

                if (!selection.Contains(sound))
                {
                    selection.Add(sound);
                }

                if (!_allowMultipleSelection)
                {
                    break;
                }
            }

            _selectedSounds.Clear();

            _selectedSounds.AddRange(selection);

            _accepted = false;

            RaiseEvent(SelectionChanged);
        }

        /// <summary>Removes selected sound.</summary>
        /// <param name="index">The index value.</param>
        public void RemoveSelectedSound(int index)
        {
            EnsureNotDisposed();

            if (_selectedSounds.Remove(GetSound(index)))
            {
                _accepted = false;

                RaiseEvent(SelectionChanged);
            }
        }

        /// <summary>Evaluates the IsSoundSelected predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>_selectedSounds.Contains( GetSound(index))</c>.</returns>
        public bool IsSoundSelected(int index)
        {
            return _selectedSounds.Contains(
                GetSound(index));
        }

        /// <summary>Performs the toggle sound selection operation.</summary>
        /// <param name="index">The index value.</param>
        public void ToggleSoundSelection(int index)
        {
            if (IsSoundSelected(index))
            {
                RemoveSelectedSound(index);
            }
            else
            {
                AddSelectedSound(index);
            }
        }

        /// <summary>Selects all sounds.</summary>
        public void SelectAllSounds()
        {
            EnsureNotDisposed();

            _selectedSounds.Clear();

            if (_allowMultipleSelection)
            {
                _selectedSounds.AddRange(_sounds);
            }
            else if (_sounds.Count > 0)
            {
                _selectedSounds.Add(_sounds[0]);
            }

            _accepted = false;

            RaiseEvent(SelectionChanged);
        }

        /// <summary>Clears selection.</summary>
        public void ClearSelection()
        {
            EnsureNotDisposed();

            _selectedSounds.Clear();

            _accepted = false;

            RaiseEvent(SelectionChanged);
        }

        /// <summary>Gets selected sounds.</summary>
        /// <returns>The value of <c>_selectedSounds.ToArray()</c>.</returns>
        public SoundChooserEntry[] GetSelectedSounds()
        {
            return _selectedSounds.ToArray();
        }

        /// <summary>Gets selected sound names.</summary>
        /// <returns>The value of <c>names</c>.</returns>
        public string[] GetSelectedSoundNames()
        {
            string[] names =
                new string[_selectedSounds.Count];

            for (int i = 0;
                i < _selectedSounds.Count;
                i++)
            {
                names[i] = _selectedSounds[i].ResRef;
            }

            return names;
        }

        /// <summary>Gets selected sound filenames.</summary>
        /// <returns>The value of <c>names</c>.</returns>
        public string[] GetSelectedSoundFilenames()
        {
            string[] names =
                new string[_selectedSounds.Count];

            for (int i = 0;
                i < _selectedSounds.Count;
                i++)
            {
                names[i] = _selectedSounds[i].Filename;
            }

            return names;
        }

        /// <summary>Gets selected indices.</summary>
        /// <returns>The value of <c>indices.ToArray()</c>.</returns>
        public int[] GetSelectedIndices()
        {
            List<int> indices = new List<int>();

            foreach (SoundChooserEntry sound in
                _selectedSounds)
            {
                int index = _sounds.IndexOf(sound);

                if (index >= 0)
                {
                    indices.Add(index);
                }
            }

            indices.Sort();

            return indices.ToArray();
        }

        #endregion

        #region Sound Editor Integration

        /// <summary>Performs the attach sound editor operation.</summary>
        /// <param name="editor">The editor value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: editor.</exception>
        public void AttachSoundEditor(clsUTSEditor editor)
        {
            EnsureNotDisposed();

            if (editor == null)
            {
                throw new ArgumentNullException("editor");
            }

            if (Object.ReferenceEquals(
                _ownerEditor,
                editor))
            {
                return;
            }

            DetachSoundEditor();

            _ownerEditor = editor;

            _ownerEditor.StoppedPlaying +=
                OwnerStoppedPlaying;
        }

        /// <summary>Performs the detach sound editor operation.</summary>
        public void DetachSoundEditor()
        {
            EnsureNotDisposed();

            if (_ownerEditor == null)
            {
                return;
            }

            StopSound();

            _ownerEditor.StoppedPlaying -=
                OwnerStoppedPlaying;

            _ownerEditor = null;
        }

        /// <summary>Performs the owner stopped playing operation.</summary>
        /// <param name="sender">The object that raised the event.</param>
        /// <param name="e">The e value.</param>
        private void OwnerStoppedPlaying(
            object sender,
            EventArgs e)
        {
            if (!_previewStarted)
            {
                return;
            }

            _previewStarted = false;

            _currentPreviewEntry = null;

            RaiseEvent(StoppedPlaying);
        }

        /// <summary>Adds selected sounds to editor.</summary>
        /// <returns>The value of <c>AddSelectedSoundsToEditor( _ownerEditor)</c>.</returns>
        /// <exception cref="InvalidOperationException">An explicit check fails: No UTS editor is attached..</exception>
        public int AddSelectedSoundsToEditor()
        {
            EnsureNotDisposed();

            if (_ownerEditor == null)
            {
                throw new InvalidOperationException(
                    "No UTS editor is attached.");
            }

            return AddSelectedSoundsToEditor(
                _ownerEditor);
        }

        /// <summary>Adds selected sounds to editor.</summary>
        /// <param name="editor">The editor value.</param>
        /// <returns>The value of <c>count</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: editor.</exception>
        /// <exception cref="InvalidOperationException">An explicit validation or operation check in this member fails.</exception>
        public int AddSelectedSoundsToEditor(
            clsUTSEditor editor)
        {
            EnsureNotDisposed();

            if (editor == null)
            {
                throw new ArgumentNullException("editor");
            }

            string[] names = GetSelectedSoundNames();

            foreach (string name in names)
            {
                if (!IsValidSoundResRef(name))
                {
                    throw new InvalidOperationException(
                        "Invalid sound ResRef: " + name);
                }
            }

            int count = 0;

            foreach (string name in names)
            {
                editor.AddSound(name);

                count++;
            }

            return count;
        }

        #endregion

        #region Sound Playback

        /// <summary>Performs the play selected sound operation.</summary>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool PlaySelectedSound()
        {
            EnsureNotDisposed();

            if (!HasSelection)
            {
                return false;
            }

            return PlaySound(SelectedSound);
        }

        /// <summary>Performs the play sound operation.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>PlaySound(GetSound(index))</c>.</returns>
        public bool PlaySound(int index)
        {
            return PlaySound(GetSound(index));
        }

        /// <summary>Performs the play sound operation.</summary>
        /// <param name="soundName">The sound name value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool PlaySound(string soundName)
        {
            int index = FindSound(soundName);

            if (index < 0)
            {
                return false;
            }

            return PlaySound(index);
        }

        /// <summary>Performs the play sound operation.</summary>
        /// <param name="sound">The sound value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: sound.</exception>
        public bool PlaySound(SoundChooserEntry sound)
        {
            EnsureNotDisposed();

            if (sound == null)
            {
                throw new ArgumentNullException("sound");
            }

            if (_ownerEditor == null)
            {
                return false;
            }

            if (IsSoundPlaying)
            {
                return false;
            }

            _previewStarted = true;

            _currentPreviewEntry = sound;

            try
            {
                if (!_ownerEditor.PlaySound(
                    sound.Filename,
                    false))
                {
                    _previewStarted = false;

                    _currentPreviewEntry = null;

                    return false;
                }
            }
            catch
            {
                _previewStarted = false;

                _currentPreviewEntry = null;

                throw;
            }

            if (_previewStarted)
            {
                RaiseEvent(PlaybackStarted);
            }

            return true;
        }

        /// <summary>Stops sound.</summary>
        public void StopSound()
        {
            EnsureNotDisposed();

            if (_ownerEditor == null ||
                !_previewStarted)
            {
                return;
            }

            _previewStarted = false;

            _currentPreviewEntry = null;

            _ownerEditor.StopSound();

            RaiseEvent(StoppedPlaying);
        }

        /// <summary>Performs the restart selected sound operation.</summary>
        /// <returns>The value of <c>PlaySelectedSound()</c>.</returns>
        public bool RestartSelectedSound()
        {
            StopSound();

            return PlaySelectedSound();
        }

        #endregion

        #region Selection Completion

        /// <summary>Performs the accept selection operation.</summary>
        /// <returns>The value of <c>result</c>.</returns>
        /// <exception cref="InvalidOperationException">An explicit check fails: No sounds have been selected..</exception>
        public SoundChooserEntry[] AcceptSelection()
        {
            EnsureNotDisposed();

            if (!HasSelection)
            {
                throw new InvalidOperationException(
                    "No sounds have been selected.");
            }

            StopSound();

            _accepted = true;

            SoundChooserEntry[] result =
                GetSelectedSounds();

            RaiseEvent(SelectionAccepted);

            return result;
        }

        /// <summary>Performs the accept selected sound names operation.</summary>
        /// <returns>The value of <c>names</c>.</returns>
        public string[] AcceptSelectedSoundNames()
        {
            SoundChooserEntry[] entries =
                AcceptSelection();

            string[] names =
                new string[entries.Length];

            for (int i = 0; i < entries.Length; i++)
            {
                names[i] = entries[i].ResRef;
            }

            return names;
        }

        /// <summary>Cancels selection.</summary>
        public void CancelSelection()
        {
            EnsureNotDisposed();

            StopSound();

            _accepted = false;

            ClearSelection();

            RaiseEvent(SelectionCancelled);
        }

        #endregion

        #region Information

        /// <summary>Gets filter information.</summary>
        /// <returns>The value of <c>builder.ToString()</c>.</returns>
        public string GetFilterInformation()
        {
            StringBuilder builder =
                new StringBuilder();

            builder.AppendLine(
                "Filter: " +
                (SelectedFilter == null
                    ? "None"
                    : SelectedFilter.Text));

            builder.AppendLine(
                "Prefix: " + SelectedFilterPrefix);

            builder.AppendLine(
                "Search text: " + FilterText);

            builder.AppendLine(
                "Include archived sounds: " +
                LookSoundsBif);

            builder.AppendLine(
                "Include streamed sounds: " +
                LookStreamSounds);

            builder.AppendLine(
                "Match case: " + MatchCase);

            return builder.ToString();
        }

        /// <summary>Gets selection information.</summary>
        /// <returns>The value of <c>builder.ToString()</c>.</returns>
        public string GetSelectionInformation()
        {
            StringBuilder builder =
                new StringBuilder();

            builder.AppendLine(
                "Selected sounds: " +
                SelectedSoundCount);

            foreach (SoundChooserEntry sound in
                _selectedSounds)
            {
                builder.AppendLine(
                    sound.GetInformation());
            }

            return builder.ToString();
        }

        /// <summary>Gets sound list information.</summary>
        /// <returns>The value of <c>builder.ToString()</c>.</returns>
        public string GetSoundListInformation()
        {
            StringBuilder builder =
                new StringBuilder();

            foreach (SoundChooserEntry sound in _sounds)
            {
                builder.AppendLine(
                    sound.GetInformation());
            }

            return builder.ToString();
        }

        /// <summary>Gets information.</summary>
        /// <returns>The value of <c>builder.ToString()</c>.</returns>
        public string GetInformation()
        {
            StringBuilder builder =
                new StringBuilder();

            builder.AppendLine("Sound Chooser");

            builder.AppendLine(
                "Archived resources: " +
                ArchivedResourceCount);

            builder.AppendLine(
                "Streamed resources: " +
                StreamedResourceCount);

            builder.AppendLine(
                "Total resources: " +
                TotalResourceCount);

            builder.AppendLine(
                "Filtered resources: " +
                SoundCount);

            builder.AppendLine(
                "Sound editor attached: " +
                HasSoundEditor);

            builder.AppendLine(
                "Resource resolver attached: " +
                HasResourceResolver);

            builder.AppendLine(
                "Playing: " + IsSoundPlaying);

            builder.AppendLine();

            builder.Append(
                GetFilterInformation());

            builder.AppendLine();

            builder.Append(
                GetSelectionInformation());

            return builder.ToString();
        }

        /// <summary>Exports sound list.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        public void ExportSoundList(string filePath)
        {
            File.WriteAllLines(
                filePath,
                GetSoundNames(),
                new UTF8Encoding(false));
        }

        /// <summary>Exports information.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        public void ExportInformation(string filePath)
        {
            File.WriteAllText(
                filePath,
                GetInformation(),
                new UTF8Encoding(false));
        }

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The value of <c>GetInformation()</c>.</returns>
        public override string ToString()
        {
            return GetInformation();
        }

        #endregion

        #region Disposal

        /// <summary>Releases this object's resources and updates its disposed state.</summary>
        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            try
            {
                if (_ownerEditor != null)
                {
                    _ownerEditor.StoppedPlaying -=
                        OwnerStoppedPlaying;

                    if (_previewStarted)
                    {
                        _ownerEditor.StopSound();
                    }
                }
            }
            finally
            {
                _ownerEditor = null;
                _resourceResolver = null;

                _previewStarted = false;
                _currentPreviewEntry = null;

                _sounds.Clear();
                _selectedSounds.Clear();
                _filters.Clear();

                _soundBifFilesHash = null;
                _streamSoundsFilesHash = null;

                SoundListChanged = null;
                FilterChanged = null;
                SelectionChanged = null;
                PlaybackStarted = null;
                StoppedPlaying = null;
                SelectionAccepted = null;
                SelectionCancelled = null;

                _isDisposed = true;
            }
        }

        #endregion
    }
}