using System.IO;

namespace Odyssey.Classes.Systems.FileFormats
{
    /// <summary>
    /// Provides reading and editing of UTT
    /// trigger template resources.
    /// </summary>
    public class clsUTT : clsGFF
    {
        #region Constants

        public const int ResourceType = 2032;

        public const string ResourceExtension = "utt";
        public const string ResourceSignature = "UTT ";

        #endregion

        #region Constructors

        /// <summary>
        /// Creates an empty trigger resource.
        /// </summary>
        public clsUTT(int KotorVerIndex)
            : base(KotorVerIndex)
        {
            KotorVersionIndex = KotorVerIndex;
        }

        /// <summary>
        /// Loads a trigger resource from a file stream.
        /// </summary>
        public clsUTT(
            FileStream fs,
            int KotorVerIndex)
            : base(fs, KotorVerIndex, true)
        {
        }

        /// <summary>
        /// Loads a trigger resource from binary data.
        /// </summary>
        public clsUTT(
            byte[] bytes,
            int KotorVerIndex)
            : base(bytes, KotorVerIndex, true)
        {
        }

        /// <summary>
        /// Loads a trigger resource from a file.
        /// </summary>
        public clsUTT(
            string filePath,
            int KotorVerIndex)
            : base(filePath, KotorVerIndex, true)
        {
        }

        #endregion
    }
}