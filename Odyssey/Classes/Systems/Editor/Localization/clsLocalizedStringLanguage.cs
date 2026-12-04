// Odyssey SDK: clsLocalizedStringLanguage.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Collections.Generic;
using System.Globalization;

namespace Odyssey.Classes.Systems.Editor.Localization
{
    #region Enumerations

    /// <summary>Defines the available localized string language values.</summary>
    public enum LocalizedStringLanguage
    {
        /// <summary>Selects english (0).</summary>
        English = 0,
        /// <summary>Selects french (1).</summary>
        French = 1,
        /// <summary>Selects german (2).</summary>
        German = 2,
        /// <summary>Selects italian (3).</summary>
        Italian = 3,
        /// <summary>Selects spanish (4).</summary>
        Spanish = 4,
        /// <summary>Selects polish (5).</summary>
        Polish = 5,
        /// <summary>Selects korean (128).</summary>
        Korean = 128,
        /// <summary>Selects chinese traditional (129).</summary>
        ChineseTraditional = 129,
        /// <summary>Selects chinese simplified (130).</summary>
        ChineseSimplified = 130,
        /// <summary>Selects japanese (131).</summary>
        Japanese = 131
    }

    /// <summary>Defines the available localized string gender values.</summary>
    public enum LocalizedStringGender
    {
        /// <summary>Selects male (0).</summary>
        Male = 0,
        /// <summary>Selects female (1).</summary>
        Female = 1
    }

    #endregion

    /// <summary>Provides localized string language functionality in the Odyssey.Classes.Systems.Editor.Localization namespace.</summary>
    [Serializable]
    public sealed class clsLocalizedStringLanguage :
        IEquatable<clsLocalizedStringLanguage>
    {
        /// <summary>Stores the default language id.</summary>
        public const int DefaultLanguageID = 0;

        /// <summary>Stores the minimum language index.</summary>
        public const int MinimumLanguageIndex = 0;

        /// <summary>Stores the maximum language index.</summary>
        public const int MaximumLanguageIndex =
            Int32.MaxValue / 2;

        /// <summary>Stores the language id.</summary>
        private int _languageID;

        #region Constructors

        /// <summary>Initializes a new instance of <c>clsLocalizedStringLanguage</c>.</summary>
        public clsLocalizedStringLanguage()
        {
            _languageID = DefaultLanguageID;
        }

        /// <summary>Initializes a new instance of <c>clsLocalizedStringLanguage</c>.</summary>
        /// <param name="languageID">The language id value.</param>
        public clsLocalizedStringLanguage(int languageID)
        {
            LanguageID = languageID;
        }

        /// <summary>Initializes a new instance of <c>clsLocalizedStringLanguage</c>.</summary>
        /// <param name="languageIndex">The language index value.</param>
        /// <param name="genderIndex">The gender index value.</param>
        public clsLocalizedStringLanguage(
            int languageIndex,
            int genderIndex)
        {
            _languageID = EncodeLanguageID(
                languageIndex,
                genderIndex);
        }

        /// <summary>Initializes a new instance of <c>clsLocalizedStringLanguage</c>.</summary>
        /// <param name="language">The language value.</param>
        /// <param name="gender">The gender value.</param>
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

        /// <summary>Gets or sets the language id.</summary>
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

        /// <summary>Gets or sets the string id.</summary>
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

        /// <summary>Gets or sets the language index.</summary>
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

        /// <summary>Gets or sets the gender index.</summary>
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

        /// <summary>Gets or sets the language.</summary>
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

        /// <summary>Gets or sets the gender.</summary>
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

        /// <summary>Gets the language name.</summary>
        public string LanguageName
        {
            get
            {
                return GetLanguageName(LanguageIndex);
            }
        }

        /// <summary>Gets the gender name.</summary>
        public string GenderName
        {
            get
            {
                return GetGenderName(GenderIndex);
            }
        }

        /// <summary>Gets the display name.</summary>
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

        /// <summary>Gets whether the male condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsMale
        {
            get
            {
                return GenderIndex == 0;
            }
        }

        /// <summary>Gets whether the female condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsFemale
        {
            get
            {
                return GenderIndex == 1;
            }
        }

        /// <summary>Gets whether the english condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsEnglish
        {
            get
            {
                return LanguageIndex ==
                    (int)LocalizedStringLanguage.English;
            }
        }

        /// <summary>Gets whether the known language condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsKnownLanguage
        {
            get
            {
                return IsSupportedLanguage(LanguageIndex);
            }
        }

        /// <summary>Gets whether the custom language condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsCustomLanguage
        {
            get
            {
                return !IsKnownLanguage;
            }
        }

        /// <summary>Gets whether the valid condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsValid
        {
            get
            {
                return IsValidLanguageID(_languageID);
            }
        }

        #endregion

        #region Identifier Encoding

        /// <summary>Encodes language id.</summary>
        /// <param name="languageIndex">The language index value.</param>
        /// <param name="genderIndex">The gender index value.</param>
        /// <returns>The value of <c>checked( languageIndex * 2 + genderIndex)</c>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: languageIndex; genderIndex.</exception>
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

        /// <summary>Encodes language id.</summary>
        /// <param name="language">The language value.</param>
        /// <param name="gender">The gender value.</param>
        /// <returns>The value of <c>EncodeLanguageID( (int)language, (int)gender)</c>.</returns>
        public static int EncodeLanguageID(
            LocalizedStringLanguage language,
            LocalizedStringGender gender)
        {
            return EncodeLanguageID(
                (int)language,
                (int)gender);
        }

        /// <summary>Attempts to encode language id.</summary>
        /// <param name="languageIndex">The language index value.</param>
        /// <param name="genderIndex">The gender index value.</param>
        /// <param name="languageID">Receives language id when the operation returns; inspect the result before using this value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Decodes language index.</summary>
        /// <param name="languageID">The language id value.</param>
        /// <returns>The value of <c>languageID / 2</c>.</returns>
        public static int DecodeLanguageIndex(
            int languageID)
        {
            ValidateLanguageID(languageID);

            return languageID / 2;
        }

        /// <summary>Decodes gender index.</summary>
        /// <param name="languageID">The language id value.</param>
        /// <returns>The value of <c>languageID % 2</c>.</returns>
        public static int DecodeGenderIndex(
            int languageID)
        {
            ValidateLanguageID(languageID);

            return languageID % 2;
        }

        /// <summary>Decodes language.</summary>
        /// <param name="languageID">The language id value.</param>
        /// <returns>The value of <c>(LocalizedStringLanguage) DecodeLanguageIndex(languageID)</c>.</returns>
        public static LocalizedStringLanguage
            DecodeLanguage(int languageID)
        {
            return (LocalizedStringLanguage)
                DecodeLanguageIndex(languageID);
        }

        /// <summary>Decodes gender.</summary>
        /// <param name="languageID">The language id value.</param>
        /// <returns>The value of <c>(LocalizedStringGender) DecodeGenderIndex(languageID)</c>.</returns>
        public static LocalizedStringGender
            DecodeGender(int languageID)
        {
            return (LocalizedStringGender)
                DecodeGenderIndex(languageID);
        }

        /// <summary>Decodes language id.</summary>
        /// <param name="languageID">The language id value.</param>
        /// <param name="languageIndex">Receives language index when the operation returns; inspect the result before using this value.</param>
        /// <param name="genderIndex">Receives gender index when the operation returns; inspect the result before using this value.</param>
        public static void DecodeLanguageID(
            int languageID,
            out int languageIndex,
            out int genderIndex)
        {
            ValidateLanguageID(languageID);

            languageIndex = languageID / 2;
            genderIndex = languageID % 2;
        }

        /// <summary>Attempts to decode language id.</summary>
        /// <param name="languageID">The language id value.</param>
        /// <param name="languageIndex">Receives language index when the operation returns; inspect the result before using this value.</param>
        /// <param name="genderIndex">Receives gender index when the operation returns; inspect the result before using this value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Sets language.</summary>
        /// <param name="language">The language value.</param>
        public void SetLanguage(
            LocalizedStringLanguage language)
        {
            Language = language;
        }

        /// <summary>Sets language.</summary>
        /// <param name="languageIndex">The language index value.</param>
        public void SetLanguage(int languageIndex)
        {
            LanguageIndex = languageIndex;
        }

        /// <summary>Sets gender.</summary>
        /// <param name="gender">The gender value.</param>
        public void SetGender(
            LocalizedStringGender gender)
        {
            Gender = gender;
        }

        /// <summary>Sets gender.</summary>
        /// <param name="genderIndex">The gender index value.</param>
        public void SetGender(int genderIndex)
        {
            GenderIndex = genderIndex;
        }

        /// <summary>Sets language and gender.</summary>
        /// <param name="language">The language value.</param>
        /// <param name="gender">The gender value.</param>
        public void SetLanguageAndGender(
            LocalizedStringLanguage language,
            LocalizedStringGender gender)
        {
            _languageID = EncodeLanguageID(
                language,
                gender);
        }

        /// <summary>Sets language and gender.</summary>
        /// <param name="languageIndex">The language index value.</param>
        /// <param name="genderIndex">The gender index value.</param>
        public void SetLanguageAndGender(
            int languageIndex,
            int genderIndex)
        {
            _languageID = EncodeLanguageID(
                languageIndex,
                genderIndex);
        }

        /// <summary>Sets male.</summary>
        public void SetMale()
        {
            Gender = LocalizedStringGender.Male;
        }

        /// <summary>Sets female.</summary>
        public void SetFemale()
        {
            Gender = LocalizedStringGender.Female;
        }

        /// <summary>Performs the toggle gender operation.</summary>
        public void ToggleGender()
        {
            GenderIndex = GenderIndex == 0 ? 1 : 0;
        }

        /// <summary>Gets opposite gender language id.</summary>
        /// <returns>The value of <c>EncodeLanguageID( LanguageIndex, GenderIndex == 0 ? 1 : 0)</c>.</returns>
        public int GetOppositeGenderLanguageID()
        {
            return EncodeLanguageID(
                LanguageIndex,
                GenderIndex == 0 ? 1 : 0);
        }

        /// <summary>Resets the current object.</summary>
        public void Reset()
        {
            _languageID = DefaultLanguageID;
        }

        #endregion

        #region Language Information

        /// <summary>Gets language name.</summary>
        /// <param name="language">The language value.</param>
        /// <returns>The value of <c>GetLanguageName((int)language)</c>.</returns>
        public static string GetLanguageName(
            LocalizedStringLanguage language)
        {
            return GetLanguageName((int)language);
        }

        /// <summary>Gets language name.</summary>
        /// <param name="languageIndex">The language index value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Gets gender name.</summary>
        /// <param name="gender">The gender value.</param>
        /// <returns>The value of <c>GetGenderName((int)gender)</c>.</returns>
        public static string GetGenderName(
            LocalizedStringGender gender)
        {
            return GetGenderName((int)gender);
        }

        /// <summary>Gets gender name.</summary>
        /// <param name="genderIndex">The gender index value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Gets language name from id.</summary>
        /// <param name="languageID">The language id value.</param>
        /// <returns>The value of <c>GetLanguageName( DecodeLanguageIndex(languageID))</c>.</returns>
        public static string GetLanguageNameFromID(
            int languageID)
        {
            return GetLanguageName(
                DecodeLanguageIndex(languageID));
        }

        /// <summary>Gets gender name from id.</summary>
        /// <param name="languageID">The language id value.</param>
        /// <returns>The value of <c>GetGenderName( DecodeGenderIndex(languageID))</c>.</returns>
        public static string GetGenderNameFromID(
            int languageID)
        {
            return GetGenderName(
                DecodeGenderIndex(languageID));
        }

        /// <summary>Gets display name.</summary>
        /// <param name="languageID">The language id value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Gets supported languages.</summary>
        /// <returns>The value of <c>(LocalizedStringLanguage[]) Enum.GetValues( typeof(LocalizedStringLanguage))</c>.</returns>
        public static LocalizedStringLanguage[]
            GetSupportedLanguages()
        {
            return (LocalizedStringLanguage[])
                Enum.GetValues(
                    typeof(LocalizedStringLanguage));
        }

        /// <summary>Gets supported genders.</summary>
        /// <returns>The value of <c>(LocalizedStringGender[]) Enum.GetValues( typeof(LocalizedStringGender))</c>.</returns>
        public static LocalizedStringGender[]
            GetSupportedGenders()
        {
            return (LocalizedStringGender[])
                Enum.GetValues(
                    typeof(LocalizedStringGender));
        }

        /// <summary>Gets supported language indices.</summary>
        /// <returns>The value of <c>result</c>.</returns>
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

        /// <summary>Gets supported language names.</summary>
        /// <returns>The value of <c>result</c>.</returns>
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

        /// <summary>Gets supported language dictionary.</summary>
        /// <returns>The value of <c>result</c>.</returns>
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

        /// <summary>Gets supported language i ds.</summary>
        /// <returns>The value of <c>result</c>.</returns>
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

        /// <summary>Gets supported language id dictionary.</summary>
        /// <returns>The value of <c>result</c>.</returns>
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

        /// <summary>Gets supported language combinations.</summary>
        /// <returns>The value of <c>result</c>.</returns>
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

        /// <summary>Evaluates the IsValidLanguageID predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="languageID">The language id value.</param>
        /// <returns>The value of <c>languageID &gt;= 0</c>.</returns>
        public static bool IsValidLanguageID(
            int languageID)
        {
            return languageID >= 0;
        }

        /// <summary>Evaluates the IsValidLanguageIndex predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="languageIndex">The language index value.</param>
        /// <returns>The value of <c>languageIndex &gt;= MinimumLanguageIndex &amp;&amp; languageIndex &lt;= MaximumLanguageIndex</c>.</returns>
        public static bool IsValidLanguageIndex(
            int languageIndex)
        {
            return languageIndex >= MinimumLanguageIndex &&
                languageIndex <= MaximumLanguageIndex;
        }

        /// <summary>Evaluates the IsValidGenderIndex predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="genderIndex">The gender index value.</param>
        /// <returns>The value of <c>genderIndex == 0 || genderIndex == 1</c>.</returns>
        public static bool IsValidGenderIndex(
            int genderIndex)
        {
            return genderIndex == 0 ||
                genderIndex == 1;
        }

        /// <summary>Evaluates the IsSupportedLanguage predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="languageIndex">The language index value.</param>
        /// <returns>The value of <c>Enum.IsDefined( typeof(LocalizedStringLanguage), languageIndex)</c>.</returns>
        public static bool IsSupportedLanguage(
            int languageIndex)
        {
            return Enum.IsDefined(
                typeof(LocalizedStringLanguage),
                languageIndex);
        }

        /// <summary>Evaluates the IsSupportedLanguage predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="language">The language value.</param>
        /// <returns>The value of <c>IsSupportedLanguage( (int)language)</c>.</returns>
        public static bool IsSupportedLanguage(
            LocalizedStringLanguage language)
        {
            return IsSupportedLanguage(
                (int)language);
        }

        /// <summary>Evaluates the IsSupportedLanguageID predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="languageID">The language id value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Validates language id.</summary>
        /// <param name="languageID">The language id value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: languageID.</exception>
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

        /// <summary>Evaluates the HasSameLanguage predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="other">The other value.</param>
        /// <returns>The value of <c>other != null &amp;&amp; LanguageIndex == other.LanguageIndex</c>.</returns>
        public bool HasSameLanguage(
            clsLocalizedStringLanguage other)
        {
            return other != null &&
                LanguageIndex == other.LanguageIndex;
        }

        /// <summary>Evaluates the HasSameGender predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="other">The other value.</param>
        /// <returns>The value of <c>other != null &amp;&amp; GenderIndex == other.GenderIndex</c>.</returns>
        public bool HasSameGender(
            clsLocalizedStringLanguage other)
        {
            return other != null &&
                GenderIndex == other.GenderIndex;
        }

        /// <summary>Performs the equals operation.</summary>
        /// <param name="other">The other value.</param>
        /// <returns>The value of <c>other != null &amp;&amp; _languageID == other._languageID</c>.</returns>
        public bool Equals(
            clsLocalizedStringLanguage other)
        {
            return other != null &&
                _languageID == other._languageID;
        }

        /// <summary>Performs the equals operation.</summary>
        /// <param name="obj">The obj value.</param>
        /// <returns>The value of <c>Equals( obj as clsLocalizedStringLanguage)</c>.</returns>
        public override bool Equals(object obj)
        {
            return Equals(
                obj as clsLocalizedStringLanguage);
        }

        /// <summary>Returns a hash code for this object's equality comparison.</summary>
        /// <returns>The value of <c>_languageID.GetHashCode()</c>.</returns>
        public override int GetHashCode()
        {
            return _languageID.GetHashCode();
        }

        #endregion

        #region Cloning

        /// <summary>Clones the current object.</summary>
        /// <returns>The resulting <c>clsLocalizedStringLanguage</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public clsLocalizedStringLanguage Clone()
        {
            return new clsLocalizedStringLanguage(
                _languageID);
        }

        /// <summary>Clones with opposite gender.</summary>
        /// <returns>The resulting <c>clsLocalizedStringLanguage</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public clsLocalizedStringLanguage
            CloneWithOppositeGender()
        {
            return new clsLocalizedStringLanguage(
                GetOppositeGenderLanguageID());
        }

        #endregion

        #region String Representation

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The value of <c>DisplayName</c>.</returns>
        public override string ToString()
        {
            return DisplayName;
        }

        /// <summary>Gets identifier text.</summary>
        /// <returns>The value of <c>_languageID.ToString( CultureInfo.InvariantCulture)</c>.</returns>
        public string GetIdentifierText()
        {
            return _languageID.ToString(
                CultureInfo.InvariantCulture);
        }

        /// <summary>Gets information text.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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