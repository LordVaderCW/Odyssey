// Odyssey SDK: clsDialogueEditor.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.IO;
using System.Text;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;

using Odyssey.Classes.Global.Shared;
using Odyssey.Classes.Systems.FileFormats;
using Odyssey.Classes.Systems.SoundSystem.Playback;
using Odyssey.Classes.Systems.Dialogue;

namespace Odyssey.Classes.Systems.Editor.Dialogue
{
    /// <summary>Provides dialogue editor functionality in the Odyssey.Classes.Systems.Editor.Dialogue namespace.</summary>
    public sealed class clsDialogueEditor : IDisposable
    {
        #region Fields

        /// <summary>Stores the dialogue.</summary>
        private clsDLG _dialogue;

        /// <summary>Stores the selected node.</summary>
        private DLGConvListNode _selectedNode;
        /// <summary>Stores the clipboard node.</summary>
        private DLGConvListNode _clipboardNode;

        /// <summary>Stores the stunt list.</summary>
        private readonly List<DialogueStuntEntry> _stuntList =
            new List<DialogueStuntEntry>();

        /// <summary>Stores the sound player.</summary>
        private clsDialogueSoundPlayer _soundPlayer;

        /// <summary>Stores the disposed.</summary>
        private bool _disposed;
        /// <summary>Stores the modified.</summary>
        private bool _modified;

        /// <summary>Stores the editing file path.</summary>
        private string _editingFilePath;
        /// <summary>Stores the filename.</summary>
        private string _filename;

        /// <summary>Stores the kotor version index.</summary>
        private int _kotorVersionIndex;

        #endregion

        #region Events

        /// <summary>Notifies subscribers about the dialogue changed.</summary>
        public event EventHandler<DialogueEditorEventArgs>
            DialogueChanged;

        /// <summary>Notifies subscribers about the selection changed.</summary>
        public event EventHandler<DialogueEditorEventArgs>
            SelectionChanged;

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>clsDialogueEditor</c>.</summary>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        public clsDialogueEditor(int kotorVersionIndex)
        {
            RootSettings = new DialogueRootSettings();

            SetupForNewDialog(kotorVersionIndex);
        }

        /// <summary>Initializes a new instance of <c>clsDialogueEditor</c>.</summary>
        /// <param name="editingPath">The editing path value.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        public clsDialogueEditor(
            string editingPath,
            int kotorVersionIndex)
        {
            RootSettings = new DialogueRootSettings();

            OpenFile(editingPath, kotorVersionIndex);
        }

        /// <summary>Initializes a new instance of <c>clsDialogueEditor</c>.</summary>
        /// <param name="bytes">The bytes bytes.</param>
        /// <param name="filename">The file-system path used by this operation.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        public clsDialogueEditor(
            byte[] bytes,
            string filename,
            int kotorVersionIndex)
        {
            RootSettings = new DialogueRootSettings();

            Load(bytes, filename, kotorVersionIndex);
        }

        /// <summary>Initializes a new instance of <c>clsDialogueEditor</c>.</summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: stream.</exception>
        public clsDialogueEditor(
            FileStream stream,
            int kotorVersionIndex)
        {
            if (stream == null)
                throw new ArgumentNullException("stream");

            RootSettings = new DialogueRootSettings();

            using (MemoryStream buffer = new MemoryStream())
            {
                stream.CopyTo(buffer);

                Load(
                    buffer.ToArray(),
                    Path.GetFileNameWithoutExtension(stream.Name),
                    kotorVersionIndex);
            }
        }

        #endregion

        #region Properties

        /// <summary>Gets the dialogue.</summary>
        public clsDLG Dialogue
        {
            get
            {
                ThrowIfDisposed();
                return _dialogue;
            }
        }

        /// <summary>Gets the gff.</summary>
        public clsGFF GFF
        {
            get { return Dialogue.dlgGff; }
        }

        /// <summary>Gets the root.</summary>
        public DLGConvListNode Root
        {
            get { return Dialogue.Root; }
        }

        /// <summary>Gets the root settings.</summary>
        public DialogueRootSettings RootSettings
        {
            get;
            private set;
        }

        /// <summary>Gets the selected node.</summary>
        public DLGConvListNode SelectedNode
        {
            get
            {
                ThrowIfDisposed();
                return _selectedNode;
            }
        }

        /// <summary>Gets whether this object has selection.</summary>
        public bool HasSelection
        {
            get { return SelectedNode != null; }
        }

        /// <summary>Gets whether this object has clipboard node.</summary>
        public bool HasClipboardNode
        {
            get { return _clipboardNode != null; }
        }

        /// <summary>Gets whether the modified condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsModified
        {
            get { return _modified; }
        }

        /// <summary>Gets whether the disposed condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsDisposed
        {
            get { return _disposed; }
        }

        /// <summary>Gets the kotor version index.</summary>
        public int KotorVersionIndex
        {
            get { return _kotorVersionIndex; }
        }

        /// <summary>Gets the filename.</summary>
        public string Filename
        {
            get { return _filename; }
        }

        /// <summary>Gets the editing file path.</summary>
        public string EditingFilePath
        {
            get { return _editingFilePath; }
        }

        /// <summary>Gets the stunt list.</summary>
        public ReadOnlyCollection<DialogueStuntEntry> StuntList
        {
            get
            {
                ThrowIfDisposed();
                return _stuntList.AsReadOnly();
            }
        }

        /// <summary>Gets the stunt count.</summary>
        public int StuntCount
        {
            get { return _stuntList.Count; }
        }

        /// <summary>Gets the node count.</summary>
        public int NodeCount
        {
            get { return GetAllNodes().Count; }
        }

        /// <summary>Gets the entry count.</summary>
        public int EntryCount
        {
            get { return GetEntryNodes().Count; }
        }

        /// <summary>Gets the reply count.</summary>
        public int ReplyCount
        {
            get { return GetReplyNodes().Count; }
        }

        /// <summary>Gets the link count.</summary>
        public int LinkCount
        {
            get { return GetLinkNodes().Count; }
        }

        #endregion

        #region Dialogue Loading

        /// <summary>Performs the setup for new dialog operation.</summary>
        public void SetupForNewDialog()
        {
            SetupForNewDialog(_kotorVersionIndex);
        }

        /// <summary>Performs the setup for new dialog operation.</summary>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        public void SetupForNewDialog(
            int kotorVersionIndex)
        {
            ThrowIfDisposed();

            ValidateGameIndex(kotorVersionIndex);

            clsDLG dialogue =
                new clsDLG(kotorVersionIndex);

            ReplaceDialogue(
                dialogue,
                "untitled",
                string.Empty,
                kotorVersionIndex);

            RaiseChanged(
                DialogueEditorChangeType.DialogueCreated,
                Root,
                "New dialogue created.",
                false);
        }

        /// <summary>Opens file.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: Invalid path..</exception>
        public void OpenFile(
            string path,
            int kotorVersionIndex)
        {
            ThrowIfDisposed();

            if (string.IsNullOrWhiteSpace(path))
                throw new ArgumentException("Invalid path.", "path");

            ValidateGameIndex(kotorVersionIndex);

            string fullPath = Path.GetFullPath(path);

            clsDLG dialogue =
                new clsDLG(fullPath, kotorVersionIndex);

            ReplaceDialogue(
                dialogue,
                Path.GetFileNameWithoutExtension(fullPath),
                fullPath,
                kotorVersionIndex);

            RaiseChanged(
                DialogueEditorChangeType.DialogueLoaded,
                Root,
                "Dialogue loaded.",
                false);
        }

        /// <summary>Loads the current object.</summary>
        /// <param name="bytes">The bytes bytes.</param>
        /// <param name="filename">The file-system path used by this operation.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: bytes.</exception>
        public void Load(
            byte[] bytes,
            string filename,
            int kotorVersionIndex)
        {
            ThrowIfDisposed();

            if (bytes == null)
                throw new ArgumentNullException("bytes");

            ValidateGameIndex(kotorVersionIndex);

            clsDLG dialogue =
                new clsDLG(bytes, kotorVersionIndex);

            ReplaceDialogue(
                dialogue,
                filename,
                string.Empty,
                kotorVersionIndex);

            RaiseChanged(
                DialogueEditorChangeType.DialogueLoaded,
                Root,
                "Dialogue loaded from memory.",
                false);
        }

        /// <summary>Replaces dialogue.</summary>
        /// <param name="dialogue">The dialogue value.</param>
        /// <param name="filename">The file-system path used by this operation.</param>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: dialogue.</exception>
        private void ReplaceDialogue(
            clsDLG dialogue,
            string filename,
            string path,
            int kotorVersionIndex)
        {
            if (dialogue == null)
                throw new ArgumentNullException("dialogue");

            DialogueRootSettings settings;
            List<DialogueStuntEntry> stunts;

            try
            {
                settings = ReadRootSettings(dialogue.dlgGff);
                stunts = ReadStuntList(dialogue.dlgGff);

                ReleaseSoundPlayer();
            }
            catch
            {
                dialogue.Dispose();
                throw;
            }

            if (_dialogue != null)
                _dialogue.Dispose();

            _dialogue = dialogue;

            _filename = string.IsNullOrEmpty(filename)
                ? "untitled"
                : filename;

            _editingFilePath = path ?? string.Empty;
            _kotorVersionIndex = kotorVersionIndex;

            _clipboardNode = null;
            _selectedNode = dialogue.Root;

            RootSettings = settings;

            _stuntList.Clear();
            _stuntList.AddRange(stunts);

            _modified = false;
        }

        #endregion

        #region Root Settings

        /// <summary>Reads value.</summary>
        /// <param name="gff">The gff value.</param>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="defaultValue">The default value value.</param>
        /// <returns>The resulting <c>object</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static object ReadValue(
            clsGFF gff,
            string path,
            object defaultValue)
        {
            if (!gff.VerifyNodeExists(path))
                return defaultValue;

            object value = gff.GetNodeValue(path);

            return value ?? defaultValue;
        }

        /// <summary>Reads root settings.</summary>
        /// <param name="gff">The gff value.</param>
        /// <returns>The value of <c>settings</c>.</returns>
        private static DialogueRootSettings ReadRootSettings(
            clsGFF gff)
        {
            DialogueRootSettings settings =
                new DialogueRootSettings();

            settings.DelayEntry = Convert.ToUInt32(
                ReadValue(gff, "DelayEntry", 0U));

            settings.DelayReply = Convert.ToUInt32(
                ReadValue(gff, "DelayReply", 0U));

            settings.EndConversation = Convert.ToString(
                ReadValue(gff, "EndConversation", ""));

            settings.EndConverAbort = Convert.ToString(
                ReadValue(gff, "EndConverAbort", ""));

            settings.Skippable = Convert.ToBoolean(
                ReadValue(gff, "Skippable", false));

            settings.CameraModel = Convert.ToString(
                ReadValue(gff, "CameraModel", ""));

            settings.VO_ID = Convert.ToString(
                ReadValue(gff, "VO_ID", ""));

            settings.ConversationType = Convert.ToInt32(
                ReadValue(gff, "ConversationType", 0));

            settings.ComputerType = Convert.ToByte(
                ReadValue(gff, "ComputerType", 0));

            settings.OldHitCheck = Convert.ToBoolean(
                ReadValue(gff, "OldHitCheck", false));

            settings.AmbientTrack = Convert.ToString(
                ReadValue(gff, "AmbientTrack", ""));

            settings.UnequipItems = Convert.ToBoolean(
                ReadValue(gff, "UnequipItems", false));

            settings.UnequipHItem = Convert.ToBoolean(
                ReadValue(gff, "UnequipHItem", false));

            settings.AnimatedCut = Convert.ToBoolean(
                ReadValue(gff, "AnimatedCut", false));

            return settings;
        }

        /// <summary>Sets root settings.</summary>
        /// <param name="settings">The settings value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: settings.</exception>
        public void SetRootSettings(
            DialogueRootSettings settings)
        {
            ThrowIfDisposed();

            if (settings == null)
                throw new ArgumentNullException("settings");

            RootSettings = settings.Clone();

            NotifyRootSettingsChanged();
        }

        /// <summary>Performs the notify root settings changed operation.</summary>
        public void NotifyRootSettingsChanged()
        {
            ThrowIfDisposed();

            RaiseChanged(
                DialogueEditorChangeType.RootSettingsModified,
                Root,
                "Dialogue root settings modified.",
                true);
        }

        #endregion

        #region Node Selection

        /// <summary>Selects node.</summary>
        /// <param name="node">The node value.</param>
        public void SelectNode(DLGConvListNode node)
        {
            ThrowIfDisposed();

            if (node != null)
                RequireMember(node);

            _selectedNode = node;

            EventHandler<DialogueEditorEventArgs> handler =
                SelectionChanged;

            if (handler != null)
            {
                handler(
                    this,
                    new DialogueEditorEventArgs(
                        DialogueEditorChangeType.SelectionChanged,
                        node,
                        "Dialogue selection changed."));
            }
        }

        /// <summary>Selects root.</summary>
        public void SelectRoot()
        {
            SelectNode(Root);
        }

        /// <summary>Clears selection.</summary>
        public void ClearSelection()
        {
            SelectNode(null);
        }

        #endregion

        #region Node Enumeration

        /// <summary>Gets all nodes.</summary>
        /// <returns>The value of <c>result</c>.</returns>
        /// <exception cref="InvalidDataException">An explicit check fails: Invalid or repeated dialogue tree node..</exception>
        public List<DLGConvListNode> GetAllNodes()
        {
            ThrowIfDisposed();

            List<DLGConvListNode> result =
                new List<DLGConvListNode>();

            HashSet<DLGConvListNode> visited =
                new HashSet<DLGConvListNode>();

            Stack<DLGConvListNode> pending =
                new Stack<DLGConvListNode>();

            visited.Add(Root);

            for (int i = Root.Nodes.Count - 1; i >= 0; i--)
                pending.Push(Root.Nodes[i]);

            while (pending.Count > 0)
            {
                DLGConvListNode node = pending.Pop();

                if (node == null || !visited.Add(node))
                {
                    throw new InvalidDataException(
                        "Invalid or repeated dialogue tree node.");
                }

                result.Add(node);

                for (int i = node.Nodes.Count - 1; i >= 0; i--)
                    pending.Push(node.Nodes[i]);
            }

            return result;
        }

        /// <summary>Gets entry nodes.</summary>
        /// <returns>The resulting <c>List&lt;DLGConvListNode&gt;</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public List<DLGConvListNode> GetEntryNodes()
        {
            return GetAllNodes().FindAll(
                delegate(DLGConvListNode node)
                {
                    return node.IsEntry && node.IsLink == 0;
                });
        }

        /// <summary>Gets reply nodes.</summary>
        /// <returns>The resulting <c>List&lt;DLGConvListNode&gt;</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public List<DLGConvListNode> GetReplyNodes()
        {
            return GetAllNodes().FindAll(
                delegate(DLGConvListNode node)
                {
                    return node.IsReply && node.IsLink == 0;
                });
        }

        /// <summary>Gets link nodes.</summary>
        /// <returns>The resulting <c>List&lt;DLGConvListNode&gt;</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public List<DLGConvListNode> GetLinkNodes()
        {
            return GetAllNodes().FindAll(
                delegate(DLGConvListNode node)
                {
                    return node.IsLink != 0;
                });
        }

        /// <summary>Evaluates the ContainsNode predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="node">The node value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool ContainsNode(DLGConvListNode node)
        {
            if (node == null)
                return false;

            return node == Root ||
                   GetAllNodes().Contains(node);
        }

        /// <summary>Gets parent.</summary>
        /// <param name="node">The node value.</param>
        /// <returns>The resulting <c>DLGConvListNode</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public DLGConvListNode GetParent(
            DLGConvListNode node)
        {
            RequireMember(node);

            if (node == Root)
                return null;

            if (Root.Nodes.Contains(node))
                return Root;

            foreach (DLGConvListNode candidate in GetAllNodes())
            {
                if (candidate.Nodes.Contains(node))
                    return candidate;
            }

            return null;
        }

        /// <summary>Gets sibling index.</summary>
        /// <param name="node">The node value.</param>
        /// <returns>The value of <c>parent == null ? -1 : parent.Nodes.IndexOf(node)</c>.</returns>
        public int GetSiblingIndex(
            DLGConvListNode node)
        {
            DLGConvListNode parent = GetParent(node);

            return parent == null
                ? -1
                : parent.Nodes.IndexOf(node);
        }

        #endregion

        #region Node Creation

        /// <summary>Adds node.</summary>
        /// <param name="parent">The parent value.</param>
        /// <param name="text">The text value.</param>
        /// <returns>The value of <c>node</c>.</returns>
        public DLGConvListNode AddNode(
            DLGConvListNode parent,
            string text)
        {
            RequireParent(parent);

            DLGConvListNode node =
                new DLGConvListNode();

            node.IsEntry = parent == Root || parent.IsReply;
            node.InternalText = text ?? string.Empty;

            node.Delay = uint.MaxValue;
            node.LinkID = -1;
            node.LinkedToIndex = -1;
            node.IsLink = 0;

            parent.Nodes.Add(node);

            RefreshNode(parent);
            RefreshNode(node);

            RaiseChanged(
                DialogueEditorChangeType.NodeAdded,
                node,
                "Dialogue node added.",
                true);

            return node;
        }

        /// <summary>Adds starting entry.</summary>
        /// <param name="text">The text value.</param>
        /// <returns>The value of <c>AddNode(Root, text)</c>.</returns>
        public DLGConvListNode AddStartingEntry(
            string text)
        {
            return AddNode(Root, text);
        }

        /// <summary>Adds entry.</summary>
        /// <param name="reply">The reply value.</param>
        /// <param name="text">The text value.</param>
        /// <returns>The value of <c>AddNode(reply, text)</c>.</returns>
        /// <exception cref="InvalidOperationException">An explicit check fails: An entry must follow a reply..</exception>
        public DLGConvListNode AddEntry(
            DLGConvListNode reply,
            string text)
        {
            RequireParent(reply);

            if (reply != Root && !reply.IsReply)
            {
                throw new InvalidOperationException(
                    "An entry must follow a reply.");
            }

            return AddNode(reply, text);
        }

        /// <summary>Adds reply.</summary>
        /// <param name="entry">The entry value.</param>
        /// <param name="text">The text value.</param>
        /// <returns>The value of <c>AddNode(entry, text)</c>.</returns>
        /// <exception cref="InvalidOperationException">An explicit check fails: A reply must follow an entry..</exception>
        public DLGConvListNode AddReply(
            DLGConvListNode entry,
            string text)
        {
            RequireParent(entry);

            if (entry == Root || !entry.IsEntry)
            {
                throw new InvalidOperationException(
                    "A reply must follow an entry.");
            }

            return AddNode(entry, text);
        }

        #endregion

        #region Node Editing

        /// <summary>Sets node text.</summary>
        /// <param name="node">The node value.</param>
        /// <param name="text">The text value.</param>
        public void SetNodeText(
            DLGConvListNode node,
            string text)
        {
            RequireEditableNode(node);

            node.InternalText = text ?? string.Empty;

            NotifyNodeChanged(node);
        }

        /// <summary>Sets node speaker.</summary>
        /// <param name="node">The node value.</param>
        /// <param name="speaker">The speaker value.</param>
        public void SetNodeSpeaker(
            DLGConvListNode node,
            string speaker)
        {
            RequireEditableNode(node);

            node.Speaker = speaker ?? string.Empty;

            NotifyNodeChanged(node);
        }

        /// <summary>Sets node listener.</summary>
        /// <param name="node">The node value.</param>
        /// <param name="listener">The listener value.</param>
        public void SetNodeListener(
            DLGConvListNode node,
            string listener)
        {
            RequireEditableNode(node);

            node.Listener = listener ?? string.Empty;

            NotifyNodeChanged(node);
        }

        /// <summary>Sets node comment.</summary>
        /// <param name="node">The node value.</param>
        /// <param name="comment">The comment value.</param>
        public void SetNodeComment(
            DLGConvListNode node,
            string comment)
        {
            RequireEditableNode(node);

            node.Comment = comment ?? string.Empty;

            NotifyNodeChanged(node);
        }

        /// <summary>Sets node active script.</summary>
        /// <param name="node">The node value.</param>
        /// <param name="script">The script value.</param>
        /// <exception cref="InvalidOperationException">An explicit check fails: The root does not have a conditional script..</exception>
        public void SetNodeActiveScript(
            DLGConvListNode node,
            string script)
        {
            RequireMember(node);

            if (node == Root)
            {
                throw new InvalidOperationException(
                    "The root does not have a conditional script.");
            }

            node.ActiveScript = NormalizeResRef(script);

            NotifyNodeChanged(node);
        }

        /// <summary>Sets node action script.</summary>
        /// <param name="node">The node value.</param>
        /// <param name="script">The script value.</param>
        public void SetNodeActionScript(
            DLGConvListNode node,
            string script)
        {
            RequireEditableNode(node);

            node.Script = NormalizeResRef(script);

            NotifyNodeChanged(node);
        }

        /// <summary>Sets node voice over.</summary>
        /// <param name="node">The node value.</param>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        public void SetNodeVoiceOver(
            DLGConvListNode node,
            string resRef)
        {
            RequireEditableNode(node);

            node.VO_ResRef = NormalizeResRef(resRef);

            NotifyNodeChanged(node);
        }

        /// <summary>Sets node sound.</summary>
        /// <param name="node">The node value.</param>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        public void SetNodeSound(
            DLGConvListNode node,
            string resRef)
        {
            RequireEditableNode(node);

            node.Sound = NormalizeResRef(resRef);

            NotifyNodeChanged(node);
        }

        /// <summary>Sets node delay.</summary>
        /// <param name="node">The node value.</param>
        /// <param name="delay">The delay value.</param>
        public void SetNodeDelay(
            DLGConvListNode node,
            uint delay)
        {
            RequireEditableNode(node);

            node.Delay = delay;

            NotifyNodeChanged(node);
        }

        /// <summary>Sets node quest.</summary>
        /// <param name="node">The node value.</param>
        /// <param name="quest">The quest value.</param>
        /// <param name="questEntry">The quest entry value.</param>
        public void SetNodeQuest(
            DLGConvListNode node,
            string quest,
            uint questEntry)
        {
            RequireEditableNode(node);

            node.Quest = quest ?? string.Empty;
            node.QuestEntry = questEntry;

            NotifyNodeChanged(node);
        }

        /// <summary>Sets node plot.</summary>
        /// <param name="node">The node value.</param>
        /// <param name="plotIndex">The plot index value.</param>
        /// <param name="experiencePercentage">The experience percentage value.</param>
        public void SetNodePlot(
            DLGConvListNode node,
            int plotIndex,
            decimal experiencePercentage)
        {
            RequireEditableNode(node);

            node.PlotIndex = plotIndex;
            node.PlotXPPercentage = experiencePercentage;

            NotifyNodeChanged(node);
        }

        /// <summary>Performs the notify node changed operation.</summary>
        /// <param name="node">The node value.</param>
        public void NotifyNodeChanged(
            DLGConvListNode node)
        {
            RequireMember(node);

            RefreshNode(node);

            if (node.IsLink == 0)
                node.UpdateLinkedNodesText();

            RaiseChanged(
                DialogueEditorChangeType.NodeModified,
                node,
                "Dialogue node modified.",
                true);
        }

        #endregion

        #region Camera System

        /// <summary>Sets node camera.</summary>
        /// <param name="node">The node value.</param>
        /// <param name="cameraAngle">The camera angle value.</param>
        /// <param name="cameraID">The camera id value.</param>
        /// <param name="cameraVideoEffect">The camera video effect value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: cameraAngle.</exception>
        public void SetNodeCamera(
            DLGConvListNode node,
            int cameraAngle,
            int cameraID,
            int cameraVideoEffect)
        {
            RequireEditableNode(node);

            if (cameraAngle < 0)
                throw new ArgumentOutOfRangeException("cameraAngle");

            node.CameraAngle = cameraAngle;
            node.CameraID = cameraID;
            node.CamVidEffect = cameraVideoEffect;

            NotifyNodeChanged(node);
        }

        /// <summary>Sets node camera offsets.</summary>
        /// <param name="node">The node value.</param>
        /// <param name="cameraHeightOffset">The camera height offset value.</param>
        /// <param name="targetHeightOffset">The target height offset value.</param>
        public void SetNodeCameraOffsets(
            DLGConvListNode node,
            decimal cameraHeightOffset,
            decimal targetHeightOffset)
        {
            RequireEditableNode(node);

            node.CamHeightOffset = cameraHeightOffset;
            node.TarHeightOffset = targetHeightOffset;

            NotifyNodeChanged(node);
        }

        /// <summary>Sets node camera field of view.</summary>
        /// <param name="node">The node value.</param>
        /// <param name="fieldOfView">The field of view value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: fieldOfView.</exception>
        public void SetNodeCameraFieldOfView(
            DLGConvListNode node,
            decimal fieldOfView)
        {
            RequireEditableNode(node);

            if (fieldOfView < 0 || fieldOfView > 180)
            {
                throw new ArgumentOutOfRangeException(
                    "fieldOfView");
            }

            node.CamFieldOfView = fieldOfView;

            NotifyNodeChanged(node);
        }

        /// <summary>Evaluates the IsCameraVideoEffectEnabled predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="node">The node value.</param>
        /// <returns>The value of <c>node != Root &amp;&amp; node.IsLink == 0 &amp;&amp; node.CameraAngle == 6</c>.</returns>
        public bool IsCameraVideoEffectEnabled(
            DLGConvListNode node)
        {
            RequireMember(node);

            return node != Root &&
                   node.IsLink == 0 &&
                   node.CameraAngle == 6;
        }

        #endregion

        #region Fade System

        /// <summary>Sets node fade.</summary>
        /// <param name="node">The node value.</param>
        /// <param name="fadeType">The fade type value.</param>
        /// <param name="fadeDelay">The fade delay value.</param>
        /// <param name="fadeLength">The fade length value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: fadeType; fadeDelay; fadeLength.</exception>
        public void SetNodeFade(
            DLGConvListNode node,
            int fadeType,
            decimal fadeDelay,
            decimal fadeLength)
        {
            RequireEditableNode(node);

            if (fadeType < 0 || fadeType > byte.MaxValue)
                throw new ArgumentOutOfRangeException("fadeType");

            if (fadeDelay < 0)
                throw new ArgumentOutOfRangeException("fadeDelay");

            if (fadeLength < 0)
                throw new ArgumentOutOfRangeException("fadeLength");

            node.FadeType = fadeType;
            node.FadeDelay = fadeDelay;
            node.FadeLength = fadeLength;

            NotifyNodeChanged(node);
        }

        /// <summary>Sets node fade color.</summary>
        /// <param name="node">The node value.</param>
        /// <param name="red">The red value.</param>
        /// <param name="green">The green value.</param>
        /// <param name="blue">The blue value.</param>
        public void SetNodeFadeColor(
            DLGConvListNode node,
            byte red,
            byte green,
            byte blue)
        {
            RequireEditableNode(node);

            GFFType17 color = new GFFType17();

            color.f1 = red;
            color.f2 = green;
            color.f3 = blue;

            node.FadeColor = color;

            NotifyNodeChanged(node);
        }

        /// <summary>Evaluates the IsNodeFadeEnabled predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="node">The node value.</param>
        /// <returns>The value of <c>node != Root &amp;&amp; node.IsLink == 0 &amp;&amp; node.FadeType &gt; 0</c>.</returns>
        public bool IsNodeFadeEnabled(
            DLGConvListNode node)
        {
            RequireMember(node);

            return node != Root &&
                   node.IsLink == 0 &&
                   node.FadeType > 0;
        }

        #endregion

        #region Animation System

        /// <summary>Gets animation count.</summary>
        /// <param name="node">The node value.</param>
        /// <returns>The value of <c>node.Animlist == null ? 0 : node.Animlist.Count</c>.</returns>
        public int GetAnimationCount(
            DLGConvListNode node)
        {
            RequireMember(node);

            node = ResolveNode(node);

            return node.Animlist == null
                ? 0
                : node.Animlist.Count;
        }

        /// <summary>Adds animation.</summary>
        /// <param name="node">The node value.</param>
        /// <param name="participant">The participant value.</param>
        /// <param name="animation">The animation value.</param>
        public void AddAnimation(
            DLGConvListNode node,
            string participant,
            ushort animation)
        {
            RequireEditableNode(node);

            if (node.Animlist == null)
                node.Animlist = new ArrayList();

            node.Animlist.Add(
                new AnimListEntry(
                    participant ?? string.Empty,
                    animation));

            RaiseChanged(
                DialogueEditorChangeType.AnimationAdded,
                node,
                "Dialogue animation added.",
                true);
        }

        /// <summary>Gets animation.</summary>
        /// <param name="node">The node value.</param>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>(AnimListEntry)node.Animlist[index]</c>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: index.</exception>
        public AnimListEntry GetAnimation(
            DLGConvListNode node,
            int index)
        {
            RequireMember(node);

            node = ResolveNode(node);

            if (index < 0 ||
                index >= GetAnimationCount(node))
            {
                throw new ArgumentOutOfRangeException("index");
            }

            return (AnimListEntry)node.Animlist[index];
        }

        /// <summary>Removes animation.</summary>
        /// <param name="node">The node value.</param>
        /// <param name="index">The index value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: index.</exception>
        public void RemoveAnimation(
            DLGConvListNode node,
            int index)
        {
            RequireEditableNode(node);

            if (index < 0 ||
                index >= GetAnimationCount(node))
            {
                throw new ArgumentOutOfRangeException("index");
            }

            node.Animlist.RemoveAt(index);

            RaiseChanged(
                DialogueEditorChangeType.AnimationRemoved,
                node,
                "Dialogue animation removed.",
                true);
        }

        /// <summary>Clears animations.</summary>
        /// <param name="node">The node value.</param>
        public void ClearAnimations(
            DLGConvListNode node)
        {
            RequireEditableNode(node);

            if (node.Animlist != null)
                node.Animlist.Clear();

            NotifyNodeChanged(node);
        }

        #endregion

        #region Stunt System

        /// <summary>Reads stunt list.</summary>
        /// <param name="gff">The gff value.</param>
        /// <returns>The resulting <c>List&lt;DialogueStuntEntry&gt;</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static List<DialogueStuntEntry> ReadStuntList(
            clsGFF gff)
        {
            List<DialogueStuntEntry> result =
                new List<DialogueStuntEntry>();

            if (!gff.VerifyNodeExists("StuntList"))
                return result;

            int count = gff.GetListItemCount("StuntList");

            for (int i = 0; i < count; i++)
            {
                string path = "StuntList(" + i + ")";

                result.Add(
                    new DialogueStuntEntry(
                        Convert.ToString(
                            ReadValue(
                                gff,
                                path + ".Participant",
                                "")),
                        Convert.ToString(
                            ReadValue(
                                gff,
                                path + ".StuntModel",
                                ""))));
            }

            return result;
        }

        /// <summary>Adds stunt.</summary>
        /// <param name="participant">The participant value.</param>
        /// <param name="stuntModel">The stunt model value.</param>
        /// <returns>The value of <c>entry</c>.</returns>
        public DialogueStuntEntry AddStunt(
            string participant,
            string stuntModel)
        {
            ThrowIfDisposed();

            DialogueStuntEntry entry =
                new DialogueStuntEntry(
                    participant,
                    stuntModel);

            _stuntList.Add(entry);

            RaiseChanged(
                DialogueEditorChangeType.StuntAdded,
                Root,
                "Dialogue stunt added.",
                true);

            return entry;
        }

        /// <summary>Gets stunt.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>_stuntList[index]</c>.</returns>
        public DialogueStuntEntry GetStunt(int index)
        {
            ThrowIfDisposed();

            return _stuntList[index];
        }

        /// <summary>Removes stunt.</summary>
        /// <param name="index">The index value.</param>
        public void RemoveStunt(int index)
        {
            ThrowIfDisposed();

            _stuntList.RemoveAt(index);

            RaiseChanged(
                DialogueEditorChangeType.StuntRemoved,
                Root,
                "Dialogue stunt removed.",
                true);
        }

        /// <summary>Clears stunts.</summary>
        public void ClearStunts()
        {
            ThrowIfDisposed();

            _stuntList.Clear();

            NotifyRootSettingsChanged();
        }

        #endregion

        #region Link Management

        /// <summary>Resolves node.</summary>
        /// <param name="node">The node value.</param>
        /// <returns>The resulting <c>DLGConvListNode</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="InvalidDataException">An explicit check fails: The dialogue link has no valid target..</exception>
        public DLGConvListNode ResolveNode(
            DLGConvListNode node)
        {
            RequireMember(node);

            if (node.IsLink == 0)
                return node;

            if (node.LinkedToNode == null ||
                node.LinkedToNode.IsLink != 0 ||
                !ContainsNode(node.LinkedToNode))
            {
                throw new InvalidDataException(
                    "The dialogue link has no valid target.");
            }

            return node.LinkedToNode;
        }

        /// <summary>Creates link.</summary>
        /// <param name="parent">The parent value.</param>
        /// <param name="target">The target value.</param>
        /// <param name="activeScript">The active script value.</param>
        /// <returns>The value of <c>link</c>.</returns>
        /// <exception cref="InvalidOperationException">An explicit check fails: Starting-list links are not supported by this editor.; The link target has an incompatible node type..</exception>
        public DLGConvListNode CreateLink(
            DLGConvListNode parent,
            DLGConvListNode target,
            string activeScript)
        {
            RequireParent(parent);
            RequireEditableNode(target);

            if (parent == Root)
            {
                throw new InvalidOperationException(
                    "Starting-list links are not supported by this editor.");
            }

            if (parent.IsEntry == target.IsEntry)
            {
                throw new InvalidOperationException(
                    "The link target has an incompatible node type.");
            }

            DLGConvListNode link = CloneSingleNode(target);

            link.IsLink = byte.MaxValue;
            link.LinkedToNode = target;
            link.LinkedToIndex = target.LinkID;
            link.ActiveScript = NormalizeResRef(activeScript);

            link.Nodes.Clear();

            if (target.LinkedNodesList == null)
            {
                target.LinkedNodesList =
                    new List<DLGConvListNode>();
            }

            target.LinkedNodesList.Add(link);
            parent.Nodes.Add(link);

            RefreshNode(parent);
            RefreshNode(link);

            RaiseChanged(
                DialogueEditorChangeType.LinkCreated,
                link,
                "Dialogue link created.",
                true);

            return link;
        }

        /// <summary>Gets incoming links.</summary>
        /// <param name="target">The target value.</param>
        /// <returns>The resulting <c>List&lt;DLGConvListNode&gt;</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public List<DLGConvListNode> GetIncomingLinks(
            DLGConvListNode target)
        {
            RequireMember(target);

            return GetLinkNodes().FindAll(
                delegate(DLGConvListNode node)
                {
                    return node.LinkedToNode == target;
                });
        }

        #endregion

        #region Clipboard

        /// <summary>Copies node.</summary>
        /// <param name="node">The node value.</param>
        /// <exception cref="InvalidOperationException">An explicit check fails: The dialogue root cannot be copied..</exception>
        public void CopyNode(DLGConvListNode node)
        {
            RequireMember(node);

            if (node == Root)
            {
                throw new InvalidOperationException(
                    "The dialogue root cannot be copied.");
            }

            _clipboardNode = node;

            RaiseChanged(
                DialogueEditorChangeType.NodeCopied,
                node,
                "Dialogue node copied.",
                false);
        }

        /// <summary>Performs the paste node operation.</summary>
        /// <param name="parent">The parent value.</param>
        /// <returns>The resulting <c>DLGConvListNode</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public DLGConvListNode PasteNode(
            DLGConvListNode parent)
        {
            RequireParent(parent);
            RequireClipboard();

            if (_clipboardNode.IsLink != 0)
            {
                return CreateLink(
                    parent,
                    ResolveNode(_clipboardNode),
                    _clipboardNode.ActiveScript);
            }

            DLGConvListNode copy =
                CloneSingleNode(_clipboardNode);

            copy.IsEntry = parent == Root || parent.IsReply;

            if (copy.IsReply)
                copy.Speaker = string.Empty;

            parent.Nodes.Add(copy);

            RefreshNode(parent);
            RefreshNode(copy);

            RaiseChanged(
                DialogueEditorChangeType.NodePasted,
                copy,
                "Dialogue node pasted.",
                true);

            return copy;
        }

        /// <summary>Performs the paste as link operation.</summary>
        /// <param name="parent">The parent value.</param>
        /// <returns>The value of <c>CreateLink( parent, ResolveNode(_clipboardNode), _clipboardNode.ActiveScript)</c>.</returns>
        public DLGConvListNode PasteAsLink(
            DLGConvListNode parent)
        {
            RequireClipboard();

            return CreateLink(
                parent,
                ResolveNode(_clipboardNode),
                _clipboardNode.ActiveScript);
        }

        /// <summary>Clears clipboard.</summary>
        public void ClearClipboard()
        {
            ThrowIfDisposed();

            _clipboardNode = null;

            RaiseChanged(
                DialogueEditorChangeType.ClipboardCleared,
                null,
                "Dialogue clipboard cleared.",
                false);
        }

        /// <summary>Clones single node.</summary>
        /// <param name="source">The source value.</param>
        /// <returns>The value of <c>copy</c>.</returns>
        private static DLGConvListNode CloneSingleNode(
            DLGConvListNode source)
        {
            DLGConvListNode copy = source.Copy();

            copy.Nodes.Clear();

            copy.LinkedNodesList =
                new List<DLGConvListNode>();

            copy.LinkedToNode = null;
            copy.LinkedToIndex = -1;
            copy.LinkID = -1;
            copy.LinkDesc = string.Empty;
            copy.NodeOriginalPath = string.Empty;
            copy.IsLink = 0;
            copy.HasOutgoingDialogue = false;

            if (source.FadeColor != null)
            {
                copy.FadeColor = new GFFType17();

                copy.FadeColor.f1 = source.FadeColor.f1;
                copy.FadeColor.f2 = source.FadeColor.f2;
                copy.FadeColor.f3 = source.FadeColor.f3;
            }

            if (source.Animlist != null)
            {
                copy.Animlist = new ArrayList();

                foreach (AnimListEntry animation in source.Animlist)
                {
                    copy.Animlist.Add(
                        new AnimListEntry(
                            animation.Participant,
                            animation.Animation));
                }
            }

            copy.Text = copy.NodeDesc;

            return copy;
        }

        #endregion

        #region Node Removal

        /// <summary>Removes node.</summary>
        /// <param name="node">The node value.</param>
        /// <exception cref="InvalidOperationException">An explicit check fails: The dialogue root cannot be removed.; The subtree has incoming dialogue links..</exception>
        public void RemoveNode(
            DLGConvListNode node)
        {
            RequireMember(node);

            if (node == Root)
            {
                throw new InvalidOperationException(
                    "The dialogue root cannot be removed.");
            }

            HashSet<DLGConvListNode> removed =
                new HashSet<DLGConvListNode>();

            Stack<DLGConvListNode> pending =
                new Stack<DLGConvListNode>();

            pending.Push(node);

            while (pending.Count > 0)
            {
                DLGConvListNode current = pending.Pop();

                if (!removed.Add(current))
                    continue;

                foreach (DLGConvListNode child in current.Nodes)
                    pending.Push(child);
            }

            foreach (DLGConvListNode link in GetLinkNodes())
            {
                if (!removed.Contains(link) &&
                    removed.Contains(link.LinkedToNode))
                {
                    throw new InvalidOperationException(
                        "The subtree has incoming dialogue links.");
                }
            }

            DLGConvListNode parent = GetParent(node);

            foreach (DLGConvListNode removedNode in removed)
            {
                if (removedNode.IsLink != 0 &&
                    removedNode.LinkedToNode != null &&
                    removedNode.LinkedToNode.LinkedNodesList != null)
                {
                    removedNode.LinkedToNode.LinkedNodesList.Remove(
                        removedNode);
                }
            }

            parent.Nodes.Remove(node);

            if (removed.Contains(_selectedNode))
                SelectNode(parent);

            if (removed.Contains(_clipboardNode))
                _clipboardNode = null;

            RefreshNode(parent);

            RaiseChanged(
                DialogueEditorChangeType.NodeRemoved,
                node,
                "Dialogue node removed.",
                true);
        }

        #endregion

        #region Node Ordering

        /// <summary>Moves node up.</summary>
        /// <param name="node">The node value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool MoveNodeUp(
            DLGConvListNode node)
        {
            int index = GetSiblingIndex(node);

            if (index <= 0)
                return false;

            return MoveNode(node, index - 1);
        }

        /// <summary>Moves node down.</summary>
        /// <param name="node">The node value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool MoveNodeDown(
            DLGConvListNode node)
        {
            DLGConvListNode parent = GetParent(node);

            if (parent == null)
                return false;

            int index = parent.Nodes.IndexOf(node);

            if (index >= parent.Nodes.Count - 1)
                return false;

            return MoveNode(node, index + 1);
        }

        /// <summary>Moves node.</summary>
        /// <param name="node">The node value.</param>
        /// <param name="newIndex">The new index value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool MoveNode(
            DLGConvListNode node,
            int newIndex)
        {
            DLGConvListNode parent = GetParent(node);

            if (parent == null)
                return false;

            if (newIndex < 0 ||
                newIndex >= parent.Nodes.Count)
            {
                return false;
            }

            int oldIndex = parent.Nodes.IndexOf(node);

            if (oldIndex == newIndex)
                return false;

            parent.Nodes.RemoveAt(oldIndex);
            parent.Nodes.Insert(newIndex, node);

            RaiseChanged(
                DialogueEditorChangeType.NodeMoved,
                node,
                "Dialogue node moved.",
                true);

            return true;
        }

        #endregion

        #region Dialogue Sound System

        /// <summary>Configures sound player.</summary>
        /// <param name="gameDirectory">The root directory of the selected game installation.</param>
        /// <param name="useOverrideFiles">The use override files value.</param>
        public void ConfigureSoundPlayer(
            string gameDirectory,
            bool useOverrideFiles)
        {
            ThrowIfDisposed();

            ReleaseSoundPlayer();

            _soundPlayer =
                new clsDialogueSoundPlayer(
                    gameDirectory,
                    KotorVersionIndex,
                    useOverrideFiles);
        }

        /// <summary>Gets whether the dialogue sound playing condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsDialogueSoundPlaying
        {
            get
            {
                return _soundPlayer != null &&
                       _soundPlayer.IsPlaying;
            }
        }

        /// <summary>Performs the play voice over operation.</summary>
        /// <param name="node">The node value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool PlayVoiceOver(
            DLGConvListNode node)
        {
            RequireMember(node);

            if (node == Root)
                return false;

            node = ResolveNode(node);

            RequireSoundPlayer();

            return _soundPlayer.PlayVoiceOver(
                node.VO_ResRef);
        }

        /// <summary>Performs the play node sound operation.</summary>
        /// <param name="node">The node value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool PlayNodeSound(
            DLGConvListNode node)
        {
            RequireMember(node);

            if (node == Root)
                return false;

            node = ResolveNode(node);

            RequireSoundPlayer();

            return _soundPlayer.PlayNodeSound(
                node.Sound);
        }

        /// <summary>Stops dialogue sound.</summary>
        public void StopDialogueSound()
        {
            ThrowIfDisposed();

            if (_soundPlayer != null)
                _soundPlayer.StopDialogueSound();
        }

        /// <summary>Performs the require sound player operation.</summary>
        /// <exception cref="InvalidOperationException">An explicit check fails: The dialogue sound player has not been configured..</exception>
        private void RequireSoundPlayer()
        {
            if (_soundPlayer == null)
            {
                throw new InvalidOperationException(
                    "The dialogue sound player has not been configured.");
            }
        }

        /// <summary>Releases sound player.</summary>
        private void ReleaseSoundPlayer()
        {
            if (_soundPlayer == null)
                return;

            clsDialogueSoundPlayer player = _soundPlayer;

            _soundPlayer = null;

            player.Dispose();
        }

        #endregion

        #region Node Capabilities

        /// <summary>Gets node capabilities.</summary>
        /// <param name="node">The node value.</param>
        /// <returns>The value of <c>result</c>.</returns>
        public DialogueNodeCapabilities GetNodeCapabilities(
            DLGConvListNode node)
        {
            RequireMember(node);

            DialogueNodeCapabilities result =
                new DialogueNodeCapabilities();

            bool root = node == Root;
            bool link = node.IsLink != 0;
            bool editable = !root && !link;

            result.IsRoot = root;
            result.IsLink = link;
            result.IsEntry = !root && node.IsEntry;
            result.IsReply = !root && node.IsReply;

            result.CanAddChild = !link;
            result.CanCopy = !root;

            bool hasIncomingLinks = false;

            if (!root)
            {
                HashSet<DLGConvListNode> subtree =
                    new HashSet<DLGConvListNode>();

                Stack<DLGConvListNode> pending =
                    new Stack<DLGConvListNode>();

                pending.Push(node);

                while (pending.Count > 0)
                {
                    DLGConvListNode current = pending.Pop();

                    if (!subtree.Add(current))
                        continue;

                    foreach (DLGConvListNode child in current.Nodes)
                        pending.Push(child);
                }

                foreach (DLGConvListNode reference in GetLinkNodes())
                {
                    if (!subtree.Contains(reference) &&
                        subtree.Contains(reference.LinkedToNode))
                    {
                        hasIncomingLinks = true;
                        break;
                    }
                }
            }

            result.CanDelete = !root && !hasIncomingLinks;

            result.CanCut = false;

            result.CanPaste =
                !link &&
                HasClipboardNode &&
                _clipboardNode.IsLink == 0;

            result.CanPasteTree = false;

            if (!root && !link && HasClipboardNode)
            {
                DLGConvListNode target =
                    _clipboardNode.IsLink == 0
                        ? _clipboardNode
                        : _clipboardNode.LinkedToNode;

                result.CanPasteAsLink =
                    target != null &&
                    target.IsLink == 0 &&
                    ContainsNode(target) &&
                    node.IsEntry != target.IsEntry;
            }

            DLGConvListNode parent = GetParent(node);

            if (parent != null)
            {
                int index = parent.Nodes.IndexOf(node);

                result.CanMoveUp = index > 0;

                result.CanMoveDown =
                    index < parent.Nodes.Count - 1;
            }

            result.CanEditText = editable;
            result.CanEditCondition = !root;
            result.CanEditActions = editable;
            result.CanEditAnimation = editable;
            result.CanEditSound = editable;
            result.CanEditCamera = editable;
            result.CanEditComment = editable;
            result.CanEditPlot = editable;
            result.CanEditQuest = editable;
            result.CanEditFade = editable;

            DLGConvListNode soundNode = link
                ? node.LinkedToNode
                : node;

            result.CanPlayVoiceOver =
                !root &&
                soundNode != null &&
                !IsDialogueSoundPlaying &&
                !string.IsNullOrWhiteSpace(soundNode.VO_ResRef);

            result.CanPlayNodeSound =
                !root &&
                soundNode != null &&
                !IsDialogueSoundPlaying &&
                !string.IsNullOrWhiteSpace(soundNode.Sound);

            return result;
        }

        #endregion

        #region Search

        /// <summary>Finds nodes.</summary>
        /// <param name="text">The text value.</param>
        /// <param name="caseSensitive">The case sensitive value.</param>
        /// <returns>The resulting <c>List&lt;DLGConvListNode&gt;</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: Search text cannot be empty..</exception>
        public List<DLGConvListNode> FindNodes(
            string text,
            bool caseSensitive)
        {
            ThrowIfDisposed();

            if (string.IsNullOrEmpty(text))
            {
                throw new ArgumentException(
                    "Search text cannot be empty.",
                    "text");
            }

            StringComparison comparison = caseSensitive
                ? StringComparison.Ordinal
                : StringComparison.OrdinalIgnoreCase;

            return GetAllNodes().FindAll(
                delegate(DLGConvListNode node)
                {
                    string value = node.InternalText ?? string.Empty;

                    return value.IndexOf(text, comparison) >= 0;
                });
        }

        /// <summary>Finds nodes by speaker.</summary>
        /// <param name="speaker">The speaker value.</param>
        /// <returns>The resulting <c>List&lt;DLGConvListNode&gt;</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public List<DLGConvListNode> FindNodesBySpeaker(
            string speaker)
        {
            ThrowIfDisposed();

            return GetEntryNodes().FindAll(
                delegate(DLGConvListNode node)
                {
                    return string.Equals(
                        node.Speaker ?? string.Empty,
                        speaker ?? string.Empty,
                        StringComparison.OrdinalIgnoreCase);
                });
        }

        #endregion

        #region Validation

        /// <summary>Validates dialogue.</summary>
        /// <returns>The value of <c>errors</c>.</returns>
        public List<string> ValidateDialogue()
        {
            ThrowIfDisposed();

            List<string> errors = new List<string>();

            List<DLGConvListNode> nodes = GetAllNodes();

            HashSet<DLGConvListNode> members =
                new HashSet<DLGConvListNode>(nodes);

            foreach (DLGConvListNode node in nodes)
            {
                DLGConvListNode parent = GetParent(node);

                bool expectedEntry =
                    parent == Root || parent.IsReply;

                if (node.IsEntry != expectedEntry ||
                    node.IsEntry == node.IsReply)
                {
                    errors.Add(
                        "Invalid entry/reply order: " +
                        node.NodeDesc);
                }

                if (node.IsLink != 0)
                {
                    if (parent == Root)
                        errors.Add("Invalid starting-list link.");

                    if (node.Nodes.Count > 0)
                        errors.Add("A link contains child nodes.");

                    if (node.LinkedToNode == null ||
                        !members.Contains(node.LinkedToNode))
                    {
                        errors.Add("Unresolved dialogue link.");
                    }
                    else
                    {
                        if (node.LinkedToNode.IsLink != 0)
                            errors.Add("A link targets another link.");

                        if (node.IsEntry != node.LinkedToNode.IsEntry)
                            errors.Add("Incompatible link target.");
                    }
                }
            }

            foreach (DialogueStuntEntry stunt in _stuntList)
            {
                if (!stunt.IsValid)
                {
                    errors.Add(
                        "Invalid stunt entry: " +
                        stunt.ToString());
                }
            }

            return errors;
        }

        /// <summary>Evaluates the IsValidDialogue predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <returns>The value of <c>ValidateDialogue().Count == 0</c>.</returns>
        public bool IsValidDialogue()
        {
            return ValidateDialogue().Count == 0;
        }

        /// <summary>Validates or throw.</summary>
        /// <exception cref="InvalidDataException">An explicit validation or operation check in this member fails.</exception>
        public void ValidateOrThrow()
        {
            List<string> errors = ValidateDialogue();

            if (errors.Count > 0)
            {
                throw new InvalidDataException(
                    string.Join(
                        Environment.NewLine,
                        errors.ToArray()));
            }
        }

        #endregion

        #region Diagnostics

        /// <summary>Gets dialogue status.</summary>
        /// <returns>The value of <c>builder.ToString()</c>.</returns>
        public string GetDialogueStatus()
        {
            ThrowIfDisposed();

            StringBuilder builder = new StringBuilder();

            builder.AppendLine("Dialogue: " + Filename);
            builder.AppendLine("Entries: " + EntryCount);
            builder.AppendLine("Replies: " + ReplyCount);
            builder.AppendLine("Links: " + LinkCount);
            builder.AppendLine("Nodes: " + NodeCount);
            builder.AppendLine("Stunts: " + StuntCount);
            builder.AppendLine("Modified: " + IsModified);

            return builder.ToString();
        }

        /// <summary>Gets conversation text.</summary>
        /// <returns>The value of <c>builder.ToString()</c>.</returns>
        /// <exception cref="InvalidDataException">An explicit check fails: Repeated dialogue tree node..</exception>
        public string GetConversationText()
        {
            ThrowIfDisposed();

            StringBuilder builder = new StringBuilder();

            Stack<DLGConvListNode> nodes =
                new Stack<DLGConvListNode>();

            Stack<int> depths = new Stack<int>();

            for (int i = Root.Nodes.Count - 1; i >= 0; i--)
            {
                nodes.Push(Root.Nodes[i]);
                depths.Push(0);
            }

            HashSet<DLGConvListNode> visited =
                new HashSet<DLGConvListNode>();

            while (nodes.Count > 0)
            {
                DLGConvListNode node = nodes.Pop();
                int depth = depths.Pop();

                if (!visited.Add(node))
                {
                    throw new InvalidDataException(
                        "Repeated dialogue tree node.");
                }

                builder.Append(' ', depth * 4);
                builder.AppendLine(node.NodeDesc);

                for (int i = node.Nodes.Count - 1; i >= 0; i--)
                {
                    nodes.Push(node.Nodes[i]);
                    depths.Push(depth + 1);
                }
            }

            return builder.ToString();
        }

        #endregion

        #region Internal Helpers

        /// <summary>Performs the require member operation.</summary>
        /// <param name="node">The node value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: node.</exception>
        /// <exception cref="InvalidOperationException">An explicit check fails: The node does not belong to this dialogue..</exception>
        private void RequireMember(
            DLGConvListNode node)
        {
            ThrowIfDisposed();

            if (node == null)
                throw new ArgumentNullException("node");

            if (!ContainsNode(node))
            {
                throw new InvalidOperationException(
                    "The node does not belong to this dialogue.");
            }
        }

        /// <summary>Performs the require parent operation.</summary>
        /// <param name="node">The node value.</param>
        /// <exception cref="InvalidOperationException">An explicit check fails: A link cannot contain child nodes..</exception>
        private void RequireParent(
            DLGConvListNode node)
        {
            RequireMember(node);

            if (node.IsLink != 0)
            {
                throw new InvalidOperationException(
                    "A link cannot contain child nodes.");
            }
        }

        /// <summary>Performs the require editable node operation.</summary>
        /// <param name="node">The node value.</param>
        /// <exception cref="InvalidOperationException">An explicit check fails: The specified node cannot be edited directly..</exception>
        private void RequireEditableNode(
            DLGConvListNode node)
        {
            RequireMember(node);

            if (node == Root || node.IsLink != 0)
            {
                throw new InvalidOperationException(
                    "The specified node cannot be edited directly.");
            }
        }

        /// <summary>Performs the require clipboard operation.</summary>
        /// <exception cref="InvalidOperationException">An explicit check fails: The dialogue clipboard is empty..</exception>
        private void RequireClipboard()
        {
            ThrowIfDisposed();

            if (_clipboardNode == null)
            {
                throw new InvalidOperationException(
                    "The dialogue clipboard is empty.");
            }

            RequireMember(_clipboardNode);
        }

        /// <summary>Refreshes node.</summary>
        /// <param name="node">The node value.</param>
        private void RefreshNode(
            DLGConvListNode node)
        {
            if (node == null || node == Root)
                return;

            node.HasOutgoingDialogue =
                node.IsLink == 0 &&
                node.Nodes.Count > 0;

            node.Text = node.NodeDesc;
        }

        /// <summary>Normalizes res ref.</summary>
        /// <param name="value">The value value.</param>
        /// <returns>The value of <c>result</c>.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: Resource references cannot exceed 16 characters..</exception>
        private static string NormalizeResRef(
            string value)
        {
            string result = value == null
                ? string.Empty
                : value.Trim();

            if (result.Length > 16)
            {
                throw new ArgumentException(
                    "Resource references cannot exceed 16 characters.",
                    "value");
            }

            return result;
        }

        /// <summary>Validates game index.</summary>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: kotorVersionIndex.</exception>
        private static void ValidateGameIndex(
            int kotorVersionIndex)
        {
            if (kotorVersionIndex != 0 &&
                kotorVersionIndex != 1)
            {
                throw new ArgumentOutOfRangeException(
                    "kotorVersionIndex");
            }
        }

        /// <summary>Performs the raise changed operation.</summary>
        /// <param name="changeType">The change type value.</param>
        /// <param name="node">The node value.</param>
        /// <param name="message">The message value.</param>
        /// <param name="modified">The modified value.</param>
        private void RaiseChanged(
            DialogueEditorChangeType changeType,
            DLGConvListNode node,
            string message,
            bool modified)
        {
            if (modified)
                _modified = true;

            EventHandler<DialogueEditorEventArgs> handler =
                DialogueChanged;

            if (handler != null)
            {
                handler(
                    this,
                    new DialogueEditorEventArgs(
                        changeType,
                        node,
                        message));
            }
        }

        /// <summary>Performs the throw if disposed operation.</summary>
        /// <exception cref="ObjectDisposedException">An explicit check fails: clsDialogueEditor.</exception>
        private void ThrowIfDisposed()
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(
                    "clsDialogueEditor");
            }
        }

        #endregion

        #region Resource Management

        /// <summary>Releases this object's resources and updates its disposed state.</summary>
        public void Dispose()
        {
            if (_disposed)
                return;

            _disposed = true;

            try
            {
                ReleaseSoundPlayer();
            }
            finally
            {
                if (_dialogue != null)
                {
                    _dialogue.Dispose();
                    _dialogue = null;
                }

                _selectedNode = null;
                _clipboardNode = null;

                _stuntList.Clear();

                DialogueChanged = null;
                SelectionChanged = null;
            }
        }

        #endregion

        #region Dialogue Serialization System

        /// <summary>Creates serializer.</summary>
        /// <param name="dialogue">The dialogue value.</param>
        /// <returns>The resulting <c>clsDialogueSerializer</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: dialogue.</exception>
        public clsDialogueSerializer CreateSerializer(
            clsDLG dialogue)
        {
            if (dialogue == null)
                throw new ArgumentNullException("dialogue");

            return new clsDialogueSerializer(dialogue);
        }

        /// <summary>Serializes dialogue.</summary>
        /// <param name="dialogue">The dialogue value.</param>
        /// <returns>The value of <c>serializer.Serialize()</c>.</returns>
        public byte[] SerializeDialogue(clsDLG dialogue)
        {
            clsDialogueSerializer serializer =
                CreateSerializer(dialogue);

            return serializer.Serialize();
        }

        /// <summary>Serializes dialogue.</summary>
        /// <param name="dialogue">The dialogue value.</param>
        /// <param name="includeLegacyMetadata">The include legacy metadata value.</param>
        /// <returns>The value of <c>serializer.Serialize()</c>.</returns>
        public byte[] SerializeDialogue(
            clsDLG dialogue,
            bool includeLegacyMetadata)
        {
            clsDialogueSerializer serializer =
                CreateSerializer(dialogue);

            serializer.IncludeLegacyMetadata =
                includeLegacyMetadata;

            return serializer.Serialize();
        }

        /// <summary>Builds dialogue resource.</summary>
        /// <param name="dialogue">The dialogue value.</param>
        /// <returns>The value of <c>serializer.BuildResource()</c>.</returns>
        public clsGFF BuildDialogueResource(
            clsDLG dialogue)
        {
            clsDialogueSerializer serializer =
                CreateSerializer(dialogue);

            return serializer.BuildResource();
        }

        /// <summary>Saves dialogue.</summary>
        /// <param name="dialogue">The dialogue value.</param>
        /// <param name="filePath">The file-system path used by this operation.</param>
        public void SaveDialogue(
            clsDLG dialogue,
            string filePath)
        {
            clsDialogueSerializer serializer =
                CreateSerializer(dialogue);

            serializer.Save(filePath);
        }

        /// <summary>Saves dialogue.</summary>
        /// <param name="dialogue">The dialogue value.</param>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="includeLegacyMetadata">The include legacy metadata value.</param>
        public void SaveDialogue(
            clsDLG dialogue,
            string filePath,
            bool includeLegacyMetadata)
        {
            clsDialogueSerializer serializer =
                CreateSerializer(dialogue);

            serializer.IncludeLegacyMetadata =
                includeLegacyMetadata;

            serializer.Save(filePath);
        }

        /// <summary>Saves dialogue as.</summary>
        /// <param name="dialogue">The dialogue value.</param>
        /// <param name="filePath">The file-system path used by this operation.</param>
        public void SaveDialogueAs(
            clsDLG dialogue,
            string filePath)
        {
            SaveDialogue(
                dialogue,
                filePath);
        }

        /// <summary>Writes dialogue.</summary>
        /// <param name="dialogue">The dialogue value.</param>
        /// <param name="output">The output used for I/O. Ownership and final position are not yet documented for this overload.</param>
        public void WriteDialogue(
            clsDLG dialogue,
            Stream output)
        {
            clsDialogueSerializer serializer =
                CreateSerializer(dialogue);

            serializer.Write(output);
        }

        /// <summary>Evaluates the IsDialogueSerializable predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="dialogue">The dialogue value.</param>
        /// <returns>The value of <c>serializer.IsValid()</c>.</returns>
        public bool IsDialogueSerializable(
            clsDLG dialogue)
        {
            clsDialogueSerializer serializer =
                CreateSerializer(dialogue);

            return serializer.IsValid();
        }

        /// <summary>Gets dialogue serialization errors.</summary>
        /// <param name="dialogue">The dialogue value.</param>
        /// <returns>The value of <c>serializer.GetValidationErrors()</c>.</returns>
        public string[] GetDialogueSerializationErrors(
            clsDLG dialogue)
        {
            clsDialogueSerializer serializer =
                CreateSerializer(dialogue);

            return serializer.GetValidationErrors();
        }

        /// <summary>Validates dialogue serialization.</summary>
        /// <param name="dialogue">The dialogue value.</param>
        public void ValidateDialogueSerialization(
            clsDLG dialogue)
        {
            clsDialogueSerializer serializer =
                CreateSerializer(dialogue);

            serializer.Validate();
        }

        /// <summary>Gets dialogue serialization information.</summary>
        /// <param name="dialogue">The dialogue value.</param>
        /// <returns>The value of <c>serializer.GetInformation()</c>.</returns>
        public string GetDialogueSerializationInformation(
            clsDLG dialogue)
        {
            clsDialogueSerializer serializer =
                CreateSerializer(dialogue);

            return serializer.GetInformation();
        }

        #endregion
    }
}
