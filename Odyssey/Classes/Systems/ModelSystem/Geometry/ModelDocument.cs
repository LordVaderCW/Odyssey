using System;
using System.IO;
using System.Collections.Generic;
using Odyssey.Classes.Global.Shared.MathFunctions;
using Odyssey.Classes.Systems.ModelSystem.Animation;

namespace Odyssey.Classes.Systems.ModelSystem.Geometry
{
    public sealed class ModelDocument
    {
        public string Name { get; set; }
        public string SourcePath { get; set; }
        public string Supermodel { get; set; }
        public string Classification { get; set; }

        public double AnimationScale { get; set; }

        public List<ModelNode> Nodes { get; private set; }

        public List<ModelAnimationClip> Animations
        {
            get;
            private set;
        }

        public List<string> Warnings { get; private set; }

        public ModelDocument()
        {
            Name = string.Empty;
            SourcePath = string.Empty;
            Supermodel = "NULL";
            Classification = string.Empty;

            AnimationScale = 1.0;

            Nodes = new List<ModelNode>();
            Animations = new List<ModelAnimationClip>();
            Warnings = new List<string>();
        }

        public int NodeCount
        {
            get { return Nodes.Count; }
        }

        public int AnimationCount
        {
            get { return Animations.Count; }
        }

        public int MeshCount
        {
            get
            {
                int count = 0;

                foreach (ModelNode node in Nodes)
                {
                    if (node.HasMesh)
                        count++;
                }

                return count;
            }
        }

        public int VertexCount
        {
            get
            {
                int count = 0;

                foreach (ModelNode node in Nodes)
                {
                    if (node.Mesh != null)
                        count += node.Mesh.VertexCount;
                }

                return count;
            }
        }

        public int FaceCount
        {
            get
            {
                int count = 0;

                foreach (ModelNode node in Nodes)
                {
                    if (node.Mesh != null)
                        count += node.Mesh.FaceCount;
                }

                return count;
            }
        }

        public bool HasSupermodel
        {
            get
            {
                return !string.IsNullOrWhiteSpace(Supermodel) &&
                       !Supermodel.Equals(
                           "NULL",
                           StringComparison.OrdinalIgnoreCase);
            }
        }

        public int FindNodeIndex(string name)
        {
            int result = -1;

            for (int i = 0; i < Nodes.Count; i++)
            {
                if (!string.Equals(
                    Nodes[i].Name,
                    name,
                    StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                if (result >= 0)
                    throw new InvalidDataException(
                        "Ambiguous node name: " + name);

                result = i;
            }

            return result;
        }

        public ModelNode FindNode(string name)
        {
            int index = FindNodeIndex(name);

            return index < 0 ? null : Nodes[index];
        }

        public ModelAnimationClip FindAnimation(string name)
        {
            foreach (ModelAnimationClip clip in Animations)
            {
                if (string.Equals(
                    clip.Name,
                    name,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return clip;
                }
            }

            return null;
        }

        public int[] GetRootIndices()
        {
            List<int> roots = new List<int>();

            for (int i = 0; i < Nodes.Count; i++)
            {
                if (Nodes[i].ParentIndex < 0)
                    roots.Add(i);
            }

            return roots.ToArray();
        }

        public int[] GetChildIndices(int parentIndex)
        {
            ValidateNodeIndex(parentIndex);

            List<int> children = new List<int>();

            for (int i = 0; i < Nodes.Count; i++)
            {
                if (Nodes[i].ParentIndex == parentIndex)
                    children.Add(i);
            }

            return children.ToArray();
        }

        public void ResolveHierarchy()
        {
            Dictionary<string, List<int>> candidates =
                new Dictionary<string, List<int>>(
                    StringComparer.OrdinalIgnoreCase);

            for (int i = 0; i < Nodes.Count; i++)
            {
                List<int> indices;

                if (!candidates.TryGetValue(
                    Nodes[i].Name, out indices))
                {
                    indices = new List<int>();

                    candidates.Add(
                        Nodes[i].Name, indices);
                }

                indices.Add(i);
            }

            for (int i = 0; i < Nodes.Count; i++)
            {
                ModelNode node = Nodes[i];

                node.ParentIndex = -1;

                if (string.IsNullOrWhiteSpace(node.ParentName) ||
                    node.ParentName.Equals(
                        "NULL",
                        StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                List<int> indices;

                if (!candidates.TryGetValue(
                    node.ParentName, out indices))
                {
                    throw new InvalidDataException(
                        "Missing parent: " + node.ParentName);
                }

                int parent = -1;

                foreach (int candidate in indices)
                {
                    if (candidate == i)
                        continue;

                    if (parent >= 0)
                        throw new InvalidDataException(
                            "Ambiguous model parent: " +
                            node.ParentName);

                    parent = candidate;
                }

                if (parent < 0)
                    throw new InvalidDataException(
                        "Invalid self-parent reference.");

                node.ParentIndex = parent;
            }

            for (int i = 0; i < Nodes.Count; i++)
                ValidateHierarchy(i);
        }

        public void ValidateHierarchy(int nodeIndex)
        {
            ValidateNodeIndex(nodeIndex);

            HashSet<int> visited = new HashSet<int>();

            int current = nodeIndex;

            while (current >= 0)
            {
                ValidateNodeIndex(current);

                if (!visited.Add(current))
                    throw new InvalidDataException(
                        "Cyclic model hierarchy.");

                current = Nodes[current].ParentIndex;
            }
        }

        public ModelMatrix4x4 GetWorldMatrix(int nodeIndex)
        {
            ValidateNodeIndex(nodeIndex);

            HashSet<int> visited = new HashSet<int>();

            ModelMatrix4x4 result =
                ModelMatrix4x4.Identity;

            int current = nodeIndex;

            while (current >= 0)
            {
                ValidateNodeIndex(current);

                if (!visited.Add(current))
                    throw new InvalidDataException(
                        "Cyclic model hierarchy.");

                ModelNode node = Nodes[current];

                result = node.GetLocalMatrix() * result;

                current = node.ParentIndex;
            }

            return result;
        }

        public ModelVector3 GetWorldPosition(int nodeIndex)
        {
            return GetWorldMatrix(nodeIndex)
                .TransformPoint(ModelVector3.Zero);
        }

        public void GetWorldBounds(
            out ModelVector3 minimum,
            out ModelVector3 maximum)
        {
            minimum = ModelVector3.Zero;
            maximum = ModelVector3.Zero;

            bool initialised = false;

            for (int i = 0; i < Nodes.Count; i++)
            {
                ModelNode node = Nodes[i];

                if (node.Mesh == null)
                    continue;

                ModelMatrix4x4 matrix = GetWorldMatrix(i);

                foreach (ModelVector3 vertex
                    in node.Mesh.Vertices)
                {
                    ModelVector3 position =
                        matrix.TransformPoint(vertex);

                    if (!initialised)
                    {
                        minimum = position;
                        maximum = position;

                        initialised = true;
                    }
                    else
                    {
                        minimum = ModelVector3.Min(
                            minimum, position);

                        maximum = ModelVector3.Max(
                            maximum, position);
                    }
                }
            }
        }

        public void Validate()
        {
            if (Nodes.Count == 0)
                throw new InvalidDataException(
                    "The model contains no nodes.");

            foreach (ModelNode node in Nodes)
            {
                if (node == null ||
                    string.IsNullOrWhiteSpace(node.Name))
                {
                    throw new InvalidDataException(
                        "Invalid model node.");
                }
            }

            ResolveHierarchy();

            foreach (ModelNode node in Nodes)
            {
                if (node.Mesh == null)
                    continue;

                node.Mesh.Validate();

                foreach (List<ModelSkinWeight> influences
                    in node.Mesh.SkinWeights)
                {
                    foreach (ModelSkinWeight influence
                        in influences)
                    {
                        if (FindNodeIndex(
                            influence.BoneName) < 0)
                        {
                            throw new InvalidDataException(
                                "Missing skin bone: " +
                                influence.BoneName);
                        }
                    }
                }
            }

            foreach (ModelAnimationClip clip in Animations)
                clip.Validate(Nodes.Count);
        }

        private void ValidateNodeIndex(int index)
        {
            if (index < 0 || index >= Nodes.Count)
                throw new ArgumentOutOfRangeException("index");
        }

        public override string ToString()
        {
            return string.Format(
                "{0}: {1} nodes, {2} meshes, {3} animations",
                Name,
                NodeCount,
                MeshCount,
                AnimationCount);
        }
    }
}