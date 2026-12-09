// Odyssey SDK: AsciiAnimations.cs
// Copyright (C) 2026 LordVaderCW (Odyssey contributions only)
// GhostRigger adaptation: Copyright (c) 2026 GhostRigger Contributors, MIT License.
// Upstream: https://github.com/CrispyW0nton/Ghost-Studio
// Verified historical reference: 6567e088d3d08cc9d291caeda6cd183130710778.
// The revision originally consulted for this adaptation was not recorded.
// See THIRD-PARTY-NOTICES.md for the full MIT notice, source mapping and history.
// LordVaderCW's contributions are offered under GNU GPL version 3 only; see LICENSE.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.IO;
using System.Collections.Generic;

using Odyssey.Classes.Global.Shared.MathFunctions;
using Odyssey.Classes.Systems.ModelSystem.Geometry;
using Odyssey.Classes.Systems.ModelSystem.Animation;

namespace Odyssey.Classes.Systems.ModelSystem.ASCII
{
    // Adapted from GhostRigger's ASCII animation-block/controller
    // separation and named-node track matching.
    // Retain the original GhostRigger licence and attribution.

    /// <summary>Provides ascii animations functionality in the Odyssey.Classes.Systems.ModelSystem.ASCII namespace.</summary>
    public static class AsciiAnimations
    {
        /// <summary>Stores the maximum supermodel depth.</summary>
        public const int MaximumSupermodelDepth = 32;
        /// <summary>Stores the maximum animation count.</summary>
        public const int MaximumAnimationCount = 4096;
        /// <summary>Stores the maximum keyframe count.</summary>
        public const int MaximumKeyframeCount = 1000000;

        /// <summary>Provides animation source functionality in the Odyssey.Classes.Systems.ModelSystem.ASCII namespace.</summary>
        private sealed class AnimationSource
        {
            /// <summary>Stores the file path.</summary>
            public string FilePath;
            /// <summary>Stores the name.</summary>
            public string Name;
            /// <summary>Stores the parent.</summary>
            public string Parent;
        }

        /// <summary>Reads the current object.</summary>
        /// <param name="file">The file value.</param>
        /// <param name="document">The document value.</param>
        /// <param name="supermodelResolver">The supermodel resolver callback. The default is null.</param>
        /// <returns>The value of <c>result</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: document.</exception>
        public static List<ModelAnimationClip> Read(
            string file,
            ModelDocument document,
            Func<string, string> supermodelResolver = null)
        {
            if (document == null)
                throw new ArgumentNullException("document");

            List<AnimationSource> sources =
                GetSources(
                    file,
                    supermodelResolver,
                    document.Warnings);

            List<ModelAnimationClip> result =
                new List<ModelAnimationClip>();

            HashSet<string> claimed =
                new HashSet<string>(
                    StringComparer.OrdinalIgnoreCase);

            Dictionary<string, int> names =
                BuildNodeLookup(document);

            for (int i = 0; i < sources.Count; i++)
            {
                AnimationSource source = sources[i];

                Dictionary<string, int> targets =
                    new Dictionary<string, int>(
                        names,
                        StringComparer.OrdinalIgnoreCase);

                int root;

                if (names.TryGetValue(
                    sources[0].Name, out root) &&
                    !targets.ContainsKey(source.Name))
                {
                    targets.Add(source.Name, root);
                }

                List<ModelAnimationClip> clips;

                try
                {
                    clips = ReadSource(
                        source,
                        targets,
                        document.Warnings);
                }
                catch (IOException ex)
                {
                    if (i == 0)
                        throw;

                    document.Warnings.Add(
                        source.Name + ": " + ex.Message);

                    continue;
                }
                catch (InvalidDataException ex)
                {
                    if (i == 0)
                        throw;

                    document.Warnings.Add(
                        source.Name + ": " + ex.Message);

                    continue;
                }
                catch (FormatException ex)
                {
                    if (i == 0)
                        throw;

                    document.Warnings.Add(
                        source.Name + ": " + ex.Message);

                    continue;
                }
                catch (OverflowException ex)
                {
                    if (i == 0)
                        throw;

                    document.Warnings.Add(
                        source.Name + ": " + ex.Message);

                    continue;
                }

                foreach (ModelAnimationClip clip in clips)
                {
                    if (!claimed.Add(clip.Name))
                        continue;

                    if (!clip.HasTracks)
                        continue;

                    clip.SourceModel = source.Name;
                    clip.Inherited = i > 0;

                    result.Add(clip);
                }
            }

            return result;
        }

        /// <summary>Builds node lookup.</summary>
        /// <param name="document">The document value.</param>
        /// <returns>The value of <c>result</c>.</returns>
        private static Dictionary<string, int> BuildNodeLookup(
            ModelDocument document)
        {
            Dictionary<string, int> result =
                new Dictionary<string, int>(
                    StringComparer.OrdinalIgnoreCase);

            HashSet<string> duplicates =
                new HashSet<string>(
                    StringComparer.OrdinalIgnoreCase);

            for (int i = 0; i < document.Nodes.Count; i++)
            {
                string name = document.Nodes[i].Name;

                if (duplicates.Contains(name))
                    continue;

                if (result.ContainsKey(name))
                {
                    result.Remove(name);
                    duplicates.Add(name);

                    document.Warnings.Add(
                        "Ambiguous animation target: " + name);

                    continue;
                }

                result.Add(name, i);
            }

            return result;
        }

        /// <summary>Reads header.</summary>
        /// <param name="file">The file value.</param>
        /// <returns>The value of <c>source</c>.</returns>
        private static AnimationSource ReadHeader(string file)
        {
            AsciiModel.ValidateFile(file);

            AnimationSource source =
                new AnimationSource();

            source.FilePath = Path.GetFullPath(file);
            source.Name = Path.GetFileNameWithoutExtension(file);

            using (StreamReader reader = new StreamReader(file))
            {
                string line;

                while ((line = reader.ReadLine()) != null)
                {
                    string[] words = AsciiModel.Words(line);

                    if (words.Length == 0)
                        continue;

                    string key = words[0].ToLowerInvariant();

                    if (key == "node" ||
                        key == "newanim" ||
                        key == "beginmodelgeom")
                    {
                        break;
                    }

                    if (key == "newmodel")
                    {
                        AsciiModel.Require(words, 2);
                        source.Name = words[1];
                    }

                    if (key == "setsupermodel")
                    {
                        AsciiModel.Require(words, 3);
                        source.Parent = words[2];
                    }
                }
            }

            return source;
        }

        /// <summary>Gets sources.</summary>
        /// <param name="file">The file value.</param>
        /// <param name="resolver">The resolver callback.</param>
        /// <param name="warnings">The warnings value.</param>
        /// <returns>The value of <c>sources</c>.</returns>
        private static List<AnimationSource> GetSources(
            string file,
            Func<string, string> resolver,
            List<string> warnings)
        {
            List<AnimationSource> sources =
                new List<AnimationSource>();

            AnimationSource first = ReadHeader(file);

            sources.Add(first);

            HashSet<string> visitedNames =
                new HashSet<string>(
                    StringComparer.OrdinalIgnoreCase);

            HashSet<string> visitedPaths =
                new HashSet<string>(
                    StringComparer.OrdinalIgnoreCase);

            visitedNames.Add(first.Name);
            visitedPaths.Add(first.FilePath);

            while (true)
            {
                string parent =
                    sources[sources.Count - 1].Parent;

                if (string.IsNullOrEmpty(parent) ||
                    parent.Equals(
                        "NULL",
                        StringComparison.OrdinalIgnoreCase))
                {
                    break;
                }

                if (!AsciiModel.IsResourceName(parent))
                {
                    warnings.Add(
                        "Invalid supermodel name: " + parent);
                    break;
                }

                if (!visitedNames.Add(parent))
                {
                    warnings.Add(
                        "Cyclic supermodel chain: " + parent);
                    break;
                }

                if (sources.Count >= MaximumSupermodelDepth)
                {
                    warnings.Add(
                        "Supermodel depth limit reached.");
                    break;
                }

                try
                {
                    string next =
                        resolver == null
                            ? null
                            : resolver(parent);

                    if (string.IsNullOrEmpty(next) ||
                        !File.Exists(next))
                    {
                        warnings.Add(
                            "Missing supermodel: " + parent);

                        break;
                    }

                    next = Path.GetFullPath(next);

                    if (!visitedPaths.Add(next))
                    {
                        warnings.Add(
                            "Cyclic supermodel file: " + next);

                        break;
                    }

                    sources.Add(ReadHeader(next));
                }
                catch (IOException ex)
                {
                    warnings.Add(
                        parent + ": " + ex.Message);
                    break;
                }
                catch (InvalidDataException ex)
                {
                    warnings.Add(
                        parent + ": " + ex.Message);
                    break;
                }
                catch (UnauthorizedAccessException ex)
                {
                    warnings.Add(
                        parent + ": " + ex.Message);
                    break;
                }
            }

            return sources;
        }

        /// <summary>Reads local animation channels from an in-memory ASCII model. Unsupported channels remain warnings; source-preserving editors must retain their original text.</summary>
        public static List<ModelAnimationClip> Parse(string text, ModelDocument document)
        {
            if (text == null || document == null) throw new ArgumentNullException("text");
            if (text.Length > AsciiModel.MaximumFileSize) throw new InvalidDataException("ASCII model exceeds the source size limit.");
            List<ModelAnimationClip> clips;
            using (var reader = new StringReader(text)) clips = ReadSource(reader, BuildNodeLookup(document), document.Warnings);
            foreach (var clip in clips) clip.SourceModel = document.Name;
            return clips;
        }

        private static List<ModelAnimationClip> ReadSource(
            AnimationSource source,
            Dictionary<string, int> names,
            List<string> warnings)
        {
            using (var reader = new StreamReader(source.FilePath)) return ReadSource(reader, names, warnings);
        }

        private static List<ModelAnimationClip> ReadSource(
            TextReader reader,
            Dictionary<string, int> names,
            List<string> warnings)
        {
            List<ModelAnimationClip> clips =
                new List<ModelAnimationClip>();

            ModelAnimationClip clip = null;

            string nodeName = null;

            {
                string line;

                while ((line = reader.ReadLine()) != null)
                {
                    string[] words = AsciiModel.Words(line);

                    if (words.Length == 0)
                        continue;

                    string key = words[0].ToLowerInvariant();

                    if (key == "newanim")
                    {
                        AsciiModel.Require(words, 2);

                        if (clip != null ||
                            clips.Count >= MaximumAnimationCount)
                        {
                            throw new InvalidDataException(
                                "Invalid animation block.");
                        }

                        clip = new ModelAnimationClip(words[1]);

                        nodeName = null;

                        continue;
                    }

                    if (clip == null)
                        continue;

                    switch (key)
                    {
                        case "doneanim":
                            clips.Add(clip);
                            clip = null;
                            nodeName = null;
                            continue;

                        case "length":
                            AsciiModel.Require(words, 2);
                            clip.Length = AsciiModel.Number(words[1]);

                            if (clip.Length < 0.0)
                                throw new InvalidDataException(
                                    "Negative animation duration.");

                            continue;

                        case "transtime":
                            AsciiModel.Require(words, 2);
                            clip.TransitionTime =
                                AsciiModel.Number(words[1]);
                            continue;

                        case "animroot":
                            AsciiModel.Require(words, 2);
                            clip.AnimationRoot = words[1];
                            continue;

                        case "node":
                            AsciiModel.Require(words, 3);
                            nodeName = words[2];
                            continue;

                        case "endnode":
                            nodeName = null;
                            continue;
                    }

                    if (nodeName == null)
                        continue;

                    bool keyed = key.EndsWith(
                        "key",
                        StringComparison.Ordinal);

                    string field = keyed
                        ? key.Substring(0, key.Length - 3)
                        : key;

                    ModelAnimationTrackType type;

                    if (field == "position")
                        type = ModelAnimationTrackType.Translation;

                    else if (field == "orientation")
                        type = ModelAnimationTrackType.Rotation;

                    else if (field == "scale")
                        type = ModelAnimationTrackType.Scale;

                    else
                    {
                        if (keyed)
                        {
                            warnings.Add(
                                clip.Name +
                                ": unsupported controller " +
                                key);
                        }

                        continue;
                    }

                    int index;

                    bool matched =
                        names.TryGetValue(nodeName, out index);

                    ModelAnimationTrack track =
                        ReadTrack(
                            reader,
                            words,
                            keyed,
                            matched ? index : 0,
                            nodeName,
                            type);

                    if (matched && track.KeyframeCount > 0)
                        clip.AddTrack(track);
                    else if (!matched)
                        warnings.Add(clip.Name + ": animation target '" + nodeName + "' is absent from the preview hierarchy; its source is retained.");
                }
            }

            if (clip != null)
                throw new InvalidDataException(
                    "Unterminated animation block.");

            return clips;
        }

        /// <summary>Reads track.</summary>
        /// <param name="reader">The reader value.</param>
        /// <param name="words">The words value.</param>
        /// <param name="keyed">The keyed value.</param>
        /// <param name="nodeIndex">The node index value.</param>
        /// <param name="nodeName">The node name value.</param>
        /// <param name="type">The type value.</param>
        /// <returns>The resulting <c>ModelAnimationTrack</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="InvalidDataException">An explicit check fails: Unterminated animation controller or key limit reached..</exception>
        private static ModelAnimationTrack ReadTrack(
            TextReader reader,
            string[] words,
            bool keyed,
            int nodeIndex,
            string nodeName,
            ModelAnimationTrackType type)
        {
            ModelAnimationTrack track =
                new ModelAnimationTrack(
                    nodeIndex,
                    nodeName,
                    type);

            bool terminated =
                keyed && words.Length == 1;

            int count = 1;

            if (keyed && !terminated)
                count = AsciiModel.ReadCount(words);

            if (terminated)
                count = MaximumKeyframeCount;

            for (int i = 0; i < count; i++)
            {
                string[] row = keyed
                    ? AsciiModel.ReadRow(reader)
                    : words;

                if (terminated &&
                    row[0].Equals(
                        "endlist",
                        StringComparison.OrdinalIgnoreCase))
                {
                    return track;
                }

                double time = keyed
                    ? AsciiModel.Number(row[0])
                    : 0.0;

                if (type == ModelAnimationTrackType.Rotation)
                {
                    AsciiModel.Require(row, 5);

                    ModelQuaternion rotation =
                        ModelQuaternion.FromAxisAngle(
                            AsciiModel.ReadVector3(row, 1),
                            AsciiModel.Number(row[4]));

                    track.AddKeyframe(
                        new ModelAnimationKeyframe(
                            time, rotation));
                }
                else if (type == ModelAnimationTrackType.Scale)
                {
                    AsciiModel.Require(row, 2);

                    double scale =
                        AsciiModel.Number(row[1]);

                    track.AddKeyframe(
                        new ModelAnimationKeyframe(
                            time,
                            new ModelVector3(
                                scale, scale, scale)));
                }
                else
                {
                    track.AddKeyframe(
                        new ModelAnimationKeyframe(
                            time,
                            AsciiModel.ReadVector3(row, 1)));
                }
            }

            if (terminated)
                throw new InvalidDataException(
                    "Unterminated animation controller or key limit reached.");

            return track;
        }
    }
}
