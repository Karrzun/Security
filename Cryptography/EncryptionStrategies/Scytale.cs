using UnityEngine;

namespace SeanWelton.Security.Cryptography
{
    /// <summary>
    /// A transposition cipher historically consisting of a cylinder with a strip of parchment wound around it.
    /// For further reference see https://en.wikipedia.org/wiki/Scytale
    /// </summary>
    public class Scytale : IEncryptionStrategy
    {
        private readonly uint key;

        public Scytale(uint key)
        {
            if (key == 0)
                throw new System.ArgumentException("Parameter key must be positive.", "key");
            this.key = key;
        }

        public string Encipher(string message)
        {
            string result = string.Empty;
            string[] substring = new string[key];

            for (int i = 0; i < message.Length; i++)
            {
                int remainder = i % (int)key;
                substring[remainder] += message[i];
            }
            for (int i = 0; i < key; i++)
            {
                result += substring[i];
            }
            return result;
        }

        public string Decipher(string message)
        {
            string result = string.Empty;

            int substringCount = Mathf.CeilToInt((float)message.Length / (float)key);
            string[] substrings = new string[substringCount];
            int lines = (int)key;
            int longLines = message.Length % (int)key;
            int shortLines = lines - longLines;

            int shortLength = message.Length / lines;
            int longLength = shortLength + 1;

            int i = 0;
            for (int l = 0; l < longLines; l++)
            {
                for (int length = 0; length < longLength; length++)
                {
                    substrings[length] += message[i];
                    i++;
                }
            }
            for (int s = 0; s < shortLines; s++)
            {
                for (int length = 0; length < shortLength; length++)
                {
                    substrings[length] += message[i];
                    i++;
                }
            }
            for (int sub = 0; sub < substringCount; sub++)
            {
                result += substrings[sub];
            }
            return result;
        }
    }
}