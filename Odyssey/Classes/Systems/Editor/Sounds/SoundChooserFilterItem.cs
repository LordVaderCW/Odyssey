using System;

namespace Odyssey.Classes.Systems.Editor.Sounds
{
    public sealed class SoundChooserFilterItem
    {
        #region Constructors

        public SoundChooserFilterItem(
            string text,
            string filter)
        {
            Text = text ?? String.Empty;
            Filter = filter ?? String.Empty;
        }

        #endregion

        #region Properties

        public string Text { get; private set; }

        public string Filter { get; private set; }

        public bool IsAllFiles
        {
            get { return Filter.Length == 0; }
        }

        #endregion

        #region Filtering

        public bool Matches(string soundName)
        {
            if (String.IsNullOrEmpty(soundName))
            {
                return false;
            }

            return IsAllFiles ||
                soundName.StartsWith(
                    Filter,
                    StringComparison.OrdinalIgnoreCase);
        }

        public override string ToString()
        {
            return Text;
        }

        #endregion
    }
}