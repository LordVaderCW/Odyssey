namespace Odyssey.Classes.Systems.Dialogue
{
    public sealed class DialogueNodeCapabilities
    {
        public bool CanAddChild { get; internal set; }
        public bool CanCopy { get; internal set; }
        public bool CanCut { get; internal set; }
        public bool CanDelete { get; internal set; }

        public bool CanPaste { get; internal set; }
        public bool CanPasteTree { get; internal set; }
        public bool CanPasteAsLink { get; internal set; }

        public bool CanMoveUp { get; internal set; }
        public bool CanMoveDown { get; internal set; }

        public bool CanEditText { get; internal set; }
        public bool CanEditCondition { get; internal set; }
        public bool CanEditActions { get; internal set; }
        public bool CanEditAnimation { get; internal set; }
        public bool CanEditSound { get; internal set; }
        public bool CanEditCamera { get; internal set; }
        public bool CanEditComment { get; internal set; }
        public bool CanEditPlot { get; internal set; }
        public bool CanEditQuest { get; internal set; }
        public bool CanEditFade { get; internal set; }

        public bool CanPlayVoiceOver { get; internal set; }
        public bool CanPlayNodeSound { get; internal set; }

        public bool IsRoot { get; internal set; }
        public bool IsEntry { get; internal set; }
        public bool IsReply { get; internal set; }
        public bool IsLink { get; internal set; }

        public bool IsEditable
        {
            get
            {
                return !IsRoot &&
                       !IsLink &&
                       (IsEntry || IsReply);
            }
        }
    }
}