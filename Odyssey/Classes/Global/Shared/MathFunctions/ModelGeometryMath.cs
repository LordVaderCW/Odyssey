using System;
using System.Collections.Generic;

namespace Odyssey.Classes.Global.Shared.MathFunctions
{
    public static class ModelGeometryMath
    {
        public static ModelVector3 CalculateFaceNormal(
            ModelVector3 a,
            ModelVector3 b,
            ModelVector3 c)
        {
            return ModelVector3.Cross(
                b - a,
                c - a);
        }

        public static double CalculateTriangleArea(
            ModelVector3 a,
            ModelVector3 b,
            ModelVector3 c)
        {
            return CalculateFaceNormal(a, b, c).Length * 0.5;
        }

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

        public static ModelMatrix4x4 CalculateInverseBindMatrix(
            ModelMatrix4x4 boneWorldMatrix,
            ModelMatrix4x4 meshWorldMatrix)
        {
            return boneWorldMatrix.Inverse() *
                   meshWorldMatrix;
        }

        public static ModelMatrix4x4 CalculateSkinningMatrix(
            ModelMatrix4x4 meshWorldMatrix,
            ModelMatrix4x4 animatedBoneWorldMatrix,
            ModelMatrix4x4 inverseBindMatrix)
        {
            return meshWorldMatrix.Inverse() *
                   animatedBoneWorldMatrix *
                   inverseBindMatrix;
        }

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