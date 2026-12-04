using System;
using System.IO;
using System.Threading.Tasks;

using Odyssey.Classes.Global.Shared.MathFunctions;
using Odyssey.Classes.Systems.ModelSystem.ASCII;
using Odyssey.Classes.Systems.ModelSystem.Geometry;
using Odyssey.Classes.Systems.ModelSystem.Animation;
using Odyssey.Classes.Systems.ModelSystem.Export;

namespace Odyssey.Classes.Systems.ModelSystem.Preview
{
    public sealed class ModelPreviewController : IModelPreviewController
    {
        private ModelDocument _document;

        private ModelAnimationController _animation;

        private ModelPreviewState _state;

        private Func<string, byte[]> _textureReader;

        private bool _disposed;

        public event EventHandler ModelChanged;
        public event EventHandler StateChanged;
        public event EventHandler FrameUpdated;

        public event Action<string, bool> PlaybackChanged;

        public event Action<bool> SendToMax;

        public ModelPreviewDisplaySettings DisplaySettings
        {
            get;
            private set;
        }

        public string ModelName { get; private set; }

        public string StatusMessage { get; private set; }

        public string LastError { get; private set; }

        public ModelPreviewController()
        {
            DisplaySettings =
                new ModelPreviewDisplaySettings();

            ModelName = string.Empty;
            StatusMessage = string.Empty;
            LastError = string.Empty;

            _state = ModelPreviewState.Empty;
        }

        public ModelPreviewController(string asciiPath)
            : this()
        {
            LoadModel(asciiPath);
        }

        public ModelPreviewController(
            ModelDocument document)
            : this()
        {
            ReplaceModel(document);
        }

        public ModelDocument Document
        {
            get { return _document; }
        }

        public ModelAnimationController Animation
        {
            get { return _animation; }
        }

        public ModelPreviewState State
        {
            get { return _state; }
        }

        public bool IsReady
        {
            get
            {
                return _state ==
                    ModelPreviewState.Ready;
            }
        }

        public bool IsLoading
        {
            get
            {
                return _state ==
                    ModelPreviewState.Loading;
            }
        }

        public bool IsDisposed
        {
            get { return _disposed; }
        }

        public bool HasModel
        {
            get { return _document != null; }
        }

        public bool HasAnimations
        {
            get
            {
                return HasModel &&
                       _document.AnimationCount > 0;
            }
        }

        public int AnimationCount
        {
            get
            {
                return HasModel
                    ? _document.AnimationCount
                    : 0;
            }
        }

        public void ConfigureTextureReader(
            Func<string, byte[]> reader)
        {
            EnsureNotDisposed();

            _textureReader = reader;
        }

        public void ShowLoading(string modelName)
        {
            EnsureNotDisposed();

            if (_animation != null)
                _animation.Stop();

            LastError = string.Empty;

            StatusMessage =
                "Loading " + modelName;

            SetState(ModelPreviewState.Loading);
        }

        public void ShowLoadError(string message)
        {
            EnsureNotDisposed();

            if (_animation != null)
                _animation.Stop();

            LastError =
                message ?? "Unknown model error.";

            StatusMessage =
                "Preview unavailable: " + LastError;

            SetState(ModelPreviewState.Failed);
        }

        public void CancelLoading()
        {
            EnsureNotDisposed();

            if (!IsLoading)
                return;

            StatusMessage = HasModel
                ? "Model ready."
                : "No model loaded.";

            SetState(
                HasModel
                    ? ModelPreviewState.Ready
                    : ModelPreviewState.Empty);
        }

        public void LoadModel(
            string asciiPath,
            Func<string, string> supermodelResolver = null)
        {
            EnsureNotDisposed();

            ShowLoading(
                Path.GetFileNameWithoutExtension(asciiPath));

            try
            {
                ModelDocument document =
                    AsciiModel.Read(
                        asciiPath,
                        supermodelResolver);

                ReplaceModel(document);
            }
            catch (Exception ex)
            {
                ShowLoadError(ex.Message);
                throw;
            }
        }

        public bool TryLoadModel(
            string asciiPath,
            out string error,
            Func<string, string> supermodelResolver = null)
        {
            EnsureNotDisposed();

            try
            {
                LoadModel(
                    asciiPath,
                    supermodelResolver);

                error = string.Empty;

                return true;
            }
            catch (IOException ex)
            {
                error = ex.Message;
                return false;
            }
            catch (InvalidDataException ex)
            {
                error = ex.Message;
                return false;
            }
            catch (UnauthorizedAccessException ex)
            {
                error = ex.Message;
                return false;
            }
            catch (FormatException ex)
            {
                error = ex.Message;
                return false;
            }
            catch (ArgumentException ex)
            {
                error = ex.Message;
                return false;
            }
            catch (OverflowException ex)
            {
                error = ex.Message;
                return false;
            }
        }

        public void ReplaceModel(
            string asciiPath,
            Func<string, string> supermodelResolver = null)
        {
            LoadModel(
                asciiPath,
                supermodelResolver);
        }

        public void ReplaceModel(ModelDocument document)
        {
            EnsureNotDisposed();

            if (document == null)
                throw new ArgumentNullException(
                    "document");

            document.Validate();

            DetachAnimation();

            _document = document;

            _animation =
                new ModelAnimationController(document);

            _animation.PlaybackChanged +=
                AnimationPlaybackChanged;

            ModelName = document.Name;

            LastError = string.Empty;

            StatusMessage =
                document.ToString();

            DisplaySettings.Reset();

            FrameModel();

            SetState(ModelPreviewState.Ready);

            RaiseEvent(ModelChanged);
        }

        public void FrameModel()
        {
            EnsureNotDisposed();

            if (!HasModel)
                return;

            ModelVector3 minimum;
            ModelVector3 maximum;

            _document.GetWorldBounds(
                out minimum,
                out maximum);

            ModelVector3 center =
                (minimum + maximum) * 0.5;

            double radius =
                (maximum - minimum).Length * 0.5;

            radius = System.Math.Max(
                radius, 0.1);

            DisplaySettings.CameraTarget =
                center;

            DisplaySettings.CameraPosition =
                center +
                new ModelVector3(
                    radius * 2.0,
                    -radius * 2.0,
                    radius * 1.5);

            DisplaySettings.Zoom = 1.0;
        }

        public void ResetDisplay()
        {
            EnsureNotDisposed();

            DisplaySettings.Reset();

            FrameModel();

            RaiseEvent(FrameUpdated);
        }

        public void SelectAnimation(int index)
        {
            EnsureReady();

            _animation.SelectClip(index);
        }

        public void SelectAnimation(string name)
        {
            EnsureReady();

            _animation.SelectClip(name);
        }

        public void Play()
        {
            EnsureReady();

            _animation.Play();
        }

        public void Pause()
        {
            EnsureReady();

            _animation.Pause();
        }

        public void Stop()
        {
            EnsureReady();

            _animation.Stop();
        }

        public void TogglePlayback()
        {
            EnsureReady();

            _animation.TogglePlayback();
        }

        public void SetLoop(bool enabled)
        {
            EnsureReady();

            _animation.Loop = enabled;
        }

        public void SetPlaybackSpeed(double speed)
        {
            EnsureReady();

            _animation.PlaybackSpeed = speed;
        }

        public void Seek(double seconds)
        {
            EnsureReady();

            _animation.Seek(seconds);

            RaiseEvent(FrameUpdated);
        }

        public void SeekNormalized(double amount)
        {
            EnsureReady();

            _animation.SeekNormalized(amount);

            RaiseEvent(FrameUpdated);
        }

        public void Update(double elapsedSeconds)
        {
            EnsureNotDisposed();

            if (!IsReady)
                return;

            DisplaySettings.Update(elapsedSeconds);

            _animation.Update(elapsedSeconds);

            RaiseEvent(FrameUpdated);
        }

        public ModelMatrix4x4[] GetCurrentPose()
        {
            EnsureReady();

            return _animation.EvaluatePose();
        }

        public ModelMatrix4x4 GetNodeMatrix(int nodeIndex)
        {
            EnsureReady();

            return _animation.EvaluateWorldMatrix(
                nodeIndex);
        }

        public string ExportGLTF(
            bool includeAnimations = true)
        {
            EnsureReady();

            clsGLTFExporter exporter =
                new clsGLTFExporter();

            exporter.IncludeAnimations =
                includeAnimations;

            return exporter.Export(
                _document,
                _textureReader);
        }

        public void ExportGLTF(
            string outputPath,
            bool includeAnimations = true,
            bool overwrite = false)
        {
            EnsureReady();

            clsGLTFExporter exporter =
                new clsGLTFExporter();

            exporter.IncludeAnimations =
                includeAnimations;

            exporter.ExportToFile(
                _document,
                outputPath,
                _textureReader,
                overwrite);
        }

        public void RequestSendToMax(
            bool includeAnimations)
        {
            EnsureReady();

            Action<bool> handler = SendToMax;

            if (handler != null)
                handler(includeAnimations);
        }

        public void ClearModel()
        {
            EnsureNotDisposed();

            DetachAnimation();

            _document = null;

            ModelName = string.Empty;
            LastError = string.Empty;

            StatusMessage =
                "No model loaded.";

            DisplaySettings.Reset();

            SetState(ModelPreviewState.Empty);

            RaiseEvent(ModelChanged);
        }

        public Task PrepareCloseAsync()
        {
            Dispose();

            // Task.CompletedTask is not available
            // in .NET Framework 4.0.

            TaskCompletionSource<bool> completion =
                new TaskCompletionSource<bool>();

            completion.SetResult(true);

            return completion.Task;
        }

        private void AnimationPlaybackChanged(
            string reason,
            bool playing)
        {
            Action<string, bool> handler =
                PlaybackChanged;

            if (handler != null)
                handler(reason, playing);
        }

        private void DetachAnimation()
        {
            if (_animation == null)
                return;

            _animation.Stop();

            _animation.PlaybackChanged -=
                AnimationPlaybackChanged;

            _animation = null;
        }

        private void SetState(ModelPreviewState state)
        {
            _state = state;

            RaiseEvent(StateChanged);
        }

        private void RaiseEvent(EventHandler handler)
        {
            if (handler != null)
                handler(this, EventArgs.Empty);
        }

        private void EnsureReady()
        {
            EnsureNotDisposed();

            if (!IsReady || _document == null)
                throw new InvalidOperationException(
                    "No model is ready for preview.");
        }

        private void EnsureNotDisposed()
        {
            if (_disposed)
                throw new ObjectDisposedException(
                    "ModelPreviewController");
        }

        public void Dispose()
        {
            if (_disposed)
                return;

            _disposed = true;

            DetachAnimation();

            _document = null;
            _textureReader = null;

            _state = ModelPreviewState.Closed;

            ModelChanged = null;
            StateChanged = null;
            FrameUpdated = null;
            PlaybackChanged = null;
            SendToMax = null;
        }

        #region Legacy Preview Compatibility

        public void ReplaceModel(
            string directory,
            string modelName)
        {
            EnsureNotDisposed();

            if (string.IsNullOrWhiteSpace(directory))
            {
                throw new ArgumentException(
                    "A model directory is required.",
                    "directory");
            }

            if (string.IsNullOrWhiteSpace(modelName))
            {
                throw new ArgumentException(
                    "A model name is required.",
                    "modelName");
            }

            ShowLoading(modelName);

            try
            {
                string asciiPath = ResolveAsciiModelPath(
                    directory,
                    modelName);

                LoadModel(
                    asciiPath,

                    delegate(string resref)
                    {
                        return TryResolveAsciiModelPath(
                            directory,
                            resref);
                    });
            }
            catch (Exception ex)
            {
                if (State != ModelPreviewState.Failed)
                    ShowLoadError(ex.Message);

                throw;
            }
        }

        private static string ResolveAsciiModelPath(
            string directory,
            string modelName)
        {
            if (!Directory.Exists(directory))
            {
                throw new DirectoryNotFoundException(
                    "Model directory not found: " + directory);
            }

            string path = TryResolveAsciiModelPath(
                directory,
                modelName);

            if (path == null)
            {
                throw new FileNotFoundException(
                    "ASCII model not found: " + modelName,
                    modelName);
            }

            return path;
        }

        private static string TryResolveAsciiModelPath(
            string directory,
            string modelName)
        {
            if (string.IsNullOrWhiteSpace(directory) ||
                string.IsNullOrWhiteSpace(modelName))
            {
                return null;
            }

            if (!Directory.Exists(directory))
                return null;

            if (Path.IsPathRooted(modelName) ||
                modelName.IndexOf('\\') >= 0 ||
                modelName.IndexOf('/') >= 0 ||
                modelName.IndexOfAny(
                    Path.GetInvalidFileNameChars()) >= 0)
            {
                throw new ArgumentException(
                    "Invalid model resource name.",
                    "modelName");
            }

            string baseName = modelName.Trim();

            if (baseName.EndsWith(
                ".mdl",
                StringComparison.OrdinalIgnoreCase))
            {
                baseName = Path.GetFileNameWithoutExtension(
                    baseName);
            }

            if (baseName.Length == 0 ||
                baseName == "." ||
                baseName == "..")
            {
                throw new ArgumentException(
                    "Invalid model resource name.",
                    "modelName");
            }

            string[] candidates = new string[]
    {
        Path.Combine(
            directory,
            baseName + "-ascii.mdl"),

        Path.Combine(
            directory,
            baseName + "_ascii.mdl"),

        Path.Combine(
            directory,
            baseName + ".ascii.mdl"),

        Path.Combine(
            directory,
            baseName + ".mdl")
    };

            foreach (string candidate in candidates)
            {
                if (!File.Exists(candidate))
                    continue;

                if (IsAsciiModelFile(candidate))
                    return Path.GetFullPath(candidate);
            }

            return null;
        }

        private static bool IsAsciiModelFile(string filePath)
        {
            using (FileStream stream = new FileStream(
                filePath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read))
            {
                if (stream.Length == 0)
                    return false;

                // Binary Aurora MDL files begin with a zero marker.
                // This is a preliminary format check, not full validation.

                return stream.ReadByte() > 0;
            }
        }

        #endregion
    }
}