using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Odyssey.Classes.Systems.Editor.Creatures
{
    public sealed class CreatureInventoryEntry
    {
        public CreatureInventoryEntry()
        {
            ResRef = String.Empty;
            Dropable = true;
        }

        public CreatureInventoryEntry(
            string resRef,
            bool dropable)
            : this()
        {
            ResRef = resRef ?? String.Empty;
            Dropable = dropable;
        }

        public string ResRef
        {
            get;
            set;
        }

        public bool Dropable
        {
            get;
            set;
        }

        public bool IsEquipped
        {
            get;
            set;
        }

        public int StructureType
        {
            get;
            set;
        }

        public ushort RepositoryPositionX
        {
            get;
            set;
        }

        public ushort RepositoryPositionY
        {
            get;
            set;
        }

        public int EquipmentSlot
        {
            get
            {
                return IsEquipped ? StructureType : 0;
            }

            set
            {
                IsEquipped = true;
                StructureType = value;
            }
        }

        public CreatureInventoryEntry Clone()
        {
            return new CreatureInventoryEntry
            {
                ResRef = ResRef,
                Dropable = Dropable,
                IsEquipped = IsEquipped,
                StructureType = StructureType,
                RepositoryPositionX = RepositoryPositionX,
                RepositoryPositionY = RepositoryPositionY
            };
        }

        public override string ToString()
        {
            return ResRef;
        }
    }
}
