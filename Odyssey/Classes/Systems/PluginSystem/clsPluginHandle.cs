// Odyssey SDK: clsPluginHandle.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;

namespace Odyssey.Classes.Systems.PluginSystem
{
    /// <summary>
    /// Defines a resource operation supported by an Odyssey plugin.
    /// </summary>
    [Serializable]
    public class clsPluginHandle
    {
        /// <summary>Stores the extension.</summary>
        public string Extension;
        /// <summary>Stores the action.</summary>
        public string Action;
        /// <summary>Stores the description.</summary>
        public string Description;
        /// <summary>Stores the command section.</summary>
        public string CommandSection;

        /// <summary>Initializes a new instance of <c>clsPluginHandle</c>.</summary>
        public clsPluginHandle()
            : this("", "", "", "Command")
        {
        }

        /// <summary>Initializes a new instance of <c>clsPluginHandle</c>.</summary>
        /// <param name="extensionValue">The resource extension.</param>
        /// <param name="actionValue">The resource operation name.</param>
        public clsPluginHandle(
            string extensionValue,
            string actionValue)
            : this(extensionValue, actionValue, "", "Command")
        {
        }

        /// <summary>Initializes a new instance of <c>clsPluginHandle</c>.</summary>
        /// <param name="extensionValue">The resource extension.</param>
        /// <param name="actionValue">The resource operation name.</param>
        /// <param name="descriptionValue">The description value value.</param>
        public clsPluginHandle(
            string extensionValue,
            string actionValue,
            string descriptionValue)
            : this(extensionValue, actionValue,
                   descriptionValue, "Command")
        {
        }

        /// <summary>Initializes a new instance of <c>clsPluginHandle</c>.</summary>
        /// <param name="extensionValue">The resource extension.</param>
        /// <param name="actionValue">The resource operation name.</param>
        /// <param name="descriptionValue">The description value value.</param>
        /// <param name="commandSectionValue">The command section value value.</param>
        public clsPluginHandle(
            string extensionValue,
            string actionValue,
            string descriptionValue,
            string commandSectionValue)
        {
            Extension = NormalizeExtension(extensionValue);
            Action = NormalizeAction(actionValue);

            Description = descriptionValue == null
                ? String.Empty
                : descriptionValue.Trim();

            CommandSection = String.IsNullOrWhiteSpace(commandSectionValue)
                ? "Command"
                : commandSectionValue.Trim();
        }

        /// <summary>
        /// Normalizes a resource extension without its leading period.
        /// </summary>
        /// <param name="extensionValue">The resource extension.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static string NormalizeExtension(string extensionValue)
        {
            return String.IsNullOrWhiteSpace(extensionValue)
                ? String.Empty
                : extensionValue.Trim().TrimStart('.').ToLowerInvariant();
        }

        /// <summary>
        /// Normalizes a plugin action identifier.
        /// </summary>
        /// <param name="actionValue">The resource operation name.</param>
        /// <returns>The value of <c>String.IsNullOrWhiteSpace(actionValue) ? String.Empty : actionValue.Trim().ToLowerInvariant()</c>.</returns>
        public static string NormalizeAction(string actionValue)
        {
            return String.IsNullOrWhiteSpace(actionValue)
                ? String.Empty
                : actionValue.Trim().ToLowerInvariant();
        }

        /// <summary>Gets whether the valid condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsValid
        {
            get
            {
                return !String.IsNullOrWhiteSpace(Extension) &&
                       !String.IsNullOrWhiteSpace(Action);
            }
        }

        /// <summary>Performs the matches operation.</summary>
        /// <param name="extensionValue">The resource extension.</param>
        /// <param name="actionValue">The resource operation name.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool Matches(string extensionValue, string actionValue)
        {
            return String.Equals(
                       NormalizeExtension(Extension),
                       NormalizeExtension(extensionValue),
                       StringComparison.OrdinalIgnoreCase)
                && String.Equals(
                       NormalizeAction(Action),
                       NormalizeAction(actionValue),
                       StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>Clones the current object.</summary>
        /// <returns>The resulting <c>clsPluginHandle</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public clsPluginHandle Clone()
        {
            return new clsPluginHandle(
                Extension,
                Action,
                Description,
                CommandSection);
        }

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The value of <c>result</c>.</returns>
        public override string ToString()
        {
            string result;

            if (String.IsNullOrWhiteSpace(Extension))
            {
                result = Action ?? String.Empty;
            }
            else if (String.IsNullOrWhiteSpace(Action))
            {
                result = "." + Extension;
            }
            else
            {
                result = "." + Extension + " / " + Action;
            }

            if (!String.IsNullOrWhiteSpace(CommandSection) &&
                !String.Equals(CommandSection, "Command",
                    StringComparison.OrdinalIgnoreCase))
            {
                result += " -> [" + CommandSection.Trim() + "]";
            }

            return result;
        }
    }
}