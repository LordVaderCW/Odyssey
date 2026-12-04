// Odyssey SDK: ModuleBuildingExample.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

//using System;

//using Odyssey.Classes.Systems.FileFormats;
//using Odyssey.Classes.Systems.Editor.Archives;

//public class ModuleBuilder
//{
//    public static clsERF BuildModule()
//    {
//        clsERFManager manager = new clsERFManager(@"D:\KOTOR3\Modules\001ebo.mod", "MOD");

//        manager.BuildStarted +=
//            delegate(object sender, EventArgs e)
//            {
//                Console.WriteLine(
//                    "Building module...");
//            };

//        manager.BuildCompleted +=
//            delegate(object sender, EventArgs e)
//            {
//                Console.WriteLine(
//                    "Module build complete.");
//            };

//        manager.AddDirectory(
//            @"D:\KOTOR3\Resources\001ebo",
//            true,
//            false);

//        manager.SortByFileName();

//        Console.WriteLine(
//            manager.GetInformation());

//        Console.WriteLine(
//            manager.GetContentInformation());

//        manager.Validate();

//        return manager.Build(true);
//    }
//}