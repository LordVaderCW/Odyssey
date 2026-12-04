using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Odyssey.Classes.Systems.AppearanceSystem
{
    /// <summary>
    /// Represents the model and texture variations
    /// associated with an appearance definition.
    /// </summary>
    [Serializable]
    public sealed class AppearanceModelSet
    {
        public const int SlotCount = 10;

        private readonly string[] _models;
        private readonly string[] _textures;

        public AppearanceModelSet()
        {
            _models = new string[SlotCount];
            _textures = new string[SlotCount];

            Clear();
        }

        public int Count
        {
            get { return SlotCount; }
        }

        public bool IsEmpty
        {
            get
            {
                for (int i = 0; i < SlotCount; i++)
                {
                    if (!String.IsNullOrEmpty(_models[i]) ||
                        !String.IsNullOrEmpty(_textures[i]))
                    {
                        return false;
                    }
                }

                return true;
            }
        }

        /// <summary>
        /// Gets the model name assigned to a slot.
        /// </summary>
        public string GetModel(int index)
        {
            ValidateIndex(index);

            return _models[index];
        }

        public string GetModel(char slot)
        {
            return GetModel(GetSlotIndex(slot));
        }

        /// <summary>
        /// Assigns a model name to a slot.
        /// </summary>
        public void SetModel(int index, string value)
        {
            ValidateIndex(index);

            _models[index] = value ?? String.Empty;
        }

        public void SetModel(char slot, string value)
        {
            SetModel(GetSlotIndex(slot), value);
        }

        /// <summary>
        /// Gets the texture name assigned to a slot.
        /// </summary>
        public string GetTexture(int index)
        {
            ValidateIndex(index);

            return _textures[index];
        }

        public string GetTexture(char slot)
        {
            return GetTexture(GetSlotIndex(slot));
        }

        /// <summary>
        /// Assigns a texture name to a slot.
        /// </summary>
        public void SetTexture(int index, string value)
        {
            ValidateIndex(index);

            _textures[index] = value ?? String.Empty;
        }

        public void SetTexture(char slot, string value)
        {
            SetTexture(GetSlotIndex(slot), value);
        }

        public void SetSlot(
            int index,
            string model,
            string texture)
        {
            ValidateIndex(index);

            SetModel(index, model);
            SetTexture(index, texture);
        }

        public void SetSlot(
            char slot,
            string model,
            string texture)
        {
            SetSlot(GetSlotIndex(slot), model, texture);
        }

        /// <summary>
        /// Assigns the same value to every model.
        /// </summary>
        public void SetAllModels(string value)
        {
            for (int i = 0; i < SlotCount; i++)
            {
                SetModel(i, value);
            }
        }

        /// <summary>
        /// Assigns the same value to every texture.
        /// </summary>
        public void SetAllTextures(string value)
        {
            for (int i = 0; i < SlotCount; i++)
            {
                SetTexture(i, value);
            }
        }

        public void SetAllModelStrings(string value)
        {
            SetAllModels(value);
            SetAllTextures(value);
        }

        public string[] GetModels()
        {
            return (string[])_models.Clone();
        }

        public string[] GetTextures()
        {
            return (string[])_textures.Clone();
        }

        public void Clear()
        {
            SetAllModelStrings(String.Empty);
        }

        public AppearanceModelSet Clone()
        {
            AppearanceModelSet result =
                new AppearanceModelSet();

            Array.Copy(
                _models,
                result._models,
                SlotCount);

            Array.Copy(
                _textures,
                result._textures,
                SlotCount);

            return result;
        }

        public static int GetSlotIndex(char slot)
        {
            char normalized =
                Char.ToUpperInvariant(slot);

            if (normalized < 'A' || normalized > 'J')
            {
                throw new ArgumentOutOfRangeException(
                    "slot",
                    "Appearance slots must be between A and J.");
            }

            return normalized - 'A';
        }

        public static char GetSlotLetter(int index)
        {
            ValidateIndex(index);

            return (char)('A' + index);
        }

        public static bool IsValidSlot(int index)
        {
            return index >= 0 && index < SlotCount;
        }

        private static void ValidateIndex(int index)
        {
            if (!IsValidSlot(index))
            {
                throw new ArgumentOutOfRangeException(
                    "index",
                    "Appearance slot index must be between 0 and 9.");
            }
        }
    }
}

