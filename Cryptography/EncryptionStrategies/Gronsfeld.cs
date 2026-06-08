namespace SeanWelton.Security.Cryptography
{
    /// <summary>
    /// A polyalphabetic substitution cipher where each letter of the plaintext is encoded with a different Caesar cipher, whose increment is determined by the corresponding number of the key.
    /// It works like the Vigenere cipher but has only 10 instead of 26 possibilities per character.
    /// For further reference see https://en.wikipedia.org/wiki/Vigen%C3%A8re_cipher#Gronsfeld_cipher
    /// </summary>
    public class Gronsfeld : IEncryptionStrategy
    {
        private readonly ulong key;

        public Gronsfeld(ulong key)
        {
            this.key = key;
        }

        public string Encipher(string message)
        {
            string result = string.Empty;
            string stringKey = key.ToString();

            for (int i = 0; i < message.Length; i++)
            {
                char nextChar = message[i];
                char keyChar = stringKey[i % stringKey.Length];

                int shiftAmount = (int)char.GetNumericValue(keyChar);
                result += nextChar.Shift(shiftAmount);
            }
            return result;
        }

        public string Decipher(string message)
        {
            string result = string.Empty;
            string stringKey = key.ToString();

            for (int i = 0; i < message.Length; i++)
            {
                char nextChar = message[i];
                char keyChar = stringKey[i % stringKey.Length];

                int shiftAmount = 26 - (int)char.GetNumericValue(keyChar);
                result += nextChar.Shift(shiftAmount);
            }
            return result;
        }
    }
}