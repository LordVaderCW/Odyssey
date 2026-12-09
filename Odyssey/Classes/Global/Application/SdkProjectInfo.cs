// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Linq;
namespace Odyssey.Classes.Global.Application
{
    /// <summary>Project-owned public destinations. Reading these values performs no network request.</summary>
    public static class SdkProjectInfo
    {
        /// <summary>Public source repository configured by this SDK distribution.</summary>
        public const string RepositoryUrl = "https://github.com/LordVaderCW/Odyssey";
        /// <summary>Issue tracker; opening it never submits an issue.</summary>
        public const string IssuesUrl = RepositoryUrl+"/issues";
        /// <summary>Published releases; availability and versions must be fetched explicitly.</summary>
        public const string ReleasesUrl = RepositoryUrl+"/releases";
        /// <summary>Builds a source-guide URL on the repository's current default revision. This does not assert that a custom local guide exists online.</summary>
        public static string DocumentationUrl(string relative)
        { if (String.IsNullOrWhiteSpace(relative) || relative.Split('/','\\').Any(p => p == ".." || p == "." || p.Length == 0)) throw new ArgumentException("Specify a relative guide path."); return RepositoryUrl+"/blob/HEAD/Documentation/"+String.Join("/",relative.Replace('\\','/').Split('/').Select(Uri.EscapeDataString)); }
    }
}
