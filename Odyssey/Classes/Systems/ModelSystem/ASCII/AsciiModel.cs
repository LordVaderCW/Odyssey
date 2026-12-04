using System;
using System.IO;
using System.Linq;
using System.Globalization;
using System.Collections.Generic;
using System.Text.RegularExpressions;

using Odyssey.Classes.Global.Shared.MathFunctions;
using Odyssey.Classes.Systems.ModelSystem.Geometry;
using Odyssey.Classes.Systems.ModelSystem.Export;

namespace Odyssey.Classes.Systems.ModelSystem.ASCII
{
    public static class AsciiModel
    {
        public const long MaximumFileSize = 64L * 1024L * 1024L;
        public const int MaximumNodeCount = 10000;
        public const int MaximumArrayCount = 1000000;

        public static ModelDocument Read(string file)
        {
            return Read(file, null, true);
        }

        public static ModelDocument Read(
            string file,
            Func<string, string> supermodelResolver)
        {
            return Read(file, supermodelResolver, true);
        }

        public static ModelDocument Read(
            string file,
            Func<string, string> supermodelResolver,
            bool loadAnimations)
        {
            ValidateFile(file);

            ModelDocument document = new ModelDocument();

            document.SourcePath = Path.GetFullPath(file);
            document.Name = Path.GetFileNameWithoutExtension(file);

            ModelNode node = null;

            using (StreamReader reader = new StreamReader(file))
            {
                string line;

                while ((line = reader.ReadLine()) != null)
                {
                    string[] words = Words(line);

                    if (words.Length == 0)
                        continue;

                    string key = words[0].ToLowerInvariant();

                    if (key == "newanim" || key == "donemodel")
                        break;

                    if (key == "node")
                    {
                        Require(words, 3);

                        if (node != null ||
                            document.Nodes.Count >= MaximumNodeCount)
                        {
                            throw new InvalidDataException(
                                "Invalid node declaration.");
                        }

                        node = new ModelNode(
                            words[2],
                            words[1].ToLowerInvariant());

                        document.Nodes.Add(node);

                        continue;
                    }

                    if (key == "endnode")
                    {
                        node = null;
                        continue;
                    }

                    if (node == null)
                    {
                        ReadHeader(document, key, words);
                        continue;
                    }

                    ReadNodeProperty(
                        document,
                        node,
                        key,
                        words,
                        reader);
                }
            }

            if (node != null || document.Nodes.Count == 0)
            {
                throw new InvalidDataException(
                    "Incomplete or empty ASCII model.");
            }

            document.Validate();

            if (loadAnimations)
            {
                document.Animations.AddRange(
                    AsciiAnimations.Read(
                        file,
                        document,
                        supermodelResolver));
            }

            document.Validate();

            return document;
        }

        public static string Convert(
            string file,
            Func<string, byte[]> texturePng,
            Func<string, string> supermodelAscii = null)
        {
            ModelDocument document =
                Read(file, supermodelAscii);

            clsGLTFExporter exporter =
                new clsGLTFExporter();

            return exporter.Export(document, texturePng);
        }

        private static void ReadHeader(
            ModelDocument document,
            string key,
            string[] words)
        {
            switch (key)
            {
                case "newmodel":
                    Require(words, 2);
                    document.Name = words[1];
                    break;

                case "setsupermodel":
                    Require(words, 3);
                    document.Supermodel = words[2];
                    break;

                case "classification":
                    Require(words, 2);
                    document.Classification = words[1];
                    break;

                case "setanimationscale":
                    Require(words, 2);
                    document.AnimationScale = Number(words[1]);
                    break;
            }
        }

        private static void ReadNodeProperty(
            ModelDocument document,
            ModelNode node,
            string key,
            string[] words,
            StreamReader reader)
        {
            ModelTransform transform = node.LocalTransform;

            switch (key)
            {
                case "parent":
                    Require(words, 2);
                    node.ParentName = words[1];
                    return;

                case "position":
                    transform.Position = ReadVector3(words, 1);
                    node.LocalTransform = transform;
                    return;

                case "orientation":
                    Require(words, 5);

                    transform.Rotation =
                        ModelQuaternion.FromAxisAngle(
                            ReadVector3(words, 1),
                            Number(words[4]));

                    node.LocalTransform = transform;
                    return;

                case "scale":
                    Require(words, 2);

                    double scale = Number(words[1]);

                    transform.Scale =
                        new ModelVector3(scale, scale, scale);

                    node.LocalTransform = transform;
                    return;

                case "verts":
                    ReadVertices(
                        EnsureMesh(node),
                        reader,
                        ReadCount(words));
                    return;

                case "tverts":
                    ReadTextureVertices(
                        document,
                        node,
                        reader,
                        ReadCount(words));
                    return;

                case "faces":
                    ReadFaces(
                        EnsureMesh(node),
                        reader,
                        ReadCount(words));
                    return;

                case "weights":
                    ReadWeights(
                        EnsureMesh(node),
                        reader,
                        ReadCount(words));
                    return;
            }

            if (!node.IsEmitter)
            {
                switch (key)
                {
                    case "bitmap":
                        Require(words, 2);
                        EnsureMesh(node).Bitmap = words[1];
                        return;

                    case "lightmap":
                        Require(words, 2);
                        EnsureMesh(node).Lightmap = words[1];
                        return;

                    case "render":
                        Require(words, 2);
                        EnsureMesh(node).Render = words[1] != "0";
                        return;

                    case "shadow":
                        Require(words, 2);
                        EnsureMesh(node).Shadow = words[1] != "0";
                        return;

                    case "diffuse":
                        EnsureMesh(node).Diffuse =
                            ReadVector3(words, 1);
                        return;

                    case "ambient":
                        EnsureMesh(node).Ambient =
                            ReadVector3(words, 1);
                        return;

                    case "alpha":
                        Require(words, 2);
                        EnsureMesh(node).Alpha = Number(words[1]);
                        return;
                }
            }

            // Preserve unsupported scalar properties and
            // emitter definitions without interpreting them.

            node.Properties[key] =
                string.Join(" ", words.Skip(1).ToArray());
        }

        private static ModelMesh EnsureMesh(ModelNode node)
        {
            if (node.Mesh == null)
                node.Mesh = new ModelMesh();

            return node.Mesh;
        }

        private static void ReadVertices(
            ModelMesh mesh,
            StreamReader reader,
            int count)
        {
            for (int i = 0; i < count; i++)
            {
                string[] words = ReadRow(reader);

                mesh.Vertices.Add(
                    ReadVector3(words, 0));
            }
        }

        private static void ReadTextureVertices(
            ModelDocument document,
            ModelNode node,
            StreamReader reader,
            int count)
        {
            ModelMesh mesh = EnsureMesh(node);

            int invalidCount = 0;

            for (int i = 0; i < count; i++)
            {
                string[] words = ReadRow(reader);

                Require(words, 2);

                double u = double.Parse(
                    words[0],
                    CultureInfo.InvariantCulture);

                double v = double.Parse(
                    words[1],
                    CultureInfo.InvariantCulture);

                if (double.IsNaN(u) ||
                    double.IsInfinity(u) ||
                    double.IsNaN(v) ||
                    double.IsInfinity(v))
                {
                    throw new InvalidDataException(
                        "Invalid texture coordinate.");
                }

                if (System.Math.Abs(u) > 1e12 ||
                    System.Math.Abs(v) > 1e12)
                {
                    u = 0.0;
                    v = 0.0;

                    invalidCount++;
                }

                mesh.TextureVertices.Add(
                    new ModelVector2(u, v));
            }

            if (invalidCount > 0)
            {
                document.Warnings.Add(
                    node.Name + ": " +
                    invalidCount +
                    " invalid UV coordinates replaced with (0, 0).");
            }
        }

        private static void ReadFaces(
            ModelMesh mesh,
            StreamReader reader,
            int count)
        {
            for (int i = 0; i < count; i++)
            {
                string[] words = ReadRow(reader);

                Require(words, 8);

                mesh.Faces.Add(
                    new ModelFace(
                        Integer(words[0]),
                        Integer(words[1]),
                        Integer(words[2]),
                        SmoothingMask(words[3]),
                        Integer(words[4]),
                        Integer(words[5]),
                        Integer(words[6]),
                        Integer(words[7])));
            }
        }

        private static void ReadWeights(
            ModelMesh mesh,
            StreamReader reader,
            int count)
        {
            for (int i = 0; i < count; i++)
            {
                string[] words = ReadRow(reader);

                if (words.Length == 0 ||
                    words.Length % 2 != 0 ||
                    words.Length > 8)
                {
                    throw new InvalidDataException(
                        "Invalid skin weight row.");
                }

                List<ModelSkinWeight> weights =
                    new List<ModelSkinWeight>();

                for (int j = 0; j < words.Length; j += 2)
                {
                    double weight = Number(words[j + 1]);

                    if (weight < 0.0)
                        throw new InvalidDataException(
                            "Negative skin weight.");

                    if (weight > 0.0)
                    {
                        weights.Add(
                            new ModelSkinWeight(
                                words[j], weight));
                    }
                }

                if (weights.Count == 0)
                {
                    throw new InvalidDataException(
                        "Vertex has no positive skin weights.");
                }

                mesh.SkinWeights.Add(weights);
            }
        }

        internal static void ValidateFile(string file)
        {
            if (string.IsNullOrWhiteSpace(file))
                throw new ArgumentException(
                    "A model file is required.", "file");

            FileInfo info = new FileInfo(file);

            if (!info.Exists)
                throw new FileNotFoundException(
                    "ASCII model not found.", file);

            if (info.Length > MaximumFileSize)
                throw new InvalidDataException(
                    "ASCII model exceeds the 64 MB limit.");
        }

        internal static string[] Words(string line)
        {
            int comment = line.IndexOf('#');

            if (comment >= 0)
                line = line.Substring(0, comment);

            line = line.Trim();

            if (line.Length == 0)
                return new string[0];

            return Regex.Split(line, @"\s+");
        }

        internal static string[] ReadRow(StreamReader reader)
        {
            string line;

            while ((line = reader.ReadLine()) != null)
            {
                string[] words = Words(line);

                if (words.Length > 0)
                    return words;
            }

            throw new InvalidDataException(
                "Unexpected end of ASCII model.");
        }

        internal static void Require(
            string[] words,
            int minimumCount)
        {
            if (words.Length < minimumCount)
                throw new InvalidDataException(
                    "Incomplete ASCII model declaration.");
        }

        internal static double Number(string value)
        {
            double result = double.Parse(
                value,
                CultureInfo.InvariantCulture);

            if (double.IsNaN(result) ||
                double.IsInfinity(result) ||
                System.Math.Abs(result) > 1e12)
            {
                throw new InvalidDataException(
                    "Invalid model numeric value.");
            }

            return result;
        }

        internal static int Integer(string value)
        {
            return int.Parse(
                value,
                CultureInfo.InvariantCulture);
        }

        internal static int ReadCount(string[] words)
        {
            Require(words, 2);

            int count = Integer(words[1]);

            if (count < 0 || count > MaximumArrayCount)
                throw new InvalidDataException(
                    "Model array exceeds supported limits.");

            return count;
        }

        internal static ModelVector3 ReadVector3(
            string[] words,
            int offset)
        {
            Require(words, offset + 3);

            return new ModelVector3(
                Number(words[offset]),
                Number(words[offset + 1]),
                Number(words[offset + 2]));
        }

        internal static int SmoothingMask(string value)
        {
            long mask = long.Parse(
                value,
                CultureInfo.InvariantCulture);

            if (mask < int.MinValue ||
                mask > uint.MaxValue)
            {
                throw new InvalidDataException(
                    "Invalid smoothing-group mask.");
            }

            return unchecked((int)mask);
        }

        internal static bool IsResourceName(string value)
        {
            return !string.IsNullOrEmpty(value) &&
                   Regex.IsMatch(
                       value,
                       @"^[a-zA-Z0-9_\-]{1,64}$");
        }
    }
}