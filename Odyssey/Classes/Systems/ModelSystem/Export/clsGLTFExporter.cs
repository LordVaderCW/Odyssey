using System;
using System.IO;
using System.Text;
using System.Linq;
using System.Globalization;
using System.Collections.Generic;
using System.Web.Script.Serialization;
using System.Text.RegularExpressions;

using Odyssey.Classes.Global.Shared.MathFunctions;
using Odyssey.Classes.Systems.ModelSystem.Geometry;
using Odyssey.Classes.Systems.ModelSystem.Animation;

namespace Odyssey.Classes.Systems.ModelSystem.Export
{
    public sealed class clsGLTFExporter
    {
        private sealed class ExportContext
        {
            public readonly List<object> Nodes =
                new List<object>();

            public readonly List<object> Meshes =
                new List<object>();

            public readonly List<object> Materials =
                new List<object>();

            public readonly List<object> Textures =
                new List<object>();

            public readonly List<object> Images =
                new List<object>();

            public readonly List<object> Skins =
                new List<object>();

            public readonly List<object> Animations =
                new List<object>();

            public readonly List<object> BufferViews =
                new List<object>();

            public readonly List<object> Accessors =
                new List<object>();

            public readonly List<string> Warnings =
                new List<string>();

            public readonly Dictionary<string, int> MaterialIDs =
                new Dictionary<string, int>(
                    StringComparer.OrdinalIgnoreCase);

            public readonly Dictionary<string, string> TextureCache =
                new Dictionary<string, string>(
                    StringComparer.OrdinalIgnoreCase);

            public BinaryWriter Writer;

            public Func<string, byte[]> TextureReader;
        }

        public bool ConvertToYUp { get; set; }
        public bool IncludeAnimations { get; set; }
        public bool IncludeSkinning { get; set; }
        public bool IncludeTextures { get; set; }
        public bool IncludeEmitters { get; set; }

        public clsGLTFExporter()
        {
            ConvertToYUp = true;
            IncludeAnimations = true;
            IncludeSkinning = true;
            IncludeTextures = true;
            IncludeEmitters = true;
        }

        public string Export(ModelDocument document)
        {
            return Export(document, null);
        }

        public string Export(
            ModelDocument document,
            Func<string, byte[]> textureReader)
        {
            if (document == null)
                throw new ArgumentNullException("document");

            document.Validate();

            ExportContext context = new ExportContext();

            context.TextureReader = textureReader;

            context.Warnings.AddRange(document.Warnings);

            using (MemoryStream binary = new MemoryStream())
            using (BinaryWriter writer = new BinaryWriter(binary))
            {
                context.Writer = writer;

                List<int> roots = BuildNodes(
                    document,
                    context);

                BuildMeshes(
                    document,
                    context);

                if (IncludeAnimations)
                    BuildAnimations(document, context);

                if (ConvertToYUp)
                {
                    ModelQuaternion rotation =
                        ModelQuaternion.FromAxisAngle(
                            ModelVector3.UnitX,
                            -System.Math.PI / 2.0);

                    int rootIndex = context.Nodes.Count;

                    context.Nodes.Add(
                        new Dictionary<string, object>
                        {
                            {
                                "name",
                                "Aurora Z-up to glTF Y-up"
                            },
                            {
                                "rotation",
                                rotation.ToArray()
                            },
                            {
                                "children",
                                roots.ToArray()
                            }
                        });

                    roots.Clear();
                    roots.Add(rootIndex);
                }

                writer.Flush();

                Dictionary<string, object> result =
                    new Dictionary<string, object>();

                result.Add(
                    "asset",
                    new
                    {
                        version = "2.0",
                        generator = "Odyssey Model System"
                    });

                result.Add("scene", 0);

                result.Add(
                    "scenes",
                    new[]
                    {
                        new { nodes = roots.ToArray() }
                    });

                result.Add("nodes", context.Nodes);

                AddCollection(
                    result, "meshes", context.Meshes);

                AddCollection(
                    result, "materials", context.Materials);

                AddCollection(
                    result, "textures", context.Textures);

                AddCollection(
                    result, "images", context.Images);

                AddCollection(
                    result, "skins", context.Skins);

                AddCollection(
                    result, "animations", context.Animations);

                AddCollection(
                    result, "accessors", context.Accessors);

                AddCollection(
                    result, "bufferViews", context.BufferViews);

                if (binary.Length > 0)
                {
                    result.Add(
                        "buffers",
                        new[]
                        {
                            new
                            {
                                byteLength = binary.Length,

                                uri =
                                    "data:application/octet-stream;base64," +
                                    System.Convert.ToBase64String(
                                        binary.ToArray())
                            }
                        });
                }

                result.Add(
                    "extras",
                    new
                    {
                        modelName = document.Name,
                        supermodel = document.Supermodel,

                        warnings =
                            context.Warnings.Distinct().ToArray()
                    });

                JavaScriptSerializer serializer =
                    new JavaScriptSerializer();

                serializer.MaxJsonLength =
                    128 * 1024 * 1024;

                serializer.RecursionLimit = 256;

                return serializer.Serialize(result);
            }
        }

        public byte[] ExportBytes(
            ModelDocument document,
            Func<string, byte[]> textureReader = null)
        {
            return new UTF8Encoding(false).GetBytes(
                Export(document, textureReader));
        }

        public void ExportToFile(
            ModelDocument document,
            string outputPath,
            Func<string, byte[]> textureReader = null,
            bool overwrite = false)
        {
            if (string.IsNullOrWhiteSpace(outputPath))
                throw new ArgumentException(
                    "An output path is required.",
                    "outputPath");

            byte[] bytes =
                ExportBytes(document, textureReader);

            FileMode mode = overwrite
                ? FileMode.Create
                : FileMode.CreateNew;

            using (FileStream stream =
                new FileStream(
                    outputPath,
                    mode,
                    FileAccess.Write,
                    FileShare.None))
            {
                stream.Write(bytes, 0, bytes.Length);
            }
        }

        private static void AddCollection(
            Dictionary<string, object> destination,
            string name,
            List<object> values)
        {
            if (values.Count > 0)
                destination.Add(name, values);
        }

        private static List<int> BuildNodes(
            ModelDocument document,
            ExportContext context)
        {
            List<int> roots = new List<int>();

            HashSet<string> usedNames =
                new HashSet<string>(
                    StringComparer.OrdinalIgnoreCase);

            HashSet<string> originalNames =
                new HashSet<string>(
                    document.Nodes.Select(n => n.Name),
                    StringComparer.OrdinalIgnoreCase);

            for (int i = 0; i < document.Nodes.Count; i++)
            {
                ModelNode node = document.Nodes[i];

                string name = node.Name;

                if (!usedNames.Add(name))
                {
                    name += "__preview_" +
                        i.ToString(
                            CultureInfo.InvariantCulture);

                    while (originalNames.Contains(name) ||
                           !usedNames.Add(name))
                    {
                        name += "_";
                    }

                    context.Warnings.Add(
                        "Duplicate node renamed for export: " +
                        node.Name);
                }

                ModelTransform transform =
                    node.LocalTransform;

                Dictionary<string, object> output =
                    new Dictionary<string, object>();

                output.Add("name", name);

                output.Add(
                    "translation",
                    transform.Position.ToArray());

                output.Add(
                    "rotation",
                    transform.Rotation.Normalized().ToArray());

                output.Add(
                    "scale",
                    transform.Scale.ToArray());

                int[] children =
                    document.GetChildIndices(i);

                if (children.Length > 0)
                    output.Add("children", children);

                context.Nodes.Add(output);

                if (node.ParentIndex < 0)
                    roots.Add(i);
            }

            return roots;
        }

        private void BuildMeshes(
            ModelDocument document,
            ExportContext context)
        {
            int emitterCount = 0;

            for (int i = 0; i < document.Nodes.Count; i++)
            {
                ModelNode node = document.Nodes[i];

                Dictionary<string, object> output =
                    (Dictionary<string, object>)
                        context.Nodes[i];

                if (node.IsEmitter)
                {
                    if (IncludeEmitters)
                    {
                        emitterCount++;

                        if (emitterCount > 128)
                            throw new InvalidDataException(
                                "Emitter limit exceeded.");

                        ExportEmitter(
                            node,
                            output,
                            context);
                    }

                    continue;
                }

                if (!node.HasMesh ||
                    !node.Mesh.Render ||
                    node.NodeType.Equals(
                        "aabb",
                        StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                string kind =
                    node.NodeType.ToLowerInvariant();

                if (kind != "trimesh" &&
                    kind != "skin" &&
                    kind != "danglymesh" &&
                    kind != "saber")
                {
                    context.Warnings.Add(
                        "Unsupported geometry: " +
                        node.NodeType);

                    continue;
                }

                if (kind == "danglymesh" ||
                    kind == "saber" ||
                    (kind == "skin" &&
                    (!IncludeSkinning ||
                    !node.Mesh.HasSkinWeights)))
                {
                    context.Warnings.Add(
                        node.Name +
                        ": static geometry only.");
                }

                ModelMesh mesh = node.Mesh;

                List<float> positions =
                    new List<float>();

                List<float> normals =
                    new List<float>();

                List<float> textureCoordinates =
                    new List<float>();

                List<int[]> triangles =
                    new List<int[]>();

                List<int> smoothingGroups =
                    new List<int>();

                foreach (ModelFace face in mesh.Faces)
                {
                    triangles.Add(
                        new int[]
                        {
                            face.VertexA,
                            face.VertexB,
                            face.VertexC
                        });

                    smoothingGroups.Add(
                        face.SmoothingGroup);
                }

                ModelVector3[] cornerNormals =
                    ModelGeometryMath.CalculateCornerNormals(
                        mesh.Vertices,
                        triangles,
                        smoothingGroups);

                foreach (ModelVector3 normal in cornerNormals)
                    AddVector(normals, normal);

                foreach (ModelFace face in mesh.Faces)
                {
                    for (int corner = 0; corner < 3; corner++)
                    {
                        int vertex =
                            face.GetVertexIndex(corner);

                        AddVector(
                            positions,
                            mesh.Vertices[vertex]);

                        if (mesh.TextureVertexCount > 0)
                        {
                            ModelVector2 uv =
                                mesh.TextureVertices[
                                    face.GetTextureIndex(corner)];

                            textureCoordinates.Add((float)uv.X);

                            textureCoordinates.Add(
                                1.0f - (float)uv.Y);
                        }
                    }
                }

                Dictionary<string, object> attributes =
                    new Dictionary<string, object>();

                attributes.Add(
                    "POSITION",
                    AddFloatAccessor(
                        context,
                        positions,
                        3,
                        "VEC3",
                        true,
                        34962));

                attributes.Add(
                    "NORMAL",
                    AddFloatAccessor(
                        context,
                        normals,
                        3,
                        "VEC3",
                        false,
                        34962));

                if (textureCoordinates.Count > 0)
                {
                    attributes.Add(
                        "TEXCOORD_0",
                        AddFloatAccessor(
                            context,
                            textureCoordinates,
                            2,
                            "VEC2",
                            false,
                            34962));
                }

                if (IncludeSkinning &&
                    node.IsSkin &&
                    mesh.HasSkinWeights)
                {
                    output.Add(
                        "skin",
                        BuildSkin(
                            document,
                            i,
                            attributes,
                            context));
                }

                int material =
                    GetMaterial(mesh, context);

                int meshIndex =
                    context.Meshes.Count;

                context.Meshes.Add(
                    new
                    {
                        name = node.Name,

                        primitives = new[]
                        {
                            new
                            {
                                attributes = attributes,
                                material = material,
                                mode = 4
                            }
                        }
                    });

                output.Add("mesh", meshIndex);
            }
        }

        private int BuildSkin(
            ModelDocument document,
            int meshNodeIndex,
            Dictionary<string, object> attributes,
            ExportContext context)
        {
            ModelMesh mesh =
                document.Nodes[meshNodeIndex].Mesh;

            List<int> joints =
                new List<int>();

            Dictionary<int, int> jointIDs =
                new Dictionary<int, int>();

            List<ushort> jointIndices =
                new List<ushort>();

            List<float> jointWeights =
                new List<float>();

            foreach (ModelFace face in mesh.Faces)
            {
                for (int corner = 0; corner < 3; corner++)
                {
                    int vertex =
                        face.GetVertexIndex(corner);

                    List<ModelSkinWeight> influences =
                        mesh.SkinWeights[vertex];

                    if (influences.Count > 4)
                        throw new InvalidDataException(
                            "More than four skin influences.");

                    double total =
                        influences.Sum(w => w.Weight);

                    for (int slot = 0; slot < 4; slot++)
                    {
                        if (slot >= influences.Count)
                        {
                            jointIndices.Add(0);
                            jointWeights.Add(0.0f);
                            continue;
                        }

                        ModelSkinWeight influence =
                            influences[slot];

                        int bone =
                            document.FindNodeIndex(
                                influence.BoneName);

                        if (bone < 0)
                            throw new InvalidDataException(
                                "Missing skin bone: " +
                                influence.BoneName);

                        int jointID;

                        if (!jointIDs.TryGetValue(
                            bone, out jointID))
                        {
                            jointID = joints.Count;

                            if (jointID > ushort.MaxValue)
                                throw new InvalidDataException(
                                    "Joint index limit exceeded.");

                            joints.Add(bone);

                            jointIDs.Add(
                                bone, jointID);
                        }

                        jointIndices.Add((ushort)jointID);

                        jointWeights.Add(
                            (float)(influence.Weight / total));
                    }
                }
            }

            AlignBuffer(context.Writer);

            long offset =
                context.Writer.BaseStream.Position;

            foreach (ushort value in jointIndices)
                context.Writer.Write(value);

            int jointView =
                AddBufferView(
                    context,
                    offset,
                    jointIndices.Count * 2L,
                    34962);

            int jointAccessor =
                context.Accessors.Count;

            context.Accessors.Add(
                new
                {
                    bufferView = jointView,
                    componentType = 5123,
                    count = jointIndices.Count / 4,
                    type = "VEC4"
                });

            attributes.Add(
                "JOINTS_0",
                jointAccessor);

            attributes.Add(
                "WEIGHTS_0",
                AddFloatAccessor(
                    context,
                    jointWeights,
                    4,
                    "VEC4",
                    false,
                    34962));

            ModelMatrix4x4 meshWorld =
                document.GetWorldMatrix(meshNodeIndex);

            List<float> bindMatrices =
                new List<float>();

            foreach (int joint in joints)
            {
                ModelMatrix4x4 boneWorld =
                    document.GetWorldMatrix(joint);

                ModelMatrix4x4 inverseBind =
                    ModelGeometryMath.CalculateInverseBindMatrix(
                        boneWorld,
                        meshWorld);

                foreach (double value
                    in inverseBind.ToColumnMajorArray())
                {
                    bindMatrices.Add((float)value);
                }
            }

            int bindAccessor =
                AddFloatAccessor(
                    context,
                    bindMatrices,
                    16,
                    "MAT4",
                    false,
                    0);

            int skinIndex =
                context.Skins.Count;

            context.Skins.Add(
                new
                {
                    joints = joints.ToArray(),

                    inverseBindMatrices =
                        bindAccessor
                });

            return skinIndex;
        }

        private int GetMaterial(
            ModelMesh mesh,
            ExportContext context)
        {
            string texture =
                string.IsNullOrWhiteSpace(mesh.Bitmap)
                    ? "NULL"
                    : mesh.Bitmap;

            int materialIndex;

            if (context.MaterialIDs.TryGetValue(
                texture, out materialIndex))
            {
                return materialIndex;
            }

            Dictionary<string, object> pbr =
                new Dictionary<string, object>();

            pbr.Add("metallicFactor", 0.0);
            pbr.Add("roughnessFactor", 1.0);

            if (IncludeTextures &&
                !texture.Equals(
                    "NULL",
                    StringComparison.OrdinalIgnoreCase))
            {
                string uri =
                    GetTextureURI(texture, context);

                if (uri != null)
                {
                    int imageIndex =
                        context.Images.Count;

                    context.Images.Add(
                        new { uri = uri });

                    int textureIndex =
                        context.Textures.Count;

                    context.Textures.Add(
                        new { source = imageIndex });

                    pbr.Add(
                        "baseColorTexture",
                        new { index = textureIndex });
                }
            }

            materialIndex =
                context.Materials.Count;

            context.Materials.Add(
                new
                {
                    name = texture,

                    pbrMetallicRoughness = pbr,

                    alphaMode = "OPAQUE",

                    doubleSided = true
                });

            context.MaterialIDs.Add(
                texture,
                materialIndex);

            return materialIndex;
        }

        private static string GetTextureURI(
            string texture,
            ExportContext context)
        {
            if (!Regex.IsMatch(
                texture,
                @"^[a-zA-Z0-9_\-]{1,64}$"))
            {
                throw new InvalidDataException(
                    "Invalid texture resource name: " +
                    texture);
            }

            string uri;

            if (context.TextureCache.TryGetValue(
                texture, out uri))
            {
                return uri;
            }

            byte[] png =
                context.TextureReader == null
                    ? null
                    : context.TextureReader(texture);

            if (png == null || png.Length == 0)
            {
                context.Warnings.Add(
                    "Missing texture: " + texture);

                uri = null;
            }
            else
            {
                uri =
                    "data:image/png;base64," +
                    System.Convert.ToBase64String(png);
            }

            context.TextureCache.Add(
                texture, uri);

            return uri;
        }

        private void ExportEmitter(
            ModelNode node,
            Dictionary<string, object> output,
            ExportContext context)
        {
            Dictionary<string, object> emitter =
                new Dictionary<string, object>(
                    StringComparer.OrdinalIgnoreCase);

            HashSet<string> scalarNames =
                new HashSet<string>(
                    (
                        "birthrate lifeexp velocity randvel spread " +
                        "grav drag mass xsize ysize sizestart " +
                        "sizemid sizeend sizestart_y sizemid_y " +
                        "sizeend_y alphastart alphamid alphaend " +
                        "percentstart percentmid percentend " +
                        "xgrid ygrid framestart frameend fps loop " +
                        "particlerot bounce bounce_co blurlength"
                    ).Split(' '),
                    StringComparer.OrdinalIgnoreCase);

            foreach (KeyValuePair<string, string> property
                in node.Properties)
            {
                if (scalarNames.Contains(property.Key))
                {
                    emitter.Add(
                        property.Key,
                        ASCII.AsciiModel.Number(
                            property.Value));
                }
                else if (
                    property.Key == "colorstart" ||
                    property.Key == "colormid" ||
                    property.Key == "colorend")
                {
                    string[] values =
                        ASCII.AsciiModel.Words(
                            property.Value);

                    emitter.Add(
                        property.Key,
                        ASCII.AsciiModel.ReadVector3(
                            values, 0).ToArray());
                }
                else
                {
                    emitter.Add(
                        property.Key,
                        property.Value);
                }
            }

            string texture;

            if (IncludeTextures &&
                node.Properties.TryGetValue(
                    "texture", out texture) &&
                !string.IsNullOrWhiteSpace(texture) &&
                !texture.Equals(
                    "NULL",
                    StringComparison.OrdinalIgnoreCase))
            {
                string uri =
                    GetTextureURI(texture, context);

                if (uri != null)
                    emitter["textureData"] = uri;
            }

            output.Add(
                "extras",
                new
                {
                    auroraEmitter = emitter
                });
        }

        private static void BuildAnimations(
            ModelDocument document,
            ExportContext context)
        {
            foreach (ModelAnimationClip clip
                in document.Animations)
            {
                if (!clip.HasTracks)
                    continue;

                List<object> samplers =
                    new List<object>();

                List<object> channels =
                    new List<object>();

                foreach (ModelAnimationTrack track
                    in clip.Tracks)
                {
                    List<float> times =
                        new List<float>();

                    List<float> values =
                        new List<float>();

                    foreach (ModelAnimationKeyframe key
                        in track.Keyframes)
                    {
                        float time = (float)key.Time;

                        if (times.Count > 0 &&
                            time <= times[times.Count - 1])
                        {
                            throw new InvalidDataException(
                                "Animation times lose precision " +
                                "during glTF conversion.");
                        }

                        times.Add(time);

                        values.Add((float)key.Value.X);
                        values.Add((float)key.Value.Y);
                        values.Add((float)key.Value.Z);

                        if (track.ComponentCount == 4)
                            values.Add((float)key.Value.W);
                    }

                    if (times[0] > 0.0f)
                    {
                        times.Insert(0, 0.0f);

                        values.InsertRange(
                            0,
                            values.Take(
                                track.ComponentCount).ToArray());
                    }

                    float duration =
                        (float)clip.Duration;

                    if (duration > times[times.Count - 1])
                    {
                        times.Add(duration);

                        values.AddRange(
                            values.Skip(
                                values.Count -
                                track.ComponentCount).ToArray());
                    }

                    int input =
                        AddFloatAccessor(
                            context,
                            times,
                            1,
                            "SCALAR",
                            true,
                            0);

                    int output =
                        AddFloatAccessor(
                            context,
                            values,
                            track.ComponentCount,
                            track.ComponentCount == 4
                                ? "VEC4"
                                : "VEC3",
                            false,
                            0);

                    int sampler =
                        samplers.Count;

                    samplers.Add(
                        new
                        {
                            input = input,
                            output = output,
                            interpolation = "LINEAR"
                        });

                    channels.Add(
                        new
                        {
                            sampler = sampler,

                            target = new
                            {
                                node = track.NodeIndex,
                                path = track.GLTFPath
                            }
                        });
                }

                context.Animations.Add(
                    new
                    {
                        name = clip.Name,
                        samplers = samplers,
                        channels = channels,

                        extras = new
                        {
                            sourceModel = clip.SourceModel,
                            inherited = clip.Inherited,
                            duration = clip.Duration
                        }
                    });
            }
        }

        private static void AddVector(
            List<float> values,
            ModelVector3 vector)
        {
            values.Add((float)vector.X);
            values.Add((float)vector.Y);
            values.Add((float)vector.Z);
        }

        private static void AlignBuffer(
            BinaryWriter writer)
        {
            while (writer.BaseStream.Position % 4 != 0)
                writer.Write((byte)0);
        }

        private static int AddBufferView(
            ExportContext context,
            long offset,
            long length,
            int target)
        {
            Dictionary<string, object> view =
                new Dictionary<string, object>();

            view.Add("buffer", 0);
            view.Add("byteOffset", offset);
            view.Add("byteLength", length);

            if (target != 0)
                view.Add("target", target);

            int index =
                context.BufferViews.Count;

            context.BufferViews.Add(view);

            return index;
        }

        private static int AddFloatAccessor(
            ExportContext context,
            List<float> values,
            int width,
            string type,
            bool includeBounds,
            int target)
        {
            if (width <= 0 ||
                values.Count == 0 ||
                values.Count % width != 0)
            {
                throw new InvalidDataException(
                    "Invalid glTF accessor.");
            }

            AlignBuffer(context.Writer);

            long offset =
                context.Writer.BaseStream.Position;

            float[] minimum =
                Enumerable.Repeat(
                    float.MaxValue, width).ToArray();

            float[] maximum =
                Enumerable.Repeat(
                    float.MinValue, width).ToArray();

            for (int i = 0; i < values.Count; i++)
            {
                float value = values[i];

                if (float.IsNaN(value) ||
                    float.IsInfinity(value))
                {
                    throw new InvalidDataException(
                        "Non-finite glTF accessor value.");
                }

                context.Writer.Write(value);

                if (includeBounds)
                {
                    int component = i % width;

                    minimum[component] =
                        System.Math.Min(
                            minimum[component], value);

                    maximum[component] =
                        System.Math.Max(
                            maximum[component], value);
                }
            }

            int view =
                AddBufferView(
                    context,
                    offset,
                    values.Count * 4L,
                    target);

            Dictionary<string, object> accessor =
                new Dictionary<string, object>();

            accessor.Add("bufferView", view);
            accessor.Add("componentType", 5126);
            accessor.Add("count", values.Count / width);
            accessor.Add("type", type);

            if (includeBounds)
            {
                accessor.Add("min", minimum);
                accessor.Add("max", maximum);
            }

            int index =
                context.Accessors.Count;

            context.Accessors.Add(accessor);

            return index;
        }
    }
}