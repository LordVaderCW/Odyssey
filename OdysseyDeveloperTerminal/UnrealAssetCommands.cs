// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under GNU GPL version 3 only; see LICENSE. No warranty.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Script.Serialization;
using Odyssey.Classes.Systems.ModelSystem.Binary;
using Odyssey.Classes.Systems.ModelSystem.Export;
using Odyssey.Classes.Systems.Resources;
using Odyssey.Classes.Systems.Texture;

namespace OdysseyDeveloperTerminal
{
    /// <summary>Browses installed game assets and exports new static glTF/PNG files through Odyssey.</summary>
    internal static class UnrealAssetCommands
    {
        /// <summary>Lists resource names from KEY, high-quality texture packs and Override, with Override taking precedence.</summary>
        /// <param name="session">Configured SDK session.</param><param name="kind">model or texture.</param>
        /// <returns>Distinct filenames, sorted for stable pagination.</returns>
        private static string[] Names(DemoSession session, string kind)
        {
            if (kind != "model" && kind != "texture") throw new ArgumentException("Choose model or texture.");
            var game = session.App.GetGame(session.GameIndex); game.EnsureAvailable();
            var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var entry in session.App.Resources.Catalog.ReadKey(game))
                if (Matches(entry.FileName, kind)) names.Add(entry.FileName);
            if (kind == "texture") foreach (string archive in TexturePacks(game.DirectoryPath))
                foreach (var entry in session.App.Resources.Catalog.ReadArchive(archive))
                    if (Matches(entry.FileName, kind)) names.Add(entry.FileName);
            if (Directory.Exists(game.OverridePath)) foreach (string file in Directory.GetFiles(game.OverridePath))
                if (Matches(file,kind)) names.Add(Path.GetFileName(file));
            return names.OrderBy(n => n, StringComparer.OrdinalIgnoreCase).ToArray();
        }
        /// <summary>Tests the supported import extensions.</summary><param name="file">Resource filename.</param><param name="kind">Requested category.</param><returns>True for a supported resource.</returns>
        private static bool Matches(string file, string kind)
        { string ext = Path.GetExtension(file).ToLowerInvariant(); return kind == "model" ? ext == ".mdl" : ext == ".tpc" || ext == ".tga"; }
        /// <summary>Enumerates the highest-quality installed texture pack first, followed by GUI resources.</summary><param name="root">Game root.</param><returns>Existing archive paths.</returns>
        private static IEnumerable<string> TexturePacks(string root)
        {
            string folder = Path.Combine(root,"TexturePacks");
            foreach (string file in new[] { "swpc_tex_tpa.erf", "swpc_tex_tpb.erf", "swpc_tex_tpc.erf" })
            { string path=Path.Combine(folder,file); if (File.Exists(path)) { yield return path; break; } }
            string gui=Path.Combine(folder,"swpc_tex_gui.erf"); if(File.Exists(gui)) yield return gui;
        }
        /// <summary>Writes a 100-item catalogue page as human-readable rows or a versioned JSON object for Unreal.</summary>
        /// <param name="session">Configured session.</param><param name="kind">model or texture.</param><param name="filter">Case-insensitive name fragment.</param><param name="offset">Zero-based result offset.</param><param name="json">Emits protocol data instead of a table.</param>
        internal static void Browse(DemoSession session, string kind, string filter, int offset, bool json)
        {
            if (offset < 0) throw new ArgumentException("The page offset cannot be negative.");
            string[] all=Names(session,kind).Where(n=>n.IndexOf(filter,StringComparison.OrdinalIgnoreCase)>=0).ToArray();
            string[] page=all.Skip(offset).Take(100).ToArray();
            if(json) Console.WriteLine(new JavaScriptSerializer().Serialize(new { schema=1, total=all.Length, offset=offset, items=page }));
            else { TerminalOutput.Table(new[]{"Resource","Import type"},page.Select(n=>new[]{n,kind=="model"?"Static model (rest pose)":"Texture"})); TerminalOutput.Line("Showing {0} of {1} matches, offset {2}.",page.Length,all.Length,offset); }
        }
        /// <summary>Resolves texture bytes from Override, KEY or the selected quality pack and decodes them to PNG.</summary>
        /// <param name="session">Configured session.</param><param name="name">Texture resref.</param><returns>PNG bytes, or null for a missing texture.</returns>
        private static byte[] Texture(DemoSession session, string name)
        {
            var game=session.App.GetGame(session.GameIndex);
            // Material references have no extension. Prefer an Override TGA over an archive TPC.
            foreach(string ext in new[]{"tga","tpc"})
            {
                string path=Path.Combine(game.OverridePath,name+"."+ext);
                if(File.Exists(path)) return Png(File.ReadAllBytes(path),ext,name);
            }
            foreach(string ext in new[]{"tpc","tga"})
            {
                byte[] data=session.App.GetGameResource(session.GameIndex,name,ext);
                if(data!=null) return Png(data,ext,name);
                int type=clsResourceTypeRegistry.GetIDForRsrcType(ext);
                foreach(string archive in TexturePacks(game.DirectoryPath))
                {
                    data=session.App.Resources.GetArchiveResource(archive,name,type);
                    if(data!=null) return Png(data,ext,name);
                }
            }
            return null;
        }
        /// <summary>Decodes one texture using the SDK and writes PNG bytes in memory.</summary><param name="bytes">Encoded image.</param><param name="type">Source extension.</param><param name="name">Diagnostic name.</param><returns>PNG data.</returns>
        private static byte[] Png(byte[] bytes,string type,string name)
        {
            var image=new clsImageSystem(); image.LoadImageData(bytes,type,name);
            using(var bitmap=image.CreateBitmap()) using(var stream=new MemoryStream())
            { bitmap.Save(stream,System.Drawing.Imaging.ImageFormat.Png); return stream.ToArray(); }
        }
        /// <summary>Exports a game model or texture to a new file and writes a companion provenance report.</summary>
        /// <param name="session">Configured session.</param><param name="resource">Resource name, optionally with extension.</param><param name="kind">model or texture.</param><param name="output">New glTF or PNG output path.</param>
        internal static void Export(DemoSession session,string resource,string kind,string output)
        {
            if(kind!="model" && kind!="texture") throw new ArgumentException("Choose model or texture.");
            if(resource.IndexOfAny(new[]{'/', '\\', ':'})>=0 || String.IsNullOrWhiteSpace(resource)) throw new ArgumentException("Use a resource name, not a path.");
            string name=Path.GetFileNameWithoutExtension(resource);
            string path=Path.GetFullPath(output), report=path+".import.json";
            if(!String.Equals(Path.GetExtension(path),kind=="model"?".gltf":".png",StringComparison.OrdinalIgnoreCase)) throw new ArgumentException("Use a .gltf model output or .png texture output.");
            if(File.Exists(path)||File.Exists(report)) throw new IOException("Import output already exists. Choose a new destination.");
            var warnings=new List<string>(); int meshes=0,triangles=0;
            if(kind=="model")
            {
                byte[] mdl=session.App.GetGameResource(session.GameIndex,name,"mdl"), mdx=session.App.GetGameResource(session.GameIndex,name,"mdx");
                if(mdl==null||mdx==null) throw new FileNotFoundException("The matching MDL and MDX resources were not found: "+name);
                var model=BinaryModel.Read(mdl,mdx,session.GameIndex==1);
                meshes=model.MeshCount;triangles=model.FaceCount;warnings.AddRange(model.Warnings);
                var exporter=new clsGLTFExporter { IncludeAnimations=false, IncludeSkinning=false, IncludeEmitters=false };
                string gltf=exporter.Export(model,delegate(string texture) {
                    byte[] png=Texture(session,texture);
                    if(png==null) warnings.Add("Missing texture: "+texture);
                    return png;
                });
                session.SaveText(path,gltf);
            }
            else
            {
                byte[] png=Texture(session,name);if(png==null) throw new FileNotFoundException("Texture not found: "+name);
                session.SaveBytes(path,png);warnings.Add("Base image only; TXI material effects are not imported.");
            }
            session.SaveText(report,new JavaScriptSerializer().Serialize(new { schema=1, game=session.GameIndex+1, resource=name, kind=kind, meshes=meshes, triangles=triangles, source=session.App.GetGame(session.GameIndex).DirectoryPath, warnings=warnings }));
            TerminalOutput.Success(kind=="model"?String.Format("Exported {0}: {1} meshes, {2} triangles.",name,meshes,triangles):"Exported texture: "+name);
            foreach(string warning in warnings) TerminalOutput.Warning(warning);
        }
    }
}
