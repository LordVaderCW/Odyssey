using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Odyssey.Classes.Systems.FileFormats;
using Odyssey.Classes.Global.Settings;
using Odyssey.Classes.Global.Shared;
using Odyssey.Classes.Systems.Editor.Dialogue;

namespace Odyssey.Classes.Systems.Dialogue
{
    public class clsDLG : IDisposable
    {
        #region Fields

        public clsGFF dlgGff;

        public Options CurrentSettings;

        private clsDialogTlk dialogTlk;

        private bool ownsDialogTlk;

        private bool disposed;

        private readonly int kotorVersionIndex;

        #endregion

        #region Properties

        public DLGConvListNode Root
        {
            get;
            private set;
        }

        public List<DLGConvListNode> StartingList
        {
            get
            {
                return Root.Nodes;
            }
        }

        public List<DLGConvListNode> EntryNodeList
        {
            get;
            private set;
        }

        public List<DLGConvListNode> ReplyNodeList
        {
            get;
            private set;
        }

        public int KotorVersionIndex
        {
            get
            {
                return kotorVersionIndex;
            }
        }

        public clsGFF GFF
        {
            get
            {
                EnsureNotDisposed();

                return dlgGff;
            }
        }

        public clsDialogTlk DialogTlk
        {
            get
            {
                EnsureNotDisposed();

                return dialogTlk;
            }
        }

        public bool HasTalkTable
        {
            get
            {
                return dialogTlk != null;
            }
        }

        public bool IsDisposed
        {
            get
            {
                return disposed;
            }
        }

        public int StartingNodeCount
        {
            get
            {
                return StartingList.Count;
            }
        }

        public int EntryNodeCount
        {
            get
            {
                return EntryNodeList.Count;
            }
        }

        public int ReplyNodeCount
        {
            get
            {
                return ReplyNodeList.Count;
            }
        }

        public int DialogueNodeCount
        {
            get
            {
                return EntryNodeCount + ReplyNodeCount;
            }
        }

        public bool HasDialogue
        {
            get
            {
                return StartingNodeCount > 0;
            }
        }

        public string FilePath
        {
            get;
            private set;
        }

        #endregion

        #region Constructors

        public clsDLG(int KotorVerIndex)
            : this(KotorVerIndex, true)
        {
        }

        public clsDLG(
            int KotorVerIndex,
            bool loadConfiguredTalkTable)
        {
            if (KotorVerIndex < 0 ||
                KotorVerIndex > 1)
            {
                throw new ArgumentOutOfRangeException(
                    "KotorVerIndex");
            }

            kotorVersionIndex = KotorVerIndex;

            dlgGff = new clsGFF(KotorVerIndex);

            CreateDialogueRoot();

            ResetTree();

            if (loadConfiguredTalkTable)
                LoadConfiguredTalkTable();
        }

        public clsDLG(
            int KotorVerIndex,
            clsDialogTlk talkTable)
            : this(KotorVerIndex, false)
        {
            SetTalkTable(talkTable, false);
        }

        public clsDLG(
            byte[] bytes,
            int KotorVerIndex)
            : this(KotorVerIndex)
        {
            try
            {
                Load(bytes);
            }
            catch
            {
                Dispose();
                throw;
            }
        }

        public clsDLG(
            byte[] bytes,
            int KotorVerIndex,
            clsDialogTlk talkTable)
            : this(KotorVerIndex, talkTable)
        {
            try
            {
                Load(bytes);
            }
            catch
            {
                Dispose();
                throw;
            }
        }

        public clsDLG(
            byte[] bytes,
            int KotorVerIndex,
            bool loadConfiguredTalkTable)
            : this(
                KotorVerIndex,
                loadConfiguredTalkTable)
        {
            try
            {
                Load(bytes);
            }
            catch
            {
                Dispose();
                throw;
            }
        }

        public clsDLG(
            FileStream fs,
            int KotorVerIndex)
            : this(
                ReadStream(fs),
                KotorVerIndex)
        {
        }

        public clsDLG(
            Stream stream,
            int KotorVerIndex,
            clsDialogTlk talkTable)
            : this(
                ReadStream(stream),
                KotorVerIndex,
                talkTable)
        {
        }

        public clsDLG(
            string filepath,
            int KotorVerIndex)
            : this(
                File.ReadAllBytes(filepath),
                KotorVerIndex)
        {
            FilePath = Path.GetFullPath(filepath);
        }

        public clsDLG(
            string filepath,
            int KotorVerIndex,
            clsDialogTlk talkTable)
            : this(
                File.ReadAllBytes(filepath),
                KotorVerIndex,
                talkTable)
        {
            FilePath = Path.GetFullPath(filepath);
        }

        #endregion

        #region Talk Table Management

        private void LoadConfiguredTalkTable()
        {
            CurrentSettings = UserSettings.GetSettings();

            if (CurrentSettings == null)
                throw new InvalidOperationException(
                    "Settings could not be loaded.");

            string path =
                CurrentSettings.KotorLocation(
                    kotorVersionIndex);

            if (string.IsNullOrEmpty(path))
                throw new InvalidOperationException(
                    "Game location is not configured.");

            string talkTablePath =
                Path.Combine(path, "dialog.tlk");

            SetTalkTable(
                new clsDialogTlk(
                    talkTablePath,
                    false),
                true);
        }

        public void SetTalkTable(
            clsDialogTlk talkTable,
            bool takeOwnership = false)
        {
            EnsureNotDisposed();

            if (!object.ReferenceEquals(
                dialogTlk,
                talkTable))
            {
                ReleaseTalkTable();
            }

            dialogTlk = talkTable;

            ownsDialogTlk =
                talkTable != null && takeOwnership;

            if (dlgGff != null)
                dlgGff.DialogTlk = talkTable;
        }

        private void ReleaseTalkTable()
        {
            if (dialogTlk != null && ownsDialogTlk)
                dialogTlk.Close();

            dialogTlk = null;

            ownsDialogTlk = false;
        }

        #endregion

        #region Dialogue Creation System

        private void CreateDialogueRoot()
        {
            dlgGff.CreateList("", "EntryList");
            dlgGff.CreateList("", "ReplyList");
            dlgGff.CreateList("", "StartingList");
            dlgGff.CreateList("", "StuntList");
        }

        private void ResetTree()
        {
            Root = new DLGConvListNode("Root");

            Root.IsReply = true;

            EntryNodeList =
                new List<DLGConvListNode>();

            ReplyNodeList =
                new List<DLGConvListNode>();
        }

        public void Clear()
        {
            EnsureNotDisposed();

            dlgGff = new clsGFF(kotorVersionIndex);

            dlgGff.DialogTlk = dialogTlk;

            CreateDialogueRoot();

            ResetTree();

            FilePath = null;
        }

        public DLGConvListNode CreateEntry(
            string text,
            string speaker = "")
        {
            EnsureNotDisposed();

            return DLGConvListNode.CreateEntry(
                text,
                speaker);
        }

        public DLGConvListNode CreateReply(
            string text)
        {
            EnsureNotDisposed();

            return DLGConvListNode.CreateReply(text);
        }

        public DLGConvListNode CreateLink(
            DLGConvListNode target,
            string activeScript = "")
        {
            EnsureNotDisposed();

            return DLGConvListNode.CreateLink(
                target,
                activeScript);
        }

        public DLGConvListNode AddStartingEntry(
            string text,
            string speaker = "")
        {
            DLGConvListNode node =
                CreateEntry(text, speaker);

            AddStartingNode(node);

            return node;
        }

        public void AddStartingNode(
            DLGConvListNode node)
        {
            EnsureNotDisposed();

            if (node == null)
                throw new ArgumentNullException("node");

            if (!node.IsEntry)
                throw new InvalidOperationException(
                    "A starting dialogue node must be an entry.");

            Root.AddChild(node);

            RebuildLinks();
        }

        public DLGConvListNode AddEntry(
            DLGConvListNode parent,
            string text,
            string speaker = "")
        {
            DLGConvListNode node =
                CreateEntry(text, speaker);

            AddChildNode(parent, node);

            return node;
        }

        public DLGConvListNode AddReply(
            DLGConvListNode parent,
            string text)
        {
            DLGConvListNode node =
                CreateReply(text);

            AddChildNode(parent, node);

            return node;
        }

        public void AddChildNode(
            DLGConvListNode parent,
            DLGConvListNode child)
        {
            EnsureNotDisposed();

            if (parent == null)
                throw new ArgumentNullException("parent");

            if (child == null)
                throw new ArgumentNullException("child");

            parent.AddChild(child);

            RebuildLinks();
        }

        public DLGConvListNode AddLinkedNode(
            DLGConvListNode parent,
            DLGConvListNode target,
            string activeScript = "")
        {
            DLGConvListNode link =
                CreateLink(target, activeScript);

            AddChildNode(parent, link);

            return link;
        }

        public bool RemoveNode(
            DLGConvListNode parent,
            DLGConvListNode node)
        {
            EnsureNotDisposed();

            if (parent == null)
                throw new ArgumentNullException("parent");

            bool removed = parent.RemoveChild(node);

            if (removed)
                RebuildLinks();

            return removed;
        }

        #endregion

        #region Loading System

        private static byte[] ReadStream(Stream stream)
        {
            if (stream == null)
                throw new ArgumentNullException("stream");

            if (!stream.CanRead)
                throw new ArgumentException(
                    "The stream must be readable.",
                    "stream");

            using (MemoryStream buffer =
                new MemoryStream())
            {
                stream.CopyTo(buffer);

                return buffer.ToArray();
            }
        }

        public void Load(byte[] bytes)
        {
            EnsureNotDisposed();

            if (bytes == null)
                throw new ArgumentNullException("bytes");

            clsGFF loadedGff = new clsGFF(
                bytes,
                kotorVersionIndex,
                true);

            if (!string.Equals(
                loadedGff.FileType,
                "DLG",
                StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidDataException(
                    "The resource is not a DLG file.");
            }

            loadedGff.DialogTlk = dialogTlk;

            clsGFF previousGff = dlgGff;

            DLGConvListNode previousRoot = Root;

            List<DLGConvListNode> previousEntries =
                EntryNodeList;

            List<DLGConvListNode> previousReplies =
                ReplyNodeList;

            try
            {
                dlgGff = loadedGff;

                LoadAndProcess();

                FilePath = null;
            }
            catch
            {
                dlgGff = previousGff;

                Root = previousRoot;

                EntryNodeList = previousEntries;
                ReplyNodeList = previousReplies;

                throw;
            }
        }

        public void Load(string filepath)
        {
            Load(File.ReadAllBytes(filepath));

            FilePath = Path.GetFullPath(filepath);
        }

        public void Load(Stream stream)
        {
            Load(ReadStream(stream));
        }

        public void LoadAndProcess()
        {
            EnsureNotDisposed();

            ResetTree();

            dlgGff.GetRequiredList("EntryList");
            dlgGff.GetRequiredList("ReplyList");
            dlgGff.GetRequiredList("StartingList");

            int count =
                dlgGff.GetListItemCount("StartingList");

            for (int i = 0; i < count; i++)
            {
                string path =
                    "StartingList(" + i + ")";

                int index =
                    ReadIndex(path, "EntryList");

                DLGConvListNode node =
                    ReadNode(
                        path,
                        "EntryList",
                        index,
                        true,
                        false);

                Root.Nodes.Add(node);

                BuildChildren(
                    "EntryList(" + index + ")",
                    node,
                    new HashSet<string>());
            }

            Root.HasOutgoingDialogue =
                Root.Nodes.Count > 0;

            RebuildLinks();
        }

        private int ReadIndex(
            string path,
            string targetList)
        {
            object value =
                dlgGff.GetNodeValue(path + ".Index");

            if (value == null)
                throw new InvalidDataException(
                    "Missing dialogue index: " + path);

            int index = Convert.ToInt32(value);

            if (index < 0 ||
                index >= dlgGff.GetListItemCount(targetList))
            {
                throw new InvalidDataException(
                    "Invalid dialogue index: " + path);
            }

            return index;
        }

        #endregion

        #region Dialogue Tree Construction

        public void BuildTV(
            string listItemPath,
            DLGConvListNode dlgNode)
        {
            EnsureNotDisposed();

            if (dlgNode == null)
                throw new ArgumentNullException("dlgNode");

            dlgNode.Nodes.Clear();

            BuildChildren(
                listItemPath,
                dlgNode,
                new HashSet<string>());

            RebuildLinks();
        }

        private void BuildChildren(
            string path,
            DLGConvListNode parent,
            HashSet<string> ancestors)
        {
            if (!ancestors.Add(path))
                throw new InvalidDataException(
                    "Unmarked dialogue cycle: " + path);

            try
            {
                bool entry = path.StartsWith(
                    "EntryList(",
                    StringComparison.Ordinal);

                string childList = entry
                    ? "RepliesList"
                    : "EntriesList";

                string targetList = entry
                    ? "ReplyList"
                    : "EntryList";

                string listPath =
                    path + "." + childList;

                int count =
                    dlgGff.GetListItemCount(listPath);

                for (int i = 0; i < count; i++)
                {
                    string childPath =
                        listPath + "(" + i + ")";

                    int index =
                        ReadIndex(childPath, targetList);

                    bool link =
                        Convert.ToInt32(
                            dlgGff.GetNodeValue(
                                childPath + ".IsChild")) != 0;

                    DLGConvListNode node =
                        ReadNode(
                            childPath,
                            targetList,
                            index,
                            false,
                            link);

                    parent.Nodes.Add(node);

                    if (!link)
                    {
                        BuildChildren(
                            targetList + "(" + index + ")",
                            node,
                            ancestors);
                    }
                }

                parent.HasOutgoingDialogue =
                    parent.Nodes.Count > 0;
            }
            finally
            {
                ancestors.Remove(path);
            }
        }

        private DLGConvListNode ReadNode(
            string edgePath,
            string targetList,
            int index,
            bool starting,
            bool link)
        {
            string targetPath =
                targetList + "(" + index + ")";

            DLGConvListNode node =
                new DLGConvListNode();

            node.IsEntry = targetList == "EntryList";

            node.LinkID = index;

            node.IsLink = (byte)(link ? 1 : 0);

            node.LinkedToIndex = link ? index : -1;

            node.LinkDesc =
                (starting
                    ? "S"
                    : node.IsEntry
                        ? "E"
                        : "R") + index;

            if (link)
                node.LinkDesc += " (L)";

            GFF_Struct targetStructure =
                dlgGff.GetStruct(targetPath);

            GFF_Struct edgeStructure =
                dlgGff.GetStruct(edgePath);

            node.SetOriginalNodeState(
                index,
                dlgGff.GetStructureIndex(targetStructure),
                dlgGff.GetStructureIndex(edgeStructure),
                edgePath);

            node.ActiveScript =
                GetStringValue(edgePath + ".Active");

            GFFExoLocString loc =
                dlgGff.GetLocalizedString(
                    targetPath + ".Text");

            node.InternalText = ResolveText(loc);

            node.OriginalResolvedText =
                node.InternalText;

            if (loc != null)
            {
                node.OriginalStringRef = loc.StringRef;

                if (loc.subStringArr != null &&
                    loc.subStringArr.Length > 0)
                {
                    GFFExoLocSubString sub =
                        loc.subStringArr[0]
                            as GFFExoLocSubString;

                    if (sub != null)
                        node.OriginalLanguageID = sub.StringID;
                }
            }

            node.Comment =
                GetStringValue(targetPath + ".Comment");

            node.Delay =
                GetUInt32Value(targetPath + ".Delay");

            node.Quest =
                GetStringValue(targetPath + ".Quest");

            node.QuestEntry =
                GetUInt32Value(targetPath + ".QuestEntry");

            node.Sound =
                GetStringValue(targetPath + ".Sound");

            node.Script =
                GetStringValue(targetPath + ".Script");

            node.Speaker =
                GetStringValue(targetPath + ".Speaker");

            node.VO_ResRef =
                GetStringValue(targetPath + ".VO_ResRef");

            node.SoundExists =
                GetInt32Value(targetPath + ".SoundExists");

            node.PlotIndex =
                GetInt32Value(
                    targetPath + ".PlotIndex",
                    -1);

            node.PlotXPPercentage =
                GetDecimalValue(
                    targetPath + ".PlotXPPercentage");

            node.Listener =
                GetStringValue(targetPath + ".Listener");

            node.WaitFlags =
                GetInt32Value(targetPath + ".WaitFlags");

            node.CameraAngle =
                GetInt32Value(targetPath + ".CameraAngle");

            node.CameraID =
                GetInt32Value(targetPath + ".CameraID");

            node.CamVidEffect =
                GetInt32Value(
                    targetPath + ".CamVidEffect",
                    -1);

            node.FadeType =
                GetInt32Value(targetPath + ".FadeType");

            node.FadeDelay =
                GetDecimalValue(targetPath + ".FadeDelay");

            node.FadeLength =
                GetDecimalValue(targetPath + ".FadeLength");

            node.TarHeightOffset =
                GetDecimalValue(
                    targetPath + ".TarHeightOffset");

            node.CamHeightOffset =
                GetDecimalValue(
                    targetPath + ".CamHeightOffset");

            node.CamFieldOfView =
                GetDecimalValue(
                    targetPath + ".CamFieldOfView");

            GFFType17 color =
                dlgGff.GetNodeValue(
                    targetPath + ".FadeColor")
                    as GFFType17;

            if (color != null)
            {
                node.FadeColor = new GFFType17(
                    color.f1,
                    color.f2,
                    color.f3);
            }

            ReadAnimations(node, targetPath);

            node.HasOutgoingDialogue =
                dlgGff.GetListItemCount(
                    targetPath +
                    (node.IsEntry
                        ? ".RepliesList"
                        : ".EntriesList")) > 0;

            return node;
        }

        private void ReadAnimations(
            DLGConvListNode node,
            string targetPath)
        {
            string listPath =
                targetPath + ".AnimList";

            int count =
                dlgGff.GetListItemCount(listPath);

            node.Animlist = new ArrayList();

            for (int i = 0; i < count; i++)
            {
                string path =
                    listPath + "(" + i + ")";

                AnimListEntry entry =
                    new AnimListEntry();

                entry.Participant =
                    GetStringValue(
                        path + ".Participant");

                entry.Animation =
                    GetInt32Value(
                        path + ".Animation");

                node.Animlist.Add(entry);
            }
        }

        private string ResolveText(GFFExoLocString loc)
        {
            if (loc == null)
                return string.Empty;

            if (loc.StringRef != -1 &&
                dialogTlk != null)
            {
                return dialogTlk.GetString(
                    loc.StringRef) ?? string.Empty;
            }

            if (loc.subStringArr != null &&
                loc.subStringArr.Length > 0)
            {
                GFFExoLocSubString sub =
                    loc.subStringArr[0]
                        as GFFExoLocSubString;

                if (sub != null)
                    return sub.value ?? string.Empty;
            }

            return string.Empty;
        }

        #endregion

        #region Link Management System

        public void RebuildLinks()
        {
            EnsureNotDisposed();

            EntryNodeList.Clear();
            ReplyNodeList.Clear();

            List<DLGConvListNode> links =
                new List<DLGConvListNode>();

            CollectNodes(
                Root,
                links,
                new HashSet<DLGConvListNode>());

            foreach (DLGConvListNode link in links)
            {
                List<DLGConvListNode> list =
                    link.IsEntry
                        ? EntryNodeList
                        : ReplyNodeList;

                DLGConvListNode target =
                    link.LinkedToNode;

                if (target == null ||
                    !list.Contains(target))
                {
                    target = list.Find(
                        delegate(DLGConvListNode node)
                        {
                            return node.LinkID >= 0 &&
                                node.LinkID ==
                                    link.LinkedToIndex;
                        });
                }

                link.LinkedToNode = target;

                if (target != null)
                {
                    if (!target.LinkedNodesList.Contains(link))
                        target.LinkedNodesList.Add(link);

                    link.RefreshLinkedNode();
                }
            }
        }

        private void CollectNodes(
            DLGConvListNode parent,
            List<DLGConvListNode> links,
            HashSet<DLGConvListNode> visited)
        {
            foreach (DLGConvListNode node in parent.Nodes)
            {
                if (node == null)
                    throw new InvalidDataException(
                        "The dialogue contains an empty node.");

                if (!visited.Add(node))
                    throw new InvalidDataException(
                        "A dialogue node is present more than once. " +
                        "Use a linked node instead.");

                if (node.LinkedNodesList == null)
                {
                    node.LinkedNodesList =
                        new List<DLGConvListNode>();
                }
                else
                {
                    node.LinkedNodesList.Clear();
                }

                if (node.IsLinkedDialogueNode)
                {
                    links.Add(node);
                }
                else
                {
                    node.LinkedToNode = null;

                    if (node.IsEntry)
                        EntryNodeList.Add(node);
                    else
                        ReplyNodeList.Add(node);

                    CollectNodes(
                        node,
                        links,
                        visited);
                }
            }
        }

        public DLGConvListNode GetEntryNode(int index)
        {
            EnsureNotDisposed();

            return EntryNodeList.Find(
                delegate(DLGConvListNode node)
                {
                    return node.LinkID == index;
                });
        }

        public DLGConvListNode GetReplyNode(int index)
        {
            EnsureNotDisposed();

            return ReplyNodeList.Find(
                delegate(DLGConvListNode node)
                {
                    return node.LinkID == index;
                });
        }

        public List<DLGConvListNode> GetUnresolvedLinks()
        {
            EnsureNotDisposed();

            List<DLGConvListNode> result =
                new List<DLGConvListNode>();

            CollectUnresolvedLinks(
                Root,
                result,
                new HashSet<DLGConvListNode>());

            return result;
        }

        private void CollectUnresolvedLinks(
            DLGConvListNode parent,
            List<DLGConvListNode> result,
            HashSet<DLGConvListNode> visited)
        {
            foreach (DLGConvListNode node in parent.Nodes)
            {
                if (!visited.Add(node))
                    continue;

                if (node.IsLinkedDialogueNode &&
                    node.LinkedToNode == null)
                {
                    result.Add(node);
                }

                CollectUnresolvedLinks(
                    node,
                    result,
                    visited);
            }
        }

        #endregion

        #region Dialogue Validation System

        public void ValidateDialogue()
        {
            EnsureNotDisposed();

            RebuildLinks();

            HashSet<DLGConvListNode> visited =
                new HashSet<DLGConvListNode>();

            foreach (DLGConvListNode node in StartingList)
            {
                if (!node.IsEntry)
                    throw new InvalidDataException(
                        "A starting node must be an entry.");

                ValidateNode(node, visited);
            }
        }

        private void ValidateNode(
            DLGConvListNode node,
            HashSet<DLGConvListNode> visited)
        {
            if (node == null)
                throw new InvalidDataException(
                    "The dialogue contains an empty node.");

            if (!visited.Add(node))
                throw new InvalidDataException(
                    "A repeated dialogue node must use a link.");

            if (!node.IsEntry && !node.IsReply)
                throw new InvalidDataException(
                    "The dialogue node has no valid type.");

            if (node.IsLinkedDialogueNode)
            {
                if (node.Nodes.Count > 0)
                    throw new InvalidDataException(
                        "Linked nodes cannot own children.");

                if (node.LinkedToNode != null)
                {
                    if (node.LinkedToNode.IsEntry != node.IsEntry)
                        throw new InvalidDataException(
                            "The link targets the wrong node type.");
                }
                else
                {
                    string listName =
                        node.IsEntry
                            ? "EntryList"
                            : "ReplyList";

                    if (node.LinkedToIndex < 0 ||
                        node.LinkedToIndex >=
                            dlgGff.GetListItemCount(listName))
                    {
                        throw new InvalidDataException(
                            "The dialogue contains an invalid link.");
                    }
                }

                return;
            }

            if (node.Animlist != null)
            {
                foreach (object value in node.Animlist)
                {
                    AnimListEntry animation =
                        value as AnimListEntry;

                    if (animation == null)
                        throw new InvalidDataException(
                            "Invalid dialogue animation entry.");

                    if (animation.Animation < 0 ||
                        animation.Animation > ushort.MaxValue)
                    {
                        throw new InvalidDataException(
                            "Invalid dialogue animation number.");
                    }
                }
            }

            foreach (DLGConvListNode child in node.Nodes)
            {
                if (child == null)
                    throw new InvalidDataException(
                        "The dialogue contains an empty child.");

                if (child.IsEntry == node.IsEntry)
                    throw new InvalidDataException(
                        "Entry and reply nodes must alternate.");

                ValidateNode(child, visited);
            }
        }

        #endregion

        #region Dialogue Serialization Context

        private sealed class SerializationContext
        {
            public clsGFF GFF;

            public GFFList Entries;
            public GFFList Replies;
            public GFFList Starting;

            public Dictionary<DLGConvListNode, int> NodeIndices =
                new Dictionary<DLGConvListNode, int>();

            public Dictionary<string, DLGConvListNode> OriginalNodes =
                new Dictionary<string, DLGConvListNode>(
                    StringComparer.Ordinal);

            public HashSet<string> SerializedNodes =
                new HashSet<string>(StringComparer.Ordinal);

            public HashSet<int> UsedEdgeStructures =
                new HashSet<int>();
        }

        private SerializationContext CreateSerializationContext()
        {
            SerializationContext context =
                new SerializationContext();

            // Work on an independent GFF instance.
            // The source remains unchanged if saving fails.
            context.GFF = dlgGff.Clone("DLG");

            context.Entries =
                context.GFF.GetOrCreateList(
                    "",
                    "EntryList");

            context.Replies =
                context.GFF.GetOrCreateList(
                    "",
                    "ReplyList");

            context.Starting =
                context.GFF.GetOrCreateList(
                    "",
                    "StartingList");

            context.GFF.GetOrCreateList(
                "",
                "StuntList");

            return context;
        }

        #endregion

        #region GFF Serialization System

        #region GFF Resource Construction System

        public clsGFF BuildGFF()
        {
            return BuildGFF(false);
        }

        public clsGFF BuildGFF(bool includeLegacyMetadata)
        {
            clsDialogueSerializer serializer =
                new clsDialogueSerializer(this);

            serializer.IncludeLegacyMetadata =
                includeLegacyMetadata;

            clsGFF resource = serializer.BuildResource();

            if (includeLegacyMetadata)
            {
                resource.AddKTInfoToGFF();
            }

            return resource;
        }

        #endregion

        private void RegisterDialogueNode(
            SerializationContext context,
            DLGConvListNode node)
        {
            if (context.NodeIndices.ContainsKey(node))
                return;

            GFFList list = node.IsEntry
                ? context.Entries
                : context.Replies;

            int index;

            if (node.HasOriginalNode)
            {
                if (node.OriginalIsEntry != node.IsEntry)
                    throw new InvalidDataException(
                        "An existing entry cannot be converted " +
                        "directly into a reply or vice versa.");

                index = node.OriginalNodeIndex;

                if (index < 0 ||
                    index >= list.structIndices.Count)
                {
                    throw new InvalidDataException(
                        "The original dialogue index is invalid.");
                }

                string key =
                    GetNodeKey(node.IsEntry, index);

                DLGConvListNode existing;

                if (context.OriginalNodes.TryGetValue(
                    key,
                    out existing))
                {
                    throw new InvalidDataException(
                        "Multiple primary nodes reference " +
                        "the same original dialogue structure. " +
                        "Convert repeated occurrences into links.");
                }

                context.OriginalNodes.Add(key, node);
            }
            else
            {
                GFF_Struct structure =
                    new GFF_Struct(0, 0);

                index = context.GFF.AddListElement(
                    list,
                    structure);
            }

            context.NodeIndices.Add(node, index);
        }

        private static string GetNodeKey(
            bool entry,
            int index)
        {
            return (entry ? "E:" : "R:") + index;
        }

        private void SerializeDialogueNode(
            SerializationContext context,
            DLGConvListNode node)
        {
            int index = context.NodeIndices[node];

            string key = GetNodeKey(
                node.IsEntry,
                index);

            if (!context.SerializedNodes.Add(key))
                return;

            GFFList list = node.IsEntry
                ? context.Entries
                : context.Replies;

            GFF_Struct structure =
                context.GFF.GetListStructure(
                    list,
                    index);

            WriteDialogueText(
                context.GFF,
                structure,
                node);

            WriteNodeField(
                context.GFF,
                structure,
                "Comment",
                GFFField.GFF_CExoString,
                node.Comment ?? string.Empty,
                true);

            WriteNodeField(
                context.GFF,
                structure,
                "Delay",
                GFFField.GFF_dword,
                node.Delay,
                true);

            WriteNodeField(
                context.GFF,
                structure,
                "Quest",
                GFFField.GFF_CExoString,
                node.Quest ?? string.Empty,
                true);

            WriteNodeField(
                context.GFF,
                structure,
                "QuestEntry",
                GFFField.GFF_dword,
                node.QuestEntry,
                true);

            WriteNodeField(
                context.GFF,
                structure,
                "Sound",
                GFFField.GFF_CResRef,
                node.Sound ?? string.Empty,
                true);

            WriteNodeField(
                context.GFF,
                structure,
                "Script",
                GFFField.GFF_CResRef,
                node.Script ?? string.Empty,
                true);

            WriteNodeField(
                context.GFF,
                structure,
                "VO_ResRef",
                GFFField.GFF_CResRef,
                node.VO_ResRef ?? string.Empty,
                true);

            if (node.IsEntry)
            {
                WriteNodeField(
                    context.GFF,
                    structure,
                    "Speaker",
                    GFFField.GFF_CExoString,
                    node.Speaker ?? string.Empty,
                    true);
            }

            WriteNodeField(
                context.GFF,
                structure,
                "Listener",
                GFFField.GFF_CExoString,
                node.Listener ?? string.Empty,
                true);

            WriteNodeField(
                context.GFF,
                structure,
                "SoundExists",
                GFFField.GFF_byte,
                node.SoundExists,
                true);

            WriteNodeField(
                context.GFF,
                structure,
                "PlotIndex",
                GFFField.GFF_int,
                node.PlotIndex,
                true);

            WriteNodeField(
                context.GFF,
                structure,
                "PlotXPPercentage",
                GFFField.GFF_float,
                node.PlotXPPercentage,
                true);

            WriteNodeField(
                context.GFF,
                structure,
                "WaitFlags",
                GFFField.GFF_dword,
                node.WaitFlags,
                true);

            WriteNodeField(
                context.GFF,
                structure,
                "CameraAngle",
                GFFField.GFF_dword,
                node.CameraAngle,
                true);

            WriteNodeField(
                context.GFF,
                structure,
                "CameraID",
                GFFField.GFF_int,
                node.CameraID,
                true);

            WriteNodeField(
                context.GFF,
                structure,
                "CamVidEffect",
                GFFField.GFF_int,
                node.CamVidEffect,
                true);

            WriteNodeField(
                context.GFF,
                structure,
                "FadeType",
                GFFField.GFF_byte,
                node.FadeType,
                true);

            WriteNodeField(
                context.GFF,
                structure,
                "FadeDelay",
                GFFField.GFF_float,
                node.FadeDelay,
                true);

            WriteNodeField(
                context.GFF,
                structure,
                "FadeLength",
                GFFField.GFF_float,
                node.FadeLength,
                true);

            WriteNodeField(
                context.GFF,
                structure,
                "TarHeightOffset",
                GFFField.GFF_float,
                node.TarHeightOffset,
                false);

            WriteNodeField(
                context.GFF,
                structure,
                "CamHeightOffset",
                GFFField.GFF_float,
                node.CamHeightOffset,
                false);

            WriteNodeField(
                context.GFF,
                structure,
                "CamFieldOfView",
                GFFField.GFF_float,
                node.CamFieldOfView,
                false);

            if (node.FadeColor != null)
            {
                WriteNodeField(
                    context.GFF,
                    structure,
                    "FadeColor",
                    GFFField.GFF_Type17,
                    new GFFType17(
                        node.FadeColor.f1,
                        node.FadeColor.f2,
                        node.FadeColor.f3),
                    true);
            }

            SerializeAnimations(
                context,
                structure,
                node);

            string outgoingListName =
                node.IsEntry
                    ? "RepliesList"
                    : "EntriesList";

            GFFList outgoing =
                GetOrCreateStructureList(
                    context.GFF,
                    structure,
                    outgoingListName);

            context.GFF.ClearListElements(outgoing);

            foreach (DLGConvListNode child in node.Nodes)
            {
                SerializeDialogueEdge(
                    context,
                    outgoing,
                    child,
                    false);
            }
        }

        #endregion

        #region Dialogue Edge Serialization

        private void SerializeDialogueEdge(
            SerializationContext context,
            GFFList destination,
            DLGConvListNode node,
            bool starting)
        {
            int targetIndex =
                ResolveSerializedNodeIndex(
                    context,
                    node);

            GFF_Struct edge = null;

            if (node.HasOriginalEdgeStructure &&
                node.OriginalEdgeStructureIndex <
                    context.GFF.StructureCount &&
                context.UsedEdgeStructures.Add(
                    node.OriginalEdgeStructureIndex))
            {
                edge = context.GFF.GetStructureAt(
                    node.OriginalEdgeStructureIndex);
            }

            if (edge == null)
                edge = new GFF_Struct(0, 0);

            WriteNodeField(
                context.GFF,
                edge,
                "Index",
                GFFField.GFF_dword,
                checked((uint)targetIndex),
                true);

            WriteNodeField(
                context.GFF,
                edge,
                "Active",
                GFFField.GFF_CResRef,
                node.ActiveScript ?? string.Empty,
                true);

            if (!starting)
            {
                WriteNodeField(
                    context.GFF,
                    edge,
                    "IsChild",
                    GFFField.GFF_byte,
                    node.IsLinkedDialogueNode
                        ? (byte)1
                        : (byte)0,
                    true);
            }

            context.GFF.AddListElement(
                destination,
                edge);
        }

        private int ResolveSerializedNodeIndex(
            SerializationContext context,
            DLGConvListNode node)
        {
            int index;

            if (!node.IsLinkedDialogueNode)
            {
                if (!context.NodeIndices.TryGetValue(
                    node,
                    out index))
                {
                    throw new InvalidDataException(
                        "The dialogue node was not registered.");
                }

                return index;
            }

            if (node.LinkedToNode != null &&
                context.NodeIndices.TryGetValue(
                    node.LinkedToNode,
                    out index))
            {
                return index;
            }

            GFFList targetList = node.IsEntry
                ? context.Entries
                : context.Replies;

            index = node.LinkedToIndex;

            if (index < 0 ||
                index >= targetList.structIndices.Count)
            {
                throw new InvalidDataException(
                    "Unable to resolve a dialogue link.");
            }

            return index;
        }

        #endregion

        #region Localized Text Serialization

        private void WriteDialogueText(
            clsGFF gff,
            GFF_Struct structure,
            DLGConvListNode node)
        {
            GFF_Field field =
                gff.FindStructureField(
                    structure,
                    "Text");

            GFFExoLocString loc;

            if (field == null)
            {
                loc = new GFFExoLocString();

                loc.StringRef = -1;
                loc.StringCount = 0;
                loc.size = 8;
                loc.subStringArr = new object[0];

                gff.AddFieldToStructure(
                    structure,
                    "Text",
                    GFFField.GFF_CExoLocString,
                    loc);
            }
            else
            {
                loc = field.value as GFFExoLocString;

                if (loc == null)
                    throw new InvalidDataException(
                        "Invalid dialogue localized string.");
            }

            // Preserve the original TLK reference and all
            // localized substrings if the text is unchanged.
            if (node.HasOriginalNode &&
                !node.HasModifiedDialogueText &&
                node.OriginalStringRef == loc.StringRef)
            {
                return;
            }

            if (node.HasOriginalNode &&
                !node.HasModifiedDialogueText &&
                node.OriginalStringRef != -1)
            {
                loc.StringRef = node.OriginalStringRef;

                return;
            }

            loc.StringRef = -1;

            gff.SetLocalizedSubstring(
                loc,
                node.InternalText ?? string.Empty,
                node.OriginalLanguageID);
        }

        #endregion

        #region Animation Serialization

        private void SerializeAnimations(
            SerializationContext context,
            GFF_Struct structure,
            DLGConvListNode node)
        {
            GFF_Field field =
                context.GFF.FindStructureField(
                    structure,
                    "AnimList");

            if (field == null &&
                node.AnimationCount == 0 &&
                node.HasOriginalNode)
            {
                return;
            }

            GFFList list =
                GetOrCreateStructureList(
                    context.GFF,
                    structure,
                    "AnimList");

            List<GFF_Struct> originalAnimations =
                new List<GFF_Struct>();

            for (int i = 0;
                i < list.structIndices.Count;
                i++)
            {
                originalAnimations.Add(
                    context.GFF.GetListStructure(
                        list,
                        i));
            }

            context.GFF.ClearListElements(list);

            if (node.Animlist == null)
                return;

            for (int i = 0;
                i < node.Animlist.Count;
                i++)
            {
                AnimListEntry animation =
                    (AnimListEntry)node.Animlist[i];

                GFF_Struct animationStructure =
                    i < originalAnimations.Count
                        ? originalAnimations[i]
                        : new GFF_Struct(0, 0);

                WriteNodeField(
                    context.GFF,
                    animationStructure,
                    "Animation",
                    GFFField.GFF_word,
                    checked((ushort)animation.Animation),
                    true);

                WriteNodeField(
                    context.GFF,
                    animationStructure,
                    "Participant",
                    GFFField.GFF_CExoString,
                    animation.Participant ?? string.Empty,
                    true);

                context.GFF.AddListElement(
                    list,
                    animationStructure);
            }
        }

        #endregion

        #region Serialization Helpers

        private static GFFList GetOrCreateStructureList(
            clsGFF gff,
            GFF_Struct structure,
            string label)
        {
            GFF_Field field =
                gff.FindStructureField(
                    structure,
                    label);

            if (field != null)
            {
                if (field.Type != GFFField.GFF_List)
                    throw new InvalidDataException(
                        "The field is not a list: " + label);

                GFFList existing =
                    field.value as GFFList;

                if (existing == null)
                    throw new InvalidDataException(
                        "Invalid GFF list: " + label);

                return existing;
            }

            GFFList list = new GFFList(0);

            gff.AddFieldToStructure(
                structure,
                label,
                GFFField.GFF_List,
                list);

            return list;
        }

        private static void WriteNodeField(
            clsGFF gff,
            GFF_Struct structure,
            string label,
            GFFField defaultType,
            object value,
            bool createIfMissing)
        {
            GFF_Field field =
                gff.FindStructureField(
                    structure,
                    label);

            if (field == null)
            {
                if (!createIfMissing)
                    return;

                gff.AddFieldToStructure(
                    structure,
                    label,
                    defaultType,
                    ConvertFieldValue(
                        defaultType,
                        value));

                return;
            }

            // Preserve the field type used by the
            // original game resource.
            field.value = ConvertFieldValue(
                field.Type,
                value);
        }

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

                    return Convert.ToString(value)
                        ?? string.Empty;

                default:

                    return value;
            }
        }

        #endregion

        #region Saving System

        public byte[] ToByteArray()
        {
            return ToByteArray(false);
        }

        public byte[] ToByteArray(
            bool includeLegacyMetadata)
        {
            EnsureNotDisposed();

            clsGFF serializedGff = BuildGFF();

            return serializedGff.ToByteArray(
                "DLG",
                includeLegacyMetadata);
        }

        public void Write(
            Stream output,
            bool includeLegacyMetadata = false)
        {
            EnsureNotDisposed();

            if (output == null)
                throw new ArgumentNullException("output");

            clsGFF serializedGff = BuildGFF();

            serializedGff.Write(
                output,
                "DLG",
                includeLegacyMetadata);
        }

        public void WriteFile(string filepath)
        {
            WriteFile(filepath, false);
        }

        public void WriteFile(
            string filepath,
            bool includeLegacyMetadata)
        {
            EnsureNotDisposed();

            if (string.IsNullOrEmpty(filepath))
                throw new ArgumentException(
                    "An output path is required.",
                    "filepath");

            byte[] bytes = ToByteArray(
                includeLegacyMetadata);

            File.WriteAllBytes(filepath, bytes);
        }

        public void Save(string filepath)
        {
            Save(filepath, false);
        }

        public void Save(
            string filepath,
            bool includeLegacyMetadata)
        {
            EnsureNotDisposed();

            if (string.IsNullOrEmpty(filepath))
                throw new ArgumentException(
                    "An output path is required.",
                    "filepath");

            string fullPath =
                Path.GetFullPath(filepath);

            byte[] bytes =
                ToByteArray(includeLegacyMetadata);

            File.WriteAllBytes(fullPath, bytes);

            // Reload the saved resource to establish
            // current structure and node indices.
            Load(bytes);

            FilePath = fullPath;
        }

        public void Save()
        {
            EnsureNotDisposed();

            if (string.IsNullOrEmpty(FilePath))
                throw new InvalidOperationException(
                    "No dialogue output path has been assigned.");

            Save(FilePath);
        }

        public void SynchronizeGFF()
        {
            EnsureNotDisposed();

            byte[] bytes = ToByteArray(false);

            string previousPath = FilePath;

            Load(bytes);

            FilePath = previousPath;
        }

        public clsDLG Clone()
        {
            EnsureNotDisposed();

            return new clsDLG(
                ToByteArray(false),
                kotorVersionIndex,
                dialogTlk);
        }

        #endregion

        #region GFF Value Reading Helpers

        private string GetStringValue(string nodePath)
        {
            object value =
                dlgGff.GetNodeValue(nodePath);

            return value == null
                ? string.Empty
                : Convert.ToString(value);
        }

        private int GetInt32Value(
            string nodePath,
            int defaultValue = 0)
        {
            object value =
                dlgGff.GetNodeValue(nodePath);

            return value == null
                ? defaultValue
                : Convert.ToInt32(value);
        }

        private uint GetUInt32Value(
            string nodePath,
            uint defaultValue = 0U)
        {
            object value =
                dlgGff.GetNodeValue(nodePath);

            return value == null
                ? defaultValue
                : Convert.ToUInt32(value);
        }

        private decimal GetDecimalValue(
            string nodePath,
            decimal defaultValue = 0M)
        {
            object value =
                dlgGff.GetNodeValue(nodePath);

            return value == null
                ? defaultValue
                : Convert.ToDecimal(value);
        }

        #endregion

        #region Information System

        public override string ToString()
        {
            return dlgGff == null
                ? string.Empty
                : dlgGff.ToString();
        }

        #endregion

        #region Disposal System

        private void EnsureNotDisposed()
        {
            if (disposed)
                throw new ObjectDisposedException(
                    "clsDLG");
        }

        public void Dispose()
        {
            if (disposed)
                return;

            ReleaseTalkTable();

            if (dlgGff != null)
                dlgGff.DialogTlk = null;

            disposed = true;

            GC.SuppressFinalize(this);
        }

        #endregion

        #region Backward Compatibility Properties

        public int GameVersionIndex
        {
            get
            {
                return KotorVersionIndex;
            }
        }

        public int EntryCount
        {
            get
            {
                return dlgGff.GetListItemCount("EntryList");
            }
        }

        public int ReplyCount
        {
            get
            {
                return dlgGff.GetListItemCount("ReplyList");
            }
        }

        public int StartingCount
        {
            get
            {
                return dlgGff.GetListItemCount("StartingList");
            }
        }

        #endregion
    }
}