// Odyssey SDK: clsBWM.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Globalization;
using Odyssey.Classes.Global.Security;
using Odyssey.Classes.Global.Shared;
using Odyssey.Classes.Systems.FileFormats;

namespace Odyssey.Classes.Systems.Walkmesh
{
    /// <summary>Provides bwm functionality in the Odyssey.Classes.Systems.Walkmesh namespace.</summary>
    public class clsBWM
    {
        #region Constants

        /// <summary>Stores the file signature.</summary>
        private const string FileSignature = "BWM V1.0";

        /// <summary>Stores the header size.</summary>
        private const int HeaderSize = 136;

        /// <summary>Stores the vertex size.</summary>
        private const int VertexSize = 12;

        /// <summary>Stores the face size.</summary>
        private const int FaceSize = 12;

        /// <summary>Stores the aabb node size.</summary>
        private const int AABBNodeSize = 44;

        /// <summary>Stores the invariant culture.</summary>
        private static readonly CultureInfo InvariantCulture =
            CultureInfo.InvariantCulture;

        /// <summary>Stores the surface materials.</summary>
        private static readonly string[] SurfaceMaterials =
        {
            "Dirt",
            "Obscuring",
            "Grass",
            "Stone",
            "Wood",
            "Water",
            "Nonwalk",
            "Transparent",
            "Carpet",
            "Metal",
            "Puddles",
            "Swamp",
            "Mud",
            "Leaves",
            "Lava",
            "BottomlessPit",
            "DeepWater",
            "Door",
            "Snow",
            "Sand"
        };

        #endregion

        #region Public Fields

        /// <summary>Stores the unk singles.</summary>
        public float[] unk_singles;

        /// <summary>Stores the vert count.</summary>
        [CLSCompliant(false)]
        public uint vert_count;

        /// <summary>Stores the verts offset.</summary>
        [CLSCompliant(false)]
        public uint verts_offset;

        /// <summary>Stores the face count.</summary>
        [CLSCompliant(false)]
        public uint face_count;

        /// <summary>Stores the faces offset.</summary>
        [CLSCompliant(false)]
        public uint faces_offset;

        /// <summary>Stores the walk type offset.</summary>
        public int WalkType_Offset;

        /// <summary>Stores the unk xyz offset.</summary>
        public int unkXYZ_offset;

        /// <summary>Stores the unk3 offset.</summary>
        public int unk3_offset;

        /// <summary>Stores the aabb offset.</summary>
        public int AABB_Offset;

        /// <summary>Stores the unk5 offset.</summary>
        public int unk5_offset;

        /// <summary>Stores the unk6 offset.</summary>
        public int unk6_offset;

        /// <summary>Stores the unk7 offset.</summary>
        public int unk7_offset;

        /// <summary>Stores the walk types.</summary>
        public int[] WalkTypes;

        /// <summary>Stores the unk5.</summary>
        public int[] unk5;

        /// <summary>Stores the unk2.</summary>
        public float[] unk2;

        /// <summary>Stores the unk3.</summary>
        public float[] unk3;

        /// <summary>Stores the unk4.</summary>
        public float[] unk4;

        /// <summary>Stores the unk6.</summary>
        public unkIntPair[] unk6;

        /// <summary>Stores the position.</summary>
        public vert Position;

        /// <summary>Stores the aabb nodes.</summary>
        public AABB_Node[] AABB_Nodes;

        /// <summary>Stores the verts.</summary>
        public vert[] verts;

        /// <summary>Stores the faces.</summary>
        public face[] faces;

        #endregion

        #region Private Fields

        /// <summary>Stores the aabb count.</summary>
        private int AABB_Count;

        /// <summary>Stores the unk int32 1.</summary>
        private int unkInt32_1;

        /// <summary>Stores the unk5 count.</summary>
        private int unk5_count;

        /// <summary>Stores the unk6 count.</summary>
        private int unk6_count;

        /// <summary>Stores the unk7 count.</summary>
        private int unk7_count;

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>clsBWM</c>.</summary>
        public clsBWM()
        {
            this.Initialize();
        }

        /// <summary>Initializes a new instance of <c>clsBWM</c>.</summary>
        /// <param name="v">The v value.</param>
        /// <param name="f">The f value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: v; f.</exception>
        public clsBWM(vert[] v, face[] f)
            : this()
        {
            if (v == null)
            {
                throw new ArgumentNullException("v");
            }

            if (f == null)
            {
                throw new ArgumentNullException("f");
            }

            this.verts = (vert[])v.Clone();

            this.faces = (face[])f.Clone();

            this.WalkTypes = new int[f.Length];

            this.UpdateCounts();

            this.ValidateGeometry();
        }

        /// <summary>Initializes a new instance of <c>clsBWM</c>.</summary>
        /// <param name="vertices">The vertices value.</param>
        /// <param name="faces">The faces value.</param>
        /// <param name="walkTypes">The walk types value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: walkTypes.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: Every face must have a walk type..</exception>
        public clsBWM(
            vert[] vertices,
            face[] faces,
            int[] walkTypes)
            : this(vertices, faces)
        {
            if (walkTypes == null)
            {
                throw new ArgumentNullException(
                    "walkTypes");
            }

            if (walkTypes.Length != faces.Length)
            {
                throw new ArgumentException(
                    "Every face must have a walk type.",
                    "walkTypes");
            }

            this.WalkTypes =
                (int[])walkTypes.Clone();
        }

        /// <summary>Initializes a new instance of <c>clsBWM</c>.</summary>
        /// <param name="filepath">The file-system path used by this operation.</param>
        /// <exception cref="ArgumentException">An explicit check fails: A walkmesh file path must be specified..</exception>
        public clsBWM(string filepath)
            : this()
        {
            if (string.IsNullOrWhiteSpace(filepath))
            {
                throw new ArgumentException(
                    "A walkmesh file path must be specified.",
                    "filepath");
            }

            using (FileStream stream =
                new FileStream(
                    filepath,
                    FileMode.Open,
                    FileAccess.Read,
                    FileShare.Read))
            {
                this.ReadFromStream(stream);
            }
        }

        /// <summary>Initializes a new instance of <c>clsBWM</c>.</summary>
        /// <param name="Data">The data bytes.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: Data.</exception>
        public clsBWM(byte[] Data)
            : this()
        {
            if (Data == null)
            {
                throw new ArgumentNullException("Data");
            }

            using (MemoryStream stream =
                new MemoryStream(Data, false))
            {
                this.ReadFromStream(stream);
            }
        }

        /// <summary>Initializes a new instance of <c>clsBWM</c>.</summary>
        /// <param name="ms">The ms value.</param>
        public clsBWM(MemoryStream ms)
            : this()
        {
            this.ReadFromStream(ms);
        }

        /// <summary>Initializes a new instance of <c>clsBWM</c>.</summary>
        /// <param name="fs">The fs used for I/O. Ownership and final position are not yet documented for this overload.</param>
        public clsBWM(FileStream fs)
            : this()
        {
            this.ReadFromStream(fs);
        }

        /// <summary>Initializes a new instance of <c>clsBWM</c>.</summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        public clsBWM(Stream stream)
            : this()
        {
            this.ReadFromStream(stream);
        }

        #endregion

        #region Initialization

        /// <summary>Initializes the current object.</summary>
        private void Initialize()
        {
            this.unk_singles = new float[14];

            this.verts = new vert[0];

            this.faces = new face[0];

            this.WalkTypes = new int[0];

            this.AABB_Nodes = new AABB_Node[0];

            this.unk5 = new int[0];

            this.unk2 = new float[0];

            this.unk3 = new float[0];

            this.unk4 = new float[0];

            this.unk6 = new unkIntPair[0];

            this.Position = new vert();

            this.vert_count = 0;

            this.face_count = 0;

            this.verts_offset = 0;

            this.faces_offset = 0;

            this.WalkType_Offset = 0;

            this.unkXYZ_offset = 0;

            this.unk3_offset = 0;

            this.AABB_Count = 0;

            this.AABB_Offset = 0;

            this.unkInt32_1 = 0;

            this.unk5_count = 0;

            this.unk5_offset = 0;

            this.unk6_count = 0;

            this.unk6_offset = 0;

            this.unk7_count = 0;

            this.unk7_offset = 0;
        }

        /// <summary>Updates counts.</summary>
        private void UpdateCounts()
        {
            this.vert_count =
                (uint)this.verts.Length;

            this.face_count =
                (uint)this.faces.Length;

            this.AABB_Count =
                this.AABB_Nodes != null
                    ? this.AABB_Nodes.Length
                    : 0;
        }

        #endregion

        #region Properties

        /// <summary>Gets the vertex count.</summary>
        public int VertexCount
        {
            get
            {
                return this.verts != null
                    ? this.verts.Length
                    : 0;
            }
        }

        /// <summary>Gets the face count.</summary>
        public int FaceCount
        {
            get
            {
                return this.faces != null
                    ? this.faces.Length
                    : 0;
            }
        }

        /// <summary>Gets the aabb count.</summary>
        public int AABBCount
        {
            get
            {
                return this.AABB_Nodes != null
                    ? this.AABB_Nodes.Length
                    : 0;
            }
        }

        /// <summary>Gets whether this object has geometry.</summary>
        public bool HasGeometry
        {
            get
            {
                return this.VertexCount > 0 &&
                       this.FaceCount > 0;
            }
        }

        /// <summary>Gets whether this object has aabb tree.</summary>
        public bool HasAABBTree
        {
            get
            {
                return this.AABBCount > 0;
            }
        }

        #endregion

        #region Binary Reading

        /// <summary>Reads from stream.</summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: stream.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: stream.</exception>
        /// <exception cref="InvalidDataException">An explicit check fails: The BWM header is incomplete..</exception>
        private void ReadFromStream(Stream stream)
        {
            if (stream == null)
            {
                throw new ArgumentNullException(
                    "stream");
            }

            if (!stream.CanRead ||
                !stream.CanSeek)
            {
                throw new ArgumentException(
                    "The walkmesh stream must support " +
                    "reading and seeking.",
                    "stream");
            }

            if (stream.Length < HeaderSize)
            {
                throw new InvalidDataException(
                    "The BWM header is incomplete.");
            }

            this.Initialize();

            // Copy into an owned stream so that disposing
            // BinaryReader does not close the caller's stream.

            using (MemoryStream buffer =
                new MemoryStream())
            {
                stream.Seek(0L, SeekOrigin.Begin);

                stream.CopyTo(buffer);

                buffer.Position = 0L;

                using (BinaryReader reader =
                    new BinaryReader(
                        buffer,
                        Encoding.ASCII))
                {
                    this.ReadHeader(reader);

                    this.ReadVertices(reader);

                    this.ReadFaces(reader);

                    this.ReadWalkTypes(reader);

                    this.ReadAABBNodes(reader);

                    this.ValidateGeometry();
                }
            }
        }

        /// <summary>Reads header.</summary>
        /// <param name="reader">The reader used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <exception cref="InvalidDataException">An explicit validation or operation check in this member fails.</exception>
        private void ReadHeader(BinaryReader reader)
        {
            string signature =
                Encoding.ASCII.GetString(
                    reader.ReadBytes(8));

            if (signature != FileSignature)
            {
                throw new InvalidDataException(
                    "Unsupported BWM file signature: " +
                    signature);
            }

            for (int i = 0; i < 13; i++)
            {
                this.unk_singles[i] =
                    reader.ReadSingle();
            }

            this.Position = ReadVertex(reader);

            this.vert_count =
                reader.ReadUInt32();

            this.verts_offset =
                reader.ReadUInt32();

            this.face_count =
                reader.ReadUInt32();

            this.faces_offset =
                reader.ReadUInt32();

            this.WalkType_Offset =
                reader.ReadInt32();

            this.unkXYZ_offset =
                reader.ReadInt32();

            this.unk3_offset =
                reader.ReadInt32();

            this.AABB_Count =
                reader.ReadInt32();

            this.AABB_Offset =
                reader.ReadInt32();

            this.unkInt32_1 =
                reader.ReadInt32();

            this.unk5_count =
                reader.ReadInt32();

            this.unk5_offset =
                reader.ReadInt32();

            this.unk6_count =
                reader.ReadInt32();

            this.unk6_offset =
                reader.ReadInt32();

            this.unk7_count =
                reader.ReadInt32();

            this.unk7_offset =
                reader.ReadInt32();

            if (this.vert_count > int.MaxValue ||
                this.face_count > int.MaxValue ||
                this.AABB_Count < 0)
            {
                throw new InvalidDataException(
                    "The BWM contains unsupported " +
                    "geometry counts.");
            }
        }

        /// <summary>Reads vertices.</summary>
        /// <param name="reader">The reader used for I/O. Ownership and final position are not yet documented for this overload.</param>
        private void ReadVertices(BinaryReader reader)
        {
            ValidateSection(
                reader.BaseStream,
                this.verts_offset,
                this.vert_count,
                VertexSize,
                "Vertices");

            this.verts =
                new vert[(int)this.vert_count];

            if (this.verts.Length == 0)
            {
                return;
            }

            reader.BaseStream.Seek(
                this.verts_offset,
                SeekOrigin.Begin);

            for (int i = 0;
                i < this.verts.Length;
                i++)
            {
                this.verts[i] =
                    ReadVertex(reader);
            }
        }

        /// <summary>Reads faces.</summary>
        /// <param name="reader">The reader used for I/O. Ownership and final position are not yet documented for this overload.</param>
        private void ReadFaces(BinaryReader reader)
        {
            ValidateSection(
                reader.BaseStream,
                this.faces_offset,
                this.face_count,
                FaceSize,
                "Faces");

            this.faces =
                new face[(int)this.face_count];

            if (this.faces.Length == 0)
            {
                return;
            }

            reader.BaseStream.Seek(
                this.faces_offset,
                SeekOrigin.Begin);

            for (int i = 0;
                i < this.faces.Length;
                i++)
            {
                this.faces[i] = new face(
                    reader.ReadInt32(),
                    reader.ReadInt32(),
                    reader.ReadInt32());
            }
        }

        /// <summary>Reads walk types.</summary>
        /// <param name="reader">The reader used for I/O. Ownership and final position are not yet documented for this overload.</param>
        private void ReadWalkTypes(BinaryReader reader)
        {
            ValidateSection(
                reader.BaseStream,
                this.WalkType_Offset,
                this.face_count,
                sizeof(int),
                "Walk types");

            this.WalkTypes =
                new int[(int)this.face_count];

            if (this.WalkTypes.Length == 0)
            {
                return;
            }

            reader.BaseStream.Seek(
                this.WalkType_Offset,
                SeekOrigin.Begin);

            for (int i = 0;
                i < this.WalkTypes.Length;
                i++)
            {
                this.WalkTypes[i] =
                    reader.ReadInt32();
            }
        }

        /// <summary>Reads aabb nodes.</summary>
        /// <param name="reader">The reader used for I/O. Ownership and final position are not yet documented for this overload.</param>
        private void ReadAABBNodes(BinaryReader reader)
        {
            ValidateSection(
                reader.BaseStream,
                this.AABB_Offset,
                this.AABB_Count,
                AABBNodeSize,
                "AABB nodes");

            this.AABB_Nodes =
                new AABB_Node[this.AABB_Count];

            if (this.AABB_Nodes.Length == 0)
            {
                return;
            }

            reader.BaseStream.Seek(
                this.AABB_Offset,
                SeekOrigin.Begin);

            for (int i = 0;
                i < this.AABB_Nodes.Length;
                i++)
            {
                AABB_Node node = new AABB_Node();

                node.BBox_Min =
                    ReadVertex(reader);

                node.BBox_Max =
                    ReadVertex(reader);

                node.LeafFacePartNumber =
                    reader.ReadInt32();

                node.Always4 =
                    reader.ReadInt32();

                node.MostSignifPlane =
                    reader.ReadInt32();

                node.LeftNodeArrayIndex =
                    reader.ReadInt32();

                node.RightNodeArrayIndex =
                    reader.ReadInt32();

                this.AABB_Nodes[i] = node;
            }
        }

        /// <summary>Reads vertex.</summary>
        /// <param name="reader">The reader used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <returns>The resulting <c>vert</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static vert ReadVertex(
            BinaryReader reader)
        {
            return new vert(
                reader.ReadSingle(),
                reader.ReadSingle(),
                reader.ReadSingle());
        }

        /// <summary>Validates section.</summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="offset">The offset value.</param>
        /// <param name="count">The count value.</param>
        /// <param name="elementSize">The element size value.</param>
        /// <param name="sectionName">The section name value.</param>
        /// <exception cref="InvalidDataException">An explicit validation or operation check in this member fails.</exception>
        private static void ValidateSection(
            Stream stream,
            long offset,
            long count,
            int elementSize,
            string sectionName)
        {
            if (count < 0)
            {
                throw new InvalidDataException(
                    sectionName +
                    " contains an invalid element count.");
            }

            if (count == 0)
            {
                return;
            }

            if (offset < HeaderSize)
            {
                throw new InvalidDataException(
                    sectionName +
                    " contains an invalid offset.");
            }

            long sectionLength =
                checked(count * elementSize);

            long sectionEnd =
                checked(offset + sectionLength);

            if (sectionEnd > stream.Length)
            {
                throw new InvalidDataException(
                    sectionName +
                    " exceeds the BWM file boundary.");
            }
        }

        #endregion

        #region Binary Writing

        /// <summary>Writes binary.</summary>
        /// <param name="filepath">The file-system path used by this operation.</param>
        /// <exception cref="ArgumentException">An explicit check fails: An output file path must be specified..</exception>
        public void WriteBinary(string filepath)
        {
            if (string.IsNullOrWhiteSpace(filepath))
            {
                throw new ArgumentException(
                    "An output file path must be specified.",
                    "filepath");
            }

            byte[] data = this.ToByteArray();

            File.WriteAllBytes(filepath, data);
        }

        /// <summary>Writes binary.</summary>
        /// <param name="destination">The destination used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: destination.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: The destination stream must be writable..</exception>
        public void WriteBinary(Stream destination)
        {
            if (destination == null)
            {
                throw new ArgumentNullException(
                    "destination");
            }

            if (!destination.CanWrite)
            {
                throw new ArgumentException(
                    "The destination stream must be writable.",
                    "destination");
            }

            byte[] data = this.ToByteArray();

            destination.Write(
                data,
                0,
                data.Length);
        }

        /// <summary>Performs the to byte array operation.</summary>
        /// <returns>The value of <c>stream.ToArray()</c>.</returns>
        /// <exception cref="InvalidDataException">An explicit check fails: The BWM header data is incomplete..</exception>
        public byte[] ToByteArray()
        {
            this.ValidateGeometry();

            this.UpdateCounts();

            if (this.unk_singles == null ||
                this.unk_singles.Length < 13)
            {
                throw new InvalidDataException(
                    "The BWM header data is incomplete.");
            }

            using (MemoryStream stream =
                new MemoryStream())
            {
                using (BinaryWriter writer =
                    new BinaryWriter(
                        stream,
                        Encoding.ASCII))
                {
                    // Reserve the complete binary header.

                    writer.Write(
                        new byte[HeaderSize]);

                    this.verts_offset =
                        checked((uint)stream.Position);

                    this.WriteVertices(writer);

                    this.faces_offset =
                        checked((uint)stream.Position);

                    this.WriteFaces(writer);

                    this.WalkType_Offset =
                        checked((int)stream.Position);

                    this.WriteWalkTypes(writer);

                    this.unkXYZ_offset =
                        checked((int)stream.Position);

                    this.WritePlaceholderVectors(writer);

                    this.unk3_offset =
                        checked((int)stream.Position);

                    this.WritePlaceholderScalars(writer);

                    this.AABB_Offset =
                        this.AABB_Count > 0
                            ? checked((int)stream.Position)
                            : 0;

                    this.WriteAABBNodes(writer);

                    // Auxiliary sections are not implemented
                    // by the original walkmesh writer.

                    this.unkInt32_1 = 0;

                    this.unk5_count = 0;

                    this.unk5_offset = 0;

                    this.unk6_count = 0;

                    this.unk6_offset = 0;

                    this.unk7_count = 0;

                    this.unk7_offset = 0;

                    stream.Position = 0L;

                    this.WriteHeader(writer);

                    writer.Flush();

                    return stream.ToArray();
                }
            }
        }

        /// <summary>Writes header.</summary>
        /// <param name="writer">The writer used for I/O. Ownership and final position are not yet documented for this overload.</param>
        private void WriteHeader(BinaryWriter writer)
        {
            writer.Write(
                Encoding.ASCII.GetBytes(
                    FileSignature));

            for (int i = 0; i < 13; i++)
            {
                writer.Write(
                    this.unk_singles[i]);
            }

            WriteVertex(
                writer,
                this.Position);

            writer.Write(this.vert_count);

            writer.Write(this.verts_offset);

            writer.Write(this.face_count);

            writer.Write(this.faces_offset);

            writer.Write(this.WalkType_Offset);

            writer.Write(this.unkXYZ_offset);

            writer.Write(this.unk3_offset);

            writer.Write(this.AABB_Count);

            writer.Write(this.AABB_Offset);

            writer.Write(this.unkInt32_1);

            writer.Write(this.unk5_count);

            writer.Write(this.unk5_offset);

            writer.Write(this.unk6_count);

            writer.Write(this.unk6_offset);

            writer.Write(this.unk7_count);

            writer.Write(this.unk7_offset);
        }

        /// <summary>Writes vertices.</summary>
        /// <param name="writer">The writer used for I/O. Ownership and final position are not yet documented for this overload.</param>
        private void WriteVertices(BinaryWriter writer)
        {
            for (int i = 0;
                i < this.verts.Length;
                i++)
            {
                WriteVertex(
                    writer,
                    this.verts[i]);
            }
        }

        /// <summary>Writes faces.</summary>
        /// <param name="writer">The writer used for I/O. Ownership and final position are not yet documented for this overload.</param>
        private void WriteFaces(BinaryWriter writer)
        {
            for (int i = 0;
                i < this.faces.Length;
                i++)
            {
                writer.Write(this.faces[i].v1);

                writer.Write(this.faces[i].v2);

                writer.Write(this.faces[i].v3);
            }
        }

        /// <summary>Writes walk types.</summary>
        /// <param name="writer">The writer used for I/O. Ownership and final position are not yet documented for this overload.</param>
        private void WriteWalkTypes(BinaryWriter writer)
        {
            for (int i = 0;
                i < this.WalkTypes.Length;
                i++)
            {
                writer.Write(
                    this.WalkTypes[i]);
            }
        }

        /// <summary>Writes placeholder vectors.</summary>
        /// <param name="writer">The writer used for I/O. Ownership and final position are not yet documented for this overload.</param>
        private void WritePlaceholderVectors(
            BinaryWriter writer)
        {
            for (int i = 0;
                i < this.faces.Length;
                i++)
            {
                writer.Write(0.0F);

                writer.Write(0.0F);

                writer.Write(0.0F);
            }
        }

        /// <summary>Writes placeholder scalars.</summary>
        /// <param name="writer">The writer used for I/O. Ownership and final position are not yet documented for this overload.</param>
        private void WritePlaceholderScalars(
            BinaryWriter writer)
        {
            for (int i = 0;
                i < this.faces.Length;
                i++)
            {
                writer.Write(0.0F);
            }
        }

        /// <summary>Writes aabb nodes.</summary>
        /// <param name="writer">The writer used for I/O. Ownership and final position are not yet documented for this overload.</param>
        private void WriteAABBNodes(
            BinaryWriter writer)
        {
            if (this.AABB_Nodes == null)
            {
                return;
            }

            for (int i = 0;
                i < this.AABB_Nodes.Length;
                i++)
            {
                AABB_Node node =
                    this.AABB_Nodes[i];

                WriteVertex(
                    writer,
                    node.BBox_Min);

                WriteVertex(
                    writer,
                    node.BBox_Max);

                writer.Write(
                    node.LeafFacePartNumber);

                writer.Write(
                    node.Always4);

                writer.Write(
                    node.MostSignifPlane);

                writer.Write(
                    node.LeftNodeArrayIndex);

                writer.Write(
                    node.RightNodeArrayIndex);
            }
        }

        /// <summary>Writes vertex.</summary>
        /// <param name="writer">The writer used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="vertex">The vertex value.</param>
        private static void WriteVertex(
            BinaryWriter writer,
            vert vertex)
        {
            writer.Write(vertex.x);

            writer.Write(vertex.y);

            writer.Write(vertex.z);
        }

        #endregion

        #region ASCII Parsing

        /// <summary>Parses ascii walk mesh.</summary>
        /// <param name="filepath">The file-system path used by this operation.</param>
        /// <exception cref="ArgumentException">An explicit check fails: An ASCII walkmesh path must be specified..</exception>
        public void ParseASCIIWalkMesh(
            string filepath)
        {
            if (string.IsNullOrWhiteSpace(filepath))
            {
                throw new ArgumentException(
                    "An ASCII walkmesh path must be specified.",
                    "filepath");
            }

            using (StreamReader reader =
                new StreamReader(filepath))
            {
                this.ParseASCIIWalkMesh(reader);
            }
        }

        /// <summary>Parses ascii walk mesh.</summary>
        /// <param name="reader">The reader value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: reader.</exception>
        /// <exception cref="InvalidDataException">An explicit validation or operation check in this member fails.</exception>
        public void ParseASCIIWalkMesh(
            TextReader reader)
        {
            if (reader == null)
            {
                throw new ArgumentNullException(
                    "reader");
            }

            this.Initialize();

            string line = reader.ReadLine();

            List<AABB_Node> aabbNodes =
                new List<AABB_Node>();

            while (line != null)
            {
                string[] values =
                    SplitValues(line);

                if (values.Length == 0 ||
                    values[0].StartsWith("#"))
                {
                    line = reader.ReadLine();

                    continue;
                }

                string keyword =
                    values[0].ToLowerInvariant();

                switch (keyword)
                {
                    case "bwm":

                        throw new InvalidDataException(
                            "The supplied file is not " +
                            "an ASCII walkmesh.");

                    case "position":

                        RequireValueCount(
                            values,
                            4,
                            "position");

                        this.Position = new vert(
                            ParseSingle(values[1]),
                            ParseSingle(values[2]),
                            ParseSingle(values[3]));

                        break;

                    case "verts":

                        RequireValueCount(
                            values,
                            2,
                            "verts");

                        this.ParseASCIIVertices(
                            reader,
                            ParseCount(values[1]));

                        break;

                    case "faces":

                        RequireValueCount(
                            values,
                            2,
                            "faces");

                        this.ParseASCIIFaces(
                            reader,
                            ParseCount(values[1]));

                        break;

                    case "aabb":

                        aabbNodes.Add(
                            ParseAABBNode(values, 1));

                        line = reader.ReadLine();

                        while (line != null)
                        {
                            string[] nodeValues =
                                SplitValues(line);

                            if (nodeValues.Length == 0 ||
                                nodeValues[0].StartsWith("#"))
                            {
                                line = reader.ReadLine();

                                continue;
                            }

                            float numericValue;

                            if (!float.TryParse(
                                nodeValues[0],
                                NumberStyles.Float,
                                InvariantCulture,
                                out numericValue))
                            {
                                break;
                            }

                            aabbNodes.Add(
                                ParseAABBNode(
                                    nodeValues,
                                    0));

                            line = reader.ReadLine();
                        }

                        // Preserve the first non-AABB line
                        // for the next parser iteration.

                        continue;

                    case "endnode":

                        this.CompleteASCIIParsing(
                            aabbNodes);

                        return;
                }

                line = reader.ReadLine();
            }

            this.CompleteASCIIParsing(
                aabbNodes);
        }

        /// <summary>Parses ascii vertices.</summary>
        /// <param name="reader">The reader value.</param>
        /// <param name="count">The count value.</param>
        private void ParseASCIIVertices(
            TextReader reader,
            int count)
        {
            this.verts = new vert[count];

            for (int i = 0; i < count; i++)
            {
                string[] values =
                    ReadRequiredValues(reader);

                RequireValueCount(
                    values,
                    3,
                    "vertex");

                this.verts[i] = new vert(
                    ParseSingle(values[0]),
                    ParseSingle(values[1]),
                    ParseSingle(values[2]));
            }
        }

        /// <summary>Parses ascii faces.</summary>
        /// <param name="reader">The reader value.</param>
        /// <param name="count">The count value.</param>
        private void ParseASCIIFaces(
            TextReader reader,
            int count)
        {
            this.faces = new face[count];

            this.WalkTypes = new int[count];

            for (int i = 0; i < count; i++)
            {
                string[] values =
                    ReadRequiredValues(reader);

                RequireValueCount(
                    values,
                    8,
                    "face");

                this.faces[i] = new face(
                    ParseInteger(values[0]),
                    ParseInteger(values[1]),
                    ParseInteger(values[2]));

                this.WalkTypes[i] =
                    ParseInteger(values[7]);
            }
        }

        /// <summary>Parses aabb node.</summary>
        /// <param name="values">The values value.</param>
        /// <param name="offset">The offset value.</param>
        /// <returns>The value of <c>node</c>.</returns>
        /// <exception cref="InvalidDataException">An explicit check fails: An ASCII AABB node is incomplete..</exception>
        private static AABB_Node ParseAABBNode(
            string[] values,
            int offset)
        {
            if (values.Length < offset + 7)
            {
                throw new InvalidDataException(
                    "An ASCII AABB node is incomplete.");
            }

            AABB_Node node = new AABB_Node();

            node.BBox_Min = new vert(
                ParseSingle(values[offset]),
                ParseSingle(values[offset + 1]),
                ParseSingle(values[offset + 2]));

            node.BBox_Max = new vert(
                ParseSingle(values[offset + 3]),
                ParseSingle(values[offset + 4]),
                ParseSingle(values[offset + 5]));

            node.LeafFacePartNumber =
                ParseInteger(values[offset + 6]);

            node.Always4 = 4;

            node.MostSignifPlane = 0;

            node.LeftNodeArrayIndex = -1;

            node.RightNodeArrayIndex = -1;

            return node;
        }

        /// <summary>Performs the complete ascii parsing operation.</summary>
        /// <param name="nodes">The nodes value.</param>
        private void CompleteASCIIParsing(
            List<AABB_Node> nodes)
        {
            this.AABB_Nodes =
                nodes.ToArray();

            if (this.AABB_Nodes.Length > 0)
            {
                this.RebuildAABBLinks();
            }

            this.UpdateCounts();

            this.ValidateGeometry();
        }

        #endregion

        #region ASCII Writing

        /// <summary>Writes ascii.</summary>
        /// <param name="filepath">The file-system path used by this operation.</param>
        /// <param name="parentname">The parentname value. The default is &quot;walk_parent&quot;.</param>
        /// <exception cref="ArgumentException">An explicit check fails: An output file path must be specified..</exception>
        public void WriteASCII(
            string filepath,
            string parentname = "walk_parent")
        {
            if (string.IsNullOrWhiteSpace(filepath))
            {
                throw new ArgumentException(
                    "An output file path must be specified.",
                    "filepath");
            }

            using (StreamWriter writer =
                new StreamWriter(
                    filepath,
                    false,
                    Encoding.ASCII))
            {
                this.WriteASCII(
                    writer,
                    parentname);
            }
        }

        /// <summary>Writes ascii.</summary>
        /// <param name="writer">The writer value.</param>
        /// <param name="parentname">The parentname value. The default is &quot;walk_parent&quot;.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: writer.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: The parent name must be a valid node name..</exception>
        public void WriteASCII(
            TextWriter writer,
            string parentname = "walk_parent")
        {
            if (writer == null)
            {
                throw new ArgumentNullException(
                    "writer");
            }

            if (string.IsNullOrWhiteSpace(parentname) ||
                parentname.IndexOfAny(
                    new char[] { ' ', '\t', '\r', '\n' }) >= 0)
            {
                throw new ArgumentException(
                    "The parent name must be a valid node name.",
                    "parentname");
            }

            this.ValidateGeometry();

            string assemblyVersion =
                typeof(clsBWM)
                    .Assembly
                    .GetName()
                    .Version
                    .ToString();

            writer.WriteLine(
                "# Written by Odyssey v" +
                assemblyVersion);

            writer.WriteLine(
                "node trimesh PWK");

            writer.WriteLine(
                "  parent " + parentname);

            writer.WriteLine(
                "  position " +
                FormatVertex(this.Position));

            writer.WriteLine(
                "  orientation 1.0 0.0 0.0 0.0");

            writer.WriteLine(
                "  wirecolor 0.694118 0.580392 0.101961");

            writer.WriteLine(
                "  multimaterial " +
                SurfaceMaterials.Length.ToString(
                    InvariantCulture));

            for (int i = 0;
                i < SurfaceMaterials.Length;
                i++)
            {
                writer.WriteLine(
                    "    " + SurfaceMaterials[i]);
            }

            writer.WriteLine(
                "  ambient 0.588 0.588 0.588");

            writer.WriteLine(
                "  diffuse 0.705882 0.0 1.0");

            writer.WriteLine(
                "  specular 0.0 0.0 0.0");

            writer.WriteLine(
                "  selfillumcolor 0.0 0.0 0.0");

            writer.WriteLine(
                "  bitmap NULL");

            writer.WriteLine(
                "  verts " +
                this.verts.Length.ToString(
                    InvariantCulture));

            for (int i = 0;
                i < this.verts.Length;
                i++)
            {
                writer.WriteLine(
                    "    " +
                    FormatVertex(this.verts[i]));
            }

            writer.WriteLine(
                "  faces " +
                this.faces.Length.ToString(
                    InvariantCulture));

            for (int i = 0;
                i < this.faces.Length;
                i++)
            {
                face currentFace =
                    this.faces[i];

                writer.WriteLine(
                    string.Format(
                        InvariantCulture,
                        "    {0} {1} {2} 1 0 0 0 {3}",
                        currentFace.v1,
                        currentFace.v2,
                        currentFace.v3,
                        this.WalkTypes[i]));
            }

            writer.WriteLine("endnode");
        }

        /// <summary>Performs the to ascii operation.</summary>
        /// <param name="parentname">The parentname value. The default is &quot;walk_parent&quot;.</param>
        /// <returns>The value of <c>builder.ToString()</c>.</returns>
        public string ToASCII(
            string parentname = "walk_parent")
        {
            StringBuilder builder =
                new StringBuilder();

            using (StringWriter writer =
                new StringWriter(
                    builder,
                    InvariantCulture))
            {
                this.WriteASCII(
                    writer,
                    parentname);
            }

            return builder.ToString();
        }

        #endregion

        #region AABB Tree Management

        /// <summary>Provides pending aabb link functionality in the Odyssey.Classes.Systems.Walkmesh namespace.</summary>
        private struct PendingAABBLink
        {
            /// <summary>Stores the parent index.</summary>
            public int ParentIndex;

            /// <summary>Stores the is left child.</summary>
            public bool IsLeftChild;

            /// <summary>Initializes a new instance of <c>PendingAABBLink</c>.</summary>
            /// <param name="parentIndex">The parent index value.</param>
            /// <param name="isLeftChild">The is left child value.</param>
            public PendingAABBLink(
                int parentIndex,
                bool isLeftChild)
            {
                this.ParentIndex = parentIndex;

                this.IsLeftChild = isLeftChild;
            }
        }

        /// <summary>Rebuilds aabb links.</summary>
        /// <exception cref="InvalidDataException">An explicit check fails: The AABB tree is incomplete..</exception>
        public void RebuildAABBLinks()
        {
            if (this.AABB_Nodes == null ||
                this.AABB_Nodes.Length == 0)
            {
                this.AABB_Count = 0;

                return;
            }

            AABB_Node[] nodes =
                (AABB_Node[])this.AABB_Nodes.Clone();

            Stack<PendingAABBLink> pending =
                new Stack<PendingAABBLink>();

            for (int i = 0; i < nodes.Length; i++)
            {
                AABB_Node node = nodes[i];

                node.LeftNodeArrayIndex = -1;

                node.RightNodeArrayIndex = -1;

                if (i > 0)
                {
                    if (pending.Count == 0)
                    {
                        throw new InvalidDataException(
                            "The AABB tree contains " +
                            "unreferenced nodes.");
                    }

                    PendingAABBLink link =
                        pending.Pop();

                    AABB_Node parent =
                        nodes[link.ParentIndex];

                    if (link.IsLeftChild)
                    {
                        parent.LeftNodeArrayIndex = i;
                    }
                    else
                    {
                        parent.RightNodeArrayIndex = i;
                    }

                    nodes[link.ParentIndex] = parent;
                }

                nodes[i] = node;

                if (node.LeafFacePartNumber == -1)
                {
                    // Push right first so that the left
                    // subtree is processed first.

                    pending.Push(
                        new PendingAABBLink(i, false));

                    pending.Push(
                        new PendingAABBLink(i, true));
                }
                else if (
                    node.LeafFacePartNumber < 0 ||
                    node.LeafFacePartNumber >=
                        this.FaceCount)
                {
                    throw new InvalidDataException(
                        "The AABB leaf references " +
                        "an invalid face.");
                }
            }

            if (pending.Count != 0)
            {
                throw new InvalidDataException(
                    "The AABB tree is incomplete.");
            }

            this.AABB_Nodes = nodes;

            this.AABB_Count = nodes.Length;
        }

        /// <summary>Gets aabb node.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>this.AABB_Nodes[index]</c>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: index.</exception>
        public AABB_Node GetAABBNode(int index)
        {
            if (index < 0 ||
                index >= this.AABBCount)
            {
                throw new ArgumentOutOfRangeException(
                    "index");
            }

            return this.AABB_Nodes[index];
        }

        #endregion

        #region Geometry Management

        /// <summary>Gets vertex.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>this.verts[index]</c>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: index.</exception>
        public vert GetVertex(int index)
        {
            if (index < 0 ||
                index >= this.VertexCount)
            {
                throw new ArgumentOutOfRangeException(
                    "index");
            }

            return this.verts[index];
        }

        /// <summary>Gets face.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>this.faces[index]</c>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: index.</exception>
        public face GetFace(int index)
        {
            if (index < 0 ||
                index >= this.FaceCount)
            {
                throw new ArgumentOutOfRangeException(
                    "index");
            }

            return this.faces[index];
        }

        /// <summary>Gets walk type.</summary>
        /// <param name="faceIndex">The face index value.</param>
        /// <returns>The value of <c>this.WalkTypes[faceIndex]</c>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: faceIndex.</exception>
        /// <exception cref="InvalidDataException">An explicit check fails: Walk type data is incomplete..</exception>
        public int GetWalkType(int faceIndex)
        {
            if (faceIndex < 0 ||
                faceIndex >= this.FaceCount)
            {
                throw new ArgumentOutOfRangeException(
                    "faceIndex");
            }

            if (this.WalkTypes == null ||
                faceIndex >= this.WalkTypes.Length)
            {
                throw new InvalidDataException(
                    "Walk type data is incomplete.");
            }

            return this.WalkTypes[faceIndex];
        }

        /// <summary>Sets walk type.</summary>
        /// <param name="faceIndex">The face index value.</param>
        /// <param name="walkType">The walk type value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: faceIndex.</exception>
        /// <exception cref="InvalidDataException">An explicit check fails: Walk type data is incomplete..</exception>
        public void SetWalkType(
            int faceIndex,
            int walkType)
        {
            if (faceIndex < 0 ||
                faceIndex >= this.FaceCount)
            {
                throw new ArgumentOutOfRangeException(
                    "faceIndex");
            }

            if (this.WalkTypes == null ||
                this.WalkTypes.Length != this.FaceCount)
            {
                throw new InvalidDataException(
                    "Walk type data is incomplete.");
            }

            this.WalkTypes[faceIndex] =
                walkType;
        }

        /// <summary>Gets face vertices.</summary>
        /// <param name="faceIndex">The face index value.</param>
        /// <returns>The resulting <c>vert[]</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public vert[] GetFaceVertices(int faceIndex)
        {
            face currentFace =
                this.GetFace(faceIndex);

            return new vert[]
            {
                this.GetVertex(currentFace.v1),

                this.GetVertex(currentFace.v2),

                this.GetVertex(currentFace.v3)
            };
        }

        /// <summary>Gets face normal.</summary>
        /// <param name="faceIndex">The face index value.</param>
        /// <returns>The resulting <c>vert</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public vert GetFaceNormal(int faceIndex)
        {
            vert[] vertices =
                this.GetFaceVertices(faceIndex);

            vert a = vertices[0];

            vert b = vertices[1];

            vert c = vertices[2];

            double ux = (double)b.x - a.x;

            double uy = (double)b.y - a.y;

            double uz = (double)b.z - a.z;

            double vx = (double)c.x - a.x;

            double vy = (double)c.y - a.y;

            double vz = (double)c.z - a.z;

            double nx = (uy * vz) - (uz * vy);

            double ny = (uz * vx) - (ux * vz);

            double nz = (ux * vy) - (uy * vx);

            double length = Math.Sqrt(
                (nx * nx) +
                (ny * ny) +
                (nz * nz));

            if (length == 0.0)
            {
                return new vert();
            }

            return new vert(
                (float)(nx / length),
                (float)(ny / length),
                (float)(nz / length));
        }

        /// <summary>Gets face center.</summary>
        /// <param name="faceIndex">The face index value.</param>
        /// <returns>The resulting <c>vert</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public vert GetFaceCenter(int faceIndex)
        {
            vert[] vertices =
                this.GetFaceVertices(faceIndex);

            return new vert(
                (float)(((double)vertices[0].x +
                    vertices[1].x +
                    vertices[2].x) / 3.0),

                (float)(((double)vertices[0].y +
                    vertices[1].y +
                    vertices[2].y) / 3.0),

                (float)(((double)vertices[0].z +
                    vertices[1].z +
                    vertices[2].z) / 3.0));
        }

        /// <summary>Gets bounds.</summary>
        /// <param name="minimum">Receives minimum when the operation returns; inspect the result before using this value.</param>
        /// <param name="maximum">Receives maximum when the operation returns; inspect the result before using this value.</param>
        public void GetBounds(
            out vert minimum,
            out vert maximum)
        {
            if (this.VertexCount == 0)
            {
                minimum = new vert();

                maximum = new vert();

                return;
            }

            minimum = this.verts[0];

            maximum = this.verts[0];

            for (int i = 1;
                i < this.verts.Length;
                i++)
            {
                vert vertex = this.verts[i];

                minimum.x =
                    Math.Min(minimum.x, vertex.x);

                minimum.y =
                    Math.Min(minimum.y, vertex.y);

                minimum.z =
                    Math.Min(minimum.z, vertex.z);

                maximum.x =
                    Math.Max(maximum.x, vertex.x);

                maximum.y =
                    Math.Max(maximum.y, vertex.y);

                maximum.z =
                    Math.Max(maximum.z, vertex.z);
            }
        }

        #endregion

        #region Geometry Validation

        /// <summary>Validates geometry.</summary>
        /// <exception cref="InvalidDataException">An explicit check fails: The walkmesh vertex array is missing.; The walkmesh face array is missing..</exception>
        public void ValidateGeometry()
        {
            if (this.verts == null)
            {
                throw new InvalidDataException(
                    "The walkmesh vertex array is missing.");
            }

            if (this.faces == null)
            {
                throw new InvalidDataException(
                    "The walkmesh face array is missing.");
            }

            if (this.WalkTypes == null ||
                this.WalkTypes.Length !=
                    this.faces.Length)
            {
                throw new InvalidDataException(
                    "Every walkmesh face must have " +
                    "a corresponding walk type.");
            }

            ValidateVertex(this.Position);

            for (int i = 0;
                i < this.verts.Length;
                i++)
            {
                ValidateVertex(this.verts[i]);
            }

            for (int i = 0;
                i < this.faces.Length;
                i++)
            {
                face currentFace =
                    this.faces[i];

                if (!this.IsValidVertexIndex(
                        currentFace.v1) ||
                    !this.IsValidVertexIndex(
                        currentFace.v2) ||
                    !this.IsValidVertexIndex(
                        currentFace.v3))
                {
                    throw new InvalidDataException(
                        string.Format(
                            InvariantCulture,
                            "Face {0} references " +
                            "an invalid vertex.",
                            i));
                }
            }
        }

        /// <summary>Evaluates the IsValidVertexIndex predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>index &gt;= 0 &amp;&amp; index &lt; this.VertexCount</c>.</returns>
        public bool IsValidVertexIndex(int index)
        {
            return index >= 0 &&
                   index < this.VertexCount;
        }

        /// <summary>Validates vertex.</summary>
        /// <param name="vertex">The vertex value.</param>
        /// <exception cref="InvalidDataException">An explicit validation or operation check in this member fails.</exception>
        private static void ValidateVertex(
            vert vertex)
        {
            if (float.IsNaN(vertex.x) ||
                float.IsNaN(vertex.y) ||
                float.IsNaN(vertex.z) ||
                float.IsInfinity(vertex.x) ||
                float.IsInfinity(vertex.y) ||
                float.IsInfinity(vertex.z))
            {
                throw new InvalidDataException(
                    "The walkmesh contains " +
                    "invalid vertex coordinates.");
            }
        }

        #endregion

        #region ASCII Utilities

        /// <summary>Performs the split values operation.</summary>
        /// <param name="source">The source value.</param>
        /// <returns>The resulting <c>string[]</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static string[] SplitValues(
            string source)
        {
            if (string.IsNullOrWhiteSpace(source))
            {
                return new string[0];
            }

            return source.Split(
                new char[] { ' ', '\t' },
                StringSplitOptions.RemoveEmptyEntries);
        }

        /// <summary>Reads required values.</summary>
        /// <param name="reader">The reader value.</param>
        /// <returns>The value of <c>values</c>.</returns>
        /// <exception cref="EndOfStreamException">An explicit check fails: Unexpected end of ASCII walkmesh..</exception>
        private static string[] ReadRequiredValues(
            TextReader reader)
        {
            string line;

            while ((line = reader.ReadLine()) != null)
            {
                string[] values =
                    SplitValues(line);

                if (values.Length == 0 ||
                    values[0].StartsWith("#"))
                {
                    continue;
                }

                return values;
            }

            throw new EndOfStreamException(
                "Unexpected end of ASCII walkmesh.");
        }

        /// <summary>Performs the require value count operation.</summary>
        /// <param name="values">The values value.</param>
        /// <param name="minimumCount">The minimum count value.</param>
        /// <param name="section">The section value.</param>
        /// <exception cref="InvalidDataException">An explicit validation or operation check in this member fails.</exception>
        private static void RequireValueCount(
            string[] values,
            int minimumCount,
            string section)
        {
            if (values.Length < minimumCount)
            {
                throw new InvalidDataException(
                    "Invalid value count in ASCII " +
                    "walkmesh section: " +
                    section);
            }
        }

        /// <summary>Parses single.</summary>
        /// <param name="value">The value value.</param>
        /// <returns>The value of <c>result</c>.</returns>
        /// <exception cref="InvalidDataException">An explicit validation or operation check in this member fails.</exception>
        private static float ParseSingle(string value)
        {
            float result;

            if (!float.TryParse(
                value,
                NumberStyles.Float,
                InvariantCulture,
                out result))
            {
                throw new InvalidDataException(
                    "Invalid floating-point value: " +
                    value);
            }

            if (float.IsNaN(result) ||
                float.IsInfinity(result))
            {
                throw new InvalidDataException(
                    "Non-finite floating-point value: " +
                    value);
            }

            return result;
        }

        /// <summary>Parses integer.</summary>
        /// <param name="value">The value value.</param>
        /// <returns>The value of <c>result</c>.</returns>
        /// <exception cref="InvalidDataException">An explicit validation or operation check in this member fails.</exception>
        private static int ParseInteger(string value)
        {
            int result;

            if (!int.TryParse(
                value,
                NumberStyles.Integer,
                InvariantCulture,
                out result))
            {
                throw new InvalidDataException(
                    "Invalid integer value: " +
                    value);
            }

            return result;
        }

        /// <summary>Parses count.</summary>
        /// <param name="value">The value value.</param>
        /// <returns>The value of <c>count</c>.</returns>
        /// <exception cref="InvalidDataException">An explicit validation or operation check in this member fails.</exception>
        private static int ParseCount(string value)
        {
            int count = ParseInteger(value);

            if (count < 0)
            {
                throw new InvalidDataException(
                    "A walkmesh element count " +
                    "cannot be negative.");
            }

            return count;
        }

        /// <summary>Formats vertex.</summary>
        /// <param name="vertex">The vertex value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static string FormatVertex(
            vert vertex)
        {
            return string.Format(
                InvariantCulture,
                "{0:R} {1:R} {2:R}",
                vertex.x,
                vertex.y,
                vertex.z);
        }

        #endregion

        #region Overrides

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public override string ToString()
        {
            return string.Format(
                InvariantCulture,
                "BWM: {0} vertices, {1} faces, " +
                "{2} AABB nodes",
                this.VertexCount,
                this.FaceCount,
                this.AABBCount);
        }

        #endregion

        #region Structures

        /// <summary>Provides vert functionality in the Odyssey.Classes.Systems.Walkmesh namespace.</summary>
        [Serializable]
        public struct vert
        {
            /// <summary>Stores the x.</summary>
            public float x;

            /// <summary>Stores the y.</summary>
            public float y;

            /// <summary>Stores the z.</summary>
            public float z;

            /// <summary>Initializes a new instance of <c>vert</c>.</summary>
            /// <param name="x">The x value.</param>
            /// <param name="y">The y value.</param>
            /// <param name="z">The z value.</param>
            public vert(
                float x,
                float y,
                float z)
            {
                this.x = x;

                this.y = y;

                this.z = z;
            }

            /// <summary>Returns the text representation of this object.</summary>
            /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
            public override string ToString()
            {
                return string.Format(
                    CultureInfo.InvariantCulture,
                    "{0:R}, {1:R}, {2:R}",
                    this.x,
                    this.y,
                    this.z);
            }
        }

        /// <summary>Provides face functionality in the Odyssey.Classes.Systems.Walkmesh namespace.</summary>
        [Serializable]
        public struct face
        {
            /// <summary>Stores the v1.</summary>
            public int v1;

            /// <summary>Stores the v2.</summary>
            public int v2;

            /// <summary>Stores the v3.</summary>
            public int v3;

            /// <summary>Initializes a new instance of <c>face</c>.</summary>
            /// <param name="v1">The v1 value.</param>
            /// <param name="v2">The v2 value.</param>
            /// <param name="v3">The v3 value.</param>
            public face(
                int v1,
                int v2,
                int v3)
            {
                this.v1 = v1;

                this.v2 = v2;

                this.v3 = v3;
            }

            /// <summary>Returns the text representation of this object.</summary>
            /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
            public override string ToString()
            {
                return string.Format(
                    CultureInfo.InvariantCulture,
                    "{0}, {1}, {2}",
                    this.v1,
                    this.v2,
                    this.v3);
            }
        }

        /// <summary>Provides unk int pair functionality in the Odyssey.Classes.Systems.Walkmesh namespace.</summary>
        [Serializable]
        public struct unkIntPair
        {
            /// <summary>Stores the int1.</summary>
            public int int1;

            /// <summary>Stores the int2.</summary>
            public int int2;

            /// <summary>Initializes a new instance of <c>unkIntPair</c>.</summary>
            /// <param name="int1">The int1 value.</param>
            /// <param name="int2">The int2 value.</param>
            public unkIntPair(
                int int1,
                int int2)
            {
                this.int1 = int1;

                this.int2 = int2;
            }
        }

        /// <summary>Provides aabb node functionality in the Odyssey.Classes.Systems.Walkmesh namespace.</summary>
        [Serializable]
        public struct AABB_Node
        {
            /// <summary>Stores the b box min.</summary>
            public vert BBox_Min;

            /// <summary>Stores the b box max.</summary>
            public vert BBox_Max;

            /// <summary>Stores the leaf face part number.</summary>
            public int LeafFacePartNumber;

            /// <summary>Stores the left node array index.</summary>
            public int LeftNodeArrayIndex;

            /// <summary>Stores the right node array index.</summary>
            public int RightNodeArrayIndex;

            /// <summary>Stores the always4.</summary>
            public int Always4;

            /// <summary>Stores the most signif plane.</summary>
            public int MostSignifPlane;

            /// <summary>Gets whether the leaf condition holds. Detailed conditions are not yet documented.</summary>
            public bool IsLeaf
            {
                get
                {
                    return this.LeafFacePartNumber >= 0;
                }
            }

            /// <summary>Gets whether the branch condition holds. Detailed conditions are not yet documented.</summary>
            public bool IsBranch
            {
                get
                {
                    return this.LeafFacePartNumber == -1;
                }
            }

            /// <summary>Gets the center.</summary>
            public vert Center
            {
                get
                {
                    return new vert(
                        (float)(((double)this.BBox_Min.x +
                            this.BBox_Max.x) / 2.0),

                        (float)(((double)this.BBox_Min.y +
                            this.BBox_Max.y) / 2.0),

                        (float)(((double)this.BBox_Min.z +
                            this.BBox_Max.z) / 2.0));
                }
            }

            /// <summary>Gets the size.</summary>
            public vert Size
            {
                get
                {
                    return new vert(
                        this.BBox_Max.x -
                            this.BBox_Min.x,

                        this.BBox_Max.y -
                            this.BBox_Min.y,

                        this.BBox_Max.z -
                            this.BBox_Min.z);
                }
            }

            /// <summary>Performs the contains operation.</summary>
            /// <param name="point">The point value.</param>
            /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
            public bool Contains(vert point)
            {
                return
                    point.x >= this.BBox_Min.x &&
                    point.x <= this.BBox_Max.x &&

                    point.y >= this.BBox_Min.y &&
                    point.y <= this.BBox_Max.y &&

                    point.z >= this.BBox_Min.z &&
                    point.z <= this.BBox_Max.z;
            }
        }

        #endregion
    }
    
    /// <summary>Provides walk mesh loader functionality in the Odyssey.Classes.Systems.Walkmesh namespace.</summary>
    public static class WalkMeshLoader
    {
        /// <summary>Loads walk mesh.</summary>
        /// <param name="gameDirectory">The root directory of the selected game installation.</param>
        /// <param name="resourceName">The resource name value.</param>
        /// <param name="extension">The extension value. The default is &quot;wok&quot;.</param>
        /// <returns>The resulting <c>clsBWM</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: Unknown resource extension..</exception>
        /// <exception cref="FileNotFoundException">An explicit validation or operation check in this member fails.</exception>
        public static clsBWM LoadWalkMesh(
            string gameDirectory,
            string resourceName,
            string extension = "wok")
        {
            string keyPath = Path.Combine(
                gameDirectory,
                "chitin.key");

            clsChitinKey chitinKey =
                new clsChitinKey(keyPath);

            int resourceType =
                ResourceTypeRegistry.GetResourceType(
                    extension);

            if (resourceType < 0)
            {
                throw new ArgumentException(
                    "Unknown resource extension.",
                    "extension");
            }

            int resourceID;

            if (!chitinKey.TryFindResourceID(
                resourceName,
                resourceType,
                out resourceID))
            {
                throw new FileNotFoundException(
                    resourceName + "." + extension +
                    " could not be located in chitin.key.");
            }

            BIFFEntry bifEntry =
                chitinKey.GetBifEntryForResource(
                    resourceID);

            string archivePath =
                bifEntry.GetFullPath(
                    gameDirectory);

            using (BIFFArchive archive =
                new BIFFArchive(archivePath))
            {
                byte[] resourceData =
                    archive.GetResourceDataByID(
                        resourceID);

                return new clsBWM(
                    resourceData);
            }
        }
    }


}
