using System.Text.RegularExpressions;

namespace SeanWelton.Security.Cryptography
{
    /// <summary>
    /// A monoalphabetic substitution cipher similar to the Vigenère cipher, with a slightly modified enciphering mechanism and tableau.
    //  For further reference see https://en.wikipedia.org/wiki/Beaufort_cipher
    /// </summary>
    public class Beaufort : IEncryptionStrategy
    {
        private readonly string key;

        public Beaufort(string key)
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
                if (char.IsLetter(message[i]) == false)
                {
                    result += message[i];
                    continue;
                }

                int messageIndex = message[i].GetNormalizedIndex();
                int keyIndex = key[i % key.Length].GetNormalizedIndex();
                int resultIndex = (51 - keyIndex - messageIndex) % 26;

                result += (char)(resultIndex + message[i].GetIndexOffset());
            }

            return result;
        }

        public string Decipher(string message) => Encipher(message);
    }
}