namespace SeanWelton.Security.Cryptography
{
    /// <summary>
    /// A monoalphabetic substitution cipher in which each letter in the plaintext is replaced by a letter some fixed number of positions down the alphabet. Also known as shift cipher, Caesar's code, or Caesar shift.
    /// For further reference see https://en.wikipedia.org/wiki/Caesar_cipher
    /// </summary>
    public class Caesar : IEncryptionStrategy
    {
        private readonly int key;

        public Caesar(int key)
        {
            this.key = key % 26;
        }

        public string Encipher(string message)
        {
            string result = string.Empty;
            foreach (char c in message)
            {
                result += c.Shift(key);
            }
            return result;
        }

        public string Decipher(string message)
        {
            string result = string.Empty;
            foreach (char c in message)
            {
                result += c.Shift(26 - key);
            }
            return result;
        }
    }
}