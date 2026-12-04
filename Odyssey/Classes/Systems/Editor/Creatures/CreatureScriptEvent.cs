using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Odyssey.Classes.Systems.Editor.Creatures
{
    public enum CreatureScriptEvent
    {
        OnAttacked = 0,
        OnBlocked = 1,
        OnDamaged = 2,
        OnDeath = 3,
        OnDialogue = 4,
        OnDisturbed = 5,
        OnEndDialogue = 6,
        OnEndRound = 7,
        OnHeartbeat = 8,
        OnNotice = 9,
        OnRested = 10,
        OnSpawn = 11,
        OnSpellAt = 12,
        OnUserDefined = 13
    }
}
