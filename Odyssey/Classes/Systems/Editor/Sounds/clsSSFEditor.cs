using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using Odyssey.Classes.Systems.Dialogue;
using Odyssey.Classes.Systems.SoundSystem.SoundSets;

namespace Odyssey.Classes.Systems.Editor.Sounds
{
    public sealed class clsSSFEditor
    {
        #region Constants

        public const int ReferenceCount = 40;
        public const int LegacyReferenceCount = 28;
        public const int EmptyReference = -1;

        public const int KotorVersion = 0;
        public const int Kotor2Version = 1;
        public const int UndefinedGameVersion = -1;

        public const string ResourceExtension = ".ssf";

        #endregion

        #region Backing Fields

        private clsSSF _ssf;
        private clsDialogTlk _dialogTlk;

        private int[] _references;
        private int[] _originalReferences;

        private int _kotorVersionIndex = -1;

        private string _editingFilePath = String.Empty;
        private string _dialogTlkPath = String.Empty;
        private string _editorName = String.Empty;

        private bool _isDirectEdit;

        private SoundSetDialogTlkMode _dialogTlkMode =
            SoundSetDialogTlkMode.Ask;

        private Func<int, string> _gameDirectoryResolver;

        private Func<string, clsDialogTlk> _dialogTlkLoader;

        #endregion

        #region Events

        public event EventHandler SoundSetLoaded;
        public event EventHandler SoundSetChanged;
        public event EventHandler SoundSetSaved;
        public event EventHandler ReferenceChanged;
        public event EventHandler DialogTlkChanged;
        public event EventHandler DialogTlkModeChanged;
        public event EventHandler ChangesApplied;
        public event EventHandler ChangesReset;

        #endregion

        #region Constructors

        public clsSSFEditor()
            : this(new clsSSF(), -1)
        {
        }

        public clsSSFEditor(int kotorVersionIndex)
            : this(new clsSSF(kotorVersionIndex),
                   kotorVersionIndex)
        {
        }

        public clsSSFEditor(clsSSF ssf)
            : this(ssf, -1)
        {
        }

        public clsSSFEditor(
            clsSSF ssf,
            int kotorVersionIndex)
        {
            ValidateGameVersion(kotorVersionIndex);

            _kotorVersionIndex = kotorVersionIndex;

            LoadSoundSet(ssf);
        }

        public clsSSFEditor(
            clsSSF ssf,
            clsDialogTlk dialogTlk,
            int kotorVersionIndex)
            : this(ssf, kotorVersionIndex)
        {
            AttachDialogTlk(dialogTlk);
        }

        public clsSSFEditor(
            FileStream stream,
            int kotorVersionIndex)
            : this(
                new clsSSF(stream, kotorVersionIndex),
                kotorVersionIndex)
        {
        }

        public clsSSFEditor(
            byte[] data,
            int kotorVersionIndex)
            : this(
                new clsSSF(data, kotorVersionIndex),
                kotorVersionIndex)
        {
        }

        public clsSSFEditor(
            string filePath,
            int kotorVersionIndex)
            : this(
                new clsSSF(filePath, kotorVersionIndex),
                kotorVersionIndex)
        {
            SetEditingFilePath(filePath);

            _isDirectEdit = true;
        }

        public clsSSFEditor(
            string filePath,
            clsDialogTlk dialogTlk,
            int kotorVersionIndex)
            : this(
                new clsSSF(filePath, dialogTlk),
                dialogTlk,
                kotorVersionIndex)
        {
            SetEditingFilePath(filePath);

            _isDirectEdit = true;
        }

        #endregion

        #region Resource Properties

        public clsSSF SSF
        {
            get { return _ssf; }
        }

        public bool HasSoundSet
        {
            get { return _ssf != null; }
        }

        public int Count
        {
            get { return ReferenceCount; }
        }

        public int AssignedReferenceCount
        {
            get
            {
                int count = 0;

                foreach (int reference in _references)
                {
                    if (reference >= 0)
                    {
                        count++;
                    }
                }

                return count;
            }
        }

        public int EmptyReferenceCount
        {
            get
            {
                int count = 0;

                foreach (int reference in _references)
                {
                    if (reference == EmptyReference)
                    {
                        count++;
                    }
                }

                return count;
            }
        }

        public int InvalidReferenceCount
        {
            get
            {
                int count = 0;

                foreach (int reference in _references)
                {
                    if (reference < EmptyReference)
                    {
                        count++;
                    }
                }

                return count;
            }
        }

        public bool IsEmpty
        {
            get
            {
                return EmptyReferenceCount ==
                    ReferenceCount;
            }
        }

        public bool HasAssignedReferences
        {
            get { return AssignedReferenceCount > 0; }
        }

        public int this[int index]
        {
            get { return GetReference(index); }
            set { SetReference(index, value); }
        }

        #endregion

        #region Game Properties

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

        public bool HasGameVersion
        {
            get { return IsKotor1 || IsKotor2; }
        }

        public string GameName
        {
            get
            {
                if (IsKotor1)
                {
                    return "KotOR I";
                }

                if (IsKotor2)
                {
                    return "KotOR II";
                }

                return "Unspecified";
            }
        }

        #endregion

        #region Dialog TLK Properties

        public clsDialogTlk DialogTlk
        {
            get { return _dialogTlk; }
        }

        public bool HasDialogTlk
        {
            get { return _dialogTlk != null; }
        }

        public string DialogTlkPath
        {
            get { return _dialogTlkPath; }
        }

        public SoundSetDialogTlkMode DialogTlkMode
        {
            get { return _dialogTlkMode; }
            set
            {
                if (!Enum.IsDefined(
                    typeof(SoundSetDialogTlkMode),
                    value))
                {
                    throw new ArgumentOutOfRangeException(
                        "value");
                }

                if (_dialogTlkMode == value)
                {
                    return;
                }

                _dialogTlkMode = value;

                RaiseEvent(DialogTlkModeChanged);
            }
        }

        public bool HasGameDirectoryResolver
        {
            get
            {
                return _gameDirectoryResolver != null;
            }
        }

        public bool HasDialogTlkLoader
        {
            get { return _dialogTlkLoader != null; }
        }

        public bool UsesExternalDialogTlk
        {
            get
            {
                return HasDialogTlk &&
                    _dialogTlkMode ==
                    SoundSetDialogTlkMode.External;
            }
        }

        #endregion

        #region Editing Properties

        public string EditingFilePath
        {
            get { return _editingFilePath; }
            set { SetEditingFilePath(value); }
        }

        public string EditingFileName
        {
            get
            {
                return HasEditingPath
                    ? Path.GetFileName(_editingFilePath)
                    : String.Empty;
            }
        }

        public string EditingDirectory
        {
            get
            {
                return HasEditingPath
                    ? Path.GetDirectoryName(
                        _editingFilePath)
                    : String.Empty;
            }
        }

        public bool HasEditingPath
        {
            get
            {
                return !String.IsNullOrEmpty(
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
            set { _isDirectEdit = value; }
        }

        public string EditorName
        {
            get { return _editorName; }
            set { _editorName = value ?? String.Empty; }
        }

        public bool HasChanges
        {
            get
            {
                for (int i = 0; i < ReferenceCount; i++)
                {
                    if (_references[i] !=
                        _originalReferences[i])
                    {
                        return true;
                    }
                }

                return false;
            }
        }

        public bool IsDirty
        {
            get { return HasChanges; }
        }

        public bool IsValid
        {
            get
            {
                return GetValidationErrors().Length == 0;
            }
        }

        public bool CanSave
        {
            get
            {
                return HasSoundSet &&
                    HasEditingPath &&
                    IsValid;
            }
        }

        public bool CanSaveAs
        {
            get { return HasSoundSet && IsValid; }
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

        private void NotifyReferenceChanged()
        {
            RaiseEvent(ReferenceChanged);
            RaiseEvent(SoundSetChanged);
        }

        #endregion

        #region Validation Helpers

        private static void ValidateGameVersion(int index)
        {
            if (index < -1 || index > 1)
            {
                throw new ArgumentOutOfRangeException(
                    "index");
            }
        }

        public static bool IsValidIndex(int index)
        {
            return index >= 0 &&
                index < ReferenceCount;
        }

        public static bool IsValidReference(int reference)
        {
            return reference >= EmptyReference;
        }

        private static void ValidateIndex(int index)
        {
            if (!IsValidIndex(index))
            {
                throw new ArgumentOutOfRangeException(
                    "index");
            }
        }

        private static void ValidateReference(int reference)
        {
            if (!IsValidReference(reference))
            {
                throw new ArgumentOutOfRangeException(
                    "reference");
            }
        }

        #endregion

        #region Sound Set Loading

        public void LoadSoundSet(clsSSF ssf)
        {
            if (ssf == null)
            {
                throw new ArgumentNullException("ssf");
            }

            int[] references = new int[ReferenceCount];

            for (int i = 0; i < ReferenceCount; i++)
            {
                references[i] = ssf.GetReference(i);
            }

            _ssf = ssf;

            _references = references;

            _dialogTlk = ssf.DialogTlk;

            _dialogTlkPath = String.Empty;
            _editingFilePath = String.Empty;
            _editorName = String.Empty;

            _isDirectEdit = false;

            CaptureOriginalReferences();

            RaiseEvent(SoundSetLoaded);
            RaiseEvent(SoundSetChanged);
        }

        public void LoadSoundSet(
            string filePath,
            int kotorVersionIndex)
        {
            ValidateGameVersion(kotorVersionIndex);

            string fullPath = Path.GetFullPath(filePath);

            clsSSF resource = new clsSSF(
                fullPath,
                kotorVersionIndex);

            _kotorVersionIndex = kotorVersionIndex;

            LoadSoundSet(resource);

            SetEditingFilePath(fullPath);

            _isDirectEdit = true;
        }

        public void LoadSoundSet(
            byte[] data,
            int kotorVersionIndex)
        {
            ValidateGameVersion(kotorVersionIndex);

            clsSSF resource = new clsSSF(
                data,
                kotorVersionIndex);

            _kotorVersionIndex = kotorVersionIndex;

            LoadSoundSet(resource);
        }

        public void LoadSoundSet(
            FileStream stream,
            int kotorVersionIndex)
        {
            if (stream == null)
            {
                throw new ArgumentNullException("stream");
            }

            ValidateGameVersion(kotorVersionIndex);

            clsSSF resource = new clsSSF(
                stream,
                kotorVersionIndex);

            _kotorVersionIndex = kotorVersionIndex;

            LoadSoundSet(resource);
        }

        public void NewSoundSet(int kotorVersionIndex)
        {
            ValidateGameVersion(kotorVersionIndex);

            clsSSF resource = new clsSSF(
                kotorVersionIndex);

            for (int i = 0; i < ReferenceCount; i++)
            {
                resource.SetReference(
                    i,
                    EmptyReference);
            }

            _kotorVersionIndex = kotorVersionIndex;

            LoadSoundSet(resource);
        }

        public void Reload()
        {
            if (!HasEditingPath)
            {
                throw new InvalidOperationException(
                    "No SSF file path has been assigned.");
            }

            string filePath = _editingFilePath;

            clsDialogTlk dialogTlk = _dialogTlk;

            string dialogTlkPath = _dialogTlkPath;

            SoundSetDialogTlkMode mode = _dialogTlkMode;

            LoadSoundSet(
                filePath,
                _kotorVersionIndex);

            AttachDialogTlk(dialogTlk);

            _dialogTlkPath = dialogTlkPath;
            _dialogTlkMode = mode;
        }

        #endregion

        #region Dialog TLK Configuration

        public void ConfigureGameDirectoryResolver(
            Func<int, string> resolver)
        {
            if (resolver == null)
            {
                throw new ArgumentNullException(
                    "resolver");
            }

            _gameDirectoryResolver = resolver;
        }

        public void ConfigureDialogTlkLoader(
            Func<string, clsDialogTlk> loader)
        {
            if (loader == null)
            {
                throw new ArgumentNullException(
                    "loader");
            }

            _dialogTlkLoader = loader;
        }

        public void RemoveGameDirectoryResolver()
        {
            _gameDirectoryResolver = null;
        }

        public void RemoveDialogTlkLoader()
        {
            _dialogTlkLoader = null;
        }

        public void AttachDialogTlk(clsDialogTlk dialogTlk)
        {
            _dialogTlk = dialogTlk;

            _dialogTlkPath = String.Empty;

            _ssf.DialogTlk = dialogTlk;

            RaiseEvent(DialogTlkChanged);
        }

        public void DetachDialogTlk()
        {
            AttachDialogTlk(null);
        }

        public string GetGameDialogTlkPath(int gameIndex)
        {
            if (gameIndex < 0 || gameIndex > 1)
            {
                throw new ArgumentOutOfRangeException(
                    "gameIndex");
            }

            if (_gameDirectoryResolver == null)
            {
                throw new InvalidOperationException(
                    "No game directory resolver is configured.");
            }

            string directory =
                _gameDirectoryResolver(gameIndex);

            if (String.IsNullOrWhiteSpace(directory))
            {
                throw new InvalidOperationException(
                    "The game directory is unavailable.");
            }

            return Path.Combine(
                directory,
                "dialog.tlk");
        }

        private clsDialogTlk CreateDialogTlk(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException(
                    "The Dialog.Tlk file was not found.",
                    filePath);
            }

            clsDialogTlk dialogTlk;

            if (_dialogTlkLoader != null)
            {
                dialogTlk = _dialogTlkLoader(filePath);
            }
            else
            {
                dialogTlk = new clsDialogTlk(
                    filePath,
                    true);
            }

            if (dialogTlk == null)
            {
                throw new InvalidOperationException(
                    "The Dialog.Tlk loader returned null.");
            }

            return dialogTlk;
        }

        public void LoadDialogTlk(
            string filePath,
            int gameIndex)
        {
            ValidateGameVersion(gameIndex);

            string fullPath = Path.GetFullPath(filePath);

            clsDialogTlk dialogTlk =
                CreateDialogTlk(fullPath);

            _dialogTlk = dialogTlk;

            _ssf.DialogTlk = dialogTlk;

            _dialogTlkPath = fullPath;

            _kotorVersionIndex = gameIndex;

            if (gameIndex == 0)
            {
                _dialogTlkMode =
                    SoundSetDialogTlkMode.Kotor1;
            }
            else if (gameIndex == 1)
            {
                _dialogTlkMode =
                    SoundSetDialogTlkMode.Kotor2;
            }
            else
            {
                _dialogTlkMode =
                    SoundSetDialogTlkMode.External;
            }

            RaiseEvent(DialogTlkModeChanged);
            RaiseEvent(DialogTlkChanged);
        }

        public void LoadGameDialogTlk(int gameIndex)
        {
            LoadDialogTlk(
                GetGameDialogTlkPath(gameIndex),
                gameIndex);
        }

        public void UseKotor1DialogTlk()
        {
            LoadGameDialogTlk(0);
        }

        public void UseKotor2DialogTlk()
        {
            LoadGameDialogTlk(1);
        }

        public void UseExternalDialogTlk(string filePath)
        {
            LoadDialogTlk(filePath, -1);
        }

        public void UseAskDialogTlk()
        {
            DialogTlkMode =
                SoundSetDialogTlkMode.Ask;
        }

        public void LoadConfiguredDialogTlk()
        {
            switch (_dialogTlkMode)
            {
                case SoundSetDialogTlkMode.Kotor1:

                    UseKotor1DialogTlk();
                    break;

                case SoundSetDialogTlkMode.Kotor2:

                    UseKotor2DialogTlk();
                    break;

                case SoundSetDialogTlkMode.External:

                    if (String.IsNullOrEmpty(
                        _dialogTlkPath))
                    {
                        throw new InvalidOperationException(
                            "An external TLK path is required.");
                    }

                    UseExternalDialogTlk(_dialogTlkPath);
                    break;

                case SoundSetDialogTlkMode.Ask:

                    throw new InvalidOperationException(
                        "The caller must select a Dialog.Tlk.");

                default:

                    throw new InvalidOperationException(
                        "Unsupported Dialog.Tlk mode.");
            }
        }

        public string GetDialogTlkInformation()
        {
            if (!HasDialogTlk)
            {
                return "Dialog.Tlk: Not loaded";
            }

            string path = String.IsNullOrEmpty(
                _dialogTlkPath)
                ? "Attached talk table"
                : _dialogTlkPath;

            return String.Format(
                "Dialog.Tlk: {0} ({1})",
                path,
                UsesExternalDialogTlk
                    ? "External"
                    : GameName);
        }

        #endregion

        #region Reference Management

        public int GetReference(int index)
        {
            ValidateIndex(index);

            return _references[index];
        }

        public void SetReference(
            int index,
            int reference)
        {
            ValidateIndex(index);
            ValidateReference(reference);

            if (_references[index] == reference)
            {
                return;
            }

            _references[index] = reference;

            NotifyReferenceChanged();
        }

        public bool TryGetReference(
            int index,
            out int reference)
        {
            if (!IsValidIndex(index))
            {
                reference = EmptyReference;

                return false;
            }

            reference = _references[index];

            return true;
        }

        public bool HasReference(int index)
        {
            return GetReference(index) >= 0;
        }

        public void ClearReference(int index)
        {
            SetReference(
                index,
                EmptyReference);
        }

        public void ClearReferences()
        {
            if (IsEmpty)
            {
                return;
            }

            for (int i = 0; i < ReferenceCount; i++)
            {
                _references[i] = EmptyReference;
            }

            NotifyReferenceChanged();
        }

        public int[] GetReferences()
        {
            return (int[])_references.Clone();
        }

        public void SetReferences(int[] references)
        {
            if (references == null)
            {
                throw new ArgumentNullException(
                    "references");
            }

            if (references.Length != ReferenceCount)
            {
                throw new ArgumentException(
                    "An SSF requires exactly 40 references.",
                    "references");
            }

            foreach (int reference in references)
            {
                ValidateReference(reference);
            }

            _references = (int[])references.Clone();

            NotifyReferenceChanged();
        }

        public void CopyReference(
            int sourceIndex,
            int destinationIndex)
        {
            SetReference(
                destinationIndex,
                GetReference(sourceIndex));
        }

        public void SwapReferences(
            int firstIndex,
            int secondIndex)
        {
            ValidateIndex(firstIndex);
            ValidateIndex(secondIndex);

            if (firstIndex == secondIndex)
            {
                return;
            }

            int temporary = _references[firstIndex];

            _references[firstIndex] =
                _references[secondIndex];

            _references[secondIndex] = temporary;

            NotifyReferenceChanged();
        }

        public void CopyReferencesFrom(clsSSFEditor editor)
        {
            if (editor == null)
            {
                throw new ArgumentNullException(
                    "editor");
            }

            SetReferences(editor.GetReferences());
        }

        public int ReplaceReference(
            int originalReference,
            int replacementReference)
        {
            ValidateReference(originalReference);
            ValidateReference(replacementReference);

            if (originalReference == replacementReference)
            {
                return 0;
            }

            int count = 0;

            for (int i = 0; i < ReferenceCount; i++)
            {
                if (_references[i] == originalReference)
                {
                    _references[i] = replacementReference;

                    count++;
                }
            }

            if (count > 0)
            {
                NotifyReferenceChanged();
            }

            return count;
        }

        public int[] FindReference(int reference)
        {
            List<int> indices = new List<int>();

            for (int i = 0; i < ReferenceCount; i++)
            {
                if (_references[i] == reference)
                {
                    indices.Add(i);
                }
            }

            return indices.ToArray();
        }

        public int[] GetAssignedIndices()
        {
            List<int> indices = new List<int>();

            for (int i = 0; i < ReferenceCount; i++)
            {
                if (_references[i] >= 0)
                {
                    indices.Add(i);
                }
            }

            return indices.ToArray();
        }

        public int[] GetEmptyIndices()
        {
            return FindReference(EmptyReference);
        }

        public int[] GetUniqueReferences()
        {
            SortedSet<int> references =
                new SortedSet<int>();

            foreach (int reference in _references)
            {
                if (reference >= 0)
                {
                    references.Add(reference);
                }
            }

            int[] result = new int[references.Count];

            references.CopyTo(result);

            return result;
        }

        #endregion

        #region Sound Set Entry Resolution

        private clsSSF CreateResolutionResource()
        {
            clsSSF resource = new clsSSF(
                _kotorVersionIndex);

            resource.DialogTlk = _dialogTlk;

            for (int i = 0; i < ReferenceCount; i++)
            {
                resource.SetReference(
                    i,
                    _references[i] >= EmptyReference
                        ? _references[i]
                        : EmptyReference);
            }

            return resource;
        }

        private SoundSetEntry ResolveEntry(
            clsSSF resource,
            int index)
        {
            int reference = _references[index];

            string description = String.Empty;
            string soundResRef = String.Empty;

            double soundLength = 0.0;

            if (reference >= 0 && HasDialogTlk)
            {
                description =
                    resource.GetReferenceString(index);

                soundResRef =
                    resource.GetSoundResRef(index);

                soundLength = Convert.ToDouble(
                    resource.GetRefArraySoundLength(index));
            }

            return new SoundSetEntry(
                index,
                reference,
                description,
                soundResRef,
                soundLength);
        }

        public SoundSetEntry GetEntry(int index)
        {
            ValidateIndex(index);

            return ResolveEntry(
                CreateResolutionResource(),
                index);
        }

        public SoundSetEntry[] GetEntries()
        {
            clsSSF resource =
                CreateResolutionResource();

            SoundSetEntry[] entries =
                new SoundSetEntry[ReferenceCount];

            for (int i = 0; i < ReferenceCount; i++)
            {
                entries[i] = ResolveEntry(
                    resource,
                    i);
            }

            return entries;
        }

        public SoundSetEntry[] GetLegacyEditorEntries()
        {
            SoundSetEntry[] entries =
                new SoundSetEntry[LegacyReferenceCount];

            clsSSF resource =
                CreateResolutionResource();

            for (int i = 0; i < LegacyReferenceCount; i++)
            {
                entries[i] = ResolveEntry(
                    resource,
                    i);
            }

            return entries;
        }

        public SoundSetEntry[] GetAssignedEntries()
        {
            List<SoundSetEntry> entries =
                new List<SoundSetEntry>();

            foreach (SoundSetEntry entry in GetEntries())
            {
                if (entry.IsAssigned)
                {
                    entries.Add(entry);
                }
            }

            return entries.ToArray();
        }

        public SoundSetEntry[] GetEmptyEntries()
        {
            List<SoundSetEntry> entries =
                new List<SoundSetEntry>();

            foreach (SoundSetEntry entry in GetEntries())
            {
                if (entry.IsEmpty)
                {
                    entries.Add(entry);
                }
            }

            return entries.ToArray();
        }

        public string GetReferenceDescription(int index)
        {
            return GetEntry(index).Description;
        }

        public string GetSoundResRef(int index)
        {
            return GetEntry(index).SoundResRef;
        }

        public string GetSoundFilename(int index)
        {
            return GetEntry(index).SoundFilename;
        }

        public double GetSoundLength(int index)
        {
            return GetEntry(index).SoundLength;
        }

        public bool HasSound(int index)
        {
            return GetEntry(index).HasSound;
        }

        public string[] GetSoundReferences()
        {
            List<string> references =
                new List<string>();

            foreach (SoundSetEntry entry in GetEntries())
            {
                if (entry.HasSound)
                {
                    references.Add(entry.SoundResRef);
                }
            }

            return references.ToArray();
        }

        public string[] GetUniqueSoundReferences()
        {
            SortedSet<string> references =
                new SortedSet<string>(
                    StringComparer.OrdinalIgnoreCase);

            foreach (string reference in GetSoundReferences())
            {
                references.Add(reference);
            }

            string[] result =
                new string[references.Count];

            references.CopyTo(result);

            return result;
        }

        #endregion

        #region Entry Searching

        public SoundSetEntry[] SearchEntries(string filter)
        {
            filter = filter ?? String.Empty;

            List<SoundSetEntry> results =
                new List<SoundSetEntry>();

            foreach (SoundSetEntry entry in GetEntries())
            {
                if (entry.Description.IndexOf(
                    filter,
                    StringComparison.OrdinalIgnoreCase) >= 0 ||
                    entry.SoundResRef.IndexOf(
                    filter,
                    StringComparison.OrdinalIgnoreCase) >= 0 ||
                    entry.StringReference.ToString().IndexOf(
                    filter,
                    StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    results.Add(entry);
                }
            }

            return results.ToArray();
        }

        public SoundSetEntry[] FindEntriesBySound(
            string soundResRef)
        {
            List<SoundSetEntry> results =
                new List<SoundSetEntry>();

            foreach (SoundSetEntry entry in GetEntries())
            {
                if (entry.HasSound &&
                    String.Equals(
                        entry.SoundResRef,
                        soundResRef,
                        StringComparison.OrdinalIgnoreCase))
                {
                    results.Add(entry);
                }
            }

            return results.ToArray();
        }

        #endregion

        #region Change Tracking

        private void CaptureOriginalReferences()
        {
            _originalReferences =
                (int[])_references.Clone();
        }

        public int GetOriginalReference(int index)
        {
            ValidateIndex(index);

            return _originalReferences[index];
        }

        public int[] GetOriginalReferences()
        {
            return (int[])_originalReferences.Clone();
        }

        public bool IsReferenceModified(int index)
        {
            ValidateIndex(index);

            return _references[index] !=
                _originalReferences[index];
        }

        public int[] GetModifiedIndices()
        {
            List<int> indices = new List<int>();

            for (int i = 0; i < ReferenceCount; i++)
            {
                if (IsReferenceModified(i))
                {
                    indices.Add(i);
                }
            }

            return indices.ToArray();
        }

        public int ModifiedReferenceCount
        {
            get { return GetModifiedIndices().Length; }
        }

        public void ResetReference(int index)
        {
            ValidateIndex(index);

            if (!IsReferenceModified(index))
            {
                return;
            }

            _references[index] =
                _originalReferences[index];

            NotifyReferenceChanged();
        }

        public void ResetChanges()
        {
            _references =
                (int[])_originalReferences.Clone();

            RaiseEvent(ChangesReset);
            RaiseEvent(SoundSetChanged);
        }

        public void CancelChanges()
        {
            ResetChanges();
        }

        #endregion

        #region Sound Set Validation

        public string[] GetValidationErrors()
        {
            List<string> errors = new List<string>();

            if (_ssf == null)
            {
                errors.Add("No SSF resource is loaded.");

                return errors.ToArray();
            }

            for (int i = 0; i < ReferenceCount; i++)
            {
                if (!IsValidReference(_references[i]))
                {
                    errors.Add(
                        String.Format(
                            "Slot {0} contains an invalid reference: {1}.",
                            i,
                            _references[i]));
                }
            }

            return errors.ToArray();
        }

        public string[] GetValidationWarnings()
        {
            List<string> warnings =
                new List<string>();

            if (!HasDialogTlk)
            {
                warnings.Add(
                    "No Dialog.Tlk is loaded. " +
                    "Descriptions and sounds cannot be resolved.");
            }

            if (!HasGameVersion)
            {
                warnings.Add(
                    "No specific KotOR game version is assigned.");
            }

            if (IsEmpty)
            {
                warnings.Add(
                    "All sound set references are empty.");
            }

            return warnings.ToArray();
        }

        public void Validate()
        {
            string[] errors = GetValidationErrors();

            if (errors.Length > 0)
            {
                throw new InvalidOperationException(
                    String.Join(
                        Environment.NewLine,
                        errors));
            }
        }

        public string GetValidationInformation()
        {
            StringBuilder builder =
                new StringBuilder();

            string[] errors = GetValidationErrors();

            string[] warnings = GetValidationWarnings();

            builder.AppendLine(
                "Errors: " + errors.Length);

            foreach (string error in errors)
            {
                builder.AppendLine(" - " + error);
            }

            builder.AppendLine(
                "Warnings: " + warnings.Length);

            foreach (string warning in warnings)
            {
                builder.AppendLine(" - " + warning);
            }

            return builder.ToString();
        }

        #endregion

        #region Resource Serialization

        public clsSSF BuildResource()
        {
            Validate();

            clsSSF resource = new clsSSF(
                _kotorVersionIndex);

            resource.DialogTlk = _dialogTlk;

            for (int i = 0; i < ReferenceCount; i++)
            {
                resource.SetReference(
                    i,
                    _references[i]);
            }

            return resource;
        }

        public void ApplyChanges()
        {
            Validate();

            for (int i = 0; i < ReferenceCount; i++)
            {
                _ssf.SetReference(
                    i,
                    _references[i]);
            }

            CaptureOriginalReferences();

            RaiseEvent(ChangesApplied);
        }

        public byte[] ToByteArray()
        {
            return BuildResource().ToByteArray();
        }

        public void Write(Stream stream)
        {
            if (stream == null)
            {
                throw new ArgumentNullException(
                    "stream");
            }

            if (!stream.CanWrite)
            {
                throw new ArgumentException(
                    "The stream is not writable.",
                    "stream");
            }

            byte[] data = ToByteArray();

            stream.Write(data, 0, data.Length);
        }

        #endregion

        #region File Management

        public void SetEditingFilePath(string filePath)
        {
            _editingFilePath =
                String.IsNullOrWhiteSpace(filePath)
                ? String.Empty
                : Path.GetFullPath(filePath);
        }

        public void ClearEditingFilePath()
        {
            _editingFilePath = String.Empty;

            _isDirectEdit = false;
        }

        public void SetDirectEditMode(
            bool enabled,
            string filePath)
        {
            SetEditingFilePath(filePath);

            _isDirectEdit = enabled;
        }

        public void SetFormName(string name)
        {
            EditorName = name;
        }

        #endregion

        #region Saving

        public bool Save()
        {
            if (!HasEditingPath)
            {
                throw new InvalidOperationException(
                    "No SSF destination path has been assigned.");
            }

            return Save(_editingFilePath, true);
        }

        public bool Save(string filePath)
        {
            return Save(filePath, true);
        }

        public bool Save(
            string filePath,
            bool overwrite)
        {
            if (String.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException(
                    "A destination path is required.",
                    "filePath");
            }

            string fullPath = Path.GetFullPath(filePath);

            if (!String.Equals(
                Path.GetExtension(fullPath),
                ResourceExtension,
                StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException(
                    "The destination must have an .ssf extension.",
                    "filePath");
            }

            string directory =
                Path.GetDirectoryName(fullPath);

            if (!Directory.Exists(directory))
            {
                throw new DirectoryNotFoundException(
                    directory);
            }

            if (File.Exists(fullPath) && !overwrite)
            {
                throw new IOException(
                    "The destination file already exists.");
            }

            clsSSF resource = BuildResource();

            string temporaryPath = Path.Combine(
                directory,
                Guid.NewGuid().ToString("N") + ".ssf");

            try
            {
                resource.WriteFile(temporaryPath);

                if (File.Exists(fullPath))
                {
                    if (!overwrite)
                    {
                        throw new IOException(
                            "The destination file already exists.");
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

            for (int i = 0; i < ReferenceCount; i++)
            {
                _ssf.SetReference(
                    i,
                    _references[i]);
            }

            _editingFilePath = fullPath;

            _editorName = Path.GetFileName(fullPath);

            CaptureOriginalReferences();

            RaiseEvent(SoundSetSaved);

            return true;
        }

        public bool SaveAs(string filePath)
        {
            return Save(filePath, false);
        }

        public bool SaveAs(
            string filePath,
            bool overwrite)
        {
            return Save(filePath, overwrite);
        }

        public bool SaveToDirectory(
            string directory,
            string filename,
            bool overwrite = false)
        {
            if (String.IsNullOrWhiteSpace(filename))
            {
                throw new ArgumentException(
                    "A filename is required.",
                    "filename");
            }

            filename = Path.GetFileName(filename);

            if (!filename.EndsWith(
                ResourceExtension,
                StringComparison.OrdinalIgnoreCase))
            {
                filename += ResourceExtension;
            }

            return Save(
                Path.Combine(directory, filename),
                overwrite);
        }

        #endregion

        #region Information

        public string GetEditorTitle()
        {
            string name = _editorName;

            if (String.IsNullOrEmpty(name))
            {
                name = EditingFileName;
            }

            if (String.IsNullOrEmpty(name))
            {
                name = "Untitled";
            }

            return "SSF Editor - " +
                name +
                (HasChanges ? " *" : String.Empty);
        }

        public string GetReferenceInformation(int index)
        {
            return GetEntry(index).ToString();
        }

        public string GetReferencesInformation()
        {
            StringBuilder builder =
                new StringBuilder();

            foreach (SoundSetEntry entry in GetEntries())
            {
                builder.AppendLine(entry.ToString());
            }

            return builder.ToString();
        }

        public string GetInformation()
        {
            StringBuilder builder =
                new StringBuilder();

            builder.AppendLine(GetEditorTitle());

            builder.AppendLine(
                "Game: " + GameName);

            builder.AppendLine(
                "Path: " + EditingFilePath);

            builder.AppendLine(
                GetDialogTlkInformation());

            builder.AppendLine(
                "Total references: " + ReferenceCount);

            builder.AppendLine(
                "Assigned references: " +
                AssignedReferenceCount);

            builder.AppendLine(
                "Empty references: " +
                EmptyReferenceCount);

            builder.AppendLine(
                "Invalid references: " +
                InvalidReferenceCount);

            builder.AppendLine(
                "Modified references: " +
                ModifiedReferenceCount);

            builder.AppendLine(
                "Has changes: " + HasChanges);

            builder.AppendLine();

            builder.Append(
                GetReferencesInformation());

            return builder.ToString();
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
    }
}