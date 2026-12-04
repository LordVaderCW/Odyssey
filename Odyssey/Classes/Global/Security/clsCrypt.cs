// Odyssey SDK: clsCrypt.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Security.Cryptography;

namespace Odyssey.Classes.Global.Security
{
    /// <summary>Provides crypt functionality in the Odyssey.Classes.Global.Security namespace.</summary>
    public class Crypt
    {
        #region Constants

        /// <summary>Stores the key size.</summary>
        private const int KeySize = 8;

        /// <summary>Stores the vector size.</summary>
        private const int VectorSize = 8;

        #endregion

        #region Fields

        /// <summary>Stores the the key.</summary>
        public byte[] TheKey;

        /// <summary>Stores the vector.</summary>
        private readonly byte[] Vector;

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>Crypt</c>.</summary>
        public Crypt()
        {
            this.TheKey = new byte[]
            {
                136, 21, 221, 65,
                1, 37, 255, 171
            };

            this.Vector = new byte[]
            {
                23, 100, 38, 174,
                24, 37, 61, 65
            };
        }

        /// <summary>Initializes a new instance of <c>Crypt</c>.</summary>
        /// <param name="key">The key bytes.</param>
        /// <param name="vector">The vector bytes.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: key; vector.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: The DES encryption key must contain 8 bytes.; The DES initialisation vector must contain 8 bytes..</exception>
        public Crypt(byte[] key, byte[] vector)
        {
            if (key == null)
            {
                throw new ArgumentNullException("key");
            }

            if (vector == null)
            {
                throw new ArgumentNullException("vector");
            }

            if (key.Length != KeySize)
            {
                throw new ArgumentException(
                    "The DES encryption key must contain 8 bytes.",
                    "key");
            }

            if (vector.Length != VectorSize)
            {
                throw new ArgumentException(
                    "The DES initialisation vector must contain 8 bytes.",
                    "vector");
            }

            this.TheKey = (byte[])key.Clone();

            this.Vector = (byte[])vector.Clone();

            this.ValidateKey();
        }

        #endregion

        #region Validation

        /// <summary>Validates key.</summary>
        /// <exception cref="CryptographicException">An explicit check fails: The DES encryption key is invalid.; The supplied DES encryption key is weak..</exception>
        private void ValidateKey()
        {
            if (this.TheKey == null ||
                this.TheKey.Length != KeySize)
            {
                throw new CryptographicException(
                    "The DES encryption key is invalid.");
            }

            if (DES.IsWeakKey(this.TheKey) ||
                DES.IsSemiWeakKey(this.TheKey))
            {
                throw new CryptographicException(
                    "The supplied DES encryption key is weak.");
            }
        }

        #endregion

        #region Encryption Provider

        /// <summary>Creates provider.</summary>
        /// <returns>The value of <c>provider</c>.</returns>
        private DESCryptoServiceProvider CreateProvider()
        {
            this.ValidateKey();

            DESCryptoServiceProvider provider =
                new DESCryptoServiceProvider();

            try
            {
                provider.Mode = CipherMode.CBC;

                provider.Padding = PaddingMode.PKCS7;

                provider.Key = this.TheKey;

                provider.IV = this.Vector;

                return provider;
            }
            catch
            {
                provider.Dispose();

                throw;
            }
        }

        #endregion

        #region String Encryption

        /// <summary>Performs the encrypt operation.</summary>
        /// <param name="inName">The in name value.</param>
        /// <returns>The value of <c>Convert.ToBase64String( encryptedData)</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: inName.</exception>
        public string Encrypt(string inName)
        {
            if (inName == null)
            {
                throw new ArgumentNullException("inName");
            }

            byte[] inputData =
                Encoding.ASCII.GetBytes(inName);

            byte[] encryptedData =
                this.EncryptBytes(inputData);

            return Convert.ToBase64String(
                encryptedData);
        }

        /// <summary>Performs the decrypt operation.</summary>
        /// <param name="InStr">The in str value.</param>
        /// <returns>The value of <c>Encoding.ASCII.GetString( decryptedData)</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: InStr.</exception>
        public string Decrypt(string InStr)
        {
            if (InStr == null)
            {
                throw new ArgumentNullException("InStr");
            }

            byte[] encryptedData =
                Convert.FromBase64String(InStr);

            byte[] decryptedData =
                this.DecryptBytes(encryptedData);

            return Encoding.ASCII.GetString(
                decryptedData);
        }

        #endregion

        #region Binary Encryption

        /// <summary>Performs the encrypt bytes operation.</summary>
        /// <param name="data">The data bytes.</param>
        /// <returns>The value of <c>encryptor.TransformFinalBlock( data, 0, data.Length)</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: data.</exception>
        public byte[] EncryptBytes(byte[] data)
        {
            if (data == null)
            {
                throw new ArgumentNullException("data");
            }

            using (DESCryptoServiceProvider provider =
                this.CreateProvider())
            {
                using (ICryptoTransform encryptor =
                    provider.CreateEncryptor())
                {
                    return encryptor.TransformFinalBlock(
                        data,
                        0,
                        data.Length);
                }
            }
        }

        /// <summary>Performs the decrypt bytes operation.</summary>
        /// <param name="data">The data bytes.</param>
        /// <returns>The value of <c>decryptor.TransformFinalBlock( data, 0, data.Length)</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: data.</exception>
        public byte[] DecryptBytes(byte[] data)
        {
            if (data == null)
            {
                throw new ArgumentNullException("data");
            }

            using (DESCryptoServiceProvider provider =
                this.CreateProvider())
            {
                using (ICryptoTransform decryptor =
                    provider.CreateDecryptor())
                {
                    return decryptor.TransformFinalBlock(
                        data,
                        0,
                        data.Length);
                }
            }
        }

        #endregion

        #region Safe Encryption Methods

        /// <summary>Attempts to encrypt.</summary>
        /// <param name="input">The input value.</param>
        /// <param name="result">Receives result when the operation returns; inspect the result before using this value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool TryEncrypt(
            string input,
            out string result)
        {
            result = null;

            try
            {
                result = this.Encrypt(input);

                return true;
            }
            catch (ArgumentException)
            {
                return false;
            }
            catch (CryptographicException)
            {
                return false;
            }
        }

        /// <summary>Attempts to decrypt.</summary>
        /// <param name="input">The input value.</param>
        /// <param name="result">Receives result when the operation returns; inspect the result before using this value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool TryDecrypt(
            string input,
            out string result)
        {
            result = null;

            try
            {
                result = this.Decrypt(input);

                return true;
            }
            catch (ArgumentException)
            {
                return false;
            }
            catch (FormatException)
            {
                return false;
            }
            catch (CryptographicException)
            {
                return false;
            }
        }

        #endregion
    }
}
