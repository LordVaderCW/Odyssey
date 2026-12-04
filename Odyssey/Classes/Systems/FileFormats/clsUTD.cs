using System.IO;

namespace Odyssey.Classes.Systems.FileFormats
{
    /// <summary>
    /// Provides reading and editing of UTD
    /// door template resources.
    /// </summary>
    public class clsUTD : clsGFF
    {
        #region Constants

        public const int ResourceType = 2042;

        public const string ResourceExtension = "utd";
        public const string ResourceSignature = "UTD ";

        #endregion

        #region Constructors

        /// <summary>
        /// Creates an empty door resource.
        /// </summary>
        public clsUTD(int KotorVerIndex)
            : base(KotorVerIndex)
        {
            KotorVersionIndex = KotorVerIndex;
        }

        /// <summary>
        /// Loads a door resource from a file stream.
        /// </summary>
        public clsUTD(
            FileStream fs,
            int KotorVerIndex)
            : base(fs, KotorVerIndex, true)
        {
        }

        /// <summary>
        /// Loads a door resource from binary data.
        /// </summary>
        public clsUTD(
            byte[] bytes,
            int KotorVerIndex)
            : base(bytes, KotorVerIndex, true)
        {
        }

        /// <summary>
        /// Loads a door resource from a file.
        /// </summary>
        public clsUTD(
            string filePath,
            int KotorVerIndex)
            : base(filePath, KotorVerIndex, true)
        {
        }

        #endregion
    }
}