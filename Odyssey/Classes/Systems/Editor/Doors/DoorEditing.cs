// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Odyssey.Classes.Systems.Editor.Creatures;
using Odyssey.Classes.Systems.Editor.Dialogue;
using Odyssey.Classes.Systems.Editor.GFF;
using Odyssey.Classes.Systems.FileFormats;

namespace Odyssey.Classes.Systems.Editor.Doors
{
    /// <summary>UTD edits that retain original field types, translations and unknown data. Use inside GffDocument.Apply.</summary>
    public static class DoorEditing
    {
        /// <summary>Supported door script field names.</summary>
        public static IEnumerable<string> ScriptFields { get { return Enum.GetValues(typeof(DoorScriptEvent)).Cast<DoorScriptEvent>().Select(clsUTDEditor.GetScriptFieldName); } }
        /// <summary>Creates a new door template. Transitions are area-instance fields and are not added to the UTD.</summary>
        public static GffDocument Create(string name,int game)
        {
            if (game < -1 || game > 1) throw new ArgumentOutOfRangeException("game"); if (String.IsNullOrEmpty(name) || Path.GetFileName(name) != name || !Path.GetExtension(name).Equals(".utd",StringComparison.OrdinalIgnoreCase)) throw new ArgumentException("Specify a flat .utd filename.","name");
            var model = new clsGFF(game); Set(model,"TemplateResRef",GFFField.GFF_CResRef,Path.GetFileNameWithoutExtension(name)); Set(model,"Tag",GFFField.GFF_CExoString,Path.GetFileNameWithoutExtension(name));
            foreach (string field in new[] { "Appearance","Faction" }) Set(model,field,GFFField.GFF_dword,"0");
            foreach (string field in new[] { "GenericType","Static","Plot","Interruptable","PaletteID","AnimationState","Lockable","Locked","KeyRequired","AutoRemoveKey","OpenLockDC","CloseLockDC","TrapFlag","TrapDetectable","TrapDisarmable","TrapOneShot","TrapType","TrapDetectDC","DisarmDC","Hardness","Fort","Ref","Will","Min1HP" }) Set(model,field,GFFField.GFF_byte,"0");
            Set(model,"HP",GFFField.GFF_short,"10"); Set(model,"CurrentHP",GFFField.GFF_short,"10"); Set(model,"KeyName",GFFField.GFF_CExoString,""); Set(model,"Comment",GFFField.GFF_CExoString,""); Set(model,"Conversation",GFFField.GFF_CResRef,"");
            foreach (string field in new[] { "LocName","Description" }) model.AddFieldToStructure(model.RootStructure,field,GFFField.GFF_CExoLocString,new GFFExoLocString { StringRef = -1,subStringArr = new object[0],StringCount = 0 });
            if (game == 1) { Set(model,"OpenState",GFFField.GFF_byte,"0"); Set(model,"NotBlastable",GFFField.GFF_byte,"0"); Set(model,"OpenLockDiff",GFFField.GFF_byte,"0"); Set(model,"OpenLockDiffMod",GFFField.GFF_char,"0"); }
            return GffDocument.Load(model.ToByteArray("UTD",false),name,game,false);
        }
        /// <summary>Checks the resource kind and localized field types before replacing an open document.</summary>
        public static void RequireDoor(clsGFF model)
        { if (model == null || model.FileType.Trim() != "UTD") throw new InvalidDataException("This resource is not a UTD door template."); foreach (string name in new[] { "LocName","Description" }) { var field = DialogueGraph.Field(model,0,name); if (field != null && field.Type != GFFField.GFF_CExoLocString) throw new InvalidDataException(name + " must be a localized string. Inspect the malformed field in the GFF Editor."); } }
        /// <summary>Sets one root scalar while preserving its existing type. Does not modify area transitions.</summary>
        public static void Set(clsGFF model,string field,GFFField type,string value) { DialogueGraph.Set(model,0,field,type,value); }
        /// <summary>Reports review points in stored fields. Script-driven stock doors can intentionally use these combinations.</summary>
        public static IList<string> Validate(clsGFF model)
        {
            RequireDoor(model); var issues = new List<string>(); Func<string,int> n = field => CreatureEditing.Number(model,0,field);
            if (n("Locked") != 0 && n("Lockable") == 0) issues.Add("Locked is enabled while Lockable is disabled. This may be intentional for a script-controlled door; review its event scripts.");
            if (n("KeyRequired") != 0 && String.IsNullOrEmpty(DialogueGraph.Get(model,0,"KeyName",""))) issues.Add("KeyRequired has no KeyName. A script-controlled door may intentionally block normal key use; otherwise enter the key item's tag.");
            if (n("CurrentHP") > n("HP")) issues.Add("CurrentHP exceeds HP. Review the starting state; these stored values alone do not establish a runtime fault.");
            if (n("HP") < 0 || n("CurrentHP") < 0) issues.Add("Hit points are negative. Review the starting and maximum values.");
            if (n("TrapFlag") != 0 && n("TrapDetectable") == 0 && n("TrapDisarmable") == 0) issues.Add("The trap is enabled but cannot be detected or disarmed through these flags.");
            foreach (string field in ScriptFields.Concat(new[] { "Conversation","TemplateResRef" })) try { clsDialogTlkEditor.ValidateSoundResRef(DialogueGraph.Get(model,0,field,"")); } catch (ArgumentException) { issues.Add(field + " is not a valid resource reference. Use at most 16 letters, digits or underscores."); }
            if (n("GenericType") < 0) issues.Add("GenericType must identify a row in genericdoors.2da."); return issues.AsReadOnly();
        }
    }
    /// <summary>A door placement found in a supplied area's GIT, separate from the UTD template.</summary>
    public sealed class DoorInstanceReference
    {
        /// <summary>Source GIT filename.</summary>
        public string ResourceName { get; internal set; }
        /// <summary>Door List position in that GIT.</summary>
        public int Index { get; internal set; }
        /// <summary>Instance tag.</summary>
        public string Tag { get; internal set; }
        /// <summary>Destination module reference, possibly empty for local links.</summary>
        public string LinkedModule { get; internal set; }
        /// <summary>Destination tag.</summary>
        public string LinkedTag { get; internal set; }
        /// <summary>Stored LinkedToFlags value.</summary>
        public byte LinkFlags { get; internal set; }
    }
    /// <summary>Bounded read-only lookup of door template uses in caller-supplied GIT resources.</summary>
    public static class DoorInstanceLookup
    {
        /// <summary>Finds matching TemplateResRef values. Scans at most 256 GIT resources, 64 MiB and 100000 door records; malformed inputs fail explicitly.</summary>
        public static IList<DoorInstanceReference> Find(string template,IEnumerable<KeyValuePair<string,byte[]>> resources,int game)
        {
            clsDialogTlkEditor.ValidateSoundResRef(template); if (String.IsNullOrEmpty(template)) throw new ArgumentException("Specify the door's resource name."); if (resources == null) throw new ArgumentNullException("resources"); var result = new List<DoorInstanceReference>(); long total = 0; int files = 0,records = 0;
            foreach (var resource in resources) { if (!Path.GetExtension(resource.Key).Equals(".git",StringComparison.OrdinalIgnoreCase)) continue; if (resource.Value == null) throw new InvalidDataException(resource.Key + " has no data."); total += resource.Value.Length; if (++files > 256 || total > 64L*1024*1024) throw new InvalidDataException("Door instance lookup exceeds its GIT input limit."); var model = new clsGFF(resource.Value,game,false); if (model.FileType.Trim() != "GIT") throw new InvalidDataException(resource.Key + " is not a GIT resource."); int[] doors = CreatureEditing.Entries(model,0,"Door List"); records += doors.Length; if (records > 100000) throw new InvalidDataException("Door instance lookup exceeds 100000 records.");
                for (int i = 0; i < doors.Length; i++) if (String.Equals(DialogueGraph.Get(model,doors[i],"TemplateResRef",""),template,StringComparison.OrdinalIgnoreCase)) { int s = doors[i]; result.Add(new DoorInstanceReference { ResourceName = resource.Key,Index = i,Tag = DialogueGraph.Get(model,s,"Tag",""),LinkedModule = DialogueGraph.Get(model,s,"LinkedToModule",""),LinkedTag = DialogueGraph.Get(model,s,"LinkedTo",""),LinkFlags = Byte.Parse(DialogueGraph.Get(model,s,"LinkedToFlags","0"),System.Globalization.CultureInfo.InvariantCulture) }); }
            } return result.AsReadOnly();
        }
    }
}
