using System;
using System.IO;
using System.Text;


namespace Odyssey.Classes.Systems.FileFormats.Media
{

    // The TXI subsystem can remain a lightweight text resource handler. 
    // I have also included reading methods, since Odyssey will eventually 
    // need to interpret material and texture properties as well as export them.


    public class clsTXISystem
    {
        private static readonly Encoding TextEncoding =
            Encoding.ASCII;

        #region Reading

        public string ReadFile(string filepath)
        {
            return File.ReadAllText(
                filepath,
                TextEncoding);
        }

        public string ReadData(byte[] data)
        {
            if (data == null)
            {
                throw new ArgumentNullException("data");
            }

            return TextEncoding
                .GetString(data)
                .TrimEnd('\0');
        }

        #endregion

        #region Writing

        public void WriteFile(
            string outputPath,
            string text)
        {
            File.WriteAllText(
                outputPath,
                text ?? string.Empty,
                TextEncoding);
        }

        public byte[] GetBytes(string text)
        {
            return TextEncoding.GetBytes(
                text ?? string.Empty);
        }

        #endregion
    }
}
