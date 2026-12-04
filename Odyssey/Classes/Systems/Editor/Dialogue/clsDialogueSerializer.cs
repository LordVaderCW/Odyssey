// Odyssey SDK: clsDialogueSerializer.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

using Odyssey.Classes.Global.Shared;
using Odyssey.Classes.Systems.Dialogue;
using Odyssey.Classes.Systems.FileFormats;

namespace Odyssey.Classes.Systems.Editor.Dialogue
{
    /// <summary>Provides dialogue serializer functionality in the Odyssey.Classes.Systems.Editor.Dialogue namespace.</summary>
    public sealed class clsDialogueSerializer
    {
        #region Constants

        /// <summary>Stores the resource extension.</summary>
        public const string ResourceExtension = ".dlg";

        /// <summary>Stores the resource type.</summary>
        public const string ResourceType = "DLG";

        /// <summary>Stores the entry list name.</summary>
        public const string EntryListName = "EntryList";

        /// <summary>Stores the reply list name.</summary>
        public const string ReplyListName = "ReplyList";

        /// <summary>Stores the starting list name.</summary>
        public const string StartingListName = "StartingList";

        /// <summary>Stores the stunt list name.</summary>
        public const string StuntListName = "StuntList";

        #endregion

        #region Fields

        /// <summary>Stores the dialogue.</summary>
        private readonly clsDLG dialogue;

        /// <summary>Stores the text encoding.</summary>
        private static readonly Encoding TextEncoding =
            Encoding.GetEncoding(1252);

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>clsDialogueSerializer</c>.</summary>
        /// <param name="dialogue">The dialogue value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: dialogue.</exception>
        public clsDialogueSerializer(clsDLG dialogue)
        {
            if (dialogue == null)
                throw new ArgumentNullException("dialogue");

            this.dialogue = dialogue;
        }

        #endregion

        #region Properties

        /// <summary>Gets the dialogue.</summary>
        public clsDLG Dialogue
        {
            get
            {
                return dialogue;
            }
        }

        /// <summary>Gets or sets the include legacy metadata.</summary>
        public bool IncludeLegacyMetadata
        {
            get;
            set;
        }

        /// <summary>Gets the game version index.</summary>
        public int GameVersionIndex
        {
            get
            {
                return dialogue.GameVersionIndex;
            }
        }

        #endregion

        #region Serialization Context

        /// <summary>Provides serialization context functionality in the Odyssey.Classes.Systems.Editor.Dialogue namespace.</summary>
        private sealed class SerializationContext
        {
            /// <summary>Stores the gff.</summary>
            public clsGFF GFF;

            /// <summary>Stores the node indices.</summary>
            public readonly Dictionary<DLGConvListNode, int>
                NodeIndices =
                    new Dictionary<DLGConvListNode, int>();

            /// <summary>Stores the canonical nodes.</summary>
            public readonly Dictionary<string, DLGConvListNode>
                CanonicalNodes =
                    new Dictionary<string, DLGConvListNode>(
                        StringComparer.Ordinal);

            /// <summary>Stores the original edges.</summary>
            public readonly Dictionary<DLGConvListNode, GFF_Struct>
                OriginalEdges =
                    new Dictionary<DLGConvListNode, GFF_Struct>();

            /// <summary>Stores the visited nodes.</summary>
            public readonly HashSet<DLGConvListNode>
                VisitedNodes =
                    new HashSet<DLGConvListNode>();

            /// <summary>Stores the ordered nodes.</summary>
            public readonly List<DLGConvListNode>
                OrderedNodes =
                    new List<DLGConvListNode>();
        }

        #endregion

        #region Public Serialization System

        /// <summary>Serializes the current object.</summary>
        /// <returns>The value of <c>resource.ToByteArray( ResourceType, IncludeLegacyMetadata)</c>.</returns>
        public byte[] Serialize()
        {
            clsGFF resource = BuildResource();

            return resource.ToByteArray(
                ResourceType,
                IncludeLegacyMetadata);
        }

        /// <summary>Builds resource.</summary>
        /// <returns>The value of <c>context.GFF</c>.</returns>
        public clsGFF BuildResource()
        {
            Validate();

            SerializationContext context =
                new SerializationContext();

            byte[] originalData =
                dialogue.GFF.ToByteArray(
                    ResourceType,
                    false);

            context.GFF = new clsGFF(
                originalData,
                GameVersionIndex,
                false);

            EnsureRootLists(context.GFF);

            CollectNodes(
                dialogue.Root,
                context);

            CaptureOriginalEdges(context);

            AllocateDialogueNodes(context);

            SynchronizeDialogueNodes(context);

            RebuildDialogueRelationships(context);

            context.GFF.RebuildListRegistry();

            ValidateResource(context.GFF);

            return context.GFF;
        }

        /// <summary>Saves the current object.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <exception cref="ArgumentException">An explicit check fails: An output path is required..</exception>
        public void Save(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
                throw new ArgumentException(
                    "An output path is required.",
                    "filePath");

            byte[] data = Serialize();

            WriteFileTransactional(
                filePath,
                data);
        }

        /// <summary>Saves as.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        public void SaveAs(string filePath)
        {
            Save(filePath);
        }

        /// <summary>Writes the current object.</summary>
        /// <param name="output">The output used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: output.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: The output stream is not writable..</exception>
        public void Write(Stream output)
        {
            if (output == null)
                throw new ArgumentNullException("output");

            if (!output.CanWrite)
                throw new ArgumentException(
                    "The output stream is not writable.",
                    "output");

            byte[] data = Serialize();

            output.Write(
                data,
                0,
                data.Length);
        }

        #endregion

        #region Root Structure System

        /// <summary>Checks root lists.</summary>
        /// <param name="gff">The gff value.</param>
        private static void EnsureRootLists(clsGFF gff)
        {
            EnsureList(
                gff.RootStructure,
                EntryListName);

            EnsureList(
                gff.RootStructure,
                ReplyListName);

            EnsureList(
                gff.RootStructure,
                StartingListName);

            EnsureList(
                gff.RootStructure,
                StuntListName);
        }

        /// <summary>Gets root list.</summary>
        /// <param name="gff">The gff value.</param>
        /// <param name="listName">The list name value.</param>
        /// <returns>The value of <c>EnsureList( gff.RootStructure, listName)</c>.</returns>
        private static GFFList GetRootList(
            clsGFF gff,
            string listName)
        {
            return EnsureList(
                gff.RootStructure,
                listName);
        }

        #endregion

        #region Dialogue Collection System

        /// <summary>Performs the collect nodes operation.</summary>
        /// <param name="parent">The parent value.</param>
        /// <param name="context">The context value.</param>
        /// <exception cref="InvalidDataException">An explicit validation or operation check in this member fails.</exception>
        private static void CollectNodes(
            DLGConvListNode parent,
            SerializationContext context)
        {
            foreach (DLGConvListNode node in parent.Nodes)
            {
                if (node.IsDeleted)
                    continue;

                if (!context.VisitedNodes.Add(node))
                    throw new InvalidDataException(
                        "The same dialogue node instance " +
                        "occurs more than once in the tree.");

                context.OrderedNodes.Add(node);

                if (node.IsLink == 0)
                    CollectNodes(node, context);
            }
        }

        /// <summary>Performs the capture original edges operation.</summary>
        /// <param name="context">The context value.</param>
        /// <exception cref="InvalidDataException">An explicit validation or operation check in this member fails.</exception>
        private static void CaptureOriginalEdges(
            SerializationContext context)
        {
            foreach (DLGConvListNode node
                in context.OrderedNodes)
            {
                if (string.IsNullOrEmpty(
                    node.NodeOriginalPath))
                    continue;

                if (!context.GFF.VerifyNodeExists(
                    node.NodeOriginalPath))
                    throw new InvalidDataException(
                        "Original dialogue edge not found: " +
                        node.NodeOriginalPath);

                GFF_Struct original =
                    context.GFF.GetStruct(
                        node.NodeOriginalPath);

                context.OriginalEdges.Add(
                    node,
                    CloneStructure(original));
            }
        }

        #endregion

        #region Dialogue Allocation System

        /// <summary>Performs the allocate dialogue nodes operation.</summary>
        /// <param name="context">The context value.</param>
        /// <exception cref="InvalidDataException">An explicit check fails: Invalid original dialogue index..</exception>
        private void AllocateDialogueNodes(
            SerializationContext context)
        {
            foreach (DLGConvListNode node
                in context.OrderedNodes)
            {
                if (node.IsLink != 0)
                    continue;

                int index;

                if (node.IsNewNode)
                {
                    index = AppendDialogueNode(
                        context.GFF,
                        node);
                }
                else
                {
                    index = node.OriginalTargetIndex;

                    GFFList list = GetRootList(
                        context.GFF,
                        GetTargetListName(node));

                    if (index < 0 ||
                        index >= list.structIndices.Count)
                        throw new InvalidDataException(
                            "Invalid original dialogue index.");
                }

                string key = GetNodeKey(
                    node.IsEntry,
                    index);

                DLGConvListNode existing;

                if (context.CanonicalNodes.TryGetValue(
                    key,
                    out existing))
                {
                    throw new InvalidDataException(
                        "Multiple non-link editor nodes " +
                        "reference the same dialogue entry: " +
                        key);
                }

                context.CanonicalNodes.Add(
                    key,
                    node);

                context.NodeIndices.Add(
                    node,
                    index);
            }

            foreach (DLGConvListNode node
                in context.OrderedNodes)
            {
                if (node.IsLink == 0)
                    continue;

                int index = ResolveLinkIndex(
                    node,
                    context);

                context.NodeIndices.Add(
                    node,
                    index);
            }
        }

        /// <summary>Appends dialogue node.</summary>
        /// <param name="gff">The gff value.</param>
        /// <param name="node">The node value.</param>
        /// <returns>The value of <c>index</c>.</returns>
        private int AppendDialogueNode(
            clsGFF gff,
            DLGConvListNode node)
        {
            string listName =
                GetTargetListName(node);

            GFFList list = GetRootList(
                gff,
                listName);

            int index = list.structIndices.Count;

            GFF_Struct structure =
                CreateDialogueStructure(node);

            structure.type = GetListStructType(
                gff,
                list,
                0);

            int structureIndex =
                gff.AppendStructure(structure);

            list.structIndices.Add(
                structureIndex);

            list.size = list.structIndices.Count;

            return index;
        }

        /// <summary>Resolves link index.</summary>
        /// <param name="node">The node value.</param>
        /// <param name="context">The context value.</param>
        /// <returns>The value of <c>index</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: node; context.</exception>
        /// <exception cref="InvalidDataException">An explicit check fails: A deleted dialogue link cannot be serialized.; A dialogue link references a deleted node.; Dialogue link type mismatch..</exception>
        private static int ResolveLinkIndex(
            DLGConvListNode node,
            SerializationContext context)
        {
            if (node == null)
                throw new ArgumentNullException("node");

            if (context == null)
                throw new ArgumentNullException("context");

            if (node.IsDeleted)
            {
                throw new InvalidDataException(
                    "A deleted dialogue link cannot be serialized.");
            }

            int index;

            if (node.LinkedToNode != null)
            {
                DLGConvListNode target =
                    node.LinkedToNode;

                if (target.IsDeleted)
                {
                    throw new InvalidDataException(
                        "A dialogue link references a deleted node.");
                }

                if (target.IsEntry != node.IsEntry)
                {
                    throw new InvalidDataException(
                        "Dialogue link type mismatch.");
                }

                if (target.IsLink != 0)
                {
                    throw new InvalidDataException(
                        "A dialogue link must reference a canonical node.");
                }

                if (!context.VisitedNodes.Contains(target))
                {
                    throw new InvalidDataException(
                        "A dialogue link references a node " +
                        "outside the active conversation hierarchy.");
                }

                if (!context.NodeIndices.TryGetValue(
                    target,
                    out index))
                {
                    throw new InvalidDataException(
                        "The dialogue link target has not been allocated.");
                }
            }
            else
            {
                index = node.LinkedToIndex;

                string key = GetNodeKey(
                    node.IsEntry,
                    index);

                DLGConvListNode target;

                if (!context.CanonicalNodes.TryGetValue(
                    key,
                    out target))
                {
                    throw new InvalidDataException(
                        "The dialogue link does not reference " +
                        "an active canonical dialogue node.");
                }

                if (target.IsDeleted)
                {
                    throw new InvalidDataException(
                        "The dialogue link references a deleted target.");
                }
            }

            GFFList list = GetRootList(
                context.GFF,
                GetTargetListName(node));

            if (index < 0 ||
                index >= list.structIndices.Count)
            {
                throw new InvalidDataException(
                    "The dialogue link index is outside " +
                    "its target list.");
            }

            return index;
        }

        #endregion

        #region Dialogue Structure Creation

        /// <summary>Creates dialogue structure.</summary>
        /// <param name="node">The node value.</param>
        /// <returns>The value of <c>structure</c>.</returns>
        private GFF_Struct CreateDialogueStructure(
            DLGConvListNode node)
        {
            GFF_Struct structure =
                new GFF_Struct(0, 0);

            SetField(
                structure,
                "Text",
                GFFField.GFF_CExoLocString,
                new GFFExoLocString(
                    node.InternalText,
                    node.SerializationLanguageID));

            SetField(
                structure,
                "Comment",
                GFFField.GFF_CExoString,
                string.Empty);

            SetField(
                structure,
                "Script",
                GFFField.GFF_CResRef,
                string.Empty);

            SetField(
                structure,
                "Sound",
                GFFField.GFF_CResRef,
                string.Empty);

            SetField(
                structure,
                "VO_ResRef",
                GFFField.GFF_CResRef,
                string.Empty);

            SetField(
                structure,
                "Delay",
                GFFField.GFF_dword,
                uint.MaxValue);

            SetField(
                structure,
                "Quest",
                GFFField.GFF_CExoString,
                string.Empty);

            SetField(
                structure,
                "QuestEntry",
                GFFField.GFF_dword,
                0U);

            SetField(
                structure,
                "PlotIndex",
                GFFField.GFF_int,
                -1);

            SetField(
                structure,
                "PlotXPPercentage",
                GFFField.GFF_float,
                0.0F);

            SetField(
                structure,
                "SoundExists",
                GFFField.GFF_byte,
                (byte)0);

            SetField(
                structure,
                "Listener",
                GFFField.GFF_CExoString,
                string.Empty);

            if (node.IsEntry)
            {
                SetField(
                    structure,
                    "Speaker",
                    GFFField.GFF_CExoString,
                    string.Empty);
            }

            EnsureList(
                structure,
                "AnimList");

            EnsureList(
                structure,
                GetOutgoingListName(node));

            return structure;
        }

        #endregion

        #region Dialogue Synchronization System

        /// <summary>Performs the synchronize dialogue nodes operation.</summary>
        /// <param name="context">The context value.</param>
        private void SynchronizeDialogueNodes(
            SerializationContext context)
        {
            foreach (DLGConvListNode node
                in context.OrderedNodes)
            {
                if (node.IsLink != 0)
                    continue;

                int index =
                    context.NodeIndices[node];

                GFF_Struct structure =
                    GetDialogueStructure(
                        context.GFF,
                        node.IsEntry,
                        index);

                SynchronizeLocalizedString(
                    structure,
                    node);

                SynchronizeGeneralFields(
                    structure,
                    node);

                SynchronizeCameraFields(
                    structure,
                    node);

                SynchronizeAnimationList(
                    context.GFF,
                    structure,
                    node);
            }
        }

        /// <summary>Performs the synchronize general fields operation.</summary>
        /// <param name="structure">The structure value.</param>
        /// <param name="node">The node value.</param>
        private static void SynchronizeGeneralFields(
            GFF_Struct structure,
            DLGConvListNode node)
        {
            SetExistingOrNew(
                structure,
                "Comment",
                GFFField.GFF_CExoString,
                node.Comment ?? string.Empty,
                node.IsNewNode);

            SetExistingOrNew(
                structure,
                "Script",
                GFFField.GFF_CResRef,
                node.Script ?? string.Empty,
                node.IsNewNode);

            SetExistingOrNew(
                structure,
                "Sound",
                GFFField.GFF_CResRef,
                node.Sound ?? string.Empty,
                node.IsNewNode);

            SetExistingOrNew(
                structure,
                "VO_ResRef",
                GFFField.GFF_CResRef,
                node.VO_ResRef ?? string.Empty,
                node.IsNewNode);

            SetExistingOrNew(
                structure,
                "Listener",
                GFFField.GFF_CExoString,
                node.Listener ?? string.Empty,
                node.IsNewNode);

            if (node.IsEntry)
            {
                SetExistingOrNew(
                    structure,
                    "Speaker",
                    GFFField.GFF_CExoString,
                    node.Speaker ?? string.Empty,
                    node.IsNewNode);
            }

            SetExistingOrNew(
                structure,
                "Delay",
                GFFField.GFF_dword,
                node.Delay,
                node.IsNewNode);

            SetExistingOrNew(
                structure,
                "Quest",
                GFFField.GFF_CExoString,
                node.Quest ?? string.Empty,
                node.IsNewNode);

            if (node.IsNewNode ||
                !string.IsNullOrEmpty(node.Quest))
            {
                SetExistingOrNew(
                    structure,
                    "QuestEntry",
                    GFFField.GFF_dword,
                    node.QuestEntry,
                    node.IsNewNode);
            }

            SetExistingOrNew(
                structure,
                "PlotIndex",
                GFFField.GFF_int,
                node.PlotIndex,
                node.IsNewNode);

            SetExistingOrNew(
                structure,
                "PlotXPPercentage",
                GFFField.GFF_float,
                Convert.ToSingle(node.PlotXPPercentage),
                node.IsNewNode);

            SetExistingOrNew(
                structure,
                "SoundExists",
                GFFField.GFF_byte,
                node.SoundExists,
                node.IsNewNode);

            SetExistingOrNew(
                structure,
                "WaitFlags",
                GFFField.GFF_dword,
                node.WaitFlags,
                false);
        }

        /// <summary>Performs the synchronize camera fields operation.</summary>
        /// <param name="structure">The structure value.</param>
        /// <param name="node">The node value.</param>
        private static void SynchronizeCameraFields(
            GFF_Struct structure,
            DLGConvListNode node)
        {
            SetExistingOrNew(
                structure,
                "CameraAngle",
                GFFField.GFF_dword,
                node.CameraAngle,
                false);

            SetExistingOrNew(
                structure,
                "CameraID",
                GFFField.GFF_int,
                node.CameraID,
                false);

            SetExistingOrNew(
                structure,
                "CamVidEffect",
                GFFField.GFF_int,
                node.CamVidEffect,
                false);

            SetExistingOrNew(
                structure,
                "FadeType",
                GFFField.GFF_byte,
                node.FadeType,
                false);

            SetExistingOrNew(
                structure,
                "FadeDelay",
                GFFField.GFF_float,
                Convert.ToSingle(node.FadeDelay),
                false);

            SetExistingOrNew(
                structure,
                "FadeLength",
                GFFField.GFF_float,
                Convert.ToSingle(node.FadeLength),
                false);

            SetExistingOrNew(
                structure,
                "CamHeightOffset",
                GFFField.GFF_float,
                Convert.ToSingle(node.CamHeightOffset),
                false);

            SetExistingOrNew(
                structure,
                "TarHeightOffset",
                GFFField.GFF_float,
                Convert.ToSingle(node.TarHeightOffset),
                false);

            SetExistingOrNew(
                structure,
                "CamFieldOfView",
                GFFField.GFF_float,
                Convert.ToSingle(node.CamFieldOfView),
                false);

            if (node.FadeColor != null)
            {
                SetExistingOrNew(
                    structure,
                    "FadeColor",
                    GFFField.GFF_Type17,
                    new GFFType17(
                        node.FadeColor.f1,
                        node.FadeColor.f2,
                        node.FadeColor.f3),
                    false);
            }
        }

        #endregion

        #region Localized String System

        /// <summary>Performs the synchronize localized string operation.</summary>
        /// <param name="structure">The structure value.</param>
        /// <param name="node">The node value.</param>
        /// <exception cref="InvalidDataException">An explicit check fails: Invalid localized string identifier..</exception>
        private static void SynchronizeLocalizedString(
            GFF_Struct structure,
            DLGConvListNode node)
        {
            if (!node.IsNewNode &&
                !node.ReplaceLocalizedString &&
                !node.HasModifiedDialogueText)
                return;

            GFF_Field field =
                FindField(structure, "Text");

            GFFExoLocString localized =
                field == null
                    ? null
                    : field.value as GFFExoLocString;

            if (localized == null)
                localized = new GFFExoLocString();

            localized.StringRef = -1;

            int languageID =
                node.SerializationLanguageID;

            if (languageID < 0)
                throw new InvalidDataException(
                    "Invalid localized string identifier.");

            List<object> substrings =
                new List<object>();

            if (localized.subStringArr != null)
            {
                substrings.AddRange(
                    localized.subStringArr);
            }

            GFFExoLocSubString selected = null;

            foreach (object item in substrings)
            {
                GFFExoLocSubString substring =
                    item as GFFExoLocSubString;

                if (substring != null &&
                    substring.StringID == languageID)
                {
                    selected = substring;
                    break;
                }
            }

            if (selected == null)
            {
                selected = new GFFExoLocSubString();

                selected.StringID = languageID;

                substrings.Add(selected);
            }

            selected.value =
                node.InternalText ?? string.Empty;

            selected.StringLength =
                TextEncoding.GetByteCount(
                    selected.value);

            localized.subStringArr =
                substrings.ToArray();

            localized.StringCount =
                substrings.Count;

            int size = 8;

            foreach (GFFExoLocSubString substring
                in localized.subStringArr)
            {
                substring.StringLength =
                    TextEncoding.GetByteCount(
                        substring.value ?? string.Empty);

                size = checked(
                    size + 8 +
                    substring.StringLength);
            }

            localized.size = size;

            SetField(
                structure,
                "Text",
                GFFField.GFF_CExoLocString,
                localized);
        }

        #endregion

        #region Animation Serialization System

        /// <summary>Performs the synchronize animation list operation.</summary>
        /// <param name="gff">The gff value.</param>
        /// <param name="structure">The structure value.</param>
        /// <param name="node">The node value.</param>
        /// <exception cref="InvalidDataException">An explicit check fails: Invalid dialogue animation entry..</exception>
        private static void SynchronizeAnimationList(
            clsGFF gff,
            GFF_Struct structure,
            DLGConvListNode node)
        {
            if (node.Animlist == null)
                return;

            GFFList list = EnsureList(
                structure,
                "AnimList");

            ArrayList originalIndices =
                (ArrayList)list.structIndices.Clone();

            int structType = GetListStructType(
                gff,
                list,
                0);

            list.structIndices.Clear();

            for (int i = 0;
                i < node.Animlist.Count;
                i++)
            {
                AnimListEntry animation =
                    node.Animlist[i] as AnimListEntry;

                if (animation == null)
                    throw new InvalidDataException(
                        "Invalid dialogue animation entry.");

                GFF_Struct animationStructure;

                if (i < originalIndices.Count)
                {
                    animationStructure =
                        CloneStructure(
                            gff.GetStructureByIndex(
                                Convert.ToInt32(
                                    originalIndices[i])));
                }
                else
                {
                    animationStructure =
                        new GFF_Struct(
                            0,
                            structType);
                }

                SetField(
                    animationStructure,
                    "Participant",
                    GFFField.GFF_CExoString,
                    animation.Participant ??
                        string.Empty);

                SetField(
                    animationStructure,
                    "Animation",
                    GFFField.GFF_word,
                    Convert.ToUInt16(
                        animation.Animation));

                int index = gff.AppendStructure(
                    animationStructure);

                list.structIndices.Add(index);
            }

            list.size =
                list.structIndices.Count;
        }

        #endregion

        #region Dialogue Relationship System

        /// <summary>Rebuilds dialogue relationships.</summary>
        /// <param name="context">The context value.</param>
        private static void RebuildDialogueRelationships(
            SerializationContext context)
        {
            GFFList startingList =
                GetRootList(
                    context.GFF,
                    StartingListName);

            int startingStructType =
                GetListStructType(
                    context.GFF,
                    startingList,
                    0);

            startingList.structIndices.Clear();

            foreach (DLGConvListNode node
                in context.OrderedNodes)
            {
                if (node.IsLink != 0)
                    continue;

                GFF_Struct structure =
                    GetDialogueStructure(
                        context.GFF,
                        node.IsEntry,
                        context.NodeIndices[node]);

                GFFList outgoingList =
                    EnsureList(
                        structure,
                        GetOutgoingListName(node));

                int edgeStructType =
                    GetListStructType(
                        context.GFF,
                        outgoingList,
                        0);

                outgoingList.structIndices.Clear();

                foreach (DLGConvListNode child
                    in node.Nodes)
                {
                    if (child.IsDeleted)
                        continue;

                    AppendRelationship(
                        context,
                        outgoingList,
                        child,
                        false,
                        edgeStructType);
                }

                outgoingList.size =
                    outgoingList.structIndices.Count;
            }

            foreach (DLGConvListNode node
                in context.OrderedNodes)
            {
                // Starting relationships are identified
                // separately by the root rebuild below.
            }

            // The root is not included in OrderedNodes.
            // Starting relationships are populated by
            // RebuildStartingRelationships.

            context.GFF.RebuildListRegistry();

            RebuildStartingRelationships(
                context,
                startingList,
                startingStructType);
        }

        /// <summary>Rebuilds starting relationships.</summary>
        /// <param name="context">The context value.</param>
        /// <param name="startingList">The starting list value.</param>
        /// <param name="structType">The struct type value.</param>
        private static void RebuildStartingRelationships(
            SerializationContext context,
            GFFList startingList,
            int structType)
        {
            HashSet<DLGConvListNode> children =
                new HashSet<DLGConvListNode>();

            foreach (DLGConvListNode node
                in context.OrderedNodes)
            {
                if (node.IsLink != 0)
                    continue;

                foreach (DLGConvListNode child
                    in node.Nodes)
                {
                    if (!child.IsDeleted)
                        children.Add(child);
                }
            }

            foreach (DLGConvListNode node
                in context.OrderedNodes)
            {
                if (children.Contains(node))
                    continue;

                AppendRelationship(
                    context,
                    startingList,
                    node,
                    true,
                    structType);
            }

            startingList.size =
                startingList.structIndices.Count;
        }

        /// <summary>Appends relationship.</summary>
        /// <param name="context">The context value.</param>
        /// <param name="list">The list value.</param>
        /// <param name="node">The node value.</param>
        /// <param name="starting">The starting value.</param>
        /// <param name="structType">The struct type value.</param>
        private static void AppendRelationship(
            SerializationContext context,
            GFFList list,
            DLGConvListNode node,
            bool starting,
            int structType)
        {
            GFF_Struct relationship;

            GFF_Struct original;

            if (context.OriginalEdges.TryGetValue(
                node,
                out original))
            {
                relationship =
                    CloneStructure(original);
            }
            else
            {
                relationship =
                    new GFF_Struct(
                        0,
                        structType);
            }

            SetField(
                relationship,
                "Index",
                GFFField.GFF_dword,
                Convert.ToUInt32(
                    context.NodeIndices[node]));

            SetField(
                relationship,
                "Active",
                GFFField.GFF_CResRef,
                node.ActiveScript ?? string.Empty);

            if (!starting)
            {
                SetField(
                    relationship,
                    "IsChild",
                    GFFField.GFF_byte,
                    node.IsLink);
            }

            int structureIndex =
                context.GFF.AppendStructure(
                    relationship);

            list.structIndices.Add(
                structureIndex);

            list.size =
                list.structIndices.Count;
        }

        #endregion

        #region GFF Structure Utilities

        /// <summary>Gets dialogue structure.</summary>
        /// <param name="gff">The gff value.</param>
        /// <param name="isEntry">The is entry value.</param>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>gff.GetStructureByIndex( structureIndex)</c>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: index.</exception>
        private static GFF_Struct GetDialogueStructure(
            clsGFF gff,
            bool isEntry,
            int index)
        {
            GFFList list = GetRootList(
                gff,
                isEntry
                    ? EntryListName
                    : ReplyListName);

            if (index < 0 ||
                index >= list.structIndices.Count)
                throw new ArgumentOutOfRangeException(
                    "index");

            int structureIndex =
                Convert.ToInt32(
                    list.structIndices[index]);

            return gff.GetStructureByIndex(
                structureIndex);
        }

        /// <summary>Gets target list name.</summary>
        /// <param name="node">The node value.</param>
        /// <returns>The value of <c>node.IsEntry ? EntryListName : ReplyListName</c>.</returns>
        private static string GetTargetListName(
            DLGConvListNode node)
        {
            return node.IsEntry
                ? EntryListName
                : ReplyListName;
        }

        /// <summary>Gets outgoing list name.</summary>
        /// <param name="node">The node value.</param>
        /// <returns>The value of <c>node.IsEntry ? &quot;RepliesList&quot; : &quot;EntriesList&quot;</c>.</returns>
        private static string GetOutgoingListName(
            DLGConvListNode node)
        {
            return node.IsEntry
                ? "RepliesList"
                : "EntriesList";
        }

        /// <summary>Gets node key.</summary>
        /// <param name="isEntry">The is entry value.</param>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>(isEntry ? &quot;E:&quot; : &quot;R:&quot;) + index.ToString( CultureInfo.InvariantCulture)</c>.</returns>
        private static string GetNodeKey(
            bool isEntry,
            int index)
        {
            return (isEntry ? "E:" : "R:") +
                index.ToString(
                    CultureInfo.InvariantCulture);
        }

        /// <summary>Gets list struct type.</summary>
        /// <param name="gff">The gff value.</param>
        /// <param name="list">The list value.</param>
        /// <param name="defaultType">The default type value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static int GetListStructType(
            clsGFF gff,
            GFFList list,
            int defaultType)
        {
            if (list.structIndices.Count == 0)
                return defaultType;

            return gff.GetStructureByIndex(
                Convert.ToInt32(
                    list.structIndices[0])).type;
        }

        /// <summary>Finds field.</summary>
        /// <param name="structure">The structure value.</param>
        /// <param name="label">The label value.</param>
        /// <returns>The resulting <c>GFF_Field</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static GFF_Field FindField(
            GFF_Struct structure,
            string label)
        {
            if (structure.fields == null)
                return null;

            foreach (GFF_Field field
                in structure.fields)
            {
                if (field != null &&
                    string.Equals(
                        field.label,
                        label,
                        StringComparison.Ordinal))
                    return field;
            }

            return null;
        }

        /// <summary>Checks list.</summary>
        /// <param name="structure">The structure value.</param>
        /// <param name="label">The label value.</param>
        /// <returns>The resulting <c>GFFList</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="InvalidDataException">An explicit validation or operation check in this member fails.</exception>
        private static GFFList EnsureList(
            GFF_Struct structure,
            string label)
        {
            GFF_Field field =
                FindField(
                    structure,
                    label);

            if (field == null)
            {
                GFFList list = new GFFList(0);

                SetField(
                    structure,
                    label,
                    GFFField.GFF_List,
                    list);

                return list;
            }

            if (field.Type != GFFField.GFF_List ||
                !(field.value is GFFList))
                throw new InvalidDataException(
                    "Invalid GFF list field: " + label);

            return (GFFList)field.value;
        }

        /// <summary>Sets existing or new.</summary>
        /// <param name="structure">The structure value.</param>
        /// <param name="label">The label value.</param>
        /// <param name="type">The type value.</param>
        /// <param name="value">The value value.</param>
        /// <param name="createIfMissing">The create if missing value.</param>
        private static void SetExistingOrNew(
            GFF_Struct structure,
            string label,
            GFFField type,
            object value,
            bool createIfMissing)
        {
            GFF_Field field =
                FindField(
                    structure,
                    label);

            if (field == null &&
                !createIfMissing)
                return;

            SetField(
                structure,
                label,
                type,
                value);
        }

        /// <summary>Sets field.</summary>
        /// <param name="structure">The structure value.</param>
        /// <param name="label">The label value.</param>
        /// <param name="type">The type value.</param>
        /// <param name="value">The value value.</param>
        private static void SetField(
            GFF_Struct structure,
            string label,
            GFFField type,
            object value)
        {
            GFF_Field field =
                FindField(
                    structure,
                    label);

            if (field != null)
            {
                field.value =
                    ConvertFieldValue(
                        field.Type,
                        value);

                return;
            }

            GFF_Field[] fields =
                structure.fields ??
                    new GFF_Field[0];

            int index = fields.Length;

            Array.Resize(
                ref fields,
                index + 1);

            fields[index] =
                new GFF_Field(
                    type,
                    label,
                    ConvertFieldValue(
                        type,
                        value));

            structure.fields = fields;

            structure.fieldCount =
                fields.Length;
        }

        /// <summary>Converts field value.</summary>
        /// <param name="type">The type value.</param>
        /// <param name="value">The value value.</param>
        /// <returns>The resulting <c>object</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static object ConvertFieldValue(
            GFFField type,
            object value)
        {
            switch (type)
            {
                case GFFField.GFF_byte:
                    return Convert.ToByte(value);

                case GFFField.GFF_char:
                    return Convert.ToChar(value);

                case GFFField.GFF_word:
                    return Convert.ToUInt16(value);

                case GFFField.GFF_short:
                    return Convert.ToInt16(value);

                case GFFField.GFF_dword:
                    return Convert.ToUInt32(value);

                case GFFField.GFF_int:
                    return Convert.ToInt32(value);

                case GFFField.GFF_dword64:
                    return Convert.ToUInt64(value);

                case GFFField.GFF_int64:
                    return Convert.ToInt64(value);

                case GFFField.GFF_float:
                    return Convert.ToSingle(value);

                case GFFField.GFF_double:
                    return Convert.ToDouble(value);

                case GFFField.GFF_CExoString:
                case GFFField.GFF_CResRef:
                    return Convert.ToString(value);

                default:
                    return value;
            }
        }

        #endregion

        #region GFF Structure Cloning System

        /// <summary>Clones structure.</summary>
        /// <param name="source">The source value.</param>
        /// <returns>The value of <c>result</c>.</returns>
        private static GFF_Struct CloneStructure(
            GFF_Struct source)
        {
            GFF_Field[] sourceFields =
                source.fields ??
                    new GFF_Field[0];

            GFF_Struct result =
                new GFF_Struct(
                    sourceFields.Length,
                    source.type);

            result.DataOrDataOffset =
                source.DataOrDataOffset;

            for (int i = 0;
                i < sourceFields.Length;
                i++)
            {
                GFF_Field sourceField =
                    sourceFields[i];

                GFF_Field field =
                    new GFF_Field(
                        sourceField.Type,
                        sourceField.label,
                        CloneFieldValue(
                            sourceField.value));

                field.labelIndex =
                    sourceField.labelIndex;

                field.DataOffset =
                    sourceField.DataOffset;

                result.fields[i] = field;
            }

            return result;
        }

        /// <summary>Clones field value.</summary>
        /// <param name="value">The value value.</param>
        /// <returns>The resulting <c>object</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="InvalidDataException">An explicit validation or operation check in this member fails.</exception>
        private static object CloneFieldValue(
            object value)
        {
            if (value == null)
                return null;

            GFFList list = value as GFFList;

            if (list != null)
            {
                GFFList copy = new GFFList(0);

                copy.structIndices =
                    (ArrayList)
                        list.structIndices.Clone();

                copy.size =
                    copy.structIndices.Count;

                return copy;
            }

            GFFExoLocString localized =
                value as GFFExoLocString;

            if (localized != null)
            {
                GFFExoLocString copy =
                    new GFFExoLocString();

                copy.StringRef =
                    localized.StringRef;

                copy.size =
                    localized.size;

                copy.StringCount =
                    localized.StringCount;

                if (localized.subStringArr != null)
                {
                    copy.subStringArr =
                        new object[
                            localized.subStringArr.Length];

                    for (int i = 0;
                        i < copy.subStringArr.Length;
                        i++)
                    {
                        GFFExoLocSubString source =
                            (GFFExoLocSubString)
                                localized.subStringArr[i];

                        GFFExoLocSubString substring =
                            new GFFExoLocSubString();

                        substring.StringID =
                            source.StringID;

                        substring.StringLength =
                            source.StringLength;

                        substring.value =
                            source.value;

                        copy.subStringArr[i] =
                            substring;
                    }
                }

                return copy;
            }

            GFFType16 vector4 =
                value as GFFType16;

            if (vector4 != null)
            {
                return new GFFType16(
                    vector4.f1,
                    vector4.f2,
                    vector4.f3,
                    vector4.f4);
            }

            GFFType17 vector3 =
                value as GFFType17;

            if (vector3 != null)
            {
                return new GFFType17(
                    vector3.f1,
                    vector3.f2,
                    vector3.f3);
            }

            GFFVoid blob =
                value as GFFVoid;

            if (blob != null)
            {
                GFFVoid copy = new GFFVoid();

                copy.bytes = blob.bytes == null
                    ? new byte[0]
                    : (byte[])blob.bytes.Clone();

                copy.size = copy.bytes.Length;

                return copy;
            }

            if (value is string ||
                value.GetType().IsValueType)
                return value;

            throw new InvalidDataException(
                "Unsupported GFF field value: " +
                value.GetType().FullName);
        }

        #endregion

        #region Dialogue Validation System

        /// <summary>Evaluates the IsValid predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <returns>The value of <c>GetValidationErrors().Length == 0</c>.</returns>
        public bool IsValid()
        {
            return GetValidationErrors().Length == 0;
        }

        /// <summary>Gets validation errors.</summary>
        /// <returns>The resulting <c>string[]</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public string[] GetValidationErrors()
        {
            List<string> errors =
                new List<string>();

            if (dialogue.Root == null)
            {
                errors.Add(
                    "The dialogue root is missing.");

                return errors.ToArray();
            }

            HashSet<DLGConvListNode> visited =
                new HashSet<DLGConvListNode>();

            ValidateChildren(
                dialogue.Root,
                true,
                visited,
                errors);

            return errors.ToArray();
        }

        /// <summary>Validates the current object.</summary>
        /// <exception cref="InvalidDataException">An explicit validation or operation check in this member fails.</exception>
        public void Validate()
        {
            string[] errors =
                GetValidationErrors();

            if (errors.Length != 0)
                throw new InvalidDataException(
                    string.Join(
                        Environment.NewLine,
                        errors));
        }

        /// <summary>Validates children.</summary>
        /// <param name="parent">The parent value.</param>
        /// <param name="isRoot">The is root value.</param>
        /// <param name="visited">The visited value.</param>
        /// <param name="errors">The errors value.</param>
        private static void ValidateChildren(
            DLGConvListNode parent,
            bool isRoot,
            HashSet<DLGConvListNode> visited,
            List<string> errors)
        {
            foreach (DLGConvListNode node
                in parent.Nodes)
            {
                if (node == null)
                {
                    errors.Add(
                        "A dialogue node is null.");

                    continue;
                }

                if (node.IsDeleted)
                    continue;

                if (!visited.Add(node))
                {
                    errors.Add(
                        "Repeated node instance or " +
                        "unmarked dialogue cycle.");

                    continue;
                }

                if (node.IsEntry == node.IsReply)
                {
                    errors.Add(
                        "A dialogue node has an " +
                        "invalid entry/reply type.");
                }

                if (isRoot && !node.IsEntry)
                {
                    errors.Add(
                        "Starting nodes must be entries.");
                }

                if (!isRoot &&
                    parent.IsEntry == node.IsEntry)
                {
                    errors.Add(
                        "Dialogue entries and replies " +
                        "must alternate.");
                }

                if (node.IsLink != 0)
                {
                    if (isRoot)
                    {
                        errors.Add(
                            "Starting nodes cannot use " +
                            "the editor link marker.");
                    }

                    if (node.Nodes.Count != 0)
                    {
                        errors.Add(
                            "A link cannot own child nodes.");
                    }

                    if (node.LinkedToNode == null &&
                        node.LinkedToIndex < 0)
                    {
                        errors.Add(
                            "A dialogue link has no target.");
                    }

                    if (node.LinkedToNode != null &&
                        node.LinkedToNode.IsDeleted)
                    {
                        errors.Add(
                            "A dialogue link references " +
                            "a deleted target.");
                    }
                }
                else
                {
                    if (!node.IsNewNode &&
                        node.OriginalTargetIndex < 0)
                    {
                        errors.Add(
                            "An existing dialogue node " +
                            "has no original index.");
                    }

                    ValidateChildren(
                        node,
                        false,
                        visited,
                        errors);
                }

                if (node.SerializationLanguageID < 0)
                {
                    errors.Add(
                        "Invalid localized string ID.");
                }
            }
        }

        #endregion

        #region Binary Resource Validation

        /// <summary>Validates resource.</summary>
        /// <param name="gff">The gff value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: gff.</exception>
        /// <exception cref="InvalidDataException">An explicit check fails: Invalid GFF field count.; Null GFF field..</exception>
        public static void ValidateResource(
            clsGFF gff)
        {
            if (gff == null)
                throw new ArgumentNullException("gff");

            GFFList entries =
                GetRootList(gff, EntryListName);

            GFFList replies =
                GetRootList(gff, ReplyListName);

            GFFList starting =
                GetRootList(gff, StartingListName);

            ValidateRelationshipList(
                gff,
                starting,
                entries.structIndices.Count);

            ValidateNodeList(
                gff,
                entries,
                "RepliesList",
                replies.structIndices.Count);

            ValidateNodeList(
                gff,
                replies,
                "EntriesList",
                entries.structIndices.Count);

            for (int i = 0;
                i < gff.StructureCount;
                i++)
            {
                GFF_Struct structure =
                    gff.GetStructureByIndex(i);

                if (structure.fields == null ||
                    structure.fieldCount !=
                        structure.fields.Length)
                    throw new InvalidDataException(
                        "Invalid GFF field count.");

                foreach (GFF_Field field
                    in structure.fields)
                {
                    if (field == null)
                        throw new InvalidDataException(
                            "Null GFF field.");

                    if (field.Type ==
                        GFFField.GFF_Struct)
                    {
                        gff.GetStructureByIndex(
                            Convert.ToInt32(
                                field.value));
                    }
                    else if (field.Type ==
                        GFFField.GFF_List)
                    {
                        GFFList list =
                            (GFFList)field.value;

                        foreach (object index
                            in list.structIndices)
                        {
                            gff.GetStructureByIndex(
                                Convert.ToInt32(index));
                        }
                    }
                }
            }
        }

        /// <summary>Validates node list.</summary>
        /// <param name="gff">The gff value.</param>
        /// <param name="list">The list value.</param>
        /// <param name="outgoingListName">The outgoing list name value.</param>
        /// <param name="targetCount">The target count value.</param>
        private static void ValidateNodeList(
            clsGFF gff,
            GFFList list,
            string outgoingListName,
            int targetCount)
        {
            foreach (object index
                in list.structIndices)
            {
                GFF_Struct structure =
                    gff.GetStructureByIndex(
                        Convert.ToInt32(index));

                GFF_Field outgoing =
                    FindField(
                        structure,
                        outgoingListName);

                if (outgoing == null)
                    continue;

                ValidateRelationshipList(
                    gff,
                    (GFFList)outgoing.value,
                    targetCount);
            }
        }

        /// <summary>Validates relationship list.</summary>
        /// <param name="gff">The gff value.</param>
        /// <param name="list">The list value.</param>
        /// <param name="targetCount">The target count value.</param>
        /// <exception cref="InvalidDataException">An explicit check fails: Missing dialogue relationship index..</exception>
        private static void ValidateRelationshipList(
            clsGFF gff,
            GFFList list,
            int targetCount)
        {
            foreach (object index
                in list.structIndices)
            {
                GFF_Struct relationship =
                    gff.GetStructureByIndex(
                        Convert.ToInt32(index));

                GFF_Field field =
                    FindField(
                        relationship,
                        "Index");

                if (field == null)
                    throw new InvalidDataException(
                        "Missing dialogue relationship index.");

                long targetIndex =
                    Convert.ToInt64(field.value);

                if (targetIndex < 0 ||
                    targetIndex >= targetCount)
                    throw new InvalidDataException(
                        "Dialogue relationship index " +
                        "is outside its target list.");
            }
        }

        #endregion

        #region Transactional File Writing

        /// <summary>Writes file transactional.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="data">The data bytes.</param>
        /// <exception cref="DirectoryNotFoundException">An explicit validation or operation check in this member fails.</exception>
        private static void WriteFileTransactional(
            string filePath,
            byte[] data)
        {
            string fullPath =
                Path.GetFullPath(filePath);

            string directory =
                Path.GetDirectoryName(fullPath);

            if (!Directory.Exists(directory))
                throw new DirectoryNotFoundException(
                    directory);

            string temporaryPath =
                Path.Combine(
                    directory,
                    Guid.NewGuid().ToString("N") +
                    ".tmp");

            try
            {
                using (FileStream stream =
                    new FileStream(
                        temporaryPath,
                        FileMode.CreateNew,
                        FileAccess.Write,
                        FileShare.None))
                {
                    stream.Write(
                        data,
                        0,
                        data.Length);

                    stream.Flush(true);
                }

                if (File.Exists(fullPath))
                {
                    File.Replace(
                        temporaryPath,
                        fullPath,
                        null);
                }
                else
                {
                    File.Move(
                        temporaryPath,
                        fullPath);
                }
            }
            finally
            {
                if (File.Exists(temporaryPath))
                    File.Delete(temporaryPath);
            }
        }

        #endregion

        #region Information System

        /// <summary>Gets validation information.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public string GetValidationInformation()
        {
            string[] errors =
                GetValidationErrors();

            if (errors.Length == 0)
                return "Dialogue validation successful.";

            return string.Join(
                Environment.NewLine,
                errors);
        }

        /// <summary>Gets information.</summary>
        /// <returns>The value of <c>result.ToString()</c>.</returns>
        public string GetInformation()
        {
            StringBuilder result =
                new StringBuilder();

            result.AppendLine(
                "Odyssey Dialogue Serializer");

            result.AppendLine(
                "Resource Type: " + ResourceType);

            result.AppendLine(
                "Game Version Index: " +
                GameVersionIndex);

            result.AppendLine(
                "Original Entries: " +
                dialogue.EntryCount);

            result.AppendLine(
                "Original Replies: " +
                dialogue.ReplyCount);

            result.AppendLine(
                "Starting Nodes: " +
                dialogue.StartingCount);

            result.AppendLine(
                "Legacy Metadata: " +
                IncludeLegacyMetadata);

            result.AppendLine(
                "Valid Editor Hierarchy: " +
                IsValid());

            return result.ToString();
        }

        #endregion
    }
}