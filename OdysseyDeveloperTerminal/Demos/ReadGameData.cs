// Odyssey SDK: ReadGameData.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

// Read-only integration check. Arguments: game number (1 or 2), installation directory.
if (args.Length != 2) throw new ArgumentException("Expected: <1|2> <game-directory>");
int game = Int32.Parse(args[0]) - 1;
if (game < 0 || game > 1) throw new ArgumentException("Game must be 1 or 2.");
session.SetGameDirectory(game, args[1]);
var context = session.App.GetGame(game);
var catalog = session.App.Resources.Catalog;
Console.WriteLine("Game " + (game + 1) + ": " + context.DirectoryPath);
var entries = catalog.ReadKey(context);
if (entries.Length == 0) throw new InvalidDataException("The resource index is empty.");
Console.WriteLine("Resource index: " + entries.Length + " entries");
foreach (string name in new[] { "appearance", "baseitems", "classes" })
{
    byte[] bytes = session.App.GetGameResource(game, name, "2da");
    if (bytes == null) throw new InvalidDataException("Table not found: " + name);
    using (var table = cls2DABinarySerializer.Deserialize(bytes))
    {
        if (table.Rows.Count == 0 || table.Columns.Count < 2)
            throw new InvalidDataException("Table has no usable data: " + name);
        Console.WriteLine("Table " + name + ": " + table.Rows.Count + " rows, " + table.Columns.Count + " columns");
    }
    for (int i = 0; i < 5; i++)
        if (!bytes.SequenceEqual(session.App.GetGameResource(game, name, "2da")))
            throw new InvalidDataException("Repeated resource reads returned different data.");
}
Console.WriteLine("Repeated lookups: all 15 reads match the first result");
if (session.TalkTable != null) session.TalkTable.Dispose();
session.TalkTable = new clsDialogTlk(File.ReadAllBytes(Path.Combine(context.DirectoryPath, "dialog.tlk")));
var talk = session.TalkTable;
{
    if (talk.StringCount == 0) throw new InvalidDataException("The dialogue table is empty.");
    Console.WriteLine("Dialogue table: " + talk.StringCount + " strings");
    Console.WriteLine("First string: " + talk.GetString(0));
}
string module = Directory.GetFiles(Path.Combine(context.DirectoryPath, "modules"), "*_s.rim")
    .OrderBy(path => path, StringComparer.OrdinalIgnoreCase).First();
var moduleEntries = catalog.ReadArchive(module);
Console.WriteLine("Module " + Path.GetFileName(module) + ": " + moduleEntries.Length + " resources");
var creature = moduleEntries.First(entry => entry.FileName.EndsWith(".utc", StringComparison.OrdinalIgnoreCase));
byte[] creatureBytes = session.App.Resources.GetArchiveResource(module,
    Path.GetFileNameWithoutExtension(creature.FileName), clsResourceTypeRegistry.GetIDForRsrcType("utc"));
var gff = new clsGFF(creatureBytes, game, false);
gff.ValidateStructures();
Console.WriteLine("Creature " + creature.FileName + ": " + gff.StructureCount + " valid GFF structures");
var editor = new clsUTCEditor(new clsUTC(creatureBytes, game), game, talk);
Console.WriteLine("Creature tag: " + editor.Tag);
Console.WriteLine("Creature name: " + editor.FullName);
Console.WriteLine("PASS: installed game data read successfully; no game files were written.");
