// Odyssey SDK: Creature.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

// C# 4 method-body statements; SDK namespaces are imported by the demo runner.
// Run with: sdk run "Demos\Creature.cs" "Demonstration Creature"
var creature = new clsUTCEditor(session.GameIndex);
creature.Tag = "OdysseyTerminalDemo";
creature.FirstName = args.Length == 0 ? "Demonstration Creature" : args[0];
session.Variables["creature"] = creature;
Console.WriteLine(creature.FullName + " (" + creature.Tag + ")");
Console.WriteLine("The editor is available as session.Variables[\"creature\"] in subsequent scripts.");
Console.WriteLine("No file was written. SDK validation:");
Console.WriteLine(creature.GetValidationInformation());
