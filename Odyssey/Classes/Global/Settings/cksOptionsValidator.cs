// Odyssey SDK: cksOptionsValidator.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;

namespace Odyssey.Classes.Global.Settings
{
    /// <summary>Provides options validator functionality in the Odyssey.Classes.Global.Settings namespace.</summary>
    public static class clsOptionsValidator
    {
        #region Validation

        /// <summary>Validates the current object.</summary>
        /// <param name="options">The options value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: options.</exception>
        public static void Validate(Options options)
        {
            if (options == null)
            {
                throw new ArgumentNullException("options");
            }
        }

        /// <summary>Attempts to validate.</summary>
        /// <param name="options">The options value.</param>
        /// <param name="error">Receives error when the operation returns; inspect the result before using this value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static bool TryValidate(
            Options options,
            out string error)
        {
            error = String.Empty;

            if (options == null)
            {
                error = "The options instance cannot be null.";
                return false;
            }

            return true;
        }

        #endregion

        #region Normalisation

        /// <summary>Performs the normalise operation.</summary>
        /// <param name="options">The options value.</param>
        public static void Normalise(Options options)
        {
            Validate(options);
        }

        #endregion

        #region Settings Persistence

        /// <summary>Saves validated.</summary>
        /// <param name="options">The options value.</param>
        public static void SaveValidated(Options options)
        {
            Validate(options);
            Normalise(options);

            UserSettings.SaveSettings(options);
        }

        #endregion
    }
}