using System;

namespace Odyssey.Classes.Systems.Dialogue
{
    public enum DialogueEditorChangeType
    {
        None = 0,
        DialogueCreated = 1,
        DialogueLoaded = 2,
        DialogueSaved = 3,
        NodeAdded = 4,
        NodeRemoved = 5,
        NodeModified = 6,
        NodeMoved = 7,
        NodeCopied = 8,
        NodePasted = 9,
        LinkCreated = 10,
        AnimationAdded = 11,
        AnimationRemoved = 12,
        StuntAdded = 13,
        StuntRemoved = 14,
        RootSettingsModified = 15,
        SelectionChanged = 16,
        ClipboardCleared = 17
    }

    public sealed class DialogueEditorEventArgs : EventArgs
    {
        public DialogueEditorChangeType ChangeType
        {
            get;
            private set;
        }

        public DLGConvListNode Node
        {
            get;
            private set;
        }

        public string Message
        {
            get;
            private set;
        }

        public DialogueEditorEventArgs(
            DialogueEditorChangeType changeType,
            DLGConvListNode node,
            string message)
        {
            ChangeType = changeType;
            Node = node;
            Message = message ?? string.Empty;
        }
    }
}