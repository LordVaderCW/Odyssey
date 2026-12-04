using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Odyssey.Classes.Systems.Editor.Inventory
{
    [Flags]
    public enum InventorySlot
    {
        None = 0x00000,

        Head = 0x00001,

        Armor = 0x00002,

        Hands = 0x00008,

        RightWeapon = 0x00010,

        LeftWeapon = 0x00020,

        RightArm = 0x00080,

        LeftArm = 0x00100,

        Implant = 0x00200,

        Belt = 0x00400,

        CreatureItem1 = 0x04000,

        CreatureItem2 = 0x08000,

        CreatureItem3 = 0x10000,

        CreatureHide = 0x20000,

        BothWeapons = RightWeapon | LeftWeapon,

        BothArms = RightArm | LeftArm,

        CreatureWeapons =
            CreatureItem1 |
            CreatureItem2 |
            CreatureItem3
    }
}
