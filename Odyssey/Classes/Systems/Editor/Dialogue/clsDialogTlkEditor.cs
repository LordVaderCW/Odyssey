using System;
using System.IO;
using System.Data;
using System.Text;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;

using Odyssey.Classes.Global.Shared;
using Odyssey.Classes.Global.Settings;
using Odyssey.Classes.Systems.Dialogue;

namespace Odyssey.Classes.Systems.Editor.Dialogue
{
    public sealed class clsDialogTlkEditor : IDisposable
    {
        public const int MaximumSoundResRefLength = 16;

        public const int InvalidStringReference = -1;

        public const string DefaultFileName = "dialog.tlk";

        public const string DefaultTableName = "DialogTlk";

        public const string DefaultDataSetName = "DialogTlkFile";

        #region Backing Fields

        private clsDialogTlk _dialogTlk;

        private List<DialogTlkStrDataElement> _entries =
            new List<DialogTlkStrDataElement>();

        private List<DialogTlkStrDataElement> _originalEntries =
            new List<DialogTlkStrDataElement>();

        private readonly HashSet<int> _modifiedEntries =
            new HashSet<int>();

        private string _currentFilePath = String.Empty;

        private string _filterExpression = String.Empty;

        private string _sortExpression = "[index] ASC";

        private int _currentStringReference =
            InvalidStringReference;

        private bool _useApplyButton = true;

        private bool _hasPendingChanges;

        private string _pendingText = String.Empty;

        private string _pendingSoundResRef = String.Empty;

        private bool _isDisposed;

        private bool _isBusy;

        #endregion

        #region Events

        public event EventHandler TableLoaded;

        public event EventHandler TableSaved;

        public event EventHandler TableCleared;

        public event EventHandler EntryChanged;

        public event EventHandler EntryAdded;

        public event EventHandler SelectionChanged;

        public event EventHandler FilterChanged;

        public event EventHandler PendingChangesChanged;

        public event EventHandler<
            DialogTlkEditorProgressEventArgs> ProgressChanged;

        #endregion

        #region Constructors

        public clsDialogTlkEditor()
        {
        }

        public clsDialogTlkEditor(string inputPath)
            : this()
        {
            Load(inputPath);
        }

        public clsDialogTlkEditor(byte[] data)
            : this()
        {
            Load(data);
        }

        public clsDialogTlkEditor(
            byte[] data,
            string sourceFilePath)
            : this()
        {
            Load(data, sourceFilePath);
        }

        #endregion

        #region Properties

        public bool IsDisposed
        {
            get { return _isDisposed; }
        }

        public bool IsBusy
        {
            get { return _isBusy; }
        }

        public bool IsLoaded
        {
            get
            {
                return !_isDisposed &&
                    _dialogTlk != null;
            }
        }

        public bool HasEntries
        {
            get
            {
                EnsureNotDisposed();

                return _entries.Count > 0;
            }
        }

        public bool IsEmpty
        {
            get
            {
                return !HasEntries;
            }
        }

        public int EntryCount
        {
            get
            {
                EnsureNotDisposed();

                return _entries.Count;
            }
        }

        public int OriginalEntryCount
        {
            get
            {
                EnsureNotDisposed();

                return _originalEntries.Count;
            }
        }

        public int ModifiedEntryCount
        {
            get
            {
                EnsureNotDisposed();

                return _modifiedEntries.Count;
            }
        }

        public int AddedEntryCount
        {
            get
            {
                EnsureNotDisposed();

                return Math.Max(
                    0,
                    _entries.Count -
                    _originalEntries.Count);
            }
        }

        public int MinimumStringReference
        {
            get
            {
                return HasEntries
                    ? 0
                    : InvalidStringReference;
            }
        }

        public int MaximumStringReference
        {
            get
            {
                return EntryCount - 1;
            }
        }

        public int CurrentStringReference
        {
            get
            {
                EnsureNotDisposed();

                return _currentStringReference;
            }
        }

        public bool HasSelection
        {
            get
            {
                return IsValidStringReference(
                    _currentStringReference);
            }
        }

        public string CurrentFilePath
        {
            get
            {
                EnsureNotDisposed();

                return _currentFilePath;
            }
        }

        public string CurrentFileName
        {
            get
            {
                return String.IsNullOrEmpty(CurrentFilePath)
                    ? String.Empty
                    : Path.GetFileName(CurrentFilePath);
            }
        }

        public string CurrentDirectory
        {
            get
            {
                return String.IsNullOrEmpty(CurrentFilePath)
                    ? String.Empty
                    : Path.GetDirectoryName(CurrentFilePath);
            }
        }

        public bool HasFilePath
        {
            get
            {
                return !String.IsNullOrEmpty(
                    CurrentFilePath);
            }
        }

        public int LanguageID
        {
            get
            {
                EnsureLoaded();

                return Convert.ToInt32(
                    _dialogTlk.LanguageID);
            }
        }

        public Encoding TextEncoding
        {
            get
            {
                EnsureLoaded();

                return _dialogTlk.TextEncoding;
            }
        }

        public bool IsModified
        {
            get
            {
                EnsureNotDisposed();

                return _modifiedEntries.Count > 0 ||
                    _hasPendingChanges ||
                    _entries.Count !=
                    _originalEntries.Count;
            }
        }

        public bool CanSave
        {
            get
            {
                return IsLoaded &&
                    !_isBusy;
            }
        }

        public bool HasPendingChanges
        {
            get
            {
                EnsureNotDisposed();

                return _hasPendingChanges;
            }
        }

        public bool UseApplyButton
        {
            get
            {
                EnsureNotDisposed();

                return _useApplyButton;
            }
            set
            {
                EnsureNotBusy();

                if (_useApplyButton == value)
                {
                    return;
                }

                if (!value && _hasPendingChanges)
                {
                    ApplyPendingChanges();
                }

                _useApplyButton = value;
            }
        }

        public string PendingText
        {
            get
            {
                EnsureNotDisposed();

                return _pendingText;
            }
            set
            {
                EnsureSelection();

                SetPendingEntry(
                    value,
                    _pendingSoundResRef);
            }
        }

        public string PendingSoundResRef
        {
            get
            {
                EnsureNotDisposed();

                return _pendingSoundResRef;
            }
            set
            {
                EnsureSelection();

                SetPendingEntry(
                    _pendingText,
                    value);
            }
        }

        public string FilterExpression
        {
            get
            {
                EnsureNotDisposed();

                return _filterExpression;
            }
        }

        public string SortExpression
        {
            get
            {
                EnsureNotDisposed();

                return _sortExpression;
            }
        }

        public bool HasFilter
        {
            get
            {
                return !String.IsNullOrWhiteSpace(
                    FilterExpression);
            }
        }

        public int VisibleEntryCount
        {
            get
            {
                using (DataTable table = BuildDataTable())
                using (DataView view = CreateDataView(table))
                {
                    return view.Count;
                }
            }
        }

        #endregion

        #region Resource Loading

        public void Load(string inputPath)
        {
            Load(
                inputPath,
                CancellationToken.None);
        }

        public void Load(
            string inputPath,
            CancellationToken cancellationToken)
        {
            EnsureNotBusy();

            if (String.IsNullOrWhiteSpace(inputPath))
            {
                throw new ArgumentException(
                    "A TLK file path is required.",
                    "inputPath");
            }

            cancellationToken.ThrowIfCancellationRequested();

            string fullPath =
                Path.GetFullPath(inputPath);

            clsDialogTlk resource =
                new clsDialogTlk(fullPath, true);

            LoadOwnedResource(
                resource,
                fullPath,
                cancellationToken);
        }

        public void Load(byte[] data)
        {
            Load(
                data,
                String.Empty);
        }

        public void Load(
            byte[] data,
            string sourceFilePath)
        {
            Load(
                data,
                sourceFilePath,
                CancellationToken.None);
        }

        public void Load(
            byte[] data,
            string sourceFilePath,
            CancellationToken cancellationToken)
        {
            EnsureNotBusy();

            if (data == null)
            {
                throw new ArgumentNullException(
                    "data");
            }

            cancellationToken.ThrowIfCancellationRequested();

            clsDialogTlk resource =
                new clsDialogTlk(data);

            LoadOwnedResource(
                resource,
                sourceFilePath,
                cancellationToken);
        }

        public void Load(Stream stream)
        {
            Load(
                stream,
                CancellationToken.None);
        }

        public void Load(
            Stream stream,
            CancellationToken cancellationToken)
        {
            EnsureNotBusy();

            if (stream == null)
            {
                throw new ArgumentNullException(
                    "stream");
            }

            if (!stream.CanRead)
            {
                throw new ArgumentException(
                    "The stream must be readable.",
                    "stream");
            }

            using (MemoryStream memory =
                new MemoryStream())
            {
                byte[] buffer =
                    new byte[65536];

                int bytesRead;

                while ((bytesRead = stream.Read(
                    buffer,
                    0,
                    buffer.Length)) > 0)
                {
                    cancellationToken
                        .ThrowIfCancellationRequested();

                    memory.Write(
                        buffer,
                        0,
                        bytesRead);
                }

                Load(
                    memory.ToArray(),
                    String.Empty,
                    cancellationToken);
            }
        }

        private void LoadOwnedResource(
            clsDialogTlk resource,
            string sourceFilePath,
            CancellationToken cancellationToken)
        {
            bool adopted = false;

            _isBusy = true;

            try
            {
                int count =
                    resource.StringCount;

                List<DialogTlkStrDataElement> entries =
                    new List<DialogTlkStrDataElement>(
                        count);

                List<DialogTlkStrDataElement> originals =
                    new List<DialogTlkStrDataElement>(
                        count);

                RaiseProgress(
                    "Loading",
                    0,
                    count);

                for (int i = 0; i < count; i++)
                {
                    cancellationToken
                        .ThrowIfCancellationRequested();

                    DialogTlkStrDataElement entry =
                        resource.GetStringDataElement(i);

                    entries.Add(
                        CloneEntry(entry));

                    originals.Add(
                        CloneEntry(entry));

                    if (ShouldReportProgress(
                        i + 1,
                        count))
                    {
                        RaiseProgress(
                            "Loading",
                            i + 1,
                            count);
                    }
                }

                cancellationToken
                    .ThrowIfCancellationRequested();

                clsDialogTlk previous =
                    _dialogTlk;

                _dialogTlk = resource;

                adopted = true;

                _entries = entries;
                _originalEntries = originals;

                _currentFilePath =
                    sourceFilePath ?? String.Empty;

                _modifiedEntries.Clear();

                _filterExpression = String.Empty;

                _sortExpression = "[index] ASC";

                _currentStringReference =
                    InvalidStringReference;

                ClearPendingState();

                if (previous != null)
                {
                    previous.Dispose();
                }
            }
            finally
            {
                _isBusy = false;

                if (!adopted)
                {
                    resource.Dispose();
                }
            }

            RaiseEvent(TableLoaded);
            RaiseEvent(SelectionChanged);
            RaiseEvent(FilterChanged);
        }

        public void LoadGameTalkTable(
            string gameDirectory)
        {
            if (String.IsNullOrWhiteSpace(
                gameDirectory))
            {
                throw new ArgumentException(
                    "A game directory is required.",
                    "gameDirectory");
            }

            Load(
                Path.Combine(
                    gameDirectory,
                    DefaultFileName));
        }

        public void LoadGameTalkTable(
            int kotorVersionIndex)
        {
            if (kotorVersionIndex != 0 &&
                kotorVersionIndex != 1)
            {
                throw new ArgumentOutOfRangeException(
                    "kotorVersionIndex");
            }

            Options settings =
                UserSettings.GetSettings();

            LoadGameTalkTable(
                settings.KotorLocation(
                    kotorVersionIndex));
        }

        public void Reload()
        {
            EnsureNotBusy();
            EnsureLoaded();

            if (!HasFilePath)
            {
                throw new InvalidOperationException(
                    "The talk table has no source file path.");
            }

            Load(_currentFilePath);
        }

        public void Clear()
        {
            EnsureNotBusy();

            clsDialogTlk previous =
                _dialogTlk;

            _dialogTlk = null;

            _entries.Clear();
            _originalEntries.Clear();
            _modifiedEntries.Clear();

            _currentFilePath = String.Empty;
            _filterExpression = String.Empty;
            _sortExpression = "[index] ASC";

            _currentStringReference =
                InvalidStringReference;

            ClearPendingState();

            if (previous != null)
            {
                previous.Dispose();
            }

            RaiseEvent(TableCleared);
            RaiseEvent(SelectionChanged);
            RaiseEvent(FilterChanged);
        }

        #endregion

        #region Entry Cloning and Comparison

        private static DialogTlkStrDataElement CloneEntry(
            DialogTlkStrDataElement source)
        {
            DialogTlkStrDataElement result =
                new DialogTlkStrDataElement();

            result.Flags = source.Flags;
            result.Text = source.Text;
            result.SoundResRef = source.SoundResRef;
            result.SoundLength = source.SoundLength;
            result.VolumeVariance = source.VolumeVariance;
            result.PitchVariance = source.PitchVariance;

            return result;
        }

        private static bool EntriesEqual(
            DialogTlkStrDataElement first,
            DialogTlkStrDataElement second)
        {
            return first.Flags == second.Flags &&

                String.Equals(
                    first.Text,
                    second.Text,
                    StringComparison.Ordinal) &&

                String.Equals(
                    first.SoundResRef,
                    second.SoundResRef,
                    StringComparison.Ordinal) &&

                first.SoundLength.Equals(
                    second.SoundLength) &&

                first.VolumeVariance ==
                    second.VolumeVariance &&

                first.PitchVariance ==
                    second.PitchVariance;
        }

        private void UpdateModifiedState(
            int stringReference)
        {
            if (stringReference >=
                _originalEntries.Count)
            {
                _modifiedEntries.Add(
                    stringReference);

                return;
            }

            if (EntriesEqual(
                _entries[stringReference],
                _originalEntries[stringReference]))
            {
                _modifiedEntries.Remove(
                    stringReference);
            }
            else
            {
                _modifiedEntries.Add(
                    stringReference);
            }
        }

        #endregion

        #region String Reference Validation

        public bool IsValidStringReference(
            int stringReference)
        {
            EnsureNotDisposed();

            return stringReference >= 0 &&
                stringReference < _entries.Count;
        }

        public void ValidateStringReference(
            int stringReference)
        {
            if (!IsValidStringReference(
                stringReference))
            {
                throw new ArgumentOutOfRangeException(
                    "stringReference",
                    "The specified StrRef does not exist.");
            }
        }

        public bool IsEntryModified(
            int stringReference)
        {
            ValidateStringReference(
                stringReference);

            return _modifiedEntries.Contains(
                stringReference);
        }

        public bool IsEntryAdded(
            int stringReference)
        {
            ValidateStringReference(
                stringReference);

            return stringReference >=
                _originalEntries.Count;
        }

        public int[] GetModifiedStringReferences()
        {
            EnsureNotDisposed();

            int[] result =
                new int[_modifiedEntries.Count];

            _modifiedEntries.CopyTo(result);

            Array.Sort(result);

            return result;
        }

        #endregion

        #region Entry Access

        public DialogTlkStrDataElement GetEntry(
            int stringReference)
        {
            ValidateStringReference(
                stringReference);

            return CloneEntry(
                _entries[stringReference]);
        }

        public bool TryGetEntry(
            int stringReference,
            out DialogTlkStrDataElement entry)
        {
            entry =
                default(DialogTlkStrDataElement);

            if (!IsValidStringReference(
                stringReference))
            {
                return false;
            }

            entry = GetEntry(
                stringReference);

            return true;
        }

        public DialogTlkStrDataElement GetOriginalEntry(
            int stringReference)
        {
            EnsureLoaded();

            if (stringReference < 0 ||
                stringReference >=
                _originalEntries.Count)
            {
                throw new ArgumentOutOfRangeException(
                    "stringReference");
            }

            return CloneEntry(
                _originalEntries[stringReference]);
        }

        public DialogTlkStrDataElement GetCurrentEntry()
        {
            EnsureSelection();

            return GetEntry(
                _currentStringReference);
        }

        public IList<DialogTlkStrDataElement> GetEntries()
        {
            EnsureLoaded();

            List<DialogTlkStrDataElement> result =
                new List<DialogTlkStrDataElement>(
                    _entries.Count);

            foreach (DialogTlkStrDataElement entry
                in _entries)
            {
                result.Add(
                    CloneEntry(entry));
            }

            return result.AsReadOnly();
        }

        public string GetText(
            int stringReference)
        {
            ValidateStringReference(
                stringReference);

            return _entries[stringReference].Text
                ?? String.Empty;
        }

        public string GetSoundResRef(
            int stringReference)
        {
            ValidateStringReference(
                stringReference);

            return _entries[stringReference].SoundResRef
                ?? String.Empty;
        }

        public float GetSoundLength(
            int stringReference)
        {
            ValidateStringReference(
                stringReference);

            return _entries[stringReference].SoundLength;
        }

        public bool HasText(
            int stringReference)
        {
            return !String.IsNullOrEmpty(
                GetText(stringReference));
        }

        public bool HasSound(
            int stringReference)
        {
            return !String.IsNullOrEmpty(
                GetSoundResRef(stringReference));
        }

        public bool IsEntryEmpty(
            int stringReference)
        {
            return !HasText(stringReference) &&
                !HasSound(stringReference);
        }

        #endregion

        #region Text and Sound Validation

        public static string NormalizeText(
            string text)
        {
            if (text == null)
            {
                return String.Empty;
            }

            return text
                .Replace("\r\n", "\n")
                .Replace("\r", "\n");
        }

        public static string FormatTextForDisplay(
            string text)
        {
            return NormalizeText(text)
                .Replace("\n", Environment.NewLine);
        }

        public static string NormalizeSoundResRef(
            string soundResRef)
        {
            return soundResRef == null
                ? String.Empty
                : soundResRef.Trim()
                    .ToLowerInvariant();
        }

        public static bool IsValidSoundResRef(
            string soundResRef)
        {
            if (String.IsNullOrEmpty(soundResRef))
            {
                return true;
            }

            if (soundResRef.Length >
                MaximumSoundResRefLength)
            {
                return false;
            }

            for (int i = 0;
                i < soundResRef.Length;
                i++)
            {
                char character =
                    soundResRef[i];

                bool valid =
                    (character >= 'a' &&
                     character <= 'z') ||

                    (character >= 'A' &&
                     character <= 'Z') ||

                    (character >= '0' &&
                     character <= '9') ||

                    character == '_' ||
                    character == '-';

                if (!valid)
                {
                    return false;
                }
            }

            return true;
        }

        public static void ValidateSoundResRef(
            string soundResRef)
        {
            if (!IsValidSoundResRef(soundResRef))
            {
                throw new ArgumentException(
                    "A sound resource reference must contain " +
                    "no more than 16 valid ASCII characters.",
                    "soundResRef");
            }
        }

        public static void ValidateSoundLength(
            float soundLength)
        {
            if (Single.IsNaN(soundLength) ||
                Single.IsInfinity(soundLength) ||
                soundLength < 0.0F)
            {
                throw new ArgumentOutOfRangeException(
                    "soundLength");
            }
        }

        public bool CanEncodeText(string text)
        {
            EnsureLoaded();

            Encoding encoding =
                (Encoding)TextEncoding.Clone();

            encoding.EncoderFallback =
                EncoderFallback.ExceptionFallback;

            try
            {
                encoding.GetByteCount(
                    text ?? String.Empty);

                return true;
            }
            catch (EncoderFallbackException)
            {
                return false;
            }
        }

        #endregion

        #region Entry Modification

        public void SetEntry(
            int stringReference,
            DialogTlkStrDataElement entry)
        {
            EnsureNotBusy();

            ValidateStringReference(
                stringReference);

            EnsureNoPendingChanges();

            DialogTlkStrDataElement replacement =
                CloneEntry(entry);

            replacement.Text =
                replacement.Text ?? String.Empty;

            replacement.SoundResRef =
                replacement.SoundResRef ?? String.Empty;

            ValidateSoundResRef(
                replacement.SoundResRef);

            ValidateSoundLength(
                replacement.SoundLength);

            if (!CanEncodeText(replacement.Text))
            {
                throw new EncoderFallbackException(
                    "The text contains characters that " +
                    "cannot be represented by the TLK encoding.");
            }

            ReplaceEntry(
                stringReference,
                replacement);
        }

        public void SetEntry(
            int stringReference,
            string text,
            string soundResRef)
        {
            EnsureNotBusy();

            ValidateStringReference(
                stringReference);

            EnsureNoPendingChanges();

            DialogTlkStrDataElement replacement =
                BuildEditedEntry(
                    _entries[stringReference],
                    text,
                    soundResRef);

            ReplaceEntry(
                stringReference,
                replacement);
        }

        public void SetText(
            int stringReference,
            string text)
        {
            SetEntry(
                stringReference,
                text,
                GetSoundResRef(stringReference));
        }

        public void SetSoundResRef(
            int stringReference,
            string soundResRef)
        {
            SetEntry(
                stringReference,
                GetText(stringReference),
                soundResRef);
        }

        public void SetSoundLength(
            int stringReference,
            float soundLength)
        {
            EnsureNotBusy();

            ValidateStringReference(
                stringReference);

            EnsureNoPendingChanges();

            ValidateSoundLength(soundLength);

            DialogTlkStrDataElement entry =
                GetEntry(stringReference);

            entry.SoundLength = soundLength;

            if (soundLength > 0.0F)
            {
                if (String.IsNullOrEmpty(
                    entry.SoundResRef))
                {
                    throw new InvalidOperationException(
                        "A sound reference is required " +
                        "before setting its duration.");
                }

                entry.Flags |= 4;
            }
            else if ((entry.Flags & 4) != 0)
            {
                entry.Flags -= 4;
            }

            ReplaceEntry(
                stringReference,
                entry);
        }

        public void ClearEntry(
            int stringReference)
        {
            SetEntry(
                stringReference,
                String.Empty,
                String.Empty);
        }

        public void ClearText(
            int stringReference)
        {
            SetText(
                stringReference,
                String.Empty);
        }

        public void ClearSound(
            int stringReference)
        {
            SetSoundResRef(
                stringReference,
                String.Empty);
        }

        private DialogTlkStrDataElement BuildEditedEntry(
            DialogTlkStrDataElement source,
            string text,
            string soundResRef)
        {
            DialogTlkStrDataElement entry =
                CloneEntry(source);

            string normalizedText =
                NormalizeText(text);

            string normalizedSound =
                NormalizeSoundResRef(soundResRef);

            ValidateSoundResRef(
                normalizedSound);

            if (!CanEncodeText(normalizedText))
            {
                throw new EncoderFallbackException(
                    "The dialogue text cannot be represented " +
                    "by the current TLK encoding.");
            }

            bool soundChanged =
                !String.Equals(
                    entry.SoundResRef ?? String.Empty,
                    normalizedSound,
                    StringComparison.OrdinalIgnoreCase);

            entry.Text = normalizedText;
            entry.SoundResRef = normalizedSound;

            if (entry.Text.Length > 0)
            {
                entry.Flags |= 1;
            }
            else if ((entry.Flags & 1) != 0)
            {
                entry.Flags -= 1;
            }

            if (entry.SoundResRef.Length > 0)
            {
                entry.Flags |= 2;
            }
            else if ((entry.Flags & 2) != 0)
            {
                entry.Flags -= 2;
            }

            // The previous duration and variance values
            // may no longer describe the replacement sound.

            if (soundChanged ||
                entry.SoundResRef.Length == 0)
            {
                entry.SoundLength = 0.0F;
                entry.VolumeVariance = 0;
                entry.PitchVariance = 0;

                if ((entry.Flags & 4) != 0)
                {
                    entry.Flags -= 4;
                }
            }

            // Preserve all unrelated flag bits.

            if (entry.Flags == 0)
            {
                entry.Flags = 32768;
            }

            return entry;
        }

        private void ReplaceEntry(
            int stringReference,
            DialogTlkStrDataElement replacement)
        {
            if (EntriesEqual(
                _entries[stringReference],
                replacement))
            {
                return;
            }

            _entries[stringReference] =
                CloneEntry(replacement);

            UpdateModifiedState(
                stringReference);

            if (_currentStringReference ==
                stringReference)
            {
                LoadPendingState();
            }

            RaiseEvent(EntryChanged);
        }

        #endregion

        #region Entry Creation

        public int AddEntry(
            string text,
            string soundResRef)
        {
            EnsureNotBusy();
            EnsureLoaded();
            EnsureNoPendingChanges();

            DialogTlkStrDataElement entry =
                new DialogTlkStrDataElement();

            entry.Text = String.Empty;
            entry.SoundResRef = String.Empty;

            entry = BuildEditedEntry(
                entry,
                text,
                soundResRef);

            int stringReference =
                _entries.Count;

            _entries.Add(entry);

            _modifiedEntries.Add(
                stringReference);

            RaiseEvent(EntryAdded);

            return stringReference;
        }

        public int AddEntry(string text)
        {
            return AddEntry(
                text,
                String.Empty);
        }

        public int AddEmptyEntry()
        {
            return AddEntry(
                String.Empty,
                String.Empty);
        }

        public int DuplicateEntry(
            int stringReference)
        {
            EnsureNotBusy();
            EnsureNoPendingChanges();

            DialogTlkStrDataElement entry =
                GetEntry(stringReference);

            int newStringReference =
                _entries.Count;

            _entries.Add(entry);

            _modifiedEntries.Add(
                newStringReference);

            RaiseEvent(EntryAdded);

            return newStringReference;
        }

        #endregion

        #region Entry Navigation

        public void SelectEntry(
            int stringReference)
        {
            EnsureNotBusy();

            ValidateStringReference(
                stringReference);

            if (_currentStringReference ==
                stringReference)
            {
                return;
            }

            EnsureNoPendingChanges();

            _currentStringReference =
                stringReference;

            LoadPendingState();

            RaiseEvent(SelectionChanged);
        }

        public bool TrySelectEntry(
            int stringReference)
        {
            EnsureNotBusy();

            if (!IsValidStringReference(
                stringReference))
            {
                return false;
            }

            if (_hasPendingChanges &&
                stringReference !=
                _currentStringReference)
            {
                return false;
            }

            SelectEntry(
                stringReference);

            return true;
        }

        public bool SelectFirstEntry()
        {
            return TrySelectEntry(0);
        }

        public bool SelectLastEntry()
        {
            return TrySelectEntry(
                MaximumStringReference);
        }

        public bool SelectNextEntry()
        {
            if (_currentStringReference >=
                MaximumStringReference)
            {
                return false;
            }

            return TrySelectEntry(
                _currentStringReference + 1);
        }

        public bool SelectPreviousEntry()
        {
            if (_currentStringReference <= 0)
            {
                return false;
            }

            return TrySelectEntry(
                _currentStringReference - 1);
        }

        public void ClearSelection()
        {
            EnsureNotBusy();
            EnsureNoPendingChanges();

            _currentStringReference =
                InvalidStringReference;

            ClearPendingState();

            RaiseEvent(SelectionChanged);
        }

        public bool SelectVisibleEntry(
            int visibleIndex)
        {
            using (DataTable table = BuildDataTable())
            using (DataView view = CreateDataView(table))
            {
                if (visibleIndex < 0 ||
                    visibleIndex >= view.Count)
                {
                    return false;
                }

                int stringReference =
                    Convert.ToInt32(
                        view[visibleIndex]["index"]);

                return TrySelectEntry(
                    stringReference);
            }
        }

        public int GetVisibleEntryIndex(
            int stringReference)
        {
            ValidateStringReference(
                stringReference);

            using (DataTable table = BuildDataTable())
            using (DataView view = CreateDataView(table))
            {
                for (int i = 0;
                    i < view.Count;
                    i++)
                {
                    if (Convert.ToInt32(
                        view[i]["index"]) ==
                        stringReference)
                    {
                        return i;
                    }
                }
            }

            return -1;
        }

        #endregion

        #region Pending Changes

        private void LoadPendingState()
        {
            if (!HasSelection)
            {
                ClearPendingState();

                return;
            }

            DialogTlkStrDataElement entry =
                _entries[_currentStringReference];

            _pendingText =
                entry.Text ?? String.Empty;

            _pendingSoundResRef =
                entry.SoundResRef ?? String.Empty;

            _hasPendingChanges = false;
        }

        private void ClearPendingState()
        {
            _pendingText = String.Empty;
            _pendingSoundResRef = String.Empty;
            _hasPendingChanges = false;
        }

        public void SetPendingEntry(
            string text,
            string soundResRef)
        {
            EnsureNotBusy();
            EnsureSelection();

            string normalizedText =
                NormalizeText(text);

            string normalizedSound =
                NormalizeSoundResRef(soundResRef);

            if (!_useApplyButton)
            {
                DialogTlkStrDataElement replacement =
                    BuildEditedEntry(
                        _entries[_currentStringReference],
                        normalizedText,
                        normalizedSound);

                ReplaceEntry(
                    _currentStringReference,
                    replacement);

                RaiseEvent(PendingChangesChanged);

                return;
            }

            _pendingText = normalizedText;

            _pendingSoundResRef = normalizedSound;

            _hasPendingChanges =
                !String.Equals(
                    _pendingText,
                    GetText(_currentStringReference),
                    StringComparison.Ordinal) ||

                !String.Equals(
                    _pendingSoundResRef,
                    GetSoundResRef(
                        _currentStringReference),
                    StringComparison.Ordinal);

            RaiseEvent(PendingChangesChanged);
        }

        public void ApplyPendingChanges()
        {
            EnsureNotBusy();

            if (!_hasPendingChanges)
            {
                return;
            }

            EnsureSelection();

            DialogTlkStrDataElement replacement =
                BuildEditedEntry(
                    _entries[_currentStringReference],
                    _pendingText,
                    _pendingSoundResRef);

            _hasPendingChanges = false;

            ReplaceEntry(
                _currentStringReference,
                replacement);

            LoadPendingState();

            RaiseEvent(PendingChangesChanged);
        }

        public void DiscardPendingChanges()
        {
            EnsureNotBusy();

            LoadPendingState();

            RaiseEvent(PendingChangesChanged);
        }

        public string[] GetPendingValidationErrors()
        {
            EnsureNotDisposed();

            List<string> errors =
                new List<string>();

            if (!HasSelection)
            {
                errors.Add(
                    "No talk-table entry is selected.");

                return errors.ToArray();
            }

            if (!IsValidSoundResRef(
                _pendingSoundResRef))
            {
                errors.Add(
                    "The sound resource reference is invalid.");
            }

            if (!CanEncodeText(
                _pendingText))
            {
                errors.Add(
                    "The text contains unsupported characters.");
            }

            return errors.ToArray();
        }

        #endregion

        #region Change Management

        public bool RevertEntry(
            int stringReference)
        {
            EnsureNotBusy();

            ValidateStringReference(
                stringReference);

            EnsureNoPendingChanges();

            if (stringReference >=
                _originalEntries.Count)
            {
                return false;
            }

            ReplaceEntry(
                stringReference,
                _originalEntries[stringReference]);

            return true;
        }

        public void RevertAllChanges()
        {
            EnsureNotBusy();
            EnsureLoaded();

            List<DialogTlkStrDataElement> restored =
                new List<DialogTlkStrDataElement>(
                    _originalEntries.Count);

            foreach (DialogTlkStrDataElement entry
                in _originalEntries)
            {
                restored.Add(
                    CloneEntry(entry));
            }

            _entries = restored;

            _modifiedEntries.Clear();

            if (_currentStringReference >=
                _entries.Count)
            {
                _currentStringReference =
                    InvalidStringReference;
            }

            LoadPendingState();

            RaiseEvent(EntryChanged);
            RaiseEvent(SelectionChanged);
            RaiseEvent(PendingChangesChanged);
        }

        private void AcceptSavedChanges()
        {
            List<DialogTlkStrDataElement> originals =
                new List<DialogTlkStrDataElement>(
                    _entries.Count);

            foreach (DialogTlkStrDataElement entry
                in _entries)
            {
                originals.Add(
                    CloneEntry(entry));
            }

            _originalEntries = originals;

            _modifiedEntries.Clear();

            LoadPendingState();
        }

        #endregion

        #region DataTable Construction

        private static DataTable CreateTableSchema(
            bool includeMetadata)
        {
            DataTable table =
                new DataTable(DefaultTableName);

            table.Locale =
                CultureInfo.InvariantCulture;

            table.CaseSensitive = false;

            DataColumn indexColumn =
                table.Columns.Add(
                    "index",
                    typeof(int));

            indexColumn.AllowDBNull = false;
            indexColumn.Unique = true;

            DataColumn textColumn =
                table.Columns.Add(
                    "Text",
                    typeof(string));

            textColumn.DefaultValue = String.Empty;
            textColumn.AllowDBNull = false;

            DataColumn soundColumn =
                table.Columns.Add(
                    "SoundRef",
                    typeof(string));

            soundColumn.DefaultValue = String.Empty;
            soundColumn.AllowDBNull = false;

            if (includeMetadata)
            {
                table.Columns.Add(
                    "Flags",
                    typeof(long));

                table.Columns.Add(
                    "SoundLength",
                    typeof(float));

                table.Columns.Add(
                    "VolumeVariance",
                    typeof(long));

                table.Columns.Add(
                    "PitchVariance",
                    typeof(long));
            }

            table.PrimaryKey =
                new DataColumn[]
                {
                    indexColumn
                };

            return table;
        }

        public DataTable BuildDataTable()
        {
            return BuildDataTable(false);
        }

        public DataTable BuildDataTable(
            bool includeMetadata)
        {
            EnsureNotDisposed();

            DataTable table =
                CreateTableSchema(
                    includeMetadata);

            try
            {
                table.BeginLoadData();

                try
                {
                    for (int i = 0;
                        i < _entries.Count;
                        i++)
                    {
                        DialogTlkStrDataElement entry =
                            _entries[i];

                        DataRow row =
                            table.NewRow();

                        row["index"] = i;

                        row["Text"] =
                            entry.Text ?? String.Empty;

                        row["SoundRef"] =
                            entry.SoundResRef ?? String.Empty;

                        if (includeMetadata)
                        {
                            row["Flags"] =
                                Convert.ToInt64(
                                    entry.Flags);

                            row["SoundLength"] =
                                entry.SoundLength;

                            row["VolumeVariance"] =
                                Convert.ToInt64(
                                    entry.VolumeVariance);

                            row["PitchVariance"] =
                                Convert.ToInt64(
                                    entry.PitchVariance);
                        }

                        table.Rows.Add(row);
                    }
                }
                finally
                {
                    table.EndLoadData();
                }

                table.AcceptChanges();

                table.Columns["index"].ReadOnly =
                    true;

                return table;
            }
            catch
            {
                table.Dispose();

                throw;
            }
        }

        public DataView CreateDataView(
            DataTable table)
        {
            EnsureNotDisposed();

            if (table == null)
            {
                throw new ArgumentNullException(
                    "table");
            }

            DataView view =
                new DataView(table);

            try
            {
                view.AllowDelete = false;
                view.AllowNew = false;
                view.AllowEdit = false;

                view.RowFilter =
                    _filterExpression;

                view.Sort =
                    _sortExpression;

                return view;
            }
            catch
            {
                view.Dispose();

                throw;
            }
        }

        public DataTable BuildVisibleDataTable()
        {
            using (DataTable table = BuildDataTable())
            using (DataView view = CreateDataView(table))
            {
                return view.ToTable();
            }
        }

        #endregion

        #region Filtering

        public void ApplyFilter(
            string filterExpression)
        {
            EnsureNotBusy();

            string expression =
                filterExpression ?? String.Empty;

            // Validate the expression before changing
            // the editor's active filter.

            using (DataTable table =
                BuildDataTable())

            using (DataView view =
                new DataView(table))
            {
                view.RowFilter = expression;
            }

            _filterExpression = expression;

            RaiseEvent(FilterChanged);
        }

        public void ApplyFilter(RowFilter filter)
        {
            if (filter == null ||
                !filter.active)
            {
                ClearFilter();

                return;
            }

            ApplyFilter(
                Convert.ToString(
                    filter.FilterString(),
                    CultureInfo.InvariantCulture));
        }

        public bool TryApplyFilter(
            string filterExpression,
            out string errorMessage)
        {
            errorMessage = String.Empty;

            try
            {
                ApplyFilter(
                    filterExpression);

                return true;
            }
            catch (SyntaxErrorException exception)
            {
                errorMessage =
                    exception.Message;

                return false;
            }
            catch (EvaluateException exception)
            {
                errorMessage =
                    exception.Message;

                return false;
            }
        }

        public void ClearFilter()
        {
            EnsureNotBusy();

            _filterExpression = String.Empty;

            RaiseEvent(FilterChanged);
        }

        public void FilterByStringReference(
            int stringReference)
        {
            ValidateStringReference(
                stringReference);

            ApplyFilter(
                String.Format(
                    CultureInfo.InvariantCulture,
                    "[index] = {0}",
                    stringReference));
        }

        public void FilterByStringReferenceRange(
            int minimum,
            int maximum)
        {
            if (minimum < 0 ||
                maximum < minimum)
            {
                throw new ArgumentOutOfRangeException(
                    "minimum");
            }

            ApplyFilter(
                String.Format(
                    CultureInfo.InvariantCulture,
                    "[index] >= {0} AND [index] <= {1}",
                    minimum,
                    maximum));
        }

        public void FilterByText(string text)
        {
            ApplyFilter(
                "[Text] LIKE '%" +
                EscapeLikeValue(text) +
                "%'");
        }

        public void FilterBySoundResRef(
            string soundResRef)
        {
            ApplyFilter(
                "[SoundRef] LIKE '%" +
                EscapeLikeValue(soundResRef) +
                "%'");
        }

        public void FilterEntriesWithSound()
        {
            ApplyFilter(
                "[SoundRef] <> ''");
        }

        public void FilterEntriesWithoutSound()
        {
            ApplyFilter(
                "[SoundRef] = ''");
        }

        public void FilterEmptyEntries()
        {
            ApplyFilter(
                "[Text] = '' AND [SoundRef] = ''");
        }

        public void FilterNonEmptyEntries()
        {
            ApplyFilter(
                "[Text] <> '' OR [SoundRef] <> ''");
        }

        private static string EscapeLikeValue(
            string value)
        {
            if (String.IsNullOrEmpty(value))
            {
                return String.Empty;
            }

            StringBuilder builder =
                new StringBuilder();

            foreach (char character in value)
            {
                switch (character)
                {
                    case '\'':
                        builder.Append("''");
                        break;

                    case '[':
                        builder.Append("[[]");
                        break;

                    case ']':
                        builder.Append("[]]");
                        break;

                    case '*':
                        builder.Append("[*]");
                        break;

                    case '%':
                        builder.Append("[%]");
                        break;

                    default:
                        builder.Append(character);
                        break;
                }
            }

            return builder.ToString();
        }

        #endregion

        #region Sorting

        public void ApplySort(
            string sortExpression)
        {
            EnsureNotBusy();

            string expression =
                String.IsNullOrWhiteSpace(sortExpression)
                    ? "[index] ASC"
                    : sortExpression;

            using (DataTable table =
                BuildDataTable())

            using (DataView view =
                new DataView(table))
            {
                view.Sort = expression;
            }

            _sortExpression = expression;

            RaiseEvent(FilterChanged);
        }

        public void SortByStringReference(
            bool ascending)
        {
            ApplySort(
                ascending
                    ? "[index] ASC"
                    : "[index] DESC");
        }

        public void SortByText(
            bool ascending)
        {
            ApplySort(
                ascending
                    ? "[Text] ASC, [index] ASC"
                    : "[Text] DESC, [index] ASC");
        }

        public void SortBySoundResRef(
            bool ascending)
        {
            ApplySort(
                ascending
                    ? "[SoundRef] ASC, [index] ASC"
                    : "[SoundRef] DESC, [index] ASC");
        }

        public void ResetSort()
        {
            ApplySort("[index] ASC");
        }

        #endregion

        #region Text Searching

        public int FindText(
            string searchText)
        {
            return FindText(
                searchText,
                0,
                false);
        }

        public int FindText(
            string searchText,
            int startStringReference,
            bool caseSensitive)
        {
            EnsureLoaded();

            ValidateSearchInput(
                searchText,
                startStringReference);

            StringComparison comparison =
                caseSensitive
                    ? StringComparison.Ordinal
                    : StringComparison.OrdinalIgnoreCase;

            for (int i = startStringReference;
                i < _entries.Count;
                i++)
            {
                string text =
                    _entries[i].Text ??
                    String.Empty;

                if (text.IndexOf(
                    searchText,
                    comparison) >= 0)
                {
                    return i;
                }
            }

            return InvalidStringReference;
        }

        public int FindNextText(
            string searchText,
            bool caseSensitive,
            bool wrap)
        {
            EnsureLoaded();

            int start =
                _currentStringReference + 1;

            int result =
                FindText(
                    searchText,
                    start,
                    caseSensitive);

            if (result != InvalidStringReference ||
                !wrap ||
                start == 0)
            {
                return result;
            }

            result = FindText(
                searchText,
                0,
                caseSensitive);

            return result < start
                ? result
                : InvalidStringReference;
        }

        public IList<int> FindAllText(
            string searchText,
            bool caseSensitive)
        {
            return FindAllText(
                searchText,
                caseSensitive,
                CancellationToken.None);
        }

        public IList<int> FindAllText(
            string searchText,
            bool caseSensitive,
            CancellationToken cancellationToken)
        {
            EnsureNotBusy();
            EnsureLoaded();

            ValidateSearchInput(
                searchText,
                0);

            List<int> results =
                new List<int>();

            StringComparison comparison =
                caseSensitive
                    ? StringComparison.Ordinal
                    : StringComparison.OrdinalIgnoreCase;

            _isBusy = true;

            try
            {
                cancellationToken
                    .ThrowIfCancellationRequested();

                RaiseProgress(
                    "Searching",
                    0,
                    _entries.Count);

                for (int i = 0;
                    i < _entries.Count;
                    i++)
                {
                    cancellationToken
                        .ThrowIfCancellationRequested();

                    string text =
                        _entries[i].Text ??
                        String.Empty;

                    if (text.IndexOf(
                        searchText,
                        comparison) >= 0)
                    {
                        results.Add(i);
                    }

                    if (ShouldReportProgress(
                        i + 1,
                        _entries.Count))
                    {
                        RaiseProgress(
                            "Searching",
                            i + 1,
                            _entries.Count);
                    }
                }

                return results.AsReadOnly();
            }
            finally
            {
                _isBusy = false;
            }
        }

        private void ValidateSearchInput(
            string searchText,
            int startStringReference)
        {
            if (String.IsNullOrEmpty(searchText))
            {
                throw new ArgumentException(
                    "Search text is required.",
                    "searchText");
            }

            if (startStringReference < 0 ||
                startStringReference >
                _entries.Count)
            {
                throw new ArgumentOutOfRangeException(
                    "startStringReference");
            }
        }

        #endregion

        #region Sound Resource Searching

        public int FindSoundResRef(
            string soundResRef)
        {
            EnsureLoaded();

            string search =
                NormalizeSoundResRef(
                    soundResRef);

            if (search.Length == 0)
            {
                throw new ArgumentException(
                    "A sound resource reference is required.",
                    "soundResRef");
            }

            for (int i = 0;
                i < _entries.Count;
                i++)
            {
                if (String.Equals(
                    _entries[i].SoundResRef,
                    search,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return i;
                }
            }

            return InvalidStringReference;
        }

        public IList<int> FindAllSoundResRefs(
            string soundResRef)
        {
            EnsureLoaded();

            string search =
                NormalizeSoundResRef(
                    soundResRef);

            if (search.Length == 0)
            {
                throw new ArgumentException(
                    "A sound resource reference is required.",
                    "soundResRef");
            }

            List<int> results =
                new List<int>();

            for (int i = 0;
                i < _entries.Count;
                i++)
            {
                if (String.Equals(
                    _entries[i].SoundResRef,
                    search,
                    StringComparison.OrdinalIgnoreCase))
                {
                    results.Add(i);
                }
            }

            return results.AsReadOnly();
        }

        public IList<int> GetEntriesWithSound()
        {
            EnsureLoaded();

            List<int> results =
                new List<int>();

            for (int i = 0;
                i < _entries.Count;
                i++)
            {
                if (!String.IsNullOrEmpty(
                    _entries[i].SoundResRef))
                {
                    results.Add(i);
                }
            }

            return results.AsReadOnly();
        }

        public IList<int> GetEntriesWithoutSound()
        {
            EnsureLoaded();

            List<int> results =
                new List<int>();

            for (int i = 0;
                i < _entries.Count;
                i++)
            {
                if (String.IsNullOrEmpty(
                    _entries[i].SoundResRef))
                {
                    results.Add(i);
                }
            }

            return results.AsReadOnly();
        }

        #endregion

        #region Text Replacement

        public int ReplaceAllText(
            string searchText,
            string replacementText,
            bool caseSensitive)
        {
            return ReplaceAllText(
                searchText,
                replacementText,
                caseSensitive,
                CancellationToken.None);
        }

        public int ReplaceAllText(
            string searchText,
            string replacementText,
            bool caseSensitive,
            CancellationToken cancellationToken)
        {
            EnsureNotBusy();
            EnsureLoaded();
            EnsureNoPendingChanges();

            ValidateSearchInput(
                searchText,
                0);

            replacementText =
                NormalizeText(replacementText);

            StringComparison comparison =
                caseSensitive
                    ? StringComparison.Ordinal
                    : StringComparison.OrdinalIgnoreCase;

            Dictionary<int, DialogTlkStrDataElement>
                replacements =
                    new Dictionary<
                        int,
                        DialogTlkStrDataElement>();

            _isBusy = true;

            try
            {
                cancellationToken
                    .ThrowIfCancellationRequested();

                RaiseProgress(
                    "Replacing text",
                    0,
                    _entries.Count);

                for (int i = 0;
                    i < _entries.Count;
                    i++)
                {
                    cancellationToken
                        .ThrowIfCancellationRequested();

                    string original =
                        _entries[i].Text ??
                        String.Empty;

                    string updated =
                        ReplaceTextInternal(
                            original,
                            searchText,
                            replacementText,
                            comparison);

                    if (!String.Equals(
                        original,
                        updated,
                        StringComparison.Ordinal))
                    {
                        replacements.Add(
                            i,
                            BuildEditedEntry(
                                _entries[i],
                                updated,
                                _entries[i].SoundResRef));
                    }

                    if (ShouldReportProgress(
                        i + 1,
                        _entries.Count))
                    {
                        RaiseProgress(
                            "Replacing text",
                            i + 1,
                            _entries.Count);
                    }
                }

                // Commit only after all replacements
                // have been validated.

                cancellationToken
                    .ThrowIfCancellationRequested();

                foreach (
                    KeyValuePair<
                        int,
                        DialogTlkStrDataElement> replacement
                    in replacements)
                {
                    _entries[replacement.Key] =
                        replacement.Value;

                    UpdateModifiedState(
                        replacement.Key);
                }

                LoadPendingState();
            }
            finally
            {
                _isBusy = false;
            }

            if (replacements.Count > 0)
            {
                RaiseEvent(EntryChanged);
            }

            return replacements.Count;
        }

        private static string ReplaceTextInternal(
            string source,
            string searchText,
            string replacementText,
            StringComparison comparison)
        {
            int position = 0;

            int match =
                source.IndexOf(
                    searchText,
                    position,
                    comparison);

            if (match < 0)
            {
                return source;
            }

            StringBuilder builder =
                new StringBuilder();

            while (match >= 0)
            {
                builder.Append(
                    source,
                    position,
                    match - position);

                builder.Append(
                    replacementText);

                position =
                    match + searchText.Length;

                match =
                    source.IndexOf(
                        searchText,
                        position,
                        comparison);
            }

            builder.Append(
                source,
                position,
                source.Length - position);

            return builder.ToString();
        }

        #endregion

        #region Statistics

        public int GetTextEntryCount()
        {
            EnsureLoaded();

            int count = 0;

            foreach (DialogTlkStrDataElement entry
                in _entries)
            {
                if (!String.IsNullOrEmpty(
                    entry.Text))
                {
                    count++;
                }
            }

            return count;
        }

        public int GetSoundEntryCount()
        {
            EnsureLoaded();

            int count = 0;

            foreach (DialogTlkStrDataElement entry
                in _entries)
            {
                if (!String.IsNullOrEmpty(
                    entry.SoundResRef))
                {
                    count++;
                }
            }

            return count;
        }

        public int GetEmptyEntryCount()
        {
            EnsureLoaded();

            int count = 0;

            foreach (DialogTlkStrDataElement entry
                in _entries)
            {
                if (String.IsNullOrEmpty(
                    entry.Text) &&

                    String.IsNullOrEmpty(
                    entry.SoundResRef))
                {
                    count++;
                }
            }

            return count;
        }

        public long GetTotalCharacterCount()
        {
            EnsureLoaded();

            long count = 0L;

            foreach (DialogTlkStrDataElement entry
                in _entries)
            {
                if (entry.Text != null)
                {
                    count += entry.Text.Length;
                }
            }

            return count;
        }

        public long GetTotalEncodedTextSize()
        {
            EnsureLoaded();

            long count = 0L;

            Encoding encoding =
                TextEncoding;

            foreach (DialogTlkStrDataElement entry
                in _entries)
            {
                count += encoding.GetByteCount(
                    entry.Text ?? String.Empty);
            }

            return count;
        }

        public double GetTotalSoundDuration()
        {
            EnsureLoaded();

            double duration = 0.0;

            foreach (DialogTlkStrDataElement entry
                in _entries)
            {
                if ((entry.Flags & 4) != 0)
                {
                    duration +=
                        entry.SoundLength;
                }
            }

            return duration;
        }

        #endregion

        #region Binary Saving

        public void Save()
        {
            EnsureLoaded();

            if (!HasFilePath)
            {
                throw new InvalidOperationException(
                    "A destination file path is required.");
            }

            SaveAs(_currentFilePath);
        }

        public void SaveAs(string outputPath)
        {
            SaveAs(
                outputPath,
                CancellationToken.None);
        }

        public void SaveAs(
            string outputPath,
            CancellationToken cancellationToken)
        {
            SaveBinaryInternal(
                outputPath,
                true,
                cancellationToken);
        }

        public void ExportBinary(
            string outputPath)
        {
            SaveBinaryInternal(
                outputPath,
                false,
                CancellationToken.None);
        }

        private void SaveBinaryInternal(
            string outputPath,
            bool acceptChanges,
            CancellationToken cancellationToken)
        {
            EnsureNotBusy();
            EnsureLoaded();
            EnsureNoPendingChanges();

            string destination =
                ValidateOutputPath(
                    outputPath);

            string temporaryPath =
                CreateTemporaryPath(
                    destination);

            _isBusy = true;

            try
            {
                cancellationToken
                    .ThrowIfCancellationRequested();

                _dialogTlk.ClearTalkEntryList();

                RaiseProgress(
                    "Preparing TLK",
                    0,
                    _entries.Count);

                for (int i = 0;
                    i < _entries.Count;
                    i++)
                {
                    cancellationToken
                        .ThrowIfCancellationRequested();

                    _dialogTlk.AddTalkEntry(
                        CloneEntry(
                            _entries[i]));

                    if (ShouldReportProgress(
                        i + 1,
                        _entries.Count))
                    {
                        RaiseProgress(
                            "Preparing TLK",
                            i + 1,
                            _entries.Count);
                    }
                }

                cancellationToken
                    .ThrowIfCancellationRequested();

                _dialogTlk.WriteListToFile(
                    temporaryPath);

                cancellationToken
                    .ThrowIfCancellationRequested();

                CommitOutputFile(
                    temporaryPath,
                    destination);

                if (acceptChanges)
                {
                    _currentFilePath =
                        destination;

                    AcceptSavedChanges();
                }
            }
            finally
            {
                _isBusy = false;

                if (File.Exists(temporaryPath))
                {
                    File.Delete(temporaryPath);
                }
            }

            if (acceptChanges)
            {
                RaiseEvent(TableSaved);
            }
        }

        #endregion

        #region XML Export

        public void SaveAsXML(
            string outputPath)
        {
            SaveAsXML(
                outputPath,
                false);
        }

        public void SaveAsXML(
            string outputPath,
            bool includeMetadata)
        {
            ExportXMLInternal(
                outputPath,
                includeMetadata,
                false,
                false);
        }

        public void ExportVisibleXML(
            string outputPath)
        {
            ExportXMLInternal(
                outputPath,
                false,
                true,
                false);
        }

        public void ExportXMLWithSchema(
            string outputPath)
        {
            ExportXMLInternal(
                outputPath,
                true,
                false,
                true);
        }

        private void ExportXMLInternal(
            string outputPath,
            bool includeMetadata,
            bool visibleOnly,
            bool includeSchema)
        {
            EnsureNotBusy();
            EnsureLoaded();
            EnsureNoPendingChanges();

            string destination =
                ValidateOutputPath(
                    outputPath);

            string temporaryPath =
                CreateTemporaryPath(
                    destination);

            _isBusy = true;

            try
            {
                using (DataSet dataSet =
                    new DataSet(DefaultDataSetName))
                {
                    dataSet.Locale =
                        CultureInfo.InvariantCulture;

                    DataTable table =
                        visibleOnly
                            ? BuildVisibleDataTable()
                            : BuildDataTable(
                                includeMetadata);

                    table.TableName =
                        DefaultTableName;

                    dataSet.Tables.Add(table);

                    dataSet.WriteXml(
                        temporaryPath,
                        includeSchema
                            ? XmlWriteMode.WriteSchema
                            : XmlWriteMode.IgnoreSchema);
                }

                CommitOutputFile(
                    temporaryPath,
                    destination);
            }
            finally
            {
                _isBusy = false;

                if (File.Exists(temporaryPath))
                {
                    File.Delete(temporaryPath);
                }
            }
        }

        #endregion

        #region File Management

        private static string ValidateOutputPath(
            string outputPath)
        {
            if (String.IsNullOrWhiteSpace(
                outputPath))
            {
                throw new ArgumentException(
                    "An output file path is required.",
                    "outputPath");
            }

            string fullPath =
                Path.GetFullPath(outputPath);

            string directory =
                Path.GetDirectoryName(fullPath);

            if (!Directory.Exists(directory))
            {
                throw new DirectoryNotFoundException(
                    directory);
            }

            return fullPath;
        }

        private static string CreateTemporaryPath(
            string destination)
        {
            return Path.Combine(
                Path.GetDirectoryName(destination),
                "." +
                Path.GetFileName(destination) +
                "." +
                Guid.NewGuid().ToString("N") +
                ".tmp");
        }

        private static void CommitOutputFile(
            string temporaryPath,
            string destination)
        {
            if (File.Exists(destination))
            {
                File.Replace(
                    temporaryPath,
                    destination,
                    null);
            }
            else
            {
                File.Move(
                    temporaryPath,
                    destination);
            }
        }

        public static bool HasTlkExtension(
            string filePath)
        {
            if (String.IsNullOrWhiteSpace(
                filePath))
            {
                return false;
            }

            return String.Equals(
                Path.GetExtension(filePath),
                ".tlk",
                StringComparison.OrdinalIgnoreCase);
        }

        public string GetDefaultImportLocation()
        {
            EnsureNotDisposed();

            if (HasFilePath)
            {
                return CurrentDirectory;
            }

            Options settings =
                UserSettings.GetSettings();

            return settings.defaultImportLocation;
        }

        public void GetDefaultSaveInfo(
            out string saveDirectory,
            out string saveFileName)
        {
            EnsureNotDisposed();

            if (HasFilePath)
            {
                saveDirectory =
                    CurrentDirectory;

                saveFileName =
                    CurrentFileName;

                return;
            }

            Options settings =
                UserSettings.GetSettings();

            saveDirectory =
                settings.defaultSaveLocation;

            saveFileName =
                DefaultFileName;
        }

        #endregion

        #region Information

        public string GetEntryDescription(
            int stringReference)
        {
            ValidateStringReference(
                stringReference);

            DialogTlkStrDataElement entry =
                _entries[stringReference];

            StringBuilder builder =
                new StringBuilder();

            builder.AppendFormat(
                CultureInfo.InvariantCulture,
                "StrRef: {0}",
                stringReference);

            builder.AppendLine();

            builder.AppendFormat(
                CultureInfo.InvariantCulture,
                "Flags: {0}",
                entry.Flags);

            builder.AppendLine();

            builder.AppendFormat(
                CultureInfo.InvariantCulture,
                "Sound: {0}",
                entry.SoundResRef);

            builder.AppendLine();

            builder.AppendFormat(
                CultureInfo.InvariantCulture,
                "Sound Length: {0:F3}",
                entry.SoundLength);

            builder.AppendLine();

            builder.AppendFormat(
                CultureInfo.InvariantCulture,
                "Volume Variance: {0}",
                entry.VolumeVariance);

            builder.AppendLine();

            builder.AppendFormat(
                CultureInfo.InvariantCulture,
                "Pitch Variance: {0}",
                entry.PitchVariance);

            builder.AppendLine();
            builder.AppendLine();

            builder.Append(
                FormatTextForDisplay(
                    entry.Text));

            return builder.ToString();
        }

        public string GetStatusText()
        {
            EnsureNotDisposed();

            if (!IsLoaded)
            {
                return "No talk table loaded.";
            }

            return String.Format(
                CultureInfo.InvariantCulture,
                "Entries: {0:N0} | " +
                "Modified: {1:N0} | " +
                "Added: {2:N0} | " +
                "StrRef: {3} | " +
                "Language: {4} | " +
                "Unsaved changes: {5}",
                EntryCount,
                ModifiedEntryCount,
                AddedEntryCount,
                CurrentStringReference,
                LanguageID,
                IsModified);
        }

        public override string ToString()
        {
            return _isDisposed
                ? "Disposed TLK editor"
                : GetStatusText();
        }

        #endregion

        #region Event Management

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

        private void RaiseProgress(
            string operation,
            int processedEntries,
            int totalEntries)
        {
            EventHandler<
                DialogTlkEditorProgressEventArgs> handler =
                    ProgressChanged;

            if (handler != null)
            {
                handler(
                    this,
                    new DialogTlkEditorProgressEventArgs(
                        operation,
                        processedEntries,
                        totalEntries));
            }
        }

        private static bool ShouldReportProgress(
            int processed,
            int total)
        {
            int interval =
                Math.Max(
                    1,
                    total / 100);

            return processed == total ||
                processed % interval == 0;
        }

        #endregion

        #region State Validation

        private void EnsureNotDisposed()
        {
            if (_isDisposed)
            {
                throw new ObjectDisposedException(
                    "clsDialogTlkEditor");
            }
        }

        private void EnsureNotBusy()
        {
            EnsureNotDisposed();

            if (_isBusy)
            {
                throw new InvalidOperationException(
                    "A talk-table operation is already running.");
            }
        }

        private void EnsureLoaded()
        {
            EnsureNotDisposed();

            if (_dialogTlk == null)
            {
                throw new InvalidOperationException(
                    "No talk table has been loaded.");
            }
        }

        private void EnsureSelection()
        {
            EnsureLoaded();

            if (!HasSelection)
            {
                throw new InvalidOperationException(
                    "No talk-table entry is selected.");
            }
        }

        private void EnsureNoPendingChanges()
        {
            if (_hasPendingChanges)
            {
                throw new InvalidOperationException(
                    "Apply or discard the pending entry " +
                    "changes before continuing.");
            }
        }

        #endregion

        #region IDisposable

        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            EnsureNotBusy();

            _isDisposed = true;

            clsDialogTlk resource =
                _dialogTlk;

            _dialogTlk = null;

            _entries.Clear();
            _originalEntries.Clear();
            _modifiedEntries.Clear();

            ClearPendingState();

            TableLoaded = null;
            TableSaved = null;
            TableCleared = null;
            EntryChanged = null;
            EntryAdded = null;
            SelectionChanged = null;
            FilterChanged = null;
            PendingChangesChanged = null;
            ProgressChanged = null;

            if (resource != null)
            {
                resource.Dispose();
            }
        }

        #endregion
    }
}