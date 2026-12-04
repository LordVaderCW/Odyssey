// Odyssey SDK: ModelPreviewController.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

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
    /// <summary>Provides model preview controller functionality in the Odyssey.Classes.Systems.ModelSystem.Preview namespace.</summary>
    public sealed class ModelPreviewController : IModelPreviewController
    {
        /// <summary>Stores the document.</summary>
        private ModelDocument _document;

        /// <summary>Stores the animation.</summary>
        private ModelAnimationController _animation;

        /// <summary>Stores the state.</summary>
        private ModelPreviewState _state;

        /// <summary>Stores the texture reader.</summary>
        private Func<string, byte[]> _textureReader;

        /// <summary>Stores the disposed.</summary>
        private bool _disposed;

        /// <summary>Notifies subscribers about the model changed.</summary>
        public event EventHandler ModelChanged;
        /// <summary>Notifies subscribers about the state changed.</summary>
        public event EventHandler StateChanged;
        /// <summary>Notifies subscribers about the frame updated.</summary>
        public event EventHandler FrameUpdated;

        /// <summary>Notifies subscribers about the playback changed.</summary>
        public event Action<string, bool> PlaybackChanged;

        /// <summary>Notifies subscribers about the send to max.</summary>
        public event Action<bool> SendToMax;

        /// <summary>Gets the display settings.</summary>
        public ModelPreviewDisplaySettings DisplaySettings
        {
            get;
            private set;
        }

        /// <summary>Gets the model name.</summary>
        public string ModelName { get; private set; }

        /// <summary>Gets the status message.</summary>
        public string StatusMessage { get; private set; }

        /// <summary>Gets the last error.</summary>
        public string LastError { get; private set; }

        /// <summary>Initializes a new instance of <c>ModelPreviewController</c>.</summary>
        public ModelPreviewController()
        {
            DisplaySettings =
                new ModelPreviewDisplaySettings();

            ModelName = string.Empty;
            StatusMessage = string.Empty;
            LastError = string.Empty;

            _state = ModelPreviewState.Empty;
        }

        /// <summary>Initializes a new instance of <c>ModelPreviewController</c>.</summary>
        /// <param name="asciiPath">The ascii path value.</param>
        public ModelPreviewController(string asciiPath)
            : this()
        {
            LoadModel(asciiPath);
        }

        /// <summary>Initializes a new instance of <c>ModelPreviewController</c>.</summary>
        /// <param name="document">The document value.</param>
        public ModelPreviewController(
            ModelDocument document)
            : this()
        {
            ReplaceModel(document);
        }

        /// <summary>Gets the document.</summary>
        public ModelDocument Document
        {
            get { return _document; }
        }

        /// <summary>Gets the animation.</summary>
        public ModelAnimationController Animation
        {
            get { return _animation; }
        }

        /// <summary>Gets the state.</summary>
        public ModelPreviewState State
        {
            get { return _state; }
        }

        /// <summary>Gets whether the ready condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsReady
        {
            get
            {
                return _state ==
                    ModelPreviewState.Ready;
            }
        }

        /// <summary>Gets whether the loading condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsLoading
        {
            get
            {
                return _state ==
                    ModelPreviewState.Loading;
            }
        }

        /// <summary>Gets whether the disposed condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsDisposed
        {
            get { return _disposed; }
        }

        /// <summary>Gets whether this object has model.</summary>
        public bool HasModel
        {
            get { return _document != null; }
        }

        /// <summary>Gets whether this object has animations.</summary>
        public bool HasAnimations
        {
            get
            {
                return HasModel &&
                       _document.AnimationCount > 0;
            }
        }

        /// <summary>Gets the animation count.</summary>
        public int AnimationCount
        {
            get
            {
                return HasModel
                    ? _document.AnimationCount
                    : 0;
            }
        }

        /// <summary>Configures texture reader.</summary>
        /// <param name="reader">The reader callback.</param>
        public void ConfigureTextureReader(
            Func<string, byte[]> reader)
        {
            EnsureNotDisposed();

            _textureReader = reader;
        }

        /// <summary>Shows loading.</summary>
        /// <param name="modelName">The model name value.</param>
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

        /// <summary>Shows load error.</summary>
        /// <param name="message">The message value.</param>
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

        /// <summary>Cancels loading.</summary>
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

        /// <summary>Loads model.</summary>
        /// <param name="asciiPath">The ascii path value.</param>
        /// <param name="supermodelResolver">The supermodel resolver callback. The default is null.</param>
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

        /// <summary>Attempts to load model.</summary>
        /// <param name="asciiPath">The ascii path value.</param>
        /// <param name="error">Receives error when the operation returns; inspect the result before using this value.</param>
        /// <param name="supermodelResolver">The supermodel resolver callback. The default is null.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Replaces model.</summary>
        /// <param name="asciiPath">The ascii path value.</param>
        /// <param name="supermodelResolver">The supermodel resolver callback. The default is null.</param>
        public void ReplaceModel(
            string asciiPath,
            Func<string, string> supermodelResolver = null)
        {
            LoadModel(
                asciiPath,
                supermodelResolver);
        }

        /// <summary>Replaces model.</summary>
        /// <param name="document">The document value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: document.</exception>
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

        /// <summary>Performs the frame model operation.</summary>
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

        /// <summary>Resets display.</summary>
        public void ResetDisplay()
        {
            EnsureNotDisposed();

            DisplaySettings.Reset();

            FrameModel();

            RaiseEvent(FrameUpdated);
        }

        /// <summary>Selects animation.</summary>
        /// <param name="index">The index value.</param>
        public void SelectAnimation(int index)
        {
            EnsureReady();

            _animation.SelectClip(index);
        }

        /// <summary>Selects animation.</summary>
        /// <param name="name">The name value.</param>
        public void SelectAnimation(string name)
        {
            EnsureReady();

            _animation.SelectClip(name);
        }

        /// <summary>Performs the play operation.</summary>
        public void Play()
        {
            EnsureReady();

            _animation.Play();
        }

        /// <summary>Performs the pause operation.</summary>
        public void Pause()
        {
            EnsureReady();

            _animation.Pause();
        }

        /// <summary>Stops the current object.</summary>
        public void Stop()
        {
            EnsureReady();

            _animation.Stop();
        }

        /// <summary>Performs the toggle playback operation.</summary>
        public void TogglePlayback()
        {
            EnsureReady();

            _animation.TogglePlayback();
        }

        /// <summary>Sets loop.</summary>
        /// <param name="enabled">The enabled value.</param>
        public void SetLoop(bool enabled)
        {
            EnsureReady();

            _animation.Loop = enabled;
        }

        /// <summary>Sets playback speed.</summary>
        /// <param name="speed">The speed value.</param>
        public void SetPlaybackSpeed(double speed)
        {
            EnsureReady();

            _animation.PlaybackSpeed = speed;
        }

        /// <summary>Performs the seek operation.</summary>
        /// <param name="seconds">The seconds value.</param>
        public void Seek(double seconds)
        {
            EnsureReady();

            _animation.Seek(seconds);

            RaiseEvent(FrameUpdated);
        }

        /// <summary>Performs the seek normalized operation.</summary>
        /// <param name="amount">The amount value.</param>
        public void SeekNormalized(double amount)
        {
            EnsureReady();

            _animation.SeekNormalized(amount);

            RaiseEvent(FrameUpdated);
        }

        /// <summary>Updates the current object.</summary>
        /// <param name="elapsedSeconds">The elapsed seconds value.</param>
        public void Update(double elapsedSeconds)
        {
            EnsureNotDisposed();

            if (!IsReady)
                return;

            DisplaySettings.Update(elapsedSeconds);

            _animation.Update(elapsedSeconds);

            RaiseEvent(FrameUpdated);
        }

        /// <summary>Gets current pose.</summary>
        /// <returns>The value of <c>_animation.EvaluatePose()</c>.</returns>
        public ModelMatrix4x4[] GetCurrentPose()
        {
            EnsureReady();

            return _animation.EvaluatePose();
        }

        /// <summary>Gets node matrix.</summary>
        /// <param name="nodeIndex">The node index value.</param>
        /// <returns>The value of <c>_animation.EvaluateWorldMatrix( nodeIndex)</c>.</returns>
        public ModelMatrix4x4 GetNodeMatrix(int nodeIndex)
        {
            EnsureReady();

            return _animation.EvaluateWorldMatrix(
                nodeIndex);
        }

        /// <summary>Exports gltf.</summary>
        /// <param name="includeAnimations">The include animations value. The default is true.</param>
        /// <returns>The value of <c>exporter.Export( _document, _textureReader)</c>.</returns>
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

        /// <summary>Exports gltf.</summary>
        /// <param name="outputPath">The destination file path. Check this overload&apos;s overwrite behaviour before using an existing file.</param>
        /// <param name="includeAnimations">The include animations value. The default is true.</param>
        /// <param name="overwrite">Whether an existing output may be replaced. The default is false.</param>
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

        /// <summary>Performs the request send to max operation.</summary>
        /// <param name="includeAnimations">The include animations value.</param>
        public void RequestSendToMax(
            bool includeAnimations)
        {
            EnsureReady();

            Action<bool> handler = SendToMax;

            if (handler != null)
                handler(includeAnimations);
        }

        /// <summary>Clears model.</summary>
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

        /// <summary>Performs the prepare close async operation.</summary>
        /// <returns>The value of <c>completion.Task</c>.</returns>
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

        /// <summary>Performs the animation playback changed operation.</summary>
        /// <param name="reason">The reason value.</param>
        /// <param name="playing">The playing value.</param>
        private void AnimationPlaybackChanged(
            string reason,
            bool playing)
        {
            Action<string, bool> handler =
                PlaybackChanged;

            if (handler != null)
                handler(reason, playing);
        }

        /// <summary>Performs the detach animation operation.</summary>
        private void DetachAnimation()
        {
            if (_animation == null)
                return;

            _animation.Stop();

            _animation.PlaybackChanged -=
                AnimationPlaybackChanged;

            _animation = null;
        }

        /// <summary>Sets state.</summary>
        /// <param name="state">The state value.</param>
        private void SetState(ModelPreviewState state)
        {
            _state = state;

            RaiseEvent(StateChanged);
        }

        /// <summary>Performs the raise event operation.</summary>
        /// <param name="handler">The handler value.</param>
        private void RaiseEvent(EventHandler handler)
        {
            if (handler != null)
                handler(this, EventArgs.Empty);
        }

        /// <summary>Checks ready.</summary>
        /// <exception cref="InvalidOperationException">An explicit check fails: No model is ready for preview..</exception>
        private void EnsureReady()
        {
            EnsureNotDisposed();

            if (!IsReady || _document == null)
                throw new InvalidOperationException(
                    "No model is ready for preview.");
        }

        /// <summary>Checks not disposed.</summary>
        /// <exception cref="ObjectDisposedException">An explicit check fails: ModelPreviewController.</exception>
        private void EnsureNotDisposed()
        {
            if (_disposed)
                throw new ObjectDisposedException(
                    "ModelPreviewController");
        }

        /// <summary>Releases this object's resources and updates its disposed state.</summary>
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

        /// <summary>Replaces model.</summary>
        /// <param name="directory">The directory value.</param>
        /// <param name="modelName">The model name value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: A model directory is required.; A model name is required..</exception>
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

        /// <summary>Resolves ascii model path.</summary>
        /// <param name="directory">The directory value.</param>
        /// <param name="modelName">The model name value.</param>
        /// <returns>The value of <c>path</c>.</returns>
        /// <exception cref="DirectoryNotFoundException">An explicit validation or operation check in this member fails.</exception>
        /// <exception cref="FileNotFoundException">An explicit validation or operation check in this member fails.</exception>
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

        /// <summary>Attempts to resolve ascii model path.</summary>
        /// <param name="directory">The directory value.</param>
        /// <param name="modelName">The model name value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: Invalid model resource name..</exception>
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

        /// <summary>Evaluates the IsAsciiModelFile predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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