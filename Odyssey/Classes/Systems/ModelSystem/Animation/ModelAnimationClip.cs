// Odyssey SDK: ModelAnimationClip.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.IO;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Odyssey.Classes.Systems.ModelSystem.Animation
{
    /// <summary>Provides model animation clip functionality in the Odyssey.Classes.Systems.ModelSystem.Animation namespace.</summary>
    public sealed class ModelAnimationClip
    {
        /// <summary>Stores the tracks.</summary>
        private readonly List<ModelAnimationTrack> _tracks;

        /// <summary>Gets or sets the name.</summary>
        public string Name { get; set; }
        /// <summary>Gets or sets the source model.</summary>
        public string SourceModel { get; set; }
        /// <summary>Gets or sets the animation root.</summary>
        public string AnimationRoot { get; set; }

        /// <summary>Gets or sets the length.</summary>
        public double Length { get; set; }
        /// <summary>Gets or sets the transition time.</summary>
        public double TransitionTime { get; set; }

        /// <summary>Gets or sets the inherited.</summary>
        public bool Inherited { get; set; }

        /// <summary>Initializes a new instance of <c>ModelAnimationClip</c>.</summary>
        /// <param name="name">The name value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: An animation name is required..</exception>
        public ModelAnimationClip(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException(
                    "An animation name is required.", "name");

            Name = name;

            SourceModel = string.Empty;
            AnimationRoot = string.Empty;

            _tracks = new List<ModelAnimationTrack>();
        }

        /// <summary>Gets the tracks.</summary>
        public ReadOnlyCollection<ModelAnimationTrack> Tracks
        {
            get { return _tracks.AsReadOnly(); }
        }

        /// <summary>Gets the track count.</summary>
        public int TrackCount
        {
            get { return _tracks.Count; }
        }

        /// <summary>Gets the duration.</summary>
        public double Duration
        {
            get
            {
                double duration = Length;

                foreach (ModelAnimationTrack track in _tracks)
                {
                    duration = System.Math.Max(
                        duration, track.Duration);
                }

                return duration;
            }
        }

        /// <summary>Gets whether this object has tracks.</summary>
        public bool HasTracks
        {
            get { return _tracks.Count > 0; }
        }

        /// <summary>Finds track.</summary>
        /// <param name="nodeIndex">The node index value.</param>
        /// <param name="type">The type value.</param>
        /// <returns>The resulting <c>ModelAnimationTrack</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public ModelAnimationTrack FindTrack(
            int nodeIndex,
            ModelAnimationTrackType type)
        {
            foreach (ModelAnimationTrack track in _tracks)
            {
                if (track.NodeIndex == nodeIndex &&
                    track.TrackType == type)
                {
                    return track;
                }
            }

            return null;
        }

        /// <summary>Adds track.</summary>
        /// <param name="track">The track value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: track.</exception>
        /// <exception cref="InvalidDataException">An explicit check fails: Duplicate animation channel..</exception>
        public void AddTrack(ModelAnimationTrack track)
        {
            if (track == null)
                throw new ArgumentNullException("track");

            if (FindTrack(
                track.NodeIndex,
                track.TrackType) != null)
            {
                throw new InvalidDataException(
                    "Duplicate animation channel.");
            }

            _tracks.Add(track);
        }

        /// <summary>Validates the current object.</summary>
        /// <param name="nodeCount">The node count value.</param>
        /// <exception cref="InvalidDataException">An explicit check fails: Invalid animation length.; Animation target is out of range.; Empty animation track..</exception>
        public void Validate(int nodeCount)
        {
            if (Length < 0.0 ||
                double.IsNaN(Length) ||
                double.IsInfinity(Length))
            {
                throw new InvalidDataException(
                    "Invalid animation length.");
            }

            foreach (ModelAnimationTrack track in _tracks)
            {
                if (track.NodeIndex >= nodeCount)
                    throw new InvalidDataException(
                        "Animation target is out of range.");

                if (track.KeyframeCount == 0)
                    throw new InvalidDataException(
                        "Empty animation track.");
            }
        }

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public override string ToString()
        {
            return string.Format(
                "{0} ({1:0.00}s){2}",
                Name,
                Duration,
                Inherited ? " [Inherited]" : string.Empty);
        }
    }
}