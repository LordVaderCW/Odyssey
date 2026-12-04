using System;
using System.Collections;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Odyssey.Classes.Global.Shared
{
    public class Utils
    {
        #region Constants

        private static readonly Encoding ScriptEncoding =
            Encoding.ASCII;

        #endregion

        #region Array Management

        public static Array CopyArray(
            Array sourceArray,
            Array destinationArray)
        {
            if (sourceArray == null)
            {
                return destinationArray;
            }

            if (sourceArray.Length == 0)
            {
                return destinationArray;
            }

            if (destinationArray == null)
            {
                throw new ArgumentNullException("destinationArray");
            }

            if (sourceArray.Rank != destinationArray.Rank)
            {
                throw new RankException(
                    "Source and destination arrays must have the same rank.");
            }

            int rank = sourceArray.Rank;

            for (int i = 0; i < rank; i++)
            {
                if (sourceArray.GetLowerBound(i) != 0 ||
                    destinationArray.GetLowerBound(i) != 0)
                {
                    throw new NotSupportedException(
                        "Only zero-based arrays are supported.");
                }
            }

            if (rank == 1)
            {
                Array.Copy(
                    sourceArray,
                    destinationArray,
                    Math.Min(
                        sourceArray.Length,
                        destinationArray.Length));

                return destinationArray;
            }

            // Only the final dimension may be resized.

            for (int i = 0; i < rank - 1; i++)
            {
                if (sourceArray.GetLength(i) !=
                    destinationArray.GetLength(i))
                {
                    throw new ArrayTypeMismatchException(
                        "Only the final array dimension may be resized.");
                }
            }

            int sourceLastLength =
                sourceArray.GetLength(rank - 1);

            int destinationLastLength =
                destinationArray.GetLength(rank - 1);

            int copyLength = Math.Min(
                sourceLastLength,
                destinationLastLength);

            if (copyLength == 0)
            {
                return destinationArray;
            }

            int blockCount =
                sourceArray.Length / sourceLastLength;

            for (int i = 0; i < blockCount; i++)
            {
                Array.Copy(
                    sourceArray,
                    i * sourceLastLength,
                    destinationArray,
                    i * destinationLastLength,
                    copyLength);
            }

            return destinationArray;
        }

        #endregion

        #region Script Resource Management

        public static ScriptResource LoadScript(
            string scriptName,
            string editingFilePath,
            int kotorVersionIndex,
            Func<int, string, byte[]> resourceLoader = null)
        {
            if (string.IsNullOrWhiteSpace(scriptName))
            {
                throw new ArgumentException(
                    "A script name must be specified.",
                    "scriptName");
            }

            if (string.IsNullOrWhiteSpace(editingFilePath))
            {
                throw new ArgumentException(
                    "An editing file path must be specified.",
                    "editingFilePath");
            }

            scriptName = NormalizeScriptName(scriptName);

            string scriptFilename = scriptName + ".nss";

            string directoryPath = Path.GetDirectoryName(
                Path.GetFullPath(editingFilePath));

            string scriptFilePath = Path.Combine(
                directoryPath,
                scriptFilename);

            ScriptResource resource = new ScriptResource();

            resource.ResRef = scriptName;
            resource.Filename = scriptFilename;
            resource.FilePath = scriptFilePath;
            resource.KotorVersionIndex = kotorVersionIndex;

            // Local module resources take precedence over
            // standard game resources.

            if (File.Exists(scriptFilePath))
            {
                resource.Source = File.ReadAllText(
                    scriptFilePath,
                    ScriptEncoding);

                resource.IsGameResource = false;

                return resource;
            }

            // Attempt to resolve the script through the
            // supplied game resource loader.

            if (resourceLoader != null)
            {
                byte[] resourceData = resourceLoader(
                    kotorVersionIndex,
                    scriptName);

                if (resourceData != null)
                {
                    resource.Source =
                        ScriptEncoding.GetString(resourceData);

                    resource.IsGameResource = true;

                    return resource;
                }
            }

            throw new FileNotFoundException(
                "The script " + scriptFilename +
                " could not be located as a local file " +
                "or standard game resource.",
                scriptFilePath);
        }

        public static void SaveScript(ScriptResource resource)
        {
            if (resource == null)
            {
                throw new ArgumentNullException("resource");
            }

            if (string.IsNullOrWhiteSpace(resource.FilePath))
            {
                throw new ArgumentException(
                    "The script resource has no valid file path.",
                    "resource");
            }

            SaveScript(
                resource.FilePath,
                resource.Source);

            resource.IsGameResource = false;
        }

        public static void SaveScript(
            string filePath,
            string source)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException(
                    "A script file path must be specified.",
                    "filePath");
            }

            if (!string.Equals(
                Path.GetExtension(filePath),
                ".nss",
                StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException(
                    "The script file must have an .nss extension.",
                    "filePath");
            }

            string fullPath = Path.GetFullPath(filePath);

            string directoryPath =
                Path.GetDirectoryName(fullPath);

            if (!Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
            }

            File.WriteAllText(
                fullPath,
                source ?? string.Empty,
                ScriptEncoding);
        }

        public static bool ScriptExists(
            string scriptName,
            string editingFilePath)
        {
            if (string.IsNullOrWhiteSpace(scriptName) ||
                string.IsNullOrWhiteSpace(editingFilePath))
            {
                return false;
            }

            string normalizedName =
                NormalizeScriptName(scriptName);

            string directoryPath = Path.GetDirectoryName(
                Path.GetFullPath(editingFilePath));

            string scriptFilePath = Path.Combine(
                directoryPath,
                normalizedName + ".nss");

            return File.Exists(scriptFilePath);
        }

        #endregion

        #region Script Name Management

        public static string NormalizeScriptName(
            string scriptName)
        {
            if (string.IsNullOrWhiteSpace(scriptName))
            {
                throw new ArgumentException(
                    "A script name must be specified.",
                    "scriptName");
            }

            scriptName = scriptName.Trim();

            if (scriptName.EndsWith(
                ".nss",
                StringComparison.OrdinalIgnoreCase))
            {
                scriptName = scriptName.Substring(
                    0,
                    scriptName.Length - 4);
            }

            if (string.IsNullOrWhiteSpace(scriptName))
            {
                throw new ArgumentException(
                    "The script name is empty.",
                    "scriptName");
            }

            if (scriptName.IndexOfAny(
                Path.GetInvalidFileNameChars()) >= 0 ||
                scriptName.IndexOf('/') >= 0 ||
                scriptName.IndexOf('\\') >= 0 ||
                scriptName == "." ||
                scriptName == "..")
            {
                throw new ArgumentException(
                    "The script name contains invalid characters.",
                    "scriptName");
            }

            return scriptName;
        }

        #endregion
    }

    [Serializable]
    public class ScriptResource
    {
        #region Properties

        public string ResRef { get; set; }

        public string Filename { get; set; }

        public string FilePath { get; set; }

        public string Source { get; set; }

        public int KotorVersionIndex { get; set; }

        public bool IsGameResource { get; set; }

        #endregion

        #region Constructors

        public ScriptResource()
        {
            this.ResRef = string.Empty;
            this.Filename = string.Empty;
            this.FilePath = string.Empty;
            this.Source = string.Empty;
            this.KotorVersionIndex = -1;
            this.IsGameResource = false;
        }

        #endregion

        #region Overrides

        public override string ToString()
        {
            return this.Source ?? string.Empty;
        }

        #endregion

    }


}


