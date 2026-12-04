using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Odyssey.Classes.Systems.Editor.Doors
{
    public enum DoorScriptEvent
    {
        OnClick = 0,
        OnClosed = 1,
        OnDamaged = 2,
        OnDeath = 3,
        OnDisarm = 4,
        OnFailToOpen = 5,
        OnHeartbeat = 6,
        OnLock = 7,
        OnMeleeAttacked = 8,
        OnOpen = 9,
        OnSpellCastAt = 10,
        OnTrapTriggered = 11,
        OnUnlock = 12,
        OnUserDefined = 13
    }
}