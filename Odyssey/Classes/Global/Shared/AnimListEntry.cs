// Odyssey SDK: AnimListEntry.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Odyssey.Classes.Global.Shared
{
    // ANIMATION LIST SYSTEM.

    /// <summary>Provides anim list entry functionality in the Odyssey.Classes.Global.Shared namespace.</summary>
    [Serializable]
    public class AnimListEntry
    {
        #region Fields

        /// <summary>Stores the participant.</summary>
        private string m_Participant;
        /// <summary>Stores the animation.</summary>
        private int m_Animation;

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>AnimListEntry</c>.</summary>
        public AnimListEntry()
        {
            this.m_Participant = string.Empty;
            this.m_Animation = 0;
        }

        /// <summary>Initializes a new instance of <c>AnimListEntry</c>.</summary>
        /// <param name="Participant">The participant value.</param>
        /// <param name="Animation">The animation value.</param>
        public AnimListEntry(
            string Participant,
            int Animation)
        {
            this.m_Participant = Participant;
            this.m_Animation = Animation;
        }

        #endregion

        #region Properties

        /// <summary>Gets or sets the participant.</summary>
        public string Participant
        {
            get
            {
                return this.m_Participant;
            }
            set
            {
                this.m_Participant = value;
            }
        }

        /// <summary>Gets or sets the animation.</summary>
        public int Animation
        {
            get
            {
                return this.m_Animation;
            }
            set
            {
                this.m_Animation = value;
            }
        }

        #endregion
    }
}
