// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Odyssey.Classes.Systems.Editor.Archives;
using Odyssey.Classes.Systems.FileFormats;

namespace Odyssey.Classes.Systems.Editor.Modules
{
    public sealed partial class AreaDocument
    {
        /// <summary>Gets the ARE room metadata list, creating it only when requested inside an edit.</summary>
        public static GFFList RoomMetadata(clsGFF model, bool create)
        { var field = model.FindStructureField(model.RootStructure, "Rooms"); if (field != null) { if (field.Type != GFFField.GFF_List) throw new InvalidDataException("ARE Rooms must be a GFF list."); return (GFFList)field.value; } var list = new GFFList(0); if (create) model.AddFieldToStructure(model.RootStructure, "Rooms", GFFField.GFF_List, list); return list; }
        /// <summary>Finds an ARE room's metadata structure, or -1 if absent.</summary>
        public static int RoomStructure(clsGFF model, string name)
        { foreach (int index in RoomMetadata(model, false).structIndices) { var field = model.FindStructureField(model.GetStructureAt(index), "RoomName"); if (field != null && Convert.ToString(field.value).Equals(name, StringComparison.OrdinalIgnoreCase)) return index; } return -1; }
        private void AddRoomMetadata(clsGFF model, string name)
        {
            if (RoomStructure(model, name) >= 0) throw new IOException("ARE room already exists: " + name); int index = model.AddStructure(new GFF_Struct(0, 0)); RoomMetadata(model, true).structIndices.Add(index); var row = model.GetStructureAt(index); model.AddFieldToStructure(row, "RoomName", GFFField.GFF_CExoString, name); model.AddFieldToStructure(row, "EnvAudio", GFFField.GFF_int, 0); model.AddFieldToStructure(row, "AmbientScale", GFFField.GFF_float, .5f); if (GameIndex == 1) { model.AddFieldToStructure(row, "ForceRating", GFFField.GFF_int, 0); model.AddFieldToStructure(row, "DisableWeather", GFFField.GFF_byte, (byte)0); }
        }
        /// <summary>Adds ARE metadata, an LYT placement and VIS relations as one transaction. The new room is visible from all existing rooms and vice versa; model/WOK files are supplied separately.</summary>
        public void AddRoom(string name, float x, float y, float z)
        {
            Resources.Apply(edit => { var area = ReadAre(); var layout = ReadLayout(); var visibility = ReadVisibility(); bool noVis = FindResource(ResRef + ".vis") == null; AddRoomMetadata(area, name); layout.AddRoom(name, x, y, z);
                foreach (var room in layout.Rooms) visibility.AddRoom(room.Name);
                foreach (string room in visibility.Rooms.ToArray())
                {
                    if (noVis) { foreach (string other in visibility.Rooms.ToArray()) if (!room.Equals(other, StringComparison.OrdinalIgnoreCase)) visibility.SetVisible(room, other, true); }
                    else if (!room.Equals(name, StringComparison.OrdinalIgnoreCase)) { visibility.SetVisible(room, name, true); visibility.SetVisible(name, room, true); }
                }
                edit.Put(ArchiveResource.FromFileName(ResRef + ".are", area.ToByteArray("ARE", false)), true); edit.Put(ArchiveResource.FromFileName(ResRef + ".lyt", layout.GetBytes()), true); edit.Put(ArchiveResource.FromFileName(ResRef + ".vis", visibility.GetBytes()), true);
            });
        }
        /// <summary>Updates a room placement and name, including ARE metadata, VIS references and LYT door-hook owner names. Model resource keys themselves are not renamed.</summary>
        public void UpdateRoom(string oldName, string name, float x, float y, float z)
        {
            Resources.Apply(edit => { var area = ReadAre(); var layout = ReadLayout(); int index = RoomStructure(area, oldName); if (index < 0) throw new ArgumentException("ARE room not found: " + oldName); int duplicate = RoomStructure(area, name); if (duplicate >= 0 && duplicate != index) throw new IOException("ARE room already exists: " + name); layout.SetRoom(oldName, name, x, y, z); area.SetOrAddStructureField(area.GetStructureAt(index), "RoomName", GFFField.GFF_CExoString, name);
                edit.Put(ArchiveResource.FromFileName(ResRef + ".are", area.ToByteArray("ARE", false)), true); edit.Put(ArchiveResource.FromFileName(ResRef + ".lyt", layout.GetBytes()), true);
                if (!oldName.Equals(name, StringComparison.Ordinal) && FindResource(ResRef + ".vis") != null) { var visibility = ReadVisibility(); visibility.AddRoom(oldName); visibility.RenameRoom(oldName, name); edit.Put(ArchiveResource.FromFileName(ResRef + ".vis", visibility.GetBytes()), true); }
            });
        }
        /// <summary>Removes ARE/LYT/VIS references and associated door hooks in one transaction. Shared model, texture and walkmesh resources remain untouched.</summary>
        public void RemoveRoom(string name)
        {
            Resources.Apply(edit => { var area = ReadAre(); int index = RoomStructure(area, name); var layout = ReadLayout(); bool inLayout = layout.Rooms.Any(room => room.Name.Equals(name, StringComparison.OrdinalIgnoreCase)); if (index < 0 && !inLayout) throw new ArgumentException("Room not found: " + name); if (index >= 0) { RoomMetadata(area, true).structIndices.Remove(index); edit.Put(ArchiveResource.FromFileName(ResRef + ".are", area.ToByteArray("ARE", false)), true); }
                if (inLayout) { layout.RemoveRoom(name); edit.Put(ArchiveResource.FromFileName(ResRef + ".lyt", layout.GetBytes()), true); } if (FindResource(ResRef + ".vis") != null) { var visibility = ReadVisibility(); visibility.RemoveRoom(name); edit.Put(ArchiveResource.FromFileName(ResRef + ".vis", visibility.GetBytes()), true); }
            });
        }
        /// <summary>Imports LYT bytes and adds metadata for previously unknown rooms. Existing ARE-only metadata is retained for review.</summary>
        public void ImportLayout(byte[] bytes)
        {
            var layout = AreaLayout.Parse(bytes); Resources.Apply(edit => { var area = ReadAre(); bool changed = false; foreach (var room in layout.Rooms) if (RoomStructure(area, room.Name) < 0) { AddRoomMetadata(area, room.Name); changed = true; } if (changed) edit.Put(ArchiveResource.FromFileName(ResRef + ".are", area.ToByteArray("ARE", false)), true); edit.Put(ArchiveResource.FromFileName(ResRef + ".lyt", bytes), true); });
        }
    }
}
