// Odyssey SDK: ModelDocument.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.IO;
using System.Collections.Generic;
using Odyssey.Classes.Global.Shared.MathFunctions;
using Odyssey.Classes.Systems.ModelSystem.Animation;

namespace Odyssey.Classes.Systems.ModelSystem.Geometry
{
    /// <summary>Provides model document functionality in the Odyssey.Classes.Systems.ModelSystem.Geometry namespace.</summary>
    public sealed class ModelDocument
    {
        /// <summary>Gets or sets the name.</summary>
        public string Name { get; set; }
        /// <summary>Gets or sets the source path.</summary>
        public string SourcePath { get; set; }
        /// <summary>Gets or sets the supermodel.</summary>
        public string Supermodel { get; set; }
        /// <summary>Gets or sets the classification.</summary>
        public string Classification { get; set; }

        /// <summary>Gets or sets the animation scale.</summary>
        public double AnimationScale { get; set; }

        /// <summary>Gets the nodes.</summary>
        public List<ModelNode> Nodes { get; private set; }

        /// <summary>Resolve ParentNode identities instead of ambiguous display names. Binary imports enable this.</summary>
        public bool UseExplicitParentLinks { get; set; }

        /// <summary>Gets the animations.</summary>
        public List<ModelAnimationClip> Animations
        {
            get;
            private set;
        }

        /// <summary>Gets the warnings.</summary>
        public List<string> Warnings { get; private set; }

        /// <summary>Initializes a new instance of <c>ModelDocument</c>.</summary>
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

        /// <summary>Gets the node count.</summary>
        public int NodeCount
        {
            get { return Nodes.Count; }
        }

        /// <summary>Gets the animation count.</summary>
        public int AnimationCount
        {
            get { return Animations.Count; }
        }

        /// <summary>Gets the mesh count.</summary>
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

        /// <summary>Gets the vertex count.</summary>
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

        /// <summary>Gets the face count.</summary>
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

        /// <summary>Gets whether this object has supermodel.</summary>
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

        /// <summary>Finds node index.</summary>
        /// <param name="name">The name value.</param>
        /// <returns>The value of <c>result</c>.</returns>
        /// <exception cref="InvalidDataException">An explicit validation or operation check in this member fails.</exception>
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

        /// <summary>Finds node.</summary>
        /// <param name="name">The name value.</param>
        /// <returns>The value of <c>index &lt; 0 ? null : Nodes[index]</c>.</returns>
        public ModelNode FindNode(string name)
        {
            int index = FindNodeIndex(name);

            return index < 0 ? null : Nodes[index];
        }

        /// <summary>Finds animation.</summary>
        /// <param name="name">The name value.</param>
        /// <returns>The resulting <c>ModelAnimationClip</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Gets root indices.</summary>
        /// <returns>The value of <c>roots.ToArray()</c>.</returns>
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

        /// <summary>Gets child indices.</summary>
        /// <param name="parentIndex">The parent index value.</param>
        /// <returns>The value of <c>children.ToArray()</c>.</returns>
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

        /// <summary>Resolves hierarchy.</summary>
        /// <exception cref="InvalidDataException">An explicit check fails: Invalid self-parent reference..</exception>
        public void ResolveHierarchy()
        {
            if (UseExplicitParentLinks)
            {
                var indices = new Dictionary<ModelNode, int>();
                for (int i = 0; i < Nodes.Count; i++)
                {
                    if (Nodes[i] == null || indices.ContainsKey(Nodes[i]))
                        throw new InvalidDataException("Null or repeated model node identity.");
                    indices.Add(Nodes[i], i);
                }
                foreach (ModelNode node in Nodes)
                {
                    int parent = -1;
                    if (node.ParentNode != null && !indices.TryGetValue(node.ParentNode, out parent))
                        throw new InvalidDataException("Explicit model parent is outside this document.");
                    node.ParentIndex = parent;
                }
                for (int i = 0; i < Nodes.Count; i++) ValidateHierarchy(i);
                return;
            }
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

        /// <summary>Validates hierarchy.</summary>
        /// <param name="nodeIndex">The node index value.</param>
        /// <exception cref="InvalidDataException">An explicit check fails: Cyclic model hierarchy..</exception>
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

        /// <summary>Gets world matrix.</summary>
        /// <param name="nodeIndex">The node index value.</param>
        /// <returns>The value of <c>result</c>.</returns>
        /// <exception cref="InvalidDataException">An explicit check fails: Cyclic model hierarchy..</exception>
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

        /// <summary>Gets world position.</summary>
        /// <param name="nodeIndex">The node index value.</param>
        /// <returns>The value of <c>GetWorldMatrix(nodeIndex) .TransformPoint(ModelVector3.Zero)</c>.</returns>
        public ModelVector3 GetWorldPosition(int nodeIndex)
        {
            return GetWorldMatrix(nodeIndex)
                .TransformPoint(ModelVector3.Zero);
        }

        /// <summary>Gets world bounds.</summary>
        /// <param name="minimum">Receives minimum when the operation returns; inspect the result before using this value.</param>
        /// <param name="maximum">Receives maximum when the operation returns; inspect the result before using this value.</param>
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

        /// <summary>Validates the current object.</summary>
        /// <exception cref="InvalidDataException">An explicit check fails: The model contains no nodes.; Invalid model node..</exception>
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

        /// <summary>Validates node index.</summary>
        /// <param name="index">The index value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: index.</exception>
        private void ValidateNodeIndex(int index)
        {
            if (index < 0 || index >= Nodes.Count)
                throw new ArgumentOutOfRangeException("index");
        }

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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
