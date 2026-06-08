using System.Text.RegularExpressions;

namespace SeanWelton.Security.Cryptography
{
    /// <summary>
    /// A polyalphabetic substitution cipher where each letter of the plaintext is encoded with a different Caesar cipher, whose increment is determined by the corresponding letter of another text.
    /// For further reference see https://en.wikipedia.org/wiki/Vigen%C3%A8re_cipher
    /// </summary>
    public class Vigenere : IEncryptionStrategy
    {
        private readonly string key;

        public Vigenere(string key)
        {
            if (Regex.IsMatch(key, @"^[a-zA-Z]+$") == false)
                throw new System.ArgumentException("Parameter key only takes letters A to Z (lowercase and uppercase).", nameof(key));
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

                int shiftAmount = normalizedKeyCharIndex;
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

                int shiftAmount = 26 - normalizedKeyCharIndex;
                result += nextChar.Shift(shiftAmount);
            }
            return result;
        }
    }
}