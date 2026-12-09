// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Threading;
using Odyssey.Classes.Systems.Resources;
namespace Odyssey.Classes.Systems.Repositories
{
    public sealed partial class GithubRepositoryClient
    {
        /// <summary>Streams an explicitly selected release asset/source ZIP to a new file, or a backed-up replacement. Size/digest/cancellation/stale-destination failures preserve the original. Nothing is extracted or executed.</summary>
        public GithubDownloadResult Download(GithubAsset asset,string destination,bool overwrite,Action<string> ensureWritableOutput,CancellationToken cancellation,Action<long,long> progress = null)
        {
            if (asset == null) throw new ArgumentNullException("asset"); string originalUrl = PublicUrl(asset.Url); bool source = originalUrl.StartsWith(RepositoryUrl+"/archive/refs/heads/",StringComparison.OrdinalIgnoreCase);
            if (!source && !originalUrl.StartsWith(RepositoryUrl+"/releases/download/",StringComparison.OrdinalIgnoreCase)) throw new ArgumentException("Choose a release asset from this repository or its generated source archive.");
            if (asset.Size > 256L*1024*1024 || asset.Size < (source ? -1 : 0)) throw new ArgumentException("Downloads are limited to 256 MiB and release assets require a valid byte size.");
            string expectedHash = null; if (!String.IsNullOrWhiteSpace(asset.Digest)) { if (!asset.Digest.StartsWith("sha256:",StringComparison.OrdinalIgnoreCase) || asset.Digest.Length != 71 || !asset.Digest.Substring(7).All(Uri.IsHexDigit)) throw new InvalidDataException("The release supplies an unsupported or invalid digest. No download was started."); expectedHash = asset.Digest.Substring(7); }
            cancellation.ThrowIfCancellationRequested(); string full = Path.GetFullPath(destination),directory = Path.GetDirectoryName(full); ResourceImportService.NoLinks(full); if (ensureWritableOutput != null) ensureWritableOutput(full); if (!overwrite && File.Exists(full)) throw new IOException("The destination already exists. Choose another name or explicitly replace it."); string original = FileStamp(full,cancellation);
            Directory.CreateDirectory(directory); string temporary = Path.Combine(directory,".odyssey-download-"+Guid.NewGuid().ToString("N")+".tmp"); long total = 0; string actual;
            try {
                using (var response = transport.Get(new Uri(originalUrl),cancellation)) {
                    GithubHttpTransport.CheckUri(response.ResponseUri); if (response.StatusCode < 200 || response.StatusCode >= 300) { ObserveRate(response); throw RequestError(response,""); }
                    using (var output = new FileStream(temporary,FileMode.CreateNew,FileAccess.Write,FileShare.None)) using (var sha = SHA256.Create()) {
                        var buffer = new byte[65536]; int count; while ((count = response.Body.Read(buffer,0,buffer.Length)) > 0) { cancellation.ThrowIfCancellationRequested(); if (total+count > 256L*1024*1024 || asset.Size >= 0 && total+count > asset.Size) throw new InvalidDataException("Download exceeded its expected size; the destination was not changed."); output.Write(buffer,0,count); sha.TransformBlock(buffer,0,count,buffer,0); total += count; if (progress != null) progress(total,asset.Size); }
                        sha.TransformFinalBlock(new byte[0],0,0); actual = BitConverter.ToString(sha.Hash).Replace("-",""); output.Flush(true);
                    }
                }
                cancellation.ThrowIfCancellationRequested(); if (asset.Size >= 0 && total != asset.Size) throw new InvalidDataException("Download ended at "+total+" bytes; the API advertised "+asset.Size+". The destination was not changed.");
                if (expectedHash != null && !expectedHash.Equals(actual,StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException("Downloaded bytes do not match GitHub's SHA-256 digest. The destination was not changed.");
                if (source) using (var reader = new BinaryReader(File.OpenRead(temporary))) { byte[] prefix = reader.ReadBytes(4); if (prefix.Length != 4 || prefix[0] != 80 || prefix[1] != 75 || !(prefix[2] == 3 && prefix[3] == 4 || prefix[2] == 5 && prefix[3] == 6)) throw new InvalidDataException("GitHub did not return a ZIP source archive; the destination was not changed."); }
                ResourceImportService.NoLinks(full); if (ensureWritableOutput != null) ensureWritableOutput(full); if (FileStamp(full,cancellation) != original) throw new IOException("The destination changed while downloading. Its current contents were preserved; retry with another filename."); cancellation.ThrowIfCancellationRequested(); string backup = null;
                if (original != null) { backup = full+"."+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss")+"-"+Guid.NewGuid().ToString("N")+".bak"; File.Replace(temporary,full,backup); } else File.Move(temporary,full);
                return new GithubDownloadResult { Path = full,Bytes = total,Sha256 = actual,DigestVerified = expectedHash != null,BackupPath = backup };
            } catch (IOException) { cancellation.ThrowIfCancellationRequested(); throw; } catch (System.Net.WebException e) { cancellation.ThrowIfCancellationRequested(); throw new IOException("Download connection ended: "+e.Status+". The destination was not changed.",e); }
            finally { if (File.Exists(temporary)) File.Delete(temporary); }
        }
        private static string FileStamp(string path,CancellationToken token)
        {
            if (!File.Exists(path)) return null; ResourceImportService.NoLinks(path); var info = new FileInfo(path); if (info.Length > 256L*1024*1024) throw new IOException("Existing download destinations are limited to 256 MiB; choose another filename.");
            using (var stream = new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read)) using (var sha = SHA256.Create()) { var buffer = new byte[65536]; int count; while ((count = stream.Read(buffer,0,buffer.Length)) > 0) { token.ThrowIfCancellationRequested(); sha.TransformBlock(buffer,0,count,buffer,0); } sha.TransformFinalBlock(new byte[0],0,0); return info.Length+"|"+info.LastWriteTimeUtc.Ticks+"|"+info.CreationTimeUtc.Ticks+"|"+BitConverter.ToString(sha.Hash); }
        }
    }
}
