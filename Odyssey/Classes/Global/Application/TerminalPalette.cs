// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;

namespace Odyssey.Classes.Global.Application
{
    /// <summary>Shared console and desktop terminal colour roles.</summary>
    public enum TerminalColorRole
    {
        /// <summary>Input prompt.</summary>
        Prompt,
        /// <summary>Section headings.</summary>
        Heading,
        /// <summary>Normal output.</summary>
        Text,
        /// <summary>Secondary context.</summary>
        Muted,
        /// <summary>Successful operations.</summary>
        Success,
        /// <summary>Review findings.</summary>
        Warning,
        /// <summary>Failures.</summary>
        Error,
        /// <summary>Surface background.</summary>
        Background
    }

    /// <summary>Startup palette; unspecified roles retain the built-in defaults.</summary>
    public sealed class TerminalPalette
    {
        private readonly Dictionary<TerminalColorRole, ConsoleColor> colors = new Dictionary<TerminalColorRole, ConsoleColor>
        {
            { TerminalColorRole.Prompt, ConsoleColor.Cyan }, { TerminalColorRole.Heading, ConsoleColor.Cyan },
            { TerminalColorRole.Text, ConsoleColor.Gray }, { TerminalColorRole.Muted, ConsoleColor.DarkGray },
            { TerminalColorRole.Success, ConsoleColor.Green }, { TerminalColorRole.Warning, ConsoleColor.Yellow },
            { TerminalColorRole.Error, ConsoleColor.Red }, { TerminalColorRole.Background, ConsoleColor.Black }
        };

        /// <summary>Returns a role colour.</summary>
        public ConsoleColor this[TerminalColorRole role] { get { return colors[role]; } }

        /// <summary>Returns an independent palette with one changed console colour role.</summary>
        public TerminalPalette WithColor(TerminalColorRole role,ConsoleColor color)
        {
            if (!Enum.IsDefined(typeof(TerminalColorRole),role) || !Enum.IsDefined(typeof(ConsoleColor),color)) throw new ArgumentOutOfRangeException();
            var copy = new TerminalPalette(); foreach (var pair in colors) copy.colors[pair.Key] = pair.Value; copy.colors[role] = color; return copy;
        }
        /// <summary>Serializes all colour roles using the shared editable XML schema.</summary>
        public byte[] Serialize()
        {
            using (var stream = new MemoryStream()) {
                using (var writer = XmlWriter.Create(stream,new XmlWriterSettings { Indent = true,Encoding = new System.Text.UTF8Encoding(false) })) {
                    writer.WriteStartElement("OdysseyTerminalTheme"); writer.WriteAttributeString("version","1");
                    foreach (TerminalColorRole role in Enum.GetValues(typeof(TerminalColorRole))) writer.WriteElementString(role.ToString(),colors[role].ToString()); writer.WriteEndElement();
                } return stream.ToArray();
            }
        }

        /// <summary>Loads the shared version-1 XML schema. Missing files use defaults; malformed palettes fail atomically.</summary>
        public static TerminalPalette Load(string path)
        {
            var theme = new TerminalPalette();
            if (!File.Exists(path)) return theme;
            var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit,
                XmlResolver = null, MaxCharactersInDocument = 65536 };
            var document = new XmlDocument { XmlResolver = null };
            using (var reader = XmlReader.Create(path, settings)) document.Load(reader);
            XmlElement root = document.DocumentElement;
            if (root == null || root.Name != "OdysseyTerminalTheme" || root.NamespaceURI.Length != 0 ||
                root.GetAttribute("version") != "1" || root.Attributes.Count != 1)
                throw new InvalidDataException("Expected <OdysseyTerminalTheme version=\"1\">.");
            var seen = new HashSet<TerminalColorRole>();
            foreach (XmlNode child in root.ChildNodes)
            {
                if (child.NodeType == XmlNodeType.Comment || child.NodeType == XmlNodeType.Whitespace) continue;
                TerminalColorRole role;
                if (child.NodeType != XmlNodeType.Element || child.NamespaceURI.Length != 0 ||
                    !Enum.TryParse<TerminalColorRole>(child.Name, false, out role) || !Enum.IsDefined(typeof(TerminalColorRole), role) ||
                    child.Attributes.Count != 0 || !seen.Add(role))
                    throw new InvalidDataException("Unknown or duplicate theme role: " + child.Name);
                foreach (XmlNode valueNode in child.ChildNodes)
                    if (valueNode.NodeType != XmlNodeType.Text && valueNode.NodeType != XmlNodeType.Whitespace)
                        throw new InvalidDataException("Theme colors must be plain color names: " + child.Name);
                string value = child.InnerText.Trim();
                ConsoleColor color;
                // Enum.TryParse also accepts numbers; the editable format deliberately uses names only.
                if (Array.Find(Enum.GetNames(typeof(ConsoleColor)), name => String.Equals(name, value, StringComparison.OrdinalIgnoreCase)) == null ||
                    !Enum.TryParse<ConsoleColor>(value, true, out color))
                    throw new InvalidDataException("Invalid color for " + child.Name + ": " + value);
                theme.colors[role] = color;
            }
            return theme;
        }
    }
}
