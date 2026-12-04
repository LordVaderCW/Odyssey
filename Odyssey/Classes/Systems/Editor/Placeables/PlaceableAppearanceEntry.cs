using System;

namespace Odyssey.Classes.Systems.Editor.Placeables
{
    public sealed class PlaceableAppearanceEntry
    {
        public PlaceableAppearanceEntry(int id, string label)
        {
            if (id < 0)
                throw new ArgumentOutOfRangeException("id");

            ID = id;
            Label = label ?? String.Empty;
        }

        public int ID { get; private set; }

        public string Label { get; private set; }

        public bool IsDefined
        {
            get
            {
                return !String.IsNullOrWhiteSpace(Label)
                    && Label != "****";
            }
        }

        public string DisplayName
        {
            get
            {
                return String.Format("{0} - {1}", ID, Label);
            }
        }

        public override string ToString()
        {
            return Label;
        }
    }
}