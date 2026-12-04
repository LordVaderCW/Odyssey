// Odyssey SDK: IModelPreviewController.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Threading.Tasks;

using Odyssey.Classes.Global.Shared.MathFunctions;
using Odyssey.Classes.Systems.ModelSystem.Geometry;
using Odyssey.Classes.Systems.ModelSystem.Animation;

namespace Odyssey.Classes.Systems.ModelSystem.Preview
{
    /// <summary>Provides i model preview controller functionality in the Odyssey.Classes.Systems.ModelSystem.Preview namespace.</summary>
    public interface IModelPreviewController : IDisposable
    {
        #region Events

        /// <summary>Notifies subscribers about the model changed.</summary>
        event EventHandler ModelChanged;
        /// <summary>Notifies subscribers about the state changed.</summary>
        event EventHandler StateChanged;
        /// <summary>Notifies subscribers about the frame updated.</summary>
        event EventHandler FrameUpdated;

        /// <summary>Notifies subscribers about the playback changed.</summary>
        event Action<string, bool> PlaybackChanged;
        /// <summary>Notifies subscribers about the send to max.</summary>
        event Action<bool> SendToMax;

        #endregion

        #region Model Properties

        /// <summary>Gets the document.</summary>
        ModelDocument Document { get; }

        /// <summary>Gets the animation.</summary>
        ModelAnimationController Animation { get; }

        /// <summary>Gets the display settings.</summary>
        ModelPreviewDisplaySettings DisplaySettings { get; }

        /// <summary>Gets the state.</summary>
        ModelPreviewState State { get; }

        /// <summary>Gets the model name.</summary>
        string ModelName { get; }

        /// <summary>Gets the status message.</summary>
        string StatusMessage { get; }

        /// <summary>Gets the last error.</summary>
        string LastError { get; }

        /// <summary>Gets whether the ready condition holds. Detailed conditions are not yet documented.</summary>
        bool IsReady { get; }

        /// <summary>Gets whether the loading condition holds. Detailed conditions are not yet documented.</summary>
        bool IsLoading { get; }

        /// <summary>Gets whether the disposed condition holds. Detailed conditions are not yet documented.</summary>
        bool IsDisposed { get; }

        /// <summary>Gets whether this object has model.</summary>
        bool HasModel { get; }

        /// <summary>Gets whether this object has animations.</summary>
        bool HasAnimations { get; }

        /// <summary>Gets the animation count.</summary>
        int AnimationCount { get; }

        #endregion

        #region Loading and Resource Management

        /// <summary>Configures texture reader.</summary>
        /// <param name="reader">The reader callback.</param>
        void ConfigureTextureReader(
            Func<string, byte[]> reader);

        /// <summary>Shows loading.</summary>
        /// <param name="modelName">The model name value.</param>
        void ShowLoading(string modelName);

        /// <summary>Shows load error.</summary>
        /// <param name="message">The message value.</param>
        void ShowLoadError(string message);

        /// <summary>Cancels loading.</summary>
        void CancelLoading();

        /// <summary>Loads model.</summary>
        /// <param name="asciiPath">The ascii path value.</param>
        /// <param name="supermodelResolver">The supermodel resolver callback. The default is null.</param>
        void LoadModel(
            string asciiPath,
            Func<string, string> supermodelResolver = null);

        /// <summary>Attempts to load model.</summary>
        /// <param name="asciiPath">The ascii path value.</param>
        /// <param name="error">Receives error when the operation returns; inspect the result before using this value.</param>
        /// <param name="supermodelResolver">The supermodel resolver callback. The default is null.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        bool TryLoadModel(
            string asciiPath,
            out string error,
            Func<string, string> supermodelResolver = null);

        /// <summary>Replaces model.</summary>
        /// <param name="directory">The directory value.</param>
        /// <param name="modelName">The model name value.</param>
        void ReplaceModel(
            string directory,
            string modelName);

        /// <summary>Replaces model.</summary>
        /// <param name="asciiPath">The ascii path value.</param>
        /// <param name="supermodelResolver">The supermodel resolver callback. The default is null.</param>
        void ReplaceModel(
            string asciiPath,
            Func<string, string> supermodelResolver = null);

        /// <summary>Replaces model.</summary>
        /// <param name="document">The document value.</param>
        void ReplaceModel(
            ModelDocument document);

        /// <summary>Clears model.</summary>
        void ClearModel();

        #endregion

        #region Display Management

        /// <summary>Performs the frame model operation.</summary>
        void FrameModel();

        /// <summary>Resets display.</summary>
        void ResetDisplay();

        /// <summary>Updates the current object.</summary>
        /// <param name="elapsedSeconds">The elapsed seconds value.</param>
        void Update(double elapsedSeconds);

        #endregion

        #region Animation Management

        /// <summary>Selects animation.</summary>
        /// <param name="index">The index value.</param>
        void SelectAnimation(int index);

        /// <summary>Selects animation.</summary>
        /// <param name="name">The name value.</param>
        void SelectAnimation(string name);

        /// <summary>Performs the play operation.</summary>
        void Play();

        /// <summary>Performs the pause operation.</summary>
        void Pause();

        /// <summary>Stops the current object.</summary>
        void Stop();

        /// <summary>Performs the toggle playback operation.</summary>
        void TogglePlayback();

        /// <summary>Sets loop.</summary>
        /// <param name="enabled">The enabled value.</param>
        void SetLoop(bool enabled);

        /// <summary>Sets playback speed.</summary>
        /// <param name="speed">The speed value.</param>
        void SetPlaybackSpeed(double speed);

        /// <summary>Performs the seek operation.</summary>
        /// <param name="seconds">The seconds value.</param>
        void Seek(double seconds);

        /// <summary>Performs the seek normalized operation.</summary>
        /// <param name="amount">The amount value.</param>
        void SeekNormalized(double amount);

        #endregion

        #region Pose and Transformation Management

        /// <summary>Gets current pose.</summary>
        /// <returns>The resulting <c>ModelMatrix4x4[]</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        ModelMatrix4x4[] GetCurrentPose();

        /// <summary>Gets node matrix.</summary>
        /// <param name="nodeIndex">The node index value.</param>
        /// <returns>The resulting <c>ModelMatrix4x4</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        ModelMatrix4x4 GetNodeMatrix(int nodeIndex);

        #endregion

        #region Export Management

        /// <summary>Exports gltf.</summary>
        /// <param name="includeAnimations">The include animations value. The default is true.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        string ExportGLTF(
            bool includeAnimations = true);

        /// <summary>Exports gltf.</summary>
        /// <param name="outputPath">The destination file path. Check this overload&apos;s overwrite behaviour before using an existing file.</param>
        /// <param name="includeAnimations">The include animations value. The default is true.</param>
        /// <param name="overwrite">Whether an existing output may be replaced. The default is false.</param>
        void ExportGLTF(
            string outputPath,
            bool includeAnimations = true,
            bool overwrite = false);

        /// <summary>Performs the request send to max operation.</summary>
        /// <param name="includeAnimations">The include animations value.</param>
        void RequestSendToMax(
            bool includeAnimations);

        #endregion

        #region Lifecycle Management

        /// <summary>Performs the prepare close async operation.</summary>
        /// <returns>The resulting <c>Task</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        Task PrepareCloseAsync();

        #endregion
    }
}