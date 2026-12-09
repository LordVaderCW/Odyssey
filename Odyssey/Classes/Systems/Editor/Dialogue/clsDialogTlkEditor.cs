// Odyssey SDK: clsDialogTlkEditor.cs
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
using System.Globalization;
using System.Threading;

using Odyssey.Classes.Global.Shared;
using Odyssey.Classes.Global.Settings;
using Odyssey.Classes.Systems.Dialogue;

namespace Odyssey.Classes.Systems.Editor.Dialogue
{
    /// <summary>Provides dialog tlk editor functionality in the Odyssey.Classes.Systems.Editor.Dialogue namespace.</summary>
    public sealed class clsDialogTlkEditor : IDisposable
    {
        /// <summary>Stores the maximum sound res ref length.</summary>
        public const int MaximumSoundResRefLength = 16;

        /// <summary>Stores the invalid string reference.</summary>
        public const int InvalidStringReference = -1;

        /// <summary>Stores the default file name.</summary>
        public const string DefaultFileName = "dialog.tlk";

        /// <summary>Stores the default table name.</summary>
        public const string DefaultTableName = "DialogTlk";

        /// <summary>Stores the default data set name.</summary>
        public const string DefaultDataSetName = "DialogTlkFile";

        #region Backing Fields

        /// <summary>Stores the dialog tlk.</summary>
        private clsDialogTlk _dialogTlk;

        /// <summary>Stores the entries.</summary>
        private List<DialogTlkStrDataElement> _entries =
            new List<DialogTlkStrDataElement>();

        /// <summary>Stores the original entries.</summary>
        private List<DialogTlkStrDataElement> _originalEntries =
            new List<DialogTlkStrDataElement>();

        /// <summary>Stores the modified entries.</summary>
        private readonly HashSet<int> _modifiedEntries =
            new HashSet<int>();

        /// <summary>Stores the current file path.</summary>
        private string _currentFilePath = String.Empty;

        /// <summary>Stores the filter expression.</summary>
        private string _filterExpression = String.Empty;

        /// <summary>Stores the sort expression.</summary>
        private string _sortExpression = "[index] ASC";

        /// <summary>Stores the current string reference.</summary>
        private int _currentStringReference =
            InvalidStringReference;

        /// <summary>Stores the use apply button.</summary>
        private bool _useApplyButton = true;

        /// <summary>Stores the has pending changes.</summary>
        private bool _hasPendingChanges;

        /// <summary>Stores the pending text.</summary>
        private string _pendingText = String.Empty;

        /// <summary>Stores the pending sound res ref.</summary>
        private string _pendingSoundResRef = String.Empty;

        /// <summary>Stores the is disposed.</summary>
        private bool _isDisposed;

        /// <summary>Stores the is busy.</summary>
        private bool _isBusy;

        #endregion

        #region Events

        /// <summary>Notifies subscribers about the table loaded.</summary>
        public event EventHandler TableLoaded;

        /// <summary>Notifies subscribers about the table saved.</summary>
        public event EventHandler TableSaved;

        /// <summary>Notifies subscribers about the table cleared.</summary>
        public event EventHandler TableCleared;

        /// <summary>Notifies subscribers about the entry changed.</summary>
        public event EventHandler EntryChanged;

        /// <summary>Notifies subscribers about the entry added.</summary>
        public event EventHandler EntryAdded;

        /// <summary>Notifies subscribers about the selection changed.</summary>
        public event EventHandler SelectionChanged;

        /// <summary>Notifies subscribers about the filter changed.</summary>
        public event EventHandler FilterChanged;

        /// <summary>Notifies subscribers about the pending changes changed.</summary>
        public event EventHandler PendingChangesChanged;

        /// <summary>Notifies subscribers about the progress changed.</summary>
        public event EventHandler<
            DialogTlkEditorProgressEventArgs> ProgressChanged;

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>clsDialogTlkEditor</c>.</summary>
        public clsDialogTlkEditor()
        {
        }

        /// <summary>Initializes a new instance of <c>clsDialogTlkEditor</c>.</summary>
        /// <param name="inputPath">The path of the input file to read.</param>
        public clsDialogTlkEditor(string inputPath)
            : this()
        {
            Load(inputPath);
        }

        /// <summary>Initializes a new instance of <c>clsDialogTlkEditor</c>.</summary>
        /// <param name="data">The data bytes.</param>
        public clsDialogTlkEditor(byte[] data)
            : this()
        {
            Load(data);
        }

        /// <summary>Initializes a new instance of <c>clsDialogTlkEditor</c>.</summary>
        /// <param name="data">The data bytes.</param>
        /// <param name="sourceFilePath">The source file path value.</param>
        public clsDialogTlkEditor(
            byte[] data,
            string sourceFilePath)
            : this()
        {
            Load(data, sourceFilePath);
        }

        #endregion

        #region Properties

        /// <summary>Gets whether the disposed condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsDisposed
        {
            get { return _isDisposed; }
        }

        /// <summary>Gets whether the busy condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsBusy
        {
            get { return _isBusy; }
        }

        /// <summary>Gets whether the loaded condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsLoaded
        {
            get
            {
                return !_isDisposed &&
                    _dialogTlk != null;
            }
        }

        /// <summary>Gets whether this object has entries.</summary>
        public bool HasEntries
        {
            get
            {
                EnsureNotDisposed();

                return _entries.Count > 0;
            }
        }

        /// <summary>Gets whether the empty condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsEmpty
        {
            get
            {
                return !HasEntries;
            }
        }

        /// <summary>Gets the entry count.</summary>
        public int EntryCount
        {
            get
            {
                EnsureNotDisposed();

                return _entries.Count;
            }
        }

        /// <summary>Gets the original entry count.</summary>
        public int OriginalEntryCount
        {
            get
            {
                EnsureNotDisposed();

                return _originalEntries.Count;
            }
        }

        /// <summary>Gets the modified entry count.</summary>
        public int ModifiedEntryCount
        {
            get
            {
                EnsureNotDisposed();

                return _modifiedEntries.Count;
            }
        }

        /// <summary>Gets the added entry count.</summary>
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

        /// <summary>Gets the minimum string reference.</summary>
        public int MinimumStringReference
        {
            get
            {
                return HasEntries
                    ? 0
                    : InvalidStringReference;
            }
        }

        /// <summary>Gets the maximum string reference.</summary>
        public int MaximumStringReference
        {
            get
            {
                return EntryCount - 1;
            }
        }

        /// <summary>Gets the current string reference.</summary>
        public int CurrentStringReference
        {
            get
            {
                EnsureNotDisposed();

                return _currentStringReference;
            }
        }

        /// <summary>Gets whether this object has selection.</summary>
        public bool HasSelection
        {
            get
            {
                return IsValidStringReference(
                    _currentStringReference);
            }
        }

        /// <summary>Gets the current file path.</summary>
        public string CurrentFilePath
        {
            get
            {
                EnsureNotDisposed();

                return _currentFilePath;
            }
        }

        /// <summary>Gets the current file name.</summary>
        public string CurrentFileName
        {
            get
            {
                return String.IsNullOrEmpty(CurrentFilePath)
                    ? String.Empty
                    : Path.GetFileName(CurrentFilePath);
            }
        }

        /// <summary>Gets the current directory.</summary>
        public string CurrentDirectory
        {
            get
            {
                return String.IsNullOrEmpty(CurrentFilePath)
                    ? String.Empty
                    : Path.GetDirectoryName(CurrentFilePath);
            }
        }

        /// <summary>Gets whether this object has file path.</summary>
        public bool HasFilePath
        {
            get
            {
                return !String.IsNullOrEmpty(
                    CurrentFilePath);
            }
        }

        /// <summary>Gets the language id.</summary>
        public int LanguageID
        {
            get
            {
                EnsureLoaded();

                return Convert.ToInt32(
                    _dialogTlk.LanguageID);
            }
        }

        /// <summary>Gets the text encoding.</summary>
        public Encoding TextEncoding
        {
            get
            {
                EnsureLoaded();

                return _dialogTlk.TextEncoding;
            }
        }

        /// <summary>Gets whether the modified condition holds. Detailed conditions are not yet documented.</summary>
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

        /// <summary>Gets the can save.</summary>
        public bool CanSave
        {
            get
            {
                return IsLoaded &&
                    !_isBusy;
            }
        }

        /// <summary>Gets whether this object has pending changes.</summary>
        public bool HasPendingChanges
        {
            get
            {
                EnsureNotDisposed();

                return _hasPendingChanges;
            }
        }

        /// <summary>Gets or sets the use apply button.</summary>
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

        /// <summary>Gets or sets the pending text.</summary>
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

        /// <summary>Gets or sets the pending sound res ref.</summary>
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

        /// <summary>Gets the filter expression.</summary>
        public string FilterExpression
        {
            get
            {
                EnsureNotDisposed();

                return _filterExpression;
            }
        }

        /// <summary>Gets the sort expression.</summary>
        public string SortExpression
        {
            get
            {
                EnsureNotDisposed();

                return _sortExpression;
            }
        }

        /// <summary>Gets whether this object has filter.</summary>
        public bool HasFilter
        {
            get
            {
                return !String.IsNullOrWhiteSpace(
                    FilterExpression);
            }
        }

        /// <summary>Gets the visible entry count.</summary>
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

        /// <summary>Loads the current object.</summary>
        /// <param name="inputPath">The path of the input file to read.</param>
        public void Load(string inputPath)
        {
            Load(
                inputPath,
                CancellationToken.None);
        }

        /// <summary>Loads the current object.</summary>
        /// <param name="inputPath">The path of the input file to read.</param>
        /// <param name="cancellationToken">The token used to request cancellation.</param>
        /// <exception cref="ArgumentException">An explicit check fails: A TLK file path is required..</exception>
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

        /// <summary>Loads the current object.</summary>
        /// <param name="data">The data bytes.</param>
        public void Load(byte[] data)
        {
            Load(
                data,
                String.Empty);
        }

        /// <summary>Loads the current object.</summary>
        /// <param name="data">The data bytes.</param>
        /// <param name="sourceFilePath">The source file path value.</param>
        public void Load(
            byte[] data,
            string sourceFilePath)
        {
            Load(
                data,
                sourceFilePath,
                CancellationToken.None);
        }

        /// <summary>Loads the current object.</summary>
        /// <param name="data">The data bytes.</param>
        /// <param name="sourceFilePath">The source file path value.</param>
        /// <param name="cancellationToken">The token used to request cancellation.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: data.</exception>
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

        /// <summary>Loads the current object.</summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        public void Load(Stream stream)
        {
            Load(
                stream,
                CancellationToken.None);
        }

        /// <summary>Loads the current object.</summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="cancellationToken">The token used to request cancellation.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: stream.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: The stream must be readable..</exception>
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

        /// <summary>Loads owned resource.</summary>
        /// <param name="resource">The resource value.</param>
        /// <param name="sourceFilePath">The source file path value.</param>
        /// <param name="cancellationToken">The token used to request cancellation.</param>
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

        /// <summary>Loads game talk table.</summary>
        /// <param name="gameDirectory">The root directory of the selected game installation.</param>
        /// <exception cref="ArgumentException">An explicit check fails: A game directory is required..</exception>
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

        /// <summary>Loads game talk table.</summary>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: kotorVersionIndex.</exception>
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

        /// <summary>Reloads the current object.</summary>
        /// <exception cref="InvalidOperationException">An explicit check fails: The talk table has no source file path..</exception>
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

        /// <summary>Clears the current object.</summary>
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

        /// <summary>Clones entry.</summary>
        /// <param name="source">The source value.</param>
        /// <returns>The value of <c>result</c>.</returns>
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

        /// <summary>Performs the entries equal operation.</summary>
        /// <param name="first">The first value.</param>
        /// <param name="second">The second value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Updates modified state.</summary>
        /// <param name="stringReference">The string reference value.</param>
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

        /// <summary>Evaluates the IsValidStringReference predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="stringReference">The string reference value.</param>
        /// <returns>The value of <c>stringReference &gt;= 0 &amp;&amp; stringReference &lt; _entries.Count</c>.</returns>
        public bool IsValidStringReference(
            int stringReference)
        {
            EnsureNotDisposed();

            return stringReference >= 0 &&
                stringReference < _entries.Count;
        }

        /// <summary>Validates string reference.</summary>
        /// <param name="stringReference">The string reference value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: stringReference.</exception>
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

        /// <summary>Evaluates the IsEntryModified predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="stringReference">The string reference value.</param>
        /// <returns>The value of <c>_modifiedEntries.Contains( stringReference)</c>.</returns>
        public bool IsEntryModified(
            int stringReference)
        {
            ValidateStringReference(
                stringReference);

            return _modifiedEntries.Contains(
                stringReference);
        }

        /// <summary>Evaluates the IsEntryAdded predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="stringReference">The string reference value.</param>
        /// <returns>The value of <c>stringReference &gt;= _originalEntries.Count</c>.</returns>
        public bool IsEntryAdded(
            int stringReference)
        {
            ValidateStringReference(
                stringReference);

            return stringReference >=
                _originalEntries.Count;
        }

        /// <summary>Gets modified string references.</summary>
        /// <returns>The value of <c>result</c>.</returns>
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

        /// <summary>Gets entry.</summary>
        /// <param name="stringReference">The string reference value.</param>
        /// <returns>The value of <c>CloneEntry( _entries[stringReference])</c>.</returns>
        public DialogTlkStrDataElement GetEntry(
            int stringReference)
        {
            ValidateStringReference(
                stringReference);

            return CloneEntry(
                _entries[stringReference]);
        }

        /// <summary>Attempts to get entry.</summary>
        /// <param name="stringReference">The string reference value.</param>
        /// <param name="entry">Receives entry when the operation returns; inspect the result before using this value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Gets original entry.</summary>
        /// <param name="stringReference">The string reference value.</param>
        /// <returns>The value of <c>CloneEntry( _originalEntries[stringReference])</c>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: stringReference.</exception>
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

        /// <summary>Gets current entry.</summary>
        /// <returns>The value of <c>GetEntry( _currentStringReference)</c>.</returns>
        public DialogTlkStrDataElement GetCurrentEntry()
        {
            EnsureSelection();

            return GetEntry(
                _currentStringReference);
        }

        /// <summary>Gets entries.</summary>
        /// <returns>The value of <c>result.AsReadOnly()</c>.</returns>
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

        /// <summary>Gets text.</summary>
        /// <param name="stringReference">The string reference value.</param>
        /// <returns>The value of <c>_entries[stringReference].Text ?? String.Empty</c>.</returns>
        public string GetText(
            int stringReference)
        {
            ValidateStringReference(
                stringReference);

            return _entries[stringReference].Text
                ?? String.Empty;
        }

        /// <summary>Gets sound res ref.</summary>
        /// <param name="stringReference">The string reference value.</param>
        /// <returns>The value of <c>_entries[stringReference].SoundResRef ?? String.Empty</c>.</returns>
        public string GetSoundResRef(
            int stringReference)
        {
            ValidateStringReference(
                stringReference);

            return _entries[stringReference].SoundResRef
                ?? String.Empty;
        }

        /// <summary>Gets sound length.</summary>
        /// <param name="stringReference">The string reference value.</param>
        /// <returns>The value of <c>_entries[stringReference].SoundLength</c>.</returns>
        public float GetSoundLength(
            int stringReference)
        {
            ValidateStringReference(
                stringReference);

            return _entries[stringReference].SoundLength;
        }

        /// <summary>Evaluates the HasText predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="stringReference">The string reference value.</param>
        /// <returns>The value of <c>!String.IsNullOrEmpty( GetText(stringReference))</c>.</returns>
        public bool HasText(
            int stringReference)
        {
            return !String.IsNullOrEmpty(
                GetText(stringReference));
        }

        /// <summary>Evaluates the HasSound predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="stringReference">The string reference value.</param>
        /// <returns>The value of <c>!String.IsNullOrEmpty( GetSoundResRef(stringReference))</c>.</returns>
        public bool HasSound(
            int stringReference)
        {
            return !String.IsNullOrEmpty(
                GetSoundResRef(stringReference));
        }

        /// <summary>Evaluates the IsEntryEmpty predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="stringReference">The string reference value.</param>
        /// <returns>The value of <c>!HasText(stringReference) &amp;&amp; !HasSound(stringReference)</c>.</returns>
        public bool IsEntryEmpty(
            int stringReference)
        {
            return !HasText(stringReference) &&
                !HasSound(stringReference);
        }

        #endregion

        #region Text and Sound Validation

        /// <summary>Normalizes text.</summary>
        /// <param name="text">The text value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Formats text for display.</summary>
        /// <param name="text">The text value.</param>
        /// <returns>The value of <c>NormalizeText(text) .Replace(&quot;&#92;n&quot;, Environment.NewLine)</c>.</returns>
        public static string FormatTextForDisplay(
            string text)
        {
            return NormalizeText(text)
                .Replace("\n", Environment.NewLine);
        }

        /// <summary>Normalizes sound res ref.</summary>
        /// <param name="soundResRef">The sound res ref value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static string NormalizeSoundResRef(
            string soundResRef)
        {
            return soundResRef == null
                ? String.Empty
                : soundResRef.Trim()
                    .ToLowerInvariant();
        }

        /// <summary>Evaluates the IsValidSoundResRef predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="soundResRef">The sound res ref value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Validates sound res ref.</summary>
        /// <param name="soundResRef">The sound res ref value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: soundResRef.</exception>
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

        /// <summary>Validates sound length.</summary>
        /// <param name="soundLength">The sound length value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: soundLength.</exception>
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

        /// <summary>Evaluates the CanEncodeText predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="text">The text value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Sets entry.</summary>
        /// <param name="stringReference">The string reference value.</param>
        /// <param name="entry">The entry value.</param>
        /// <exception cref="EncoderFallbackException">An explicit validation or operation check in this member fails.</exception>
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

        /// <summary>Sets entry.</summary>
        /// <param name="stringReference">The string reference value.</param>
        /// <param name="text">The text value.</param>
        /// <param name="soundResRef">The sound res ref value.</param>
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

        /// <summary>Sets text.</summary>
        /// <param name="stringReference">The string reference value.</param>
        /// <param name="text">The text value.</param>
        public void SetText(
            int stringReference,
            string text)
        {
            SetEntry(
                stringReference,
                text,
                GetSoundResRef(stringReference));
        }

        /// <summary>Sets sound res ref.</summary>
        /// <param name="stringReference">The string reference value.</param>
        /// <param name="soundResRef">The sound res ref value.</param>
        public void SetSoundResRef(
            int stringReference,
            string soundResRef)
        {
            SetEntry(
                stringReference,
                GetText(stringReference),
                soundResRef);
        }

        /// <summary>Sets sound length.</summary>
        /// <param name="stringReference">The string reference value.</param>
        /// <param name="soundLength">The sound length value.</param>
        /// <exception cref="InvalidOperationException">An explicit validation or operation check in this member fails.</exception>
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

        /// <summary>Clears entry.</summary>
        /// <param name="stringReference">The string reference value.</param>
        public void ClearEntry(
            int stringReference)
        {
            SetEntry(
                stringReference,
                String.Empty,
                String.Empty);
        }

        /// <summary>Clears text.</summary>
        /// <param name="stringReference">The string reference value.</param>
        public void ClearText(
            int stringReference)
        {
            SetText(
                stringReference,
                String.Empty);
        }

        /// <summary>Clears sound.</summary>
        /// <param name="stringReference">The string reference value.</param>
        public void ClearSound(
            int stringReference)
        {
            SetSoundResRef(
                stringReference,
                String.Empty);
        }

        /// <summary>Builds edited entry.</summary>
        /// <param name="source">The source value.</param>
        /// <param name="text">The text value.</param>
        /// <param name="soundResRef">The sound res ref value.</param>
        /// <returns>The value of <c>entry</c>.</returns>
        /// <exception cref="EncoderFallbackException">An explicit validation or operation check in this member fails.</exception>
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

        /// <summary>Replaces entry.</summary>
        /// <param name="stringReference">The string reference value.</param>
        /// <param name="replacement">The replacement value.</param>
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

        /// <summary>Adds entry.</summary>
        /// <param name="text">The text value.</param>
        /// <param name="soundResRef">The sound res ref value.</param>
        /// <returns>The value of <c>stringReference</c>.</returns>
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

        /// <summary>Adds entry.</summary>
        /// <param name="text">The text value.</param>
        /// <returns>The value of <c>AddEntry( text, String.Empty)</c>.</returns>
        public int AddEntry(string text)
        {
            return AddEntry(
                text,
                String.Empty);
        }

        /// <summary>Adds empty entry.</summary>
        /// <returns>The value of <c>AddEntry( String.Empty, String.Empty)</c>.</returns>
        public int AddEmptyEntry()
        {
            return AddEntry(
                String.Empty,
                String.Empty);
        }

        /// <summary>Performs the duplicate entry operation.</summary>
        /// <param name="stringReference">The string reference value.</param>
        /// <returns>The value of <c>newStringReference</c>.</returns>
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

        /// <summary>Selects entry.</summary>
        /// <param name="stringReference">The string reference value.</param>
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

        /// <summary>Attempts to select entry.</summary>
        /// <param name="stringReference">The string reference value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Selects first entry.</summary>
        /// <returns>The value of <c>TrySelectEntry(0)</c>.</returns>
        public bool SelectFirstEntry()
        {
            return TrySelectEntry(0);
        }

        /// <summary>Selects last entry.</summary>
        /// <returns>The value of <c>TrySelectEntry( MaximumStringReference)</c>.</returns>
        public bool SelectLastEntry()
        {
            return TrySelectEntry(
                MaximumStringReference);
        }

        /// <summary>Selects next entry.</summary>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Selects previous entry.</summary>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool SelectPreviousEntry()
        {
            if (_currentStringReference <= 0)
            {
                return false;
            }

            return TrySelectEntry(
                _currentStringReference - 1);
        }

        /// <summary>Clears selection.</summary>
        public void ClearSelection()
        {
            EnsureNotBusy();
            EnsureNoPendingChanges();

            _currentStringReference =
                InvalidStringReference;

            ClearPendingState();

            RaiseEvent(SelectionChanged);
        }

        /// <summary>Selects visible entry.</summary>
        /// <param name="visibleIndex">The visible index value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Gets visible entry index.</summary>
        /// <param name="stringReference">The string reference value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Loads pending state.</summary>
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

        /// <summary>Clears pending state.</summary>
        private void ClearPendingState()
        {
            _pendingText = String.Empty;
            _pendingSoundResRef = String.Empty;
            _hasPendingChanges = false;
        }

        /// <summary>Sets pending entry.</summary>
        /// <param name="text">The text value.</param>
        /// <param name="soundResRef">The sound res ref value.</param>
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

        /// <summary>Applies pending changes.</summary>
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

        /// <summary>Performs the discard pending changes operation.</summary>
        public void DiscardPendingChanges()
        {
            EnsureNotBusy();

            LoadPendingState();

            RaiseEvent(PendingChangesChanged);
        }

        /// <summary>Gets pending validation errors.</summary>
        /// <returns>The resulting <c>string[]</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Performs the revert entry operation.</summary>
        /// <param name="stringReference">The string reference value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Performs the revert all changes operation.</summary>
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

        /// <summary>Performs the accept saved changes operation.</summary>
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

        /// <summary>Creates table schema.</summary>
        /// <param name="includeMetadata">The include metadata value.</param>
        /// <returns>The value of <c>table</c>.</returns>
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
                table.Columns.Add("SoundLengthBits", typeof(string));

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

        /// <summary>Builds data table.</summary>
        /// <returns>The value of <c>BuildDataTable(false)</c>.</returns>
        public DataTable BuildDataTable()
        {
            return BuildDataTable(false);
        }

        /// <summary>Builds data table.</summary>
        /// <param name="includeMetadata">The include metadata value.</param>
        /// <returns>The value of <c>table</c>.</returns>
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
                            row["SoundLengthBits"] = BitConverter.ToUInt32(BitConverter.GetBytes(entry.SoundLength), 0).ToString("X8", CultureInfo.InvariantCulture);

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

        /// <summary>Creates data view.</summary>
        /// <param name="table">The table value.</param>
        /// <returns>The value of <c>view</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: table.</exception>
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

        /// <summary>Builds visible data table.</summary>
        /// <returns>The value of <c>view.ToTable()</c>.</returns>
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

        /// <summary>Applies filter.</summary>
        /// <param name="filterExpression">The filter expression value.</param>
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

        /// <summary>Applies filter.</summary>
        /// <param name="filter">The filter value.</param>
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

        /// <summary>Attempts to apply filter.</summary>
        /// <param name="filterExpression">The filter expression value.</param>
        /// <param name="errorMessage">Receives error message when the operation returns; inspect the result before using this value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Clears filter.</summary>
        public void ClearFilter()
        {
            EnsureNotBusy();

            _filterExpression = String.Empty;

            RaiseEvent(FilterChanged);
        }

        /// <summary>Performs the filter by string reference operation.</summary>
        /// <param name="stringReference">The string reference value.</param>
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

        /// <summary>Performs the filter by string reference range operation.</summary>
        /// <param name="minimum">The minimum value.</param>
        /// <param name="maximum">The maximum value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: minimum.</exception>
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

        /// <summary>Performs the filter by text operation.</summary>
        /// <param name="text">The text value.</param>
        public void FilterByText(string text)
        {
            ApplyFilter(
                "[Text] LIKE '%" +
                EscapeLikeValue(text) +
                "%'");
        }

        /// <summary>Performs the filter by sound res ref operation.</summary>
        /// <param name="soundResRef">The sound res ref value.</param>
        public void FilterBySoundResRef(
            string soundResRef)
        {
            ApplyFilter(
                "[SoundRef] LIKE '%" +
                EscapeLikeValue(soundResRef) +
                "%'");
        }

        /// <summary>Performs the filter entries with sound operation.</summary>
        public void FilterEntriesWithSound()
        {
            ApplyFilter(
                "[SoundRef] <> ''");
        }

        /// <summary>Performs the filter entries without sound operation.</summary>
        public void FilterEntriesWithoutSound()
        {
            ApplyFilter(
                "[SoundRef] = ''");
        }

        /// <summary>Performs the filter empty entries operation.</summary>
        public void FilterEmptyEntries()
        {
            ApplyFilter(
                "[Text] = '' AND [SoundRef] = ''");
        }

        /// <summary>Performs the filter non empty entries operation.</summary>
        public void FilterNonEmptyEntries()
        {
            ApplyFilter(
                "[Text] <> '' OR [SoundRef] <> ''");
        }

        /// <summary>Performs the escape like value operation.</summary>
        /// <param name="value">The value value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Applies sort.</summary>
        /// <param name="sortExpression">The sort expression value.</param>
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

        /// <summary>Sorts by string reference.</summary>
        /// <param name="ascending">The ascending value.</param>
        public void SortByStringReference(
            bool ascending)
        {
            ApplySort(
                ascending
                    ? "[index] ASC"
                    : "[index] DESC");
        }

        /// <summary>Sorts by text.</summary>
        /// <param name="ascending">The ascending value.</param>
        public void SortByText(
            bool ascending)
        {
            ApplySort(
                ascending
                    ? "[Text] ASC, [index] ASC"
                    : "[Text] DESC, [index] ASC");
        }

        /// <summary>Sorts by sound res ref.</summary>
        /// <param name="ascending">The ascending value.</param>
        public void SortBySoundResRef(
            bool ascending)
        {
            ApplySort(
                ascending
                    ? "[SoundRef] ASC, [index] ASC"
                    : "[SoundRef] DESC, [index] ASC");
        }

        /// <summary>Resets sort.</summary>
        public void ResetSort()
        {
            ApplySort("[index] ASC");
        }

        #endregion

        #region Text Searching

        /// <summary>Finds text.</summary>
        /// <param name="searchText">The search text value.</param>
        /// <returns>The value of <c>FindText( searchText, 0, false)</c>.</returns>
        public int FindText(
            string searchText)
        {
            return FindText(
                searchText,
                0,
                false);
        }

        /// <summary>Finds text.</summary>
        /// <param name="searchText">The search text value.</param>
        /// <param name="startStringReference">The start string reference value.</param>
        /// <param name="caseSensitive">The case sensitive value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Finds next text.</summary>
        /// <param name="searchText">The search text value.</param>
        /// <param name="caseSensitive">The case sensitive value.</param>
        /// <param name="wrap">The wrap value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Finds all text.</summary>
        /// <param name="searchText">The search text value.</param>
        /// <param name="caseSensitive">The case sensitive value.</param>
        /// <returns>The value of <c>FindAllText( searchText, caseSensitive, CancellationToken.None)</c>.</returns>
        public IList<int> FindAllText(
            string searchText,
            bool caseSensitive)
        {
            return FindAllText(
                searchText,
                caseSensitive,
                CancellationToken.None);
        }

        /// <summary>Finds all text.</summary>
        /// <param name="searchText">The search text value.</param>
        /// <param name="caseSensitive">The case sensitive value.</param>
        /// <param name="cancellationToken">The token used to request cancellation.</param>
        /// <returns>The value of <c>results.AsReadOnly()</c>.</returns>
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

        /// <summary>Validates search input.</summary>
        /// <param name="searchText">The search text value.</param>
        /// <param name="startStringReference">The start string reference value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: Search text is required..</exception>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: startStringReference.</exception>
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

        /// <summary>Finds sound res ref.</summary>
        /// <param name="soundResRef">The sound res ref value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: A sound resource reference is required..</exception>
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

        /// <summary>Finds all sound res refs.</summary>
        /// <param name="soundResRef">The sound res ref value.</param>
        /// <returns>The value of <c>results.AsReadOnly()</c>.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: A sound resource reference is required..</exception>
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

        /// <summary>Gets entries with sound.</summary>
        /// <returns>The value of <c>results.AsReadOnly()</c>.</returns>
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

        /// <summary>Gets entries without sound.</summary>
        /// <returns>The value of <c>results.AsReadOnly()</c>.</returns>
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

        /// <summary>Replaces all text.</summary>
        /// <param name="searchText">The search text value.</param>
        /// <param name="replacementText">The replacement text value.</param>
        /// <param name="caseSensitive">The case sensitive value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Replaces all text.</summary>
        /// <param name="searchText">The search text value.</param>
        /// <param name="replacementText">The replacement text value.</param>
        /// <param name="caseSensitive">The case sensitive value.</param>
        /// <param name="cancellationToken">The token used to request cancellation.</param>
        /// <returns>The value of <c>replacements.Count</c>.</returns>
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

        /// <summary>Replaces text internal.</summary>
        /// <param name="source">The source value.</param>
        /// <param name="searchText">The search text value.</param>
        /// <param name="replacementText">The replacement text value.</param>
        /// <param name="comparison">The comparison value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Gets text entry count.</summary>
        /// <returns>The value of <c>count</c>.</returns>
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

        /// <summary>Gets sound entry count.</summary>
        /// <returns>The value of <c>count</c>.</returns>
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

        /// <summary>Gets empty entry count.</summary>
        /// <returns>The value of <c>count</c>.</returns>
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

        /// <summary>Gets total character count.</summary>
        /// <returns>The value of <c>count</c>.</returns>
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

        /// <summary>Gets total encoded text size.</summary>
        /// <returns>The value of <c>count</c>.</returns>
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

        /// <summary>Gets total sound duration.</summary>
        /// <returns>The value of <c>duration</c>.</returns>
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

        /// <summary>Serializes current entries in memory, retaining language, flags and audio metadata without accepting changes or writing a file.</summary>
        public byte[] ToByteArray()
        {
            EnsureNotBusy(); EnsureLoaded(); EnsureNoPendingChanges();
            using (var table = new clsDialogTlk { LanguageID = LanguageID, TextEncoding = Encoding.GetEncoding(TextEncoding.CodePage, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback) })
            {
                foreach (var entry in _entries) table.AddTalkEntry(CloneEntry(entry));
                return table.BuildTalkTable();
            }
        }

        /// <summary>Saves the current object.</summary>
        /// <exception cref="InvalidOperationException">An explicit check fails: A destination file path is required..</exception>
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

        /// <summary>Saves as.</summary>
        /// <param name="outputPath">The destination file path. Check this overload&apos;s overwrite behaviour before using an existing file.</param>
        public void SaveAs(string outputPath)
        {
            SaveAs(
                outputPath,
                CancellationToken.None);
        }

        /// <summary>Saves as.</summary>
        /// <param name="outputPath">The destination file path. Check this overload&apos;s overwrite behaviour before using an existing file.</param>
        /// <param name="cancellationToken">The token used to request cancellation.</param>
        public void SaveAs(
            string outputPath,
            CancellationToken cancellationToken)
        {
            SaveBinaryInternal(
                outputPath,
                true,
                cancellationToken);
        }

        /// <summary>Exports binary.</summary>
        /// <param name="outputPath">The destination file path. Check this overload&apos;s overwrite behaviour before using an existing file.</param>
        public void ExportBinary(
            string outputPath)
        {
            SaveBinaryInternal(
                outputPath,
                false,
                CancellationToken.None);
        }

        /// <summary>Saves binary internal.</summary>
        /// <param name="outputPath">The destination file path. Check this overload&apos;s overwrite behaviour before using an existing file.</param>
        /// <param name="acceptChanges">The accept changes value.</param>
        /// <param name="cancellationToken">The token used to request cancellation.</param>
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

        /// <summary>Saves as xml.</summary>
        /// <param name="outputPath">The destination file path. Check this overload&apos;s overwrite behaviour before using an existing file.</param>
        public void SaveAsXML(
            string outputPath)
        {
            SaveAsXML(
                outputPath,
                false);
        }

        /// <summary>Saves as xml.</summary>
        /// <param name="outputPath">The destination file path. Check this overload&apos;s overwrite behaviour before using an existing file.</param>
        /// <param name="includeMetadata">The include metadata value.</param>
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

        /// <summary>Exports visible xml.</summary>
        /// <param name="outputPath">The destination file path. Check this overload&apos;s overwrite behaviour before using an existing file.</param>
        public void ExportVisibleXML(
            string outputPath)
        {
            ExportXMLInternal(
                outputPath,
                false,
                true,
                false);
        }

        /// <summary>Exports xml with schema.</summary>
        /// <param name="outputPath">The destination file path. Check this overload&apos;s overwrite behaviour before using an existing file.</param>
        public void ExportXMLWithSchema(
            string outputPath)
        {
            ExportXMLInternal(
                outputPath,
                true,
                false,
                true);
        }

        /// <summary>Exports xml internal.</summary>
        /// <param name="outputPath">The destination file path. Check this overload&apos;s overwrite behaviour before using an existing file.</param>
        /// <param name="includeMetadata">The include metadata value.</param>
        /// <param name="visibleOnly">The visible only value.</param>
        /// <param name="includeSchema">The include schema value.</param>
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

                    using (var writer = System.Xml.XmlWriter.Create(temporaryPath, new System.Xml.XmlWriterSettings { Encoding = new UTF8Encoding(false), Indent = true, NewLineHandling = System.Xml.NewLineHandling.Entitize }))
                        dataSet.WriteXml(writer, includeSchema ? XmlWriteMode.WriteSchema : XmlWriteMode.IgnoreSchema);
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

        /// <summary>Validates output path.</summary>
        /// <param name="outputPath">The destination file path. Check this overload&apos;s overwrite behaviour before using an existing file.</param>
        /// <returns>The value of <c>fullPath</c>.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: An output file path is required..</exception>
        /// <exception cref="DirectoryNotFoundException">An explicit validation or operation check in this member fails.</exception>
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

        /// <summary>Creates temporary path.</summary>
        /// <param name="destination">The destination value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Performs the commit output file operation.</summary>
        /// <param name="temporaryPath">The temporary path value.</param>
        /// <param name="destination">The destination value.</param>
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

        /// <summary>Evaluates the HasTlkExtension predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Gets default import location.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Gets default save info.</summary>
        /// <param name="saveDirectory">Receives save directory when the operation returns; inspect the result before using this value.</param>
        /// <param name="saveFileName">Receives save file name when the operation returns; inspect the result before using this value.</param>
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

        /// <summary>Gets entry description.</summary>
        /// <param name="stringReference">The string reference value.</param>
        /// <returns>The value of <c>builder.ToString()</c>.</returns>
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

        /// <summary>Gets status text.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The value of <c>_isDisposed ? &quot;Disposed TLK editor&quot; : GetStatusText()</c>.</returns>
        public override string ToString()
        {
            return _isDisposed
                ? "Disposed TLK editor"
                : GetStatusText();
        }

        #endregion

        #region Event Management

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

        /// <summary>Performs the raise progress operation.</summary>
        /// <param name="operation">The operation value.</param>
        /// <param name="processedEntries">The processed entries value.</param>
        /// <param name="totalEntries">The total entries value.</param>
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

        /// <summary>Performs the should report progress operation.</summary>
        /// <param name="processed">The processed value.</param>
        /// <param name="total">The total value.</param>
        /// <returns>The value of <c>processed == total || processed % interval == 0</c>.</returns>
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

        /// <summary>Checks not disposed.</summary>
        /// <exception cref="ObjectDisposedException">An explicit check fails: clsDialogTlkEditor.</exception>
        private void EnsureNotDisposed()
        {
            if (_isDisposed)
            {
                throw new ObjectDisposedException(
                    "clsDialogTlkEditor");
            }
        }

        /// <summary>Checks not busy.</summary>
        /// <exception cref="InvalidOperationException">An explicit check fails: A talk-table operation is already running..</exception>
        private void EnsureNotBusy()
        {
            EnsureNotDisposed();

            if (_isBusy)
            {
                throw new InvalidOperationException(
                    "A talk-table operation is already running.");
            }
        }

        /// <summary>Checks loaded.</summary>
        /// <exception cref="InvalidOperationException">An explicit check fails: No talk table has been loaded..</exception>
        private void EnsureLoaded()
        {
            EnsureNotDisposed();

            if (_dialogTlk == null)
            {
                throw new InvalidOperationException(
                    "No talk table has been loaded.");
            }
        }

        /// <summary>Checks selection.</summary>
        /// <exception cref="InvalidOperationException">An explicit check fails: No talk-table entry is selected..</exception>
        private void EnsureSelection()
        {
            EnsureLoaded();

            if (!HasSelection)
            {
                throw new InvalidOperationException(
                    "No talk-table entry is selected.");
            }
        }

        /// <summary>Checks no pending changes.</summary>
        /// <exception cref="InvalidOperationException">An explicit validation or operation check in this member fails.</exception>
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

        /// <summary>Releases this object's resources and updates its disposed state.</summary>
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
