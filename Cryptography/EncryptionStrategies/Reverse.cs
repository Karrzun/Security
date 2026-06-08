using System;

namespace SeanWelton.Security.Cryptography
{
    /// <summary>
    /// A transposition cipher that simply reverses the order of characters.
    /// </summary>
    public class Reverse : IEncryptionStrategy
    {
        public string Encipher(string message)
        {
            char[] charArray = message.ToCharArray();
            Array.Reverse(charArray);
            return new string(charArray);
        }

        public string Decipher(string message) => Encipher(message);
    }
}