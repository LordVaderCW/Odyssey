using System;

namespace Odyssey.Classes.Systems.Resources.Search
{
    [Flags]
    public enum ReferenceSearchScope
    {
        None = 0,

        Templates = 1,
        RIMs = 2,
        Scripts = 4,
        AllBIFs = 8,

        Override = 16,
        Modules = 32,

        All = Templates |
              RIMs |
              Scripts |
              AllBIFs |
              Override |
              Modules
    }
}