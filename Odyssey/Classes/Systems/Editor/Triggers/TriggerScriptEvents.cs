using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Odyssey.Classes.Systems.Editor.Triggers
{
    public enum TriggerScriptEvent
    {
        OnClick = 0,
        OnDisarm = 1,
        OnTrapTriggered = 2,
        OnHeartbeat = 3,
        OnEnter = 4,
        OnExit = 5,
        OnUserDefined = 6
    }
}
