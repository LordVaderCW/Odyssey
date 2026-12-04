using System;
using System.IO;
using System.Text;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;

using Odyssey.Classes.Global.Shared;
using Odyssey.Classes.Systems.FileFormats;
using Odyssey.Classes.Systems.SoundSystem.Playback;
using Odyssey.Classes.Systems.Editor.Dialogue;

namespace Odyssey.Classes.Systems.Dialogue
{
    public sealed class clsDialogueEditor : IDisposable
    {
        #region Fields

        private clsDLG _dialogue;

        private DLGConvListNode _selectedNode;
        private DLGConvListNode _clipboardNode;

        private readonly List<DialogueStuntEntry> _stuntList =
            new List<DialogueStuntEntry>();

        private clsDialogueSoundPlayer _soundPlayer;

        private bool _disposed;
        private bool _modified;

        private string _editingFilePath;
        private string _filename;

        private int _kotorVersionIndex;

        #endregion

        #region Events

        public event EventHandler<DialogueEditorEventArgs>
            DialogueChanged;

        public event EventHandler<DialogueEditorEventArgs>
            SelectionChanged;

        #endregion

        #region Constructors

        public clsDialogueEditor(int kotorVersionIndex)
        {
            RootSettings = new DialogueRootSettings();

            SetupForNewDialog(kotorVersionIndex);
        }

        public clsDialogueEditor(
            string editingPath,
            int kotorVersionIndex)
        {
            RootSettings = new DialogueRootSettings();

            OpenFile(editingPath, kotorVersionIndex);
        }

        public clsDialogueEditor(
            byte[] bytes,
            string filename,
            int kotorVersionIndex)
        {
            RootSettings = new DialogueRootSettings();

            Load(bytes, filename, kotorVersionIndex);
        }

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

        public clsDLG Dialogue
        {
            get
            {
                ThrowIfDisposed();
                return _dialogue;
            }
        }

        public clsGFF GFF
        {
            get { return Dialogue.dlgGff; }
        }

        public DLGConvListNode Root
        {
            get { return Dialogue.Root; }
        }

        public DialogueRootSettings RootSettings
        {
            get;
            private set;
        }

        public DLGConvListNode SelectedNode
        {
            get
            {
                ThrowIfDisposed();
                return _selectedNode;
            }
        }

        public bool HasSelection
        {
            get { return SelectedNode != null; }
        }

        public bool HasClipboardNode
        {
            get { return _clipboardNode != null; }
        }

        public bool IsModified
        {
            get { return _modified; }
        }

        public bool IsDisposed
        {
            get { return _disposed; }
        }

        public int KotorVersionIndex
        {
            get { return _kotorVersionIndex; }
        }

        public string Filename
        {
            get { return _filename; }
        }

        public string EditingFilePath
        {
            get { return _editingFilePath; }
        }

        public ReadOnlyCollection<DialogueStuntEntry> StuntList
        {
            get
            {
                ThrowIfDisposed();
                return _stuntList.AsReadOnly();
            }
        }

        public int StuntCount
        {
            get { return _stuntList.Count; }
        }

        public int NodeCount
        {
            get { return GetAllNodes().Count; }
        }

        public int EntryCount
        {
            get { return GetEntryNodes().Count; }
        }

        public int ReplyCount
        {
            get { return GetReplyNodes().Count; }
        }

        public int LinkCount
        {
            get { return GetLinkNodes().Count; }
        }

        #endregion

        #region Dialogue Loading

        public void SetupForNewDialog()
        {
            SetupForNewDialog(_kotorVersionIndex);
        }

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

        public void SetRootSettings(
            DialogueRootSettings settings)
        {
            ThrowIfDisposed();

            if (settings == null)
                throw new ArgumentNullException("settings");

            RootSettings = settings.Clone();

            NotifyRootSettingsChanged();
        }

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

        public void SelectRoot()
        {
            SelectNode(Root);
        }

        public void ClearSelection()
        {
            SelectNode(null);
        }

        #endregion

        #region Node Enumeration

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

        public List<DLGConvListNode> GetEntryNodes()
        {
            return GetAllNodes().FindAll(
                delegate(DLGConvListNode node)
                {
                    return node.IsEntry && node.IsLink == 0;
                });
        }

        public List<DLGConvListNode> GetReplyNodes()
        {
            return GetAllNodes().FindAll(
                delegate(DLGConvListNode node)
                {
                    return node.IsReply && node.IsLink == 0;
                });
        }

        public List<DLGConvListNode> GetLinkNodes()
        {
            return GetAllNodes().FindAll(
                delegate(DLGConvListNode node)
                {
                    return node.IsLink != 0;
                });
        }

        public bool ContainsNode(DLGConvListNode node)
        {
            if (node == null)
                return false;

            return node == Root ||
                   GetAllNodes().Contains(node);
        }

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

        public DLGConvListNode AddStartingEntry(
            string text)
        {
            return AddNode(Root, text);
        }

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

        public void SetNodeText(
            DLGConvListNode node,
            string text)
        {
            RequireEditableNode(node);

            node.InternalText = text ?? string.Empty;

            NotifyNodeChanged(node);
        }

        public void SetNodeSpeaker(
            DLGConvListNode node,
            string speaker)
        {
            RequireEditableNode(node);

            node.Speaker = speaker ?? string.Empty;

            NotifyNodeChanged(node);
        }

        public void SetNodeListener(
            DLGConvListNode node,
            string listener)
        {
            RequireEditableNode(node);

            node.Listener = listener ?? string.Empty;

            NotifyNodeChanged(node);
        }

        public void SetNodeComment(
            DLGConvListNode node,
            string comment)
        {
            RequireEditableNode(node);

            node.Comment = comment ?? string.Empty;

            NotifyNodeChanged(node);
        }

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

        public void SetNodeActionScript(
            DLGConvListNode node,
            string script)
        {
            RequireEditableNode(node);

            node.Script = NormalizeResRef(script);

            NotifyNodeChanged(node);
        }

        public void SetNodeVoiceOver(
            DLGConvListNode node,
            string resRef)
        {
            RequireEditableNode(node);

            node.VO_ResRef = NormalizeResRef(resRef);

            NotifyNodeChanged(node);
        }

        public void SetNodeSound(
            DLGConvListNode node,
            string resRef)
        {
            RequireEditableNode(node);

            node.Sound = NormalizeResRef(resRef);

            NotifyNodeChanged(node);
        }

        public void SetNodeDelay(
            DLGConvListNode node,
            uint delay)
        {
            RequireEditableNode(node);

            node.Delay = delay;

            NotifyNodeChanged(node);
        }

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

        public int GetAnimationCount(
            DLGConvListNode node)
        {
            RequireMember(node);

            node = ResolveNode(node);

            return node.Animlist == null
                ? 0
                : node.Animlist.Count;
        }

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

        public DialogueStuntEntry GetStunt(int index)
        {
            ThrowIfDisposed();

            return _stuntList[index];
        }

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

        public void ClearStunts()
        {
            ThrowIfDisposed();

            _stuntList.Clear();

            NotifyRootSettingsChanged();
        }

        #endregion

        #region Link Management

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

        public DLGConvListNode PasteAsLink(
            DLGConvListNode parent)
        {
            RequireClipboard();

            return CreateLink(
                parent,
                ResolveNode(_clipboardNode),
                _clipboardNode.ActiveScript);
        }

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

        public bool MoveNodeUp(
            DLGConvListNode node)
        {
            int index = GetSiblingIndex(node);

            if (index <= 0)
                return false;

            return MoveNode(node, index - 1);
        }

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

        public bool IsDialogueSoundPlaying
        {
            get
            {
                return _soundPlayer != null &&
                       _soundPlayer.IsPlaying;
            }
        }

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

        public void StopDialogueSound()
        {
            ThrowIfDisposed();

            if (_soundPlayer != null)
                _soundPlayer.StopDialogueSound();
        }

        private void RequireSoundPlayer()
        {
            if (_soundPlayer == null)
            {
                throw new InvalidOperationException(
                    "The dialogue sound player has not been configured.");
            }
        }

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

        public bool IsValidDialogue()
        {
            return ValidateDialogue().Count == 0;
        }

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

        public clsDialogueSerializer CreateSerializer(
            clsDLG dialogue)
        {
            if (dialogue == null)
                throw new ArgumentNullException("dialogue");

            return new clsDialogueSerializer(dialogue);
        }

        public byte[] SerializeDialogue(clsDLG dialogue)
        {
            clsDialogueSerializer serializer =
                CreateSerializer(dialogue);

            return serializer.Serialize();
        }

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

        public clsGFF BuildDialogueResource(
            clsDLG dialogue)
        {
            clsDialogueSerializer serializer =
                CreateSerializer(dialogue);

            return serializer.BuildResource();
        }

        public void SaveDialogue(
            clsDLG dialogue,
            string filePath)
        {
            clsDialogueSerializer serializer =
                CreateSerializer(dialogue);

            serializer.Save(filePath);
        }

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

        public void SaveDialogueAs(
            clsDLG dialogue,
            string filePath)
        {
            SaveDialogue(
                dialogue,
                filePath);
        }

        public void WriteDialogue(
            clsDLG dialogue,
            Stream output)
        {
            clsDialogueSerializer serializer =
                CreateSerializer(dialogue);

            serializer.Write(output);
        }

        public bool IsDialogueSerializable(
            clsDLG dialogue)
        {
            clsDialogueSerializer serializer =
                CreateSerializer(dialogue);

            return serializer.IsValid();
        }

        public string[] GetDialogueSerializationErrors(
            clsDLG dialogue)
        {
            clsDialogueSerializer serializer =
                CreateSerializer(dialogue);

            return serializer.GetValidationErrors();
        }

        public void ValidateDialogueSerialization(
            clsDLG dialogue)
        {
            clsDialogueSerializer serializer =
                CreateSerializer(dialogue);

            serializer.Validate();
        }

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