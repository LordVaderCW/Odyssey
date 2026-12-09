// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under GNU GPL version 3 only; see LICENSE. No warranty.
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Odyssey.Classes.Global.Shared.MathFunctions;
using Odyssey.Classes.Systems.ModelSystem.Geometry;

namespace Odyssey.Classes.Systems.ModelSystem.Binary
{
    /// <summary>Reads the visible rest-pose geometry of PC KotOR MDL/MDX pairs into the SDK model representation.</summary>
    /// <remarks>Coordinates remain in game metres, Z up. This reader imports static previews, including character geometry;
    /// animation, skin bindings, supermodel animation inheritance, emitters, lights and TXI effects are not implemented.
    /// These omissions are reported in the returned document's warnings. Binary layout reference:
    /// https://github.com/OpenKotOR/PyKotor/blob/master/wiki/MDL-MDX-File-Format.md .</remarks>
    public sealed class BinaryModel
    {
        /// <summary>Owns a bounded copy of the model data section, excluding the twelve-byte wrapper.</summary>
        private readonly byte[] mdl;
        /// <summary>References the caller's read-only companion vertex data.</summary>
        private readonly byte[] mdx;
        /// <summary>Selects the 340-byte KotOR II mesh header.</summary>
        private readonly bool tsl;
        /// <summary>Maps binary name indices to node names.</summary>
        private readonly List<string> names = new List<string>();
        /// <summary>Rejects cyclic or multiply referenced node offsets.</summary>
        private readonly HashSet<int> visited = new HashSet<int>();
        /// <summary>Accumulates decoded geometry and explicit feature limitations.</summary>
        private readonly ModelDocument document = new ModelDocument();

        /// <summary>Validates the file wrapper and captures the declared data section.</summary>
        /// <param name="model">Complete MDL bytes.</param>
        /// <param name="vertices">Complete matching MDX bytes.</param>
        /// <param name="isKotOR2">True for KotOR II.</param>
        private BinaryModel(byte[] model, byte[] vertices, bool isKotOR2)
        {
            if (model == null || vertices == null) throw new ArgumentNullException("model", "Both MDL and MDX are required.");
            if (model.Length > 64 * 1024 * 1024 || vertices.Length > 64 * 1024 * 1024)
                throw new InvalidDataException("Model import supports at most 64 MiB per MDL/MDX file.");
            if (model.Length < 208 || BitConverter.ToUInt32(model, 0) != 0)
                throw new InvalidDataException("Expected a binary PC KotOR MDL file and its matching MDX.");
            uint size = BitConverter.ToUInt32(model, 4), vertexSize = BitConverter.ToUInt32(model, 8);
            if (size < 196 || size > model.Length - 12 || vertexSize > vertices.Length)
                throw new InvalidDataException("The MDL/MDX pair is truncated or does not match.");
            mdl = new byte[(int)size]; Buffer.BlockCopy(model, 12, mdl, 0, mdl.Length);
            mdx = vertices; tsl = isKotOR2;
        }

        /// <summary>Decodes a binary model without modifying either input buffer.</summary>
        /// <param name="model">The complete MDL resource.</param>
        /// <param name="vertices">Its matching MDX resource.</param>
        /// <param name="isKotOR2">Selects the game's binary mesh header layout.</param>
        /// <returns>A validated model suitable for static glTF export. Unsupported features are recorded as warnings.</returns>
        /// <exception cref="InvalidDataException">A required range, node graph or geometry value is malformed.</exception>
        public static ModelDocument Read(byte[] model, byte[] vertices, bool isKotOR2)
        { var result = ReadForInspection(model, vertices, isKotOR2); if (result.FaceCount == 0) throw new InvalidDataException("The model contains no supported visible triangles."); return result; }

        /// <summary>Reads the supported static hierarchy for inspection, including models with no supported visible triangles. Unsupported binary payloads are not editable through this projection.</summary>
        public static ModelDocument ReadForInspection(byte[] model, byte[] vertices, bool isKotOR2)
        {
            var reader = new BinaryModel(model, vertices, isKotOR2);
            reader.document.Name = reader.Text(8, 32);
            reader.document.Supermodel = reader.Text(136, 32);
            int count = reader.Count(188, 65535), table = reader.Int(184);
            Range(reader.mdl, table, (long)count * 4);
            for (int i = 0; i < count; i++) reader.names.Add(reader.Text(reader.Int(table + i * 4), 256));
            reader.document.UseExplicitParentLinks = true;
            reader.Node(reader.Int(40), null, 0);
            reader.document.Warnings.Add("Static rest-pose import: animations, skin deformation, inherited supermodel motion, lights, particles and TXI material effects are not imported.");
            reader.document.ResolveHierarchy();
            reader.document.Validate();
            return reader.document;
        }

        /// <summary>Rejects negative, overflowing or out-of-file ranges before any read or allocation.</summary>
        /// <param name="data">Buffer to validate.</param><param name="offset">Byte offset.</param><param name="size">Byte count.</param>
        private static void Range(byte[] data, long offset, long size)
        { if (offset < 0 || size < 0 || offset > data.Length || size > data.Length - offset) throw new InvalidDataException("Model data points outside its file."); }
        /// <summary>Reads a nonnegative 32-bit model offset or count.</summary><param name="p">Data-section offset.</param><returns>The integer value.</returns>
        private int Int(int p) { Range(mdl, p, 4); uint n = BitConverter.ToUInt32(mdl, p); if (n > Int32.MaxValue) throw new InvalidDataException("Invalid model offset."); return (int)n; }
        /// <summary>Reads and limits a collection count.</summary><param name="p">Count field.</param><param name="max">Supported maximum.</param><returns>The bounded count.</returns>
        private int Count(int p, int max) { int n = Int(p); if (n > max) throw new InvalidDataException("Model collection exceeds the import limit."); return n; }
        /// <summary>Reads a 16-bit index.</summary><param name="p">Data-section offset.</param><returns>The index.</returns>
        private int Short(int p) { Range(mdl, p, 2); return BitConverter.ToUInt16(mdl, p); }
        /// <summary>Reads a finite float from either model buffer.</summary><param name="b">Buffer.</param><param name="p">Byte offset.</param><returns>The finite value.</returns>
        private static float Float(byte[] b, int p) { Range(b, p, 4); float n = BitConverter.ToSingle(b, p); if (Single.IsNaN(n) || Single.IsInfinity(n)) throw new InvalidDataException("Non-finite model coordinate."); return n; }
        /// <summary>Reads a three-component vector.</summary><param name="b">Buffer.</param><param name="p">Byte offset.</param><returns>The vector.</returns>
        private static ModelVector3 Vector(byte[] b, int p) { return new ModelVector3(Float(b,p),Float(b,p+4),Float(b,p+8)); }
        /// <summary>Reads a bounded zero-terminated ASCII string.</summary><param name="p">Start.</param><param name="maximum">Maximum field length.</param><returns>The trimmed string.</returns>
        private string Text(int p, int maximum)
        {
            Range(mdl, p, 1); int length = 0;
            while (length < maximum && p + length < mdl.Length && mdl[p + length] != 0) length++;
            return Encoding.ASCII.GetString(mdl, p, length).Trim();
        }
        /// <summary>Traverses the node hierarchy and reads supported visible mesh payloads.</summary><param name="p">Node offset.</param><param name="parent">Parent name.</param><param name="depth">Current recursion depth.</param>
        private void Node(int p, ModelNode parent, int depth)
        {
            if (depth > 128 || visited.Count >= 65535 || !visited.Add(p)) throw new InvalidDataException("Cyclic or excessive model hierarchy.");
            Range(mdl, p, 80); int flags = Short(p), nameIndex = Short(p + 4);
            if (nameIndex >= names.Count) throw new InvalidDataException("Invalid model node name index.");
            var node = new ModelNode(names[nameIndex], "dummy") { ParentName = parent == null ? "NULL" : parent.Name, ParentNode = parent };
            node.LocalTransform = new ModelTransform(Vector(mdl,p+16), new ModelQuaternion(Float(mdl,p+32),Float(mdl,p+36),Float(mdl,p+40),Float(mdl,p+28)), 1.0);
            document.Nodes.Add(node);
            if ((flags & 32) != 0 && (flags & (512 | 2048)) == 0) Mesh(node, p + 80, flags);
            else if ((flags & ~1) != 0) document.Warnings.Add(node.Name + ": non-mesh effects, walkmesh or saber geometry omitted.");
            Controllers(node, p);
            int count = Count(p+48,65535), children = Int(p+44); Range(mdl,children,(long)count*4);
            for (int i=0;i<count;i++) Node(Int(children+i*4),node,depth+1);
        }
        /// <summary>Applies constant scale and visibility controllers to the stored rest pose.</summary>
        /// <param name="node">Decoded node.</param><param name="p">Binary node header.</param>
        private void Controllers(ModelNode node, int p)
        {
            int table=Int(p+56), count=Count(p+60,65535), data=Int(p+68), floats=Count(p+72,1000000);
            Range(mdl,table,(long)count*16);Range(mdl,data,(long)floats*4);
            for(int i=0;i<count;i++)
            {
                int c=table+i*16,type=Int(c),column=mdl[c+12],index=Short(c+10);
                if((type!=36&&type!=132)||column!=1)continue;
                if(index>=floats)throw new InvalidDataException("Controller value exceeds its data array.");
                float value=Float(mdl,data+index*4);
                if(type==36){var transform=node.LocalTransform;transform.Scale=new ModelVector3(value,value,value);node.LocalTransform=transform;}
                if(type==132&&node.Mesh!=null){node.Mesh.Alpha=value;if(value<=0)node.Mesh.Render=false;else if(value<1)document.Warnings.Add(node.Name+": partial alpha is not reconstructed by the static material importer.");}
            }
        }
        /// <summary>Reads visible triangle geometry, base-colour texture references and UVs; preserves skin meshes as rest-pose static geometry.</summary>
        /// <param name="node">Owning node.</param><param name="p">Mesh header offset.</param><param name="flags">Node flags.</param>
        private void Mesh(ModelNode node, int p, int flags)
        {
            int header = tsl ? 340 : 332; Range(mdl,p,header);
            if (mdl[p+313] == 0) return;
            int vertices = Short(p+304), faces = Count(p+12,1000000);
            if (vertices == 0 || faces == 0) return;
            int stride = Count(p+252,4096), offset = Int(p+(tsl?332:324));
            int position = Int(p+260); Range(mdl,p+272,4);
            int uv = BitConverter.ToInt32(mdl,p+272);
            if (stride < 12 || position > stride-12 || (uv != -1 && (uv < 0 || uv > stride-8))) throw new InvalidDataException("Invalid MDX vertex layout.");
            Range(mdx,offset,(long)vertices*stride);
            var mesh = new ModelMesh { Bitmap = Text(p+88,32), Lightmap = Text(p+120,32), Diffuse = Vector(mdl,p+60), Ambient = Vector(mdl,p+72), Shadow = mdl[p+311] != 0 };
            node.NodeType = "trimesh"; node.Mesh = mesh;
            for (int i=0;i<vertices;i++)
            {
                int v=offset+i*stride; mesh.Vertices.Add(Vector(mdx,v+position));
                if (uv >= 0) mesh.TextureVertices.Add(new ModelVector2(Float(mdx,v+uv),Float(mdx,v+uv+4)));
            }
            int table = Int(p+8); Range(mdl,table,(long)faces*32);
            for(int i=0;i<faces;i++)
            {
                int f=table+i*32, a=Short(f+26), b=Short(f+28), c=Short(f+30);
                mesh.Faces.Add(new ModelFace(a,b,c,1,uv<0?-1:a,uv<0?-1:b,uv<0?-1:c,0));
            }
            if ((flags & 64) != 0) document.Warnings.Add(node.Name + ": character skin imported in its stored rest pose, without a skeleton.");
            if ((flags & 256) != 0) document.Warnings.Add(node.Name + ": cloth motion omitted.");
        }
    }
}
