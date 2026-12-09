// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Odyssey.Classes.Systems.Editor.Creatures;
using Odyssey.Classes.Systems.Editor.Dialogue;
using Odyssey.Classes.Systems.Editor.GFF;
using Odyssey.Classes.Systems.FileFormats;

namespace Odyssey.Classes.Systems.Editor.Placeables
{
    /// <summary>Preserving UTP transactions, intended for GffDocument.Apply. Legacy list reconstruction is not used.</summary>
    public static class PlaceableEditing
    {
        /// <summary>Supported script fields, including the KOTOR II failure-to-open event.</summary>
        public static IEnumerable<string> ScriptFields { get { return new[] { "OnClosed","OnDamaged","OnDeath","OnDisarm","OnEndDialogue","OnHeartbeat","OnInvDisturbed","OnLock","OnMeleeAttacked","OnOpen","OnSpellCastAt","OnTrapTriggered","OnUnlock","OnUsed","OnUserDefined","OnFailToOpen" }; } }
        /// <summary>Creates a minimal placeable template with explicit identity, standard flags and an empty inventory.</summary>
        public static GffDocument Create(string name,int game)
        {
            if (game < -1 || game > 1) throw new ArgumentOutOfRangeException("game"); if (String.IsNullOrEmpty(name) || Path.GetFileName(name) != name || !Path.GetExtension(name).Equals(".utp",StringComparison.OrdinalIgnoreCase)) throw new ArgumentException("Specify a flat .utp filename.","name");
            var model = new clsGFF(game); Set(model,"TemplateResRef",GFFField.GFF_CResRef,Path.GetFileNameWithoutExtension(name)); Set(model,"Tag",GFFField.GFF_CExoString,Path.GetFileNameWithoutExtension(name));
            foreach (string field in new[] { "Appearance","Faction" }) Set(model,field,GFFField.GFF_dword,"0");
            foreach (string field in new[] { "Static","Useable","Plot","HasInventory","PartyInteract","Interruptable","PaletteID","AnimationState","Lockable","Locked","KeyRequired","AutoRemoveKey","OpenLockDC","CloseLockDC","TrapFlag","TrapDetectable","TrapDisarmable","TrapOneShot","TrapType","TrapDetectDC","DisarmDC","Hardness","Fort","Ref","Will","Min1HP" }) Set(model,field,GFFField.GFF_byte,"0");
            Set(model,"HP",GFFField.GFF_short,"10"); Set(model,"CurrentHP",GFFField.GFF_short,"10"); Set(model,"KeyName",GFFField.GFF_CExoString,""); Set(model,"Comment",GFFField.GFF_CExoString,""); Set(model,"Conversation",GFFField.GFF_CResRef,"");
            foreach (string field in new[] { "LocName","Description" }) model.AddFieldToStructure(model.RootStructure,field,GFFField.GFF_CExoLocString,new GFFExoLocString { StringRef = -1,subStringArr = new object[0],StringCount = 0 });
            if (game == 1) { Set(model,"NotBlastable",GFFField.GFF_byte,"0"); Set(model,"OpenLockDiff",GFFField.GFF_byte,"0"); Set(model,"OpenLockDiffMod",GFFField.GFF_char,"0"); }
            DialogueGraph.List(model,0,"ItemList",true); model.RebuildListRegistry(); return GffDocument.Load(model.ToByteArray("UTP",false),name,game,false);
        }
        /// <summary>Checks the resource kind and fields required by the editor before replacing its current document.</summary>
        public static void RequirePlaceable(clsGFF model)
        {
            if (model == null || model.FileType.Trim() != "UTP") throw new InvalidDataException("This resource is not a UTP placeable template.");
            foreach (string name in new[] { "LocName","Description" }) { var field = DialogueGraph.Field(model,0,name); if (field != null && field.Type != GFFField.GFF_CExoLocString) throw new InvalidDataException(name + " must be a localized string. Inspect the malformed resource in the GFF Editor."); }
            foreach (int index in Inventory(model)) model.GetStructureAt(index);
        }
        /// <summary>Sets one root scalar, retaining the original field type and all other data.</summary>
        public static void Set(clsGFF model,string field,GFFField type,string value) { DialogueGraph.Set(model,0,field,type,value); }
        /// <summary>Returns inventory structure addresses in list order.</summary>
        public static int[] Inventory(clsGFF model) { return CreatureEditing.Entries(model,0,"ItemList"); }
        /// <summary>Adds a complete item reference at a free repository coordinate. Does not silently enable HasInventory.</summary>
        public static int AddItem(clsGFF model,string resref,bool droppable = false) { return CreatureEditing.AddItem(model,resref,droppable); }
        /// <summary>Duplicates a complete inventory record and nested data at a free coordinate.</summary>
        public static int DuplicateItem(clsGFF model,int index) { return CreatureEditing.DuplicateItem(model,index); }
        /// <summary>Changes one reference and droppable flag in place, retaining custom fields and coordinates.</summary>
        public static void UpdateItem(clsGFF model,int index,string resref,bool droppable)
        { clsDialogTlkEditor.ValidateSoundResRef(resref); if (String.IsNullOrEmpty(resref)) throw new ArgumentException("Enter an item ResRef."); int[] items = Inventory(model); if (index < 0 || index >= items.Length) throw new ArgumentOutOfRangeException("index"); DialogueGraph.Set(model,items[index],"InventoryRes",GFFField.GFF_CResRef,resref); DialogueGraph.Set(model,items[index],"Dropable",GFFField.GFF_byte,droppable ? "1" : "0"); }
        /// <summary>Removes only one inventory membership.</summary>
        public static void RemoveItem(clsGFF model,int index) { CreatureEditing.Remove(model,0,"ItemList",index); }
        /// <summary>Moves a complete inventory reference without altering its nested data or repository coordinates.</summary>
        public static void MoveItem(clsGFF model,int from,int to) { CreatureEditing.Move(model,0,"ItemList",from,to); }
        /// <summary>Removes inventory memberships without changing HasInventory or unrelated fields.</summary>
        public static void ClearInventory(clsGFF model) { CreatureEditing.Clear(model,0,"ItemList"); }
        /// <summary>Reports stored-value conflicts without running lock, trap, conversation or combat scripts.</summary>
        public static IList<string> Validate(clsGFF model)
        {
            RequirePlaceable(model); var result = new List<string>(); Func<string,int> number = name => CreatureEditing.Number(model,0,name);
            if (number("Locked") != 0 && number("Lockable") == 0) result.Add("Locked is enabled but Lockable is disabled. Review these flags together.");
            if (number("KeyRequired") != 0 && String.IsNullOrWhiteSpace(DialogueGraph.Get(model,0,"KeyName",""))) result.Add("A key is required but KeyName is empty. Set the key item's tag; this field is not its resource filename.");
            if (number("HasInventory") == 0 && Inventory(model).Length > 0) result.Add("Inventory records exist but HasInventory is disabled. Enable it if these items should be available.");
            if (number("Static") != 0 && (number("Useable") != 0 || number("HasInventory") != 0 || ScriptFields.Any(s => !String.IsNullOrEmpty(DialogueGraph.Get(model,0,s,""))))) result.Add("Static is enabled alongside interaction, inventory or script fields. Review the intended in-game interaction.");
            if (number("CurrentHP") > number("HP")) result.Add("CurrentHP exceeds HP. Review the starting and maximum hit points.");
            if (number("HP") < 0 || number("CurrentHP") < 0) result.Add("Hit points are negative. Review these stored values.");
            if (number("TrapFlag") != 0 && number("TrapDetectable") == 0 && number("TrapDisarmable") == 0) result.Add("The trap is enabled but cannot be detected or disarmed through these flags.");
            foreach (int s in Inventory(model)) { string resref = DialogueGraph.Get(model,s,"InventoryRes",""); try { clsDialogTlkEditor.ValidateSoundResRef(resref); if (resref.Length == 0) throw new ArgumentException("empty reference"); } catch (ArgumentException) { result.Add("Inventory record " + Array.IndexOf(Inventory(model),s) + " needs a valid item ResRef of at most 16 characters."); } }
            foreach (string field in ScriptFields.Concat(new[] { "Conversation","TemplateResRef" })) try { clsDialogTlkEditor.ValidateSoundResRef(DialogueGraph.Get(model,0,field,"")); } catch (ArgumentException) { result.Add(field + " is not a valid resource reference. Use at most 16 letters, digits or underscores."); }
            return result.AsReadOnly();
        }
    }
}
