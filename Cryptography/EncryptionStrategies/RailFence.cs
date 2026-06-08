namespace SeanWelton.Security.Cryptography
{
    /// <summary>
    /// A transposition cipher that derives its name from the manner in which encryption is performed, in analogy to a fence built with horizontal rails. Also known as zigzag cipher.
    /// For further reference see https://en.wikipedia.org/wiki/Rail_fence_cipher
    /// </summary>
    public class RailFence : IEncryptionStrategy
    {
        private readonly uint key;

        public RailFence(uint key)
        {
            if (key == 0)
                throw new System.ArgumentException("Parameter key must be positive.", "key");
            this.key = key;
        }

        public string Encipher(string message)
        {
            string result = string.Empty;
            string[] substring = new string[key];

            int fenceLine = 0;
            int indexDirection = 1;
            for (int i = 0; i < message.Length; i++)
            {
                substring[fenceLine] += message[i];

                fenceLine += indexDirection;
                if (fenceLine == 0 || fenceLine == key - 1)
                {
                    indexDirection *= -1;
                }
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
            string[] substring = new string[key];


            int phaseLength = ((int)key - 1) * 2;
            char[] res = new char[message.Length];
            int sourceIndex = 0;
            int resultIndex;

            for (int fenceLine = 0; fenceLine < key; fenceLine++)
            {
                resultIndex = fenceLine;
                int i = 0;
                while (resultIndex < message.Length)
                {
                    res[resultIndex] = message[sourceIndex];
                    sourceIndex++;

                    if (fenceLine == 0 || fenceLine == key - 1)
                    {
                        resultIndex += phaseLength;
                    }
                    else
                    {
                        if (resultIndex == i * phaseLength + fenceLine)
                        {
                            i++;
                            resultIndex = i * phaseLength - fenceLine;
                        }
                        else
                        {
                            resultIndex = i * phaseLength + fenceLine;
                        }
                    }
                }
            }
            result = new string(res);

            return result;
        }
    }
}