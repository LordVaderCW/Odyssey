// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;

namespace OdysseyDeveloperTerminal
{
    internal enum ThemeColor { Prompt, Heading, Text, Muted, Success, Warning, Error, Background }

    /// <summary>Startup palette; unspecified roles retain the built-in defaults.</summary>
    internal sealed class TerminalTheme
    {
        private readonly Dictionary<ThemeColor, ConsoleColor> colors = new Dictionary<ThemeColor, ConsoleColor>
        {
            { ThemeColor.Prompt, ConsoleColor.Cyan }, { ThemeColor.Heading, ConsoleColor.Cyan },
            { ThemeColor.Text, ConsoleColor.Gray }, { ThemeColor.Muted, ConsoleColor.DarkGray },
            { ThemeColor.Success, ConsoleColor.Green }, { ThemeColor.Warning, ConsoleColor.Yellow },
            { ThemeColor.Error, ConsoleColor.Red }, { ThemeColor.Background, ConsoleColor.Black }
        };

        internal ConsoleColor this[ThemeColor role] { get { return colors[role]; } }

        internal static TerminalTheme Load(string path)
        {
            var theme = new TerminalTheme();
            if (!File.Exists(path)) return theme;
            var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit,
                XmlResolver = null, MaxCharactersInDocument = 65536 };
            var document = new XmlDocument { XmlResolver = null };
            using (var reader = XmlReader.Create(path, settings)) document.Load(reader);
            XmlElement root = document.DocumentElement;
            if (root == null || root.Name != "OdysseyTerminalTheme" || root.NamespaceURI.Length != 0 ||
                root.GetAttribute("version") != "1" || root.Attributes.Count != 1)
                throw new InvalidDataException("Expected <OdysseyTerminalTheme version=\"1\">.");
            var seen = new HashSet<ThemeColor>();
            foreach (XmlNode child in root.ChildNodes)
            {
                if (child.NodeType == XmlNodeType.Comment || child.NodeType == XmlNodeType.Whitespace) continue;
                ThemeColor role;
                if (child.NodeType != XmlNodeType.Element || child.NamespaceURI.Length != 0 ||
                    !Enum.TryParse<ThemeColor>(child.Name, false, out role) || !Enum.IsDefined(typeof(ThemeColor), role) ||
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
