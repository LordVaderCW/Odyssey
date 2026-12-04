using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Odyssey.Classes.Systems.Editor.Creatures
{
    public sealed class CreatureTableOption
    {
        public CreatureTableOption(
            int id,
            string name,
            string rawValue)
        {
            if (id < 0)
            {
                throw new ArgumentOutOfRangeException("id");
            }

            ID = id;
            Name = name ?? String.Empty;
            RawValue = rawValue ?? String.Empty;
        }

        public int ID
        {
            get;
            private set;
        }

        public string Name
        {
            get;
            private set;
        }

        public string RawValue
        {
            get;
            private set;
        }

        public bool IsUndefined
        {
            get
            {
                return String.IsNullOrWhiteSpace(RawValue) ||
                       RawValue == "****";
            }
        }

        public override string ToString()
        {
            return Name;
        }
    }
}
