using System.IO;

namespace Odyssey.Classes.Systems.FileFormats
{
    /// <summary>
    /// Provides reading and editing of UTM
    /// merchant template resources.
    /// </summary>
    public class clsUTM : clsGFF
    {
        #region Constants

        public const int ResourceType = 2051;

        public const string ResourceExtension = "utm";
        public const string ResourceSignature = "UTM ";

        #endregion

        #region Constructors

        /// <summary>
        /// Creates an empty merchant resource.
        /// </summary>
        public clsUTM(int KotorVerIndex)
            : base(KotorVerIndex)
        {
            KotorVersionIndex = KotorVerIndex;
        }

        /// <summary>
        /// Loads a merchant resource from a file stream.
        /// </summary>
        public clsUTM(
            FileStream fs,
            int KotorVerIndex)
            : base(fs, KotorVerIndex, true)
        {
        }

        /// <summary>
        /// Loads a merchant resource from binary data.
        /// </summary>
        public clsUTM(
            byte[] bytes,
            int KotorVerIndex)
            : base(bytes, KotorVerIndex, true)
        {
        }

        /// <summary>
        /// Loads a merchant resource from a file.
        /// </summary>
        public clsUTM(
            string filePath,
            int KotorVerIndex)
            : base(filePath, KotorVerIndex, true)
        {
        }

        #endregion
    }
}