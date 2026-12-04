using System;

namespace Odyssey.Classes.Global.Settings
{
    public static class clsOptionsValidator
    {
        #region Validation

        public static void Validate(Options options)
        {
            if (options == null)
            {
                throw new ArgumentNullException("options");
            }
        }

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

        public static void Normalise(Options options)
        {
            Validate(options);
        }

        #endregion

        #region Settings Persistence

        public static void SaveValidated(Options options)
        {
            Validate(options);
            Normalise(options);

            UserSettings.SaveSettings(options);
        }

        #endregion
    }
}