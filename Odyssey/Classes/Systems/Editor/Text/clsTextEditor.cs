// Odyssey SDK: clsTextEditor.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.IO;
using System.Text;
using System.Collections.Generic;

namespace Odyssey.Classes.Systems.Editor.Text
{
    /// <summary>Provides text editor functionality in the Odyssey.Classes.Systems.Editor.Text namespace.</summary>
    public sealed class clsTextEditor
    {
        #region Constants

        /// <summary>Stores the kotor version.</summary>
        public const int KotorVersion = 0;
        /// <summary>Stores the kotor2 version.</summary>
        public const int Kotor2Version = 1;
        /// <summary>Stores the undefined game version.</summary>
        public const int UndefinedGameVersion = -1;
        /// <summary>Stores the default history limit.</summary>
        public const int DefaultHistoryLimit = 100;

        #endregion

        #region Internal Document State

        /// <summary>Provides document state functionality in the Odyssey.Classes.Systems.Editor.Text namespace.</summary>
        private sealed class DocumentState
        {
            /// <summary>Stores the content.</summary>
            public string Content;
            /// <summary>Stores the selection start.</summary>
            public int SelectionStart;
            /// <summary>Stores the selection length.</summary>
            public int SelectionLength;
        }

        #endregion

        #region Backing Fields

        /// <summary>Stores the text.</summary>
        private string _text = String.Empty;
        /// <summary>Stores the original text.</summary>
        private string _originalText = String.Empty;
        /// <summary>Stores the filename.</summary>
        private string _filename = String.Empty;
        /// <summary>Stores the editing file path.</summary>
        private string _editingFilePath = String.Empty;

        /// <summary>Stores the rtf mode.</summary>
        private bool _rtfMode;
        /// <summary>Stores the original rtf mode.</summary>
        private bool _originalRtfMode;
        /// <summary>Stores the is direct edit.</summary>
        private bool _isDirectEdit;
        /// <summary>Stores the word wrap.</summary>
        private bool _wordWrap;

        /// <summary>Stores the kotor version index.</summary>
        private int _kotorVersionIndex = -1;
        /// <summary>Stores the selection start.</summary>
        private int _selectionStart;
        /// <summary>Stores the selection length.</summary>
        private int _selectionLength;
        /// <summary>Stores the history limit.</summary>
        private int _historyLimit = DefaultHistoryLimit;

        /// <summary>Stores the current encoding.</summary>
        private Encoding _currentEncoding;
        /// <summary>Stores the original encoding.</summary>
        private Encoding _originalEncoding;

        /// <summary>Stores the finder.</summary>
        private readonly clsTextEditorFind _finder;

        /// <summary>Stores the undo history.</summary>
        private readonly List<DocumentState> _undoHistory =
            new List<DocumentState>();

        /// <summary>Stores the redo history.</summary>
        private readonly List<DocumentState> _redoHistory =
            new List<DocumentState>();

        /// <summary>Stores the functions.</summary>
        private readonly List<func> _functions =
            new List<func>();

        /// <summary>Stores the nw script path resolver.</summary>
        private Func<int, string> _nwScriptPathResolver;

        /// <summary>Stores the script compiler.</summary>
        private Func<string, int, string> _scriptCompiler;

        #endregion

        #region Events

        /// <summary>Notifies subscribers about the document changed.</summary>
        public event EventHandler DocumentChanged;
        /// <summary>Notifies subscribers about the document loaded.</summary>
        public event EventHandler DocumentLoaded;
        /// <summary>Notifies subscribers about the document saved.</summary>
        public event EventHandler DocumentSaved;
        /// <summary>Notifies subscribers about the document reset.</summary>
        public event EventHandler DocumentReset;
        /// <summary>Notifies subscribers about the selection changed.</summary>
        public event EventHandler SelectionChanged;
        /// <summary>Notifies subscribers about the dirty state changed.</summary>
        public event EventHandler DirtyStateChanged;
        /// <summary>Notifies subscribers about the script target changed.</summary>
        public event EventHandler ScriptTargetChanged;
        /// <summary>Notifies subscribers about the script functions loaded.</summary>
        public event EventHandler ScriptFunctionsLoaded;
        /// <summary>Notifies subscribers about the script compilation started.</summary>
        public event EventHandler ScriptCompilationStarted;
        /// <summary>Notifies subscribers about the script compilation completed.</summary>
        public event EventHandler ScriptCompilationCompleted;

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>clsTextEditor</c>.</summary>
        public clsTextEditor()
        {
            _currentEncoding = new UTF8Encoding(false, true);
            _originalEncoding = _currentEncoding;

            _finder = new clsTextEditorFind();
        }

        /// <summary>Initializes a new instance of <c>clsTextEditor</c>.</summary>
        /// <param name="filename">The file-system path used by this operation.</param>
        /// <param name="isDirectEdit">The is direct edit value. The default is false.</param>
        /// <param name="editingPath">The editing path value. The default is &quot;&quot;.</param>
        public clsTextEditor(
            string filename,
            bool isDirectEdit = false,
            string editingPath = "")
            : this()
        {
            Filename = filename;
            DirectEdit = isDirectEdit;

            if (!String.IsNullOrEmpty(editingPath))
            {
                EditingFilePath = editingPath;
            }
        }

        /// <summary>Initializes a new instance of <c>clsTextEditor</c>.</summary>
        /// <param name="editingPath">The editing path value.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <param name="isDirectEdit">The is direct edit value. The default is false.</param>
        public clsTextEditor(
            string editingPath,
            int kotorVersionIndex,
            bool isDirectEdit = false)
            : this()
        {
            KotorVersionIndex = kotorVersionIndex;
            DirectEdit = isDirectEdit;

            LoadDocumentFromPath(editingPath);
        }

        /// <summary>Initializes a new instance of <c>clsTextEditor</c>.</summary>
        /// <param name="documentData">The document data bytes.</param>
        /// <param name="filename">The file-system path used by this operation.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        public clsTextEditor(
            byte[] documentData,
            string filename,
            int kotorVersionIndex)
            : this()
        {
            KotorVersionIndex = kotorVersionIndex;

            LoadDocument(documentData, filename);
        }

        #endregion

        #region Document Properties

        /// <summary>Gets or sets the text.</summary>
        public string Text
        {
            get { return _text; }
            set { SetText(value); }
        }

        /// <summary>Gets the original text.</summary>
        public string OriginalText
        {
            get { return _originalText; }
        }

        /// <summary>Gets or sets the filename.</summary>
        public string Filename
        {
            get { return _filename; }
            set { _filename = value ?? String.Empty; }
        }

        /// <summary>Gets or sets the editing file path.</summary>
        public string EditingFilePath
        {
            get { return _editingFilePath; }
            set
            {
                _editingFilePath =
                    String.IsNullOrWhiteSpace(value)
                    ? String.Empty
                    : Path.GetFullPath(value);
            }
        }

        /// <summary>Gets the editing directory.</summary>
        public string EditingDirectory
        {
            get
            {
                return HasEditingPath
                    ? Path.GetDirectoryName(_editingFilePath)
                    : String.Empty;
            }
        }

        /// <summary>Gets the file extension.</summary>
        public string FileExtension
        {
            get
            {
                return Path.GetExtension(
                    HasEditingPath
                    ? _editingFilePath
                    : _filename);
            }
        }

        /// <summary>Gets whether this object has editing path.</summary>
        public bool HasEditingPath
        {
            get
            {
                return !String.IsNullOrEmpty(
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

        /// <summary>Gets whether this object has document.</summary>
        public bool HasDocument
        {
            get { return _text.Length > 0; }
        }

        /// <summary>Gets or sets the direct edit.</summary>
        public bool DirectEdit
        {
            get { return _isDirectEdit; }
            set { _isDirectEdit = value; }
        }

        /// <summary>Gets or sets the is direct edit.</summary>
        public bool IsDirectEdit
        {
            get { return _isDirectEdit; }
            set { _isDirectEdit = value; }
        }

        /// <summary>Gets or sets the rtf mode.</summary>
        public bool RTFMode
        {
            get { return _rtfMode; }
            set
            {
                bool previousDirty = IsDirty;

                _rtfMode = value;

                NotifyDirtyState(previousDirty);
            }
        }

        /// <summary>Gets whether the plain text condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsPlainText
        {
            get { return !_rtfMode; }
        }

        /// <summary>Gets or sets the word wrap.</summary>
        public bool WordWrap
        {
            get { return _wordWrap; }
            set { _wordWrap = value; }
        }

        /// <summary>Gets whether the dirty condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsDirty
        {
            get
            {
                return !String.Equals(
                    _text,
                    _originalText,
                    StringComparison.Ordinal) ||
                    _rtfMode != _originalRtfMode ||
                    !EncodingMatches(
                        _currentEncoding,
                        _originalEncoding);
            }
        }

        /// <summary>Gets whether this object has changes.</summary>
        public bool HasChanges
        {
            get { return IsDirty; }
        }

        /// <summary>Gets the can save.</summary>
        public bool CanSave
        {
            get { return HasEditingPath; }
        }

        /// <summary>Gets or sets the current encoding.</summary>
        public Encoding CurrentEncoding
        {
            get
            {
                return (Encoding)_currentEncoding.Clone();
            }
            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException("value");
                }

                bool previousDirty = IsDirty;

                _currentEncoding =
                    (Encoding)value.Clone();

                NotifyDirtyState(previousDirty);
            }
        }

        /// <summary>Gets the encoding name.</summary>
        public string EncodingName
        {
            get { return _currentEncoding.EncodingName; }
        }

        /// <summary>Gets the encoding code page.</summary>
        public int EncodingCodePage
        {
            get { return _currentEncoding.CodePage; }
        }

        /// <summary>Gets whether this object has encoding preamble.</summary>
        public bool HasEncodingPreamble
        {
            get
            {
                return _currentEncoding.GetPreamble()
                    .Length > 0;
            }
        }

        #endregion

        #region Game Properties

        /// <summary>Gets or sets the kotor version index.</summary>
        public int KotorVersionIndex
        {
            get { return _kotorVersionIndex; }
            set
            {
                if (value < -1 || value > 1)
                {
                    throw new ArgumentOutOfRangeException(
                        "value");
                }

                if (_kotorVersionIndex == value)
                {
                    return;
                }

                _kotorVersionIndex = value;

                _functions.Clear();

                RaiseEvent(ScriptTargetChanged);
            }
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

        /// <summary>Gets whether this object has script target.</summary>
        public bool HasScriptTarget
        {
            get
            {
                return IsKotor1 || IsKotor2;
            }
        }

        /// <summary>Gets the game name.</summary>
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

                return "Not Set";
            }
        }

        /// <summary>Gets whether the nss file condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsNSSFile
        {
            get
            {
                return String.Equals(
                    FileExtension,
                    ".nss",
                    StringComparison.OrdinalIgnoreCase);
            }
        }

        #endregion

        #region Selection Properties

        /// <summary>Gets or sets the selection start.</summary>
        public int SelectionStart
        {
            get { return _selectionStart; }
            set
            {
                Select(
                    value,
                    Math.Min(
                        _selectionLength,
                        Math.Max(0, _text.Length - value)));
            }
        }

        /// <summary>Gets or sets the selection length.</summary>
        public int SelectionLength
        {
            get { return _selectionLength; }
            set { Select(_selectionStart, value); }
        }

        /// <summary>Gets the selection end.</summary>
        public int SelectionEnd
        {
            get
            {
                return _selectionStart +
                    _selectionLength;
            }
        }

        /// <summary>Gets whether this object has selection.</summary>
        public bool HasSelection
        {
            get { return _selectionLength > 0; }
        }

        /// <summary>Gets or sets the selected text.</summary>
        public string SelectedText
        {
            get
            {
                return _text.Substring(
                    _selectionStart,
                    _selectionLength);
            }
            set
            {
                ReplaceSelection(value);
            }
        }

        /// <summary>Gets or sets the caret position.</summary>
        public int CaretPosition
        {
            get { return _selectionStart; }
            set { Select(value, 0); }
        }

        #endregion

        #region Document Statistics

        /// <summary>Gets the text length.</summary>
        public int TextLength
        {
            get { return _text.Length; }
        }

        /// <summary>Gets the character count.</summary>
        public int CharacterCount
        {
            get { return _text.Length; }
        }

        /// <summary>Gets the line count.</summary>
        public int LineCount
        {
            get { return GetLines().Length; }
        }

        /// <summary>Gets the word count.</summary>
        public int WordCount
        {
            get
            {
                int count = 0;
                bool insideWord = false;

                foreach (char character in _text)
                {
                    if (Char.IsWhiteSpace(character))
                    {
                        insideWord = false;
                    }
                    else if (!insideWord)
                    {
                        count++;
                        insideWord = true;
                    }
                }

                return count;
            }
        }

        /// <summary>Gets the current line.</summary>
        public int CurrentLine
        {
            get
            {
                return GetLineFromCharIndex(
                    _selectionStart) + 1;
            }
        }

        /// <summary>Gets the current column.</summary>
        public int CurrentColumn
        {
            get
            {
                int lineIndex = GetLineFromCharIndex(
                    _selectionStart);

                int lineStart =
                    GetFirstCharIndexFromLine(lineIndex);

                return _selectionStart - lineStart + 1;
            }
        }

        /// <summary>Gets the lines.</summary>
        public string[] Lines
        {
            get { return GetLines(); }
        }

        /// <summary>Gets the byte count.</summary>
        public int ByteCount
        {
            get
            {
                return checked(
                    _currentEncoding.GetByteCount(_text) +
                    _currentEncoding.GetPreamble().Length);
            }
        }

        #endregion

        #region History Properties

        /// <summary>Gets the can undo.</summary>
        public bool CanUndo
        {
            get { return _undoHistory.Count > 0; }
        }

        /// <summary>Gets the can redo.</summary>
        public bool CanRedo
        {
            get { return _redoHistory.Count > 0; }
        }

        /// <summary>Gets the undo count.</summary>
        public int UndoCount
        {
            get { return _undoHistory.Count; }
        }

        /// <summary>Gets the redo count.</summary>
        public int RedoCount
        {
            get { return _redoHistory.Count; }
        }

        /// <summary>Gets or sets the history limit.</summary>
        public int HistoryLimit
        {
            get { return _historyLimit; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException(
                        "value");
                }

                _historyLimit = value;

                TrimHistory(_undoHistory);
                TrimHistory(_redoHistory);
            }
        }

        #endregion

        #region Search Properties

        /// <summary>Gets the finder.</summary>
        public clsTextEditorFind Finder
        {
            get { return _finder; }
        }

        /// <summary>Gets or sets the find text.</summary>
        public string FindText
        {
            get { return _finder.FindText; }
            set { _finder.FindText = value; }
        }

        /// <summary>Gets or sets the replacement text.</summary>
        public string ReplacementText
        {
            get { return _finder.ReplacementText; }
            set { _finder.ReplacementText = value; }
        }

        /// <summary>Gets or sets the match case.</summary>
        public bool MatchCase
        {
            get { return _finder.MatchCase; }
            set { _finder.MatchCase = value; }
        }

        /// <summary>Gets or sets the match whole word.</summary>
        public bool MatchWholeWord
        {
            get { return _finder.MatchWholeWord; }
            set { _finder.MatchWholeWord = value; }
        }

        /// <summary>Gets or sets the search up.</summary>
        public bool SearchUp
        {
            get { return _finder.SearchUp; }
            set { _finder.SearchUp = value; }
        }

        /// <summary>Gets or sets the allow search wrap.</summary>
        public bool AllowSearchWrap
        {
            get { return _finder.AllowWrap; }
            set { _finder.AllowWrap = value; }
        }

        #endregion

        #region Script Properties

        /// <summary>Gets whether this object has script compiler.</summary>
        public bool HasScriptCompiler
        {
            get { return _scriptCompiler != null; }
        }

        /// <summary>Gets whether this object has nw script path resolver.</summary>
        public bool HasNWScriptPathResolver
        {
            get { return _nwScriptPathResolver != null; }
        }

        /// <summary>Gets the can compile.</summary>
        public bool CanCompile
        {
            get
            {
                return HasScriptCompiler &&
                    HasScriptTarget &&
                    HasEditingPath &&
                    IsNSSFile &&
                    !_rtfMode;
            }
        }

        /// <summary>Gets the function count.</summary>
        public int FunctionCount
        {
            get { return _functions.Count; }
        }

        /// <summary>Gets whether this object has script functions.</summary>
        public bool HasScriptFunctions
        {
            get { return _functions.Count > 0; }
        }

        /// <summary>Gets the functions.</summary>
        public IList<func> Functions
        {
            get { return _functions.AsReadOnly(); }
        }

        /// <summary>Gets the compiled script path.</summary>
        public string CompiledScriptPath
        {
            get
            {
                return HasEditingPath
                    ? Path.ChangeExtension(
                        _editingFilePath, ".ncs")
                    : String.Empty;
            }
        }

        /// <summary>Gets the last compiler output.</summary>
        public string LastCompilerOutput
        {
            get;
            private set;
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

        /// <summary>Performs the notify dirty state operation.</summary>
        /// <param name="previousDirty">The previous dirty value.</param>
        private void NotifyDirtyState(bool previousDirty)
        {
            if (previousDirty != IsDirty)
            {
                RaiseEvent(DirtyStateChanged);
            }
        }

        /// <summary>Performs the notify document changed operation.</summary>
        /// <param name="previousDirty">The previous dirty value.</param>
        private void NotifyDocumentChanged(
            bool previousDirty)
        {
            RaiseEvent(DocumentChanged);
            RaiseEvent(SelectionChanged);

            NotifyDirtyState(previousDirty);
        }

        #endregion

        #region Validation

        /// <summary>Checks plain text.</summary>
        /// <exception cref="InvalidOperationException">An explicit validation or operation check in this member fails.</exception>
        private void EnsurePlainText()
        {
            if (_rtfMode)
            {
                throw new InvalidOperationException(
                    "This operation requires a plain text document. " +
                    "RTF documents are stored as raw RTF data.");
            }
        }

        /// <summary>Validates selection.</summary>
        /// <param name="start">The start value.</param>
        /// <param name="length">The length value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: start; length.</exception>
        private void ValidateSelection(
            int start,
            int length)
        {
            if (start < 0 || start > _text.Length)
            {
                throw new ArgumentOutOfRangeException(
                    "start");
            }

            if (length < 0 ||
                length > _text.Length - start)
            {
                throw new ArgumentOutOfRangeException(
                    "length");
            }
        }

        /// <summary>Checks script target.</summary>
        /// <exception cref="InvalidOperationException">An explicit check fails: A KotOR script target must be selected..</exception>
        private void EnsureScriptTarget()
        {
            if (!HasScriptTarget)
            {
                throw new InvalidOperationException(
                    "A KotOR script target must be selected.");
            }
        }

        /// <summary>Performs the encoding matches operation.</summary>
        /// <param name="first">The first value.</param>
        /// <param name="second">The second value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static bool EncodingMatches(
            Encoding first,
            Encoding second)
        {
            if (first.CodePage != second.CodePage)
            {
                return false;
            }

            byte[] firstPreamble = first.GetPreamble();
            byte[] secondPreamble = second.GetPreamble();

            if (firstPreamble.Length != secondPreamble.Length)
            {
                return false;
            }

            for (int i = 0; i < firstPreamble.Length; i++)
            {
                if (firstPreamble[i] != secondPreamble[i])
                {
                    return false;
                }
            }

            return true;
        }

        #endregion

        #region History Management

        /// <summary>Performs the capture state operation.</summary>
        /// <returns>The value of <c>state</c>.</returns>
        private DocumentState CaptureState()
        {
            DocumentState state = new DocumentState();

            state.Content = _text;
            state.SelectionStart = _selectionStart;
            state.SelectionLength = _selectionLength;

            return state;
        }

        /// <summary>Performs the restore state operation.</summary>
        /// <param name="state">The state value.</param>
        private void RestoreState(DocumentState state)
        {
            _text = state.Content;

            _selectionStart = state.SelectionStart;
            _selectionLength = state.SelectionLength;
        }

        /// <summary>Performs the trim history operation.</summary>
        /// <param name="history">The history value.</param>
        private void TrimHistory(
            List<DocumentState> history)
        {
            while (history.Count > _historyLimit)
            {
                history.RemoveAt(0);
            }
        }

        /// <summary>Performs the record undo state operation.</summary>
        private void RecordUndoState()
        {
            _redoHistory.Clear();

            if (_historyLimit == 0)
            {
                return;
            }

            _undoHistory.Add(CaptureState());

            TrimHistory(_undoHistory);
        }

        /// <summary>Clears history.</summary>
        public void ClearHistory()
        {
            _undoHistory.Clear();
            _redoHistory.Clear();
        }

        /// <summary>Performs the undo operation.</summary>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool Undo()
        {
            if (!CanUndo)
            {
                return false;
            }

            bool previousDirty = IsDirty;

            _redoHistory.Add(CaptureState());

            TrimHistory(_redoHistory);

            int index = _undoHistory.Count - 1;

            DocumentState state = _undoHistory[index];

            _undoHistory.RemoveAt(index);

            RestoreState(state);

            NotifyDocumentChanged(previousDirty);

            return true;
        }

        /// <summary>Performs the redo operation.</summary>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool Redo()
        {
            if (!CanRedo)
            {
                return false;
            }

            bool previousDirty = IsDirty;

            _undoHistory.Add(CaptureState());

            TrimHistory(_undoHistory);

            int index = _redoHistory.Count - 1;

            DocumentState state = _redoHistory[index];

            _redoHistory.RemoveAt(index);

            RestoreState(state);

            NotifyDocumentChanged(previousDirty);

            return true;
        }

        #endregion

        #region Document Editing

        /// <summary>Sets text.</summary>
        /// <param name="value">The value value.</param>
        public void SetText(string value)
        {
            value = value ?? String.Empty;

            if (String.Equals(
                _text,
                value,
                StringComparison.Ordinal))
            {
                return;
            }

            bool previousDirty = IsDirty;

            RecordUndoState();

            _text = value;

            _selectionStart = Math.Min(
                _selectionStart,
                _text.Length);

            _selectionLength = Math.Min(
                _selectionLength,
                _text.Length - _selectionStart);

            NotifyDocumentChanged(previousDirty);
        }

        /// <summary>Sets rtf.</summary>
        /// <param name="rtf">The rtf value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: Invalid RTF document header..</exception>
        public void SetRTF(string rtf)
        {
            if (String.IsNullOrWhiteSpace(rtf) ||
                !rtf.TrimStart().StartsWith(
                    @"{\rtf",
                    StringComparison.Ordinal))
            {
                throw new ArgumentException(
                    "Invalid RTF document header.",
                    "rtf");
            }

            RTFMode = true;

            SetText(rtf);
        }

        /// <summary>Gets rtf.</summary>
        /// <returns>The value of <c>_text</c>.</returns>
        /// <exception cref="InvalidOperationException">An explicit check fails: The document is not in RTF mode..</exception>
        public string GetRTF()
        {
            if (!_rtfMode)
            {
                throw new InvalidOperationException(
                    "The document is not in RTF mode.");
            }

            return _text;
        }

        /// <summary>Clears the current object.</summary>
        public void Clear()
        {
            SetText(String.Empty);
        }

        /// <summary>Appends text.</summary>
        /// <param name="value">The value value.</param>
        public void AppendText(string value)
        {
            EnsurePlainText();

            InsertText(_text.Length, value);
        }

        /// <summary>Appends line.</summary>
        /// <param name="value">The value value.</param>
        public void AppendLine(string value)
        {
            AppendText(
                (value ?? String.Empty) +
                Environment.NewLine);
        }

        /// <summary>Inserts text.</summary>
        /// <param name="index">The index value.</param>
        /// <param name="value">The value value.</param>
        public void InsertText(
            int index,
            string value)
        {
            ReplaceText(index, 0, value);
        }

        /// <summary>Inserts text.</summary>
        /// <param name="value">The value value.</param>
        public void InsertText(string value)
        {
            ReplaceSelection(value);
        }

        /// <summary>Deletes text.</summary>
        /// <param name="index">The index value.</param>
        /// <param name="length">The length value.</param>
        public void DeleteText(
            int index,
            int length)
        {
            ReplaceText(
                index,
                length,
                String.Empty);
        }

        /// <summary>Replaces text.</summary>
        /// <param name="index">The index value.</param>
        /// <param name="length">The length value.</param>
        /// <param name="replacement">The replacement value.</param>
        public void ReplaceText(
            int index,
            int length,
            string replacement)
        {
            EnsurePlainText();

            ValidateSelection(index, length);

            replacement =
                replacement ?? String.Empty;

            string updatedText = _text
                .Remove(index, length)
                .Insert(index, replacement);

            if (String.Equals(
                updatedText,
                _text,
                StringComparison.Ordinal))
            {
                Select(
                    index + replacement.Length,
                    0);

                return;
            }

            bool previousDirty = IsDirty;

            RecordUndoState();

            _text = updatedText;

            _selectionStart =
                index + replacement.Length;

            _selectionLength = 0;

            NotifyDocumentChanged(previousDirty);
        }

        /// <summary>Replaces selection.</summary>
        /// <param name="replacement">The replacement value.</param>
        public void ReplaceSelection(string replacement)
        {
            ReplaceText(
                _selectionStart,
                _selectionLength,
                replacement);
        }

        /// <summary>Deletes selection.</summary>
        public void DeleteSelection()
        {
            ReplaceSelection(String.Empty);
        }

        /// <summary>Copies selection.</summary>
        /// <returns>The value of <c>SelectedText</c>.</returns>
        public string CopySelection()
        {
            EnsurePlainText();

            return SelectedText;
        }

        /// <summary>Performs the cut selection operation.</summary>
        /// <returns>The value of <c>selectedText</c>.</returns>
        public string CutSelection()
        {
            EnsurePlainText();

            string selectedText = SelectedText;

            DeleteSelection();

            return selectedText;
        }

        /// <summary>Performs the paste text operation.</summary>
        /// <param name="clipboardText">The clipboard text value.</param>
        public void PasteText(string clipboardText)
        {
            ReplaceSelection(clipboardText);
        }

        #endregion

        #region Selection Management

        /// <summary>Selects the current object.</summary>
        /// <param name="start">The start value.</param>
        /// <param name="length">The length value.</param>
        public void Select(
            int start,
            int length)
        {
            ValidateSelection(start, length);

            if (_selectionStart == start &&
                _selectionLength == length)
            {
                return;
            }

            _selectionStart = start;
            _selectionLength = length;

            RaiseEvent(SelectionChanged);
        }

        /// <summary>Selects all.</summary>
        public void SelectAll()
        {
            Select(0, _text.Length);
        }

        /// <summary>Performs the deselect all operation.</summary>
        public void DeselectAll()
        {
            Select(_selectionStart, 0);
        }

        /// <summary>Moves to start.</summary>
        public void MoveToStart()
        {
            Select(0, 0);
        }

        /// <summary>Moves to end.</summary>
        public void MoveToEnd()
        {
            Select(_text.Length, 0);
        }

        /// <summary>Selects line.</summary>
        /// <param name="lineNumber">The line number value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: lineNumber.</exception>
        public void SelectLine(int lineNumber)
        {
            int lineIndex = lineNumber - 1;

            int start =
                GetFirstCharIndexFromLine(lineIndex);

            if (start < 0)
            {
                throw new ArgumentOutOfRangeException(
                    "lineNumber");
            }

            string line = GetLine(lineNumber);

            Select(start, line.Length);
        }

        #endregion

        #region Line Navigation

        /// <summary>Gets lines.</summary>
        /// <returns>The value of <c>NormalizeLineFeeds(_text).Split( new char[] { &apos;&#92;n&apos; }, StringSplitOptions.None)</c>.</returns>
        public string[] GetLines()
        {
            return NormalizeLineFeeds(_text).Split(
                new char[] { '\n' },
                StringSplitOptions.None);
        }

        /// <summary>Gets line.</summary>
        /// <param name="lineNumber">The line number value.</param>
        /// <returns>The value of <c>lines[lineNumber - 1]</c>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: lineNumber.</exception>
        public string GetLine(int lineNumber)
        {
            string[] lines = GetLines();

            if (lineNumber < 1 ||
                lineNumber > lines.Length)
            {
                throw new ArgumentOutOfRangeException(
                    "lineNumber");
            }

            return lines[lineNumber - 1];
        }

        /// <summary>Gets line from char index.</summary>
        /// <param name="charIndex">The char index value.</param>
        /// <returns>The value of <c>lineIndex</c>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: charIndex.</exception>
        public int GetLineFromCharIndex(int charIndex)
        {
            if (charIndex < 0 ||
                charIndex > _text.Length)
            {
                throw new ArgumentOutOfRangeException(
                    "charIndex");
            }

            int lineIndex = 0;

            for (int i = 0; i < charIndex; i++)
            {
                if (_text[i] == '\r')
                {
                    if (i + 1 < _text.Length &&
                        _text[i + 1] == '\n')
                    {
                        if (i + 1 >= charIndex)
                        {
                            break;
                        }

                        i++;
                    }

                    lineIndex++;
                }
                else if (_text[i] == '\n')
                {
                    lineIndex++;
                }
            }

            return lineIndex;
        }

        /// <summary>Gets first char index from line.</summary>
        /// <param name="lineIndex">The line index value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public int GetFirstCharIndexFromLine(int lineIndex)
        {
            if (lineIndex < 0)
            {
                return -1;
            }

            if (lineIndex == 0)
            {
                return 0;
            }

            int currentLine = 0;

            for (int i = 0; i < _text.Length; i++)
            {
                if (_text[i] == '\r')
                {
                    if (i + 1 < _text.Length &&
                        _text[i + 1] == '\n')
                    {
                        i++;
                    }

                    currentLine++;
                }
                else if (_text[i] == '\n')
                {
                    currentLine++;
                }
                else
                {
                    continue;
                }

                if (currentLine == lineIndex)
                {
                    return i + 1;
                }
            }

            return -1;
        }

        /// <summary>Performs the go to line operation.</summary>
        /// <param name="lineNumber">The line number value.</param>
        /// <returns>The value of <c>charIndex</c>.</returns>
        public int GoToLine(int lineNumber)
        {
            lineNumber = Math.Max(
                1,
                Math.Min(lineNumber, LineCount));

            int charIndex =
                GetFirstCharIndexFromLine(
                    lineNumber - 1);

            Select(charIndex, 0);

            return charIndex;
        }

        /// <summary>Performs the go to line operation.</summary>
        /// <param name="lineNumber">The line number value.</param>
        /// <param name="columnNumber">The column number value.</param>
        /// <returns>The value of <c>charIndex</c>.</returns>
        public int GoToLine(
            int lineNumber,
            int columnNumber)
        {
            lineNumber = Math.Max(
                1,
                Math.Min(lineNumber, LineCount));

            string line = GetLine(lineNumber);

            columnNumber = Math.Max(
                1,
                Math.Min(
                    columnNumber,
                    line.Length + 1));

            int charIndex =
                GetFirstCharIndexFromLine(
                    lineNumber - 1) +
                columnNumber - 1;

            Select(charIndex, 0);

            return charIndex;
        }

        /// <summary>Performs the go to next line operation.</summary>
        /// <returns>The value of <c>GoToLine( CurrentLine + 1, CurrentColumn)</c>.</returns>
        public int GoToNextLine()
        {
            return GoToLine(
                CurrentLine + 1,
                CurrentColumn);
        }

        /// <summary>Performs the go to previous line operation.</summary>
        /// <returns>The value of <c>GoToLine( CurrentLine - 1, CurrentColumn)</c>.</returns>
        public int GoToPreviousLine()
        {
            return GoToLine(
                CurrentLine - 1,
                CurrentColumn);
        }

        #endregion

        #region Find Configuration

        /// <summary>Configures find.</summary>
        /// <param name="findText">The find text value.</param>
        /// <param name="matchCase">The match case value.</param>
        /// <param name="wholeWord">The whole word value.</param>
        /// <param name="searchUp">The search up value.</param>
        /// <param name="allowWrap">The allow wrap value.</param>
        public void ConfigureFind(
            string findText,
            bool matchCase,
            bool wholeWord,
            bool searchUp,
            bool allowWrap)
        {
            _finder.Configure(
                findText,
                String.Empty,
                matchCase,
                wholeWord,
                searchUp,
                allowWrap);
        }

        /// <summary>Configures find replace.</summary>
        /// <param name="findText">The find text value.</param>
        /// <param name="replacementText">The replacement text value.</param>
        /// <param name="matchCase">The match case value.</param>
        /// <param name="wholeWord">The whole word value.</param>
        /// <param name="searchUp">The search up value.</param>
        /// <param name="allowWrap">The allow wrap value.</param>
        public void ConfigureFindReplace(
            string findText,
            string replacementText,
            bool matchCase,
            bool wholeWord,
            bool searchUp,
            bool allowWrap)
        {
            _finder.Configure(
                findText,
                replacementText,
                matchCase,
                wholeWord,
                searchUp,
                allowWrap);
        }

        /// <summary>Resets find.</summary>
        public void ResetFind()
        {
            _finder.Reset();
        }

        #endregion

        #region Find Operations

        /// <summary>Selects match.</summary>
        /// <param name="result">The result value.</param>
        /// <returns>The value of <c>result</c>.</returns>
        private TextEditorFindResult SelectMatch(
            TextEditorFindResult result)
        {
            if (result.Success)
            {
                Select(
                    result.Index,
                    result.Length);
            }

            return result;
        }

        /// <summary>Finds next.</summary>
        /// <returns>The resulting <c>TextEditorFindResult</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public TextEditorFindResult FindNext()
        {
            EnsurePlainText();

            return SelectMatch(
                _finder.FindNext(
                    _text,
                    _selectionStart,
                    _selectionLength));
        }

        /// <summary>Finds next.</summary>
        /// <param name="findText">The find text value.</param>
        /// <returns>The value of <c>FindNext()</c>.</returns>
        public TextEditorFindResult FindNext(
            string findText)
        {
            FindText = findText;

            return FindNext();
        }

        /// <summary>Finds next.</summary>
        /// <param name="allowWrap">The allow wrap value.</param>
        /// <returns>The value of <c>FindNext()</c>.</returns>
        public TextEditorFindResult FindNext(
            bool allowWrap)
        {
            bool originalWrap = _finder.AllowWrap;

            try
            {
                _finder.AllowWrap = allowWrap;

                return FindNext();
            }
            finally
            {
                _finder.AllowWrap = originalWrap;
            }
        }

        /// <summary>Finds again.</summary>
        /// <returns>The value of <c>FindNext()</c>.</returns>
        public TextEditorFindResult FindAgain()
        {
            return FindNext();
        }

        /// <summary>Finds previous.</summary>
        /// <returns>The value of <c>FindNext()</c>.</returns>
        public TextEditorFindResult FindPrevious()
        {
            bool originalDirection = _finder.SearchUp;

            try
            {
                _finder.SearchUp = true;

                return FindNext();
            }
            finally
            {
                _finder.SearchUp = originalDirection;
            }
        }

        /// <summary>Finds first.</summary>
        /// <returns>The value of <c>SelectMatch( _finder.FindFirst(_text))</c>.</returns>
        public TextEditorFindResult FindFirst()
        {
            EnsurePlainText();

            return SelectMatch(
                _finder.FindFirst(_text));
        }

        /// <summary>Finds last.</summary>
        /// <returns>The value of <c>SelectMatch( _finder.FindLast(_text))</c>.</returns>
        public TextEditorFindResult FindLast()
        {
            EnsurePlainText();

            return SelectMatch(
                _finder.FindLast(_text));
        }

        /// <summary>Performs the search from boundary operation.</summary>
        /// <returns>The value of <c>SelectMatch( _finder.FindFromBoundary(_text))</c>.</returns>
        public TextEditorFindResult SearchFromBoundary()
        {
            EnsurePlainText();

            return SelectMatch(
                _finder.FindFromBoundary(_text));
        }

        /// <summary>Performs the search from start operation.</summary>
        /// <returns>The value of <c>FindFirst()</c>.</returns>
        public TextEditorFindResult SearchFromStart()
        {
            return FindFirst();
        }

        /// <summary>Performs the search from end operation.</summary>
        /// <returns>The value of <c>FindLast()</c>.</returns>
        public TextEditorFindResult SearchFromEnd()
        {
            return FindLast();
        }

        /// <summary>Finds all.</summary>
        /// <returns>The value of <c>_finder.FindAll(_text)</c>.</returns>
        public TextEditorFindResult[] FindAll()
        {
            EnsurePlainText();

            return _finder.FindAll(_text);
        }

        /// <summary>Finds all.</summary>
        /// <param name="findText">The find text value.</param>
        /// <returns>The value of <c>FindAll()</c>.</returns>
        public TextEditorFindResult[] FindAll(
            string findText)
        {
            FindText = findText;

            return FindAll();
        }

        /// <summary>Performs the count matches operation.</summary>
        /// <returns>The value of <c>_finder.CountMatches(_text)</c>.</returns>
        public int CountMatches()
        {
            EnsurePlainText();

            return _finder.CountMatches(_text);
        }

        /// <summary>Evaluates the ContainsText predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="findText">The find text value.</param>
        /// <returns>The value of <c>finder.ContainsMatch(_text)</c>.</returns>
        public bool ContainsText(string findText)
        {
            EnsurePlainText();

            clsTextEditorFind finder =
                _finder.Clone();

            finder.FindText = findText;

            return finder.ContainsMatch(_text);
        }

        /// <summary>Performs the current selection matches find operation.</summary>
        /// <returns>The value of <c>_finder.SelectionMatches( _text, _selectionStart, _selectionLength)</c>.</returns>
        public bool CurrentSelectionMatchesFind()
        {
            EnsurePlainText();

            return _finder.SelectionMatches(
                _text,
                _selectionStart,
                _selectionLength);
        }

        /// <summary>Finds selection.</summary>
        /// <returns>The resulting <c>TextEditorFindResult</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public TextEditorFindResult FindSelection()
        {
            EnsurePlainText();

            if (!HasSelection)
            {
                return new TextEditorFindResult();
            }

            FindText = SelectedText;

            return FindNext();
        }

        #endregion

        #region Replacement Operations

        /// <summary>Replaces next.</summary>
        /// <returns>The value of <c>ReplaceNext( _finder.ReplacementText)</c>.</returns>
        public bool ReplaceNext()
        {
            return ReplaceNext(
                _finder.ReplacementText);
        }

        /// <summary>Replaces next.</summary>
        /// <param name="replacementText">The replacement text value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool ReplaceNext(string replacementText)
        {
            EnsurePlainText();

            _finder.ReplacementText = replacementText;

            TextEditorFindResult result;

            _finder.ReplaceNext(
                _text,
                _selectionStart,
                _selectionLength,
                out result);

            if (!result.Success)
            {
                return false;
            }

            ReplaceText(
                result.Index,
                result.Length,
                _finder.ReplacementText);

            if (_finder.SearchUp)
            {
                Select(result.Index, 0);
            }

            FindNext(false);

            return true;
        }

        /// <summary>Replaces all matches.</summary>
        /// <returns>The value of <c>ReplaceAllMatches( _finder.ReplacementText)</c>.</returns>
        public int ReplaceAllMatches()
        {
            return ReplaceAllMatches(
                _finder.ReplacementText);
        }

        /// <summary>Replaces all matches.</summary>
        /// <param name="replacementText">The replacement text value.</param>
        /// <returns>The value of <c>replacementCount</c>.</returns>
        public int ReplaceAllMatches(
            string replacementText)
        {
            EnsurePlainText();

            _finder.ReplacementText =
                replacementText;

            int replacementCount;

            string updatedText =
                _finder.ReplaceAll(
                    _text,
                    out replacementCount);

            if (replacementCount > 0)
            {
                SetText(updatedText);
            }

            return replacementCount;
        }

        /// <summary>Replaces all matches.</summary>
        /// <param name="findText">The find text value.</param>
        /// <param name="replacementText">The replacement text value.</param>
        /// <returns>The value of <c>ReplaceAllMatches( replacementText)</c>.</returns>
        public int ReplaceAllMatches(
            string findText,
            string replacementText)
        {
            FindText = findText;

            return ReplaceAllMatches(
                replacementText);
        }

        /// <summary>Executes find action.</summary>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="InvalidOperationException">An explicit check fails: Unsupported find action..</exception>
        public int ExecuteFindAction()
        {
            switch (_finder.RequestedAction)
            {
                case TextEditorFindAction.FindNext:

                    return FindNext().Success ? 1 : 0;

                case TextEditorFindAction.ReplaceNext:

                    return ReplaceNext() ? 1 : 0;

                case TextEditorFindAction.ReplaceAll:

                    return ReplaceAllMatches();

                case TextEditorFindAction.Cancel:

                    return 0;

                default:

                    throw new InvalidOperationException(
                        "Unsupported find action.");
            }
        }

        #endregion

        #region Encoding Detection

        /// <summary>Performs the detect text encoding operation.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <returns>The value of <c>DetectTextEncoding( File.ReadAllBytes(filePath))</c>.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: A file path is required..</exception>
        public static Encoding DetectTextEncoding(
            string filePath)
        {
            if (String.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException(
                    "A file path is required.",
                    "filePath");
            }

            return DetectTextEncoding(
                File.ReadAllBytes(filePath));
        }

        /// <summary>Performs the detect text encoding operation.</summary>
        /// <param name="data">The data bytes.</param>
        /// <returns>The value of <c>DetectTextEncoding( data, Encoding.GetEncoding(1252))</c>.</returns>
        public static Encoding DetectTextEncoding(
            byte[] data)
        {
            return DetectTextEncoding(
                data,
                Encoding.GetEncoding(1252));
        }

        /// <summary>Performs the detect text encoding operation.</summary>
        /// <param name="data">The data bytes.</param>
        /// <param name="fallbackEncoding">The fallback encoding value.</param>
        /// <returns>The resulting <c>Encoding</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: data; fallbackEncoding.</exception>
        public static Encoding DetectTextEncoding(
            byte[] data,
            Encoding fallbackEncoding)
        {
            if (data == null)
            {
                throw new ArgumentNullException("data");
            }

            if (fallbackEncoding == null)
            {
                throw new ArgumentNullException(
                    "fallbackEncoding");
            }

            if (data.Length >= 4)
            {
                if (data[0] == 0xFF &&
                    data[1] == 0xFE &&
                    data[2] == 0x00 &&
                    data[3] == 0x00)
                {
                    return new UTF32Encoding(
                        false, true, true);
                }

                if (data[0] == 0x00 &&
                    data[1] == 0x00 &&
                    data[2] == 0xFE &&
                    data[3] == 0xFF)
                {
                    return new UTF32Encoding(
                        true, true, true);
                }
            }

            if (data.Length >= 3 &&
                data[0] == 0xEF &&
                data[1] == 0xBB &&
                data[2] == 0xBF)
            {
                return new UTF8Encoding(true, true);
            }

            if (data.Length >= 2)
            {
                if (data[0] == 0xFF &&
                    data[1] == 0xFE)
                {
                    return new UnicodeEncoding(
                        false, true, true);
                }

                if (data[0] == 0xFE &&
                    data[1] == 0xFF)
                {
                    return new UnicodeEncoding(
                        true, true, true);
                }
            }

            UTF8Encoding utf8 =
                new UTF8Encoding(false, true);

            try
            {
                utf8.GetCharCount(data);

                return utf8;
            }
            catch (DecoderFallbackException)
            {
                return (Encoding)fallbackEncoding.Clone();
            }
        }

        /// <summary>Gets preamble length.</summary>
        /// <param name="data">The data bytes.</param>
        /// <param name="encoding">The encoding value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static int GetPreambleLength(
            byte[] data,
            Encoding encoding)
        {
            byte[] preamble = encoding.GetPreamble();

            if (preamble.Length > data.Length)
            {
                return 0;
            }

            for (int i = 0; i < preamble.Length; i++)
            {
                if (data[i] != preamble[i])
                {
                    return 0;
                }
            }

            return preamble.Length;
        }

        /// <summary>Sets encoding.</summary>
        /// <param name="codePage">The code page value.</param>
        public void SetEncoding(
            int codePage)
        {
            CurrentEncoding = Encoding.GetEncoding(
                codePage,
                EncoderFallback.ExceptionFallback,
                DecoderFallback.ExceptionFallback);
        }

        /// <summary>Sets utf8 encoding.</summary>
        /// <param name="includeBOM">The include bom value.</param>
        public void SetUTF8Encoding(bool includeBOM)
        {
            CurrentEncoding =
                new UTF8Encoding(includeBOM, true);
        }

        /// <summary>Sets ascii encoding.</summary>
        public void SetASCIIEncoding()
        {
            SetEncoding(20127);
        }

        /// <summary>Sets windows1252 encoding.</summary>
        public void SetWindows1252Encoding()
        {
            SetEncoding(1252);
        }

        /// <summary>Sets unicode encoding.</summary>
        /// <param name="bigEndian">The big endian value.</param>
        /// <param name="includeBOM">The include bom value.</param>
        public void SetUnicodeEncoding(
            bool bigEndian,
            bool includeBOM)
        {
            CurrentEncoding =
                new UnicodeEncoding(
                    bigEndian,
                    includeBOM,
                    true);
        }

        /// <summary>Evaluates the CanEncodeDocument predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool CanEncodeDocument()
        {
            Encoding encoding =
                (Encoding)_currentEncoding.Clone();

            encoding.EncoderFallback =
                EncoderFallback.ExceptionFallback;

            try
            {
                encoding.GetByteCount(_text);

                return true;
            }
            catch (EncoderFallbackException)
            {
                return false;
            }
        }

        #endregion

        #region Line Ending Management

        /// <summary>Normalizes line feeds.</summary>
        /// <param name="value">The value value.</param>
        /// <returns>The value of <c>(value ?? String.Empty) .Replace(&quot;&#92;r&#92;n&quot;, &quot;&#92;n&quot;) .Replace(&quot;&#92;r&quot;, &quot;&#92;n&quot;)</c>.</returns>
        public static string NormalizeLineFeeds(
            string value)
        {
            return (value ?? String.Empty)
                .Replace("\r\n", "\n")
                .Replace("\r", "\n");
        }

        /// <summary>Normalizes cr lf.</summary>
        /// <param name="value">The value value.</param>
        /// <returns>The value of <c>NormalizeLineFeeds(value) .Replace(&quot;&#92;n&quot;, &quot;&#92;r&#92;n&quot;)</c>.</returns>
        public static string NormalizeCrLf(
            string value)
        {
            return NormalizeLineFeeds(value)
                .Replace("\n", "\r\n");
        }

        /// <summary>Converts to windows line endings.</summary>
        public void ConvertToWindowsLineEndings()
        {
            EnsurePlainText();

            SetText(NormalizeCrLf(_text));
        }

        /// <summary>Converts to unix line endings.</summary>
        public void ConvertToUnixLineEndings()
        {
            EnsurePlainText();

            SetText(NormalizeLineFeeds(_text));
        }

        /// <summary>Converts to classic mac line endings.</summary>
        public void ConvertToClassicMacLineEndings()
        {
            EnsurePlainText();

            SetText(
                NormalizeLineFeeds(_text)
                .Replace("\n", "\r"));
        }

        #endregion

        #region Document Loading

        /// <summary>Initializes document.</summary>
        /// <param name="content">The content value.</param>
        /// <param name="filename">The file-system path used by this operation.</param>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="encoding">The encoding value.</param>
        /// <param name="rtfMode">The rtf mode value.</param>
        private void InitializeDocument(
            string content,
            string filename,
            string filePath,
            Encoding encoding,
            bool rtfMode)
        {
            bool previousDirty = IsDirty;

            _text = content ?? String.Empty;

            _filename = filename ?? String.Empty;
            _editingFilePath = filePath ?? String.Empty;

            _currentEncoding =
                (Encoding)encoding.Clone();

            _rtfMode = rtfMode;

            _selectionStart = 0;
            _selectionLength = 0;

            CaptureOriginalDocument();

            ClearHistory();

            RaiseEvent(DocumentLoaded);
            RaiseEvent(DocumentChanged);
            RaiseEvent(SelectionChanged);

            NotifyDirtyState(previousDirty);
        }

        /// <summary>Performs the new document operation.</summary>
        public void NewDocument()
        {
            NewDocument(
                "Untitled",
                String.Empty);
        }

        /// <summary>Performs the new document operation.</summary>
        /// <param name="filename">The file-system path used by this operation.</param>
        public void NewDocument(string filename)
        {
            NewDocument(
                filename,
                String.Empty);
        }

        /// <summary>Performs the new document operation.</summary>
        /// <param name="filename">The file-system path used by this operation.</param>
        /// <param name="initialText">The initial text value.</param>
        public void NewDocument(
            string filename,
            string initialText)
        {
            _isDirectEdit = false;

            InitializeDocument(
                initialText,
                filename,
                String.Empty,
                new UTF8Encoding(false, true),
                false);
        }

        /// <summary>Loads document from path.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <exception cref="ArgumentException">An explicit check fails: A file path is required..</exception>
        public void LoadDocumentFromPath(
            string filePath)
        {
            if (String.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException(
                    "A file path is required.",
                    "filePath");
            }

            string fullPath =
                Path.GetFullPath(filePath);

            byte[] data = File.ReadAllBytes(fullPath);

            Encoding encoding =
                DetectTextEncoding(data);

            int offset =
                GetPreambleLength(data, encoding);

            string content = encoding.GetString(
                data,
                offset,
                data.Length - offset);

            bool rtfMode = String.Equals(
                Path.GetExtension(fullPath),
                ".rtf",
                StringComparison.OrdinalIgnoreCase);

            InitializeDocument(
                content,
                Path.GetFileName(fullPath),
                fullPath,
                encoding,
                rtfMode);
        }

        /// <summary>Loads document from path.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="encoding">The encoding value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: encoding.</exception>
        public void LoadDocumentFromPath(
            string filePath,
            Encoding encoding)
        {
            if (encoding == null)
            {
                throw new ArgumentNullException(
                    "encoding");
            }

            string fullPath =
                Path.GetFullPath(filePath);

            byte[] data = File.ReadAllBytes(fullPath);

            int offset =
                GetPreambleLength(data, encoding);

            string content = encoding.GetString(
                data,
                offset,
                data.Length - offset);

            bool rtfMode = String.Equals(
                Path.GetExtension(fullPath),
                ".rtf",
                StringComparison.OrdinalIgnoreCase);

            InitializeDocument(
                content,
                Path.GetFileName(fullPath),
                fullPath,
                encoding,
                rtfMode);
        }

        /// <summary>Loads document.</summary>
        /// <param name="data">The data bytes.</param>
        /// <param name="filename">The file-system path used by this operation.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: data.</exception>
        public void LoadDocument(
            byte[] data,
            string filename)
        {
            if (data == null)
            {
                throw new ArgumentNullException("data");
            }

            Encoding encoding =
                DetectTextEncoding(data);

            int offset =
                GetPreambleLength(data, encoding);

            string content = encoding.GetString(
                data,
                offset,
                data.Length - offset);

            bool rtfMode = String.Equals(
                Path.GetExtension(filename),
                ".rtf",
                StringComparison.OrdinalIgnoreCase);

            InitializeDocument(
                content,
                filename,
                String.Empty,
                encoding,
                rtfMode);
        }

        /// <summary>Loads document.</summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="filename">The file-system path used by this operation.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: stream.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: The stream must be readable..</exception>
        public void LoadDocument(
            Stream stream,
            string filename)
        {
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
                stream.CopyTo(memory);

                LoadDocument(
                    memory.ToArray(),
                    filename);
            }
        }

        /// <summary>Loads text.</summary>
        /// <param name="text">The text value.</param>
        /// <param name="filename">The file-system path used by this operation.</param>
        public void LoadText(
            string text,
            string filename)
        {
            InitializeDocument(
                text,
                filename,
                String.Empty,
                new UTF8Encoding(false, true),
                false);
        }

        /// <summary>Loads rtf.</summary>
        /// <param name="rtf">The rtf value.</param>
        /// <param name="filename">The file-system path used by this operation.</param>
        /// <exception cref="ArgumentException">An explicit check fails: Invalid RTF document header..</exception>
        public void LoadRTF(
            string rtf,
            string filename)
        {
            if (String.IsNullOrWhiteSpace(rtf) ||
                !rtf.TrimStart().StartsWith(
                    @"{\rtf",
                    StringComparison.Ordinal))
            {
                throw new ArgumentException(
                    "Invalid RTF document header.",
                    "rtf");
            }

            InitializeDocument(
                rtf,
                filename,
                String.Empty,
                Encoding.GetEncoding(1252),
                true);
        }

        /// <summary>Reloads the current object.</summary>
        /// <exception cref="InvalidOperationException">An explicit check fails: No document path has been assigned..</exception>
        public void Reload()
        {
            if (!HasEditingPath)
            {
                throw new InvalidOperationException(
                    "No document path has been assigned.");
            }

            LoadDocumentFromPath(
                _editingFilePath);
        }

        #endregion

        #region Change Tracking

        /// <summary>Performs the capture original document operation.</summary>
        private void CaptureOriginalDocument()
        {
            _originalText = _text;
            _originalRtfMode = _rtfMode;

            _originalEncoding =
                (Encoding)_currentEncoding.Clone();
        }

        /// <summary>Performs the accept changes operation.</summary>
        public void AcceptChanges()
        {
            bool previousDirty = IsDirty;

            CaptureOriginalDocument();

            NotifyDirtyState(previousDirty);
        }

        /// <summary>Resets changes.</summary>
        public void ResetChanges()
        {
            bool previousDirty = IsDirty;

            _text = _originalText;

            _rtfMode = _originalRtfMode;

            _currentEncoding =
                (Encoding)_originalEncoding.Clone();

            _selectionStart = 0;
            _selectionLength = 0;

            ClearHistory();

            RaiseEvent(DocumentReset);

            NotifyDocumentChanged(previousDirty);
        }

        /// <summary>Cancels changes.</summary>
        public void CancelChanges()
        {
            ResetChanges();
        }

        #endregion

        #region Document Serialization

        /// <summary>Performs the to byte array operation.</summary>
        /// <returns>The value of <c>ToByteArray(false)</c>.</returns>
        public byte[] ToByteArray()
        {
            return ToByteArray(false);
        }

        /// <summary>Performs the to byte array operation.</summary>
        /// <param name="normalizeWindowsLineEndings">The normalize windows line endings value.</param>
        /// <returns>The value of <c>result</c>.</returns>
        public byte[] ToByteArray(
            bool normalizeWindowsLineEndings)
        {
            string content = _text;

            if (!_rtfMode &&
                normalizeWindowsLineEndings)
            {
                content = NormalizeCrLf(content);
            }

            Encoding encoding =
                (Encoding)_currentEncoding.Clone();

            encoding.EncoderFallback =
                EncoderFallback.ExceptionFallback;

            byte[] preamble = encoding.GetPreamble();

            byte[] contentBytes =
                encoding.GetBytes(content);

            byte[] result = new byte[
                checked(
                    preamble.Length +
                    contentBytes.Length)];

            Buffer.BlockCopy(
                preamble,
                0,
                result,
                0,
                preamble.Length);

            Buffer.BlockCopy(
                contentBytes,
                0,
                result,
                preamble.Length,
                contentBytes.Length);

            return result;
        }

        /// <summary>Writes document.</summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: stream.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: The stream must be writable..</exception>
        public void WriteDocument(Stream stream)
        {
            if (stream == null)
            {
                throw new ArgumentNullException(
                    "stream");
            }

            if (!stream.CanWrite)
            {
                throw new ArgumentException(
                    "The stream must be writable.",
                    "stream");
            }

            byte[] data = ToByteArray();

            stream.Write(
                data,
                0,
                data.Length);
        }

        #endregion

        #region Document Saving

        /// <summary>Saves document.</summary>
        /// <returns>The value of <c>Save()</c>.</returns>
        public bool SaveDocument()
        {
            return Save();
        }

        /// <summary>Saves the current object.</summary>
        /// <returns>The value of <c>Save( _editingFilePath, true)</c>.</returns>
        /// <exception cref="InvalidOperationException">An explicit check fails: No document path has been assigned..</exception>
        public bool Save()
        {
            if (!HasEditingPath)
            {
                throw new InvalidOperationException(
                    "No document path has been assigned.");
            }

            return Save(
                _editingFilePath,
                true);
        }

        /// <summary>Saves the current object.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <returns>The value of <c>Save(filePath, true)</c>.</returns>
        public bool Save(string filePath)
        {
            return Save(filePath, true);
        }

        /// <summary>Saves the current object.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="overwrite">Whether an existing output may be replaced.</param>
        /// <returns>The value of <c>true</c>.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: A file path is required..</exception>
        /// <exception cref="DirectoryNotFoundException">An explicit validation or operation check in this member fails.</exception>
        /// <exception cref="IOException">An explicit check fails: The destination file already exists..</exception>
        public bool Save(
            string filePath,
            bool overwrite)
        {
            if (String.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException(
                    "A file path is required.",
                    "filePath");
            }

            string fullPath =
                Path.GetFullPath(filePath);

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

            byte[] data = ToByteArray();

            string temporaryPath = Path.Combine(
                directory,
                Guid.NewGuid().ToString("N") + ".tmp");

            try
            {
                File.WriteAllBytes(
                    temporaryPath,
                    data);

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

            bool previousDirty = IsDirty;

            _editingFilePath = fullPath;

            _filename =
                Path.GetFileName(fullPath);

            CaptureOriginalDocument();

            RaiseEvent(DocumentSaved);

            NotifyDirtyState(previousDirty);

            return true;
        }

        /// <summary>Saves as.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <returns>The value of <c>Save(filePath, false)</c>.</returns>
        public bool SaveAs(string filePath)
        {
            return Save(filePath, false);
        }

        /// <summary>Saves as.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="overwrite">Whether an existing output may be replaced.</param>
        /// <returns>The value of <c>Save(filePath, overwrite)</c>.</returns>
        public bool SaveAs(
            string filePath,
            bool overwrite)
        {
            return Save(filePath, overwrite);
        }

        /// <summary>Saves to directory.</summary>
        /// <param name="directory">The directory value.</param>
        /// <param name="overwrite">Whether an existing output may be replaced. The default is false.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: A directory is required..</exception>
        /// <exception cref="InvalidOperationException">An explicit check fails: The document does not have a filename..</exception>
        public bool SaveToDirectory(
            string directory,
            bool overwrite = false)
        {
            if (String.IsNullOrWhiteSpace(directory))
            {
                throw new ArgumentException(
                    "A directory is required.",
                    "directory");
            }

            if (String.IsNullOrWhiteSpace(_filename))
            {
                throw new InvalidOperationException(
                    "The document does not have a filename.");
            }

            return Save(
                Path.Combine(
                    directory,
                    Path.GetFileName(_filename)),
                overwrite);
        }

        /// <summary>Attempts to save.</summary>
        /// <param name="error">Receives error when the operation returns; inspect the result before using this value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool TrySave(out string error)
        {
            try
            {
                bool result = Save();

                error = String.Empty;

                return result;
            }
            catch (IOException exception)
            {
                error = exception.Message;

                return false;
            }
            catch (UnauthorizedAccessException exception)
            {
                error = exception.Message;

                return false;
            }
            catch (InvalidOperationException exception)
            {
                error = exception.Message;

                return false;
            }
            catch (EncoderFallbackException exception)
            {
                error = exception.Message;

                return false;
            }
        }

        #endregion

        #region GFF Section Navigation

        /// <summary>Performs the search for section operation.</summary>
        /// <param name="sectionName">The section name value.</param>
        /// <returns>The value of <c>FindFirst()</c>.</returns>
        public TextEditorFindResult SearchForSection(
            string sectionName)
        {
            EnsurePlainText();

            ConfigureFind(
                sectionName,
                false,
                false,
                false,
                false);

            return FindFirst();
        }

        /// <summary>Finds encounter list.</summary>
        /// <returns>The value of <c>SearchForSection(&quot;Encounter List&quot;)</c>.</returns>
        public TextEditorFindResult FindEncounterList()
        {
            return SearchForSection("Encounter List");
        }

        /// <summary>Finds placeable list.</summary>
        /// <returns>The value of <c>SearchForSection(&quot;Placeable List&quot;)</c>.</returns>
        public TextEditorFindResult FindPlaceableList()
        {
            return SearchForSection("Placeable List");
        }

        /// <summary>Finds camera list.</summary>
        /// <returns>The value of <c>SearchForSection(&quot;CameraList&quot;)</c>.</returns>
        public TextEditorFindResult FindCameraList()
        {
            return SearchForSection("CameraList");
        }

        /// <summary>Finds door list.</summary>
        /// <returns>The value of <c>SearchForSection(&quot;Door List&quot;)</c>.</returns>
        public TextEditorFindResult FindDoorList()
        {
            return SearchForSection("Door List");
        }

        /// <summary>Finds sound list.</summary>
        /// <returns>The value of <c>SearchForSection(&quot;SoundList&quot;)</c>.</returns>
        public TextEditorFindResult FindSoundList()
        {
            return SearchForSection("SoundList");
        }

        /// <summary>Finds trigger list.</summary>
        /// <returns>The value of <c>SearchForSection(&quot;TriggerList&quot;)</c>.</returns>
        public TextEditorFindResult FindTriggerList()
        {
            return SearchForSection("TriggerList");
        }

        /// <summary>Finds waypoint list.</summary>
        /// <returns>The value of <c>SearchForSection(&quot;WaypointList&quot;)</c>.</returns>
        public TextEditorFindResult FindWaypointList()
        {
            return SearchForSection("WaypointList");
        }

        /// <summary>Finds creature list.</summary>
        /// <returns>The value of <c>SearchForSection(&quot;Creature List&quot;)</c>.</returns>
        public TextEditorFindResult FindCreatureList()
        {
            return SearchForSection("Creature List");
        }

        /// <summary>Finds store list.</summary>
        /// <returns>The value of <c>SearchForSection(&quot;StoreList&quot;)</c>.</returns>
        public TextEditorFindResult FindStoreList()
        {
            return SearchForSection("StoreList");
        }

        /// <summary>Gets supported sections.</summary>
        /// <returns>The resulting <c>string[]</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static string[] GetSupportedSections()
        {
            return new string[]
            {
                "Encounter List",
                "Placeable List",
                "CameraList",
                "Door List",
                "SoundList",
                "TriggerList",
                "WaypointList",
                "Creature List",
                "StoreList"
            };
        }

        #endregion

        #region Script System Integration

        /// <summary>Configures script compiler.</summary>
        /// <param name="compiler">The compiler callback.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: compiler.</exception>
        public void ConfigureScriptCompiler(
            Func<string, int, string> compiler)
        {
            if (compiler == null)
            {
                throw new ArgumentNullException(
                    "compiler");
            }

            _scriptCompiler = compiler;
        }

        /// <summary>Removes script compiler.</summary>
        public void RemoveScriptCompiler()
        {
            _scriptCompiler = null;
        }

        /// <summary>Configures nw script path resolver.</summary>
        /// <param name="resolver">The resolver callback.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: resolver.</exception>
        public void ConfigureNWScriptPathResolver(
            Func<int, string> resolver)
        {
            if (resolver == null)
            {
                throw new ArgumentNullException(
                    "resolver");
            }

            _nwScriptPathResolver = resolver;
        }

        /// <summary>Removes nw script path resolver.</summary>
        public void RemoveNWScriptPathResolver()
        {
            _nwScriptPathResolver = null;
        }

        /// <summary>Configures script system.</summary>
        /// <param name="compiler">The compiler callback.</param>
        /// <param name="resolver">The resolver callback.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: compiler; resolver.</exception>
        public void ConfigureScriptSystem(
            Func<string, int, string> compiler,
            Func<int, string> resolver)
        {
            if (compiler == null)
            {
                throw new ArgumentNullException(
                    "compiler");
            }

            if (resolver == null)
            {
                throw new ArgumentNullException(
                    "resolver");
            }

            _scriptCompiler = compiler;

            _nwScriptPathResolver = resolver;
        }

        /// <summary>Sets kotor1 script target.</summary>
        public void SetKotor1ScriptTarget()
        {
            KotorVersionIndex = 0;
        }

        /// <summary>Sets kotor2 script target.</summary>
        public void SetKotor2ScriptTarget()
        {
            KotorVersionIndex = 1;
        }

        /// <summary>Performs the compile nss operation.</summary>
        /// <returns>The value of <c>LastCompilerOutput</c>.</returns>
        /// <exception cref="InvalidOperationException">An explicit check fails: No NSS compiler has been configured.; The script must be saved before compilation.; Only NSS source files can be compiled..</exception>
        public string CompileNSS()
        {
            EnsurePlainText();

            EnsureScriptTarget();

            if (_scriptCompiler == null)
            {
                throw new InvalidOperationException(
                    "No NSS compiler has been configured.");
            }

            if (!HasEditingPath)
            {
                throw new InvalidOperationException(
                    "The script must be saved before compilation.");
            }

            if (!IsNSSFile)
            {
                throw new InvalidOperationException(
                    "Only NSS source files can be compiled.");
            }

            if (IsDirty || !EditingFileExists)
            {
                Save();
            }

            LastCompilerOutput = String.Empty;

            RaiseEvent(ScriptCompilationStarted);

            LastCompilerOutput = _scriptCompiler(
                _editingFilePath,
                _kotorVersionIndex) ?? String.Empty;

            RaiseEvent(ScriptCompilationCompleted);

            return LastCompilerOutput;
        }

        /// <summary>Performs the compile nss operation.</summary>
        /// <param name="sourcePath">The source path value.</param>
        /// <returns>The value of <c>CompileNSS()</c>.</returns>
        public string CompileNSS(string sourcePath)
        {
            Save(sourcePath, true);

            return CompileNSS();
        }

        #endregion

        #region NWScript Loading

        /// <summary>Gets nw script path.</summary>
        /// <returns>The value of <c>path</c>.</returns>
        /// <exception cref="InvalidOperationException">An explicit check fails: No NWScript path resolver has been configured.; The NWScript path resolver returned no path..</exception>
        /// <exception cref="FileNotFoundException">An explicit check fails: The NWScript definition file was not found..</exception>
        public string GetNWScriptPath()
        {
            EnsureScriptTarget();

            if (_nwScriptPathResolver == null)
            {
                throw new InvalidOperationException(
                    "No NWScript path resolver has been configured.");
            }

            string path = _nwScriptPathResolver(
                _kotorVersionIndex);

            if (String.IsNullOrWhiteSpace(path))
            {
                throw new InvalidOperationException(
                    "The NWScript path resolver returned no path.");
            }

            path = Path.GetFullPath(path);

            if (!File.Exists(path))
            {
                throw new FileNotFoundException(
                    "The NWScript definition file was not found.",
                    path);
            }

            return path;
        }

        /// <summary>Performs the prepare for script editing operation.</summary>
        public void PrepareForScriptEditing()
        {
            EnsurePlainText();

            EnsureScriptTarget();

            LoadNWScript(_kotorVersionIndex);
        }

        /// <summary>Loads nw script.</summary>
        /// <param name="index">The index value.</param>
        public void LoadNWScript(int index)
        {
            KotorVersionIndex = index;

            LoadNWScriptFromPath(
                GetNWScriptPath());
        }

        /// <summary>Loads nw script from path.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        public void LoadNWScriptFromPath(
            string filePath)
        {
            byte[] data = File.ReadAllBytes(filePath);

            Encoding encoding =
                DetectTextEncoding(data);

            int offset =
                GetPreambleLength(data, encoding);

            string source = encoding.GetString(
                data,
                offset,
                data.Length - offset);

            LoadNWScriptSource(source);
        }

        /// <summary>Clears script functions.</summary>
        public void ClearScriptFunctions()
        {
            _functions.Clear();

            RaiseEvent(ScriptFunctionsLoaded);
        }

        #endregion

        #region NWScript Declaration Parsing

        /// <summary>Evaluates the IsIdentifierCharacter predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="character">The character value.</param>
        /// <returns>The value of <c>Char.IsLetterOrDigit(character) || character == '_'</c>.</returns>
        private static bool IsIdentifierCharacter(
            char character)
        {
            return Char.IsLetterOrDigit(character) ||
                character == '_';
        }

        /// <summary>Attempts to get function name.</summary>
        /// <param name="declaration">The declaration value.</param>
        /// <param name="functionName">Receives function name when the operation returns; inspect the result before using this value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static bool TryGetFunctionName(
            string declaration,
            out string functionName)
        {
            functionName = String.Empty;

            if (String.IsNullOrWhiteSpace(declaration))
            {
                return false;
            }

            declaration = declaration.Trim();

            if (!declaration.EndsWith(
                ";",
                StringComparison.Ordinal))
            {
                return false;
            }

            int openBracket =
                declaration.IndexOf('(');

            int closeBracket =
                declaration.LastIndexOf(')');

            if (openBracket <= 0 ||
                closeBracket <= openBracket)
            {
                return false;
            }

            if (declaration.Substring(
                closeBracket + 1).Trim() != ";")
            {
                return false;
            }

            string prefix = declaration.Substring(
                0,
                openBracket).Trim();

            if (prefix.IndexOf('=') >= 0 ||
                prefix.IndexOf('{') >= 0 ||
                prefix.IndexOf('}') >= 0)
            {
                return false;
            }

            int endIndex = prefix.Length - 1;
            int startIndex = endIndex;

            while (startIndex >= 0 &&
                IsIdentifierCharacter(prefix[startIndex]))
            {
                startIndex--;
            }

            if (startIndex < 0)
            {
                return false;
            }

            string returnType = prefix.Substring(
                0,
                startIndex + 1).Trim();

            if (returnType.Length == 0)
            {
                return false;
            }

            string candidate = prefix.Substring(
                startIndex + 1);

            if (candidate.Length == 0 ||
                (!Char.IsLetter(candidate[0]) &&
                candidate[0] != '_'))
            {
                return false;
            }

            switch (candidate)
            {
                case "if":
                case "while":
                case "for":
                case "switch":
                case "return":
                    return false;
            }

            functionName = candidate;

            return true;
        }

        /// <summary>Loads nw script source.</summary>
        /// <param name="source">The source value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: source.</exception>
        public void LoadNWScriptSource(string source)
        {
            if (source == null)
            {
                throw new ArgumentNullException(
                    "source");
            }

            List<func> parsedFunctions =
                new List<func>();

            StringBuilder comments =
                new StringBuilder();

            StringBuilder declaration =
                new StringBuilder();

            bool insideBlockComment = false;
            bool insideString = false;
            bool insideCharacter = false;
            bool escaped = false;

            int braceDepth = 0;
            int parenthesisDepth = 0;

            string[] lines =
                NormalizeLineFeeds(source).Split('\n');

            foreach (string sourceLine in lines)
            {
                string line = sourceLine.Trim();

                if (!insideBlockComment &&
                    braceDepth == 0 &&
                    declaration.Length == 0 &&
                    line.StartsWith(
                        "#",
                        StringComparison.Ordinal))
                {
                    comments.Length = 0;

                    continue;
                }

                for (int i = 0; i < line.Length; i++)
                {
                    char character = line[i];

                    char next = i + 1 < line.Length
                        ? line[i + 1]
                        : '\0';

                    if (insideBlockComment)
                    {
                        if (character == '*' &&
                            next == '/')
                        {
                            insideBlockComment = false;

                            i++;

                            if (braceDepth == 0)
                            {
                                comments.AppendLine();
                            }
                        }
                        else if (braceDepth == 0)
                        {
                            comments.Append(character);
                        }

                        continue;
                    }

                    if (insideString || insideCharacter)
                    {
                        if (braceDepth == 0)
                        {
                            declaration.Append(character);
                        }

                        if (escaped)
                        {
                            escaped = false;
                        }
                        else if (character == '\\')
                        {
                            escaped = true;
                        }
                        else if (insideString &&
                            character == '"')
                        {
                            insideString = false;
                        }
                        else if (insideCharacter &&
                            character == '\'')
                        {
                            insideCharacter = false;
                        }

                        continue;
                    }

                    if (character == '/' &&
                        next == '/')
                    {
                        if (braceDepth == 0)
                        {
                            comments.AppendLine(
                                line.Substring(i));
                        }

                        break;
                    }

                    if (character == '/' &&
                        next == '*')
                    {
                        insideBlockComment = true;

                        i++;

                        continue;
                    }

                    if (character == '"')
                    {
                        insideString = true;
                    }
                    else if (character == '\'')
                    {
                        insideCharacter = true;
                    }

                    if (character == '{' &&
                        !insideString &&
                        !insideCharacter)
                    {
                        braceDepth++;

                        declaration.Length = 0;
                        comments.Length = 0;

                        parenthesisDepth = 0;

                        continue;
                    }

                    if (character == '}' &&
                        !insideString &&
                        !insideCharacter)
                    {
                        braceDepth =
                            Math.Max(0, braceDepth - 1);

                        continue;
                    }

                    if (braceDepth > 0)
                    {
                        continue;
                    }

                    if (declaration.Length == 0 &&
                        Char.IsWhiteSpace(character))
                    {
                        continue;
                    }

                    declaration.Append(character);

                    if (insideString ||
                        insideCharacter)
                    {
                        continue;
                    }

                    if (character == '(')
                    {
                        parenthesisDepth++;
                    }
                    else if (character == ')')
                    {
                        parenthesisDepth =
                            Math.Max(
                                0,
                                parenthesisDepth - 1);
                    }

                    if (character == ';' &&
                        parenthesisDepth == 0)
                    {
                        string functionDeclaration =
                            declaration.ToString().Trim();

                        string functionName;

                        if (TryGetFunctionName(
                            functionDeclaration,
                            out functionName))
                        {
                            func function = new func();

                            function.name = functionName;

                            function.decl =
                                functionDeclaration;

                            function.comment =
                                comments.ToString().Trim();

                            parsedFunctions.Add(function);
                        }

                        declaration.Length = 0;
                        comments.Length = 0;
                    }
                }

                if (declaration.Length > 0)
                {
                    declaration.Append(' ');
                }

                if (insideBlockComment)
                {
                    comments.AppendLine();
                }
            }

            parsedFunctions.Sort(
                delegate(func first, func second)
                {
                    return String.Compare(
                        first.name,
                        second.name,
                        StringComparison.OrdinalIgnoreCase);
                });

            _functions.Clear();

            _functions.AddRange(parsedFunctions);

            RaiseEvent(ScriptFunctionsLoaded);
        }

        #endregion

        #region Script Function Browser

        /// <summary>Gets functions.</summary>
        /// <returns>The value of <c>_functions.ToArray()</c>.</returns>
        public func[] GetFunctions()
        {
            return _functions.ToArray();
        }

        /// <summary>Performs the filter functions operation.</summary>
        /// <param name="filterText">The filter text value.</param>
        /// <returns>The value of <c>results.ToArray()</c>.</returns>
        public func[] FilterFunctions(string filterText)
        {
            filterText =
                (filterText ?? String.Empty).Trim();

            List<func> results =
                new List<func>();

            foreach (func function in _functions)
            {
                if (filterText.Length == 0 ||
                    function.name.IndexOf(
                        filterText,
                        StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    results.Add(function);
                }
            }

            return results.ToArray();
        }

        /// <summary>Gets function names.</summary>
        /// <returns>The value of <c>GetFunctionNames(String.Empty)</c>.</returns>
        public string[] GetFunctionNames()
        {
            return GetFunctionNames(String.Empty);
        }

        /// <summary>Gets function names.</summary>
        /// <param name="filterText">The filter text value.</param>
        /// <returns>The value of <c>names</c>.</returns>
        public string[] GetFunctionNames(
            string filterText)
        {
            func[] functions =
                FilterFunctions(filterText);

            string[] names =
                new string[functions.Length];

            for (int i = 0; i < functions.Length; i++)
            {
                names[i] = functions[i].name;
            }

            return names;
        }

        /// <summary>Attempts to get function.</summary>
        /// <param name="functionName">The function name value.</param>
        /// <param name="result">Receives result when the operation returns; inspect the result before using this value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool TryGetFunction(
            string functionName,
            out func result)
        {
            foreach (func function in _functions)
            {
                if (String.Equals(
                    function.name,
                    functionName,
                    StringComparison.OrdinalIgnoreCase))
                {
                    result = function;

                    return true;
                }
            }

            result = new func();

            return false;
        }

        /// <summary>Gets function.</summary>
        /// <param name="functionName">The function name value.</param>
        /// <returns>The value of <c>result</c>.</returns>
        /// <exception cref="KeyNotFoundException">An explicit validation or operation check in this member fails.</exception>
        public func GetFunction(string functionName)
        {
            func result;

            if (!TryGetFunction(
                functionName,
                out result))
            {
                throw new KeyNotFoundException(
                    "NWScript function not found: " +
                    functionName);
            }

            return result;
        }

        /// <summary>Evaluates the ContainsFunction predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="functionName">The function name value.</param>
        /// <returns>The value of <c>TryGetFunction( functionName, out result)</c>.</returns>
        public bool ContainsFunction(
            string functionName)
        {
            func result;

            return TryGetFunction(
                functionName,
                out result);
        }

        /// <summary>Gets function declaration.</summary>
        /// <param name="functionName">The function name value.</param>
        /// <returns>The value of <c>GetFunction(functionName).decl</c>.</returns>
        public string GetFunctionDeclaration(
            string functionName)
        {
            return GetFunction(functionName).decl;
        }

        /// <summary>Gets function comment.</summary>
        /// <param name="functionName">The function name value.</param>
        /// <returns>The value of <c>GetFunction(functionName).comment</c>.</returns>
        public string GetFunctionComment(
            string functionName)
        {
            return GetFunction(functionName).comment;
        }

        /// <summary>Gets function definition.</summary>
        /// <param name="functionName">The function name value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public string GetFunctionDefinition(
            string functionName)
        {
            func function =
                GetFunction(functionName);

            if (String.IsNullOrEmpty(function.comment))
            {
                return function.decl;
            }

            return function.comment +
                Environment.NewLine +
                function.decl;
        }

        /// <summary>Inserts function.</summary>
        /// <param name="functionName">The function name value.</param>
        /// <param name="insertFullDeclaration">The insert full declaration value. The default is false.</param>
        public void InsertFunction(
            string functionName,
            bool insertFullDeclaration = false)
        {
            EnsurePlainText();

            func function =
                GetFunction(functionName);

            string insertionText =
                insertFullDeclaration
                ? function.decl
                : function.name + "(";

            ReplaceSelection(insertionText);
        }

        /// <summary>Gets selected function definition.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public string GetSelectedFunctionDefinition()
        {
            EnsurePlainText();

            if (!HasSelection)
            {
                return String.Empty;
            }

            func function;

            if (!TryGetFunction(
                SelectedText.Trim(),
                out function))
            {
                return String.Empty;
            }

            return GetFunctionDefinition(
                function.name);
        }

        /// <summary>Performs the filter functions from selection operation.</summary>
        /// <returns>The value of <c>FilterFunctions( SelectedText)</c>.</returns>
        public func[] FilterFunctionsFromSelection()
        {
            EnsurePlainText();

            return FilterFunctions(
                SelectedText);
        }

        #endregion

        #region Document Pagination

        /// <summary>Gets document pages.</summary>
        /// <param name="linesPerPage">The lines per page value.</param>
        /// <returns>The value of <c>pages.ToArray()</c>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: linesPerPage.</exception>
        public string[] GetDocumentPages(
            int linesPerPage)
        {
            EnsurePlainText();

            if (linesPerPage < 1)
            {
                throw new ArgumentOutOfRangeException(
                    "linesPerPage");
            }

            string[] lines = GetLines();

            List<string> pages =
                new List<string>();

            for (int i = 0; i < lines.Length; )
            {
                int count = Math.Min(
                    linesPerPage,
                    lines.Length - i);

                pages.Add(
                    String.Join(
                        Environment.NewLine,
                        lines,
                        i,
                        count));

                i += count;
            }

            return pages.ToArray();
        }

        /// <summary>Gets page count.</summary>
        /// <param name="linesPerPage">The lines per page value.</param>
        /// <returns>The value of <c>(int)Math.Ceiling( (double)LineCount / linesPerPage)</c>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: linesPerPage.</exception>
        public int GetPageCount(int linesPerPage)
        {
            if (linesPerPage < 1)
            {
                throw new ArgumentOutOfRangeException(
                    "linesPerPage");
            }

            return (int)Math.Ceiling(
                (double)LineCount /
                linesPerPage);
        }

        #endregion

        #region Information

        /// <summary>Gets editor title.</summary>
        /// <returns>The value of <c>&quot;Text Editor - &quot; + displayName + (IsDirty ? &quot; *&quot; : String.Empty)</c>.</returns>
        public string GetEditorTitle()
        {
            string displayName =
                String.IsNullOrEmpty(_filename)
                ? "Untitled"
                : _filename;

            return "Text Editor - " +
                displayName +
                (IsDirty ? " *" : String.Empty);
        }

        /// <summary>Gets position information.</summary>
        /// <returns>The value of <c>String.Format( &quot;Ln {0}, Col {1}&quot;, CurrentLine, CurrentColumn)</c>.</returns>
        public string GetPositionInformation()
        {
            return String.Format(
                "Ln {0}, Col {1}",
                CurrentLine,
                CurrentColumn);
        }

        /// <summary>Gets selection information.</summary>
        /// <returns>The value of <c>String.Format( &quot;Selection: {0}, Length: {1}&quot;, SelectionStart, SelectionLength)</c>.</returns>
        public string GetSelectionInformation()
        {
            return String.Format(
                "Selection: {0}, Length: {1}",
                SelectionStart,
                SelectionLength);
        }

        /// <summary>Gets document statistics.</summary>
        /// <returns>The value of <c>builder.ToString()</c>.</returns>
        public string GetDocumentStatistics()
        {
            StringBuilder builder =
                new StringBuilder();

            builder.AppendLine(
                "Characters: " + CharacterCount);

            builder.AppendLine(
                "Words: " + WordCount);

            builder.AppendLine(
                "Lines: " + LineCount);

            builder.AppendLine(
                "Bytes: " + ByteCount);

            builder.AppendLine(
                "Selected characters: " +
                SelectionLength);

            return builder.ToString();
        }

        /// <summary>Gets status.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public string GetStatus()
        {
            return String.Format(
                "{0} | {1} | Ln {2}, Col {3} | " +
                "Sel {4} | Chars {5} | {6} | Script: {7}",
                String.IsNullOrEmpty(_filename)
                    ? "Untitled"
                    : _filename,
                _rtfMode ? "RTF mode" : "Plain Text",
                CurrentLine,
                CurrentColumn,
                SelectionLength,
                CharacterCount,
                IsDirty ? "Dirty" : "Saved",
                GameName);
        }

        /// <summary>Gets script information.</summary>
        /// <returns>The value of <c>builder.ToString()</c>.</returns>
        public string GetScriptInformation()
        {
            StringBuilder builder =
                new StringBuilder();

            builder.AppendLine(
                "Script target: " + GameName);

            builder.AppendLine(
                "NSS source: " + IsNSSFile);

            builder.AppendLine(
                "Compiler configured: " +
                HasScriptCompiler);

            builder.AppendLine(
                "NWScript resolver configured: " +
                HasNWScriptPathResolver);

            builder.AppendLine(
                "Loaded functions: " + FunctionCount);

            builder.AppendLine(
                "Compiled output: " +
                CompiledScriptPath);

            return builder.ToString();
        }

        /// <summary>Gets information.</summary>
        /// <returns>The value of <c>builder.ToString()</c>.</returns>
        public string GetInformation()
        {
            StringBuilder builder =
                new StringBuilder();

            builder.AppendLine(GetEditorTitle());

            builder.AppendLine(
                "Filename: " + Filename);

            builder.AppendLine(
                "Path: " + EditingFilePath);

            builder.AppendLine(
                "Encoding: " + EncodingName);

            builder.AppendLine(
                "Code page: " + EncodingCodePage);

            builder.AppendLine(
                "BOM: " + HasEncodingPreamble);

            builder.AppendLine(
                "Direct edit: " + DirectEdit);

            builder.AppendLine(
                "RTF mode: " + RTFMode);

            builder.AppendLine(
                "Dirty: " + IsDirty);

            builder.AppendLine(
                "Undo states: " + UndoCount);

            builder.AppendLine(
                "Redo states: " + RedoCount);

            builder.AppendLine(
                GetPositionInformation());

            builder.AppendLine();

            builder.Append(
                GetDocumentStatistics());

            builder.AppendLine();

            builder.Append(
                GetScriptInformation());

            return builder.ToString();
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
        /// <returns>The value of <c>_text</c>.</returns>
        public override string ToString()
        {
            return _text;
        }

        #endregion

        #region Supporting Structures

        /// <summary>Provides func functionality in the Odyssey.Classes.Systems.Editor.Text namespace.</summary>
        public struct func
        {
            /// <summary>Stores the comment.</summary>
            public string comment;
            /// <summary>Stores the decl.</summary>
            public string decl;
            /// <summary>Stores the name.</summary>
            public string name;

            /// <summary>Gets the name.</summary>
            public string Name
            {
                get { return name ?? String.Empty; }
            }

            /// <summary>Gets the declaration.</summary>
            public string Declaration
            {
                get { return decl ?? String.Empty; }
            }

            /// <summary>Gets the comment.</summary>
            public string Comment
            {
                get { return comment ?? String.Empty; }
            }

            /// <summary>Gets whether the valid condition holds. Detailed conditions are not yet documented.</summary>
            public bool IsValid
            {
                get
                {
                    return !String.IsNullOrEmpty(name) &&
                        !String.IsNullOrEmpty(decl);
                }
            }

            /// <summary>Returns the text representation of this object.</summary>
            /// <returns>The value of <c>Name</c>.</returns>
            public override string ToString()
            {
                return Name;
            }
        }

        #endregion
    }
}