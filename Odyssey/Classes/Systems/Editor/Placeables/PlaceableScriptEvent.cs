using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Odyssey.Classes.Systems.Editor.Placeables
{
    public enum PlaceableScriptEvent
    {
        OnClosed = 0,
        OnDamaged = 1,
        OnDeath = 2,
        OnDisarm = 3,
        OnEndDialogue = 4,
        OnHeartbeat = 5,
        OnInvDisturbed = 6,
        OnLock = 7,
        OnMeleeAttacked = 8,
        OnOpen = 9,
        OnSpellCastAt = 10,
        OnTrapTriggered = 11,
        OnUnlock = 12,
        OnUsed = 13,
        OnUserDefined = 14
    }
}