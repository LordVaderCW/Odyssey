// Odyssey SDK: AsciiModel.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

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
    /// <summary>Provides ascii model functionality in the Odyssey.Classes.Systems.ModelSystem.ASCII namespace.</summary>
    public static class AsciiModel
    {
        /// <summary>Stores the maximum file size.</summary>
        public const long MaximumFileSize = 64L * 1024L * 1024L;
        /// <summary>Stores the maximum node count.</summary>
        public const int MaximumNodeCount = 10000;
        /// <summary>Stores the maximum array count.</summary>
        public const int MaximumArrayCount = 1000000;

        /// <summary>Reads the current object.</summary>
        /// <param name="file">The file value.</param>
        /// <returns>The value of <c>Read(file, null, true)</c>.</returns>
        public static ModelDocument Read(string file)
        {
            return Read(file, null, true);
        }

        /// <summary>Reads the current object.</summary>
        /// <param name="file">The file value.</param>
        /// <param name="supermodelResolver">The supermodel resolver callback.</param>
        /// <returns>The value of <c>Read(file, supermodelResolver, true)</c>.</returns>
        public static ModelDocument Read(
            string file,
            Func<string, string> supermodelResolver)
        {
            return Read(file, supermodelResolver, true);
        }

        /// <summary>Reads the current object.</summary>
        /// <param name="file">The file value.</param>
        /// <param name="supermodelResolver">The supermodel resolver callback.</param>
        /// <param name="loadAnimations">The load animations value.</param>
        /// <returns>The value of <c>document</c>.</returns>
        /// <exception cref="InvalidDataException">An explicit check fails: Invalid node declaration.; Incomplete or empty ASCII model..</exception>
        public static ModelDocument Read(
            string file,
            Func<string, string> supermodelResolver,
            bool loadAnimations)
        {
            ValidateFile(file);

            ModelDocument document;
            using (StreamReader reader = new StreamReader(file))
                document = ReadGeometry(reader, Path.GetFileNameWithoutExtension(file));
            document.SourcePath = Path.GetFullPath(file);
            if (loadAnimations) document.Animations.AddRange(AsciiAnimations.Read(file, document, supermodelResolver));
            document.Validate();
            return document;
        }

        /// <summary>Parses an ASCII source buffer without filesystem staging. Local animation channels are loaded; inherited supermodels are not resolved.</summary>
        public static ModelDocument Parse(string text, bool loadAnimations = true)
        {
            if (text == null) throw new ArgumentNullException("text");
            if (text.Length > MaximumFileSize) throw new InvalidDataException("ASCII model exceeds the source size limit.");
            ModelDocument document;
            using (var reader = new StringReader(text)) document = ReadGeometry(reader, "model");
            if (loadAnimations) document.Animations.AddRange(AsciiAnimations.Parse(text, document));
            if (document.HasSupermodel) document.Warnings.Add("Inherited supermodel animations are not loaded in this source-buffer preview.");
            document.Validate(); return document;
        }

        private static ModelDocument ReadGeometry(TextReader reader, string defaultName)
        {
            ModelDocument document = new ModelDocument { Name = defaultName };
            ModelNode node = null;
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

            return document;
        }

        /// <summary>Converts the current object.</summary>
        /// <param name="file">The file value.</param>
        /// <param name="texturePng">The texture png callback.</param>
        /// <param name="supermodelAscii">The supermodel ascii callback. The default is null.</param>
        /// <returns>The value of <c>exporter.Export(document, texturePng)</c>.</returns>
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

        /// <summary>Reads header.</summary>
        /// <param name="document">The document value.</param>
        /// <param name="key">The key value.</param>
        /// <param name="words">The words value.</param>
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

        /// <summary>Reads node property.</summary>
        /// <param name="document">The document value.</param>
        /// <param name="node">The node value.</param>
        /// <param name="key">The key value.</param>
        /// <param name="words">The words value.</param>
        /// <param name="reader">The reader value.</param>
        private static void ReadNodeProperty(
            ModelDocument document,
            ModelNode node,
            string key,
            string[] words,
            TextReader reader)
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

                    case "bitmap2":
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

        /// <summary>Checks mesh.</summary>
        /// <param name="node">The node value.</param>
        /// <returns>The value of <c>node.Mesh</c>.</returns>
        private static ModelMesh EnsureMesh(ModelNode node)
        {
            if (node.Mesh == null)
                node.Mesh = new ModelMesh();

            return node.Mesh;
        }

        /// <summary>Reads vertices.</summary>
        /// <param name="mesh">The mesh value.</param>
        /// <param name="reader">The reader value.</param>
        /// <param name="count">The count value.</param>
        private static void ReadVertices(
            ModelMesh mesh,
            TextReader reader,
            int count)
        {
            for (int i = 0; i < count; i++)
            {
                string[] words = ReadRow(reader);

                mesh.Vertices.Add(
                    ReadVector3(words, 0));
            }
        }

        /// <summary>Reads texture vertices.</summary>
        /// <param name="document">The document value.</param>
        /// <param name="node">The node value.</param>
        /// <param name="reader">The reader value.</param>
        /// <param name="count">The count value.</param>
        /// <exception cref="InvalidDataException">An explicit check fails: Invalid texture coordinate..</exception>
        private static void ReadTextureVertices(
            ModelDocument document,
            ModelNode node,
            TextReader reader,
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

        /// <summary>Reads faces.</summary>
        /// <param name="mesh">The mesh value.</param>
        /// <param name="reader">The reader value.</param>
        /// <param name="count">The count value.</param>
        private static void ReadFaces(
            ModelMesh mesh,
            TextReader reader,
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

        /// <summary>Reads weights.</summary>
        /// <param name="mesh">The mesh value.</param>
        /// <param name="reader">The reader value.</param>
        /// <param name="count">The count value.</param>
        /// <exception cref="InvalidDataException">An explicit check fails: Invalid skin weight row.; Negative skin weight.; Vertex has no positive skin weights..</exception>
        private static void ReadWeights(
            ModelMesh mesh,
            TextReader reader,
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

        /// <summary>Validates file.</summary>
        /// <param name="file">The file value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: A model file is required..</exception>
        /// <exception cref="FileNotFoundException">An explicit check fails: ASCII model not found..</exception>
        /// <exception cref="InvalidDataException">An explicit check fails: ASCII model exceeds the 64 MB limit..</exception>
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

        /// <summary>Performs the words operation.</summary>
        /// <param name="line">The line value.</param>
        /// <returns>The resulting <c>string[]</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Reads row.</summary>
        /// <param name="reader">The reader value.</param>
        /// <returns>The value of <c>words</c>.</returns>
        /// <exception cref="InvalidDataException">An explicit check fails: Unexpected end of ASCII model..</exception>
        internal static string[] ReadRow(TextReader reader)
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

        /// <summary>Performs the require operation.</summary>
        /// <param name="words">The words value.</param>
        /// <param name="minimumCount">The minimum count value.</param>
        /// <exception cref="InvalidDataException">An explicit check fails: Incomplete ASCII model declaration..</exception>
        internal static void Require(
            string[] words,
            int minimumCount)
        {
            if (words.Length < minimumCount)
                throw new InvalidDataException(
                    "Incomplete ASCII model declaration.");
        }

        /// <summary>Performs the number operation.</summary>
        /// <param name="value">The value value.</param>
        /// <returns>The value of <c>result</c>.</returns>
        /// <exception cref="InvalidDataException">An explicit check fails: Invalid model numeric value..</exception>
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

        /// <summary>Performs the integer operation.</summary>
        /// <param name="value">The value value.</param>
        /// <returns>The value of <c>int.Parse( value, CultureInfo.InvariantCulture)</c>.</returns>
        internal static int Integer(string value)
        {
            return int.Parse(
                value,
                CultureInfo.InvariantCulture);
        }

        /// <summary>Reads count.</summary>
        /// <param name="words">The words value.</param>
        /// <returns>The value of <c>count</c>.</returns>
        /// <exception cref="InvalidDataException">An explicit check fails: Model array exceeds supported limits..</exception>
        internal static int ReadCount(string[] words)
        {
            Require(words, 2);

            int count = Integer(words[1]);

            if (count < 0 || count > MaximumArrayCount)
                throw new InvalidDataException(
                    "Model array exceeds supported limits.");

            return count;
        }

        /// <summary>Reads vector3.</summary>
        /// <param name="words">The words value.</param>
        /// <param name="offset">The offset value.</param>
        /// <returns>The resulting <c>ModelVector3</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Performs the smoothing mask operation.</summary>
        /// <param name="value">The value value.</param>
        /// <returns>The value of <c>unchecked((int)mask)</c>.</returns>
        /// <exception cref="InvalidDataException">An explicit check fails: Invalid smoothing-group mask..</exception>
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

        /// <summary>Evaluates the IsResourceName predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="value">The value value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        internal static bool IsResourceName(string value)
        {
            return !string.IsNullOrEmpty(value) &&
                   Regex.IsMatch(
                       value,
                       @"^[a-zA-Z0-9_\-]{1,64}$");
        }
    }
}
