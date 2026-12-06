// Odyssey SDK: ModelNode.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Collections.Generic;
using Odyssey.Classes.Global.Shared.MathFunctions;

namespace Odyssey.Classes.Systems.ModelSystem.Geometry
{
    /// <summary>Provides model node functionality in the Odyssey.Classes.Systems.ModelSystem.Geometry namespace.</summary>
    public sealed class ModelNode
    {
        /// <summary>Gets or sets the name.</summary>
        public string Name { get; set; }
        /// <summary>Gets or sets the node type.</summary>
        public string NodeType { get; set; }
        /// <summary>Gets or sets the parent name.</summary>
        public string ParentName { get; set; }

        /// <summary>Gets or sets the parent index.</summary>
        public int ParentIndex { get; internal set; }

        /// <summary>Explicit parent identity when the document uses node references; null denotes a root.</summary>
        public ModelNode ParentNode { get; set; }

        /// <summary>Gets or sets the local transform.</summary>
        public ModelTransform LocalTransform { get; set; }

        /// <summary>Gets or sets the mesh.</summary>
        public ModelMesh Mesh { get; set; }

        /// <summary>Gets the properties.</summary>
        public Dictionary<string, string> Properties
        {
            get;
            private set;
        }

        /// <summary>Initializes a new instance of <c>ModelNode</c>.</summary>
        public ModelNode()
            : this(string.Empty, "dummy")
        {
        }

        /// <summary>Initializes a new instance of <c>ModelNode</c>.</summary>
        /// <param name="name">The name value.</param>
        /// <param name="nodeType">The node type value.</param>
        public ModelNode(string name, string nodeType)
        {
            Name = name ?? string.Empty;
            NodeType = nodeType ?? "dummy";

            ParentName = "NULL";
            ParentIndex = -1;

            LocalTransform = ModelTransform.Identity;

            Properties = new Dictionary<string, string>(
                StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>Gets whether this object has parent.</summary>
        public bool HasParent
        {
            get { return ParentIndex >= 0; }
        }

        /// <summary>Gets whether this object has mesh.</summary>
        public bool HasMesh
        {
            get
            {
                return Mesh != null && Mesh.HasGeometry;
            }
        }

        /// <summary>Gets whether the skin condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsSkin
        {
            get
            {
                return string.Equals(
                    NodeType,
                    "skin",
                    StringComparison.OrdinalIgnoreCase);
            }
        }

        /// <summary>Gets whether the emitter condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsEmitter
        {
            get
            {
                return string.Equals(
                    NodeType,
                    "emitter",
                    StringComparison.OrdinalIgnoreCase);
            }
        }

        /// <summary>Gets whether the dummy condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsDummy
        {
            get
            {
                return string.Equals(
                    NodeType,
                    "dummy",
                    StringComparison.OrdinalIgnoreCase);
            }
        }

        /// <summary>Gets local matrix.</summary>
        /// <returns>The value of <c>LocalTransform.ToMatrix()</c>.</returns>
        public ModelMatrix4x4 GetLocalMatrix()
        {
            return LocalTransform.ToMatrix();
        }

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The value of <c>Name + &quot; [&quot; + NodeType + &quot;]&quot;</c>.</returns>
        public override string ToString()
        {
            return Name + " [" + NodeType + "]";
        }
    }
}
