using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Odyssey.Classes.Systems.Editor.Text
{
    [Flags]
    public enum TextEditorFindOptions
    {
        None = 0,
        MatchCase = 1,
        WholeWord = 2,
        Reverse = 4,
        WrapAround = 8
    }
}
