// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Threading;
namespace Odyssey.Classes.Systems.Repositories
{
    /// <summary>An owned HTTP response stream. Dispose closes both the response and its cancellation registration.</summary>
    public sealed class GithubResponse : IDisposable
    {
        private readonly Action close;
        /// <summary>Numeric HTTP status code.</summary>
        public int StatusCode { get; private set; }
        /// <summary>Case-insensitive response headers.</summary>
        public IDictionary<string,string> Headers { get; private set; }
        /// <summary>Owned response body stream.</summary>
        public Stream Body { get; private set; }
        /// <summary>Final URL after validated redirects.</summary>
        public Uri ResponseUri { get; private set; }
        /// <summary>Creates a transport response; custom transports remain responsible for the authenticity of their data.</summary>
        public GithubResponse(int status,Uri responseUri,Stream body,IDictionary<string,string> headers,Action closeResponse = null)
        { StatusCode = status; ResponseUri = responseUri; Body = body ?? Stream.Null; Headers = new Dictionary<string,string>(headers ?? new Dictionary<string,string>(),StringComparer.OrdinalIgnoreCase); close = closeResponse; }
        /// <summary>Closes response resources.</summary>
        public void Dispose() { try { Body.Dispose(); } finally { if (close != null) close(); } }
    }
    /// <summary>Read-only transport boundary for GitHub API calls and explicitly requested downloads.</summary>
    public interface IGithubTransport
    {
        /// <summary>Opens a GET response; callers must dispose it. No POST, credentials or browser automation are involved.</summary>
        GithubResponse Get(Uri uri,CancellationToken cancellation);
    }
    /// <summary>Public HTTPS GitHub transport with bounded redirects, 30-second I/O timeouts, and cancellation that aborts active reads.</summary>
    public sealed class GithubHttpTransport : IGithubTransport
    {
        /// <summary>Uses supported API version 2026-03-10 and a required User-Agent. Redirects remain on known GitHub download/API hosts.</summary>
        public GithubResponse Get(Uri uri,CancellationToken cancellation)
        {
            for (int redirects = 0; redirects <= 5; redirects++) {
                cancellation.ThrowIfCancellationRequested(); CheckUri(uri); var request = (HttpWebRequest)WebRequest.Create(uri); request.Method = "GET"; request.AllowAutoRedirect = false; request.Timeout = request.ReadWriteTimeout = 30000; request.UserAgent = "Odyssey-SDK/1.0"; request.Accept = uri.Host == "api.github.com" ? "application/vnd.github+json" : "application/octet-stream"; request.Headers["X-GitHub-Api-Version"] = "2026-03-10"; request.AutomaticDecompression = DecompressionMethods.GZip|DecompressionMethods.Deflate;
                var registration = cancellation.Register(request.Abort); HttpWebResponse response = null;
                try { try { response = (HttpWebResponse)request.GetResponse(); } catch (WebException error) { cancellation.ThrowIfCancellationRequested(); response = error.Response as HttpWebResponse; if (response == null) throw new IOException(error.Status == WebExceptionStatus.Timeout ? "GitHub request timed out. Previous data has been retained; retry when the connection is available." : error.Status == WebExceptionStatus.SecureChannelFailure || error.Status == WebExceptionStatus.TrustFailure ? "Windows could not establish a trusted HTTPS connection to GitHub. Use a .NET Framework 4.8-targeted host and check system TLS/certificate settings." : "Could not read GitHub: "+error.Status+". Check the connection and retry.",error); }
                    int status = (int)response.StatusCode; if (status == 301 || status == 302 || status == 303 || status == 307 || status == 308) { string location = response.Headers["Location"]; if (String.IsNullOrWhiteSpace(location)) throw new IOException("GitHub returned a redirect without a destination."); uri = new Uri(uri,location); response.Dispose(); response = null; registration.Dispose(); continue; }
                    var headers = new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase); foreach (string key in response.Headers.AllKeys) headers[key] = response.Headers[key]; var owned = response; var result = new GithubResponse(status,response.ResponseUri,response.GetResponseStream(),headers,delegate { owned.Dispose(); registration.Dispose(); }); response = null; return result;
                } catch { if (response != null) response.Dispose(); registration.Dispose(); throw; }
            } throw new IOException("GitHub redirected more than five times; no data was published.");
        }
        internal static void CheckUri(Uri uri)
        { if (uri == null || !uri.IsAbsoluteUri || uri.Scheme != "https" || uri.UserInfo.Length != 0 || !uri.IsDefaultPort || Array.IndexOf(new[] { "api.github.com","github.com","codeload.github.com","objects.githubusercontent.com","release-assets.githubusercontent.com" },uri.Host.ToLowerInvariant()) < 0) throw new ArgumentException("Only public HTTPS GitHub API or release-download addresses are supported."); }
    }
    /// <summary>An actionable GitHub request failure; rate-limited clients stop until RetryAfterUtc.</summary>
    public sealed class GithubRequestException : IOException
    {
        /// <summary>HTTP status, or zero when a local cooldown prevented a request.</summary>
        public int StatusCode { get; private set; }
        /// <summary>Earliest permitted retry, if known.</summary>
        public DateTime? RetryAfterUtc { get; private set; }
        /// <summary>Creates a request failure without retrying automatically.</summary>
        public GithubRequestException(int status,string message,DateTime? retryAfter) : base(message) { StatusCode = status; RetryAfterUtc = retryAfter; }
    }
}
