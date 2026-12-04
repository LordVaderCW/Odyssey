// Odyssey SDK: ModelFace.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;

namespace Odyssey.Classes.Systems.ModelSystem.Geometry
{
    /// <summary>Provides model face functionality in the Odyssey.Classes.Systems.ModelSystem.Geometry namespace.</summary>
    public sealed class ModelFace
    {
        /// <summary>Gets or sets the vertex a.</summary>
        public int VertexA { get; set; }
        /// <summary>Gets or sets the vertex b.</summary>
        public int VertexB { get; set; }
        /// <summary>Gets or sets the vertex c.</summary>
        public int VertexC { get; set; }

        /// <summary>Gets or sets the texture a.</summary>
        public int TextureA { get; set; }
        /// <summary>Gets or sets the texture b.</summary>
        public int TextureB { get; set; }
        /// <summary>Gets or sets the texture c.</summary>
        public int TextureC { get; set; }

        /// <summary>Gets or sets the smoothing group.</summary>
        public int SmoothingGroup { get; set; }
        /// <summary>Gets or sets the material index.</summary>
        public int MaterialIndex { get; set; }

        /// <summary>Initializes a new instance of <c>ModelFace</c>.</summary>
        public ModelFace()
        {
            TextureA = -1;
            TextureB = -1;
            TextureC = -1;
        }

        /// <summary>Initializes a new instance of <c>ModelFace</c>.</summary>
        /// <param name="vertexA">The vertex a value.</param>
        /// <param name="vertexB">The vertex b value.</param>
        /// <param name="vertexC">The vertex c value.</param>
        /// <param name="smoothingGroup">The smoothing group value.</param>
        /// <param name="textureA">The texture a value.</param>
        /// <param name="textureB">The texture b value.</param>
        /// <param name="textureC">The texture c value.</param>
        /// <param name="materialIndex">The material index value.</param>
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

        /// <summary>Gets vertex index.</summary>
        /// <param name="corner">The corner value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: corner.</exception>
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

        /// <summary>Gets texture index.</summary>
        /// <param name="corner">The corner value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: corner.</exception>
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

        /// <summary>Gets whether the degenerate condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsDegenerate
        {
            get
            {
                return VertexA == VertexB ||
                       VertexA == VertexC ||
                       VertexB == VertexC;
            }
        }

        /// <summary>Performs the shares smoothing group operation.</summary>
        /// <param name="other">The other value.</param>
        /// <returns>The value of <c>(SmoothingGroup &amp; other.SmoothingGroup) != 0</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: other.</exception>
        public bool SharesSmoothingGroup(ModelFace other)
        {
            if (other == null)
                throw new ArgumentNullException("other");

            return (SmoothingGroup & other.SmoothingGroup) != 0;
        }

        /// <summary>Performs the to array operation.</summary>
        /// <returns>The resulting <c>int[]</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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