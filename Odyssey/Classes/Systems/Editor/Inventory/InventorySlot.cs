// Odyssey SDK: InventorySlot.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Odyssey.Classes.Systems.Editor.Inventory
{
    /// <summary>Defines the available inventory slot values.</summary>
    [Flags]
    public enum InventorySlot
    {
        /// <summary>Selects none (0x00000).</summary>
        None = 0x00000,

        /// <summary>Selects head (0x00001).</summary>
        Head = 0x00001,

        /// <summary>Selects armor (0x00002).</summary>
        Armor = 0x00002,

        /// <summary>Selects hands (0x00008).</summary>
        Hands = 0x00008,

        /// <summary>Selects right weapon (0x00010).</summary>
        RightWeapon = 0x00010,

        /// <summary>Selects left weapon (0x00020).</summary>
        LeftWeapon = 0x00020,

        /// <summary>Selects right arm (0x00080).</summary>
        RightArm = 0x00080,

        /// <summary>Selects left arm (0x00100).</summary>
        LeftArm = 0x00100,

        /// <summary>Selects implant (0x00200).</summary>
        Implant = 0x00200,

        /// <summary>Selects belt (0x00400).</summary>
        Belt = 0x00400,

        /// <summary>Selects creature item1 (0x04000).</summary>
        CreatureItem1 = 0x04000,

        /// <summary>Selects creature item2 (0x08000).</summary>
        CreatureItem2 = 0x08000,

        /// <summary>Selects creature item3 (0x10000).</summary>
        CreatureItem3 = 0x10000,

        /// <summary>Selects creature hide (0x20000).</summary>
        CreatureHide = 0x20000,

        /// <summary>Selects both weapons (RightWeapon | LeftWeapon).</summary>
        BothWeapons = RightWeapon | LeftWeapon,

        /// <summary>Selects both arms (RightArm | LeftArm).</summary>
        BothArms = RightArm | LeftArm,

        /// <summary>Selects creature weapons (CreatureItem1 | CreatureItem2 | CreatureItem3).</summary>
        CreatureWeapons =
            CreatureItem1 |
            CreatureItem2 |
            CreatureItem3
    }
}
