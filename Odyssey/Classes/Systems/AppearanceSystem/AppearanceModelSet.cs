// Odyssey SDK: AppearanceModelSet.cs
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

namespace Odyssey.Classes.Systems.AppearanceSystem
{
    /// <summary>
    /// Represents the model and texture variations
    /// associated with an appearance definition.
    /// </summary>
    [Serializable]
    public sealed class AppearanceModelSet
    {
        /// <summary>Stores the slot count.</summary>
        public const int SlotCount = 10;

        /// <summary>Stores the models.</summary>
        private readonly string[] _models;
        /// <summary>Stores the textures.</summary>
        private readonly string[] _textures;

        /// <summary>Initializes a new instance of <c>AppearanceModelSet</c>.</summary>
        public AppearanceModelSet()
        {
            _models = new string[SlotCount];
            _textures = new string[SlotCount];

            Clear();
        }

        /// <summary>Gets the count.</summary>
        public int Count
        {
            get { return SlotCount; }
        }

        /// <summary>Gets whether the empty condition holds. Detailed conditions are not yet documented.</summary>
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
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>_models[index]</c>.</returns>
        public string GetModel(int index)
        {
            ValidateIndex(index);

            return _models[index];
        }

        /// <summary>Gets model.</summary>
        /// <param name="slot">The slot value.</param>
        /// <returns>The value of <c>GetModel(GetSlotIndex(slot))</c>.</returns>
        public string GetModel(char slot)
        {
            return GetModel(GetSlotIndex(slot));
        }

        /// <summary>
        /// Assigns a model name to a slot.
        /// </summary>
        /// <param name="index">The index value.</param>
        /// <param name="value">The value value.</param>
        public void SetModel(int index, string value)
        {
            ValidateIndex(index);

            _models[index] = value ?? String.Empty;
        }

        /// <summary>Sets model.</summary>
        /// <param name="slot">The slot value.</param>
        /// <param name="value">The value value.</param>
        public void SetModel(char slot, string value)
        {
            SetModel(GetSlotIndex(slot), value);
        }

        /// <summary>
        /// Gets the texture name assigned to a slot.
        /// </summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>_textures[index]</c>.</returns>
        public string GetTexture(int index)
        {
            ValidateIndex(index);

            return _textures[index];
        }

        /// <summary>Gets texture.</summary>
        /// <param name="slot">The slot value.</param>
        /// <returns>The value of <c>GetTexture(GetSlotIndex(slot))</c>.</returns>
        public string GetTexture(char slot)
        {
            return GetTexture(GetSlotIndex(slot));
        }

        /// <summary>
        /// Assigns a texture name to a slot.
        /// </summary>
        /// <param name="index">The index value.</param>
        /// <param name="value">The value value.</param>
        public void SetTexture(int index, string value)
        {
            ValidateIndex(index);

            _textures[index] = value ?? String.Empty;
        }

        /// <summary>Sets texture.</summary>
        /// <param name="slot">The slot value.</param>
        /// <param name="value">The value value.</param>
        public void SetTexture(char slot, string value)
        {
            SetTexture(GetSlotIndex(slot), value);
        }

        /// <summary>Sets slot.</summary>
        /// <param name="index">The index value.</param>
        /// <param name="model">The model value.</param>
        /// <param name="texture">The texture value.</param>
        public void SetSlot(
            int index,
            string model,
            string texture)
        {
            ValidateIndex(index);

            SetModel(index, model);
            SetTexture(index, texture);
        }

        /// <summary>Sets slot.</summary>
        /// <param name="slot">The slot value.</param>
        /// <param name="model">The model value.</param>
        /// <param name="texture">The texture value.</param>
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
        /// <param name="value">The value value.</param>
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
        /// <param name="value">The value value.</param>
        public void SetAllTextures(string value)
        {
            for (int i = 0; i < SlotCount; i++)
            {
                SetTexture(i, value);
            }
        }

        /// <summary>Sets all model strings.</summary>
        /// <param name="value">The value value.</param>
        public void SetAllModelStrings(string value)
        {
            SetAllModels(value);
            SetAllTextures(value);
        }

        /// <summary>Gets models.</summary>
        /// <returns>The value of <c>(string[])_models.Clone()</c>.</returns>
        public string[] GetModels()
        {
            return (string[])_models.Clone();
        }

        /// <summary>Gets textures.</summary>
        /// <returns>The value of <c>(string[])_textures.Clone()</c>.</returns>
        public string[] GetTextures()
        {
            return (string[])_textures.Clone();
        }

        /// <summary>Clears the current object.</summary>
        public void Clear()
        {
            SetAllModelStrings(String.Empty);
        }

        /// <summary>Clones the current object.</summary>
        /// <returns>The value of <c>result</c>.</returns>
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

        /// <summary>Gets slot index.</summary>
        /// <param name="slot">The slot value.</param>
        /// <returns>The value of <c>normalized - &apos;A&apos;</c>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: slot.</exception>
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

        /// <summary>Gets slot letter.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>(char)(&apos;A&apos; + index)</c>.</returns>
        public static char GetSlotLetter(int index)
        {
            ValidateIndex(index);

            return (char)('A' + index);
        }

        /// <summary>Evaluates the IsValidSlot predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>index &gt;= 0 &amp;&amp; index &lt; SlotCount</c>.</returns>
        public static bool IsValidSlot(int index)
        {
            return index >= 0 && index < SlotCount;
        }

        /// <summary>Validates index.</summary>
        /// <param name="index">The index value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: index.</exception>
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

