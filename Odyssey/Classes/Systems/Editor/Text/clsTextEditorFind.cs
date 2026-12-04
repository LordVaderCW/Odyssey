// Odyssey SDK: clsTextEditorFind.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Collections.Generic;
using System.Text;

namespace Odyssey.Classes.Systems.Editor.Text
{
    /// <summary>Provides text editor find functionality in the Odyssey.Classes.Systems.Editor.Text namespace.</summary>
    public sealed class clsTextEditorFind
    {
        #region Backing Fields

        /// <summary>Stores the find text.</summary>
        private string _findText;
        /// <summary>Stores the replacement text.</summary>
        private string _replacementText;

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>clsTextEditorFind</c>.</summary>
        public clsTextEditorFind()
        {
            Reset();
        }

        /// <summary>Initializes a new instance of <c>clsTextEditorFind</c>.</summary>
        /// <param name="findText">The find text value.</param>
        public clsTextEditorFind(string findText)
            : this()
        {
            FindText = findText;
        }

        /// <summary>Initializes a new instance of <c>clsTextEditorFind</c>.</summary>
        /// <param name="findText">The find text value.</param>
        /// <param name="replacementText">The replacement text value.</param>
        /// <param name="options">The options value.</param>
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

        /// <summary>Gets or sets the requested action.</summary>
        public TextEditorFindAction RequestedAction
        {
            get;
            set;
        }

        /// <summary>Gets or sets the options.</summary>
        public TextEditorFindOptions Options
        {
            get;
            set;
        }

        /// <summary>Gets or sets the find text.</summary>
        public string FindText
        {
            get { return _findText; }
            set { _findText = value ?? String.Empty; }
        }

        /// <summary>Gets or sets the replacement text.</summary>
        public string ReplacementText
        {
            get { return _replacementText; }
            set
            {
                _replacementText = value ?? String.Empty;
            }
        }

        /// <summary>Gets or sets the match case.</summary>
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

        /// <summary>Gets or sets the match whole word.</summary>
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

        /// <summary>Gets or sets the search up.</summary>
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

        /// <summary>Gets or sets the allow wrap.</summary>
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

        /// <summary>Gets whether this object has search text.</summary>
        public bool HasSearchText
        {
            get
            {
                return !String.IsNullOrEmpty(_findText);
            }
        }

        /// <summary>Gets whether the cancelled condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsCancelled
        {
            get
            {
                return RequestedAction ==
                    TextEditorFindAction.Cancel;
            }
        }

        /// <summary>Gets the comparison mode.</summary>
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

        /// <summary>Configures the current object.</summary>
        /// <param name="findText">The find text value.</param>
        /// <param name="replacementText">The replacement text value.</param>
        /// <param name="matchCase">The match case value.</param>
        /// <param name="wholeWord">The whole word value.</param>
        /// <param name="searchUp">The search up value.</param>
        /// <param name="allowWrap">The allow wrap value.</param>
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

        /// <summary>Evaluates the HasOption predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="option">The option value.</param>
        /// <returns>The value of <c>(Options &amp; option) == option</c>.</returns>
        public bool HasOption(TextEditorFindOptions option)
        {
            return (Options & option) == option;
        }

        /// <summary>Sets option.</summary>
        /// <param name="option">The option value.</param>
        /// <param name="enabled">The enabled value.</param>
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

        /// <summary>Performs the request find next operation.</summary>
        public void RequestFindNext()
        {
            RequestedAction =
                TextEditorFindAction.FindNext;
        }

        /// <summary>Performs the request replace next operation.</summary>
        public void RequestReplaceNext()
        {
            RequestedAction =
                TextEditorFindAction.ReplaceNext;
        }

        /// <summary>Performs the request replace all operation.</summary>
        public void RequestReplaceAll()
        {
            RequestedAction =
                TextEditorFindAction.ReplaceAll;
        }

        /// <summary>Cancels the current object.</summary>
        public void Cancel()
        {
            RequestedAction =
                TextEditorFindAction.Cancel;
        }

        /// <summary>Resets the current object.</summary>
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

        /// <summary>Evaluates the IsWordCharacter predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="character">The character value.</param>
        /// <returns>The value of <c>Char.IsLetterOrDigit(character) || character == '_'</c>.</returns>
        public static bool IsWordCharacter(char character)
        {
            return Char.IsLetterOrDigit(character) ||
                character == '_';
        }

        /// <summary>Evaluates the IsWholeWord predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="text">The text value.</param>
        /// <param name="index">The index value.</param>
        /// <param name="length">The length value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: text.</exception>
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

        /// <summary>Validates selection.</summary>
        /// <param name="text">The text value.</param>
        /// <param name="index">The index value.</param>
        /// <param name="length">The length value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: index; length.</exception>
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

        /// <summary>Evaluates the IsValidMatch predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="text">The text value.</param>
        /// <param name="index">The index value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Creates result.</summary>
        /// <param name="text">The text value.</param>
        /// <param name="index">The index value.</param>
        /// <param name="wrapped">The wrapped value.</param>
        /// <returns>The resulting <c>TextEditorFindResult</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Finds forward.</summary>
        /// <param name="text">The text value.</param>
        /// <param name="startIndex">The start index value.</param>
        /// <param name="endIndex">The end index value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Finds backward.</summary>
        /// <param name="text">The text value.</param>
        /// <param name="startIndex">The start index value.</param>
        /// <param name="endIndex">The end index value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Finds next.</summary>
        /// <param name="text">The text value.</param>
        /// <param name="selectionStart">The selection start value.</param>
        /// <param name="selectionLength">The selection length value.</param>
        /// <returns>The resulting <c>TextEditorFindResult</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: text.</exception>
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

        /// <summary>Finds next.</summary>
        /// <param name="text">The text value.</param>
        /// <param name="startIndex">The start index value.</param>
        /// <returns>The value of <c>FindNext( text, startIndex, 0)</c>.</returns>
        public TextEditorFindResult FindNext(
            string text,
            int startIndex)
        {
            return FindNext(
                text,
                startIndex,
                0);
        }

        /// <summary>Finds from boundary.</summary>
        /// <param name="text">The text value.</param>
        /// <returns>The value of <c>CreateResult(text, index, false)</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: text.</exception>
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

        /// <summary>Finds first.</summary>
        /// <param name="text">The text value.</param>
        /// <returns>The value of <c>CreateResult( text, FindForward(text, 0, text.Length), false)</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: text.</exception>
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

        /// <summary>Finds last.</summary>
        /// <param name="text">The text value.</param>
        /// <returns>The value of <c>CreateResult( text, FindBackward(text, 0, text.Length), false)</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: text.</exception>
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

        /// <summary>Finds all.</summary>
        /// <param name="text">The text value.</param>
        /// <returns>The resulting <c>TextEditorFindResult[]</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: text.</exception>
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

        /// <summary>Performs the count matches operation.</summary>
        /// <param name="text">The text value.</param>
        /// <returns>The value of <c>FindAll(text).Length</c>.</returns>
        public int CountMatches(string text)
        {
            return FindAll(text).Length;
        }

        /// <summary>Evaluates the ContainsMatch predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="text">The text value.</param>
        /// <returns>The value of <c>FindFirst(text).Success</c>.</returns>
        public bool ContainsMatch(string text)
        {
            return FindFirst(text).Success;
        }

        /// <summary>Performs the selection matches operation.</summary>
        /// <param name="text">The text value.</param>
        /// <param name="selectionStart">The selection start value.</param>
        /// <param name="selectionLength">The selection length value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: text.</exception>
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

        /// <summary>Replaces next.</summary>
        /// <param name="text">The text value.</param>
        /// <param name="selectionStart">The selection start value.</param>
        /// <param name="selectionLength">The selection length value.</param>
        /// <param name="replacedMatch">Receives replaced match when the operation returns; inspect the result before using this value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: text.</exception>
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

        /// <summary>Replaces all.</summary>
        /// <param name="text">The text value.</param>
        /// <param name="replacementCount">Receives replacement count when the operation returns; inspect the result before using this value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: text.</exception>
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

        /// <summary>Replaces all.</summary>
        /// <param name="text">The text value.</param>
        /// <returns>The value of <c>ReplaceAll( text, out replacementCount)</c>.</returns>
        public string ReplaceAll(string text)
        {
            int replacementCount;

            return ReplaceAll(
                text,
                out replacementCount);
        }

        #endregion

        #region Information

        /// <summary>Clones the current object.</summary>
        /// <returns>The value of <c>result</c>.</returns>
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

        /// <summary>Gets information.</summary>
        /// <returns>The value of <c>builder.ToString()</c>.</returns>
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

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The value of <c>GetInformation()</c>.</returns>
        public override string ToString()
        {
            return GetInformation();
        }

        #endregion
    }
}