// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Odyssey.Classes.Systems.ModuleSystem
{
    /// <summary>Versioned XML metadata for Game/K1-or-K2/type/author/name/mod.xml.</summary>
    [XmlRoot("OdysseyMod")]
    public sealed class ModManifest
    {
        /// <summary>Creates an empty version-one manifest; identity fields must be supplied before saving.</summary>
        public ModManifest()
        {
            SchemaVersion = 1;
            Files = new List<ModFile>();
        }

        /// <summary>Gets or sets the manifest format version. Only version 1 is currently supported.</summary>
        [XmlAttribute("schemaVersion")]
        public int SchemaVersion { get; set; }

        /// <summary>Gets or sets K1 or K2. SDK numeric game indexes are not used in XML.</summary>
        [XmlAttribute("game")]
        public string Game { get; set; }

        /// <summary>Gets or sets the mod category directory, for example MOD or Override.</summary>
        [XmlAttribute("type")]
        public string ModType { get; set; }

        /// <summary>Gets or sets the author's directory name.</summary>
        [XmlAttribute("author")]
        public string Author { get; set; }

        /// <summary>Gets or sets the mod's directory name. Spaces are preserved.</summary>
        [XmlAttribute("name")]
        public string Name { get; set; }

        /// <summary>Gets or sets an optional author-supplied release version, independent of the schema version.</summary>
        [XmlAttribute("version")]
        public string Version { get; set; }

        /// <summary>Gets or sets a human-readable description or known issue summary.</summary>
        [XmlElement("Description")]
        public string Description { get; set; }

        /// <summary>Gets or sets the inventory of assets and supporting files. The manifest does not list itself.</summary>
        [XmlArray("Files"), XmlArrayItem("File")]
        public List<ModFile> Files { get; set; }
    }
}
