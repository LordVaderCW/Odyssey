using System;
using System.IO;
using System.Text;
using System.Collections;
using System.Collections.Generic;
using Odyssey.Classes.Systems.SoundSystem.Resources;

namespace Odyssey.Classes.Systems.Editor.Sounds
{
    public sealed class clsSoundChooser : IDisposable
    {
        #region Constants

        public const int MaximumResRefLength = 16;

        public const string SoundExtension = ".wav";

        #endregion

        #region Backing Fields

        private Hashtable _soundBifFilesHash;

        private Hashtable _streamSoundsFilesHash;

        private readonly List<SoundChooserFilterItem>
            _filters = new List<SoundChooserFilterItem>();

        private readonly List<SoundChooserEntry>
            _sounds = new List<SoundChooserEntry>();

        private readonly List<SoundChooserEntry>
            _selectedSounds = new List<SoundChooserEntry>();

        private clsUTSEditor _ownerEditor;

        private clsSoundResourceResolver _resourceResolver;

        private string _filterText = String.Empty;

        private int _selectedFilterIndex;

        private bool _lookSoundsBif = true;

        private bool _lookStreamSounds = true;

        private bool _matchCase;

        private bool _allowDuplicateSounds = true;

        private bool _allowMultipleSelection = true;

        private bool _accepted;

        private bool _isDisposed;

        private bool _previewStarted;

        private SoundChooserEntry _currentPreviewEntry;

        #endregion

        #region Events

        public event EventHandler SoundListChanged;
        public event EventHandler FilterChanged;
        public event EventHandler SelectionChanged;
        public event EventHandler PlaybackStarted;
        public event EventHandler StoppedPlaying;
        public event EventHandler SelectionAccepted;
        public event EventHandler SelectionCancelled;

        #endregion

        #region Constructors

        public clsSoundChooser()
        {
            SetupFilters();

            SelectAllFilesFilter();
        }

        public clsSoundChooser(
            Hashtable soundBifFilesHash,
            Hashtable streamSoundsFilesHash)
            : this()
        {
            SetSoundFileHashes(
                soundBifFilesHash,
                streamSoundsFilesHash);
        }

        public clsSoundChooser(clsUTSEditor ownerEditor)
            : this()
        {
            AttachSoundEditor(ownerEditor);
        }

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

        public clsSoundChooser(
            clsSoundResourceResolver resourceResolver)
            : this()
        {
            AttachResourceResolver(resourceResolver);

            LoadSoundResources();
        }

        public clsSoundChooser(
            clsSoundResourceResolver resourceResolver,
            clsUTSEditor ownerEditor)
            : this(resourceResolver)
        {
            AttachSoundEditor(ownerEditor);
        }

        #endregion

        #region General Properties

        public bool IsDisposed
        {
            get { return _isDisposed; }
        }

        public bool Accepted
        {
            get { return _accepted; }
        }

        public int SoundCount
        {
            get { return _sounds.Count; }
        }

        public bool HasSounds
        {
            get { return _sounds.Count > 0; }
        }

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

        public IList<SoundChooserEntry> Sounds
        {
            get
            {
                return _sounds.ToArray();
            }
        }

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

        public int ArchivedResourceCount
        {
            get
            {
                return _soundBifFilesHash == null
                    ? 0
                    : _soundBifFilesHash.Count;
            }
        }

        public int StreamedResourceCount
        {
            get
            {
                return _streamSoundsFilesHash == null
                    ? 0
                    : _streamSoundsFilesHash.Count;
            }
        }

        public int TotalResourceCount
        {
            get
            {
                return ArchivedResourceCount +
                    StreamedResourceCount;
            }
        }

        public clsSoundResourceResolver ResourceResolver
        {
            get { return _resourceResolver; }
        }

        public bool HasResourceResolver
        {
            get { return _resourceResolver != null; }
        }

        #endregion

        #region Filter Properties

        public IList<SoundChooserFilterItem> Filters
        {
            get { return _filters.AsReadOnly(); }
        }

        public int FilterCount
        {
            get { return _filters.Count; }
        }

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

        public int SelectedFilterIndex
        {
            get { return _selectedFilterIndex; }
            set { SelectFilter(value); }
        }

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

        public string SelectedFilterPrefix
        {
            get
            {
                return SelectedFilter == null
                    ? String.Empty
                    : SelectedFilter.Filter;
            }
        }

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

        public IList<SoundChooserEntry> SelectedSounds
        {
            get { return _selectedSounds.ToArray(); }
        }

        public int SelectedSoundCount
        {
            get { return _selectedSounds.Count; }
        }

        public bool HasSelection
        {
            get { return _selectedSounds.Count > 0; }
        }

        public SoundChooserEntry SelectedSound
        {
            get
            {
                return HasSelection
                    ? _selectedSounds[0]
                    : null;
            }
        }

        public string SelectedSoundName
        {
            get
            {
                return HasSelection
                    ? SelectedSound.ResRef
                    : String.Empty;
            }
        }

        public string SelectedSoundFilename
        {
            get
            {
                return HasSelection
                    ? SelectedSound.Filename
                    : String.Empty;
            }
        }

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

        public clsUTSEditor SoundEditor
        {
            get { return _ownerEditor; }
        }

        public bool HasSoundEditor
        {
            get { return _ownerEditor != null; }
        }

        public bool IsSoundPlaying
        {
            get
            {
                return !_isDisposed &&
                    _ownerEditor != null &&
                    _ownerEditor.IsSoundPlaying();
            }
        }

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

        public SoundChooserEntry CurrentPreviewEntry
        {
            get { return _currentPreviewEntry; }
        }

        #endregion

        #region Event Helpers

        private void RaiseEvent(EventHandler handler)
        {
            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        private void NotifyFilterChanged()
        {
            RefreshSounds();

            RaiseEvent(FilterChanged);
        }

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

        public SoundChooserFilterItem GetFilter(int index)
        {
            if (index < 0 || index >= _filters.Count)
            {
                throw new ArgumentOutOfRangeException(
                    "index");
            }

            return _filters[index];
        }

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

        public void SelectAllFilesFilter()
        {
            SelectFilterByPrefix(String.Empty);
        }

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

        public string[] GetFilterNames()
        {
            string[] names = new string[_filters.Count];

            for (int i = 0; i < _filters.Count; i++)
            {
                names[i] = _filters[i].Text;
            }

            return names;
        }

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

        public void ShowArchivedSoundsOnly()
        {
            ConfigureFilter(
                SelectedFilterPrefix,
                _filterText,
                true,
                false,
                _matchCase);
        }

        public void ShowStreamedSoundsOnly()
        {
            ConfigureFilter(
                SelectedFilterPrefix,
                _filterText,
                false,
                true,
                _matchCase);
        }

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

        private static Hashtable CloneHashtable(
            Hashtable source)
        {
            return source == null
                ? null
                : (Hashtable)source.Clone();
        }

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

        public void ClearSoundFileHashes()
        {
            EnsureNotDisposed();

            _soundBifFilesHash = null;

            _streamSoundsFilesHash = null;

            RefreshSounds();
        }

        #endregion

        #region Resource Resolver Integration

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

        public void DetachResourceResolver()
        {
            EnsureNotDisposed();

            _resourceResolver = null;
        }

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

        public static string NormalizeSoundResRef(
            string soundName)
        {
            return Path.GetFileNameWithoutExtension(
                NormalizeSoundFilename(soundName));
        }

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

        public void AddSoundFileHashesToList()
        {
            RefreshSounds();
        }

        public SoundChooserEntry[] GetSounds()
        {
            return _sounds.ToArray();
        }

        public string[] GetSoundNames()
        {
            string[] names = new string[_sounds.Count];

            for (int i = 0; i < _sounds.Count; i++)
            {
                names[i] = _sounds[i].ResRef;
            }

            return names;
        }

        public string[] GetSoundFilenames()
        {
            string[] names = new string[_sounds.Count];

            for (int i = 0; i < _sounds.Count; i++)
            {
                names[i] = _sounds[i].Filename;
            }

            return names;
        }

        public SoundChooserEntry GetSound(int index)
        {
            if (index < 0 || index >= _sounds.Count)
            {
                throw new ArgumentOutOfRangeException(
                    "index");
            }

            return _sounds[index];
        }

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

        public bool ContainsSound(string soundName)
        {
            return FindSound(soundName) >= 0;
        }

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

        public void SelectSound(int index)
        {
            EnsureNotDisposed();

            SoundChooserEntry sound = GetSound(index);

            _selectedSounds.Clear();

            _selectedSounds.Add(sound);

            _accepted = false;

            RaiseEvent(SelectionChanged);
        }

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

        public void RemoveSelectedSound(int index)
        {
            EnsureNotDisposed();

            if (_selectedSounds.Remove(GetSound(index)))
            {
                _accepted = false;

                RaiseEvent(SelectionChanged);
            }
        }

        public bool IsSoundSelected(int index)
        {
            return _selectedSounds.Contains(
                GetSound(index));
        }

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

        public void ClearSelection()
        {
            EnsureNotDisposed();

            _selectedSounds.Clear();

            _accepted = false;

            RaiseEvent(SelectionChanged);
        }

        public SoundChooserEntry[] GetSelectedSounds()
        {
            return _selectedSounds.ToArray();
        }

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

        public bool PlaySelectedSound()
        {
            EnsureNotDisposed();

            if (!HasSelection)
            {
                return false;
            }

            return PlaySound(SelectedSound);
        }

        public bool PlaySound(int index)
        {
            return PlaySound(GetSound(index));
        }

        public bool PlaySound(string soundName)
        {
            int index = FindSound(soundName);

            if (index < 0)
            {
                return false;
            }

            return PlaySound(index);
        }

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

        public bool RestartSelectedSound()
        {
            StopSound();

            return PlaySelectedSound();
        }

        #endregion

        #region Selection Completion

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

        public void ExportSoundList(string filePath)
        {
            File.WriteAllLines(
                filePath,
                GetSoundNames(),
                new UTF8Encoding(false));
        }

        public void ExportInformation(string filePath)
        {
            File.WriteAllText(
                filePath,
                GetInformation(),
                new UTF8Encoding(false));
        }

        public override string ToString()
        {
            return GetInformation();
        }

        #endregion

        #region Disposal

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