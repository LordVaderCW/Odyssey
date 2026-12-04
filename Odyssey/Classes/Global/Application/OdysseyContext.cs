using System;
using Odyssey.Classes.Global.Settings;

namespace Odyssey.Classes.Global.Application
{
    public sealed class OdysseyContext
    {
        public OdysseyContext(Options settings)
        {
            if (settings == null)
            {
                throw new ArgumentNullException("settings");
            }

            Settings = settings;

            Kotor1 = new OdysseyGameContext(
                0,
                settings.KotorLocation(0));

            Kotor2 = new OdysseyGameContext(
                1,
                settings.KotorLocation(1));
        }

        public Options Settings
        {
            get;
            private set;
        }

        public OdysseyGameContext Kotor1
        {
            get;
            private set;
        }

        public OdysseyGameContext Kotor2
        {
            get;
            private set;
        }

        public OdysseyGameContext GetGame(int version)
        {
            if (version == 0)
            {
                return Kotor1;
            }

            if (version == 1)
            {
                return Kotor2;
            }

            throw new ArgumentOutOfRangeException("version");
        }
    }
}