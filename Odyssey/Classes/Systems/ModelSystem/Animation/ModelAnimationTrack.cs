using System;
using System.IO;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Odyssey.Classes.Global.Shared.MathFunctions;

namespace Odyssey.Classes.Systems.ModelSystem.Animation
{
    public sealed class ModelAnimationTrack
    {
        private readonly List<ModelAnimationKeyframe> _keys;

        public int NodeIndex { get; private set; }
        public string NodeName { get; private set; }

        public ModelAnimationTrackType TrackType
        {
            get;
            private set;
        }

        public ModelAnimationTrack(
            int nodeIndex,
            string nodeName,
            ModelAnimationTrackType trackType)
        {
            if (nodeIndex < 0)
                throw new ArgumentOutOfRangeException(
                    "nodeIndex");

            if (!Enum.IsDefined(
                typeof(ModelAnimationTrackType),
                trackType))
            {
                throw new ArgumentOutOfRangeException(
                    "trackType");
            }

            NodeIndex = nodeIndex;
            NodeName = nodeName ?? string.Empty;
            TrackType = trackType;

            _keys = new List<ModelAnimationKeyframe>();
        }

        public ReadOnlyCollection<ModelAnimationKeyframe>
            Keyframes
        {
            get { return _keys.AsReadOnly(); }
        }

        public int KeyframeCount
        {
            get { return _keys.Count; }
        }

        public double Duration
        {
            get
            {
                return _keys.Count == 0
                    ? 0.0
                    : _keys[_keys.Count - 1].Time;
            }
        }

        public int ComponentCount
        {
            get
            {
                return TrackType ==
                    ModelAnimationTrackType.Rotation ? 4 : 3;
            }
        }

        public string GLTFPath
        {
            get
            {
                switch (TrackType)
                {
                    case ModelAnimationTrackType.Translation:
                        return "translation";

                    case ModelAnimationTrackType.Rotation:
                        return "rotation";

                    case ModelAnimationTrackType.Scale:
                        return "scale";

                    default:
                        throw new InvalidOperationException();
                }
            }
        }

        public void AddKeyframe(ModelAnimationKeyframe key)
        {
            if (key == null)
                throw new ArgumentNullException("key");

            if (_keys.Count > 0 &&
                key.Time <= _keys[_keys.Count - 1].Time)
            {
                throw new InvalidDataException(
                    "Animation key times must increase.");
            }

            if (TrackType == ModelAnimationTrackType.Rotation)
            {
                ModelQuaternion rotation =
                    key.GetQuaternion().Normalized();

                if (_keys.Count > 0)
                {
                    ModelQuaternion previous =
                        _keys[_keys.Count - 1].GetQuaternion();

                    if (ModelQuaternion.Dot(
                        previous, rotation) < 0.0)
                    {
                        rotation = new ModelQuaternion(
                            -rotation.X,
                            -rotation.Y,
                            -rotation.Z,
                            -rotation.W);
                    }
                }

                key = new ModelAnimationKeyframe(
                    key.Time, rotation);
            }

            _keys.Add(key);
        }

        public ModelVector4 Evaluate(double time)
        {
            if (double.IsNaN(time) ||
                double.IsInfinity(time))
            {
                throw new ArgumentOutOfRangeException("time");
            }

            if (_keys.Count == 0)
                throw new InvalidOperationException(
                    "The animation track has no keyframes.");

            if (time <= _keys[0].Time)
                return _keys[0].Value;

            if (time >= Duration)
                return _keys[_keys.Count - 1].Value;

            int low = 0;
            int high = _keys.Count - 1;

            while (high - low > 1)
            {
                int middle = low + (high - low) / 2;

                if (_keys[middle].Time <= time)
                    low = middle;
                else
                    high = middle;
            }

            ModelAnimationKeyframe a = _keys[low];
            ModelAnimationKeyframe b = _keys[high];

            double amount =
                (time - a.Time) / (b.Time - a.Time);

            if (TrackType == ModelAnimationTrackType.Rotation)
            {
                ModelQuaternion rotation =
                    ModelQuaternion.Slerp(
                        a.GetQuaternion(),
                        b.GetQuaternion(),
                        amount);

                return new ModelVector4(
                    rotation.X,
                    rotation.Y,
                    rotation.Z,
                    rotation.W);
            }

            return ModelVector4.Lerp(
                a.Value,
                b.Value,
                amount);
        }

        public ModelVector3 EvaluateVector3(double time)
        {
            ModelVector4 value = Evaluate(time);

            return new ModelVector3(
                value.X,
                value.Y,
                value.Z);
        }

        public ModelQuaternion EvaluateQuaternion(double time)
        {
            if (TrackType != ModelAnimationTrackType.Rotation)
                throw new InvalidOperationException(
                    "The track is not a rotation track.");

            ModelVector4 value = Evaluate(time);

            return new ModelQuaternion(
                value.X,
                value.Y,
                value.Z,
                value.W);
        }
    }
}