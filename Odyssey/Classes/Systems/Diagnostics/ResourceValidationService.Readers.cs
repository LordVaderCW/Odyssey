// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using Odyssey.Classes.Systems.Editor.Archives;
using Odyssey.Classes.Systems.Editor.Dialogue;
using Odyssey.Classes.Systems.Editor.Models;
using Odyssey.Classes.Systems.Editor.Modules;
using Odyssey.Classes.Systems.Editor.Text;
using Odyssey.Classes.Systems.Editor.Textures;
using Odyssey.Classes.Systems.Editor.TwoDA;
using Odyssey.Classes.Systems.FileFormats;
using Odyssey.Classes.Systems.ModelSystem.Binary;
using Odyssey.Classes.Systems.Resources;
using Odyssey.Classes.Systems.Resources.Search;
using Odyssey.Classes.Systems.ScriptSystem;
using Odyssey.Classes.Systems.SoundSystem.Resources;

namespace Odyssey.Classes.Systems.Diagnostics
{
    public static partial class ResourceValidationService
    {
        private static void Inspect(ResourceValidationItem item,byte[] bytes,ResourceValidationOptions options,Func<DiscoveredResource,string,DiscoveredResource> resolve,Func<DiscoveredResource,byte[]> read,CancellationToken token)
        {
            var r = item.Findings; var resource = item.Resource; string name = resource.Name,ext = Path.GetExtension(name).ToLowerInvariant(),family = ResourceConversionService.CategoryFor(name); int game = options.GameIndex;
            Func<ResourceValidationRules,bool> enabled = flag => (options.Rules & flag) != 0;
            var resolved = new Dictionary<string,DiscoveredResource>(StringComparer.OrdinalIgnoreCase);
            Func<string,DiscoveredResource> dependency = filename => {
                DiscoveredResource found; if (resolved.TryGetValue(filename,out found)) return found; token.ThrowIfCancellationRequested();
                if (item.dependencies.Count >= 1000) throw new InvalidDataException("Dependency limit of 1000 reached for this resource.");
                found = resolve == null ? null : resolve(resource,filename); if (found != null) { if (!found.Name.Equals(filename,StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException("Dependency resolver returned a different filename."); found.EnsureUnchanged(); }
                resolved.Add(filename,found); item.dependencies.Add(new ResourceValidationDependency { Name = filename,Path = found == null ? "" : found.Path,Status = found != null ? "Resolved" : resolve == null ? "Unchecked" : "Missing",Source = found == null ? "No resource found in the selected dependency sources." : found.Path+" :: "+found.Name });
                if (found == null) { if (resolve == null) r.SkippedChecks.Add("No dependency resolver was supplied for " + filename + "."); else r.Warn("Cannot find " + filename + " in the selected dependency sources. It may be supplied at runtime or by another installation component."); } return found;
            };
            if (enabled(ResourceValidationRules.Headers)) Merge(r,ResourceHeaderInspector.Inspect(name,bytes));
            if (enabled(ResourceValidationRules.Names)) {
                string stem = Path.GetFileNameWithoutExtension(name); if (stem.Length == 0 || stem.Length > 16 || stem.Any(c => !(c >= 'a' && c <= 'z' || c >= 'A' && c <= 'Z' || c >= '0' && c <= '9' || c == '_'))) r.Warn("The filename does not follow the usual 1–16 character resource name convention (letters, digits, underscore). Verify how it is referenced before renaming it."); else r.Checks.Add("Filename follows the usual resource name convention.");
            }
            if (enabled(ResourceValidationRules.GameContext)) {
                if (game < 0) r.SkippedChecks.Add("No target game selected; game-specific interpretation and action IDs were not checked.");
                else if (resource.GameIndex >= 0 && resource.GameIndex != game) r.Error("This resource was indexed for K" + (resource.GameIndex+1) + ", but the selected target is K" + (game+1) + ".");
                else r.Notes.Add("Using K"+(game+1)+" interpretation. Most resource formats do not encode a reliable target-game identity; semantic compatibility is not established.");
            }
            if (enabled(ResourceValidationRules.Structure)) {
                switch (family) {
                    case "GFF":
                        var gff = new clsGFF(bytes,game,false); gff.ValidateStructures(); r.Checks.Add("GFF structure, offsets and field types parsed successfully.");
                        if (ext == ".dlg") { foreach (string problem in DialogueGraph.Validate(gff)) r.Error(problem); r.Checks.Add("Dialogue node/link structure checked."); }
                        r.SkippedChecks.Add("Game table IDs, TLK StringRefs and script-defined field semantics were not checked."); break;
                    case "Table": using (var table = TwoDaDocument.Load(bytes,name,game,true)) { r.Checks.Add("2DA headings, row labels and cells parsed successfully."); } r.SkippedChecks.Add("References to other game tables and TLK entries were not checked."); break;
                    case "TLK": using (var table = TalkTableDocument.Load(bytes,name,game,true)) { r.Checks.Add("TLK entries, flags and text parsed successfully."); } break;
                    case "Archive": var archive = ArchiveDocument.Load(bytes,name,true); r.Checks.Add("Archive table and payload bounds parsed successfully: " + archive.Resources.Count + " entries."); if (archive.Find("module.ifo") != null) { foreach (string problem in ModuleDocument.Load(bytes,name,game,true).Validate()) r.Error(problem); r.Checks.Add("module.ifo area registration, required ARE/GIT resources and entry coordinates checked."); } else r.Notes.Add("No module.ifo in this archive; it may be a valid partial module component."); break;
                    case "Walkmesh": Merge(r,WalkmeshDiagnostics.Inspect(bytes)); break;
                    case "Texture": var texture = TextureDocument.Load(bytes,name,game,true,null); Merge(r,texture.Validate()); r.Checks.Add("Texture image decoded successfully."); r.SkippedChecks.Add("External TXI effects and texture appearance in the engine were not checked."); break;
                    case "Model":
                        if (bytes.Length >= 4 && BitConverter.ToUInt32(bytes,0) == 0) {
                            if (game < 0) { r.SkippedChecks.Add("Select a game and a matching MDX dependency to inspect binary model geometry."); break; }
                            var mdx = dependency(Path.ChangeExtension(name,".mdx")); if (mdx == null) { r.SkippedChecks.Add("Binary model geometry was not checked without its MDX companion."); break; } BinaryModel.ReadForInspection(bytes,read(mdx),game == 1);
                        } else ModelSourceDocument.Load(bytes,name,game,true).ReadModel();
                        r.Checks.Add("Model geometry parsed successfully."); r.SkippedChecks.Add("Animation playback, engine effects and referenced textures/supermodels were not checked."); break;
                    case "Layout": AreaLayout.Parse(bytes); r.Checks.Add("LYT room layout parsed successfully."); r.SkippedChecks.Add("Room models and transitions between rooms were not checked."); break;
                    case "Audio": var audio = clsSoundFormatInspector.InspectSound(bytes); if (!audio.IsKnownFormat || !audio.IsValid || audio.EndOffset > bytes.Length) r.Error("No recognized, bounded audio payload was found."); else r.Checks.Add("Recognized bounded audio payload."); r.SkippedChecks.Add("Audio decoding and playback were not tested."); break;
                    default:
                        if (ext == ".ncs") { Merge(r,CompiledScriptInspector.Inspect(bytes).Report); }
                        else if (ext == ".nss") { var source = ScriptDocument.Load(bytes,name,game,true); var analysis = ScriptAnalysis.Inspect(source.Editor.Text,name); foreach (var d in analysis.Diagnostics) if (d.Severity == "Error") r.Error(d.ToString()); else if (d.Severity == "Warning") r.Warn(d.ToString()); r.Checks.Add("Script source lexical/structural checks completed."); r.SkippedChecks.Add("Script source was not compiled or executed."); }
                        else if (ext == ".vis") { AreaVisibility.Parse(bytes); r.Checks.Add("VIS visibility list parsed successfully."); r.SkippedChecks.Add("Visibility room names were not matched against a layout."); }
                        else r.SkippedChecks.Add("No structural reader is registered here for " + ext + "."); break;
                }
            }
            if (enabled(ResourceValidationRules.Dependencies)) {
                foreach (string reference in ResourceExtractionService.KnownReferences(name,bytes,game)) dependency(reference);
                if (ext == ".nss") foreach (var include in ScriptAnalysis.Inspect(ScriptDocument.Load(bytes,name,game,true).Editor.Text,name).Includes) dependency(include.Name + ".nss");
                if (family == "Model" && bytes.Length >= 4 && BitConverter.ToUInt32(bytes,0) == 0) dependency(Path.ChangeExtension(name,".mdx"));
                r.Notes.Add("Dependency lookup covers explicit GFF references, NSS includes and MDX companions only; dynamic names and model/texture chains are not inferred.");
            }
            if (ext == ".ncs" && game >= 0 && enabled(ResourceValidationRules.GameContext)) { var definitions = dependency("nwscript.nss"); if (definitions == null) r.SkippedChecks.Add("NCS action IDs were not checked without matching engine definitions."); else { var text = ScriptDocument.Load(read(definitions),definitions.Name,game,true).Editor.Text; Merge(r,CompiledScriptInspector.Inspect(bytes,text).Report); } }
            if (options.Rules == ResourceValidationRules.None) r.SkippedChecks.Add("No validation rules selected.");
        }
    }
}
