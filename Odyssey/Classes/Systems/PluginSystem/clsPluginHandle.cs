using System;

namespace Odyssey.Classes.Systems.PluginSystem
{
    /// <summary>
    /// Defines a resource operation supported by an Odyssey plugin.
    /// </summary>
    [Serializable]
    public class clsPluginHandle
    {
        public string Extension;
        public string Action;
        public string Description;
        public string CommandSection;

        public clsPluginHandle()
            : this("", "", "", "Command")
        {
        }

        public clsPluginHandle(
            string extensionValue,
            string actionValue)
            : this(extensionValue, actionValue, "", "Command")
        {
        }

        public clsPluginHandle(
            string extensionValue,
            string actionValue,
            string descriptionValue)
            : this(extensionValue, actionValue,
                   descriptionValue, "Command")
        {
        }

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
        public static string NormalizeExtension(string extensionValue)
        {
            return String.IsNullOrWhiteSpace(extensionValue)
                ? String.Empty
                : extensionValue.Trim().TrimStart('.').ToLowerInvariant();
        }

        /// <summary>
        /// Normalizes a plugin action identifier.
        /// </summary>
        public static string NormalizeAction(string actionValue)
        {
            return String.IsNullOrWhiteSpace(actionValue)
                ? String.Empty
                : actionValue.Trim().ToLowerInvariant();
        }

        public bool IsValid
        {
            get
            {
                return !String.IsNullOrWhiteSpace(Extension) &&
                       !String.IsNullOrWhiteSpace(Action);
            }
        }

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

        public clsPluginHandle Clone()
        {
            return new clsPluginHandle(
                Extension,
                Action,
                Description,
                CommandSection);
        }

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