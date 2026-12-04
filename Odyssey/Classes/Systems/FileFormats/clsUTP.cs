using System.IO;

namespace Odyssey.Classes.Systems.FileFormats
{
    /// <summary>
    /// Provides reading and editing of UTP
    /// placeable template resources.
    /// </summary>
    public class clsUTP : clsGFF
    {
        #region Constants

        public const int ResourceType = 2044;

        public const string ResourceExtension = "utp";
        public const string ResourceSignature = "UTP ";

        #endregion

        #region Constructors

        /// <summary>
        /// Creates an empty placeable resource.
        /// </summary>
        public clsUTP(int KotorVerIndex)
            : base(KotorVerIndex)
        {
            KotorVersionIndex = KotorVerIndex;
        }

        /// <summary>
        /// Loads a placeable resource from a file stream.
        /// </summary>
        public clsUTP(
            FileStream fs,
            int KotorVerIndex)
            : base(fs, KotorVerIndex, true)
        {
        }

        /// <summary>
        /// Loads a placeable resource from binary data.
        /// </summary>
        public clsUTP(
            byte[] bytes,
            int KotorVerIndex)
            : base(bytes, KotorVerIndex, true)
        {
        }

        /// <summary>
        /// Loads a placeable resource from a file.
        /// </summary>
        public clsUTP(
            string filePath,
            int KotorVerIndex)
            : base(filePath, KotorVerIndex, true)
        {
        }

        #endregion
    }
}