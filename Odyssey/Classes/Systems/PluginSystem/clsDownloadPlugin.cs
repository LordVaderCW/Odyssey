using System;
using System.IO;
using System.Net;
using System.Text;
using System.Diagnostics;
using System.Globalization;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Web.Script.Serialization;

namespace Odyssey.Classes.Systems.PluginSystem
{
    /// <summary>
    /// Downloads and validates external Odyssey plugin packages.
    /// </summary>
    public class clsDownloadPlugin
    {
        #region Constants

        private const int BufferSize = 32768;

        private const string UserAgentText =
            "Odyssey-SDK-PluginManager/1.0";

        #endregion

        #region Events

        public event EventHandler<clsPluginProgressEventArgs>
            ProgressChanged;

        #endregion

        #region Properties

        public int TimeoutMilliseconds
        {
            get;
            set;
        }

        public long MaximumDownloadBytes
        {
            get;
            set;
        }

        public bool OverwriteExistingPackage
        {
            get;
            set;
        }

        public bool AllowLatestReleaseFallback
        {
            get;
            set;
        }

        public string ExpectedSHA256
        {
            get;
            set;
        }

        #endregion

        #region Constructors

        public clsDownloadPlugin()
        {
            TimeoutMilliseconds = 30000;

            MaximumDownloadBytes =
                2L * 1024L * 1024L * 1024L;

            OverwriteExistingPackage = true;

            AllowLatestReleaseFallback = false;

            ExpectedSHA256 = "";
        }

        #endregion

        #region Download Management

        public string DownloadPlugin(
            clsPluginDefinition plugin,
            string downloadRoot)
        {
            if (plugin == null)
            {
                throw new ArgumentNullException("plugin");
            }

            if (String.IsNullOrWhiteSpace(plugin.DownloadUrl))
            {
                throw new InvalidOperationException(
                    "The plugin has no download URL.");
            }

            if (String.IsNullOrWhiteSpace(downloadRoot))
            {
                throw new ArgumentException("downloadRoot");
            }

            if (MaximumDownloadBytes <= 0)
            {
                throw new InvalidOperationException(
                    "MaximumDownloadBytes must be positive.");
            }

            if (TimeoutMilliseconds <= 0)
            {
                throw new InvalidOperationException(
                    "TimeoutMilliseconds must be positive.");
            }

            downloadRoot = Path.GetFullPath(downloadRoot);

            Directory.CreateDirectory(downloadRoot);

            ConfigureSecureProtocol();

            ReportProgress(
                "Resolving plugin download package.",
                3);

            Uri downloadUri = CreateDownloadUri(
                ResolveDownloadUrl(plugin));

            string filename = Path.GetFileName(
                Uri.UnescapeDataString(
                    downloadUri.AbsolutePath));

            if (String.IsNullOrWhiteSpace(filename))
            {
                filename = plugin.Id + "-" +
                    plugin.Version + ".zip";
            }

            filename = SanitizeFileName(filename);

            string tempPath = Path.Combine(
                downloadRoot,
                Guid.NewGuid().ToString("N") + ".download");

            try
            {
                ReportProgress(
                    "Preparing download request.",
                    5);

                DownloadFileStreamed(
                    downloadUri,
                    tempPath);

                FileInfo info = new FileInfo(tempPath);

                if (!info.Exists || info.Length == 0)
                {
                    throw new InvalidDataException(
                        "The downloaded package is empty.");
                }

                string detectedExtension =
                    DetectArchiveExtension(tempPath);

                if (String.IsNullOrEmpty(detectedExtension))
                {
                    throw new InvalidDataException(
                        "The downloaded file is not a supported " +
                        "ZIP, 7Z or RAR archive.");
                }

                if (!String.IsNullOrWhiteSpace(ExpectedSHA256))
                {
                    ValidatePackageHash(
                        tempPath,
                        ExpectedSHA256);
                }

                string declaredExtension =
                    Path.GetExtension(filename);

                if (IsSupportedArchiveExtension(
                        declaredExtension) &&
                    !String.Equals(
                        declaredExtension,
                        detectedExtension,
                        StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidDataException(
                        "The archive signature does not match " +
                        "its declared file extension.");
                }

                filename = Path.ChangeExtension(
                    filename,
                    detectedExtension);

                string outputPath = Path.Combine(
                    downloadRoot,
                    filename);

                if (File.Exists(outputPath))
                {
                    if (!OverwriteExistingPackage)
                    {
                        throw new IOException(
                            "The downloaded package already exists.");
                    }

                    File.Replace(
                        tempPath,
                        outputPath,
                        null);
                }
                else
                {
                    File.Move(
                        tempPath,
                        outputPath);
                }

                ReportProgress(
                    "Download complete.",
                    55);

                return outputPath;
            }
            catch (Exception ex)
            {
                try
                {
                    if (File.Exists(tempPath))
                    {
                        File.Delete(tempPath);
                    }
                }
                catch (Exception cleanupError)
                {
                    throw new AggregateException(
                        "Plugin download and cleanup failed.",
                        ex,
                        cleanupError);
                }

                throw;
            }
        }

        #endregion

        #region GitHub Release Resolution

        public string ResolveDownloadUrl(
            clsPluginDefinition plugin)
        {
            if (plugin == null)
            {
                throw new ArgumentNullException("plugin");
            }

            Uri rawUri = CreateDownloadUri(
                plugin.DownloadUrl);

            string owner;
            string repository;

            if (!TryParseGithubRepository(
                rawUri.AbsoluteUri,
                out owner,
                out repository))
            {
                return rawUri.AbsoluteUri;
            }

            string apiRoot =
                "https://api.github.com/repos/" +
                Uri.EscapeDataString(owner) + "/" +
                Uri.EscapeDataString(repository) +
                "/releases/";

            string version = (plugin.Version ?? "").Trim();

            if (version.Length > 0)
            {
                string primaryTag = version.StartsWith(
                    "v",
                    StringComparison.OrdinalIgnoreCase)
                    ? version
                    : "v" + version;

                string assetUrl = TryGetGithubReleaseAssetUrl(
                    apiRoot + "tags/" +
                    Uri.EscapeDataString(primaryTag));

                if (assetUrl.Length > 0)
                {
                    return assetUrl;
                }

                string alternateTag =
                    primaryTag.Substring(1);

                assetUrl = TryGetGithubReleaseAssetUrl(
                    apiRoot + "tags/" +
                    Uri.EscapeDataString(alternateTag));

                if (assetUrl.Length > 0)
                {
                    return assetUrl;
                }

                if (!AllowLatestReleaseFallback)
                {
                    throw new InvalidOperationException(
                        "No supported release archive was found " +
                        "for the requested plugin version: " +
                        version);
                }
            }

            string latestAsset =
                TryGetGithubReleaseAssetUrl(
                    apiRoot + "latest");

            if (latestAsset.Length > 0)
            {
                return latestAsset;
            }

            throw new InvalidOperationException(
                "No downloadable GitHub release archive was found " +
                "for " + owner + "/" + repository + ".");
        }

        public bool IsGithubRepositoryUrl(string urlText)
        {
            string owner;
            string repository;

            return TryParseGithubRepository(
                urlText,
                out owner,
                out repository);
        }

        public bool TryParseGithubRepository(
            string urlText,
            out string owner,
            out string repository)
        {
            owner = "";
            repository = "";

            Uri uri;

            if (!Uri.TryCreate(
                urlText,
                UriKind.Absolute,
                out uri))
            {
                return false;
            }

            if (!String.Equals(
                uri.Host,
                "github.com",
                StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            string[] parts = uri.AbsolutePath
                .Trim('/')
                .Split('/');

            bool repositoryRoot = parts.Length == 2;

            bool releasesRoot =
                parts.Length == 3 &&
                String.Equals(
                    parts[2],
                    "releases",
                    StringComparison.OrdinalIgnoreCase);

            if (!repositoryRoot && !releasesRoot)
            {
                return false;
            }

            owner = parts[0];
            repository = parts[1];

            if (repository.EndsWith(
                ".git",
                StringComparison.OrdinalIgnoreCase))
            {
                repository = repository.Substring(
                    0,
                    repository.Length - 4);
            }

            return owner.Length > 0 &&
                   repository.Length > 0;
        }

        private string TryGetGithubReleaseAssetUrl(
            string apiUrl)
        {
            ReportProgress(
                "Checking GitHub release metadata.",
                4);

            string json;

            try
            {
                json = DownloadString(apiUrl);
            }
            catch (WebException ex)
            {
                HttpWebResponse response =
                    ex.Response as HttpWebResponse;

                if (response != null)
                {
                    using (response)
                    {
                        if (response.StatusCode ==
                            HttpStatusCode.NotFound)
                        {
                            return "";
                        }
                    }
                }

                throw;
            }

            JavaScriptSerializer serializer =
                new JavaScriptSerializer();

            serializer.MaxJsonLength = 8 * 1024 * 1024;

            Dictionary<string, object> release =
                serializer.DeserializeObject(json)
                as Dictionary<string, object>;

            if (release == null)
            {
                throw new InvalidDataException(
                    "Invalid GitHub release metadata.");
            }

            object assetsObject;

            if (!release.TryGetValue(
                "assets",
                out assetsObject))
            {
                return "";
            }

            IEnumerable assets =
                assetsObject as IEnumerable;

            if (assets == null)
            {
                return "";
            }

            List<string> candidates =
                new List<string>();

            foreach (object assetObject in assets)
            {
                Dictionary<string, object> asset =
                    assetObject as Dictionary<string, object>;

                if (asset == null)
                {
                    continue;
                }

                object urlObject;

                if (!asset.TryGetValue(
                    "browser_download_url",
                    out urlObject))
                {
                    continue;
                }

                string url = urlObject as string;

                Uri uri;

                if (!Uri.TryCreate(
                    url,
                    UriKind.Absolute,
                    out uri))
                {
                    continue;
                }

                if (uri.Scheme != Uri.UriSchemeHttps)
                {
                    continue;
                }

                string extension =
                    Path.GetExtension(uri.AbsolutePath);

                if (IsSupportedArchiveExtension(extension))
                {
                    candidates.Add(uri.AbsoluteUri);
                }
            }

            if (candidates.Count == 0)
            {
                return "";
            }

            // Prefer Windows-specific packages when available.

            foreach (string candidate in candidates)
            {
                string filename = Path.GetFileName(
                    new Uri(candidate).AbsolutePath);

                if (filename.IndexOf(
                    "windows",
                    StringComparison.OrdinalIgnoreCase) >= 0 ||
                    filename.IndexOf(
                    "win64",
                    StringComparison.OrdinalIgnoreCase) >= 0 ||
                    filename.IndexOf(
                    "win32",
                    StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return candidate;
                }
            }

            return candidates[0];
        }

        #endregion

        #region HTTP Download Services

        private HttpWebRequest CreateRequest(
            Uri uri,
            string accept)
        {
            HttpWebRequest request =
                (HttpWebRequest)WebRequest.Create(uri);

            request.Method = "GET";
            request.UserAgent = UserAgentText;
            request.Accept = accept;

            request.Headers[
                HttpRequestHeader.AcceptEncoding] = "identity";

            request.Headers[
                HttpRequestHeader.CacheControl] = "no-cache";

            request.AllowAutoRedirect = false;
            request.Timeout = TimeoutMilliseconds;
            request.ReadWriteTimeout = TimeoutMilliseconds;
            request.KeepAlive = false;

            return request;
        }

        /// <summary>
        /// Opens an HTTP response while validating redirects
        /// and enforcing secure HTTPS connections.
        /// </summary>
        /// <param name="uri">The requested download URI.</param>
        /// <param name="accept">The accepted content types.</param>
        /// <returns>The HTTP response, owned by the caller.</returns>
        private HttpWebResponse OpenResponse(
            Uri uri,
            string accept)
        {
            const int maximumRedirects = 10;

            for (int i = 0; i <= maximumRedirects; i++)
            {
                HttpWebRequest request =
                    CreateRequest(uri, accept);

                HttpWebResponse response =
                    (HttpWebResponse)request.GetResponse();

                int status = (int)response.StatusCode;

                if (status == 301 ||
                    status == 302 ||
                    status == 303 ||
                    status == 307 ||
                    status == 308)
                {
                    string location = response.Headers[
                        HttpResponseHeader.Location];

                    response.Close();

                    if (String.IsNullOrWhiteSpace(location))
                    {
                        throw new InvalidDataException(
                            "Invalid HTTP redirect.");
                    }

                    uri = CreateDownloadUri(
                        new Uri(uri, location).AbsoluteUri);

                    continue;
                }

                if (status < 200 || status >= 300)
                {
                    response.Close();

                    throw new WebException(
                        "Unexpected HTTP status: " +
                        status.ToString(
                            CultureInfo.InvariantCulture));
                }

                return response;
            }

            throw new WebException(
                "Maximum HTTP redirects exceeded.");
        }

        private string DownloadString(string urlText)
        {
            Uri uri = CreateDownloadUri(urlText);

            using (HttpWebResponse response =
                OpenResponse(
                    uri,
                    "application/vnd.github+json"))
            {
                using (Stream stream =
                    response.GetResponseStream())
                {
                    if (stream == null)
                    {
                        throw new IOException(
                            "The server returned no response stream.");
                    }

                    using (MemoryStream buffer =
                        new MemoryStream())
                    {
                        byte[] data = new byte[BufferSize];
                        int read;

                        while ((read = stream.Read(
                            data, 0, data.Length)) > 0)
                        {
                            if (buffer.Length + read >
                                8L * 1024L * 1024L)
                            {
                                throw new InvalidDataException(
                                    "Release metadata is too large.");
                            }

                            buffer.Write(data, 0, read);
                        }

                        return Encoding.UTF8.GetString(
                            buffer.ToArray());
                    }
                }
            }
        }

        private void DownloadFileStreamed(
            Uri downloadUri,
            string outputPath)
        {
            using (HttpWebResponse response =
                OpenResponse(
                    downloadUri,
                    "application/octet-stream, application/zip, */*"))
            {
                long totalBytes = response.ContentLength;
                long receivedBytes = 0;

                if (totalBytes > MaximumDownloadBytes)
                {
                    throw new InvalidDataException(
                        "The plugin package exceeds the download limit.");
                }

                byte[] buffer = new byte[BufferSize];

                Stopwatch reportTimer =
                    Stopwatch.StartNew();

                int lastProgress = -1;

                using (Stream responseStream =
                    response.GetResponseStream())
                {
                    if (responseStream == null)
                    {
                        throw new IOException(
                            "The server returned no download stream.");
                    }

                    using (FileStream fileStream =
                        new FileStream(
                            outputPath,
                            FileMode.CreateNew,
                            FileAccess.Write,
                            FileShare.None))
                    {
                        int bytesRead;

                        while ((bytesRead =
                            responseStream.Read(
                                buffer,
                                0,
                                buffer.Length)) > 0)
                        {
                            receivedBytes += bytesRead;

                            if (receivedBytes >
                                MaximumDownloadBytes)
                            {
                                throw new InvalidDataException(
                                    "The download exceeded its size limit.");
                            }

                            fileStream.Write(
                                buffer,
                                0,
                                bytesRead);

                            int progress =
                                CalculateDownloadProgress(
                                    receivedBytes,
                                    totalBytes);

                            if (progress != lastProgress ||
                                reportTimer.ElapsedMilliseconds >= 500)
                            {
                                ReportDownloadProgress(
                                    receivedBytes,
                                    totalBytes,
                                    progress);

                                lastProgress = progress;
                                reportTimer.Restart();
                            }
                        }

                        fileStream.Flush(true);
                    }
                }

                if (totalBytes >= 0 &&
                    receivedBytes != totalBytes)
                {
                    throw new EndOfStreamException(
                        "The downloaded package is incomplete.");
                }

                ReportDownloadProgress(
                    receivedBytes,
                    totalBytes,
                    55);
            }
        }

        #endregion

        #region Download Progress

        private static int CalculateDownloadProgress(
            long receivedBytes,
            long totalBytes)
        {
            if (totalBytes <= 0)
            {
                return 10;
            }

            double fraction = Math.Min(
                1.0,
                (double)receivedBytes / totalBytes);

            return 5 + (int)Math.Floor(
                fraction * 50.0);
        }

        private void ReportDownloadProgress(
            long receivedBytes,
            long totalBytes,
            int progress)
        {
            string status =
                "Downloading plugin package: " +
                FormatBytes(receivedBytes);

            if (totalBytes > 0)
            {
                status += " / " + FormatBytes(totalBytes);
            }
            else
            {
                status += " received";
            }

            EventHandler<clsPluginProgressEventArgs> handler =
                ProgressChanged;

            if (handler != null)
            {
                handler(
                    this,
                    new clsPluginProgressEventArgs(
                        "Downloading Plugin",
                        status,
                        progress,
                        receivedBytes,
                        totalBytes));
            }
        }

        private void ReportProgress(
            string status,
            int progress)
        {
            EventHandler<clsPluginProgressEventArgs> handler =
                ProgressChanged;

            if (handler != null)
            {
                handler(
                    this,
                    new clsPluginProgressEventArgs(
                        "Downloading Plugin",
                        status,
                        progress));
            }
        }

        public static string FormatBytes(long byteCount)
        {
            double value = byteCount;

            if (value >= 1073741824.0)
            {
                return (value / 1073741824.0).ToString(
                    "0.00",
                    CultureInfo.InvariantCulture) + " GB";
            }

            if (value >= 1048576.0)
            {
                return (value / 1048576.0).ToString(
                    "0.00",
                    CultureInfo.InvariantCulture) + " MB";
            }

            if (value >= 1024.0)
            {
                return (value / 1024.0).ToString(
                    "0.00",
                    CultureInfo.InvariantCulture) + " KB";
            }

            return byteCount.ToString(
                CultureInfo.InvariantCulture) + " bytes";
        }

        #endregion

        #region Archive Validation

        public static bool IsSupportedArchiveExtension(
            string extension)
        {
            extension = (extension ?? "")
                .Trim()
                .ToLowerInvariant();

            return extension == ".zip" ||
                   extension == ".7z" ||
                   extension == ".rar";
        }

        public static string DetectArchiveExtension(
            string filePath)
        {
            if (!File.Exists(filePath))
            {
                return "";
            }

            byte[] header = new byte[8];
            int length;

            using (FileStream stream =
                new FileStream(
                    filePath,
                    FileMode.Open,
                    FileAccess.Read,
                    FileShare.Read))
            {
                length = stream.Read(
                    header,
                    0,
                    header.Length);
            }

            // ZIP signatures.

            if (length >= 4 &&
                header[0] == 0x50 &&
                header[1] == 0x4B)
            {
                if ((header[2] == 0x03 &&
                     header[3] == 0x04) ||
                    (header[2] == 0x05 &&
                     header[3] == 0x06) ||
                    (header[2] == 0x07 &&
                     header[3] == 0x08))
                {
                    return ".zip";
                }
            }

            // 7-Zip signature.

            if (length >= 6 &&
                header[0] == 0x37 &&
                header[1] == 0x7A &&
                header[2] == 0xBC &&
                header[3] == 0xAF &&
                header[4] == 0x27 &&
                header[5] == 0x1C)
            {
                return ".7z";
            }

            // RAR4 and RAR5 signatures.

            if (length >= 7 &&
                header[0] == 0x52 &&
                header[1] == 0x61 &&
                header[2] == 0x72 &&
                header[3] == 0x21 &&
                header[4] == 0x1A &&
                header[5] == 0x07)
            {
                if (header[6] == 0x00)
                {
                    return ".rar";
                }

                if (length >= 8 &&
                    header[6] == 0x01 &&
                    header[7] == 0x00)
                {
                    return ".rar";
                }
            }

            return "";
        }

        public static bool IsSupportedPluginPackage(
            string filePath)
        {
            return DetectArchiveExtension(filePath).Length > 0;
        }

        public static bool IsZipFile(string filePath)
        {
            return DetectArchiveExtension(filePath) == ".zip";
        }

        #endregion

        #region Package Hash Verification

        public static string CalculateSHA256(string filePath)
        {
            using (SHA256 algorithm = SHA256.Create())
            {
                using (FileStream stream = File.OpenRead(filePath))
                {
                    byte[] hash = algorithm.ComputeHash(stream);

                    StringBuilder builder =
                        new StringBuilder(hash.Length * 2);

                    foreach (byte value in hash)
                    {
                        builder.Append(
                            value.ToString(
                                "x2",
                                CultureInfo.InvariantCulture));
                    }

                    return builder.ToString();
                }
            }
        }

        public static void ValidatePackageHash(
            string filePath,
            string expectedHash)
        {
            expectedHash = (expectedHash ?? "")
                .Replace("-", "")
                .Trim();

            if (!System.Text.RegularExpressions.Regex.IsMatch(
                expectedHash,
                @"^[a-fA-F0-9]{64}$"))
            {
                throw new ArgumentException(
                    "A valid SHA-256 hash is required.",
                    "expectedHash");
            }

            string actualHash =
                CalculateSHA256(filePath);

            if (!String.Equals(
                actualHash,
                expectedHash,
                StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidDataException(
                    "Plugin package SHA-256 verification failed.");
            }
        }

        #endregion

        #region Security and Filename Utilities

        public static void ConfigureSecureProtocol()
        {
            // TLS 1.2 numeric constant for compatibility with
            // the original .NET Framework 4.0 reference assemblies.
            //
            // Requires a runtime and operating system supporting
            // TLS 1.2.

            ServicePointManager.SecurityProtocol =
                (SecurityProtocolType)3072;
        }

        private static Uri CreateDownloadUri(string urlText)
        {
            Uri uri;

            if (!Uri.TryCreate(
                (urlText ?? "").Trim(),
                UriKind.Absolute,
                out uri))
            {
                throw new ArgumentException(
                    "Invalid plugin download URL.");
            }

            if (uri.Scheme != Uri.UriSchemeHttps)
            {
                throw new InvalidOperationException(
                    "Plugin downloads require HTTPS.");
            }

            if (!String.IsNullOrEmpty(uri.UserInfo))
            {
                throw new InvalidOperationException(
                    "Credentials embedded in download URLs " +
                    "are not supported.");
            }

            return uri;
        }

        private static string SanitizeFileName(string filename)
        {
            filename = Path.GetFileName(filename ?? "");

            foreach (char invalid in
                Path.GetInvalidFileNameChars())
            {
                filename = filename.Replace(invalid, '_');
            }

            filename = filename.Trim().TrimEnd('.');

            if (filename.Length == 0)
            {
                filename = "plugin.zip";
            }

            string deviceName = filename.Split('.')[0];

            if (System.Text.RegularExpressions.Regex.IsMatch(
                deviceName,
                @"^(CON|PRN|AUX|NUL|COM[1-9]|LPT[1-9])$",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase))
            {
                filename = "_" + filename;
            }

            return filename;
        }

        #endregion
    }
}