using System;

namespace Odyssey.Classes.Systems.ModelSystem.Preview
{
    public sealed class ModelAudioEvent
    {
        public string Label { get; private set; }

        public string ResRef { get; private set; }

        public ModelAudioEvent(
            string label,
            string resRef)
        {
            Label = label ?? String.Empty;
            ResRef = resRef ?? String.Empty;
        }

        public bool IsAvailable
        {
            get
            {
                return !String.IsNullOrEmpty(ResRef);
            }
        }

        public override string ToString()
        {
            return Label + " — " +
                (IsAvailable ? ResRef : "unavailable");
        }
    }
}