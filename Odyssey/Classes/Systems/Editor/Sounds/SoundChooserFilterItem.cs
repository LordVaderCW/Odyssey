// Odyssey SDK: SoundChooserFilterItem.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;

namespace Odyssey.Classes.Systems.Editor.Sounds
{
    /// <summary>Provides sound chooser filter item functionality in the Odyssey.Classes.Systems.Editor.Sounds namespace.</summary>
    public sealed class SoundChooserFilterItem
    {
        #region Constructors

        /// <summary>Initializes a new instance of <c>SoundChooserFilterItem</c>.</summary>
        /// <param name="text">The text value.</param>
        /// <param name="filter">The filter value.</param>
        public SoundChooserFilterItem(
            string text,
            string filter)
        {
            Text = text ?? String.Empty;
            Filter = filter ?? String.Empty;
        }

        #endregion

        #region Properties

        /// <summary>Gets the text.</summary>
        public string Text { get; private set; }

        /// <summary>Gets the filter.</summary>
        public string Filter { get; private set; }

        /// <summary>Gets whether the all files condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsAllFiles
        {
            get { return Filter.Length == 0; }
        }

        #endregion

        #region Filtering

        /// <summary>Performs the matches operation.</summary>
        /// <param name="soundName">The sound name value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool Matches(string soundName)
        {
            if (String.IsNullOrEmpty(soundName))
            {
                return false;
            }

            return IsAllFiles ||
                soundName.StartsWith(
                    Filter,
                    StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The value of <c>Text</c>.</returns>
        public override string ToString()
        {
            return Text;
        }

        #endregion
    }
}