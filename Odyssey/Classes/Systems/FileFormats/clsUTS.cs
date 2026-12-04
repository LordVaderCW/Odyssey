using System.IO;

namespace Odyssey.Classes.Systems.FileFormats
{
    /// <summary>
    /// Provides reading and editing of UTS
    /// sound template resources.
    /// </summary>
    public class clsUTS : clsGFF
    {
        #region Constants

        public const int ResourceType = 2035;

        public const string ResourceExtension = "uts";
        public const string ResourceSignature = "UTS ";

        #endregion

        #region Constructors

        /// <summary>
        /// Creates an empty sound template resource.
        /// </summary>
        public clsUTS(int KotorVerIndex)
            : base(KotorVerIndex)
        {
            KotorVersionIndex = KotorVerIndex;
        }

        /// <summary>
        /// Loads a sound template from a file stream.
        /// </summary>
        public clsUTS(
            FileStream fs,
            int KotorVerIndex)
            : base(fs, KotorVerIndex, true)
        {
        }

        /// <summary>
        /// Loads a sound template from binary data.
        /// </summary>
        public clsUTS(
            byte[] bytes,
            int KotorVerIndex)
            : base(bytes, KotorVerIndex, true)
        {
        }

        /// <summary>
        /// Loads a sound template from a file.
        /// </summary>
        public clsUTS(
            string filePath,
            int KotorVerIndex)
            : base(filePath, KotorVerIndex, true)
        {
        }

        #endregion
    }
}