using System;
using System.Collections.Generic;
using System.Globalization;

namespace Odyssey.Classes.Systems.Editor.Localization
{
    #region Enumerations

    public enum LocalizedStringLanguage
    {
        English = 0,
        French = 1,
        German = 2,
        Italian = 3,
        Spanish = 4,
        Polish = 5,
        Korean = 128,
        ChineseTraditional = 129,
        ChineseSimplified = 130,
        Japanese = 131
    }

    public enum LocalizedStringGender
    {
        Male = 0,
        Female = 1
    }

    #endregion

    [Serializable]
    public sealed class clsLocalizedStringLanguage :
        IEquatable<clsLocalizedStringLanguage>
    {
        public const int DefaultLanguageID = 0;

        public const int MinimumLanguageIndex = 0;

        public const int MaximumLanguageIndex =
            Int32.MaxValue / 2;

        private int _languageID;

        #region Constructors

        public clsLocalizedStringLanguage()
        {
            _languageID = DefaultLanguageID;
        }

        public clsLocalizedStringLanguage(int languageID)
        {
            LanguageID = languageID;
        }

        public clsLocalizedStringLanguage(
            int languageIndex,
            int genderIndex)
        {
            _languageID = EncodeLanguageID(
                languageIndex,
                genderIndex);
        }

        public clsLocalizedStringLanguage(
            LocalizedStringLanguage language,
            LocalizedStringGender gender)
        {
            _languageID = EncodeLanguageID(
                language,
                gender);
        }

        #endregion

        #region Properties

        public int LanguageID
        {
            get
            {
                return _languageID;
            }
            set
            {
                if (!IsValidLanguageID(value))
                {
                    throw new ArgumentOutOfRangeException(
                        "value",
                        "The localized string identifier " +
                        "cannot be negative.");
                }

                _languageID = value;
            }
        }

        public int StringID
        {
            get
            {
                return LanguageID;
            }
            set
            {
                LanguageID = value;
            }
        }

        public int LanguageIndex
        {
            get
            {
                return DecodeLanguageIndex(_languageID);
            }
            set
            {
                _languageID = EncodeLanguageID(
                    value,
                    GenderIndex);
            }
        }

        public int GenderIndex
        {
            get
            {
                return DecodeGenderIndex(_languageID);
            }
            set
            {
                _languageID = EncodeLanguageID(
                    LanguageIndex,
                    value);
            }
        }

        public LocalizedStringLanguage Language
        {
            get
            {
                return (LocalizedStringLanguage)
                    LanguageIndex;
            }
            set
            {
                LanguageIndex = (int)value;
            }
        }

        public LocalizedStringGender Gender
        {
            get
            {
                return (LocalizedStringGender)
                    GenderIndex;
            }
            set
            {
                GenderIndex = (int)value;
            }
        }

        public string LanguageName
        {
            get
            {
                return GetLanguageName(LanguageIndex);
            }
        }

        public string GenderName
        {
            get
            {
                return GetGenderName(GenderIndex);
            }
        }

        public string DisplayName
        {
            get
            {
                return String.Format(
                    CultureInfo.InvariantCulture,
                    "{0} ({1})",
                    LanguageName,
                    GenderName);
            }
        }

        public bool IsMale
        {
            get
            {
                return GenderIndex == 0;
            }
        }

        public bool IsFemale
        {
            get
            {
                return GenderIndex == 1;
            }
        }

        public bool IsEnglish
        {
            get
            {
                return LanguageIndex ==
                    (int)LocalizedStringLanguage.English;
            }
        }

        public bool IsKnownLanguage
        {
            get
            {
                return IsSupportedLanguage(LanguageIndex);
            }
        }

        public bool IsCustomLanguage
        {
            get
            {
                return !IsKnownLanguage;
            }
        }

        public bool IsValid
        {
            get
            {
                return IsValidLanguageID(_languageID);
            }
        }

        #endregion

        #region Identifier Encoding

        public static int EncodeLanguageID(
            int languageIndex,
            int genderIndex)
        {
            if (!IsValidLanguageIndex(languageIndex))
            {
                throw new ArgumentOutOfRangeException(
                    "languageIndex");
            }

            if (!IsValidGenderIndex(genderIndex))
            {
                throw new ArgumentOutOfRangeException(
                    "genderIndex");
            }

            return checked(
                languageIndex * 2 + genderIndex);
        }

        public static int EncodeLanguageID(
            LocalizedStringLanguage language,
            LocalizedStringGender gender)
        {
            return EncodeLanguageID(
                (int)language,
                (int)gender);
        }

        public static bool TryEncodeLanguageID(
            int languageIndex,
            int genderIndex,
            out int languageID)
        {
            languageID = DefaultLanguageID;

            if (!IsValidLanguageIndex(languageIndex))
            {
                return false;
            }

            if (!IsValidGenderIndex(genderIndex))
            {
                return false;
            }

            languageID = EncodeLanguageID(
                languageIndex,
                genderIndex);

            return true;
        }

        #endregion

        #region Identifier Decoding

        public static int DecodeLanguageIndex(
            int languageID)
        {
            ValidateLanguageID(languageID);

            return languageID / 2;
        }

        public static int DecodeGenderIndex(
            int languageID)
        {
            ValidateLanguageID(languageID);

            return languageID % 2;
        }

        public static LocalizedStringLanguage
            DecodeLanguage(int languageID)
        {
            return (LocalizedStringLanguage)
                DecodeLanguageIndex(languageID);
        }

        public static LocalizedStringGender
            DecodeGender(int languageID)
        {
            return (LocalizedStringGender)
                DecodeGenderIndex(languageID);
        }

        public static void DecodeLanguageID(
            int languageID,
            out int languageIndex,
            out int genderIndex)
        {
            ValidateLanguageID(languageID);

            languageIndex = languageID / 2;
            genderIndex = languageID % 2;
        }

        public static bool TryDecodeLanguageID(
            int languageID,
            out int languageIndex,
            out int genderIndex)
        {
            languageIndex = 0;
            genderIndex = 0;

            if (!IsValidLanguageID(languageID))
            {
                return false;
            }

            DecodeLanguageID(
                languageID,
                out languageIndex,
                out genderIndex);

            return true;
        }

        #endregion

        #region Language Management

        public void SetLanguage(
            LocalizedStringLanguage language)
        {
            Language = language;
        }

        public void SetLanguage(int languageIndex)
        {
            LanguageIndex = languageIndex;
        }

        public void SetGender(
            LocalizedStringGender gender)
        {
            Gender = gender;
        }

        public void SetGender(int genderIndex)
        {
            GenderIndex = genderIndex;
        }

        public void SetLanguageAndGender(
            LocalizedStringLanguage language,
            LocalizedStringGender gender)
        {
            _languageID = EncodeLanguageID(
                language,
                gender);
        }

        public void SetLanguageAndGender(
            int languageIndex,
            int genderIndex)
        {
            _languageID = EncodeLanguageID(
                languageIndex,
                genderIndex);
        }

        public void SetMale()
        {
            Gender = LocalizedStringGender.Male;
        }

        public void SetFemale()
        {
            Gender = LocalizedStringGender.Female;
        }

        public void ToggleGender()
        {
            GenderIndex = GenderIndex == 0 ? 1 : 0;
        }

        public int GetOppositeGenderLanguageID()
        {
            return EncodeLanguageID(
                LanguageIndex,
                GenderIndex == 0 ? 1 : 0);
        }

        public void Reset()
        {
            _languageID = DefaultLanguageID;
        }

        #endregion

        #region Language Information

        public static string GetLanguageName(
            LocalizedStringLanguage language)
        {
            return GetLanguageName((int)language);
        }

        public static string GetLanguageName(
            int languageIndex)
        {
            switch (languageIndex)
            {
                case 0:
                    return "English";

                case 1:
                    return "French";

                case 2:
                    return "German";

                case 3:
                    return "Italian";

                case 4:
                    return "Spanish";

                case 5:
                    return "Polish";

                case 128:
                    return "Korean";

                case 129:
                    return "Chinese Traditional";

                case 130:
                    return "Chinese Simplified";

                case 131:
                    return "Japanese";

                default:
                    return String.Format(
                        CultureInfo.InvariantCulture,
                        "Unknown Language ({0})",
                        languageIndex);
            }
        }

        public static string GetGenderName(
            LocalizedStringGender gender)
        {
            return GetGenderName((int)gender);
        }

        public static string GetGenderName(
            int genderIndex)
        {
            switch (genderIndex)
            {
                case 0:
                    return "Male";

                case 1:
                    return "Female";

                default:
                    return "Unknown";
            }
        }

        public static string GetLanguageNameFromID(
            int languageID)
        {
            return GetLanguageName(
                DecodeLanguageIndex(languageID));
        }

        public static string GetGenderNameFromID(
            int languageID)
        {
            return GetGenderName(
                DecodeGenderIndex(languageID));
        }

        public static string GetDisplayName(
            int languageID)
        {
            return String.Format(
                CultureInfo.InvariantCulture,
                "{0} ({1})",
                GetLanguageNameFromID(languageID),
                GetGenderNameFromID(languageID));
        }

        #endregion

        #region Supported Languages

        public static LocalizedStringLanguage[]
            GetSupportedLanguages()
        {
            return (LocalizedStringLanguage[])
                Enum.GetValues(
                    typeof(LocalizedStringLanguage));
        }

        public static LocalizedStringGender[]
            GetSupportedGenders()
        {
            return (LocalizedStringGender[])
                Enum.GetValues(
                    typeof(LocalizedStringGender));
        }

        public static int[] GetSupportedLanguageIndices()
        {
            LocalizedStringLanguage[] languages =
                GetSupportedLanguages();

            int[] result =
                new int[languages.Length];

            for (int i = 0; i < languages.Length; i++)
            {
                result[i] = (int)languages[i];
            }

            return result;
        }

        public static string[] GetSupportedLanguageNames()
        {
            LocalizedStringLanguage[] languages =
                GetSupportedLanguages();

            string[] result =
                new string[languages.Length];

            for (int i = 0; i < languages.Length; i++)
            {
                result[i] = GetLanguageName(languages[i]);
            }

            return result;
        }

        public static Dictionary<int, string>
            GetSupportedLanguageDictionary()
        {
            Dictionary<int, string> result =
                new Dictionary<int, string>();

            LocalizedStringLanguage[] languages =
                GetSupportedLanguages();

            foreach (LocalizedStringLanguage language
                in languages)
            {
                result.Add(
                    (int)language,
                    GetLanguageName(language));
            }

            return result;
        }

        public static int[] GetSupportedLanguageIDs()
        {
            LocalizedStringLanguage[] languages =
                GetSupportedLanguages();

            int[] result =
                new int[languages.Length * 2];

            int index = 0;

            foreach (LocalizedStringLanguage language
                in languages)
            {
                result[index++] = EncodeLanguageID(
                    language,
                    LocalizedStringGender.Male);

                result[index++] = EncodeLanguageID(
                    language,
                    LocalizedStringGender.Female);
            }

            return result;
        }

        public static Dictionary<int, string>
            GetSupportedLanguageIDDictionary()
        {
            Dictionary<int, string> result =
                new Dictionary<int, string>();

            int[] identifiers =
                GetSupportedLanguageIDs();

            foreach (int identifier in identifiers)
            {
                result.Add(
                    identifier,
                    GetDisplayName(identifier));
            }

            return result;
        }

        public static clsLocalizedStringLanguage[]
            GetSupportedLanguageCombinations()
        {
            int[] identifiers =
                GetSupportedLanguageIDs();

            clsLocalizedStringLanguage[] result =
                new clsLocalizedStringLanguage[
                    identifiers.Length];

            for (int i = 0; i < identifiers.Length; i++)
            {
                result[i] =
                    new clsLocalizedStringLanguage(
                        identifiers[i]);
            }

            return result;
        }

        #endregion

        #region Validation

        public static bool IsValidLanguageID(
            int languageID)
        {
            return languageID >= 0;
        }

        public static bool IsValidLanguageIndex(
            int languageIndex)
        {
            return languageIndex >= MinimumLanguageIndex &&
                languageIndex <= MaximumLanguageIndex;
        }

        public static bool IsValidGenderIndex(
            int genderIndex)
        {
            return genderIndex == 0 ||
                genderIndex == 1;
        }

        public static bool IsSupportedLanguage(
            int languageIndex)
        {
            return Enum.IsDefined(
                typeof(LocalizedStringLanguage),
                languageIndex);
        }

        public static bool IsSupportedLanguage(
            LocalizedStringLanguage language)
        {
            return IsSupportedLanguage(
                (int)language);
        }

        public static bool IsSupportedLanguageID(
            int languageID)
        {
            if (!IsValidLanguageID(languageID))
            {
                return false;
            }

            return IsSupportedLanguage(
                DecodeLanguageIndex(languageID));
        }

        public static void ValidateLanguageID(
            int languageID)
        {
            if (!IsValidLanguageID(languageID))
            {
                throw new ArgumentOutOfRangeException(
                    "languageID");
            }
        }

        #endregion

        #region Comparison

        public bool HasSameLanguage(
            clsLocalizedStringLanguage other)
        {
            return other != null &&
                LanguageIndex == other.LanguageIndex;
        }

        public bool HasSameGender(
            clsLocalizedStringLanguage other)
        {
            return other != null &&
                GenderIndex == other.GenderIndex;
        }

        public bool Equals(
            clsLocalizedStringLanguage other)
        {
            return other != null &&
                _languageID == other._languageID;
        }

        public override bool Equals(object obj)
        {
            return Equals(
                obj as clsLocalizedStringLanguage);
        }

        public override int GetHashCode()
        {
            return _languageID.GetHashCode();
        }

        #endregion

        #region Cloning

        public clsLocalizedStringLanguage Clone()
        {
            return new clsLocalizedStringLanguage(
                _languageID);
        }

        public clsLocalizedStringLanguage
            CloneWithOppositeGender()
        {
            return new clsLocalizedStringLanguage(
                GetOppositeGenderLanguageID());
        }

        #endregion

        #region String Representation

        public override string ToString()
        {
            return DisplayName;
        }

        public string GetIdentifierText()
        {
            return _languageID.ToString(
                CultureInfo.InvariantCulture);
        }

        public string GetInformationText()
        {
            return String.Format(
                CultureInfo.InvariantCulture,
                "Language: {0}{1}" +
                "Gender: {2}{1}" +
                "Language Index: {3}{1}" +
                "Gender Index: {4}{1}" +
                "String ID: {5}{1}" +
                "Known Language: {6}",
                LanguageName,
                Environment.NewLine,
                GenderName,
                LanguageIndex,
                GenderIndex,
                LanguageID,
                IsKnownLanguage);
        }

        #endregion
    }
}