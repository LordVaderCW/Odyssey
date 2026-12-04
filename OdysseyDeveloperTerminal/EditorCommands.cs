// Odyssey SDK: EditorCommands.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using Odyssey.Classes.Systems.FileFormats;
using Odyssey.Classes.Systems.Dialogue;
using Odyssey.Classes.Systems.Editor.Creatures;
using Odyssey.Classes.Systems.Editor.Items;
using Odyssey.Classes.Systems.Editor.Doors;
using Odyssey.Classes.Systems.Editor.Placeables;
using Odyssey.Classes.Systems.Editor.Merchants;
using Odyssey.Classes.Systems.Editor.Sounds;
using Odyssey.Classes.Systems.Editor.Triggers;
using Odyssey.Classes.Systems.Editor.Waypoints;

namespace OdysseyDeveloperTerminal
{
    // These editors share a public scalar-property, Validate and BuildResource
    // contract. Reflection keeps their terminal adapter consistent without
    // copying field lists or bypassing the SDK's setters and validation.
    /// <summary>Provides editor commands functionality in the OdysseyDeveloperTerminal namespace.</summary>
    internal static class EditorCommands
    {
        /// <summary>Stores the types.</summary>
        private static readonly Dictionary<string, Type> Types = new Dictionary<string, Type>(StringComparer.OrdinalIgnoreCase) {
            { "utc", typeof(clsUTCEditor) }, { "uti", typeof(clsUTIEditor) },
            { "utd", typeof(clsUTDEditor) }, { "utp", typeof(clsUTPEditor) },
            { "utm", typeof(clsUTMEditor) }, { "uts", typeof(clsUTSEditor) },
            { "utt", typeof(clsUTTEditor) }, { "utw", typeof(clsUTWEditor) }
        };

        /// <summary>Executes the current object.</summary>
        /// <param name="session">The session value.</param>
        /// <param name="a">The a value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: Type &apos;help editor&apos; for usage.; Supported editors: utc uti utd utp utm uts utt utw.; Usage: editor properties [filter].</exception>
        /// <exception cref="InvalidOperationException">An explicit check fails: Open or create an editor document first..</exception>
        /// <exception cref="IOException">An explicit validation or operation check in this member fails.</exception>
        internal static void Execute(DemoSession session, string[] a)
        {
            if (a.Length < 2) throw new ArgumentException("Type 'help editor' for usage.");
            string action = a[1].ToLowerInvariant();
            if (action == "new" || action == "open")
            {
                Require(a, 3);
                string extension = action == "new" ? a[2].TrimStart('.') : Path.GetExtension(a[2]).TrimStart('.');
                Type type;
                if (!Types.TryGetValue(extension, out type)) throw new ArgumentException("Supported editors: utc uti utd utp utm uts utt utw.");
                object candidate;
                if (action == "open")
                {
                    byte[] bytes = File.ReadAllBytes(a[2]);
                    ConstructorInfo localized = type.GetConstructors().FirstOrDefault(constructor => {
                        ParameterInfo[] p = constructor.GetParameters();
                        return p.Length == 3 && typeof(clsGFF).IsAssignableFrom(p[0].ParameterType) &&
                            p[1].ParameterType == typeof(int) && p[2].ParameterType == typeof(clsDialogTlk);
                    });
                    if (session.TalkTable != null && localized != null)
                    {
                        object resource = Activator.CreateInstance(localized.GetParameters()[0].ParameterType,
                            new object[] { bytes, session.GameIndex });
                        candidate = localized.Invoke(new object[] { resource, session.GameIndex, session.TalkTable });
                    }
                    else candidate = Activator.CreateInstance(type, new object[] { bytes, session.GameIndex });
                }
                else if (type == typeof(clsUTDEditor)) candidate = new clsUTDEditor(new clsUTD(session.GameIndex), session.GameIndex);
                else if (type == typeof(clsUTWEditor)) candidate = CreateWaypoint(session.GameIndex);
                else candidate = Activator.CreateInstance(type, new object[] { session.GameIndex });
                IDisposable old = session.Editor as IDisposable;
                if (old != null) old.Dispose();
                session.Editor = candidate;
                string[] extensions = { "utc", "uti", "utd", "utp", "utm", "uts", "utt", "utw" };
                string[] names = { "Creature", "Item", "Door", "Placeable", "Merchant", "Sound", "Trigger", "Waypoint" };
                TerminalOutput.Success(names[Array.IndexOf(extensions, extension.ToLowerInvariant())] +
                    " editor ready (" + extension.ToUpperInvariant() + ").");
                TerminalOutput.Note("Use 'editor properties' to view values or 'help editor' for commands."); return;
            }
            object editor = session.Editor;
            if (editor == null) throw new InvalidOperationException("Open or create an editor document first.");
            Type editorType = editor.GetType();
            if (action == "properties")
            {
                if (a.Length > 3) throw new ArgumentException("Usage: editor properties [filter]");
                string filter = a.Length == 3 ? a[2] : "";
                var rows = new List<string[]>();
                foreach (PropertyInfo property in editorType.GetProperties().OrderBy(p => p.Name))
                    if (IsScalar(property.PropertyType) && property.CanRead && property.GetIndexParameters().Length == 0 &&
                        property.Name.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        try { rows.Add(new[] { property.Name, property.GetSetMethod() != null ? "editable" : "read-only", Convert.ToString(property.GetValue(editor, null), CultureInfo.InvariantCulture) }); }
                        catch (TargetInvocationException error) { rows.Add(new[] { property.Name, "unavailable", error.InnerException.Message }); }
                    }
                TerminalOutput.Table(new[] { "Property", "Access", "Value" }, rows);
                return;
            }
            if (action == "get" || action == "set")
            {
                Require(a, action == "get" ? 3 : 4);
                PropertyInfo property = editorType.GetProperty(a[2], BindingFlags.Instance | BindingFlags.Public | BindingFlags.IgnoreCase);
                if (property == null || !IsScalar(property.PropertyType) || property.GetIndexParameters().Length != 0)
                    throw new ArgumentException("Use 'editor properties' to select a scalar property; structured data is available through session.Editor in SDK scripts.");
                if (action == "get") TerminalOutput.Line(property.GetValue(editor, null));
                else
                {
                    if (property.GetSetMethod() == null) throw new ArgumentException("Property is read-only.");
                    object value = property.PropertyType.IsEnum ? Enum.Parse(property.PropertyType, a[3], true) :
                        Convert.ChangeType(a[3], property.PropertyType, CultureInfo.InvariantCulture);
                    property.SetValue(editor, value, null); TerminalOutput.Success("Updated in memory. Use 'editor save <output>' to save a new file.");
                }
                return;
            }
            if (action == "validate")
            {
                Require(a, 2); editorType.GetMethod("Validate", Type.EmptyTypes).Invoke(editor, null);
                TerminalOutput.Success("Editor document valid."); return;
            }
            if (action == "save")
            {
                Require(a, 3);
                if (File.Exists(Path.GetFullPath(a[2])))
                    throw new IOException("Output already exists: " + Path.GetFullPath(a[2]));
                clsGFF resource = (clsGFF)editorType.GetMethod("BuildResource", Type.EmptyTypes).Invoke(editor, null);
                string signature = Types.First(pair => pair.Value == editorType).Key.ToUpperInvariant();
                session.SaveBytes(a[2], resource.ToByteArray(signature)); return;
            }
            throw new ArgumentException("Type 'help editor' for usage.");
        }
        /// <summary>Evaluates the IsScalar predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="type">The type value.</param>
        /// <returns>The value of <c>type.IsPrimitive || type.IsEnum || type == typeof(string) || type == typeof(decimal)</c>.</returns>
        private static bool IsScalar(Type type) { return type.IsPrimitive || type.IsEnum || type == typeof(string) || type == typeof(decimal); }
        /// <summary>Creates waypoint.</summary>
        /// <param name="gameIndex">The SDK game index: 0 for KotOR, 1 for KotOR II.</param>
        /// <returns>The resulting <c>clsUTWEditor</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static clsUTWEditor CreateWaypoint(int gameIndex)
        {
            // Unlike the other editors, UTW requires these GFF fields to exist
            // before ApplyChanges. Supply a minimal new-document template.
            clsUTW waypoint = new clsUTW(gameIndex);
            waypoint.AddSimpleField("TemplateResRef", GFFField.GFF_CResRef, "new_waypoint");
            foreach (string name in new[] { "Tag", "LinkedTo", "Comment" })
                waypoint.AddSimpleField(name, GFFField.GFF_CExoString, "");
            foreach (string name in new[] { "LocalizedName", "Description", "MapNote" })
                waypoint.AddSimpleField(name, GFFField.GFF_CExoLocString, new GFFExoLocString(""));
            waypoint.AddSimpleField("HasMapNote", GFFField.GFF_byte, (byte)0);
            waypoint.AddSimpleField("MapNoteEnabled", GFFField.GFF_byte, (byte)0);
            return new clsUTWEditor(waypoint, gameIndex);
        }
        /// <summary>Performs the require operation.</summary>
        /// <param name="a">The a value.</param>
        /// <param name="count">The count value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: Type &apos;help editor&apos; for usage..</exception>
        private static void Require(string[] a, int count)
        { if (a.Length != count) throw new ArgumentException("Type 'help editor' for usage."); }
    }
}
