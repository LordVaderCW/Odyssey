using System;

namespace Odyssey.Classes.Systems.Dialogue
{
    [Serializable]
    public sealed class DialogueRootSettings
    {
        public uint DelayEntry { get; set; }
        public uint DelayReply { get; set; }

        public string EndConversation { get; set; }
        public string EndConverAbort { get; set; }

        public bool Skippable { get; set; }

        public string CameraModel { get; set; }
        public string VO_ID { get; set; }

        public int ConversationType { get; set; }
        public byte ComputerType { get; set; }

        public bool OldHitCheck { get; set; }

        public string AmbientTrack { get; set; }

        public bool UnequipItems { get; set; }
        public bool UnequipHItem { get; set; }
        public bool AnimatedCut { get; set; }

        public bool IsComputerConversation
        {
            get { return ConversationType == 1; }
        }

        public bool IsAnimatedConversation
        {
            get { return AnimatedCut; }
        }

        public DialogueRootSettings()
        {
            Reset();
        }

        public void Reset()
        {
            DelayEntry = 0;
            DelayReply = 0;

            EndConversation = string.Empty;
            EndConverAbort = string.Empty;

            Skippable = false;

            CameraModel = string.Empty;
            VO_ID = string.Empty;

            ConversationType = 0;
            ComputerType = 0;

            OldHitCheck = false;

            AmbientTrack = string.Empty;

            UnequipItems = false;
            UnequipHItem = false;
            AnimatedCut = false;
        }

        public DialogueRootSettings Clone()
        {
            return (DialogueRootSettings)MemberwiseClone();
        }
    }
}