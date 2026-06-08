namespace SeanWelton.Security.Steganography
{
    public interface ISteganographyStrategy
    {
        public void Encode(string message);
        public string Decode();
    }
}