using System.Text.RegularExpressions;

namespace SeanWelton.Security.Cryptography
{
    /// <summary>
    /// A simple variant of the Vigenere cipher that works by using the encryption method to decrypt and the decryption method to encrypt.
    /// For further reference see https://en.wikipedia.org/wiki/Vigen%C3%A8re_cipher#Variant_Beaufort
    /// </summary>
    public class VigenereVariantBeaufort : IEncryptionStrategy
    {
        private readonly string key;

        public VigenereVariantBeaufort(string key)
        {
            if (Regex.IsMatch(key, @"^[a-zA-Z]+$") == false)
                throw new System.ArgumentException("Parameter key only takes letters A to Z (lowercase and uppercase).", "key");
            this.key = key;
        }

        public string Encipher(string message)
        {
            string result = string.Empty;
            for (int i = 0; i < message.Length; i++)
            {
                char nextChar = message[i];
                char keyChar = key[i % key.Length];
                int normalizedKeyCharIndex = keyChar.GetNormalizedIndex();

                int shiftAmount = 26 - normalizedKeyCharIndex;
                result += nextChar.Shift(shiftAmount);
            }
            return result;
        }

        public string Decipher(string message)
        {
            string result = string.Empty;
            for (int i = 0; i < message.Length; i++)
            {
                char nextChar = message[i];
                char keyChar = key[i % key.Length];
                int normalizedKeyCharIndex = keyChar.GetNormalizedIndex();

                int shiftAmount = normalizedKeyCharIndex;
                result += nextChar.Shift(shiftAmount);
            }
            return result;
        }
    }
}