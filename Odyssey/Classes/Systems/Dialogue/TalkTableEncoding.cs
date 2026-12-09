// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System.Text;

namespace Odyssey.Classes.Systems.Dialogue
{
    /// <summary>Maps KotOR TLK language identifiers to their Windows text encodings.</summary>
    /// <remarks>Encoding table: https://gitlab.com/xoreos/xoreos-tools#tlk-language-ids-and-encodings.
    /// Unknown language IDs retain the legacy Windows-1252 default; callers may explicitly override TextEncoding.</remarks>
    public static class TalkTableEncoding
    {
        /// <summary>Whether the language ID has a known KotOR encoding.</summary>
        public static bool IsKnown(int languageId) { return (languageId >= 0 && languageId <= 5) || (languageId >= 128 && languageId <= 131); }
        /// <summary>Returns strict encoding: text that cannot be represented and invalid byte sequences throw rather than being replaced.</summary>
        public static Encoding ForLanguage(int languageId)
        {
            int codePage;
            switch (languageId)
            {
                case 5: codePage = 1250; break;
                case 128: codePage = 949; break;
                case 129: codePage = 950; break;
                case 130: codePage = 936; break;
                case 131: codePage = 932; break;
                default: codePage = 1252; break;
            }
            return Encoding.GetEncoding(codePage, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);
        }
    }
}
