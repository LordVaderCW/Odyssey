// Odyssey SDK: LivingSdkExamples.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

// Calls the actual compiled SDK example library.
Console.WriteLine("UTI resource ID: " + FunctionLibrary.GetResourceTypeID("uti"));
Console.WriteLine("UTW resource ID: " + FunctionLibrary.GetResourceTypeID("utw"));
var maps = FunctionLibrary.CreateDefaultMapDatabase();
Console.WriteLine("Default maps: " + maps.Count);
session.Maps = maps;

// The workbench imports the editor subsystem namespaces automatically.
// Type discovery does not construct a dialogue editor or read a game's dialog.tlk.
Console.WriteLine("Dialogue editor: " + typeof(clsDialogueEditor).FullName);
ModuleEditorProjectOptions options = FunctionLibrary.CreateModuleProjectOptions();
Console.WriteLine("Module editor map size: " + options.MapSize);
