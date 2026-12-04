// Odyssey SDK: ItemCreationExample.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using Odyssey.Classes.Systems.Editor.Items;

//namespace Odyssey.Examples
//{
//    class ItemCreationExample
//    {
//        public void CreateNewItemExample()
//        {
//            clsUTIEditor editor = new clsUTIEditor(1);

//            editor.SetItemIdentity(
//                "odyssey_sword",
//                "odyssey_sword",
//                "Odyssey Prototype Sword");

//            editor.SetBaseItem(baseItemID);

//            editor.SetCosts(2500, 500);
//            editor.SetStackSize(1);

//            editor.ModelVariation = 1;
//            editor.TextureVariation = 1;

//            editor.Plot = false;
//            editor.Stolen = false;
//            editor.Identified = true;

//            editor.SetDescriptions(
//                "An unidentified prototype weapon.",
//                "A prototype weapon developed for the Odyssey project.");

//            editor.Comment = "Created using Odyssey.dll";

//            UTIItemProperty property = new UTIItemProperty(
//                propertyID,
//                subtypeID,
//                costTableID,
//                costValueID);

//            property.SetGuaranteed();

//            editor.AddProperty(property);

//            editor.SaveAs(
//                @"C:\KOTOR2\override\odyssey_sword.uti");
//        }

//        public int propertyID { get; set; }

//        public int subtypeID { get; set; }

//        public int costTableID { get; set; }

//        public int costValueID { get; set; }

//        public int baseItemID { get; set; }
//    }
//}
