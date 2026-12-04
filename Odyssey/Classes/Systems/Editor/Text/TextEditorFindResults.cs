// Odyssey SDK: TextEditorFindResults.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;

namespace Odyssey.Classes.Systems.Editor.Text
{
    /// <summary>Provides text editor find result functionality in the Odyssey.Classes.Systems.Editor.Text namespace.</summary>
    public sealed class TextEditorFindResult
    {
        #region Constructors

        /// <summary>Initializes a new instance of <c>TextEditorFindResult</c>.</summary>
        public TextEditorFindResult()
            : this(-1, 0, String.Empty, false)
        {
        }

        /// <summary>Initializes a new instance of <c>TextEditorFindResult</c>.</summary>
        /// <param name="index">The index value.</param>
        /// <param name="length">The length value.</param>
        /// <param name="matchedText">The matched text value.</param>
        /// <param name="wrapped">The wrapped value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: index; length.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: An unsuccessful match cannot have a length..</exception>
        public TextEditorFindResult(
            int index,
            int length,
            string matchedText,
            bool wrapped)
        {
            if (index < -1)
            {
                throw new ArgumentOutOfRangeException(
                    "index");
            }

            if (length < 0)
            {
                throw new ArgumentOutOfRangeException(
                    "length");
            }

            if (index == -1 && length != 0)
            {
                throw new ArgumentException(
                    "An unsuccessful match cannot have a length.");
            }

            Index = index;
            Length = length;
            MatchedText = matchedText ?? String.Empty;
            Wrapped = wrapped;
        }

        #endregion

        #region Properties

        /// <summary>Gets the index.</summary>
        public int Index { get; private set; }

        /// <summary>Gets the length.</summary>
        public int Length { get; private set; }

        /// <summary>Gets the matched text.</summary>
        public string MatchedText { get; private set; }

        /// <summary>Gets the wrapped.</summary>
        public bool Wrapped { get; private set; }

        /// <summary>Gets the success.</summary>
        public bool Success
        {
            get { return Index >= 0; }
        }

        /// <summary>Gets the end index.</summary>
        public int EndIndex
        {
            get
            {
                return Success
                    ? checked(Index + Length)
                    : -1;
            }
        }

        #endregion

        #region Information

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public override string ToString()
        {
            if (!Success)
            {
                return "Text not found.";
            }

            return String.Format(
                "Match at index {0}, length {1}: {2}",
                Index,
                Length,
                MatchedText);
        }

        #endregion
    }
}