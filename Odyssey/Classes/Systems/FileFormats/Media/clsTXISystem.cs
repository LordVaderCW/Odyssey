// Odyssey SDK: clsTXISystem.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.IO;
using System.Text;


namespace Odyssey.Classes.Systems.FileFormats.Media
{

    // The TXI subsystem can remain a lightweight text resource handler. 
    // I have also included reading methods, since Odyssey will eventually 
    // need to interpret material and texture properties as well as export them.


    /// <summary>Provides txi system functionality in the Odyssey.Classes.Systems.FileFormats.Media namespace.</summary>
    public class clsTXISystem
    {
        /// <summary>Stores the text encoding.</summary>
        private static readonly Encoding TextEncoding =
            Encoding.ASCII;

        #region Reading

        /// <summary>Reads file.</summary>
        /// <param name="filepath">The file-system path used by this operation.</param>
        /// <returns>The value of <c>File.ReadAllText( filepath, TextEncoding)</c>.</returns>
        public string ReadFile(string filepath)
        {
            return File.ReadAllText(
                filepath,
                TextEncoding);
        }

        /// <summary>Reads data.</summary>
        /// <param name="data">The data bytes.</param>
        /// <returns>The value of <c>TextEncoding .GetString(data) .TrimEnd(&apos;&#92;0&apos;)</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: data.</exception>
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

        /// <summary>Writes file.</summary>
        /// <param name="outputPath">The destination file path. Check this overload&apos;s overwrite behaviour before using an existing file.</param>
        /// <param name="text">The text value.</param>
        public void WriteFile(
            string outputPath,
            string text)
        {
            File.WriteAllText(
                outputPath,
                text ?? string.Empty,
                TextEncoding);
        }

        /// <summary>Gets bytes.</summary>
        /// <param name="text">The text value.</param>
        /// <returns>The value of <c>TextEncoding.GetBytes( text ?? string.Empty)</c>.</returns>
        public byte[] GetBytes(string text)
        {
            return TextEncoding.GetBytes(
                text ?? string.Empty);
        }

        #endregion
    }
}
