using System;

namespace Odyssey.Classes.Systems.Editor.ItemProperties
{
    public sealed class ItemPropertyOption
    {
        #region Constructors

        public ItemPropertyOption(
            int id,
            string name,
            string rawValue)
        {
            ID = id;
            Name = name ?? string.Empty;
            RawValue = rawValue ?? string.Empty;
        }

        #endregion

        #region Public Properties

        public int ID { get; private set; }

        public string Name { get; private set; }

        public string RawValue { get; private set; }

        public bool IsDefault
        {
            get { return ID == -1; }
        }

        public bool IsUndefined
        {
            get
            {
                return string.IsNullOrWhiteSpace(RawValue) ||
                    RawValue == "****";
            }
        }

        #endregion

        #region Public Methods

        public override string ToString()
        {
            return Name;
        }

        #endregion
    }
}