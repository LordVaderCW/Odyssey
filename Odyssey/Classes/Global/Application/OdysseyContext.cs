// Odyssey SDK: OdysseyContext.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using Odyssey.Classes.Global.Settings;
using Odyssey.Classes.Systems.ModuleSystem;

namespace Odyssey.Classes.Global.Application
{
    /// <summary>Holds host settings and the two game contexts created from their installation paths.</summary>
    public sealed class OdysseyContext
    {
        /// <summary>Creates the game contexts from the supplied settings.</summary>
        /// <param name="settings">Non-null settings retained by this context; installation paths are captured during construction.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: settings.</exception>
        public OdysseyContext(Options settings)
            : this(settings, new ModWorkspace())
        {
        }

        /// <summary>Creates game contexts and uses a host-selected workspace for SDK-authored assets.</summary>
        /// <param name="settings">Host settings containing installed-game paths.</param>
        /// <param name="mods">Workspace rooted at the Game directory for mod development.</param>
        public OdysseyContext(Options settings, ModWorkspace mods)
        {
            if (settings == null)
            {
                throw new ArgumentNullException("settings");
            }

            Settings = settings;
            if (mods == null) throw new ArgumentNullException("mods");
            Mods = mods;

            Kotor1 = new OdysseyGameContext(
                0,
                settings.KotorLocation(0), settings.GetInstallation(0));

            Kotor2 = new OdysseyGameContext(
                1,
                settings.KotorLocation(1), settings.GetInstallation(1));
        }

        /// <summary>Gets the workspace for SDK-developed assets, separate from installed-game resources.</summary>
        public ModWorkspace Mods { get; private set; }

        /// <summary>Gets the settings.</summary>
        public Options Settings
        {
            get;
            private set;
        }

        /// <summary>Gets the kotor1.</summary>
        public OdysseyGameContext Kotor1
        {
            get;
            private set;
        }

        /// <summary>Gets the kotor2.</summary>
        public OdysseyGameContext Kotor2
        {
            get;
            private set;
        }

        /// <summary>Selects a game context by SDK index.</summary>
        /// <param name="version">SDK game index: 0 for KotOR, 1 for KotOR II.</param>
        /// <returns>The KotOR context for 0 or KotOR II context for 1. Other values throw ArgumentOutOfRangeException.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: version.</exception>
        public OdysseyGameContext GetGame(int version)
        {
            if (version == 0)
            {
                return Kotor1;
            }

            if (version == 1)
            {
                return Kotor2;
            }

            throw new ArgumentOutOfRangeException("version");
        }
    }
}
