namespace SeanWelton.Security.Cryptography
{
    /// <summary>
    /// This is not really a cipher as it simply returns the original message in plaintext. But it's fun to include.
    /// </summary>
    public class Plaintext : IEncryptionStrategy
    {
        public string Encipher(string message) => message;
        public string Decipher(string message) => Encipher(message);
    }
}