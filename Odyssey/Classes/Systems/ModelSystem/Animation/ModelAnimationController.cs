using System;
using Odyssey.Classes.Global.Shared.MathFunctions;
using Odyssey.Classes.Systems.ModelSystem.Geometry;

namespace Odyssey.Classes.Systems.ModelSystem.Animation
{
    public sealed class ModelAnimationController
    {
        private readonly ModelDocument _document;

        private ModelAnimationClip _clip;

        private double _position;
        private double _speed = 1.0;

        private bool _playing;
        private bool _loop;

        public event Action<string, bool> PlaybackChanged;

        public ModelAnimationController(ModelDocument document)
        {
            if (document == null)
                throw new ArgumentNullException("document");

            _document = document;
        }

        public ModelDocument Document
        {
            get { return _document; }
        }

        public ModelAnimationClip CurrentClip
        {
            get { return _clip; }
        }

        public bool HasClip
        {
            get { return _clip != null; }
        }

        public bool IsPlaying
        {
            get { return _playing; }
        }

        public double Position
        {
            get { return _position; }
        }

        public double Duration
        {
            get
            {
                return _clip == null ? 0.0 : _clip.Duration;
            }
        }

        public double NormalizedPosition
        {
            get
            {
                return Duration <= 0.0
                    ? 0.0
                    : Position / Duration;
            }
        }

        public double PlaybackSpeed
        {
            get { return _speed; }

            set
            {
                if (value <= 0.0 ||
                    double.IsNaN(value) ||
                    double.IsInfinity(value))
                {
                    throw new ArgumentOutOfRangeException(
                        "value");
                }

                _speed = value;
            }
        }

        public bool Loop
        {
            get { return _loop; }
            set { _loop = value; }
        }

        public void SelectClip(int index)
        {
            if (index < 0 ||
                index >= _document.Animations.Count)
            {
                throw new ArgumentOutOfRangeException("index");
            }

            _clip = _document.Animations[index];
            _position = 0.0;
            _playing = false;

            RaisePlaybackChanged("select");
        }

        public void SelectClip(string name)
        {
            ModelAnimationClip clip =
                _document.FindAnimation(name);

            if (clip == null)
                throw new ArgumentException(
                    "Animation not found: " + name, "name");

            SelectClip(_document.Animations.IndexOf(clip));
        }

        public void Play()
        {
            EnsureClip();

            if (_playing)
                return;

            if (Duration <= 0.0)
                return;

            if (_position >= Duration)
                _position = 0.0;

            _playing = true;

            RaisePlaybackChanged("toggle");
        }

        public void Pause()
        {
            if (!_playing)
                return;

            _playing = false;

            RaisePlaybackChanged("toggle");
        }

        public void TogglePlayback()
        {
            if (_playing)
                Pause();
            else
                Play();
        }

        public void Stop()
        {
            _playing = false;
            _position = 0.0;

            RaisePlaybackChanged("stop");
        }

        public void ClearClip()
        {
            _clip = null;
            _playing = false;
            _position = 0.0;

            RaisePlaybackChanged("stop");
        }

        public void Seek(double seconds)
        {
            EnsureClip();

            if (double.IsNaN(seconds) ||
                double.IsInfinity(seconds))
            {
                throw new ArgumentOutOfRangeException(
                    "seconds");
            }

            _position = System.Math.Max(
                0.0,
                System.Math.Min(Duration, seconds));

            RaisePlaybackChanged("seek");
        }

        public void SeekNormalized(double amount)
        {
            if (amount < 0.0 || amount > 1.0 ||
                double.IsNaN(amount))
            {
                throw new ArgumentOutOfRangeException(
                    "amount");
            }

            Seek(Duration * amount);
        }

        public void Update(double elapsedSeconds)
        {
            if (elapsedSeconds < 0.0 ||
                double.IsNaN(elapsedSeconds) ||
                double.IsInfinity(elapsedSeconds))
            {
                throw new ArgumentOutOfRangeException(
                    "elapsedSeconds");
            }

            if (!_playing || _clip == null)
                return;

            double next =
                _position + elapsedSeconds * _speed;

            if (double.IsInfinity(next))
                throw new ArgumentOutOfRangeException(
                    "elapsedSeconds");

            if (next >= Duration)
            {
                if (_loop && Duration > 0.0)
                {
                    _position = next % Duration;

                    RaisePlaybackChanged("loop");
                }
                else
                {
                    _position = Duration;
                    _playing = false;

                    RaisePlaybackChanged("finished");
                }
            }
            else
            {
                _position = next;
            }
        }

        public ModelTransform EvaluateLocalTransform(
            int nodeIndex)
        {
            if (nodeIndex < 0 ||
                nodeIndex >= _document.Nodes.Count)
            {
                throw new ArgumentOutOfRangeException(
                    "nodeIndex");
            }

            ModelTransform result =
                _document.Nodes[nodeIndex].LocalTransform;

            if (_clip == null)
                return result;

            ModelAnimationTrack translation =
                _clip.FindTrack(
                    nodeIndex,
                    ModelAnimationTrackType.Translation);

            ModelAnimationTrack rotation =
                _clip.FindTrack(
                    nodeIndex,
                    ModelAnimationTrackType.Rotation);

            ModelAnimationTrack scale =
                _clip.FindTrack(
                    nodeIndex,
                    ModelAnimationTrackType.Scale);

            if (translation != null)
                result.Position =
                    translation.EvaluateVector3(_position);

            if (rotation != null)
                result.Rotation =
                    rotation.EvaluateQuaternion(_position);

            if (scale != null)
                result.Scale =
                    scale.EvaluateVector3(_position);

            return result;
        }

        public ModelMatrix4x4 EvaluateWorldMatrix(int nodeIndex)
        {
            _document.ValidateHierarchy(nodeIndex);

            ModelMatrix4x4 result =
                ModelMatrix4x4.Identity;

            int current = nodeIndex;

            while (current >= 0)
            {
                result =
                    EvaluateLocalTransform(current).ToMatrix() *
                    result;

                current =
                    _document.Nodes[current].ParentIndex;
            }

            return result;
        }

        public ModelMatrix4x4[] EvaluatePose()
        {
            ModelMatrix4x4[] result =
                new ModelMatrix4x4[_document.NodeCount];

            for (int i = 0; i < result.Length; i++)
                result[i] = EvaluateWorldMatrix(i);

            return result;
        }

        private void EnsureClip()
        {
            if (_clip == null)
                throw new InvalidOperationException(
                    "No animation clip is selected.");
        }

        private void RaisePlaybackChanged(string reason)
        {
            Action<string, bool> handler = PlaybackChanged;

            if (handler != null)
                handler(reason, _playing);
        }
    }
}