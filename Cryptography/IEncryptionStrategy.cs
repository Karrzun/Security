namespace SeanWelton.Security.Cryptography
{
    public interface IEncryptionStrategy
    {
        public string Encipher(string message);
        public string Decipher(string message);
    }
}