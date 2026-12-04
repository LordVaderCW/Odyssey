using System;

namespace Odyssey.Classes.Systems.ModelSystem.Preview
{
    public interface IModelPreviewSoundPlayer : IDisposable
    {
        bool PlayResRef(
            string resRef,
            int game,
            bool loop);

        void StopSound();

        void PauseSound(bool paused);
    }
}