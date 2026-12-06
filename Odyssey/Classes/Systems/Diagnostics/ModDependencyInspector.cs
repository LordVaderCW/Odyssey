// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using Odyssey.Classes.Global.Application;
using Odyssey.Classes.Systems.FileFormats;
using Odyssey.Classes.Systems.Resources;
using Odyssey.Classes.Systems.Editor.TwoDA;

namespace Odyssey.Classes.Systems.Diagnostics
{
    /// <summary>Reports explicit GFF references against Override, a selected module, and KEY/BIF resources.</summary>
    /// <remarks>Does not infer execution paths or diagnose crashes. Other installed modules supply provenance only.</remarks>
    public static class ModDependencyInspector
    {
        /// <summary>Checks GFF script/item/conversation references and creature appearance/soundset row labels. Game index is 0 for K1, 1 for K2.</summary>
        public static DiagnosticReport Inspect(OdysseyContext context, int gameIndex, string modulePath, bool searchOtherModules = true)
        {
            if(context==null) throw new ArgumentNullException("context");
            var game=context.GetGame(gameIndex); game.EnsureAvailable();
            var manager=new clsResourceManager(context); var r=new DiagnosticReport();
            var module=manager.Catalog.ReadArchive(modulePath);
            var local=module.GroupBy(e=>e.FileName,StringComparer.OrdinalIgnoreCase).ToDictionary(g=>g.Key,g=>g.First(),StringComparer.OrdinalIgnoreCase);
            var global=manager.Catalog.ReadKey(game).GroupBy(e=>e.FileName,StringComparer.OrdinalIgnoreCase).ToDictionary(g=>g.Key,g=>g.First(),StringComparer.OrdinalIgnoreCase);
            var sources=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
            var payloads=new Dictionary<string,byte[]>(StringComparer.OrdinalIgnoreCase);
            Func<string,byte[]> resolve=filename=> {
                byte[] bytes;
                if(payloads.TryGetValue(filename,out bytes)) return bytes;
                if(Path.GetFileName(filename)!=filename) throw new InvalidDataException("Resource reference contains a directory: "+filename);
                clsResourceManager.ValidateName(Path.GetFileNameWithoutExtension(filename));
                string path=Path.Combine(game.OverridePath,filename); clsResourceCatalog.Entry entry;
                if(File.Exists(path)) { if(new FileInfo(path).Length>64*1024*1024) throw new InvalidDataException("Resource exceeds 64 MiB: "+path); bytes=File.ReadAllBytes(path); sources[filename]=path; }
                else if(local.TryGetValue(filename,out entry) || global.TryGetValue(filename,out entry))
                { if(entry.Length>64*1024*1024) throw new InvalidDataException("Resource exceeds 64 MiB: "+filename); bytes=manager.Read(entry); sources[filename]=entry.ArchivePath+" / "+entry.FileName; }
                else { bytes=null; sources[filename]="unresolved"; }
                payloads[filename]=bytes; return bytes;
            };
            r.Checks.Add("Game: "+game.GameName+"; module: "+Path.GetFullPath(modulePath));
            r.Checks.Add("Explicit diagnostic lookup order: installation Override, selected module, KEY/BIF. Other modules are never treated as global dependencies.");
            r.Notes.Add("Resources chosen or created by running scripts may be missed. Missing dependencies need review, but do not by themselves explain a crash.");
            var other=new Dictionary<string,List<clsResourceCatalog.Entry>>(StringComparer.OrdinalIgnoreCase);
            if(searchOtherModules && Directory.Exists(game.ModulesPath))
            {
                foreach(string path in Directory.GetFiles(game.ModulesPath).Where(p=>new[]{".rim",".mod"}.Contains(Path.GetExtension(p).ToLowerInvariant())))
                {
                    if(String.Equals(Path.GetFullPath(path),Path.GetFullPath(modulePath),StringComparison.OrdinalIgnoreCase)) continue;
                    try { foreach(var entry in manager.Catalog.ReadArchive(path)) {
                        List<clsResourceCatalog.Entry> found; if(!other.TryGetValue(entry.FileName,out found)) other[entry.FileName]=found=new List<clsResourceCatalog.Entry>(); found.Add(entry);
                    } } catch(Exception error) { r.Warn("Could not index comparison module "+path+": "+error.Message); }
                }
                r.Checks.Add("Other installed RIM/MOD catalogues indexed for unavailable dependency origins and stock comparisons.");
            }
            var placed=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var placements=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase) {
                {"Creature List","utc"},{"Door List","utd"},{"Placeable List","utp"},{"StoreList","utm"},
                {"SoundList","uts"},{"TriggerList","utt"},{"WaypointList","utw"},{"Encounter List","ute"}
            };
            Action<string,string> reference=(owner,filename)=> {
                if(resolve(filename)!=null) r.Checks.Add(owner+" -> "+filename+" ["+sources[filename]+"]");
                else {
                    string detail=owner+" -> "+filename+" unresolved in selected module/Override/global resources.";
                    List<clsResourceCatalog.Entry> origins;
                    if(other.TryGetValue(filename,out origins)) detail+=" Present only in other module(s): "+String.Join(", ",origins.Select(e=>Path.GetFileName(e.ArchivePath)).Distinct().ToArray())+"; those copies are not globally available.";
                    r.Warn(detail);
                }
            };
            foreach(var entry in module.Where(e=>Path.GetExtension(e.FileName).Equals(".git",StringComparison.OrdinalIgnoreCase)))
            {
                try {
                    var git=new clsGFF(resolve(entry.FileName),gameIndex,false);
                    foreach(var pair in placements) {
                        var field=git.FindStructureField(git.RootStructure,pair.Key); if(field==null || field.Type!=GFFField.GFF_List) continue;
                        foreach(int index in ((GFFList)field.value).structIndices) {
                            var template=git.FindStructureField(git.GetStructureAt(index),"TemplateResRef");
                            if(template!=null && template.value is string && !String.IsNullOrWhiteSpace((string)template.value)) {
                                string filename=template.value+"."+pair.Value; placed.Add(filename); reference("Placed in "+entry.FileName,filename);
                            }
                        }
                    }
                } catch(Exception error) { r.Error(entry.FileName+": "+error.Message); }
            }
            var tables=new Dictionary<string,HashSet<string>>(StringComparer.OrdinalIgnoreCase);
            foreach(string name in new[]{"appearance","soundset"})
            {
                try {
                    byte[] bytes=resolve(name+".2da");
                    if(bytes==null) { r.Warn(name+".2da unavailable; row-reference checks skipped."); continue; }
                    var table=cls2DABinarySerializer.Deserialize(bytes);
                    tables[name]=new HashSet<string>(table.Rows.Cast<DataRow>().Select(row=>Convert.ToString(row[0])),StringComparer.OrdinalIgnoreCase);
                    r.Checks.Add(name+".2da uses actual row labels from "+sources[name+".2da"]);
                } catch(Exception error) { r.Error(name+".2da: "+error.Message); }
            }
            foreach(var entry in module)
            {
                string ext=Path.GetExtension(entry.FileName).ToLowerInvariant();
                if(!new[]{".utc",".utd",".utp",".uti",".utm",".uts",".utt",".utw",".are",".ifo",".dlg"}.Contains(ext)) continue;
                try
                {
                    var gff=new clsGFF(resolve(entry.FileName),gameIndex,false); gff.ValidateStructures();
                    string state=placed.Contains(entry.FileName)?"initially placed":(ext.StartsWith(".ut")?"not initially placed; dynamic use undetermined":"module data");
                    string owner=entry.FileName+" ["+state+"]";
                    r.Checks.Add(owner+" from "+sources[entry.FileName]);
                    foreach(var s in gff.GetStructures()) foreach(var field in s.fields)
                    {
                        string value=field.value as string;
                        if(field.Type!=GFFField.GFF_CResRef || String.IsNullOrWhiteSpace(value)) continue;
                        string type=(field.label.StartsWith("Script") || field.label.StartsWith("On") || field.label.StartsWith("Mod_On"))?"ncs":
                            field.label=="Conversation"?"dlg":(field.label=="EquippedRes" || field.label=="InventoryRes")?"uti":null;
                        if(type!=null) reference(owner+" / "+field.label,value+"."+type);
                    }
                    if(ext!=".utc") continue;
                    foreach(string label in new[]{"Appearance_Type","SoundSetFile"})
                    {
                        string tableName=label=="Appearance_Type"?"appearance":"soundset"; HashSet<string> rows;
                        var field=gff.FindStructureField(gff.RootStructure,label);
                        if(field==null || !tables.TryGetValue(tableName,out rows)) continue;
                        string value=Convert.ToString(field.value,System.Globalization.CultureInfo.InvariantCulture);
                        if(rows.Contains(value)) continue;
                        string message=owner+" / "+label+"="+value+" absent from "+tableName+".2da row labels.";
                        var template=gff.FindStructureField(gff.RootStructure,"TemplateResRef");
                        string stockName=(template==null?Path.GetFileNameWithoutExtension(entry.FileName):Convert.ToString(template.value))+".utc";
                        var candidates=new List<clsResourceCatalog.Entry>(); clsResourceCatalog.Entry candidate; List<clsResourceCatalog.Entry> archived;
                        if(global.TryGetValue(stockName,out candidate)) candidates.Add(candidate);
                        if(other.TryGetValue(stockName,out archived)) candidates.AddRange(archived.Where(e=>Path.GetExtension(e.ArchivePath).Equals(".rim",StringComparison.OrdinalIgnoreCase)));
                        var matches=new List<string>();
                        foreach(var stock in candidates)
                        {
                            if(stock.Length>64*1024*1024) { r.Warn("Stock comparison exceeds 64 MiB: "+stock.FileName); continue; }
                            var baseline=new clsGFF(manager.Read(stock),gameIndex,false); var original=baseline.FindStructureField(baseline.RootStructure,label);
                            if(original!=null && Object.Equals(original.value,field.value)) {
                                matches.Add(stock.ArchivePath+" / "+stock.FileName);
                            }
                        }
                        if(matches.Count>0) message+=" Same value in stock comparison(s): "+String.Join(", ",matches.Distinct().ToArray())+"; range absence alone does not justify changing it.";
                        r.Warn(message);
                    }
                }
                catch(Exception error) { r.Error(entry.FileName+": "+error.Message); }
            }
            return r;
        }
    }
}
