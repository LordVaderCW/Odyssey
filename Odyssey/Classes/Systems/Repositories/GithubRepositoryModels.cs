// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
namespace Odyssey.Classes.Systems.Repositories
{
    /// <summary>Public repository metadata.</summary>
    public sealed class GithubRepositoryInfo
    {
        /// <summary>Canonical owner/repository name.</summary>
        public string FullName { get; internal set; }
        /// <summary>Repository description.</summary>
        public string Description { get; internal set; }
        /// <summary>Default branch from the API.</summary>
        public string DefaultBranch { get; internal set; }
        /// <summary>Reported SPDX licence, or unavailable.</summary>
        public string License { get; internal set; }
        /// <summary>Public repository URL.</summary>
        public string Url { get; internal set; }
        /// <summary>Star count.</summary>
        public long Stars { get; internal set; }
        /// <summary>Fork count.</summary>
        public long Forks { get; internal set; }
        /// <summary>GitHub open_issues_count includes issues and pull requests.</summary>
        public long OpenIssueAndPullRequestCount { get; internal set; }
        /// <summary>API update timestamp, if available.</summary>
        public DateTime? UpdatedUtc { get; internal set; }
        /// <summary>Whether the issue tracker is enabled.</summary>
        public bool HasIssues { get; internal set; }
        /// <summary>Whether discussions are enabled.</summary>
        public bool HasDiscussions { get; internal set; }
        /// <summary>Whether the wiki is enabled.</summary>
        public bool HasWiki { get; internal set; }
    }
    /// <summary>A release asset returned by the public API.</summary>
    public sealed class GithubAsset
    {
        /// <summary>Published asset filename.</summary>
        public string Name { get; internal set; }
        /// <summary>Original GitHub release download URL.</summary>
        public string Url { get; internal set; }
        /// <summary>Expected byte length from the API.</summary>
        public long Size { get; internal set; }
        /// <summary>Optional API digest, normally sha256 followed by a hexadecimal hash.</summary>
        public string Digest { get; internal set; }
        /// <summary>Reported content type; downloaded files are never executed.</summary>
        public string ContentType { get; internal set; }
        /// <summary>Filename and expected size for a selection list.</summary>
        public override string ToString() { return Name+" ("+Size+" bytes)"; }
    }
    /// <summary>One published release record.</summary>
    public sealed class GithubRelease
    {
        /// <summary>Release title.</summary>
        public string Name { get; internal set; }
        /// <summary>Tag name.</summary>
        public string Tag { get; internal set; }
        /// <summary>Public release page.</summary>
        public string Url { get; internal set; }
        /// <summary>Release notes as plain text; very long notes are explicitly truncated.</summary>
        public string Notes { get; internal set; }
        /// <summary>Author login.</summary>
        public string Author { get; internal set; }
        /// <summary>Publication time, when supplied.</summary>
        public DateTime? PublishedUtc { get; internal set; }
        /// <summary>Whether GitHub labels this a prerelease.</summary>
        public bool Prerelease { get; internal set; }
        /// <summary>Whether GitHub labels this a draft.</summary>
        public bool Draft { get; internal set; }
        /// <summary>Published binary asset metadata.</summary>
        public GithubAsset[] Assets { get; internal set; }
    }
    /// <summary>One issue, excluding pull requests from the shared API feed.</summary>
    public sealed class GithubIssue
    {
        /// <summary>Repository issue number.</summary>
        public long Number { get; internal set; }
        /// <summary>Issue title.</summary>
        public string Title { get; internal set; }
        /// <summary>Open or closed.</summary>
        public string State { get; internal set; }
        /// <summary>Public issue page.</summary>
        public string Url { get; internal set; }
        /// <summary>Author login.</summary>
        public string Author { get; internal set; }
        /// <summary>Label names.</summary>
        public string[] Labels { get; internal set; }
        /// <summary>Last update time.</summary>
        public DateTime? UpdatedUtc { get; internal set; }
    }
    /// <summary>One commit from the requested branch.</summary>
    public sealed class GithubCommit
    {
        /// <summary>Complete commit SHA.</summary>
        public string Sha { get; internal set; }
        /// <summary>Commit message.</summary>
        public string Message { get; internal set; }
        /// <summary>Commit author name.</summary>
        public string Author { get; internal set; }
        /// <summary>Commit author timestamp.</summary>
        public DateTime? DateUtc { get; internal set; }
        /// <summary>Public commit page.</summary>
        public string Url { get; internal set; }
    }
    /// <summary>One repository branch.</summary>
    public sealed class GithubBranch
    {
        /// <summary>Branch name.</summary>
        public string Name { get; internal set; }
        /// <summary>Head commit SHA.</summary>
        public string Sha { get; internal set; }
        /// <summary>API protection flag.</summary>
        public bool Protected { get; internal set; }
        /// <summary>Public branch page.</summary>
        public string Url { get; internal set; }
    }
    /// <summary>One contributor listed by GitHub.</summary>
    public sealed class GithubContributor
    {
        /// <summary>Account login.</summary>
        public string Name { get; internal set; }
        /// <summary>Account type.</summary>
        public string Type { get; internal set; }
        /// <summary>API contribution count.</summary>
        public long Contributions { get; internal set; }
        /// <summary>Public profile page.</summary>
        public string Url { get; internal set; }
    }
    /// <summary>A bounded public repository snapshot with explicit partial coverage.</summary>
    public sealed class GithubRepositorySnapshot
    {
        /// <summary>Repository metadata.</summary>
        public GithubRepositoryInfo Repository { get; internal set; }
        /// <summary>First page of releases.</summary>
        public GithubRelease[] Releases { get; internal set; }
        /// <summary>First issue-feed page with pull requests excluded.</summary>
        public GithubIssue[] Issues { get; internal set; }
        /// <summary>Requested number of commits from the chosen branch.</summary>
        public GithubCommit[] Commits { get; internal set; }
        /// <summary>First page of branches.</summary>
        public GithubBranch[] Branches { get; internal set; }
        /// <summary>First page of contributors.</summary>
        public GithubContributor[] Contributors { get; internal set; }
        /// <summary>Snapshot collection time.</summary>
        public DateTime CapturedUtc { get; internal set; }
        /// <summary>Unavailable sections and actionable request failures.</summary>
        public string[] Problems { get; internal set; }
        /// <summary>Pagination or filtering limitations.</summary>
        public string[] Coverage { get; internal set; }
    }
    /// <summary>Comparison of a published stable tag with an installed assembly version; never installs anything.</summary>
    public sealed class GithubUpdateCheck
    {
        /// <summary>Latest stable release, or null when none exists.</summary>
        public GithubRelease Release { get; internal set; }
        /// <summary>Newer, CurrentOrOlder, Uncomparable, or NoStableRelease.</summary>
        public string Status { get; internal set; }
        /// <summary>Human-readable comparison and its scope.</summary>
        public string Explanation { get; internal set; }
    }
    /// <summary>A completed atomic download, never an installation or execution.</summary>
    public sealed class GithubDownloadResult
    {
        /// <summary>Published local file path.</summary>
        public string Path { get; internal set; }
        /// <summary>Downloaded byte count.</summary>
        public long Bytes { get; internal set; }
        /// <summary>Actual SHA-256 of downloaded bytes.</summary>
        public string Sha256 { get; internal set; }
        /// <summary>True only when an API SHA-256 was present and matched.</summary>
        public bool DigestVerified { get; internal set; }
        /// <summary>Backup of a replaced destination, if any.</summary>
        public string BackupPath { get; internal set; }
    }
}
