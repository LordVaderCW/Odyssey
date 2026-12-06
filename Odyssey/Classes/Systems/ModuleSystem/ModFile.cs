// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System.Xml.Serialization;

namespace Odyssey.Classes.Systems.ModuleSystem
{
    /// <summary>Describes one asset or supporting document relative to its mod directory.</summary>
    public sealed class ModFile
    {
        /// <summary>Gets or sets the relative path, using forward slashes in XML.</summary>
        [XmlAttribute("path")]
        public string Path { get; set; }

        /// <summary>Gets or sets a descriptive role such as asset or notes; this is not an install destination.</summary>
        [XmlAttribute("role")]
        public string Role { get; set; }

        /// <summary>Gets or sets the recorded file size in bytes.</summary>
        [XmlAttribute("size")]
        public long Size { get; set; }

        /// <summary>Gets or sets the hexadecimal SHA-256 digest of the recorded file.</summary>
        [XmlAttribute("sha256")]
        public string Sha256 { get; set; }
    }
}
