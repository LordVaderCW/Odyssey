using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Odyssey.Classes.Global.Shared
{
    // ANIMATION LIST SYSTEM.

    [Serializable]
    public class AnimListEntry
    {
        #region Fields

        private string m_Participant;
        private int m_Animation;

        #endregion

        #region Constructors

        public AnimListEntry()
        {
            this.m_Participant = string.Empty;
            this.m_Animation = 0;
        }

        public AnimListEntry(
            string Participant,
            int Animation)
        {
            this.m_Participant = Participant;
            this.m_Animation = Animation;
        }

        #endregion

        #region Properties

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
