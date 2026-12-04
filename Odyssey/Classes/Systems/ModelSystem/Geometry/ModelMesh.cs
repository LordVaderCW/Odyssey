using System;
using System.IO;
using System.Collections.Generic;
using Odyssey.Classes.Global.Shared.MathFunctions;

namespace Odyssey.Classes.Systems.ModelSystem.Geometry
{
    public sealed class ModelMesh
    {
        public List<ModelVector3> Vertices { get; private set; }

        public List<ModelVector2> TextureVertices
        {
            get;
            private set;
        }

        public List<ModelFace> Faces { get; private set; }

        public List<List<ModelSkinWeight>> SkinWeights
        {
            get;
            private set;
        }

        public string Bitmap { get; set; }
        public string Lightmap { get; set; }

        public ModelVector3 Diffuse { get; set; }
        public ModelVector3 Ambient { get; set; }

        public double Alpha { get; set; }

        public bool Render { get; set; }
        public bool Shadow { get; set; }

        public ModelMesh()
        {
            Vertices = new List<ModelVector3>();
            TextureVertices = new List<ModelVector2>();
            Faces = new List<ModelFace>();

            SkinWeights =
                new List<List<ModelSkinWeight>>();

            Bitmap = string.Empty;
            Lightmap = string.Empty;

            Diffuse = ModelVector3.One;
            Ambient = ModelVector3.One;

            Alpha = 1.0;
            Render = true;
            Shadow = true;
        }

        public int VertexCount
        {
            get { return Vertices.Count; }
        }

        public int FaceCount
        {
            get { return Faces.Count; }
        }

        public int TextureVertexCount
        {
            get { return TextureVertices.Count; }
        }

        public bool HasGeometry
        {
            get
            {
                return VertexCount > 0 && FaceCount > 0;
            }
        }

        public bool HasSkinWeights
        {
            get { return SkinWeights.Count > 0; }
        }

        public void Validate()
        {
            for (int i = 0; i < Vertices.Count; i++)
            {
                if (!Vertices[i].IsFinite)
                    throw new InvalidDataException(
                        "Invalid mesh vertex at index " + i);
            }

            for (int i = 0; i < TextureVertices.Count; i++)
            {
                if (!TextureVertices[i].IsFinite)
                    throw new InvalidDataException(
                        "Invalid texture vertex at index " + i);
            }

            foreach (ModelFace face in Faces)
            {
                if (face == null)
                    throw new InvalidDataException(
                        "Null mesh face.");

                for (int corner = 0; corner < 3; corner++)
                {
                    int vertex = face.GetVertexIndex(corner);
                    int texture = face.GetTextureIndex(corner);

                    if (vertex < 0 || vertex >= VertexCount)
                        throw new InvalidDataException(
                            "Face vertex index out of range.");

                    if (TextureVertexCount > 0 &&
                        (texture < 0 ||
                         texture >= TextureVertexCount))
                    {
                        throw new InvalidDataException(
                            "Texture vertex index out of range.");
                    }
                }
            }

            if (!HasSkinWeights)
                return;

            if (SkinWeights.Count != VertexCount)
                throw new InvalidDataException(
                    "Skin weights do not match vertex count.");

            foreach (List<ModelSkinWeight> influences
                in SkinWeights)
            {
                if (influences == null ||
                    influences.Count == 0)
                {
                    throw new InvalidDataException(
                        "Vertex has no skin influences.");
                }

                double total = 0.0;

                foreach (ModelSkinWeight influence in influences)
                {
                    if (influence == null)
                        throw new InvalidDataException(
                            "Null skin influence.");

                    total += influence.Weight;
                }

                if (total <= 0.0 ||
                    double.IsInfinity(total))
                {
                    throw new InvalidDataException(
                        "Invalid total skin weight.");
                }
            }
        }

        public void NormaliseSkinWeights()
        {
            Validate();

            for (int i = 0; i < SkinWeights.Count; i++)
            {
                List<ModelSkinWeight> influences =
                    SkinWeights[i];

                double total = 0.0;

                foreach (ModelSkinWeight influence in influences)
                    total += influence.Weight;

                List<ModelSkinWeight> normalised =
                    new List<ModelSkinWeight>();

                foreach (ModelSkinWeight influence in influences)
                {
                    normalised.Add(
                        new ModelSkinWeight(
                            influence.BoneName,
                            influence.Weight / total));
                }

                SkinWeights[i] = normalised;
            }
        }

        public void GetBounds(
            out ModelVector3 minimum,
            out ModelVector3 maximum)
        {
            minimum = ModelVector3.Zero;
            maximum = ModelVector3.Zero;

            if (Vertices.Count == 0)
                return;

            minimum = Vertices[0];
            maximum = Vertices[0];

            foreach (ModelVector3 vertex in Vertices)
            {
                minimum = ModelVector3.Min(minimum, vertex);
                maximum = ModelVector3.Max(maximum, vertex);
            }
        }
    }
}