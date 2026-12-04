using System;
using System.Collections;
using System.Collections.Generic;
using Odyssey.Classes.Global.Shared;
using Odyssey.Classes.Systems.FileFormats;

namespace Odyssey.Classes.Systems.Dialogue
{
    public class DLGConvListNode
    {
        #region Fields

        public ArrayList Animlist;

        public string ActiveScript;
        public string Comment;
        public string InternalText;
        public string Listener;
        public string Quest;
        public string Script;
        public string Speaker;
        public string Sound;
        public string VO_ResRef;

        public int CameraAngle;
        public int CameraID;
        public int CamVidEffect;
        public int FadeType;
        public int PlotIndex;
        public int SoundExists;
        public int WaitFlags;

        public decimal CamHeightOffset;
        public decimal CamFieldOfView;
        public decimal FadeDelay;
        public decimal FadeLength;
        public decimal PlotXPPercentage;
        public decimal TarHeightOffset;

        public uint Delay;
        public uint QuestEntry;

        public GFFType17 FadeColor;

        public byte IsLink;

        public int LinkID;
        public int LinkedToIndex;

        public string LinkDesc;
        public string NodeOriginalPath;

        public DLGConvListNode LinkedToNode;

        public List<DLGConvListNode> LinkedNodesList =
            new List<DLGConvListNode>();

        private bool m_IsEntry;
        private bool m_IsReply;

        private string textOverride;

        #endregion

        #region Serialization Fields

        public int OriginalNodeIndex = -1;

        public int OriginalStructureIndex = -1;

        public int OriginalEdgeStructureIndex = -1;

        public int OriginalStringRef = -1;

        public string OriginalResolvedText = string.Empty;

        public int OriginalLanguageID = 0;

        public bool OriginalIsEntry;

        #endregion

        #region Constructors

        public DLGConvListNode()
        {
            Nodes = new List<DLGConvListNode>();

            Animlist = new ArrayList();

            Script = string.Empty;
            Speaker = string.Empty;
            ActiveScript = string.Empty;
            InternalText = string.Empty;
            Comment = string.Empty;
            Sound = string.Empty;
            VO_ResRef = string.Empty;
            Listener = string.Empty;
            Quest = string.Empty;

            PlotIndex = -1;
            CamVidEffect = -1;

            LinkID = -1;
            LinkedToIndex = -1;

            LinkDesc = string.Empty;
            NodeOriginalPath = string.Empty;
        }

        public DLGConvListNode(string NodeText)
            : this()
        {
            Text = NodeText;
        }

        #endregion

        #region Properties

        public List<DLGConvListNode> Nodes
        {
            get;
            private set;
        }

        public bool HasOutgoingDialogue
        {
            get;
            set;
        }

        public bool IsEntry
        {
            get
            {
                return m_IsEntry;
            }
            set
            {
                m_IsEntry = value;
                m_IsReply = !value;
            }
        }

        public bool IsReply
        {
            get
            {
                return m_IsReply;
            }
            set
            {
                m_IsReply = value;
                m_IsEntry = !value;
            }
        }

        public bool IsEndDialog
        {
            get
            {
                return IsReply &&
                    !HasOutgoingDialogue &&
                    Nodes.Count == 0;
            }
        }

        public bool IsContinueDialog
        {
            get
            {
                return string.IsNullOrEmpty(InternalText) &&
                    (HasOutgoingDialogue ||
                     Nodes.Count > 0);
            }
        }

        public bool HasLinkedNodes
        {
            get
            {
                return LinkedNodesList != null &&
                    LinkedNodesList.Count > 0;
            }
        }

        public bool HasChildren
        {
            get
            {
                return Nodes.Count > 0;
            }
        }

        public int ChildCount
        {
            get
            {
                return Nodes.Count;
            }
        }

        public int LinkedNodeCount
        {
            get
            {
                return LinkedNodesList == null
                    ? 0
                    : LinkedNodesList.Count;
            }
        }

        public int AnimationCount
        {
            get
            {
                return Animlist == null
                    ? 0
                    : Animlist.Count;
            }
        }

        public bool HasAnimations
        {
            get
            {
                return AnimationCount > 0;
            }
        }

        public string Text
        {
            get
            {
                return textOverride ?? NodeDesc;
            }
            set
            {
                textOverride = value;
            }
        }

        public string NodeDesc
        {
            get
            {
                string result;

                if (IsContinueDialog)
                {
                    result = "[CONTINUE]";
                }
                else
                {
                    result = IsEntry
                        ? "[" +
                            (string.IsNullOrEmpty(Speaker)
                                ? "OWNER"
                                : Speaker) +
                            "] - "
                        : string.Empty;

                    result += InternalText ?? string.Empty;
                }

                if (IsLink != 0)
                {
                    result += " (Link)";
                }
                else if (IsEndDialog)
                {
                    result += " [END DIALOGUE]";
                }

                return result;
            }
        }

        #endregion

        #region Serialization Properties

        public bool IsLinkedDialogueNode
        {
            get
            {
                return IsLink != 0;
            }
        }

        public bool IsNewNode
        {
            get
            {
                return OriginalNodeIndex < 0;
            }
        }

        public bool HasOriginalNode
        {
            get
            {
                return OriginalNodeIndex >= 0;
            }
        }

        public bool HasOriginalStructure
        {
            get
            {
                return OriginalStructureIndex >= 0;
            }
        }

        public bool HasOriginalEdgeStructure
        {
            get
            {
                return OriginalEdgeStructureIndex >= 0;
            }
        }

        public int TargetNodeIndex
        {
            get
            {
                return IsLinkedDialogueNode
                    ? LinkedToIndex
                    : LinkID;
            }
        }

        public string TargetListName
        {
            get
            {
                return IsEntry
                    ? "EntryList"
                    : "ReplyList";
            }
        }

        public string TargetNodePath
        {
            get
            {
                return TargetListName +
                    "(" + TargetNodeIndex + ")";
            }
        }

        public string OutgoingListName
        {
            get
            {
                return IsEntry
                    ? "RepliesList"
                    : "EntriesList";
            }
        }

        public string OutgoingListPath
        {
            get
            {
                return TargetNodePath +
                    "." + OutgoingListName;
            }
        }

        public bool HasOriginalPath
        {
            get
            {
                return !string.IsNullOrEmpty(
                    NodeOriginalPath);
            }
        }

        public string OriginalTargetNodePath
        {
            get
            {
                if (!HasOriginalNode)
                    return null;

                return
                    (OriginalIsEntry
                        ? "EntryList"
                        : "ReplyList") +
                    "(" + OriginalNodeIndex + ")";
            }
        }

        #endregion

        #region Localized String Serialization

        public bool HasTalkTableReference
        {
            get
            {
                return OriginalStringRef != -1;
            }
        }

        public bool HasModifiedDialogueText
        {
            get
            {
                return !string.Equals(
                    InternalText ?? string.Empty,
                    OriginalResolvedText ?? string.Empty,
                    StringComparison.Ordinal);
            }
        }


        public void SetOriginalLocalizedString(
            int stringRef,
            int languageID,
            string resolvedText)
        {
            OriginalStringRef = stringRef;

            OriginalLanguageID = languageID;

            SerializationLanguageID = languageID;

            OriginalResolvedText =
                resolvedText ?? string.Empty;

            ReplaceLocalizedString = false;
        }

        //public void SetDialogueText(string text)
        //{
        //    InternalText = text ?? string.Empty;
        //    textOverride = null;

        //    UpdateLinkedNodesText();
        //}

        public void SetDialogueText(string text)
        {
            SetDialogueText(
                text,
                SerializationLanguageID);
        }

        public void SetDialogueText(
            string text,
            int languageID)
        {
            if (languageID < 0)
            {
                throw new ArgumentOutOfRangeException(
                    "languageID");
            }

            InternalText = text ?? string.Empty;

            SerializationLanguageID = languageID;

            ReplaceLocalizedString = true;

            textOverride = null;

            MarkModified();

            UpdateLinkedNodesText();
        }

        public void RestoreOriginalDialogueText()
        {
            InternalText =
                OriginalResolvedText ?? string.Empty;

            textOverride = null;

            UpdateLinkedNodesText();
        }

        public void AcceptDialogueTextChanges()
        {
            OriginalResolvedText =
                InternalText ?? string.Empty;
        }

        public void ClearTalkTableReference()
        {
            OriginalStringRef = -1;
        }

        #endregion

        #region Original Serialization State

        public void SetOriginalNodeState(
            int nodeIndex,
            int structureIndex,
            int edgeStructureIndex,
            string originalPath)
        {
            OriginalNodeIndex = nodeIndex;

            OriginalStructureIndex = structureIndex;

            OriginalEdgeStructureIndex =
                edgeStructureIndex;

            OriginalIsEntry = IsEntry;

            NodeOriginalPath =
                originalPath ?? string.Empty;
        }

        public void ResetOriginalNodeState()
        {
            OriginalNodeIndex = -1;

            OriginalStructureIndex = -1;

            OriginalEdgeStructureIndex = -1;

            NodeOriginalPath = string.Empty;

            OriginalStringRef = -1;

            OriginalLanguageID = 0;

            SerializationLanguageID = 0;

            OriginalResolvedText = string.Empty;

            OriginalIsEntry = IsEntry;

            IsDeleted = false;

            IsModified = true;

            ReplaceLocalizedString = true;
        }

        #endregion

        #region Child Node Management

        public void AddChild(DLGConvListNode node)
        {
            ValidateChild(node);

            Nodes.Add(node);

            HasOutgoingDialogue = true;
        }

        public void InsertChild(
            int index,
            DLGConvListNode node)
        {
            ValidateChild(node);

            Nodes.Insert(index, node);

            HasOutgoingDialogue = true;
        }

        public bool RemoveChild(DLGConvListNode node)
        {
            bool removed = Nodes.Remove(node);

            HasOutgoingDialogue = Nodes.Count > 0;

            return removed;
        }

        public void RemoveChildAt(int index)
        {
            Nodes.RemoveAt(index);

            HasOutgoingDialogue = Nodes.Count > 0;
        }

        public void ClearChildren()
        {
            Nodes.Clear();

            HasOutgoingDialogue = false;
        }

        public void MoveChild(
            int oldIndex,
            int newIndex)
        {
            if (oldIndex < 0 ||
                oldIndex >= Nodes.Count)
            {
                throw new ArgumentOutOfRangeException(
                    "oldIndex");
            }

            if (newIndex < 0 ||
                newIndex >= Nodes.Count)
            {
                throw new ArgumentOutOfRangeException(
                    "newIndex");
            }

            DLGConvListNode node = Nodes[oldIndex];

            Nodes.RemoveAt(oldIndex);
            Nodes.Insert(newIndex, node);
        }

        public DLGConvListNode GetChild(int index)
        {
            return Nodes[index];
        }

        private void ValidateChild(DLGConvListNode node)
        {
            if (node == null)
                throw new ArgumentNullException("node");

            if (object.ReferenceEquals(this, node))
                throw new InvalidOperationException(
                    "A dialogue node cannot contain itself.");

            if (IsLinkedDialogueNode)
                throw new InvalidOperationException(
                    "Linked dialogue nodes cannot own children.");

            if (IsEntry == node.IsEntry)
                throw new InvalidOperationException(
                    "Entry and reply nodes must alternate.");

            if (ContainsNode(
                node,
                this,
                new HashSet<DLGConvListNode>()))
            {
                throw new InvalidOperationException(
                    "The child would create a dialogue cycle.");
            }
        }

        private static bool ContainsNode(
            DLGConvListNode current,
            DLGConvListNode target,
            HashSet<DLGConvListNode> visited)
        {
            if (!visited.Add(current))
                return false;

            if (object.ReferenceEquals(current, target))
                return true;

            foreach (DLGConvListNode child in current.Nodes)
            {
                if (ContainsNode(child, target, visited))
                    return true;
            }

            return false;
        }

        #endregion

        #region Animation Management

        public void AddAnimation(
            int animationNumber,
            string participant)
        {
            if (animationNumber < 0 ||
                animationNumber > ushort.MaxValue)
            {
                throw new ArgumentOutOfRangeException(
                    "animationNumber");
            }

            if (string.IsNullOrWhiteSpace(participant))
                throw new ArgumentException(
                    "An animation participant is required.",
                    "participant");

            AnimListEntry entry = new AnimListEntry();

            entry.Animation = animationNumber;
            entry.Participant = participant.Trim();

            AddAnimation(entry);
        }

        public void AddAnimation(AnimListEntry entry)
        {
            if (entry == null)
                throw new ArgumentNullException("entry");

            if (entry.Animation < 0 ||
                entry.Animation > ushort.MaxValue)
            {
                throw new ArgumentOutOfRangeException(
                    "entry");
            }

            if (string.IsNullOrWhiteSpace(entry.Participant))
                throw new ArgumentException(
                    "An animation participant is required.",
                    "entry");

            if (Animlist == null)
                Animlist = new ArrayList();

            Animlist.Add(entry);
        }

        public AnimListEntry GetAnimation(int index)
        {
            if (Animlist == null)
                throw new ArgumentOutOfRangeException("index");

            return (AnimListEntry)Animlist[index];
        }

        public void RemoveAnimation(int index)
        {
            if (Animlist == null)
                throw new ArgumentOutOfRangeException("index");

            Animlist.RemoveAt(index);
        }

        public void ClearAnimations()
        {
            if (Animlist == null)
                Animlist = new ArrayList();
            else
                Animlist.Clear();
        }

        public List<AnimListEntry> GetAnimations()
        {
            List<AnimListEntry> result =
                new List<AnimListEntry>();

            if (Animlist != null)
            {
                foreach (AnimListEntry entry in Animlist)
                    result.Add(entry);
            }

            return result;
        }

        #endregion

        #region Linked Node Management

        public void UpdateLinkedNodesText()
        {
            if (!HasLinkedNodes)
                return;

            foreach (DLGConvListNode node in LinkedNodesList)
            {
                if (node == null)
                    continue;

                node.InternalText = InternalText;
                node.textOverride = null;
            }
        }

        public void RefreshLinkedNode()
        {
            if (!IsLinkedDialogueNode ||
                LinkedToNode == null)
            {
                return;
            }

            InternalText = LinkedToNode.InternalText;

            Speaker = LinkedToNode.Speaker;

            LinkedToIndex = LinkedToNode.LinkID;

            HasOutgoingDialogue =
                LinkedToNode.HasOutgoingDialogue ||
                LinkedToNode.Nodes.Count > 0;

            textOverride = null;
        }

        public void SetLinkTarget(
            DLGConvListNode target)
        {
            if (target == null)
                throw new ArgumentNullException("target");

            if (target.IsLinkedDialogueNode)
                throw new InvalidOperationException(
                    "A link must target a primary dialogue node.");

            if (object.ReferenceEquals(this, target))
                throw new InvalidOperationException(
                    "A dialogue node cannot link to itself.");

            if (Nodes.Count > 0)
                throw new InvalidOperationException(
                    "A linked node cannot own child nodes.");

            if (LinkedToNode != null)
                LinkedToNode.LinkedNodesList.Remove(this);

            IsEntry = target.IsEntry;

            IsLink = 1;

            LinkedToNode = target;

            LinkedToIndex = target.LinkID;
            LinkID = target.LinkID;

            if (!target.LinkedNodesList.Contains(this))
                target.LinkedNodesList.Add(this);

            RefreshLinkedNode();
        }

        #endregion

        #region Node Creation System

        public static DLGConvListNode CreateEntry(
            string text,
            string speaker = "")
        {
            DLGConvListNode node =
                new DLGConvListNode();

            node.IsEntry = true;

            node.InternalText = text ?? string.Empty;
            node.Speaker = speaker ?? string.Empty;

            node.OriginalIsEntry = true;

            return node;
        }

        public static DLGConvListNode CreateReply(
            string text)
        {
            DLGConvListNode node =
                new DLGConvListNode();

            node.IsReply = true;

            node.InternalText = text ?? string.Empty;

            node.OriginalIsEntry = false;

            return node;
        }

        public static DLGConvListNode CreateLink(
            DLGConvListNode target,
            string activeScript = "")
        {
            if (target == null)
                throw new ArgumentNullException("target");

            DLGConvListNode node =
                new DLGConvListNode();

            node.SetLinkTarget(target);

            node.ActiveScript =
                activeScript ?? string.Empty;

            return node;
        }

        #endregion

        #region Copying System

        public DLGConvListNode Copy()
        {
            DLGConvListNode copy =
                (DLGConvListNode)MemberwiseClone();

            copy.Nodes = new List<DLGConvListNode>();

            copy.LinkedNodesList =
                new List<DLGConvListNode>();

            copy.Animlist = new ArrayList();

            if (Animlist != null)
            {
                foreach (AnimListEntry entry in Animlist)
                {
                    AnimListEntry animation =
                        new AnimListEntry();

                    animation.Animation = entry.Animation;

                    animation.Participant = entry.Participant;

                    copy.Animlist.Add(animation);
                }
            }

            if (FadeColor != null)
            {
                copy.FadeColor = new GFFType17(
                    FadeColor.f1,
                    FadeColor.f2,
                    FadeColor.f3);
            }

            return copy;
        }

        public DLGConvListNode CreateIndependentCopy()
        {
            DLGConvListNode copy = Copy();

            copy.ResetOriginalNodeState();

            copy.IsLink = 0;

            copy.LinkID = -1;
            copy.LinkedToIndex = -1;

            copy.LinkedToNode = null;

            copy.LinkDesc = string.Empty;

            copy.HasOutgoingDialogue = false;

            copy.textOverride = null;

            return copy;
        }

        #endregion

        #region Information System

        public void ResetDisplayText()
        {
            textOverride = null;
        }

        public override string ToString()
        {
            return Text;
        }

        #endregion

        #region Serialization Compatibility Properties

        public bool IsModified
        {
            get;
            set;
        }

        public bool IsDeleted
        {
            get;
            set;
        }

        public bool ReplaceLocalizedString
        {
            get;
            set;
        }

        public int SerializationLanguageID
        {
            get;
            set;
        }

        public int OriginalTargetIndex
        {
            get
            {
                return OriginalNodeIndex;
            }
            set
            {
                OriginalNodeIndex = value;
            }
        }

        #endregion

        #region Modification State Management

        public void MarkModified()
        {
            IsModified = true;
        }

        public void MarkUnmodified()
        {
            IsModified = false;
        }

        public void MarkDeleted()
        {
            IsDeleted = true;
            IsModified = true;
        }

        public void RestoreDeleted()
        {
            IsDeleted = false;
            IsModified = true;
        }

        public void MarkDeleted(bool deleted)
        {
            IsDeleted = deleted;
            IsModified = true;
        }

        public void AcceptChanges()
        {
            IsModified = false;
            ReplaceLocalizedString = false;

            AcceptDialogueTextChanges();
        }

        public void ResetModificationState()
        {
            IsModified = false;
            IsDeleted = false;
            ReplaceLocalizedString = false;
        }

        #endregion

        

    }
}