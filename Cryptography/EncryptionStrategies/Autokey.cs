using System.Text.RegularExpressions;

namespace SeanWelton.Security.Cryptography
{
    /// <summary>
    /// A monoalphabetic substitution cipher that incorporates the message into the key. Also known as autoclave.
    /// For further reference see https://en.wikipedia.org/wiki/Autokey_cipher
    /// </summary>
    public class Autokey : IEncryptionStrategy
    {
        private readonly string primerKey;

        public Autokey(string primerKey)
        {
            if (Regex.IsMatch(primerKey, @"^[a-zA-Z]+$") == false)
                throw new System.ArgumentException("Parameter key only takes letters A to Z (lowercase and uppercase).", "key");
            this.primerKey = primerKey;
        }

        public string Encipher(string message)
        {
            string messageLettersOnly = Regex.Replace(message, @"[^a-zA-Z]", "");
            string key = primerKey + messageLettersOnly;
            string result = string.Empty;

            int letterIndex = 0;

            for (int i = 0; i < message.Length; i++)
            {
                if (char.IsLetter(message[i]) == false)
                {
                    result += message[i];
                    continue;
                }
                char nextChar = messageLettersOnly[letterIndex];
                char keyChar = key[letterIndex % key.Length];
                int normalizedKeyCharIndex = keyChar.GetNormalizedIndex();

                result += nextChar.Shift(normalizedKeyCharIndex);
                letterIndex++;
            }

            return result;
        }

        public string Decipher(string message)
        {
            string messageLettersOnly = Regex.Replace(message, @"[^a-zA-Z]", "");
            string key = primerKey;
            string result = string.Empty;

            int letterIndex = 0;

            for (int i = 0; i < message.Length; i++)
            {
                if (char.IsLetter(message[i]) == false)
                {
                    result += message[i];
                    continue;
                }

                char nextChar = messageLettersOnly[letterIndex];
                char keyChar = key[letterIndex % key.Length];
                int normalizedKeyCharIndex = keyChar.GetNormalizedIndex();

                char resultChar = nextChar.Shift(26 - normalizedKeyCharIndex);
                key += resultChar;
                result += resultChar;

                letterIndex++;
            }

            return result;
        }
    }
}