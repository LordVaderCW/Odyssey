using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Odyssey.Classes.Systems.ByteSystem
{
    /// <summary>
    /// Defines the storage mechanism used to access binary data.
    /// </summary>
    public enum ByteStorageMode
    {
        Automatic = 0,
        Memory = 1,
        Stream = 2,
        MemoryMapped = 3
    }
}
