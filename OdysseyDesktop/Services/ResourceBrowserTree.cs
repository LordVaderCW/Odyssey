// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace OdysseyDesktop.Services
{
    /// <summary>Display hierarchy only. Files and archive entries keep their original SDK identities.</summary>
    internal sealed class ResourceBrowserNode
    {
        internal string Name, Location;
        internal BrowserResource Resource;
        internal int Count;
        internal bool ShowCount;
        internal readonly Dictionary<string,ResourceBrowserNode> Children = new Dictionary<string,ResourceBrowserNode>(StringComparer.OrdinalIgnoreCase);
        internal ResourceBrowserNode Child(string key,string name,string location = null,bool showCount = true)
        {
            ResourceBrowserNode child;
            if (!Children.TryGetValue(key,out child)) Children.Add(key,child = new ResourceBrowserNode { Name = name,Location = location,ShowCount = showCount });
            return child;
        }
    }

    internal static class ResourceBrowserTree
    {
        internal static readonly string[] Categories = { "Game Installation","BIF Archives","ERF Archives","RIM Archives","Modules","Override","Textures","Dialog.tlk","Save Games","SDK Assets" };
        internal static ResourceBrowserNode Build(IEnumerable<BrowserResource> resources)
        {
            var root = new ResourceBrowserNode { Name = "Odyssey Resources" };
            foreach (string category in Categories) root.Child(category,category,null,category != "Game Installation");
            int row = 0;
            foreach (var resource in resources) {
                root.Count++;
                var branch = root.Child(resource.Category ?? "Game Installation",resource.Category ?? "Game Installation"); branch.Count++;
                foreach (string folder in resource.BrowserFolders) { branch = branch.Child("folder:"+folder,folder); branch.Count++; }
                if (resource.Entry != null || resource.BrowseArchive) {
                    branch = branch.Child("archive:"+resource.Location,Path.GetFileName(resource.Location),resource.Location); branch.Count++;
                    if (resource.Entry == null) { branch.Resource = resource; continue; }
                    string extension = Path.GetExtension(resource.Name).TrimStart('.'); string type = extension.Length == 0 ? "No extension" : extension.ToUpperInvariant();
                    branch = branch.Child("type:"+type,type); branch.Count++;
                }
                // Archive entries with duplicate names/IDs remain distinct records, never overwritten in the tree.
                var leaf = branch.Child("resource:"+(row++),resource.Name,resource.Location,false); leaf.Resource = resource; leaf.Count = 1;
            }
            return root;
        }
    }
}
