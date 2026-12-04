// Odyssey SDK: IModelPreviewSoundPlayer.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;

namespace Odyssey.Classes.Systems.ModelSystem.Preview
{
    /// <summary>Provides i model preview sound player functionality in the Odyssey.Classes.Systems.ModelSystem.Preview namespace.</summary>
    public interface IModelPreviewSoundPlayer : IDisposable
    {
        /// <summary>Performs the play res ref operation.</summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="game">The game value.</param>
        /// <param name="loop">The loop value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        bool PlayResRef(
            string resRef,
            int game,
            bool loop);

        /// <summary>Stops sound.</summary>
        void StopSound();

        /// <summary>Performs the pause sound operation.</summary>
        /// <param name="paused">The paused value.</param>
        void PauseSound(bool paused);
    }
}