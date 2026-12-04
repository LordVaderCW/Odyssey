using System;

namespace Odyssey.Classes.Systems.Editor.Creatures
{
    public sealed class CreatureSpellEntry
    {
        public CreatureSpellEntry(ushort spellID)
            : this(spellID, 0, 1)
        {
        }

        public CreatureSpellEntry(
            ushort spellID,
            byte spellMetaMagic,
            byte spellFlags)
        {
            SpellID = spellID;
            SpellMetaMagic = spellMetaMagic;
            SpellFlags = spellFlags;
        }

        public ushort SpellID
        {
            get;
            set;
        }

        public byte SpellMetaMagic
        {
            get;
            set;
        }

        public byte SpellFlags
        {
            get;
            set;
        }

        public CreatureSpellEntry Clone()
        {
            return new CreatureSpellEntry(
                SpellID,
                SpellMetaMagic,
                SpellFlags);
        }

        public override string ToString()
        {
            return String.Format(
                "Spell: {0}, MetaMagic: {1}, Flags: {2}",
                SpellID,
                SpellMetaMagic,
                SpellFlags);
        }
    }
}