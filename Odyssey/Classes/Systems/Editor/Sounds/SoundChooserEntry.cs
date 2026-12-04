using System;
using System.IO;
using Odyssey.Classes.Systems.SoundSystem.Resources;

namespace Odyssey.Classes.Systems.Editor.Sounds
{
    public sealed class SoundChooserEntry
    {
        #region Constructors

        public SoundChooserEntry(
            string filename,
            SoundResourceSource source,
            object resourceData)
        {
            if (String.IsNullOrWhiteSpace(filename))
            {
                throw new ArgumentException(
                    "A sound filename is required.",
                    "filename");
            }

            Filename = Path.GetFileName(filename);

            if (!Filename.EndsWith(
                ".wav",
                StringComparison.OrdinalIgnoreCase))
            {
                Filename += ".wav";
            }

            ResRef =
                Path.GetFileNameWithoutExtension(Filename);

            Source = source;

            ResourceData = resourceData;
        }

        #endregion

        #region Properties

        public string Filename { get; private set; }

        public string ResRef { get; private set; }

        public SoundResourceSource Source
        {
            get;
            private set;
        }

        public object ResourceData
        {
            get;
            private set;
        }

        public bool IsArchived
        {
            get
            {
                return Source ==
                    SoundResourceSource.BIFF;
            }
        }

        public bool IsStreamed
        {
            get
            {
                return Source ==
                    SoundResourceSource.StreamSounds ||
                    Source ==
                    SoundResourceSource.StreamVoice ||
                    Source ==
                    SoundResourceSource.StreamWaves ||
                    Source ==
                    SoundResourceSource.StreamMusic;
            }
        }

        public bool IsValidResRef
        {
            get
            {
                return ResRef.Length > 0 &&
                    ResRef.Length <= 16;
            }
        }

        public string SourceName
        {
            get { return Source.ToString(); }
        }

        #endregion

        #region Information

        public string GetInformation()
        {
            return String.Format(
                "{0} | Source: {1}",
                Filename,
                SourceName);
        }

        public override string ToString()
        {
            return ResRef;
        }

        #endregion
    }
}