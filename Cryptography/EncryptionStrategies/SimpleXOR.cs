using System;
using System.Text;

namespace SeanWelton.Security.Cryptography
{
    /// <summary>
    /// A type of additive cipher.
    /// For further reference see https://en.wikipedia.org/wiki/XOR_cipher
    /// </summary>
    public class SimpleXOR : IEncryptionStrategy
    {
        private readonly byte[] keyBytes;

        public SimpleXOR(string key)
        {
            if (string.IsNullOrEmpty(key))
                throw new ArgumentException("Key must not be null or empty.", nameof(key));
            keyBytes = Encoding.UTF8.GetBytes(key);
        }

        public string Encipher(string message)
        {
            if (message == null)
                throw new ArgumentNullException(nameof(message));

            byte[] messageBytes = Encoding.UTF8.GetBytes(message);
            byte[] result = new byte[messageBytes.Length];

            for (int i = 0; i < messageBytes.Length; i++)
            {
                result[i] = (byte)(messageBytes[i] ^ keyBytes[i % keyBytes.Length]);
            }

            string base64Result = Convert.ToBase64String(result);
            return base64Result;
        }

        public string Decipher(string message)
        {
            if (message == null)
                throw new ArgumentNullException(nameof(message));

            byte[] encryptedBytes = Convert.FromBase64String(message);
            byte[] result = new byte[encryptedBytes.Length];

            for (int i = 0; i < encryptedBytes.Length; i++)
            {
                result[i] = (byte)(encryptedBytes[i] ^ keyBytes[i % keyBytes.Length]);
            }

            string plainText = Encoding.UTF8.GetString(result);
            return plainText;
        }
    }
}