// Odyssey SDK: DialogueAnimationDefinition.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Globalization;

namespace Odyssey.Classes.Systems.Editor.Dialogue
{
    /// <summary>Provides dialogue animation definition functionality in the Odyssey.Classes.Systems.Editor.Dialogue namespace.</summary>
    [Serializable]
    public sealed class DialogueAnimationDefinition :
        IEquatable<DialogueAnimationDefinition>
    {
        /// <summary>Stores the name.</summary>
        private readonly string _name;
        /// <summary>Stores the number.</summary>
        private readonly int _number;

        #region Constructors

        /// <summary>Initializes a new instance of <c>DialogueAnimationDefinition</c>.</summary>
        /// <param name="name">The name value.</param>
        /// <param name="number">The number value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: An animation name is required..</exception>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: number.</exception>
        public DialogueAnimationDefinition(
            string name,
            int number)
        {
            if (String.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException(
                    "An animation name is required.",
                    "name");
            }

            if (number < 0)
            {
                throw new ArgumentOutOfRangeException(
                    "number");
            }

            _name = name.Trim();
            _number = number;
        }

        #endregion

        #region Properties

        /// <summary>Gets the name.</summary>
        public string Name
        {
            get { return _name; }
        }

        /// <summary>Gets the number.</summary>
        public int Number
        {
            get { return _number; }
        }

        /// <summary>Gets the display name.</summary>
        public string DisplayName
        {
            get
            {
                return String.Format(
                    CultureInfo.InvariantCulture,
                    "{0} ({1})",
                    _name,
                    _number);
            }
        }

        #endregion

        #region Comparison

        /// <summary>Performs the equals operation.</summary>
        /// <param name="other">The other value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool Equals(
            DialogueAnimationDefinition other)
        {
            return other != null &&
                _number == other._number &&
                String.Equals(
                    _name,
                    other._name,
                    StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>Performs the equals operation.</summary>
        /// <param name="obj">The obj value.</param>
        /// <returns>The value of <c>Equals( obj as DialogueAnimationDefinition)</c>.</returns>
        public override bool Equals(object obj)
        {
            return Equals(
                obj as DialogueAnimationDefinition);
        }

        /// <summary>Returns a hash code for this object's equality comparison.</summary>
        /// <returns>The value of <c>(_number * 397) ^ StringComparer.OrdinalIgnoreCase .GetHashCode(_name)</c>.</returns>
        public override int GetHashCode()
        {
            unchecked
            {
                return (_number * 397) ^
                    StringComparer.OrdinalIgnoreCase
                        .GetHashCode(_name);
            }
        }

        #endregion

        #region String Representation

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The value of <c>_name</c>.</returns>
        public override string ToString()
        {
            return _name;
        }

        #endregion
    }
}