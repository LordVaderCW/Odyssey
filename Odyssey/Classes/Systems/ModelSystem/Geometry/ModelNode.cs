using System;
using System.Collections.Generic;
using Odyssey.Classes.Global.Shared.MathFunctions;

namespace Odyssey.Classes.Systems.ModelSystem.Geometry
{
    public sealed class ModelNode
    {
        public string Name { get; set; }
        public string NodeType { get; set; }
        public string ParentName { get; set; }

        public int ParentIndex { get; internal set; }

        public ModelTransform LocalTransform { get; set; }

        public ModelMesh Mesh { get; set; }

        public Dictionary<string, string> Properties
        {
            get;
            private set;
        }

        public ModelNode()
            : this(string.Empty, "dummy")
        {
        }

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

        public bool HasParent
        {
            get { return ParentIndex >= 0; }
        }

        public bool HasMesh
        {
            get
            {
                return Mesh != null && Mesh.HasGeometry;
            }
        }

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

        public ModelMatrix4x4 GetLocalMatrix()
        {
            return LocalTransform.ToMatrix();
        }

        public override string ToString()
        {
            return Name + " [" + NodeType + "]";
        }
    }
}