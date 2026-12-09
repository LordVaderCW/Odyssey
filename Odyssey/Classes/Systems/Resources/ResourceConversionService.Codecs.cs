// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Xml;
using System.Xml.Linq;
using Odyssey.Classes.Systems.Diagnostics;
using Odyssey.Classes.Systems.Editor.Archives;
using Odyssey.Classes.Systems.Editor.Dialogue;
using Odyssey.Classes.Systems.Editor.GFF;
using Odyssey.Classes.Systems.Editor.Models;
using Odyssey.Classes.Systems.Editor.Modules;
using Odyssey.Classes.Systems.Editor.Textures;
using Odyssey.Classes.Systems.Editor.TwoDA;
using Odyssey.Classes.Systems.Editor.Walkmesh;
using Odyssey.Classes.Systems.FileFormats;
using Odyssey.Classes.Systems.ModelSystem;
using Odyssey.Classes.Systems.ModelSystem.ASCII;
using Odyssey.Classes.Systems.ModelSystem.Binary;
using Odyssey.Classes.Systems.ModelSystem.Export;
using Odyssey.Classes.Systems.SoundSystem.Resources;

namespace Odyssey.Classes.Systems.Resources
{
    public static partial class ResourceConversionService
    {
        /// <summary>Detects a conversion family from a known extension. XML/JSON/CSV need the selected resource family to remove ambiguity.</summary>
        public static string CategoryFor(string path)
        {
            string ext = Path.GetExtension(path).ToLowerInvariant();
            if (new[] { ".tpc",".tga",".dds",".png",".jpg",".jpeg",".bmp" }.Contains(ext)) return "Texture";
            if (new[] { ".mdl",".ascii" }.Contains(ext)) return "Model";
            if (new[] { ".wok",".pwk",".dwk",".bwm" }.Contains(ext)) return "Walkmesh";
            if (new[] { ".gff",".utc",".uti",".utp",".utd",".utm",".uts",".utt",".utw",".ute",".are",".git",".ifo",".dlg",".jrl",".fac",".gui",".bic" }.Contains(ext)) return "GFF";
            if (new[] { ".2da",".tsv" }.Contains(ext)) return "Table";
            if (ext == ".tlk") return "TLK";
            if (new[] { ".mod",".erf",".rim",".sav",".hak" }.Contains(ext)) return "Archive";
            if (new[] { ".wav",".mp3",".mp2",".mp1",".ogg" }.Contains(ext)) return "Audio";
            if (ext == ".lyt") return "Layout";
            return "Unknown";
        }
        private static XElement Xml(byte[] bytes)
        { using (var stream = new MemoryStream(bytes,false)) using (var reader = XmlReader.Create(stream,new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit,XmlResolver = null,MaxCharactersInDocument = 67108864 })) return XElement.Load(reader); }
        private static byte[] XmlBytes(XElement root)
        { using (var stream = new MemoryStream()) { using (var writer = XmlWriter.Create(stream,new XmlWriterSettings { Encoding = new UTF8Encoding(false),Indent = true,NewLineHandling = NewLineHandling.Entitize })) root.WriteTo(writer); return stream.ToArray(); } }
        private static Dictionary<string,byte[]> ConvertResource(string path,byte[] bytes,ResourceConversionOptions options,Func<string,byte[]> companion,List<string> notes,CancellationToken cancel,out string category)
        {
            string targetCategory = options.Target.Split(':')[0],format = options.Target.Split(':')[1],ext = Path.GetExtension(path).ToLowerInvariant(),stem = Path.GetFileNameWithoutExtension(path); category = CategoryFor(path);
            if (category == "Unknown" && new[] { ".xml",".json",".csv" }.Contains(ext)) category = options.Category == "Auto" ? targetCategory : options.Category;
            if (category == "Unknown") throw new NotSupportedException("No conversion codec is registered for " + ext + ".");
            if (options.Category != "Auto" && category != options.Category) throw new InvalidDataException("Source does not belong to selected category " + options.Category + ".");
            if (category != targetCategory) throw new InvalidDataException("Cannot convert " + category + " into " + options.Target + ". Choose a matching resource family.");
            int game = options.SourceGame >= 0 ? options.SourceGame : options.TargetGame; var outputs = new Dictionary<string,byte[]>(StringComparer.OrdinalIgnoreCase); Action<string,byte[]> add = (extension,data) => outputs.Add(stem + "." + extension.ToLowerInvariant(),data);
            switch (category) {
                case "Texture":
                    string txi = Path.ChangeExtension(path,".txi"); var texture = TextureDocument.Load(bytes,Path.GetFileName(path),game,true,ext != ".tpc" && File.Exists(txi) ? companion(txi) : null); byte[] image = texture.Serialize(format); add(format == "JPEG" ? "jpg" : format,image); foreach (var pair in texture.Companions(stem + "." + format.ToLowerInvariant(),format)) outputs.Add(pair.Key,pair.Value);
                    TextureCodec.Decode(image,stem + "." + (format == "JPEG" ? "jpg" : format.ToLowerInvariant())); notes.Add("Texture faces, mip levels and TXI are preserved where the target supports them; unsupported combinations fail. JPEG and newly encoded block compression are lossy."); if (options.Validate) { var report = texture.Validate(); notes.AddRange(report.Warnings); notes.AddRange(report.SkippedChecks.Select(n => "Not checked: " + n)); } break;
                case "Table":
                    using (var table = TwoDaDocument.Load(bytes,Path.GetFileName(path),game,true)) { var target = (TwoDaFormat)Enum.Parse(typeof(TwoDaFormat),format); string extension = target == TwoDaFormat.Binary || target == TwoDaFormat.Text ? "2da" : format.ToLowerInvariant(); byte[] data = table.Serialize(target); using (var checkedTable = TwoDaDocument.Load(data,stem + "." + extension,game,true)) { } add(extension,data); }
                    notes.Add("Row labels, headings and cell values are converted. Referenced game table IDs are not remapped."); break;
                case "GFF":
                    clsGFF model = ext == ".xml" ? GffInterchange.FromXml(Encoding.UTF8.GetString(bytes),game) : ext == ".json" ? GffInterchange.FromJson(Encoding.UTF8.GetString(bytes),game) : new clsGFF(bytes,game,false); model.ValidateStructures(); string fileType = model.FileType.Trim();
                    if (format == "Binary") add(fileType,ext == ".xml" || ext == ".json" ? model.ToByteArray(fileType,false) : bytes);
                    else add(format,Encoding.UTF8.GetBytes(format == "Xml" ? GffInterchange.ToXml(model,fileType) : GffInterchange.ToJson(model,fileType)));
                    notes.Add("Typed fields, structures, aliases and localized strings are retained. Resource references and game-specific semantics are unchanged."); break;
                case "TLK":
                    TalkTableDocument tableDocument;
                    if (ext == ".tlk") tableDocument = TalkTableDocument.Load(bytes,Path.GetFileName(path),game,true);
                    else { var data = ext == ".xml" ? TalkTableInterchange.FromXml(Encoding.UTF8.GetString(bytes),0) : ext == ".csv" ? TalkTableInterchange.FromCsv(Encoding.UTF8.GetString(bytes),0) : throwFormat(); tableDocument = TalkTableDocument.Create(stem + ".tlk",game,data.LanguageId); try { TalkTableInterchange.Import(tableDocument,data,false); } catch { tableDocument.Dispose(); throw; } }
                    using (tableDocument) { var data = TalkTableInterchange.Capture(tableDocument.Editor,null); add(format == "Binary" ? "tlk" : format,format == "Binary" ? tableDocument.GetBytes() : Encoding.UTF8.GetBytes(format == "Xml" ? TalkTableInterchange.ToXml(data) : TalkTableInterchange.ToCsv(data))); }
                    notes.Add("Language, StringRefs, flags and sound metadata are retained. Interchange indices must form a complete table; legacy input defaults to language 0."); break;
                case "Archive":
                    var archive = ArchiveDocument.Load(bytes,Path.GetFileName(path),true); byte[] converted = archive.Serialize(format); ArchiveDocument.Load(converted,stem + "." + format.ToLowerInvariant(),true); add(format,converted); notes.Add("Entry bytes are preserved. Unsupported type widths or localized-header conversions are rejected; unreferenced padding may change."); break;
                case "Walkmesh":
                    var walkmesh = WalkmeshDocument.Load(bytes,Path.GetFileName(path),game,true); add("ascii",Encoding.GetEncoding(1252).GetBytes(walkmesh.ExportAscii(stem))); notes.Add("One-way ASCII geometry export. Binary acceleration tables and game room-transition behaviour are not represented as a round-trip archive."); break;
                case "Layout":
                    byte[] layoutBytes = bytes;
                    if (ext == ".xml") { var xml = Xml(bytes); if (xml.Name != "OdysseyLayout" || (int?)xml.Attribute("schemaVersion") != 1 || xml.Element("Source") == null) throw new InvalidDataException("Expected OdysseyLayout XML schema version 1."); layoutBytes = Encoding.GetEncoding(1252,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback).GetBytes(xml.Element("Source").Value); }
                    AreaLayout.Parse(layoutBytes); if (format == "LYT") add("lyt",layoutBytes); else add("xml",XmlBytes(new XElement("OdysseyLayout",new XAttribute("schemaVersion",1),new XElement("Source",Encoding.GetEncoding(1252).GetString(layoutBytes)))));
                    notes.Add("XML preserves editable original LYT source text, including comments, unknown lines and line endings."); break;
                case "Audio":
                    var sound = clsSoundFormatInspector.InspectSound(bytes); if (!sound.IsKnownFormat || !sound.IsValid || sound.EndOffset > bytes.Length) throw new InvalidDataException("No recognized bounded audio payload was found."); add(sound.FileExtension.TrimStart('.'),bytes.Skip(sound.DataOffset).Take(sound.DataSize).ToArray()); notes.Add("Removed the detected container wrapper; encoded audio bytes were not transcoded. Playback and audio decoding were not tested."); break;
                case "Model":
                    bool binary = bytes.Length >= 4 && BitConverter.ToUInt32(bytes,0) == 0; if (binary && options.SourceGame < 0) throw new ArgumentException("Select the source game explicitly for binary models; a target selection alone cannot identify their source format."); byte[] mdx = binary ? companion(Path.ChangeExtension(path,".mdx")) : null;
                    if (format == "GLTF") { if (binary && game < 0) throw new ArgumentException("Select the source game for binary models."); var geometry = binary ? BinaryModel.ReadForInspection(bytes,mdx,game == 1) : ModelSourceDocument.Load(bytes,Path.GetFileName(path),game,true).ReadModel(); add("gltf",Encoding.UTF8.GetBytes(new clsGLTFExporter().Export(geometry,null))); notes.Add("Preview glTF exports SDK-inspected geometry without resolved textures. Engine effects and game behaviour are outside this export."); }
                    else if (format == "ASCII" && !binary) { ModelSourceDocument.Load(bytes,Path.GetFileName(path),game,true); add("ascii",bytes); notes.Add("ASCII model source retained without recompilation."); }
                    else if (format == "Binary" && binary) { if (game < 0) throw new ArgumentException("Select the source game for binary models."); BinaryModel.ReadForInspection(bytes,mdx,game == 1); add("mdl",bytes); add("mdx",mdx); notes.Add("Existing binary MDL/MDX pair retained without recompilation."); }
                    else {
                        if (String.IsNullOrWhiteSpace(options.ModelBuildDirectory)) throw new ArgumentException("Set the model conversion evidence directory in conversion properties."); ResourceImportService.NoLinks(options.ModelBuildDirectory); if (options.EnsureWritableOutput != null) options.EnsureWritableOutput(options.ModelBuildDirectory);
                        var dependencies = new Dictionary<string,byte[]>(StringComparer.OrdinalIgnoreCase); if (!String.IsNullOrWhiteSpace(options.ModelDependencyDirectory)) foreach (var dependency in ResourceImportService.ListDirectory(options.ModelDependencyDirectory,false,cancel).Where(i => new[] { ".mdl",".mdx" }.Contains(Path.GetExtension(i.Path).ToLowerInvariant()))) dependencies.Add(Path.GetFileName(dependency.Path),companion(dependency.Path));
                        var result = ModelConversionService.Convert(new ModelConversionProfile { Executable = options.ModelExecutable,TimeoutSeconds = options.ModelTimeoutSeconds },bytes,mdx,Path.GetFileName(path),game,options.ModelBuildDirectory,dependencies,cancel); cancel.ThrowIfCancellationRequested(); if (!result.Success) throw new InvalidDataException(result.Log); add(binary ? "ascii" : "mdl",ResourceImportService.Read(result.ModelPath,64*1024*1024)); if (!binary) add("mdx",ResourceImportService.Read(result.MdxPath,64*1024*1024)); notes.Add(result.Log); notes.Add("Retained conversion evidence: " + result.DirectoryPath);
                    } break;
                default: throw new NotSupportedException(category);
            }
            if (options.Validate) foreach (var output in outputs) { var report = ResourceHeaderInspector.Inspect(output.Key,output.Value); if (report.Errors.Count > 0) throw new InvalidDataException(String.Join("; ",report.Errors.ToArray())); notes.AddRange(report.SkippedChecks.Select(message => "Not checked: " + message)); notes.AddRange(report.Warnings); }
            else notes.Add("Optional output header checks were disabled. Codec parse/serialization checks still run.");
            notes.Add("Game runtime behaviour was not tested."); return outputs;
        }
        private static TalkTableData throwFormat() { throw new InvalidDataException("TLK conversion accepts binary TLK or SDK XML/CSV."); }
    }
}
