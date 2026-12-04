// Odyssey SDK: clsImageExtraction.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.IO;
using System.Collections.Generic;
using Odyssey.Classes.Systems.FileFormats.Media;

namespace Odyssey.Classes.Systems.Texture.Extraction
{
    /// <summary>Provides image extraction functionality in the Odyssey.Classes.Systems.Texture.Extraction namespace.</summary>
    public class clsImageExtraction
    {
        #region Batch Extraction

        /// <summary>Extracts texture batch.</summary>
        /// <param name="startNode">The start node value.</param>
        /// <param name="tpcNodes">The tpc nodes value.</param>
        /// <param name="count">The count value.</param>
        /// <param name="exportFormat">The export format value.</param>
        /// <param name="outputPath">The destination file path. Check this overload&apos;s overwrite behaviour before using an existing file.</param>
        /// <param name="resourceLoader">The resource loader callback.</param>
        /// <param name="progressCallback">The progress callback callback. The default is null.</param>
        /// <param name="overwrite">Whether an existing output may be replaced. The default is true.</param>
        /// <returns>The value of <c>result</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: tpcNodes; resourceLoader.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: The texture resource list is empty.; An output path is required..</exception>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: count.</exception>
        /// <exception cref="InvalidDataException">An explicit check fails: The texture resource entry is null.; No texture resource data was returned..</exception>
        /// <exception cref="IOException">An explicit check fails: The output file already exists..</exception>
        public static TextureBatchResult ExtractTextureBatch(
            TextureResourceEntry startNode,
            IList<TextureResourceEntry> tpcNodes,
            int count,
            string exportFormat,
            string outputPath,
            Func<TextureResourceEntry, byte[]> resourceLoader,
            Action<TextureExtractionProgress> progressCallback = null,
            bool overwrite = true)
        {
            if (tpcNodes == null)
            {
                throw new ArgumentNullException("tpcNodes");
            }

            if (tpcNodes.Count == 0)
            {
                throw new ArgumentException(
                    "The texture resource list is empty.",
                    "tpcNodes");
            }

            if (count <= 0)
            {
                throw new ArgumentOutOfRangeException("count");
            }

            if (resourceLoader == null)
            {
                throw new ArgumentNullException("resourceLoader");
            }

            if (string.IsNullOrWhiteSpace(outputPath))
            {
                throw new ArgumentException(
                    "An output path is required.",
                    "outputPath");
            }

            string format = NormalizeFormat(exportFormat);
            string extension = GetExportExtension(format);

            TextureBatchResult result = new TextureBatchResult();

            result.RequestedCount = count;
            result.ExportFormat = format;
            result.OutputPath = Path.GetFullPath(outputPath);

            int startIndex = tpcNodes.IndexOf(startNode);

            if (startIndex < 0)
            {
                startIndex = 0;
            }

            if (count > 1)
            {
                Directory.CreateDirectory(result.OutputPath);
            }

            for (int i = 0; i < count; i++)
            {
                int index = (int)(
                    ((long)startIndex + i) % tpcNodes.Count);

                TextureResourceEntry currentNode =
                    tpcNodes[index];

                TextureExtractionResult entryResult =
                    new TextureExtractionResult();

                entryResult.Resource = currentNode;

                try
                {
                    if (currentNode == null)
                    {
                        throw new InvalidDataException(
                            "The texture resource entry is null.");
                    }

                    string finalOutputPath = result.OutputPath;

                    if (count > 1)
                    {
                        ValidateResourceName(currentNode.ResRef);

                        finalOutputPath = Path.Combine(
                            result.OutputPath,
                            currentNode.ResRef + "." + extension);
                    }

                    entryResult.OutputPath = finalOutputPath;

                    if (!overwrite && File.Exists(finalOutputPath))
                    {
                        throw new IOException(
                            "The output file already exists.");
                    }

                    byte[] data = resourceLoader(currentNode);

                    if (data == null || data.Length == 0)
                    {
                        throw new InvalidDataException(
                            "No texture resource data was returned.");
                    }

                    ExportTPC(
                        data,
                        finalOutputPath,
                        format);

                    entryResult.Success = true;
                }
                catch (Exception exception)
                {
                    entryResult.Success = false;
                    entryResult.Error = exception;
                }

                result.Entries.Add(entryResult);

                if (progressCallback != null)
                {
                    TextureExtractionProgress progress =
                        new TextureExtractionProgress();

                    progress.CurrentIndex = i + 1;
                    progress.TotalCount = count;
                    progress.ExportedCount = result.ExportedCount;
                    progress.FailedCount = result.FailedCount;
                    progress.Resource = currentNode;
                    progress.Result = entryResult;

                    progressCallback(progress);
                }
            }

            return result;
        }

        #endregion

        #region Individual Texture Extraction

        /// <summary>Exports tpc.</summary>
        /// <param name="tpcData">The tpc data bytes.</param>
        /// <param name="outputPath">The destination file path. Check this overload&apos;s overwrite behaviour before using an existing file.</param>
        /// <param name="exportFormat">The export format value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: tpcData.</exception>
        /// <exception cref="InvalidDataException">An explicit check fails: The TPC resource contains no data..</exception>
        /// <exception cref="ArgumentException">An explicit check fails: An output path is required..</exception>
        public static void ExportTPC(
            byte[] tpcData,
            string outputPath,
            string exportFormat)
        {
            if (tpcData == null)
            {
                throw new ArgumentNullException("tpcData");
            }

            if (tpcData.Length == 0)
            {
                throw new InvalidDataException(
                    "The TPC resource contains no data.");
            }

            if (string.IsNullOrWhiteSpace(outputPath))
            {
                throw new ArgumentException(
                    "An output path is required.",
                    "outputPath");
            }

            string format = NormalizeFormat(exportFormat);

            string fullPath = Path.GetFullPath(outputPath);

            string outputDirectory =
                Path.GetDirectoryName(fullPath);

            if (!string.IsNullOrEmpty(outputDirectory))
            {
                Directory.CreateDirectory(outputDirectory);
            }

            // Preserve the original TPC resource without decoding.

            if (format == "TPC")
            {
                File.WriteAllBytes(fullPath, tpcData);
                return;
            }

            // Decode and convert the texture.

            clsImageSystem imageSystem =
                new clsImageSystem();

            imageSystem.SetupTPCData(
                tpcData,
                Path.GetFileNameWithoutExtension(fullPath));

            imageSystem.DecodeImage();

            imageSystem.ExportImage(
                fullPath,
                format);
        }

        #endregion

        #region Format Utilities

        /// <summary>Gets export extension.</summary>
        /// <param name="exportFormat">The export format value.</param>
        /// <returns>The value of <c>NormalizeFormat(exportFormat) .ToLowerInvariant()</c>.</returns>
        public static string GetExportExtension(
            string exportFormat)
        {
            return NormalizeFormat(exportFormat)
                .ToLowerInvariant();
        }

        /// <summary>Evaluates the IsSupportedExportFormat predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="exportFormat">The export format value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static bool IsSupportedExportFormat(
            string exportFormat)
        {
            if (string.IsNullOrWhiteSpace(exportFormat))
            {
                return false;
            }

            switch (exportFormat.Trim()
                .TrimStart('.')
                .ToUpperInvariant())
            {
                case "TPC":
                case "TGA":
                case "PNG":
                case "JPG":
                case "JPEG":
                case "TXI":
                    return true;

                default:
                    return false;
            }
        }

        /// <summary>Normalizes format.</summary>
        /// <param name="exportFormat">The export format value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="NotSupportedException">An explicit validation or operation check in this member fails.</exception>
        private static string NormalizeFormat(
            string exportFormat)
        {
            if (!IsSupportedExportFormat(exportFormat))
            {
                throw new NotSupportedException(
                    "Unsupported texture export format: " +
                    exportFormat);
            }

            string format = exportFormat
                .Trim()
                .TrimStart('.')
                .ToUpperInvariant();

            if (format == "JPEG")
            {
                return "JPG";
            }

            return format;
        }

        /// <summary>Validates resource name.</summary>
        /// <param name="resourceName">The resource name value.</param>
        /// <exception cref="InvalidDataException">An explicit check fails: The resource name is empty..</exception>
        private static void ValidateResourceName(
            string resourceName)
        {
            if (string.IsNullOrWhiteSpace(resourceName))
            {
                throw new InvalidDataException(
                    "The resource name is empty.");
            }

            if (resourceName == "." ||
                resourceName == ".." ||
                resourceName.IndexOfAny(
                    Path.GetInvalidFileNameChars()) >= 0 ||
                resourceName.IndexOf('/') >= 0 ||
                resourceName.IndexOf('\\') >= 0)
            {
                throw new InvalidDataException(
                    "Invalid texture resource name: " +
                    resourceName);
            }
        }

        #endregion
    }
}
