using System;
using System.IO;
using System.Text;
using System.Collections.Generic;

namespace Odyssey.Classes.Systems.Editor.Text
{
    public sealed class clsTextEditor
    {
        #region Constants

        public const int KotorVersion = 0;
        public const int Kotor2Version = 1;
        public const int UndefinedGameVersion = -1;
        public const int DefaultHistoryLimit = 100;

        #endregion

        #region Internal Document State

        private sealed class DocumentState
        {
            public string Content;
            public int SelectionStart;
            public int SelectionLength;
        }

        #endregion

        #region Backing Fields

        private string _text = String.Empty;
        private string _originalText = String.Empty;
        private string _filename = String.Empty;
        private string _editingFilePath = String.Empty;

        private bool _rtfMode;
        private bool _originalRtfMode;
        private bool _isDirectEdit;
        private bool _wordWrap;

        private int _kotorVersionIndex = -1;
        private int _selectionStart;
        private int _selectionLength;
        private int _historyLimit = DefaultHistoryLimit;

        private Encoding _currentEncoding;
        private Encoding _originalEncoding;

        private readonly clsTextEditorFind _finder;

        private readonly List<DocumentState> _undoHistory =
            new List<DocumentState>();

        private readonly List<DocumentState> _redoHistory =
            new List<DocumentState>();

        private readonly List<func> _functions =
            new List<func>();

        private Func<int, string> _nwScriptPathResolver;

        private Func<string, int, string> _scriptCompiler;

        #endregion

        #region Events

        public event EventHandler DocumentChanged;
        public event EventHandler DocumentLoaded;
        public event EventHandler DocumentSaved;
        public event EventHandler DocumentReset;
        public event EventHandler SelectionChanged;
        public event EventHandler DirtyStateChanged;
        public event EventHandler ScriptTargetChanged;
        public event EventHandler ScriptFunctionsLoaded;
        public event EventHandler ScriptCompilationStarted;
        public event EventHandler ScriptCompilationCompleted;

        #endregion

        #region Constructors

        public clsTextEditor()
        {
            _currentEncoding = new UTF8Encoding(false, true);
            _originalEncoding = _currentEncoding;

            _finder = new clsTextEditorFind();
        }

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

        public string Text
        {
            get { return _text; }
            set { SetText(value); }
        }

        public string OriginalText
        {
            get { return _originalText; }
        }

        public string Filename
        {
            get { return _filename; }
            set { _filename = value ?? String.Empty; }
        }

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

        public string EditingDirectory
        {
            get
            {
                return HasEditingPath
                    ? Path.GetDirectoryName(_editingFilePath)
                    : String.Empty;
            }
        }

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

        public bool HasDocument
        {
            get { return _text.Length > 0; }
        }

        public bool DirectEdit
        {
            get { return _isDirectEdit; }
            set { _isDirectEdit = value; }
        }

        public bool IsDirectEdit
        {
            get { return _isDirectEdit; }
            set { _isDirectEdit = value; }
        }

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

        public bool IsPlainText
        {
            get { return !_rtfMode; }
        }

        public bool WordWrap
        {
            get { return _wordWrap; }
            set { _wordWrap = value; }
        }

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

        public bool HasChanges
        {
            get { return IsDirty; }
        }

        public bool CanSave
        {
            get { return HasEditingPath; }
        }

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

        public string EncodingName
        {
            get { return _currentEncoding.EncodingName; }
        }

        public int EncodingCodePage
        {
            get { return _currentEncoding.CodePage; }
        }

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

        public bool IsKotor1
        {
            get { return _kotorVersionIndex == 0; }
        }

        public bool IsKotor2
        {
            get { return _kotorVersionIndex == 1; }
        }

        public bool HasScriptTarget
        {
            get
            {
                return IsKotor1 || IsKotor2;
            }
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

                return "Not Set";
            }
        }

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

        public int SelectionLength
        {
            get { return _selectionLength; }
            set { Select(_selectionStart, value); }
        }

        public int SelectionEnd
        {
            get
            {
                return _selectionStart +
                    _selectionLength;
            }
        }

        public bool HasSelection
        {
            get { return _selectionLength > 0; }
        }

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

        public int CaretPosition
        {
            get { return _selectionStart; }
            set { Select(value, 0); }
        }

        #endregion

        #region Document Statistics

        public int TextLength
        {
            get { return _text.Length; }
        }

        public int CharacterCount
        {
            get { return _text.Length; }
        }

        public int LineCount
        {
            get { return GetLines().Length; }
        }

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

        public int CurrentLine
        {
            get
            {
                return GetLineFromCharIndex(
                    _selectionStart) + 1;
            }
        }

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

        public string[] Lines
        {
            get { return GetLines(); }
        }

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

        public bool CanUndo
        {
            get { return _undoHistory.Count > 0; }
        }

        public bool CanRedo
        {
            get { return _redoHistory.Count > 0; }
        }

        public int UndoCount
        {
            get { return _undoHistory.Count; }
        }

        public int RedoCount
        {
            get { return _redoHistory.Count; }
        }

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

        public clsTextEditorFind Finder
        {
            get { return _finder; }
        }

        public string FindText
        {
            get { return _finder.FindText; }
            set { _finder.FindText = value; }
        }

        public string ReplacementText
        {
            get { return _finder.ReplacementText; }
            set { _finder.ReplacementText = value; }
        }

        public bool MatchCase
        {
            get { return _finder.MatchCase; }
            set { _finder.MatchCase = value; }
        }

        public bool MatchWholeWord
        {
            get { return _finder.MatchWholeWord; }
            set { _finder.MatchWholeWord = value; }
        }

        public bool SearchUp
        {
            get { return _finder.SearchUp; }
            set { _finder.SearchUp = value; }
        }

        public bool AllowSearchWrap
        {
            get { return _finder.AllowWrap; }
            set { _finder.AllowWrap = value; }
        }

        #endregion

        #region Script Properties

        public bool HasScriptCompiler
        {
            get { return _scriptCompiler != null; }
        }

        public bool HasNWScriptPathResolver
        {
            get { return _nwScriptPathResolver != null; }
        }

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

        public int FunctionCount
        {
            get { return _functions.Count; }
        }

        public bool HasScriptFunctions
        {
            get { return _functions.Count > 0; }
        }

        public IList<func> Functions
        {
            get { return _functions.AsReadOnly(); }
        }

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

        public string LastCompilerOutput
        {
            get;
            private set;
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

        private void NotifyDirtyState(bool previousDirty)
        {
            if (previousDirty != IsDirty)
            {
                RaiseEvent(DirtyStateChanged);
            }
        }

        private void NotifyDocumentChanged(
            bool previousDirty)
        {
            RaiseEvent(DocumentChanged);
            RaiseEvent(SelectionChanged);

            NotifyDirtyState(previousDirty);
        }

        #endregion

        #region Validation

        private void EnsurePlainText()
        {
            if (_rtfMode)
            {
                throw new InvalidOperationException(
                    "This operation requires a plain text document. " +
                    "RTF documents are stored as raw RTF data.");
            }
        }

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

        private void EnsureScriptTarget()
        {
            if (!HasScriptTarget)
            {
                throw new InvalidOperationException(
                    "A KotOR script target must be selected.");
            }
        }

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

        private DocumentState CaptureState()
        {
            DocumentState state = new DocumentState();

            state.Content = _text;
            state.SelectionStart = _selectionStart;
            state.SelectionLength = _selectionLength;

            return state;
        }

        private void RestoreState(DocumentState state)
        {
            _text = state.Content;

            _selectionStart = state.SelectionStart;
            _selectionLength = state.SelectionLength;
        }

        private void TrimHistory(
            List<DocumentState> history)
        {
            while (history.Count > _historyLimit)
            {
                history.RemoveAt(0);
            }
        }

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

        public void ClearHistory()
        {
            _undoHistory.Clear();
            _redoHistory.Clear();
        }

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

        public string GetRTF()
        {
            if (!_rtfMode)
            {
                throw new InvalidOperationException(
                    "The document is not in RTF mode.");
            }

            return _text;
        }

        public void Clear()
        {
            SetText(String.Empty);
        }

        public void AppendText(string value)
        {
            EnsurePlainText();

            InsertText(_text.Length, value);
        }

        public void AppendLine(string value)
        {
            AppendText(
                (value ?? String.Empty) +
                Environment.NewLine);
        }

        public void InsertText(
            int index,
            string value)
        {
            ReplaceText(index, 0, value);
        }

        public void InsertText(string value)
        {
            ReplaceSelection(value);
        }

        public void DeleteText(
            int index,
            int length)
        {
            ReplaceText(
                index,
                length,
                String.Empty);
        }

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

        public void ReplaceSelection(string replacement)
        {
            ReplaceText(
                _selectionStart,
                _selectionLength,
                replacement);
        }

        public void DeleteSelection()
        {
            ReplaceSelection(String.Empty);
        }

        public string CopySelection()
        {
            EnsurePlainText();

            return SelectedText;
        }

        public string CutSelection()
        {
            EnsurePlainText();

            string selectedText = SelectedText;

            DeleteSelection();

            return selectedText;
        }

        public void PasteText(string clipboardText)
        {
            ReplaceSelection(clipboardText);
        }

        #endregion

        #region Selection Management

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

        public void SelectAll()
        {
            Select(0, _text.Length);
        }

        public void DeselectAll()
        {
            Select(_selectionStart, 0);
        }

        public void MoveToStart()
        {
            Select(0, 0);
        }

        public void MoveToEnd()
        {
            Select(_text.Length, 0);
        }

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

        public string[] GetLines()
        {
            return NormalizeLineFeeds(_text).Split(
                new char[] { '\n' },
                StringSplitOptions.None);
        }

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

        public int GoToNextLine()
        {
            return GoToLine(
                CurrentLine + 1,
                CurrentColumn);
        }

        public int GoToPreviousLine()
        {
            return GoToLine(
                CurrentLine - 1,
                CurrentColumn);
        }

        #endregion

        #region Find Configuration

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

        public void ResetFind()
        {
            _finder.Reset();
        }

        #endregion

        #region Find Operations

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

        public TextEditorFindResult FindNext()
        {
            EnsurePlainText();

            return SelectMatch(
                _finder.FindNext(
                    _text,
                    _selectionStart,
                    _selectionLength));
        }

        public TextEditorFindResult FindNext(
            string findText)
        {
            FindText = findText;

            return FindNext();
        }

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

        public TextEditorFindResult FindAgain()
        {
            return FindNext();
        }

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

        public TextEditorFindResult FindFirst()
        {
            EnsurePlainText();

            return SelectMatch(
                _finder.FindFirst(_text));
        }

        public TextEditorFindResult FindLast()
        {
            EnsurePlainText();

            return SelectMatch(
                _finder.FindLast(_text));
        }

        public TextEditorFindResult SearchFromBoundary()
        {
            EnsurePlainText();

            return SelectMatch(
                _finder.FindFromBoundary(_text));
        }

        public TextEditorFindResult SearchFromStart()
        {
            return FindFirst();
        }

        public TextEditorFindResult SearchFromEnd()
        {
            return FindLast();
        }

        public TextEditorFindResult[] FindAll()
        {
            EnsurePlainText();

            return _finder.FindAll(_text);
        }

        public TextEditorFindResult[] FindAll(
            string findText)
        {
            FindText = findText;

            return FindAll();
        }

        public int CountMatches()
        {
            EnsurePlainText();

            return _finder.CountMatches(_text);
        }

        public bool ContainsText(string findText)
        {
            EnsurePlainText();

            clsTextEditorFind finder =
                _finder.Clone();

            finder.FindText = findText;

            return finder.ContainsMatch(_text);
        }

        public bool CurrentSelectionMatchesFind()
        {
            EnsurePlainText();

            return _finder.SelectionMatches(
                _text,
                _selectionStart,
                _selectionLength);
        }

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

        public bool ReplaceNext()
        {
            return ReplaceNext(
                _finder.ReplacementText);
        }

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

        public int ReplaceAllMatches()
        {
            return ReplaceAllMatches(
                _finder.ReplacementText);
        }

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

        public int ReplaceAllMatches(
            string findText,
            string replacementText)
        {
            FindText = findText;

            return ReplaceAllMatches(
                replacementText);
        }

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

        public static Encoding DetectTextEncoding(
            byte[] data)
        {
            return DetectTextEncoding(
                data,
                Encoding.GetEncoding(1252));
        }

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

        public void SetEncoding(
            int codePage)
        {
            CurrentEncoding = Encoding.GetEncoding(
                codePage,
                EncoderFallback.ExceptionFallback,
                DecoderFallback.ExceptionFallback);
        }

        public void SetUTF8Encoding(bool includeBOM)
        {
            CurrentEncoding =
                new UTF8Encoding(includeBOM, true);
        }

        public void SetASCIIEncoding()
        {
            SetEncoding(20127);
        }

        public void SetWindows1252Encoding()
        {
            SetEncoding(1252);
        }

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

        public static string NormalizeLineFeeds(
            string value)
        {
            return (value ?? String.Empty)
                .Replace("\r\n", "\n")
                .Replace("\r", "\n");
        }

        public static string NormalizeCrLf(
            string value)
        {
            return NormalizeLineFeeds(value)
                .Replace("\n", "\r\n");
        }

        public void ConvertToWindowsLineEndings()
        {
            EnsurePlainText();

            SetText(NormalizeCrLf(_text));
        }

        public void ConvertToUnixLineEndings()
        {
            EnsurePlainText();

            SetText(NormalizeLineFeeds(_text));
        }

        public void ConvertToClassicMacLineEndings()
        {
            EnsurePlainText();

            SetText(
                NormalizeLineFeeds(_text)
                .Replace("\n", "\r"));
        }

        #endregion

        #region Document Loading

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

        public void NewDocument()
        {
            NewDocument(
                "Untitled",
                String.Empty);
        }

        public void NewDocument(string filename)
        {
            NewDocument(
                filename,
                String.Empty);
        }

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

        private void CaptureOriginalDocument()
        {
            _originalText = _text;
            _originalRtfMode = _rtfMode;

            _originalEncoding =
                (Encoding)_currentEncoding.Clone();
        }

        public void AcceptChanges()
        {
            bool previousDirty = IsDirty;

            CaptureOriginalDocument();

            NotifyDirtyState(previousDirty);
        }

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

        public void CancelChanges()
        {
            ResetChanges();
        }

        #endregion

        #region Document Serialization

        public byte[] ToByteArray()
        {
            return ToByteArray(false);
        }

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

        public bool SaveDocument()
        {
            return Save();
        }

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

        public TextEditorFindResult FindEncounterList()
        {
            return SearchForSection("Encounter List");
        }

        public TextEditorFindResult FindPlaceableList()
        {
            return SearchForSection("Placeable List");
        }

        public TextEditorFindResult FindCameraList()
        {
            return SearchForSection("CameraList");
        }

        public TextEditorFindResult FindDoorList()
        {
            return SearchForSection("Door List");
        }

        public TextEditorFindResult FindSoundList()
        {
            return SearchForSection("SoundList");
        }

        public TextEditorFindResult FindTriggerList()
        {
            return SearchForSection("TriggerList");
        }

        public TextEditorFindResult FindWaypointList()
        {
            return SearchForSection("WaypointList");
        }

        public TextEditorFindResult FindCreatureList()
        {
            return SearchForSection("Creature List");
        }

        public TextEditorFindResult FindStoreList()
        {
            return SearchForSection("StoreList");
        }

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

        public void RemoveScriptCompiler()
        {
            _scriptCompiler = null;
        }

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

        public void RemoveNWScriptPathResolver()
        {
            _nwScriptPathResolver = null;
        }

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

        public void SetKotor1ScriptTarget()
        {
            KotorVersionIndex = 0;
        }

        public void SetKotor2ScriptTarget()
        {
            KotorVersionIndex = 1;
        }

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

        public string CompileNSS(string sourcePath)
        {
            Save(sourcePath, true);

            return CompileNSS();
        }

        #endregion

        #region NWScript Loading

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

        public void PrepareForScriptEditing()
        {
            EnsurePlainText();

            EnsureScriptTarget();

            LoadNWScript(_kotorVersionIndex);
        }

        public void LoadNWScript(int index)
        {
            KotorVersionIndex = index;

            LoadNWScriptFromPath(
                GetNWScriptPath());
        }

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

        public void ClearScriptFunctions()
        {
            _functions.Clear();

            RaiseEvent(ScriptFunctionsLoaded);
        }

        #endregion

        #region NWScript Declaration Parsing

        private static bool IsIdentifierCharacter(
            char character)
        {
            return Char.IsLetterOrDigit(character) ||
                character == '_';
        }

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

        public func[] GetFunctions()
        {
            return _functions.ToArray();
        }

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

        public string[] GetFunctionNames()
        {
            return GetFunctionNames(String.Empty);
        }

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

        public bool ContainsFunction(
            string functionName)
        {
            func result;

            return TryGetFunction(
                functionName,
                out result);
        }

        public string GetFunctionDeclaration(
            string functionName)
        {
            return GetFunction(functionName).decl;
        }

        public string GetFunctionComment(
            string functionName)
        {
            return GetFunction(functionName).comment;
        }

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

        public func[] FilterFunctionsFromSelection()
        {
            EnsurePlainText();

            return FilterFunctions(
                SelectedText);
        }

        #endregion

        #region Document Pagination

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

        public string GetPositionInformation()
        {
            return String.Format(
                "Ln {0}, Col {1}",
                CurrentLine,
                CurrentColumn);
        }

        public string GetSelectionInformation()
        {
            return String.Format(
                "Selection: {0}, Length: {1}",
                SelectionStart,
                SelectionLength);
        }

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

        public void ExportInformation(string filePath)
        {
            File.WriteAllText(
                filePath,
                GetInformation(),
                new UTF8Encoding(false));
        }

        public override string ToString()
        {
            return _text;
        }

        #endregion

        #region Supporting Structures

        public struct func
        {
            public string comment;
            public string decl;
            public string name;

            public string Name
            {
                get { return name ?? String.Empty; }
            }

            public string Declaration
            {
                get { return decl ?? String.Empty; }
            }

            public string Comment
            {
                get { return comment ?? String.Empty; }
            }

            public bool IsValid
            {
                get
                {
                    return !String.IsNullOrEmpty(name) &&
                        !String.IsNullOrEmpty(decl);
                }
            }

            public override string ToString()
            {
                return Name;
            }
        }

        #endregion
    }
}