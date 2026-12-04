using System;

namespace Odyssey.Classes.Systems.ModelSystem.Geometry
{
    public sealed class ModelFace
    {
        public int VertexA { get; set; }
        public int VertexB { get; set; }
        public int VertexC { get; set; }

        public int TextureA { get; set; }
        public int TextureB { get; set; }
        public int TextureC { get; set; }

        public int SmoothingGroup { get; set; }
        public int MaterialIndex { get; set; }

        public ModelFace()
        {
            TextureA = -1;
            TextureB = -1;
            TextureC = -1;
        }

        public ModelFace(
            int vertexA,
            int vertexB,
            int vertexC,
            int smoothingGroup,
            int textureA,
            int textureB,
            int textureC,
            int materialIndex)
        {
            VertexA = vertexA;
            VertexB = vertexB;
            VertexC = vertexC;

            SmoothingGroup = smoothingGroup;

            TextureA = textureA;
            TextureB = textureB;
            TextureC = textureC;

            MaterialIndex = materialIndex;
        }

        public int GetVertexIndex(int corner)
        {
            switch (corner)
            {
                case 0: return VertexA;
                case 1: return VertexB;
                case 2: return VertexC;

                default:
                    throw new ArgumentOutOfRangeException("corner");
            }
        }

        public int GetTextureIndex(int corner)
        {
            switch (corner)
            {
                case 0: return TextureA;
                case 1: return TextureB;
                case 2: return TextureC;

                default:
                    throw new ArgumentOutOfRangeException("corner");
            }
        }

        public bool IsDegenerate
        {
            get
            {
                return VertexA == VertexB ||
                       VertexA == VertexC ||
                       VertexB == VertexC;
            }
        }

        public bool SharesSmoothingGroup(ModelFace other)
        {
            if (other == null)
                throw new ArgumentNullException("other");

            return (SmoothingGroup & other.SmoothingGroup) != 0;
        }

        public int[] ToArray()
        {
            return new int[]
            {
                VertexA,
                VertexB,
                VertexC,
                SmoothingGroup,
                TextureA,
                TextureB,
                TextureC,
                MaterialIndex
            };
        }
    }
}