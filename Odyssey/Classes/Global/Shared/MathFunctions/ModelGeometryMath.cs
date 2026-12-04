// Odyssey SDK: ModelGeometryMath.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Collections.Generic;

namespace Odyssey.Classes.Global.Shared.MathFunctions
{
    /// <summary>Provides model geometry math functionality in the Odyssey.Classes.Global.Shared.MathFunctions namespace.</summary>
    public static class ModelGeometryMath
    {
        /// <summary>Calculates face normal.</summary>
        /// <param name="a">The a value.</param>
        /// <param name="b">The b value.</param>
        /// <param name="c">The c value.</param>
        /// <returns>The value of <c>ModelVector3.Cross( b - a, c - a)</c>.</returns>
        public static ModelVector3 CalculateFaceNormal(
            ModelVector3 a,
            ModelVector3 b,
            ModelVector3 c)
        {
            return ModelVector3.Cross(
                b - a,
                c - a);
        }

        /// <summary>Calculates triangle area.</summary>
        /// <param name="a">The a value.</param>
        /// <param name="b">The b value.</param>
        /// <param name="c">The c value.</param>
        /// <returns>The value of <c>CalculateFaceNormal(a, b, c).Length * 0.5</c>.</returns>
        public static double CalculateTriangleArea(
            ModelVector3 a,
            ModelVector3 b,
            ModelVector3 c)
        {
            return CalculateFaceNormal(a, b, c).Length * 0.5;
        }

        /// <summary>Performs the normalise normal operation.</summary>
        /// <param name="normal">The normal value.</param>
        /// <param name="fallback">The fallback value.</param>
        /// <returns>The resulting <c>ModelVector3</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static ModelVector3 NormaliseNormal(
            ModelVector3 normal,
            ModelVector3 fallback)
        {
            if (normal.LengthSquared > 0.0)
                return normal.Normalized();

            if (fallback.LengthSquared > 0.0)
                return fallback.Normalized();

            return ModelVector3.UnitZ;
        }

        /// <summary>Calculates corner normals.</summary>
        /// <param name="vertices">The vertices value.</param>
        /// <param name="triangles">The triangles value.</param>
        /// <param name="smoothingGroups">The smoothing groups value.</param>
        /// <returns>The value of <c>result</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: vertices; triangles; smoothingGroups.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: Triangle and smoothing-group counts differ.; Invalid triangle..</exception>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: triangles.</exception>
        public static ModelVector3[] CalculateCornerNormals(
            IList<ModelVector3> vertices,
            IList<int[]> triangles,
            IList<int> smoothingGroups)
        {
            if (vertices == null)
                throw new ArgumentNullException("vertices");

            if (triangles == null)
                throw new ArgumentNullException("triangles");

            if (smoothingGroups == null)
                throw new ArgumentNullException(
                    "smoothingGroups");

            if (triangles.Count != smoothingGroups.Count)
                throw new ArgumentException(
                    "Triangle and smoothing-group counts differ.");

            ModelVector3[] faceNormals =
                new ModelVector3[triangles.Count];

            List<int>[] incident =
                new List<int>[vertices.Count];

            for (int i = 0; i < triangles.Count; i++)
            {
                int[] face = triangles[i];

                if (face == null || face.Length != 3)
                    throw new ArgumentException(
                        "Invalid triangle.");

                for (int corner = 0; corner < 3; corner++)
                {
                    int vertex = face[corner];

                    if (vertex < 0 ||
                        vertex >= vertices.Count)
                    {
                        throw new ArgumentOutOfRangeException(
                            "triangles");
                    }

                    if (incident[vertex] == null)
                        incident[vertex] = new List<int>();

                    if (corner == 0 ||
                        (vertex != face[0] &&
                        (corner != 2 || vertex != face[1])))
                    {
                        incident[vertex].Add(i);
                    }
                }

                faceNormals[i] = CalculateFaceNormal(
                    vertices[face[0]],
                    vertices[face[1]],
                    vertices[face[2]]);
            }

            Dictionary<int, ModelVector3>[] cache =
                new Dictionary<int, ModelVector3>[
                    vertices.Count];

            ModelVector3[] result =
                new ModelVector3[triangles.Count * 3];

            for (int i = 0; i < triangles.Count; i++)
            {
                int mask = smoothingGroups[i];

                for (int corner = 0; corner < 3; corner++)
                {
                    int vertex = triangles[i][corner];

                    ModelVector3 normal;

                    if (mask == 0)
                    {
                        normal = NormaliseNormal(
                            faceNormals[i],
                            ModelVector3.UnitZ);
                    }
                    else
                    {
                        if (cache[vertex] == null)
                        {
                            cache[vertex] =
                                new Dictionary<int, ModelVector3>();
                        }

                        ModelVector3 sum;

                        if (!cache[vertex].TryGetValue(
                            mask, out sum))
                        {
                            sum = ModelVector3.Zero;

                            foreach (int other in incident[vertex])
                            {
                                if ((mask &
                                    smoothingGroups[other]) != 0)
                                {
                                    sum += faceNormals[other];
                                }
                            }

                            cache[vertex].Add(mask, sum);
                        }

                        normal = NormaliseNormal(
                            sum,
                            faceNormals[i]);
                    }

                    result[i * 3 + corner] = normal;
                }
            }

            return result;
        }

        /// <summary>Calculates inverse bind matrix.</summary>
        /// <param name="boneWorldMatrix">The bone world matrix value.</param>
        /// <param name="meshWorldMatrix">The mesh world matrix value.</param>
        /// <returns>The value of <c>boneWorldMatrix.Inverse() * meshWorldMatrix</c>.</returns>
        public static ModelMatrix4x4 CalculateInverseBindMatrix(
            ModelMatrix4x4 boneWorldMatrix,
            ModelMatrix4x4 meshWorldMatrix)
        {
            return boneWorldMatrix.Inverse() *
                   meshWorldMatrix;
        }

        /// <summary>Calculates skinning matrix.</summary>
        /// <param name="meshWorldMatrix">The mesh world matrix value.</param>
        /// <param name="animatedBoneWorldMatrix">The animated bone world matrix value.</param>
        /// <param name="inverseBindMatrix">The inverse bind matrix value.</param>
        /// <returns>The value of <c>meshWorldMatrix.Inverse() * animatedBoneWorldMatrix * inverseBindMatrix</c>.</returns>
        public static ModelMatrix4x4 CalculateSkinningMatrix(
            ModelMatrix4x4 meshWorldMatrix,
            ModelMatrix4x4 animatedBoneWorldMatrix,
            ModelMatrix4x4 inverseBindMatrix)
        {
            return meshWorldMatrix.Inverse() *
                   animatedBoneWorldMatrix *
                   inverseBindMatrix;
        }

        /// <summary>Performs the transform normal operation.</summary>
        /// <param name="matrix">The matrix value.</param>
        /// <param name="normal">The normal value.</param>
        /// <returns>The value of <c>matrix.Inverse() .Transpose() .TransformDirection(normal) .Normalized()</c>.</returns>
        public static ModelVector3 TransformNormal(
            ModelMatrix4x4 matrix,
            ModelVector3 normal)
        {
            return matrix.Inverse()
                .Transpose()
                .TransformDirection(normal)
                .Normalized();
        }
    }
}