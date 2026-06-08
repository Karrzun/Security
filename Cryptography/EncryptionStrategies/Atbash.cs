namespace SeanWelton.Security.Cryptography
{
    /// <summary>
    /// A monoalphabetic substitution cipher that swaps the first letter with the last one, the second letter with the second-to-last one, etc
    /// For further reference see https://en.wikipedia.org/wiki/Atbash
    /// </summary>
    public class Atbash : IEncryptionStrategy
    {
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

                int charIndex = message[i].GetNormalizedIndex();
                int atbashIndex = 25 - charIndex;
                result += (char)(atbashIndex + message[i].GetIndexOffset());
            }
            return result;
        }

        public string Decipher(string message) => Encipher(message);
    }
}