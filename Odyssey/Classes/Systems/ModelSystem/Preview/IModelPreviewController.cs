using System;
using System.Threading.Tasks;

using Odyssey.Classes.Global.Shared.MathFunctions;
using Odyssey.Classes.Systems.ModelSystem.Geometry;
using Odyssey.Classes.Systems.ModelSystem.Animation;

namespace Odyssey.Classes.Systems.ModelSystem.Preview
{
    public interface IModelPreviewController : IDisposable
    {
        #region Events

        event EventHandler ModelChanged;
        event EventHandler StateChanged;
        event EventHandler FrameUpdated;

        event Action<string, bool> PlaybackChanged;
        event Action<bool> SendToMax;

        #endregion

        #region Model Properties

        ModelDocument Document { get; }

        ModelAnimationController Animation { get; }

        ModelPreviewDisplaySettings DisplaySettings { get; }

        ModelPreviewState State { get; }

        string ModelName { get; }

        string StatusMessage { get; }

        string LastError { get; }

        bool IsReady { get; }

        bool IsLoading { get; }

        bool IsDisposed { get; }

        bool HasModel { get; }

        bool HasAnimations { get; }

        int AnimationCount { get; }

        #endregion

        #region Loading and Resource Management

        void ConfigureTextureReader(
            Func<string, byte[]> reader);

        void ShowLoading(string modelName);

        void ShowLoadError(string message);

        void CancelLoading();

        void LoadModel(
            string asciiPath,
            Func<string, string> supermodelResolver = null);

        bool TryLoadModel(
            string asciiPath,
            out string error,
            Func<string, string> supermodelResolver = null);

        void ReplaceModel(
            string directory,
            string modelName);

        void ReplaceModel(
            string asciiPath,
            Func<string, string> supermodelResolver = null);

        void ReplaceModel(
            ModelDocument document);

        void ClearModel();

        #endregion

        #region Display Management

        void FrameModel();

        void ResetDisplay();

        void Update(double elapsedSeconds);

        #endregion

        #region Animation Management

        void SelectAnimation(int index);

        void SelectAnimation(string name);

        void Play();

        void Pause();

        void Stop();

        void TogglePlayback();

        void SetLoop(bool enabled);

        void SetPlaybackSpeed(double speed);

        void Seek(double seconds);

        void SeekNormalized(double amount);

        #endregion

        #region Pose and Transformation Management

        ModelMatrix4x4[] GetCurrentPose();

        ModelMatrix4x4 GetNodeMatrix(int nodeIndex);

        #endregion

        #region Export Management

        string ExportGLTF(
            bool includeAnimations = true);

        void ExportGLTF(
            string outputPath,
            bool includeAnimations = true,
            bool overwrite = false);

        void RequestSendToMax(
            bool includeAnimations);

        #endregion

        #region Lifecycle Management

        Task PrepareCloseAsync();

        #endregion
    }
}