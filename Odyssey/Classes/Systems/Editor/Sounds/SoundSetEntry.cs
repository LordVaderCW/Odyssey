using System;

namespace Odyssey.Classes.Systems.Editor.Sounds
{
    public sealed class SoundSetEntry
    {
        #region Constructors

        public SoundSetEntry(
            int index,
            int stringReference,
            string description,
            string soundResRef,
            double soundLength)
        {
            if (index < 0 || index >= 40)
            {
                throw new ArgumentOutOfRangeException("index");
            }

            Index = index;
            StringReference = stringReference;
            Description = description ?? String.Empty;
            SoundResRef = soundResRef ?? String.Empty;
            SoundLength = soundLength;
        }

        #endregion

        #region Properties

        public int Index { get; private set; }

        public int StringReference { get; private set; }

        public string Description { get; private set; }

        public string SoundResRef { get; private set; }

        public double SoundLength { get; private set; }

        public bool IsEmpty
        {
            get { return StringReference == -1; }
        }

        public bool IsAssigned
        {
            get { return StringReference >= 0; }
        }

        public bool HasDescription
        {
            get
            {
                return !String.IsNullOrEmpty(Description);
            }
        }

        public bool HasSound
        {
            get
            {
                return IsAssigned &&
                    !String.IsNullOrWhiteSpace(SoundResRef);
            }
        }

        public bool IsLegacyEditorSlot
        {
            get { return Index < 28; }
        }

        public string SoundFilename
        {
            get
            {
                if (!HasSound)
                {
                    return String.Empty;
                }

                return SoundResRef.EndsWith(
                    ".wav",
                    StringComparison.OrdinalIgnoreCase)
                    ? SoundResRef
                    : SoundResRef + ".wav";
            }
        }

        #endregion

        #region Information

        public override string ToString()
        {
            return String.Format(
                "[{0}] StrRef: {1} | Sound: {2} | {3}",
                Index,
                StringReference,
                SoundResRef,
                Description);
        }

        #endregion
    }
}