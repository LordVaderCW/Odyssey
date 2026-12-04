// Odyssey SDK: DLGConvListNode.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Collections;
using System.Collections.Generic;
using Odyssey.Classes.Global.Shared;
using Odyssey.Classes.Systems.FileFormats;

namespace Odyssey.Classes.Systems.Dialogue
{
    /// <summary>Provides dlg conv list node functionality in the Odyssey.Classes.Systems.Dialogue namespace.</summary>
    public class DLGConvListNode
    {
        #region Fields

        /// <summary>Stores the animlist.</summary>
        public ArrayList Animlist;

        /// <summary>Stores the active script.</summary>
        public string ActiveScript;
        /// <summary>Stores the comment.</summary>
        public string Comment;
        /// <summary>Stores the internal text.</summary>
        public string InternalText;
        /// <summary>Stores the listener.</summary>
        public string Listener;
        /// <summary>Stores the quest.</summary>
        public string Quest;
        /// <summary>Stores the script.</summary>
        public string Script;
        /// <summary>Stores the speaker.</summary>
        public string Speaker;
        /// <summary>Stores the sound.</summary>
        public string Sound;
        /// <summary>Stores the vo res ref.</summary>
        public string VO_ResRef;

        /// <summary>Stores the camera angle.</summary>
        public int CameraAngle;
        /// <summary>Stores the camera id.</summary>
        public int CameraID;
        /// <summary>Stores the cam vid effect.</summary>
        public int CamVidEffect;
        /// <summary>Stores the fade type.</summary>
        public int FadeType;
        /// <summary>Stores the plot index.</summary>
        public int PlotIndex;
        /// <summary>Stores the sound exists.</summary>
        public int SoundExists;
        /// <summary>Stores the wait flags.</summary>
        public int WaitFlags;

        /// <summary>Stores the cam height offset.</summary>
        public decimal CamHeightOffset;
        /// <summary>Stores the cam field of view.</summary>
        public decimal CamFieldOfView;
        /// <summary>Stores the fade delay.</summary>
        public decimal FadeDelay;
        /// <summary>Stores the fade length.</summary>
        public decimal FadeLength;
        /// <summary>Stores the plot xp percentage.</summary>
        public decimal PlotXPPercentage;
        /// <summary>Stores the tar height offset.</summary>
        public decimal TarHeightOffset;

        /// <summary>Stores the delay.</summary>
        public uint Delay;
        /// <summary>Stores the quest entry.</summary>
        public uint QuestEntry;

        /// <summary>Stores the fade color.</summary>
        public GFFType17 FadeColor;

        /// <summary>Stores the is link.</summary>
        public byte IsLink;

        /// <summary>Stores the link id.</summary>
        public int LinkID;
        /// <summary>Stores the linked to index.</summary>
        public int LinkedToIndex;

        /// <summary>Stores the link desc.</summary>
        public string LinkDesc;
        /// <summary>Stores the node original path.</summary>
        public string NodeOriginalPath;

        /// <summary>Stores the linked to node.</summary>
        public DLGConvListNode LinkedToNode;

        /// <summary>Stores the linked nodes list.</summary>
        public List<DLGConvListNode> LinkedNodesList =
            new List<DLGConvListNode>();

        /// <summary>Stores the is entry.</summary>
        private bool m_IsEntry;
        /// <summary>Stores the is reply.</summary>
        private bool m_IsReply;

        /// <summary>Stores the text override.</summary>
        private string textOverride;

        #endregion

        #region Serialization Fields

        /// <summary>Stores the original node index.</summary>
        public int OriginalNodeIndex = -1;

        /// <summary>Stores the original structure index.</summary>
        public int OriginalStructureIndex = -1;

        /// <summary>Stores the original edge structure index.</summary>
        public int OriginalEdgeStructureIndex = -1;

        /// <summary>Stores the original string ref.</summary>
        public int OriginalStringRef = -1;

        /// <summary>Stores the original resolved text.</summary>
        public string OriginalResolvedText = string.Empty;

        /// <summary>Stores the original language id.</summary>
        public int OriginalLanguageID = 0;

        /// <summary>Stores the original is entry.</summary>
        public bool OriginalIsEntry;

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>DLGConvListNode</c>.</summary>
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

        /// <summary>Initializes a new instance of <c>DLGConvListNode</c>.</summary>
        /// <param name="NodeText">The node text value.</param>
        public DLGConvListNode(string NodeText)
            : this()
        {
            Text = NodeText;
        }

        #endregion

        #region Properties

        /// <summary>Gets the nodes.</summary>
        public List<DLGConvListNode> Nodes
        {
            get;
            private set;
        }

        /// <summary>Gets or sets the has outgoing dialogue.</summary>
        public bool HasOutgoingDialogue
        {
            get;
            set;
        }

        /// <summary>Gets or sets the is entry.</summary>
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

        /// <summary>Gets or sets the is reply.</summary>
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

        /// <summary>Gets whether the end dialog condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsEndDialog
        {
            get
            {
                return IsReply &&
                    !HasOutgoingDialogue &&
                    Nodes.Count == 0;
            }
        }

        /// <summary>Gets whether the continue dialog condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsContinueDialog
        {
            get
            {
                return string.IsNullOrEmpty(InternalText) &&
                    (HasOutgoingDialogue ||
                     Nodes.Count > 0);
            }
        }

        /// <summary>Gets whether this object has linked nodes.</summary>
        public bool HasLinkedNodes
        {
            get
            {
                return LinkedNodesList != null &&
                    LinkedNodesList.Count > 0;
            }
        }

        /// <summary>Gets whether this object has children.</summary>
        public bool HasChildren
        {
            get
            {
                return Nodes.Count > 0;
            }
        }

        /// <summary>Gets the child count.</summary>
        public int ChildCount
        {
            get
            {
                return Nodes.Count;
            }
        }

        /// <summary>Gets the linked node count.</summary>
        public int LinkedNodeCount
        {
            get
            {
                return LinkedNodesList == null
                    ? 0
                    : LinkedNodesList.Count;
            }
        }

        /// <summary>Gets the animation count.</summary>
        public int AnimationCount
        {
            get
            {
                return Animlist == null
                    ? 0
                    : Animlist.Count;
            }
        }

        /// <summary>Gets whether this object has animations.</summary>
        public bool HasAnimations
        {
            get
            {
                return AnimationCount > 0;
            }
        }

        /// <summary>Gets or sets the text.</summary>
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

        /// <summary>Gets the node desc.</summary>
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

        /// <summary>Gets whether the linked dialogue node condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsLinkedDialogueNode
        {
            get
            {
                return IsLink != 0;
            }
        }

        /// <summary>Gets whether the new node condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsNewNode
        {
            get
            {
                return OriginalNodeIndex < 0;
            }
        }

        /// <summary>Gets whether this object has original node.</summary>
        public bool HasOriginalNode
        {
            get
            {
                return OriginalNodeIndex >= 0;
            }
        }

        /// <summary>Gets whether this object has original structure.</summary>
        public bool HasOriginalStructure
        {
            get
            {
                return OriginalStructureIndex >= 0;
            }
        }

        /// <summary>Gets whether this object has original edge structure.</summary>
        public bool HasOriginalEdgeStructure
        {
            get
            {
                return OriginalEdgeStructureIndex >= 0;
            }
        }

        /// <summary>Gets the target node index.</summary>
        public int TargetNodeIndex
        {
            get
            {
                return IsLinkedDialogueNode
                    ? LinkedToIndex
                    : LinkID;
            }
        }

        /// <summary>Gets the target list name.</summary>
        public string TargetListName
        {
            get
            {
                return IsEntry
                    ? "EntryList"
                    : "ReplyList";
            }
        }

        /// <summary>Gets the target node path.</summary>
        public string TargetNodePath
        {
            get
            {
                return TargetListName +
                    "(" + TargetNodeIndex + ")";
            }
        }

        /// <summary>Gets the outgoing list name.</summary>
        public string OutgoingListName
        {
            get
            {
                return IsEntry
                    ? "RepliesList"
                    : "EntriesList";
            }
        }

        /// <summary>Gets the outgoing list path.</summary>
        public string OutgoingListPath
        {
            get
            {
                return TargetNodePath +
                    "." + OutgoingListName;
            }
        }

        /// <summary>Gets whether this object has original path.</summary>
        public bool HasOriginalPath
        {
            get
            {
                return !string.IsNullOrEmpty(
                    NodeOriginalPath);
            }
        }

        /// <summary>Gets the original target node path.</summary>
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

        /// <summary>Gets whether this object has talk table reference.</summary>
        public bool HasTalkTableReference
        {
            get
            {
                return OriginalStringRef != -1;
            }
        }

        /// <summary>Gets whether this object has modified dialogue text.</summary>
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


        /// <summary>Sets original localized string.</summary>
        /// <param name="stringRef">The string ref value.</param>
        /// <param name="languageID">The language id value.</param>
        /// <param name="resolvedText">The resolved text value.</param>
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

        /// <summary>Sets dialogue text.</summary>
        /// <param name="text">The text value.</param>
        public void SetDialogueText(string text)
        {
            SetDialogueText(
                text,
                SerializationLanguageID);
        }

        /// <summary>Sets dialogue text.</summary>
        /// <param name="text">The text value.</param>
        /// <param name="languageID">The language id value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: languageID.</exception>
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

        /// <summary>Performs the restore original dialogue text operation.</summary>
        public void RestoreOriginalDialogueText()
        {
            InternalText =
                OriginalResolvedText ?? string.Empty;

            textOverride = null;

            UpdateLinkedNodesText();
        }

        /// <summary>Performs the accept dialogue text changes operation.</summary>
        public void AcceptDialogueTextChanges()
        {
            OriginalResolvedText =
                InternalText ?? string.Empty;
        }

        /// <summary>Clears talk table reference.</summary>
        public void ClearTalkTableReference()
        {
            OriginalStringRef = -1;
        }

        #endregion

        #region Original Serialization State

        /// <summary>Sets original node state.</summary>
        /// <param name="nodeIndex">The node index value.</param>
        /// <param name="structureIndex">The structure index value.</param>
        /// <param name="edgeStructureIndex">The edge structure index value.</param>
        /// <param name="originalPath">The original path value.</param>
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

        /// <summary>Resets original node state.</summary>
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

        /// <summary>Adds child.</summary>
        /// <param name="node">The node value.</param>
        public void AddChild(DLGConvListNode node)
        {
            ValidateChild(node);

            Nodes.Add(node);

            HasOutgoingDialogue = true;
        }

        /// <summary>Inserts child.</summary>
        /// <param name="index">The index value.</param>
        /// <param name="node">The node value.</param>
        public void InsertChild(
            int index,
            DLGConvListNode node)
        {
            ValidateChild(node);

            Nodes.Insert(index, node);

            HasOutgoingDialogue = true;
        }

        /// <summary>Removes child.</summary>
        /// <param name="node">The node value.</param>
        /// <returns>The value of <c>removed</c>.</returns>
        public bool RemoveChild(DLGConvListNode node)
        {
            bool removed = Nodes.Remove(node);

            HasOutgoingDialogue = Nodes.Count > 0;

            return removed;
        }

        /// <summary>Removes child at.</summary>
        /// <param name="index">The index value.</param>
        public void RemoveChildAt(int index)
        {
            Nodes.RemoveAt(index);

            HasOutgoingDialogue = Nodes.Count > 0;
        }

        /// <summary>Clears children.</summary>
        public void ClearChildren()
        {
            Nodes.Clear();

            HasOutgoingDialogue = false;
        }

        /// <summary>Moves child.</summary>
        /// <param name="oldIndex">The old index value.</param>
        /// <param name="newIndex">The new index value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: oldIndex; newIndex.</exception>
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

        /// <summary>Gets child.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>Nodes[index]</c>.</returns>
        public DLGConvListNode GetChild(int index)
        {
            return Nodes[index];
        }

        /// <summary>Validates child.</summary>
        /// <param name="node">The node value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: node.</exception>
        /// <exception cref="InvalidOperationException">An explicit check fails: A dialogue node cannot contain itself.; Linked dialogue nodes cannot own children.; Entry and reply nodes must alternate..</exception>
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

        /// <summary>Evaluates the ContainsNode predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="current">The current value.</param>
        /// <param name="target">The target value.</param>
        /// <param name="visited">The visited value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Adds animation.</summary>
        /// <param name="animationNumber">The animation number value.</param>
        /// <param name="participant">The participant value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: animationNumber.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: An animation participant is required..</exception>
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

        /// <summary>Adds animation.</summary>
        /// <param name="entry">The entry value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: entry.</exception>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: entry.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: An animation participant is required..</exception>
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

        /// <summary>Gets animation.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>(AnimListEntry)Animlist[index]</c>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: index.</exception>
        public AnimListEntry GetAnimation(int index)
        {
            if (Animlist == null)
                throw new ArgumentOutOfRangeException("index");

            return (AnimListEntry)Animlist[index];
        }

        /// <summary>Removes animation.</summary>
        /// <param name="index">The index value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: index.</exception>
        public void RemoveAnimation(int index)
        {
            if (Animlist == null)
                throw new ArgumentOutOfRangeException("index");

            Animlist.RemoveAt(index);
        }

        /// <summary>Clears animations.</summary>
        public void ClearAnimations()
        {
            if (Animlist == null)
                Animlist = new ArrayList();
            else
                Animlist.Clear();
        }

        /// <summary>Gets animations.</summary>
        /// <returns>The value of <c>result</c>.</returns>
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

        /// <summary>Updates linked nodes text.</summary>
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

        /// <summary>Refreshes linked node.</summary>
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

        /// <summary>Sets link target.</summary>
        /// <param name="target">The target value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: target.</exception>
        /// <exception cref="InvalidOperationException">An explicit check fails: A link must target a primary dialogue node.; A dialogue node cannot link to itself.; A linked node cannot own child nodes..</exception>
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

        /// <summary>Creates entry.</summary>
        /// <param name="text">The text value.</param>
        /// <param name="speaker">The speaker value. The default is &quot;&quot;.</param>
        /// <returns>The value of <c>node</c>.</returns>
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

        /// <summary>Creates reply.</summary>
        /// <param name="text">The text value.</param>
        /// <returns>The value of <c>node</c>.</returns>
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

        /// <summary>Creates link.</summary>
        /// <param name="target">The target value.</param>
        /// <param name="activeScript">The active script value. The default is &quot;&quot;.</param>
        /// <returns>The value of <c>node</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: target.</exception>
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

        /// <summary>Copies the current object.</summary>
        /// <returns>The value of <c>copy</c>.</returns>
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

        /// <summary>Creates independent copy.</summary>
        /// <returns>The value of <c>copy</c>.</returns>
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

        /// <summary>Resets display text.</summary>
        public void ResetDisplayText()
        {
            textOverride = null;
        }

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The value of <c>Text</c>.</returns>
        public override string ToString()
        {
            return Text;
        }

        #endregion

        #region Serialization Compatibility Properties

        /// <summary>Gets or sets the is modified.</summary>
        public bool IsModified
        {
            get;
            set;
        }

        /// <summary>Gets or sets the is deleted.</summary>
        public bool IsDeleted
        {
            get;
            set;
        }

        /// <summary>Gets or sets the replace localized string.</summary>
        public bool ReplaceLocalizedString
        {
            get;
            set;
        }

        /// <summary>Gets or sets the serialization language id.</summary>
        public int SerializationLanguageID
        {
            get;
            set;
        }

        /// <summary>Gets or sets the original target index.</summary>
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

        /// <summary>Performs the mark modified operation.</summary>
        public void MarkModified()
        {
            IsModified = true;
        }

        /// <summary>Performs the mark unmodified operation.</summary>
        public void MarkUnmodified()
        {
            IsModified = false;
        }

        /// <summary>Performs the mark deleted operation.</summary>
        public void MarkDeleted()
        {
            IsDeleted = true;
            IsModified = true;
        }

        /// <summary>Performs the restore deleted operation.</summary>
        public void RestoreDeleted()
        {
            IsDeleted = false;
            IsModified = true;
        }

        /// <summary>Performs the mark deleted operation.</summary>
        /// <param name="deleted">The deleted value.</param>
        public void MarkDeleted(bool deleted)
        {
            IsDeleted = deleted;
            IsModified = true;
        }

        /// <summary>Performs the accept changes operation.</summary>
        public void AcceptChanges()
        {
            IsModified = false;
            ReplaceLocalizedString = false;

            AcceptDialogueTextChanges();
        }

        /// <summary>Resets modification state.</summary>
        public void ResetModificationState()
        {
            IsModified = false;
            IsDeleted = false;
            ReplaceLocalizedString = false;
        }

        #endregion

        

    }
}