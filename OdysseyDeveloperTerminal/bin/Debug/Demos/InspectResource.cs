// Odyssey SDK: InspectResource.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

// First configure a game with: game set 1 "C:\Games\KotOR"
// Then: sdk run "Demos\InspectResource.cs" appearance 2da
if (args.Length != 2)
    throw new ArgumentException("Supply a resource name and extension.");
byte[] data = session.App.GetGameResource(session.GameIndex, args[0], args[1]);
if (data == null)
    throw new FileNotFoundException("Resource not found.");
Console.WriteLine(args[0] + "." + args[1] + ": " + data.Length + " bytes");
session.Variables["lastResource"] = data;
