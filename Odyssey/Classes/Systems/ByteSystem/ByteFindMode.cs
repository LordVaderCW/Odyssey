using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Odyssey.Classes.Systems.ByteSystem
{
    /// <summary>
    /// Defines the encoding used when constructing
    /// a binary search pattern.
    /// </summary>
    public enum ByteFindMode
    {
        Hex = 0,
        ANSI = 1,
        ASCII = 2,
        UTF8 = 3,
        Unicode = 4,
        UnicodeBigEndian = 5,
        Binary = 6,
        Decimal = 7
    }
}