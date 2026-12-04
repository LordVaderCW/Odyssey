using System;

namespace Odyssey.Classes.Systems.Editor.Text
{
    public sealed class TextEditorFindResult
    {
        #region Constructors

        public TextEditorFindResult()
            : this(-1, 0, String.Empty, false)
        {
        }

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

        public int Index { get; private set; }

        public int Length { get; private set; }

        public string MatchedText { get; private set; }

        public bool Wrapped { get; private set; }

        public bool Success
        {
            get { return Index >= 0; }
        }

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