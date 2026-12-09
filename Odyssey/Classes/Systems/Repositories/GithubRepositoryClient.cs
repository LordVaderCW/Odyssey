// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Web.Script.Serialization;
namespace Odyssey.Classes.Systems.Repositories
{
    /// <summary>Bounded unauthenticated public GitHub reads. Hosts serialize operations; the client never submits issues, changes Git state, or installs downloads.</summary>
    public sealed partial class GithubRepositoryClient
    {
        private readonly IGithubTransport transport;
        private readonly List<string> coverage = new List<string>();
        private DateTime? blockedUntil;
        /// <summary>Validated owner name.</summary>
        public string Owner { get; private set; }
        /// <summary>Validated repository name.</summary>
        public string Repository { get; private set; }
        /// <summary>Public repository URL.</summary>
        public string RepositoryUrl { get { return "https://github.com/"+Owner+"/"+Repository; } }
        /// <summary>Last observed remaining API request allowance; null means unavailable.</summary>
        public int? RateLimitRemaining { get; private set; }
        /// <summary>Last observed API reset time.</summary>
        public DateTime? RateLimitResetUtc { get; private set; }
        /// <summary>Earliest retry time after a rate limit, when known.</summary>
        public DateTime? RetryAfterUtc { get { return blockedUntil; } }
        /// <summary>Creates a read-only public client. A custom transport may provide deterministic fixtures without network requests.</summary>
        public GithubRepositoryClient(string owner = "LordVaderCW",string repository = "Odyssey",IGithubTransport customTransport = null)
        { ValidateName(owner,"owner"); ValidateName(repository,"repository"); Owner = owner; Repository = repository; transport = customTransport ?? new GithubHttpTransport(); }
        private static void ValidateName(string value,string name) { if (String.IsNullOrWhiteSpace(value) || value.Length > 100 || value == "." || value == ".." || value.Any(c => !(c >= 'a' && c <= 'z' || c >= 'A' && c <= 'Z' || c >= '0' && c <= '9' || c == '-' || c == '_' || c == '.'))) throw new ArgumentException("Use a GitHub owner/repository name without URLs or path separators.",name); }
        /// <summary>Reads repository metadata and one bounded page per section. Individual section failures are reported without discarding successful sections.</summary>
        public GithubRepositorySnapshot ReadSnapshot(string branch,int commitCount,CancellationToken cancellation)
        {
            if (commitCount < 1 || commitCount > 100) throw new ArgumentOutOfRangeException("commitCount","Choose 1 to 100 commits.");
            coverage.Clear(); var info = ReadRepository(cancellation); var errors = new List<string>();
            var snapshot = new GithubRepositorySnapshot { Repository = info,CapturedUtc = DateTime.UtcNow,Releases = new GithubRelease[0],Issues = new GithubIssue[0],Commits = new GithubCommit[0],Branches = new GithubBranch[0],Contributors = new GithubContributor[0] };
            ReadSection("Releases",delegate { snapshot.Releases = ReadReleases(cancellation); },errors,cancellation);
            ReadSection("Issues",delegate { snapshot.Issues = ReadIssues("open",cancellation); },errors,cancellation);
            ReadSection("Branches",delegate { snapshot.Branches = ReadBranches(cancellation); },errors,cancellation);
            ReadSection("Commits",delegate { snapshot.Commits = ReadCommits(String.IsNullOrWhiteSpace(branch) ? info.DefaultBranch : branch,commitCount,cancellation); },errors,cancellation);
            ReadSection("Contributors",delegate { snapshot.Contributors = ReadContributors(cancellation); },errors,cancellation);
            coverage.Add("Lists contain at most their requested first page (100 records maximum); this is not a complete repository history. Issue feeds exclude pull requests. No repository writes were performed."); snapshot.Problems = errors.ToArray(); snapshot.Coverage = coverage.ToArray(); return snapshot;
        }
        private static void ReadSection(string section,Action read,List<string> errors,CancellationToken token) { token.ThrowIfCancellationRequested(); try { read(); } catch (OperationCanceledException) { throw; } catch (Exception e) { if (!(e is IOException || e is InvalidDataException || e is ArgumentException || e is InvalidOperationException)) throw; errors.Add(section+": "+e.Message); } }
        /// <summary>Reads public repository metadata.</summary>
        public GithubRepositoryInfo ReadRepository(CancellationToken cancellation)
        {
            var data = Object(Get("",cancellation)); return new GithubRepositoryInfo { FullName = Text(data,"full_name"),Description = Text(data,"description"),DefaultBranch = Text(data,"default_branch"),License = Text(Child(data,"license"),"spdx_id","Not reported"),Url = PublicUrl(Text(data,"html_url")),Stars = Number(data,"stargazers_count"),Forks = Number(data,"forks_count"),OpenIssueAndPullRequestCount = Number(data,"open_issues_count"),UpdatedUtc = Date(data,"updated_at"),HasIssues = Flag(data,"has_issues"),HasDiscussions = Flag(data,"has_discussions"),HasWiki = Flag(data,"has_wiki") };
        }
        /// <summary>Reads the first 100 releases; no asset is downloaded.</summary>
        public GithubRelease[] ReadReleases(CancellationToken cancellation) { return Array(Get("/releases?per_page=100&page=1",cancellation)).Select(Release).ToArray(); }
        /// <summary>Reads at most 100 open/closed/all issue-feed records and excludes pull requests. Text filtering belongs to the host and only covers this page.</summary>
        public GithubIssue[] ReadIssues(string state,CancellationToken cancellation)
        { if (state != "open" && state != "closed" && state != "all") throw new ArgumentException("Choose open, closed or all issues."); return Array(Get("/issues?state="+state+"&sort=updated&direction=desc&per_page=100&page=1",cancellation)).Where(d => !d.ContainsKey("pull_request")).Select(d => new GithubIssue { Number = Number(d,"number"),Title = Text(d,"title"),State = Text(d,"state"),Url = PublicUrl(Text(d,"html_url")),Author = Text(Child(d,"user"),"login"),Labels = Array(Value(d,"labels")).Select(l => Text(l,"name")).ToArray(),UpdatedUtc = Date(d,"updated_at") }).ToArray(); }
        /// <summary>Reads 1 to 100 commits from an explicit branch/ref. Branch names are encoded as query data.</summary>
        public GithubCommit[] ReadCommits(string branch,int count,CancellationToken cancellation)
        { if (String.IsNullOrWhiteSpace(branch) || branch.Length > 256) throw new ArgumentException("Choose a branch/ref of 1 to 256 characters."); if (count < 1 || count > 100) throw new ArgumentOutOfRangeException("count","Choose 1 to 100 commits."); return Array(Get("/commits?sha="+Uri.EscapeDataString(branch)+"&per_page="+count+"&page=1",cancellation)).Take(count).Select(d => new GithubCommit { Sha = Text(d,"sha"),Message = Text(Child(d,"commit"),"message"),Author = Text(Child(Child(d,"commit"),"author"),"name"),DateUtc = Date(Child(Child(d,"commit"),"author"),"date"),Url = PublicUrl(Text(d,"html_url")) }).ToArray(); }
        /// <summary>Reads at most 100 branches.</summary>
        public GithubBranch[] ReadBranches(CancellationToken cancellation) { return Array(Get("/branches?per_page=100&page=1",cancellation)).Select(d => new GithubBranch { Name = Text(d,"name"),Sha = Text(Child(d,"commit"),"sha"),Protected = Flag(d,"protected"),Url = RepositoryUrl+"/tree/"+Uri.EscapeDataString(Text(d,"name")) }).ToArray(); }
        /// <summary>Reads at most 100 contributor records.</summary>
        public GithubContributor[] ReadContributors(CancellationToken cancellation) { return Array(Get("/contributors?per_page=100&page=1",cancellation)).Select(d => new GithubContributor { Name = Text(d,"login"),Type = Text(d,"type"),Contributions = Number(d,"contributions"),Url = PublicUrl(Text(d,"html_url")) }).ToArray(); }
        /// <summary>Checks the latest publicly available stable release. Non-numeric tags remain explicitly uncomparable; no installation or download occurs.</summary>
        public GithubUpdateCheck CheckForUpdates(Version installed,CancellationToken cancellation)
        {
            if (installed == null) throw new ArgumentNullException("installed"); GithubRelease release;
            try { release = Release(Object(Get("/releases/latest",cancellation))); } catch (GithubRequestException e) { if (e.StatusCode != 404) throw; return new GithubUpdateCheck { Status = "NoStableRelease",Explanation = "No latest stable release is publicly available at this repository address." }; }
            string tag = release.Tag; Version published; if (tag.StartsWith("v",StringComparison.OrdinalIgnoreCase)) tag = tag.Substring(1);
            if (!Version.TryParse(tag,out published)) return new GithubUpdateCheck { Release = release,Status = "Uncomparable",Explanation = "Latest stable tag is '"+release.Tag+"'. It is not a numeric assembly version, so it cannot be compared automatically with "+installed+"." };
            bool newer = Normalize(published) > Normalize(installed); return new GithubUpdateCheck { Release = release,Status = newer ? "Newer" : "CurrentOrOlder",Explanation = "Published tag "+release.Tag+" is "+(newer ? "newer than" : "the same as or older than")+" the installed SDK assembly version "+installed+". This compares version numbers only; nothing was downloaded or installed." };
        }
        private static Version Normalize(Version version) { return new Version(version.Major,version.Minor,Math.Max(0,version.Build),Math.Max(0,version.Revision)); }
        /// <summary>Describes a source ZIP for an explicit branch without downloading it. GitHub does not supply a release-asset size/digest for this generated archive.</summary>
        public GithubAsset SourceArchive(string branch)
        { if (String.IsNullOrWhiteSpace(branch) || branch.Length > 256) throw new ArgumentException("Choose a source branch."); return new GithubAsset { Name = Repository+"-source.zip",Url = RepositoryUrl+"/archive/refs/heads/"+Uri.EscapeDataString(branch)+".zip",Size = -1,Digest = "",ContentType = "application/zip" }; }
        private GithubRelease Release(IDictionary<string,object> data)
        { return new GithubRelease { Name = Text(data,"name",Text(data,"tag_name")),Tag = Text(data,"tag_name"),Url = PublicUrl(Text(data,"html_url")),Notes = Text(data,"body"),Author = Text(Child(data,"author"),"login"),PublishedUtc = Date(data,"published_at"),Prerelease = Flag(data,"prerelease"),Draft = Flag(data,"draft"),Assets = Array(Value(data,"assets")).Select(d => new GithubAsset { Name = Text(d,"name"),Url = PublicUrl(Text(d,"browser_download_url")),Size = Number(d,"size"),Digest = Text(d,"digest"),ContentType = Text(d,"content_type") }).ToArray() }; }
        private object Get(string suffix,CancellationToken token)
        {
            token.ThrowIfCancellationRequested(); if (blockedUntil.HasValue && blockedUntil.Value > DateTime.UtcNow) throw new GithubRequestException(0,"GitHub requested a pause. Retry after "+blockedUntil.Value.ToLocalTime().ToString("g")+"; no request was sent.",blockedUntil);
            var uri = new Uri("https://api.github.com/repos/"+Owner+"/"+Repository+suffix);
            try { using (var response = transport.Get(uri,token)) { ObserveRate(response); string link; if (response.Headers.TryGetValue("Link",out link) && link.Contains("rel=\"next\"")) coverage.Add(suffix.Split('?')[0]+": further pages exist; showing only the first requested page.");
                    if (response.StatusCode == 204) return new object[0]; byte[] bytes = ReadBounded(response.Body,response.StatusCode >= 200 && response.StatusCode < 300 ? 8*1024*1024 : 65536,token); string body = new UTF8Encoding(false,true).GetString(bytes);
                    if (response.StatusCode < 200 || response.StatusCode >= 300) throw RequestError(response,body);
                    try { return new JavaScriptSerializer { MaxJsonLength = 8*1024*1024,RecursionLimit = 64 }.DeserializeObject(body); } catch (ArgumentException e) { throw new InvalidDataException("GitHub returned invalid JSON; previous data is retained.",e); }
                } } catch (IOException) { token.ThrowIfCancellationRequested(); throw; } catch (System.Net.WebException e) { token.ThrowIfCancellationRequested(); throw new IOException("GitHub response could not be completed: "+e.Status,e); }
        }
        private void ObserveRate(GithubResponse response)
        { string value; int remaining; long epoch; RateLimitRemaining = response.Headers.TryGetValue("X-RateLimit-Remaining",out value) && Int32.TryParse(value,out remaining) ? (int?)remaining : null; RateLimitResetUtc = null; if (response.Headers.TryGetValue("X-RateLimit-Reset",out value) && Int64.TryParse(value,out epoch) && epoch >= 0 && epoch <= 253402300799L) RateLimitResetUtc = new DateTime(1970,1,1,0,0,0,DateTimeKind.Utc).AddSeconds(epoch); if (RateLimitRemaining == 0 && RateLimitResetUtc.HasValue && RateLimitResetUtc > DateTime.UtcNow) blockedUntil = RateLimitResetUtc; }
        private GithubRequestException RequestError(GithubResponse response,string body)
        {
            string message = ""; try { message = Text(Object(new JavaScriptSerializer { MaxJsonLength = 65536 }.DeserializeObject(body)),"message"); } catch (Exception e) { if (!(e is ArgumentException || e is InvalidDataException)) throw; }
            bool limited = response.StatusCode == 429 || response.StatusCode == 403 && (RateLimitRemaining == 0 || message.IndexOf("rate limit",StringComparison.OrdinalIgnoreCase) >= 0); if (limited) { string retry; int seconds; blockedUntil = response.Headers.TryGetValue("Retry-After",out retry) && Int32.TryParse(retry,out seconds) ? DateTime.UtcNow.AddSeconds(Math.Max(60,Math.Min(86400,seconds))) : RateLimitResetUtc.HasValue && RateLimitResetUtc > DateTime.UtcNow ? RateLimitResetUtc : DateTime.UtcNow.AddMinutes(1); return new GithubRequestException(response.StatusCode,"GitHub rate limit reached. Retry after "+blockedUntil.Value.ToLocalTime().ToString("g")+". Existing data is retained; no automatic retry will run.",blockedUntil); }
            string reason = response.StatusCode == 404 ? "The requested repository data is not publicly available (missing, private, or no release exists)." : response.StatusCode == 403 ? "GitHub refused this public request." : response.StatusCode == 410 ? "This GitHub API version is no longer supported." : "GitHub request failed with HTTP "+response.StatusCode+".";
            return new GithubRequestException(response.StatusCode,reason+(message.Length == 0 ? "" : " "+message),null);
        }
        internal static byte[] ReadBounded(Stream input,int maximum,CancellationToken token)
        { using (var memory = new MemoryStream()) { var buffer = new byte[65536]; int count; while ((count = input.Read(buffer,0,buffer.Length)) > 0) { token.ThrowIfCancellationRequested(); if (memory.Length+count > maximum) throw new InvalidDataException("GitHub response exceeded the "+maximum+" byte limit; no result was published."); memory.Write(buffer,0,count); } token.ThrowIfCancellationRequested(); return memory.ToArray(); } }
        private static object Value(IDictionary<string,object> data,string key) { object value; return data != null && data.TryGetValue(key,out value) ? value : null; }
        private static IDictionary<string,object> Object(object value) { var data = value as IDictionary<string,object>; if (data == null) throw new InvalidDataException("GitHub returned an unexpected object shape."); return data; }
        private static IDictionary<string,object> Child(IDictionary<string,object> data,string key) { return Value(data,key) as IDictionary<string,object> ?? new Dictionary<string,object>(); }
        private static IDictionary<string,object>[] Array(object value) { if (value == null) return new IDictionary<string,object>[0]; var items = value as object[]; if (items == null || items.Length > 100) throw new InvalidDataException("GitHub list response is not a bounded page of at most 100 items."); return items.Select(Object).ToArray(); }
        private static string Text(IDictionary<string,object> data,string key,string fallback = "") { object value = Value(data,key); string text = value == null ? fallback : Convert.ToString(value,CultureInfo.InvariantCulture); return text.Length <= 262144 ? text : text.Substring(0,262144)+"\n[Text truncated after 262144 characters.]"; }
        private static long Number(IDictionary<string,object> data,string key) { object value = Value(data,key); long number; if (value == null) return 0; if (!Int64.TryParse(Convert.ToString(value,CultureInfo.InvariantCulture),NumberStyles.Integer,CultureInfo.InvariantCulture,out number) || number < 0) throw new InvalidDataException("GitHub returned an invalid non-negative number for "+key+"."); return number; }
        private static bool Flag(IDictionary<string,object> data,string key) { return Value(data,key) is bool && (bool)Value(data,key); }
        private static DateTime? Date(IDictionary<string,object> data,string key) { DateTimeOffset value; return DateTimeOffset.TryParse(Text(data,key),CultureInfo.InvariantCulture,DateTimeStyles.AssumeUniversal,out value) ? (DateTime?)value.UtcDateTime : null; }
        /// <summary>Validates a public GitHub browser destination. Other hosts, credentials and non-HTTPS schemes are rejected.</summary>
        public static string PublicUrl(string text)
        { Uri uri; if (!Uri.TryCreate(text,UriKind.Absolute,out uri) || uri.Scheme != "https" || uri.Host != "github.com" || !uri.IsDefaultPort || uri.UserInfo.Length > 0) throw new InvalidDataException("GitHub returned an unexpected public link."); return uri.AbsoluteUri; }
    }
}
