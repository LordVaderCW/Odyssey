using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Odyssey.Classes.Global.Application
{
    public sealed class OdysseyInitializationResult
    {
        internal OdysseyInitializationResult(
            OdysseyContext context)
        {
            HasKotor1 = context.Kotor1.IsAvailable;
            HasKotor2 = context.Kotor2.IsAvailable;
        }

        public bool HasKotor1
        {
            get;
            private set;
        }

        public bool HasKotor2
        {
            get;
            private set;
        }

        public bool HasAnyGame
        {
            get
            {
                return HasKotor1 || HasKotor2;
            }
        }
    }
}