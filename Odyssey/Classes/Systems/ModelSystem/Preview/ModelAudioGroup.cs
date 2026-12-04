using System;
using System.Collections.Generic;

namespace Odyssey.Classes.Systems.ModelSystem.Preview
{
    public sealed class ModelAudioGroup
    {
        private readonly List<ModelAudioEvent> _sounds;

        public string Name { get; private set; }

        public string ResRef { get; private set; }

        public bool Suggested { get; private set; }

        public bool IsSoundset { get; private set; }

        public ModelAudioGroup(
            string name,
            string resRef,
            bool suggested,
            bool isSoundset,
            IEnumerable<ModelAudioEvent> sounds)
        {
            Name = name ?? String.Empty;
            ResRef = resRef ?? String.Empty;

            Suggested = suggested;
            IsSoundset = isSoundset;

            _sounds = new List<ModelAudioEvent>();

            if (sounds != null)
            {
                _sounds.AddRange(sounds);
            }
        }

        public int SoundCount
        {
            get { return _sounds.Count; }
        }

        public bool HasSounds
        {
            get { return _sounds.Count > 0; }
        }

        public IList<ModelAudioEvent> Sounds
        {
            get { return _sounds.AsReadOnly(); }
        }

        public override string ToString()
        {
            return Name +
                (String.IsNullOrEmpty(ResRef)
                    ? String.Empty
                    : " [" + ResRef + "]") +
                (Suggested
                    ? " (model match)"
                    : String.Empty);
        }
    }
}