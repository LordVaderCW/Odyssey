using System;
using System.IO;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Odyssey.Classes.Systems.ModelSystem.Animation
{
    public sealed class ModelAnimationClip
    {
        private readonly List<ModelAnimationTrack> _tracks;

        public string Name { get; set; }
        public string SourceModel { get; set; }
        public string AnimationRoot { get; set; }

        public double Length { get; set; }
        public double TransitionTime { get; set; }

        public bool Inherited { get; set; }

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

        public ReadOnlyCollection<ModelAnimationTrack> Tracks
        {
            get { return _tracks.AsReadOnly(); }
        }

        public int TrackCount
        {
            get { return _tracks.Count; }
        }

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

        public bool HasTracks
        {
            get { return _tracks.Count > 0; }
        }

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