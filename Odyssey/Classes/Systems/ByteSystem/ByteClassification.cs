using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Odyssey.Classes.Systems.ByteSystem
{
    /// <summary>
    /// Defines the characteristics of an individual byte.
    /// </summary>
    [Flags]
    public enum ByteClassification
    {
        None = 0,
        Null = 1,
        Control = 2,
        PrintableAscii = 4,
        HighAscii = 8,
        NonPrintable = 16,
        Whitespace = 32,
        Numeric = 64,
        Alphabetic = 128,
        Punctuation = 256
    }
}
