using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Security.Cryptography;

namespace Odyssey.Classes.Global.Security
{
    public class Crypt
    {
        #region Constants

        private const int KeySize = 8;

        private const int VectorSize = 8;

        #endregion

        #region Fields

        public byte[] TheKey;

        private readonly byte[] Vector;

        #endregion

        #region Constructors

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
