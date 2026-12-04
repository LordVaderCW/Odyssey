using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


namespace Odyssey.Classes.Systems.ByteSystem
{
    /// <summary>
    /// Defines the presentation mode of binary resource data.
    /// </summary>
    public enum ByteDisplayMode
    {
        Hexdump = 0,
        Ansi = 1,
        ASCII = 2,
        UTF8 = 3,
        Unicode = 4,
        UnicodeBigEndian = 5,
        Binary = 6,
        Decimal = 7
    }
}