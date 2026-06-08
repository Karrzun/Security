using System.Collections.Generic;


namespace SeanWelton.Security.Cryptography
{
    public class CipherMachine
    {
        private readonly List<IEncryptionStrategy> encryptionStrategies;

        public CipherMachine(List<IEncryptionStrategy> strategies)
        {
            encryptionStrategies = (strategies == null || strategies.Count == 0)
                ? new List<IEncryptionStrategy>() { new Plaintext() }
                : strategies;
        }

        public string EncipherMessage(string message)
        {
            for (int i = 0; i < encryptionStrategies.Count; i++)
            {
                IEncryptionStrategy strategy = encryptionStrategies[i];
                message = strategy.Encipher(message);
            }
            return message;
        }

        public string DecipherMessage(string message)
        {
            for (int i = encryptionStrategies.Count - 1; i >= 0; i--)
            {
                IEncryptionStrategy strategy = encryptionStrategies[i];
                message = strategy.Decipher(message);
            }
            return message;
        }
    }
}