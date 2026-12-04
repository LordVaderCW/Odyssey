using System;
using System.Collections.Generic;
using System.Text;

namespace Odyssey.Classes.Systems.Editor.Text
{
    public sealed class clsTextEditorFind
    {
        #region Backing Fields

        private string _findText;
        private string _replacementText;

        #endregion

        #region Constructors

        public clsTextEditorFind()
        {
            Reset();
        }

        public clsTextEditorFind(string findText)
            : this()
        {
            FindText = findText;
        }

        public clsTextEditorFind(
            string findText,
            string replacementText,
            TextEditorFindOptions options)
            : this()
        {
            FindText = findText;
            ReplacementText = replacementText;
            Options = options;
        }

        #endregion

        #region Properties

        public TextEditorFindAction RequestedAction
        {
            get;
            set;
        }

        public TextEditorFindOptions Options
        {
            get;
            set;
        }

        public string FindText
        {
            get { return _findText; }
            set { _findText = value ?? String.Empty; }
        }

        public string ReplacementText
        {
            get { return _replacementText; }
            set
            {
                _replacementText = value ?? String.Empty;
            }
        }

        public bool MatchCase
        {
            get
            {
                return HasOption(
                    TextEditorFindOptions.MatchCase);
            }
            set
            {
                SetOption(
                    TextEditorFindOptions.MatchCase,
                    value);
            }
        }

        public bool MatchWholeWord
        {
            get
            {
                return HasOption(
                    TextEditorFindOptions.WholeWord);
            }
            set
            {
                SetOption(
                    TextEditorFindOptions.WholeWord,
                    value);
            }
        }

        public bool SearchUp
        {
            get
            {
                return HasOption(
                    TextEditorFindOptions.Reverse);
            }
            set
            {
                SetOption(
                    TextEditorFindOptions.Reverse,
                    value);
            }
        }

        public bool AllowWrap
        {
            get
            {
                return HasOption(
                    TextEditorFindOptions.WrapAround);
            }
            set
            {
                SetOption(
                    TextEditorFindOptions.WrapAround,
                    value);
            }
        }

        public bool HasSearchText
        {
            get
            {
                return !String.IsNullOrEmpty(_findText);
            }
        }

        public bool IsCancelled
        {
            get
            {
                return RequestedAction ==
                    TextEditorFindAction.Cancel;
            }
        }

        public StringComparison ComparisonMode
        {
            get
            {
                return MatchCase
                    ? StringComparison.Ordinal
                    : StringComparison.OrdinalIgnoreCase;
            }
        }

        #endregion

        #region Configuration

        public void Configure(
            string findText,
            string replacementText,
            bool matchCase,
            bool wholeWord,
            bool searchUp,
            bool allowWrap)
        {
            FindText = findText;
            ReplacementText = replacementText;

            Options = TextEditorFindOptions.None;

            MatchCase = matchCase;
            MatchWholeWord = wholeWord;
            SearchUp = searchUp;
            AllowWrap = allowWrap;
        }

        public bool HasOption(TextEditorFindOptions option)
        {
            return (Options & option) == option;
        }

        public void SetOption(
            TextEditorFindOptions option,
            bool enabled)
        {
            if (enabled)
            {
                Options |= option;
            }
            else
            {
                Options &= ~option;
            }
        }

        public void RequestFindNext()
        {
            RequestedAction =
                TextEditorFindAction.FindNext;
        }

        public void RequestReplaceNext()
        {
            RequestedAction =
                TextEditorFindAction.ReplaceNext;
        }

        public void RequestReplaceAll()
        {
            RequestedAction =
                TextEditorFindAction.ReplaceAll;
        }

        public void Cancel()
        {
            RequestedAction =
                TextEditorFindAction.Cancel;
        }

        public void Reset()
        {
            _findText = String.Empty;
            _replacementText = String.Empty;

            Options = TextEditorFindOptions.None;

            RequestedAction =
                TextEditorFindAction.Cancel;
        }

        #endregion

        #region Search Helpers

        public static bool IsWordCharacter(char character)
        {
            return Char.IsLetterOrDigit(character) ||
                character == '_';
        }

        public static bool IsWholeWord(
            string text,
            int index,
            int length)
        {
            if (text == null)
            {
                throw new ArgumentNullException("text");
            }

            ValidateSelection(text, index, length);

            int endIndex = index + length;

            if (index > 0 &&
                IsWordCharacter(text[index - 1]))
            {
                return false;
            }

            if (endIndex < text.Length &&
                IsWordCharacter(text[endIndex]))
            {
                return false;
            }

            return true;
        }

        private static void ValidateSelection(
            string text,
            int index,
            int length)
        {
            if (index < 0 || index > text.Length)
            {
                throw new ArgumentOutOfRangeException(
                    "index");
            }

            if (length < 0 ||
                length > text.Length - index)
            {
                throw new ArgumentOutOfRangeException(
                    "length");
            }
        }

        private bool IsValidMatch(
            string text,
            int index)
        {
            return !MatchWholeWord ||
                IsWholeWord(
                    text,
                    index,
                    _findText.Length);
        }

        private TextEditorFindResult CreateResult(
            string text,
            int index,
            bool wrapped)
        {
            if (index < 0)
            {
                return new TextEditorFindResult();
            }

            return new TextEditorFindResult(
                index,
                _findText.Length,
                text.Substring(
                    index,
                    _findText.Length),
                wrapped);
        }

        #endregion

        #region Internal Search Engine

        private int FindForward(
            string text,
            int startIndex,
            int endIndex)
        {
            if (!HasSearchText)
            {
                return -1;
            }

            int lastPossibleIndex =
                endIndex - _findText.Length;

            while (startIndex <= lastPossibleIndex)
            {
                int index = text.IndexOf(
                    _findText,
                    startIndex,
                    endIndex - startIndex,
                    ComparisonMode);

                if (index < 0)
                {
                    return -1;
                }

                if (IsValidMatch(text, index))
                {
                    return index;
                }

                startIndex = index + 1;
            }

            return -1;
        }

        private int FindBackward(
            string text,
            int startIndex,
            int endIndex)
        {
            if (!HasSearchText)
            {
                return -1;
            }

            int candidate =
                endIndex - _findText.Length;

            while (candidate >= startIndex)
            {
                if (String.Compare(
                    text,
                    candidate,
                    _findText,
                    0,
                    _findText.Length,
                    ComparisonMode) == 0)
                {
                    if (IsValidMatch(text, candidate))
                    {
                        return candidate;
                    }
                }

                candidate--;
            }

            return -1;
        }

        #endregion

        #region Find Operations

        public TextEditorFindResult FindNext(
            string text,
            int selectionStart,
            int selectionLength)
        {
            if (text == null)
            {
                throw new ArgumentNullException("text");
            }

            ValidateSelection(
                text,
                selectionStart,
                selectionLength);

            if (!HasSearchText)
            {
                return new TextEditorFindResult();
            }

            int index;

            if (SearchUp)
            {
                index = FindBackward(
                    text,
                    0,
                    selectionStart);
            }
            else
            {
                index = FindForward(
                    text,
                    selectionStart + selectionLength,
                    text.Length);
            }

            if (index >= 0)
            {
                return CreateResult(
                    text,
                    index,
                    false);
            }

            if (!AllowWrap)
            {
                return new TextEditorFindResult();
            }

            if (SearchUp)
            {
                index = FindBackward(
                    text,
                    0,
                    text.Length);
            }
            else
            {
                index = FindForward(
                    text,
                    0,
                    text.Length);
            }

            return CreateResult(
                text,
                index,
                index >= 0);
        }

        public TextEditorFindResult FindNext(
            string text,
            int startIndex)
        {
            return FindNext(
                text,
                startIndex,
                0);
        }

        public TextEditorFindResult FindFromBoundary(
            string text)
        {
            if (text == null)
            {
                throw new ArgumentNullException("text");
            }

            int index = SearchUp
                ? FindBackward(text, 0, text.Length)
                : FindForward(text, 0, text.Length);

            return CreateResult(text, index, false);
        }

        public TextEditorFindResult FindFirst(string text)
        {
            if (text == null)
            {
                throw new ArgumentNullException("text");
            }

            return CreateResult(
                text,
                FindForward(text, 0, text.Length),
                false);
        }

        public TextEditorFindResult FindLast(string text)
        {
            if (text == null)
            {
                throw new ArgumentNullException("text");
            }

            return CreateResult(
                text,
                FindBackward(text, 0, text.Length),
                false);
        }

        public TextEditorFindResult[] FindAll(string text)
        {
            if (text == null)
            {
                throw new ArgumentNullException("text");
            }

            List<TextEditorFindResult> results =
                new List<TextEditorFindResult>();

            if (!HasSearchText)
            {
                return results.ToArray();
            }

            int position = 0;

            while (position < text.Length)
            {
                int index = FindForward(
                    text,
                    position,
                    text.Length);

                if (index < 0)
                {
                    break;
                }

                results.Add(
                    CreateResult(text, index, false));

                position = index + _findText.Length;
            }

            return results.ToArray();
        }

        public int CountMatches(string text)
        {
            return FindAll(text).Length;
        }

        public bool ContainsMatch(string text)
        {
            return FindFirst(text).Success;
        }

        public bool SelectionMatches(
            string text,
            int selectionStart,
            int selectionLength)
        {
            if (text == null)
            {
                throw new ArgumentNullException("text");
            }

            ValidateSelection(
                text,
                selectionStart,
                selectionLength);

            if (!HasSearchText ||
                selectionLength != _findText.Length)
            {
                return false;
            }

            if (String.Compare(
                text,
                selectionStart,
                _findText,
                0,
                selectionLength,
                ComparisonMode) != 0)
            {
                return false;
            }

            return IsValidMatch(
                text,
                selectionStart);
        }

        #endregion

        #region Replacement Operations

        public string ReplaceNext(
            string text,
            int selectionStart,
            int selectionLength,
            out TextEditorFindResult replacedMatch)
        {
            if (text == null)
            {
                throw new ArgumentNullException("text");
            }

            ValidateSelection(
                text,
                selectionStart,
                selectionLength);

            if (SelectionMatches(
                text,
                selectionStart,
                selectionLength))
            {
                replacedMatch = CreateResult(
                    text,
                    selectionStart,
                    false);
            }
            else
            {
                replacedMatch = FindNext(
                    text,
                    selectionStart,
                    selectionLength);
            }

            if (!replacedMatch.Success)
            {
                return text;
            }

            return text.Remove(
                replacedMatch.Index,
                replacedMatch.Length)
                .Insert(
                    replacedMatch.Index,
                    _replacementText);
        }

        public string ReplaceAll(
            string text,
            out int replacementCount)
        {
            if (text == null)
            {
                throw new ArgumentNullException("text");
            }

            replacementCount = 0;

            if (!HasSearchText)
            {
                return text;
            }

            StringBuilder builder =
                new StringBuilder(text.Length);

            int position = 0;

            while (position < text.Length)
            {
                int index = FindForward(
                    text,
                    position,
                    text.Length);

                if (index < 0)
                {
                    break;
                }

                builder.Append(
                    text,
                    position,
                    index - position);

                builder.Append(_replacementText);

                position = index + _findText.Length;

                replacementCount++;
            }

            builder.Append(
                text,
                position,
                text.Length - position);

            return builder.ToString();
        }

        public string ReplaceAll(string text)
        {
            int replacementCount;

            return ReplaceAll(
                text,
                out replacementCount);
        }

        #endregion

        #region Information

        public clsTextEditorFind Clone()
        {
            clsTextEditorFind result =
                new clsTextEditorFind(
                    FindText,
                    ReplacementText,
                    Options);

            result.RequestedAction = RequestedAction;

            return result;
        }

        public string GetInformation()
        {
            StringBuilder builder =
                new StringBuilder();

            builder.AppendLine(
                "Find: " + FindText);

            builder.AppendLine(
                "Replace: " + ReplacementText);

            builder.AppendLine(
                "Match case: " + MatchCase);

            builder.AppendLine(
                "Whole word: " + MatchWholeWord);

            builder.AppendLine(
                "Search up: " + SearchUp);

            builder.AppendLine(
                "Wrap around: " + AllowWrap);

            builder.AppendLine(
                "Action: " + RequestedAction);

            return builder.ToString();
        }

        public override string ToString()
        {
            return GetInformation();
        }

        #endregion
    }
}